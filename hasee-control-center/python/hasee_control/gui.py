"""Native GTK4 control centre; all hardware access belongs to ControlClient.

Run ``python -m hasee_control.gui --demo`` for an isolated preview.  A display
(or Xvfb/another headless compositor) is required even for ``--smoke-test``.

The UI deliberately separates *background polling* from *user actions*: a
status refresh can never swallow a click on "Apply", and the spinner is only
visible while an action is actually in flight.
"""

from __future__ import annotations

import argparse
from concurrent.futures import ThreadPoolExecutor
from dataclasses import dataclass
from datetime import datetime
import os
from pathlib import Path
import re
import sys
from typing import Any

PERFORMANCE = (
    ("quiet", "静音", "优先降低噪声；Pstate 预设 max 40 / min 5 / 禁 Turbo"),
    ("powersave", "节能", "优先降低功耗；Pstate 预设 max 60 / min 8 / 禁 Turbo"),
    ("entertainment", "娱乐", "兼顾日常使用与性能；Pstate 预设 max 90 / min 10"),
    ("performance", "性能", "优先提供性能；Pstate 预设 max 100 / min 20 / 开 Turbo"),
)
FAN_MODES = (("auto", "自动"), ("max", "全速"), ("normal", "常规"), ("turbo", "加速"))
LED_MODES = (
    ("custom", "静态 · 自定义颜色"),
    ("breath", "呼吸"),
    ("random", "随机"),
    ("wave", "波浪"),
    ("cycle", "循环"),
    ("dance", "舞动"),
    ("tempo", "节奏"),
    ("flash", "闪烁"),
    ("all", "全区白光 · 固件预设"),
)
ZONES = (("left", "左区"), ("mid", "中区"), ("right", "右区"))
COLOR_PRESETS = (
    ("柔蓝", "#79B8E8"),
    ("薄荷", "#85CCB1"),
    ("暖白", "#FFE8C5"),
    ("珊瑚", "#EC9696"),
    ("淡紫", "#B5A0E0"),
    ("纯白", "#FFFFFF"),
)
EPP_LABELS = {
    "performance": "performance · 性能",
    "balance_performance": "balance_performance · 平衡性能",
    "balance_power": "balance_power · 平衡省电",
    "power": "power · 省电",
    "default": "default · 固件默认",
}

# Delayed, graceful failure lets --help work on a machine without PyGObject.
_GTK_ERROR: Exception | None = None
try:
    import gi

    gi.require_version("Gtk", "4.0")
    gi.require_version("Gdk", "4.0")
    from gi.repository import Gdk, Gio, GLib, Gtk
except (ImportError, ValueError) as exc:
    _GTK_ERROR = exc
    Gtk = None  # type: ignore[assignment]


def _mapping(value: Any) -> dict:
    return value if isinstance(value, dict) else {}


def _numeric(value: Any) -> float | None:
    return float(value) if isinstance(value, (int, float)) and not isinstance(value, bool) else None


def _hex_color(value: Any) -> str | None:
    if not isinstance(value, (list, tuple)) or len(value) != 3:
        return None
    if any(not isinstance(c, int) or isinstance(c, bool) or not 0 <= c <= 255 for c in value):
        return None
    return "#" + "".join(f"{c:02X}" for c in value)


def _parse_color(text: str) -> list[int]:
    value = text.strip()
    if not re.fullmatch(r"#?[0-9a-fA-F]{6}", value):
        raise ValueError("颜色请输入六位 HEX 值，例如 #79B8E8。")
    value = value.lstrip("#")
    return [int(value[i:i + 2], 16) for i in (0, 2, 4)]


def _rgba_from_hex(text: str) -> Any:
    red, green, blue = _parse_color(text)
    rgba = Gdk.RGBA()
    rgba.red, rgba.green, rgba.blue, rgba.alpha = red / 255, green / 255, blue / 255, 1.0
    return rgba


def _hex_from_rgba(rgba: Any) -> str:
    return "#%02X%02X%02X" % (
        max(0, min(255, round(rgba.red * 255))),
        max(0, min(255, round(rgba.green * 255))),
        max(0, min(255, round(rgba.blue * 255))),
    )


def _mode_label(value: Any, choices: tuple) -> str:
    return next((choice[1] for choice in choices if choice[0] == value), "未知")


@dataclass(frozen=True)
class _Operation:
    key: str
    op: str
    kwargs: dict[str, Any]


class ControlWindow(Gtk.ApplicationWindow if Gtk is not None else object):
    def __init__(self, application: Any, client: Any, options: argparse.Namespace):
        super().__init__(application=application, title="神舟控制中心")
        self.client = client
        self.options = options
        # User actions and background status polling use separate workers so a
        # poll in flight can never make "Apply" a silent no-op.
        self._executor = ThreadPoolExecutor(max_workers=1, thread_name_prefix="hasee-action")
        self._poll_executor = ThreadPoolExecutor(max_workers=1, thread_name_prefix="hasee-poll")
        self._closed = False
        self._busy = False
        self._applying = False
        self._poll_inflight = False
        self._available = False
        self._syncing = True
        self._syncing_pstate = False
        self._syncing_color = False
        self._dirty: set[str] = set()
        self._last_status: dict = {}
        self._pstate_available = False
        self._pstate_names: list[str] = []
        self._poll_source = 0
        self._screenshot_source = 0
        self._smoke_source = 0
        self._selected_performance = "entertainment"
        self._screenshot_done = False
        self._screenshot_attempts = 0
        self._screenshot_primed = False
        self._initial_request_finished = False
        self.exit_code = 0
        self.set_default_size(920, 920)
        self.set_size_request(640, 540)
        self.connect("close-request", self._on_close)
        self._install_style()
        self._build_ui()
        self._syncing = False
        self._update_actions()
        self._poll_source = GLib.timeout_add(2500, self._poll)
        GLib.idle_add(self._poll_status)
        if options.screenshot:
            # Keep the paintable alive before the first frame so GTK can cache
            # the widget's render node for a later, read-only snapshot.
            self._screenshot_paintable = Gtk.WidgetPaintable.new(self)
            self._screenshot_source = GLib.timeout_add(1000, self._capture_screenshot)
        if options.smoke_test:
            self._smoke_source = GLib.timeout_add(2200, self._finish_smoke)

    def _install_style(self) -> None:
        provider = Gtk.CssProvider()
        provider.load_from_data(b"""
            .hasee-page { padding: 20px 22px 26px 22px; }
            .hasee-status { padding: 16px 22px 0 22px; }
            .hasee-message { margin: 10px 22px 0 22px; }
            .hasee-card {
                border: 1px solid alpha(@theme_fg_color, 0.10);
                border-radius: 14px;
                background-color: alpha(@theme_base_color, 0.60);
                padding: 18px;
            }
            .hasee-section-title { font-weight: 650; font-size: 1.08em; }
            .hasee-subtitle { opacity: 0.65; font-size: 0.90em; }
            .hasee-metric { font-size: 2em; font-weight: 600; }
            .hasee-notice { border-radius: 10px; padding: 12px; background-color: alpha(@theme_fg_color, 0.055); }
            .hasee-warning { border-radius: 10px; padding: 12px; background-color: alpha(@warning_color, 0.10); }
            .hasee-chip { border-radius: 8px; padding: 6px 10px; }
            .hasee-color { padding: 5px; min-width: 20px; min-height: 20px; }
            .hasee-color-picker { min-width: 42px; min-height: 30px; padding: 2px; }
            .hasee-mono { font-family: monospace; }
        """)
        Gtk.StyleContext.add_provider_for_display(
            self.get_display(), provider, Gtk.STYLE_PROVIDER_PRIORITY_APPLICATION
        )

    @staticmethod
    def _label(text: str = "", css: str | None = None, wrap: bool = False) -> Any:
        label = Gtk.Label(label=text, xalign=0)
        if css:
            label.add_css_class(css)
        if wrap:
            label.set_wrap(True)
            label.set_max_width_chars(88)
        return label

    @staticmethod
    def _box(vertical: bool = False, spacing: int = 10) -> Any:
        return Gtk.Box(orientation=Gtk.Orientation.VERTICAL if vertical else Gtk.Orientation.HORIZONTAL, spacing=spacing)

    def _section(self, title: str, description: str | None = None) -> Any:
        section = self._box(True, 12)
        section.add_css_class("hasee-card")
        section.append(self._label(title, "hasee-section-title"))
        if description:
            section.append(self._label(description, "hasee-subtitle", True))
        self.editors.append(section)
        return section

    def _dropdown(self, labels: list[str], key: str) -> Any:
        dropdown = Gtk.DropDown.new_from_strings(labels)
        dropdown.set_hexpand(True)
        dropdown.connect("notify::selected", lambda *_: self._mark_dirty(key))
        return dropdown

    def _field_row(self, title: str, widget: Any) -> Any:
        row = self._box(False, 16)
        label = self._label(title)
        label.set_size_request(130, -1)
        row.append(label)
        row.append(widget)
        return row

    # ------------------------------------------------------------------
    # Layout
    # ------------------------------------------------------------------
    def _build_ui(self) -> None:
        header = Gtk.HeaderBar()
        title = self._box(True, 1)
        title.append(self._label("神舟控制中心", "hasee-section-title"))
        title.append(self._label("性能 · 风扇 · 键盘灯光", "hasee-subtitle"))
        header.set_title_widget(title)
        # The spinner used to sit permanently in the header and looked like a
        # clickable settings icon while polling.  It is now invisible until a
        # real user action is running.
        self.spinner = Gtk.Spinner()
        self.spinner.set_visible(False)
        self.spinner.set_tooltip_text("正在处理")
        header.pack_start(self.spinner)
        self.refresh_button = Gtk.Button.new_from_icon_name("view-refresh-symbolic")
        self.refresh_button.set_tooltip_text("立即刷新状态（不会覆盖未应用的更改）")
        self.refresh_button.connect("clicked", lambda *_: self._refresh())
        header.pack_start(self.refresh_button)
        self.apply_button = Gtk.Button(label="应用更改")
        self.apply_button.add_css_class("suggested-action")
        self.apply_button.connect("clicked", self._apply)
        header.pack_end(self.apply_button)
        self.set_titlebar(header)

        body = self._box(True, 0)
        self.set_child(body)

        status_row = self._box(False, 12)
        status_row.add_css_class("hasee-status")
        self.status_icon = Gtk.Image.new_from_icon_name("network-transmit-receive-symbolic")
        status_row.append(self.status_icon)
        status_text = self._box(True, 3)
        status_text.set_hexpand(True)
        self.status_title = self._label("正在连接控制服务…", "hasee-section-title")
        self.status_detail = self._label("以普通用户运行，无需 sudo", "hasee-subtitle", True)
        status_text.append(self.status_title)
        status_text.append(self.status_detail)
        status_row.append(status_text)
        self.updated_label = self._label("", "hasee-subtitle")
        status_row.append(self.updated_label)
        body.append(status_row)

        self.diagnostic_revealer = Gtk.Revealer()
        diagnostic_box = self._box(False)
        diagnostic_box.add_css_class("hasee-warning")
        diagnostic_box.add_css_class("hasee-message")
        diagnostic_icon = Gtk.Image.new_from_icon_name("dialog-warning-symbolic")
        diagnostic_icon.set_valign(Gtk.Align.START)
        diagnostic_box.append(diagnostic_icon)
        self.diagnostic_label = self._label("", wrap=True)
        self.diagnostic_label.set_selectable(True)
        self.diagnostic_label.set_hexpand(True)
        diagnostic_box.append(self.diagnostic_label)
        self.diagnostic_revealer.set_child(diagnostic_box)
        body.append(self.diagnostic_revealer)

        self.feedback_revealer = Gtk.Revealer()
        feedback_box = self._box(False)
        feedback_box.add_css_class("hasee-notice")
        feedback_box.add_css_class("hasee-message")
        self.feedback_label = self._label("", wrap=True)
        self.feedback_label.set_hexpand(True)
        self.feedback_label.set_selectable(True)
        feedback_box.append(self.feedback_label)
        dismiss = Gtk.Button.new_from_icon_name("window-close-symbolic")
        dismiss.add_css_class("flat")
        dismiss.set_tooltip_text("收起消息")
        dismiss.set_valign(Gtk.Align.START)
        dismiss.connect("clicked", lambda *_: self.feedback_revealer.set_reveal_child(False))
        feedback_box.append(dismiss)
        self.feedback_revealer.set_child(feedback_box)
        body.append(self.feedback_revealer)

        self.stack = Gtk.Stack()
        self.stack.set_transition_type(Gtk.StackTransitionType.CROSSFADE)
        self.stack.set_vexpand(True)
        switcher = Gtk.StackSwitcher()
        switcher.set_stack(self.stack)
        switcher.set_halign(Gtk.Align.CENTER)
        switcher.set_margin_top(10)
        body.append(switcher)
        body.append(self.stack)

        self.editors: list[Any] = []
        self.overview_scroller = self._add_page("overview", "概览", self._build_overview)
        self.performance_scroller = self._add_page("performance", "性能与风扇", self._build_performance)
        self.led_scroller = self._add_page("led", "键盘灯光", self._build_led)
        # Compatibility alias used by the screenshot/smoke test helpers.
        self.scroller = self.led_scroller

    def _add_page(self, name: str, title: str, builder: Any) -> Any:
        scroller = Gtk.ScrolledWindow()
        scroller.set_policy(Gtk.PolicyType.NEVER, Gtk.PolicyType.AUTOMATIC)
        page = self._box(True, 16)
        page.add_css_class("hasee-page")
        scroller.set_child(page)
        builder(page)
        self.stack.add_titled(scroller, name, title)
        return scroller

    def _build_overview(self, page: Any) -> None:
        metrics = self._box(False, 14)
        metrics.set_homogeneous(True)
        self.sensor_widgets: dict[str, dict[str, Any]] = {}
        for name in ("CPU", "GPU"):
            card = self._box(True, 7)
            card.add_css_class("hasee-card")
            card.append(self._label(name, "hasee-section-title"))
            temperature = self._label("— °C", "hasee-metric")
            duty = self._label("风扇占空比：— %")
            progress = Gtk.ProgressBar()
            rpm = self._label("估计转速：— RPM")
            tach = self._label("tach 原始值：—", "hasee-subtitle")
            for widget in (temperature, duty, progress, rpm, tach):
                card.append(widget)
            self.sensor_widgets[name] = dict(temperature=temperature, duty=duty, progress=progress, rpm=rpm, tach=tach)
            metrics.append(card)
        page.append(metrics)
        page.append(self._label("温度与占空比来自硬件；RPM 由 tach 换算估计，并非硬件直接读数。", "hasee-subtitle", True))

        notes = self._section("使用提示")
        notes.append(self._label(
            "性能模式、风扇与 Pstate 位于“性能与风扇”页，键盘灯光位于“键盘灯光”页。"
            "调整后点击右上角“应用更改”一次性写入；刷新不会覆盖未应用的修改。",
            "hasee-subtitle", True))
        notes.append(self._label(
            "切换性能模式会把 Intel Pstate 覆写为对应的安全预设。若需要更细的控制，"
            "请先选择性能模式，再到“性能与风扇”页调整 Pstate 并应用。",
            "hasee-subtitle", True))
        page.append(notes)

        restore = self._section("开机恢复")
        self.restore_switch = Gtk.Switch()
        self.restore_switch.set_valign(Gtk.Align.CENTER)
        self.restore_switch.set_halign(Gtk.Align.END)
        self.restore_switch.set_hexpand(True)
        self.restore_switch.connect("notify::active", lambda *_: self._mark_dirty("restore"))
        restore.append(self._field_row("恢复上次设置", self.restore_switch))
        restore.append(self._label(
            "启用后，控制服务在启动时恢复上次成功应用的性能、风扇、Pstate 与灯光设置。"
            "更改此开关也需要点击“应用更改”。", "hasee-subtitle", True))
        page.append(restore)
        self.pending_label = self._label(
            "状态每 2.5 秒刷新；调整选项后，点击右上角“应用更改”。", "hasee-subtitle", True)
        page.append(self.pending_label)

    def _build_performance(self, page: Any) -> None:
        performance = self._section("性能模式")
        perf_buttons = self._box(False, 7)
        perf_buttons.set_homogeneous(True)
        self.performance_buttons: dict[str, Any] = {}
        group = None
        for key, name, hint in PERFORMANCE:
            button = Gtk.ToggleButton(label=name)
            button.set_tooltip_text(hint)
            button.add_css_class("hasee-chip")
            if group is not None:
                button.set_group(group)
            else:
                group = button
            button.connect("toggled", self._performance_changed, key)
            perf_buttons.append(button)
            self.performance_buttons[key] = button
        performance.append(perf_buttons)
        self.performance_label = self._label("当前模式：尚未读取", "hasee-subtitle", True)
        performance.append(self.performance_label)
        performance.append(self._label(
            "切换性能模式会同时覆写固件热策略和 Intel Pstate（含 Turbo 与 EPP）。"
            "只想改固件可用 CLI：hasee-control perf <模式> --no-os。", "hasee-subtitle", True))
        page.append(performance)
        page.append(self._build_pstate())
        page.append(self._build_fan())

    def _build_pstate(self) -> Any:
        section = self._section(
            "Intel Pstate（高级）",
            "可预览并修改 max/min 性能百分比、Turbo 与 EPP。服务端会把数值钳位到安全范围"
            "（max 10–100%，min 5–max%），写回后读回校验。")
        self.pstate_available_label = self._label("正在读取 Pstate…", "hasee-subtitle", True)
        section.append(self.pstate_available_label)
        self.pstate_current_label = self._label("当前：尚未读取", "hasee-subtitle", True)
        section.append(self.pstate_current_label)

        controls = self._box(True, 8)
        self.pstate_controls = controls
        self.pstate_turbo = Gtk.Switch()
        self.pstate_turbo.set_valign(Gtk.Align.CENTER)
        self.pstate_turbo.set_halign(Gtk.Align.END)
        self.pstate_turbo.set_hexpand(True)
        self.pstate_turbo.set_tooltip_text("开启表示禁用 Turbo（no_turbo=1）")
        self.pstate_turbo.connect("notify::active", self._pstate_changed)
        controls.append(self._field_row("禁用 Turbo", self.pstate_turbo))

        max_box = self._box(False, 10)
        max_box.set_hexpand(True)
        self.pstate_max = Gtk.Scale.new_with_range(Gtk.Orientation.HORIZONTAL, 10, 100, 1)
        self.pstate_max.set_hexpand(True)
        self.pstate_max.set_digits(0)
        self.pstate_max.set_tooltip_text("max_perf_pct，安全下限 10%")
        self.pstate_max.connect("value-changed", self._pstate_changed)
        max_box.append(self.pstate_max)
        controls.append(self._field_row("最大性能 %", max_box))

        min_box = self._box(False, 10)
        min_box.set_hexpand(True)
        self.pstate_min = Gtk.Scale.new_with_range(Gtk.Orientation.HORIZONTAL, 5, 100, 1)
        self.pstate_min.set_hexpand(True)
        self.pstate_min.set_digits(0)
        self.pstate_min.set_tooltip_text("min_perf_pct，安全下限 5%，且不得高于最大值")
        self.pstate_min.connect("value-changed", self._pstate_changed)
        min_box.append(self.pstate_min)
        controls.append(self._field_row("最小性能 %", min_box))

        self.pstate_epp = Gtk.DropDown.new_from_strings([])
        self.pstate_epp.set_hexpand(True)
        self.pstate_epp.connect("notify::selected", lambda *_: self._pstate_changed())
        controls.append(self._field_row("EPP", self.pstate_epp))
        section.append(controls)

        self.pstate_preview_label = self._label("将写入：—", "hasee-subtitle", True)
        section.append(self.pstate_preview_label)
        self.pstate_presets_label = self._label("", "hasee-subtitle", True)
        section.append(self.pstate_presets_label)
        section.append(self._label(
            "安全说明：max 不能低于 10%，min 不能低于 5% 且不能高于 max；"
            "这些限制在界面与服务端各执行一次。若其他电源管理程序随后覆盖，"
            "状态页会反映实际读回值。", "hasee-subtitle", True))
        return section

    def _build_fan(self) -> Any:
        section = self._section("风扇控制", "模式与偏置只在应用后写入控制器。")
        self.fan_mode = self._dropdown([item[1] for item in FAN_MODES], "fan_mode")
        section.append(self._field_row("风扇模式", self.fan_mode))
        offset_box = self._box(False, 12)
        offset_box.set_hexpand(True)
        self.offset_scale = Gtk.Scale.new_with_range(Gtk.Orientation.HORIZONTAL, 0, 100, 1)
        self.offset_scale.set_hexpand(True)
        self.offset_scale.set_draw_value(False)
        self.offset_scale.set_tooltip_text("额外风量偏置 0–100%；拖动不会立即写入硬件")
        self.offset_scale.set_round_digits(0)
        self.offset_scale.connect("value-changed", self._offset_changed)
        offset_box.append(self.offset_scale)
        self.offset_value = self._label("0 %", "hasee-mono")
        self.offset_value.set_width_chars(5)
        offset_box.append(self.offset_value)
        section.append(self._field_row("额外风量偏置", offset_box))
        self.fan_state_label = self._label("当前模式：尚未读取 · 偏置：尚未设置", "hasee-subtitle", True)
        section.append(self.fan_state_label)
        section.append(self._label(
            "CNH5S 的 custom 自定义曲线模式已知会发散，因此此处不提供入口。"
            "请使用自动或固件预设模式。", "hasee-subtitle", True))
        return section

    def _build_led(self, page: Any) -> None:
        led = self._section("键盘灯光", "硬件无法读回真实颜色或亮度；下面显示上次应用的设置。")
        self.led_state_label = self._label("尚未设置", "hasee-subtitle", True)
        led.append(self.led_state_label)
        self.led_switch = Gtk.Switch()
        self.led_switch.set_valign(Gtk.Align.CENTER)
        self.led_switch.set_halign(Gtk.Align.END)
        self.led_switch.set_hexpand(True)
        self.led_switch.set_active(True)
        self.led_switch.connect("notify::active", lambda *_: self._mark_dirty("led"))
        led.append(self._field_row("键盘背光", self.led_switch))
        self.brightness = self._dropdown(["1 · 微光", "2 · 柔和", "3 · 明亮", "4 · 最亮"], "led")
        self.brightness.set_selected(2)
        led.append(self._field_row("亮度", self.brightness))
        self.led_mode = self._dropdown([item[1] for item in LED_MODES], "led")
        led.append(self._field_row("灯光效果", self.led_mode))

        color_box = self._box(False, 8)
        color_box.set_hexpand(True)
        self.color_entry = Gtk.Entry(text="#79B8E8")
        self.color_entry.set_placeholder_text("#RRGGBB")
        self.color_entry.set_max_length(7)
        self.color_entry.set_width_chars(10)
        self.color_entry.set_hexpand(True)
        self.color_entry.add_css_class("hasee-mono")
        self.color_entry.set_tooltip_text("静态颜色（HEX）；选择静态效果后应用")
        self.color_entry.connect("changed", self._color_changed)
        color_box.append(self.color_entry)
        self.color_button: Any = None
        if hasattr(Gtk, "ColorDialogButton") and hasattr(Gtk, "ColorDialog"):
            dialog = Gtk.ColorDialog(title="选择键盘灯光颜色", with_alpha=False)
            self.color_button = Gtk.ColorDialogButton(dialog=dialog)
            self.color_button.add_css_class("hasee-color-picker")
            self.color_button.set_tooltip_text("打开颜色选择器")
            self.color_button.set_rgba(_rgba_from_hex("#79B8E8"))
            self.color_button.connect("notify::rgba", self._color_button_changed)
            color_box.append(self.color_button)
        self.color_preview = Gtk.DrawingArea()
        self.color_preview.set_content_width(30)
        self.color_preview.set_content_height(30)
        self.color_preview.set_draw_func(self._draw_preview)
        color_box.append(self.color_preview)
        led.append(self._field_row("颜色", color_box))

        presets = self._box(False, 8)
        presets.set_halign(Gtk.Align.START)
        for name, color in COLOR_PRESETS:
            button = Gtk.Button()
            button.add_css_class("hasee-color")
            button.set_tooltip_text(f"{name} {color}")
            button.update_property([Gtk.AccessibleProperty.LABEL], [f"{name} {color}"])
            swatch = Gtk.DrawingArea()
            swatch.set_content_width(22)
            swatch.set_content_height(18)
            swatch.set_draw_func(self._draw_swatch, color)
            button.set_child(swatch)
            button.connect("clicked", lambda _button, value=color: self.color_entry.set_text(value))
            presets.append(button)
        led.append(self._field_row("预设颜色", presets))
        led.append(self._label(
            "HEX、颜色选择器与预设颜色用于静态模式。动态效果的支持取决于键盘硬件与固件，"
            "颜色由固件生成。", "hasee-subtitle", True))

        zones_expander = Gtk.Expander(label="分区颜色")
        zone_box = self._box(True, 8)
        zone_box.set_margin_top(10)
        zone_box.append(self._label(
            "仅用于支持三分区的 RGB 键盘。选择静态效果后，单独设置需要更改的区域。",
            "hasee-subtitle", True))
        self.zone_entries: dict[str, Any] = {}
        for key, label in ZONES:
            entry = Gtk.Entry()
            entry.set_placeholder_text("尚未设置 · #RRGGBB")
            entry.set_max_length(7)
            entry.set_hexpand(True)
            entry.add_css_class("hasee-mono")
            entry.connect("changed", lambda _entry, part=key: self._mark_dirty(f"zone_{part}"))
            self.zone_entries[key] = entry
            zone_box.append(self._field_row(label, entry))
        zones_expander.set_child(zone_box)
        led.append(zones_expander)
        page.append(led)

    # ------------------------------------------------------------------
    # Drawing and edit tracking
    # ------------------------------------------------------------------
    def _draw_swatch(self, area: Any, context: Any, width: int, height: int, color: str) -> None:
        rgb = _parse_color(color)
        context.set_source_rgb(*(value / 255 for value in rgb))
        context.arc(width / 2, height / 2, min(width, height) / 2 - 1, 0, 6.28318530718)
        context.fill_preserve()
        context.set_source_rgba(0, 0, 0, 0.15)
        context.set_line_width(1)
        context.stroke()

    def _draw_preview(self, area: Any, context: Any, width: int, height: int) -> None:
        try:
            color = _hex_color(_parse_color(self.color_entry.get_text())) or "#808080"
        except ValueError:
            color = "#808080"
        self._draw_swatch(area, context, width, height, color)

    def _performance_changed(self, button: Any, key: str) -> None:
        if button.get_active():
            self._selected_performance = key
            self._mark_dirty("performance")

    def _offset_changed(self, scale: Any) -> None:
        self.offset_value.set_text(f"{round(scale.get_value())} %")
        self._mark_dirty("fan_offset")

    def _pstate_changed(self, *_args: Any) -> None:
        if self._syncing_pstate or self._syncing:
            return
        maximum = round(self.pstate_max.get_value())
        if round(self.pstate_min.get_value()) > maximum:
            self._syncing_pstate = True
            try:
                self.pstate_min.set_value(maximum)
            finally:
                self._syncing_pstate = False
        self.pstate_min.get_adjustment().set_upper(maximum)
        self._update_pstate_preview()
        self._mark_dirty("pstate")

    def _color_changed(self, entry: Any) -> None:
        self.color_preview.queue_draw()
        entry.remove_css_class("error")
        if self.color_button is not None and not self._syncing_color:
            try:
                rgba = _rgba_from_hex(entry.get_text())
            except ValueError:
                pass
            else:
                self._syncing_color = True
                try:
                    self.color_button.set_rgba(rgba)
                finally:
                    self._syncing_color = False
        self._mark_dirty("led")

    def _color_button_changed(self, button: Any, _pspec: Any) -> None:
        if self._syncing_color or self._syncing:
            return
        text = _hex_from_rgba(button.get_rgba())
        self._syncing_color = True
        try:
            self.color_entry.set_text(text)
        finally:
            self._syncing_color = False
        self.color_preview.queue_draw()
        self._mark_dirty("led")

    def _mark_dirty(self, key: str) -> None:
        if self._syncing or self._closed:
            return
        self._dirty.add(key)
        self._update_actions()

    def _selected_epp(self) -> str | None:
        selected = self.pstate_epp.get_selected()
        if 0 <= selected < len(self._pstate_names):
            return self._pstate_names[selected]
        return None

    def _update_pstate_preview(self) -> None:
        if not self._pstate_available:
            return
        epp = self._selected_epp()
        turbo = "禁用" if self.pstate_turbo.get_active() else "允许"
        self.pstate_preview_label.set_text(
            f"将写入（服务端会再次钳位）：max {round(self.pstate_max.get_value())}% · "
            f"min {round(self.pstate_min.get_value())}% · Turbo {turbo}"
            + (f" · EPP {epp}" if epp else ""))

    def _update_actions(self) -> None:
        self.refresh_button.set_sensitive(not self._busy)
        self.apply_button.set_sensitive(bool(self._dirty) and self._available and not self._busy)
        for editor in self.editors:
            editor.set_sensitive(self._available and not self._applying)
        self.pstate_controls.set_sensitive(self._available and self._pstate_available and not self._applying)
        self.spinner.set_visible(self._busy)
        if self._busy:
            self.spinner.start()
        else:
            self.spinner.stop()
        if self._applying:
            self.pending_label.set_text("正在应用更改，请稍候…")
        elif self._dirty:
            self.pending_label.set_text(f"有 {len(self._dirty)} 项未应用的更改；后台刷新会保留你的选择。")
        else:
            self.pending_label.set_text("状态每 2.5 秒刷新；调整选项后，点击右上角“应用更改”。")

    # ------------------------------------------------------------------
    # Async plumbing: polling is independent from user actions
    # ------------------------------------------------------------------
    def _poll(self) -> bool:
        if self._closed:
            return GLib.SOURCE_REMOVE
        self._poll_status()
        return GLib.SOURCE_CONTINUE

    def _refresh(self) -> bool:
        self._poll_status()
        return GLib.SOURCE_REMOVE

    def _poll_status(self) -> None:
        if self._closed or self._poll_inflight or self._busy or self._applying:
            return
        self._poll_inflight = True

        def work() -> tuple[dict | None, str | None]:
            try:
                result = self.client.request("status")
                if not isinstance(result, dict):
                    raise ValueError("控制服务返回了无法识别的数据。")
                return result, None
            except Exception as exc:
                return None, str(exc) or type(exc).__name__

        def done(future: Any) -> None:
            if self._closed:
                return
            try:
                result, error = future.result()
            except Exception as exc:
                result, error = None, str(exc) or type(exc).__name__
            GLib.idle_add(self._poll_complete, result, error)

        self._poll_executor.submit(work).add_done_callback(done)

    def _poll_complete(self, result: dict | None, error: str | None) -> bool:
        if self._closed:
            return GLib.SOURCE_REMOVE
        self._poll_inflight = False
        self._initial_request_finished = True
        if error is not None:
            self._connection_error(error)
        elif result is not None:
            self._render_status(result)
        self._update_actions()
        if self.options.screenshot and not self.get_mapped():
            self.present()
        return GLib.SOURCE_REMOVE

    def _submit(self, operations: list[_Operation], applying: bool) -> None:
        if self._closed or self._busy:
            return
        self._busy = True
        self._applying = applying
        self._update_actions()

        def work() -> tuple[list[tuple[str, dict]], str | None]:
            results: list[tuple[str, dict]] = []
            try:
                for operation in operations:
                    result = self.client.request(operation.op, **operation.kwargs)
                    if not isinstance(result, dict):
                        raise ValueError("控制服务返回了无法识别的数据。")
                    results.append((operation.key, result))
                return results, None
            except Exception as exc:
                # ControlError and transport/parse errors must all become readable UI.
                return results, str(exc) or type(exc).__name__

        def done(future: Any) -> None:
            if not self._closed:
                results, error = future.result()
                GLib.idle_add(self._complete, results, error, applying)

        self._executor.submit(work).add_done_callback(done)

    def _complete(self, results: list[tuple[str, dict]], error: str | None, applying: bool) -> bool:
        if self._closed:
            return GLib.SOURCE_REMOVE
        self._busy = False
        self._applying = False
        self._initial_request_finished = True
        if applying:
            self._dirty.difference_update(key for key, _ in results)
        if results:
            self._render_status(results[-1][1])
        if error:
            if applying:
                partial = f"已确认完成 {len(results)} 项；其余选项已保留。\n" if results else "你的选项已保留。\n"
                self._feedback(f"应用失败。{partial}请先刷新确认当前状态；失败操作可能已部分生效。\n{error}", error=True)
            else:
                self._connection_error(error)
        elif applying:
            self._feedback(f"已应用 {len(results)} 项更改。")
        self._update_actions()
        if self.options.screenshot and not self.get_mapped():
            self.present()
        return GLib.SOURCE_REMOVE

    # ------------------------------------------------------------------
    # Rendering
    # ------------------------------------------------------------------
    def _feedback(self, message: str, error: bool = False) -> None:
        self.feedback_label.set_text(message)
        if error:
            self.feedback_label.add_css_class("error")
            self.scroller.get_vadjustment().set_value(0)
        else:
            self.feedback_label.remove_css_class("error")
        self.feedback_revealer.set_reveal_child(True)

    def _connection_error(self, error: str) -> None:
        self._available = False
        self.status_icon.set_from_icon_name("network-offline-symbolic")
        self.status_title.set_text("控制服务未连接")
        self.status_detail.set_text("请检查控制服务是否启动、内核模块是否加载，以及当前用户的服务访问权限。")
        self.updated_label.set_text("等待重连")
        self.diagnostic_label.set_text(error)
        self.diagnostic_revealer.set_reveal_child(True)
        self._render_sensors([])
        self.performance_label.set_text("当前模式：无法读取（未应用的选择会保留）")
        self.fan_state_label.set_text("当前风扇状态：无法读取")
        self.pstate_available_label.set_text("Pstate：控制服务未连接，无法读取。")
        self.pstate_controls.set_sensitive(False)
        if self._last_status:
            self.led_state_label.set_text("服务未连接；以下为上次应用设置的缓存，不代表当前灯光状态。")
        else:
            self.led_state_label.set_text("尚未设置 · 控制服务未连接，无法读取上次应用设置。")

    def _render_sensors(self, fans: list) -> None:
        for name, widgets in self.sensor_widgets.items():
            sensor = next((_mapping(fan) for fan in fans if str(_mapping(fan).get("name", "")).upper().startswith(name)), {})
            temperature = _numeric(sensor.get("temperature_c"))
            duty = _numeric(sensor.get("duty_percent"))
            rpm = _numeric(sensor.get("rpm_estimate"))
            tach = _numeric(sensor.get("tach"))
            widgets["temperature"].set_text(f"{temperature:g} °C" if temperature is not None else "— °C")
            widgets["duty"].set_text(f"风扇占空比：{duty:g} %" if duty is not None else "风扇占空比：— %")
            widgets["progress"].set_fraction(max(0, min(1, duty / 100)) if duty is not None else 0)
            widgets["rpm"].set_text(f"估计转速：{rpm:,.0f} RPM" if rpm is not None else "估计转速：— RPM")
            widgets["tach"].set_text(f"tach 原始值：{tach:g}" if tach is not None else "tach 原始值：—")

    def _render_status(self, status: dict) -> None:
        self._last_status = status
        self._available = status.get("available") is True
        demo = status.get("backend") == "demo" or self.options.demo
        self.status_icon.set_from_icon_name("applications-science-symbolic" if demo else "emblem-ok-symbolic" if self._available else "dialog-warning-symbolic")
        self.status_title.set_text("演示预览 · 未访问硬件" if demo else "控制服务已连接" if self._available else "硬件暂不可用")
        machine = status.get("machine") or "未识别机型"
        self.status_detail.set_text(f"{machine} · {'模拟状态，仅供预览' if demo else '普通用户会话'}")
        self.updated_label.set_text(datetime.now().strftime("%H:%M:%S"))
        warnings = status.get("warnings") or []
        diagnostics = [str(item) for item in warnings] if isinstance(warnings, list) else [str(warnings)]
        if status.get("error"):
            diagnostics.insert(0, str(status["error"]))
        if not self._available and not diagnostics:
            diagnostics.append("控制服务未发现受支持的硬件。请检查机型支持、DKMS 模块和设备权限。")
        self.diagnostic_label.set_text("\n".join(dict.fromkeys(diagnostics)))
        self.diagnostic_revealer.set_reveal_child(bool(diagnostics))
        performance = _mapping(status.get("performance"))
        fan = _mapping(status.get("fan"))
        led = _mapping(status.get("led"))
        fans = fan.get("fans")
        self._render_sensors(fans if isinstance(fans, list) else [])
        epp = performance.get("epp")
        epp_text = " / ".join(str(item) for item in epp) if isinstance(epp, list) and epp else "未提供"
        self.performance_label.set_text(f"当前模式：{_mode_label(performance.get('mode'), PERFORMANCE)} · EPP：{epp_text}")
        mode = fan.get("mode")
        fan_text = "自定义（已限制）" if mode == "custom" else _mode_label(mode, FAN_MODES)
        offset = _numeric(fan.get("offset_percent"))
        offset_text = f"上次应用偏置：{offset:g} %" if fan.get("offset_source") == "last_applied" and offset is not None else "偏置尚未设置（无法读回）"
        self.fan_state_label.set_text(f"当前模式：{fan_text} · {offset_text}")
        self._render_pstate(_mapping(status.get("pstate")))
        self._render_led_summary(led)
        self._syncing = True
        try:
            if "performance" not in self._dirty and performance.get("mode") in self.performance_buttons:
                self.performance_buttons[performance["mode"]].set_active(True)
                self._selected_performance = performance["mode"]
            if "fan_mode" not in self._dirty and mode in dict(FAN_MODES):
                self.fan_mode.set_selected([item[0] for item in FAN_MODES].index(mode))
            if "fan_offset" not in self._dirty and offset is not None:
                self.offset_scale.set_value(max(0, min(100, offset)))
            if "led" not in self._dirty and led.get("state_source") == "last_applied":
                if isinstance(led.get("enabled"), bool):
                    self.led_switch.set_active(led["enabled"])
                if isinstance(led.get("brightness"), int) and 1 <= led["brightness"] <= 4:
                    self.brightness.set_selected(led["brightness"] - 1)
                if _hex_color(led.get("color")):
                    self.color_entry.set_text(_hex_color(led["color"]))
                if led.get("mode") in dict(LED_MODES):
                    self.led_mode.set_selected([item[0] for item in LED_MODES].index(led["mode"]))
            zone_values = _mapping(led.get("zones"))
            for zone, entry in self.zone_entries.items():
                value = zone_values.get(zone)
                color = _hex_color(value.get("color")) if isinstance(value, dict) else _hex_color(value)
                if f"zone_{zone}" not in self._dirty:
                    entry.set_text(color or "")
            if "restore" not in self._dirty:
                self.restore_switch.set_active(status.get("restore_enabled") is True)
        finally:
            self._syncing = False
        self._update_actions()

    def _render_pstate(self, pstate: dict) -> None:
        available = pstate.get("available") is True
        self._pstate_available = available
        if not available:
            reason = pstate.get("reason") or "系统未启用 intel_pstate"
            self.pstate_available_label.set_text(f"不可用：{reason}")
            self.pstate_current_label.set_text("当前：无法读取")
            self.pstate_preview_label.set_text("将写入：—")
            self.pstate_controls.set_sensitive(False)
            return
        self.pstate_available_label.set_text(
            f"驱动 {pstate.get('driver')} · 状态 {pstate.get('status')} · "
            f"turbo_pct {pstate.get('turbo_pct') if pstate.get('turbo_pct') is not None else '—'}")
        epp_values = pstate.get("epp")
        epp_text = " / ".join(str(item) for item in epp_values) if isinstance(epp_values, list) and epp_values else "不支持"
        self.pstate_current_label.set_text(
            f"当前：max {pstate.get('max_perf_pct')}% · min {pstate.get('min_perf_pct')}% · "
            f"Turbo {'禁用' if pstate.get('no_turbo') else '允许'} · EPP {epp_text}")

        names = [name for name in pstate.get("epp_available", []) if isinstance(name, str)]
        self._syncing_pstate = True
        try:
            if names != self._pstate_names:
                self._pstate_names = names
                self.pstate_epp.set_model(Gtk.StringList.new([EPP_LABELS.get(name, name) for name in names]))
            if "pstate" not in self._dirty:
                self.pstate_turbo.set_active(bool(pstate.get("no_turbo")))
                self.pstate_max.set_value(max(10, min(100, int(pstate.get("max_perf_pct") or 100))))
                maximum = round(self.pstate_max.get_value())
                self.pstate_min.get_adjustment().set_upper(maximum)
                self.pstate_min.set_value(max(5, min(maximum, int(pstate.get("min_perf_pct") or 5))))
                current_epp = epp_values[0] if isinstance(epp_values, list) and len(epp_values) == 1 else None
                if current_epp in self._pstate_names:
                    self.pstate_epp.set_selected(self._pstate_names.index(current_epp))
        finally:
            self._syncing_pstate = False
        presets = _mapping(pstate.get("presets"))
        labels = []
        for mode, label in (("quiet", "静音"), ("powersave", "节能"),
                            ("entertainment", "娱乐"), ("performance", "性能")):
            preset = _mapping(presets.get(mode))
            if preset:
                labels.append(
                    f"{label} {preset.get('max_perf_pct')}/{preset.get('min_perf_pct')}"
                    f"/{'禁 Turbo' if preset.get('no_turbo') else 'Turbo'}/{preset.get('epp')}")
        self.pstate_presets_label.set_text("性能模式预设（max/min/Turbo/EPP）：" + "；".join(labels))
        self._update_pstate_preview()
        self.pstate_controls.set_sensitive(self._available and available and not self._applying)

    def _render_led_summary(self, led: dict) -> None:
        if led.get("state_source") != "last_applied":
            self.led_state_label.set_text("尚未设置 · 下方为待应用选项，不能代表真实灯光状态。")
            return
        parts = []
        if isinstance(led.get("enabled"), bool):
            parts.append("开启" if led["enabled"] else "关闭")
        if led.get("brightness") is not None:
            parts.append(f"亮度 {led['brightness']}/4")
        if _hex_color(led.get("color")):
            parts.append(_hex_color(led["color"]))
        if led.get("mode"):
            parts.append(_mode_label(led["mode"], LED_MODES))
        if led.get("zones"):
            parts.append("包含分区颜色")
        self.led_state_label.set_text("上次应用设置：" + (" · ".join(parts) or "部分设置已保存") + "（无硬件读回）")

    # ------------------------------------------------------------------
    # Apply
    # ------------------------------------------------------------------
    def _collect_operations(self) -> list[_Operation]:
        operations: list[_Operation] = []
        if "performance" in self._dirty:
            operations.append(_Operation("performance", "perf.set",
                                         dict(mode=self._selected_performance, no_os=False)))
        if "fan_mode" in self._dirty:
            operations.append(_Operation("fan_mode", "fan.mode",
                                         dict(mode=FAN_MODES[self.fan_mode.get_selected()][0])))
        if "pstate" in self._dirty and self._pstate_available:
            epp = self._selected_epp()
            args = {"no_turbo": self.pstate_turbo.get_active(),
                    "max_perf_pct": round(self.pstate_max.get_value()),
                    "min_perf_pct": round(self.pstate_min.get_value())}
            if epp:
                args["epp"] = epp
            operations.append(_Operation("pstate", "pstate.set", args))
        if "fan_offset" in self._dirty:
            operations.append(_Operation("fan_offset", "fan.offset",
                                         dict(percent=round(self.offset_scale.get_value()))))
        led_mode = LED_MODES[self.led_mode.get_selected()][0]
        dirty_zones = [zone for zone, _ in ZONES if f"zone_{zone}" in self._dirty]
        if dirty_zones and led_mode != "custom":
            raise ValueError("分区颜色需要静态效果。请先将“灯光效果”设为“静态 · 自定义颜色”。")
        if "led" in self._dirty:
            led_args = dict(enabled=self.led_switch.get_active(),
                            brightness=self.brightness.get_selected() + 1, mode=led_mode)
            if led_mode == "custom":
                try:
                    led_args["color"] = _parse_color(self.color_entry.get_text())
                except ValueError:
                    self.color_entry.add_css_class("error")
                    raise
            operations.append(_Operation("led", "led.set", led_args))
        elif dirty_zones:
            operations.append(_Operation("led_static", "led.set", dict(mode="custom")))
        for zone in dirty_zones:
            entry = self.zone_entries[zone]
            try:
                color = _parse_color(entry.get_text())
            except ValueError as exc:
                entry.add_css_class("error")
                name = dict(ZONES)[zone]
                raise ValueError(f"{name}：{exc}") from exc
            entry.remove_css_class("error")
            operations.append(_Operation(f"zone_{zone}", "led.zone", dict(zone=zone, color=color)))
        if "restore" in self._dirty:
            operations.append(_Operation("restore", "settings.restore",
                                         dict(enabled=self.restore_switch.get_active())))
        return operations

    def _apply(self, _button: Any = None) -> None:
        if self._busy or not self._available or not self._dirty:
            return
        try:
            operations = self._collect_operations()
        except (ValueError, IndexError) as exc:
            self._feedback(str(exc), error=True)
            return
        if not operations:
            self._dirty.clear()
            self._update_actions()
            return
        self.feedback_revealer.set_reveal_child(False)
        self._submit(operations, applying=True)

    # ------------------------------------------------------------------
    # Screenshot / smoke-test support
    # ------------------------------------------------------------------
    def _capture_screenshot(self) -> bool:
        if self._closed:
            return GLib.SOURCE_REMOVE
        self._screenshot_attempts += 1
        if (self.get_width() < 1 or not self.get_mapped() or self._busy or not self._initial_request_finished) and self._screenshot_attempts < 8:
            return GLib.SOURCE_CONTINUE
        if not self._screenshot_primed:
            self._screenshot_primed = True
            self.queue_draw()
            # A frame boundary after status hydration avoids capturing the
            # initial connecting/disabled state from the paintable's cache.
            self._screenshot_paintable.invalidate_contents()
            return GLib.SOURCE_CONTINUE
        try:
            gi.require_version("Graphene", "1.0")
            gi.require_version("Gsk", "4.0")
            from gi.repository import Graphene  # noqa: PLC0415

            width, height = self.get_width(), self.get_height()
            snapshot = Gtk.Snapshot()
            self._screenshot_paintable.snapshot(snapshot, float(width), float(height))
            node = snapshot.to_node()
            if node is None:
                raise RuntimeError("窗口尚未产生渲染节点")
            bounds = Graphene.Rect()
            bounds.init(0, 0, width, height)
            texture = self.get_renderer().render_texture(node, bounds)
            path = Path(self.options.screenshot).expanduser()
            path.parent.mkdir(parents=True, exist_ok=True)
            if not texture.save_to_png(str(path)):
                raise RuntimeError("PNG 保存失败")
            self._screenshot_done = True
            print(f"已保存界面预览：{path}")
        except Exception as exc:
            self.exit_code = 1
            print(f"无法保存界面预览：{exc}", file=sys.stderr)
        self._screenshot_source = 0
        return GLib.SOURCE_REMOVE

    def _finish_smoke(self) -> bool:
        if self.options.screenshot and not self._screenshot_done and self._screenshot_source:
            return GLib.SOURCE_CONTINUE
        self._smoke_source = 0
        print("GTK4 GUI smoke test: OK")
        self.close()
        return GLib.SOURCE_REMOVE

    def _on_close(self, _window: Any) -> bool:
        self._closed = True
        for source in (self._poll_source, self._screenshot_source, self._smoke_source):
            if source:
                GLib.source_remove(source)
        self._poll_source = self._screenshot_source = self._smoke_source = 0
        self._executor.shutdown(wait=False, cancel_futures=True)
        self._poll_executor.shutdown(wait=False, cancel_futures=True)
        return False


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description="神舟控制中心 · 原生 GTK4 性能、风扇与键盘灯光设置")
    parser.add_argument("--demo", action="store_true", help="独立演示模式，不连接服务或访问硬件")
    parser.add_argument("--socket", "--socket-path", dest="socket_path", help="指定控制服务 socket")
    parser.add_argument("--smoke-test", action="store_true", help="构建并显示界面后自动退出（无头环境需 Xvfb 或 compositor）")
    parser.add_argument("--screenshot", metavar="PATH", help="保存当前窗口为 PNG，可与 --demo --smoke-test 配合")
    options = parser.parse_args(argv)
    if hasattr(os, "geteuid") and os.geteuid() == 0 and not options.demo:
        print("请以普通用户启动神舟控制中心，不要使用 sudo。硬件权限由后台控制服务管理；独立预览可使用 --demo。", file=sys.stderr)
        return 2
    if _GTK_ERROR is not None:
        print(f"无法加载 GTK4/PyGObject：{_GTK_ERROR}。请安装 GTK4 与 Python GObject 绑定。", file=sys.stderr)
        return 2
    if options.smoke_test:
        os.environ.setdefault("GSK_RENDERER", "cairo")
    if not Gtk.init_check() or Gdk.Display.get_default() is None:
        print("无法连接图形显示。请在桌面会话中启动；无头验证请通过 Xvfb 或 compositor 运行 --demo --smoke-test。", file=sys.stderr)
        return 2
    try:
        from .client import ControlClient, ControlError
    except ImportError as exc:
        print(f"无法加载控制服务客户端：{exc}", file=sys.stderr)
        return 2
    try:
        client = ControlClient(demo=options.demo, socket_path=options.socket_path)
    except ControlError as exc:
        print(f"无法创建控制服务客户端：{exc}", file=sys.stderr)
        return 2
    Gtk.Window.set_default_icon_name("org.reahasee.ControlCenter")
    application = Gtk.Application(application_id="org.reahasee.ControlCenter", flags=Gio.ApplicationFlags.NON_UNIQUE)
    window: ControlWindow | None = None
    startup_error: Exception | None = None

    def activate(app: Any) -> None:
        nonlocal window, startup_error
        try:
            if window is None:
                window = ControlWindow(app, client, options)
            if not options.screenshot or window._initial_request_finished:
                window.present()
        except Exception as exc:
            startup_error = exc
            print(f"无法创建 GTK4 界面：{exc}", file=sys.stderr)
            app.quit()

    application.connect("activate", activate)
    result = application.run(["hasee-control-center"])
    if startup_error is not None:
        return 2
    return window.exit_code if window is not None and window.exit_code else result


if __name__ == "__main__":
    raise SystemExit(main())
