#!/usr/bin/env python3
"""Display-dependent GUI integration check; never accesses hardware.

Run from the project root:
    PYTHONPATH=python GSK_RENDERER=cairo python3 tests/gui_smoke.py
    PYTHONPATH=python GTK_THEME=Adwaita python3 tests/gui_smoke.py --screenshot-led docs/gui-led.png

For a headless system, run either command through xvfb-run -a (or a headless
Wayland compositor). This script is deliberately outside unittest discovery.
"""

from argparse import ArgumentParser, Namespace
import sys

from hasee_control.client import ControlClient, ControlError
from hasee_control.gui import (
    ControlWindow, FAN_MODES, Gio, GLib, Gdk, Gtk, LED_MODES, PERFORMANCE, ZONES,
)


class RecordingClient:
    def __init__(self):
        self.backend = ControlClient(demo=True)
        self.calls = []
        self.fail = False

    def request(self, op, **kwargs):
        self.calls.append((op, kwargs))
        if self.fail:
            raise ControlError("验证用：控制服务暂不可用", "unavailable")
        return self.backend.request(op, **kwargs)


def descendants(widget):
    child = widget.get_first_child()
    while child is not None:
        yield child
        yield from descendants(child)
        child = child.get_next_sibling()


def main():
    parser = ArgumentParser(description=__doc__)
    parser.add_argument("--screenshot-led", metavar="PATH")
    args = parser.parse_args()
    if Gtk is None or not Gtk.init_check() or Gdk.Display.get_default() is None:
        print("GUI validation requires GTK4/PyGObject and a display (for example xvfb-run -a).", file=sys.stderr)
        return 2
    client = RecordingClient()
    application = Gtk.Application(
        application_id="org.reahasee.ControlCenter.Validation",
        flags=Gio.ApplicationFlags.NON_UNIQUE,
    )
    windows, failures = [], []

    def fail(exc):
        failures.append(str(exc))
        print(f"GUI behavior validation FAILED: {exc!r}", file=sys.stderr)
        if windows:
            windows[0].close()
        application.quit()

    def schedule(callback, delay=300):
        def run():
            try:
                if windows[0]._busy or windows[0]._poll_inflight:
                    return GLib.SOURCE_CONTINUE
                callback()
            except Exception as exc:
                fail(exc)
            return GLib.SOURCE_REMOVE
        GLib.timeout_add(delay, run)

    def initial_state_and_edit():
        window = windows[0]
        assert window._available, window.diagnostic_label.get_text()
        assert "尚未设置" in window.led_state_label.get_text()
        assert window.sensor_widgets["CPU"]["temperature"].get_text() == "43 °C"
        window.performance_buttons["performance"].set_active(True)
        window.offset_scale.set_value(42)
        window.color_entry.set_text("#AABBCC")
        assert window.color_button is not None, "GTK4 color picker is unavailable"
        window.color_button.set_rgba(window.color_button.get_rgba())  # exercise notify path
        window.restore_switch.set_active(True)
        assert all(op == "status" for op, _ in client.calls), "Editing wrote to the backend"
        window._render_status(client.backend.request("status"))
        assert window.color_entry.get_text() == "#AABBCC", "Refresh lost pending color"
        assert window.offset_scale.get_value() == 42, "Refresh lost pending offset"
        assert window.performance_buttons["performance"].get_active(), "Refresh lost pending mode"
        assert not window.spinner.get_visible(), "Idle spinner must be hidden"
        # Simulate a status poll in flight; Apply must still react on the first click.
        window._poll_inflight = True
        window._apply()
        assert window._busy, "Apply was swallowed by an in-flight poll"
        assert window.spinner.get_visible(), "Action spinner should be visible while applying"
        window._poll_inflight = False
        schedule(applied_and_all_controls)

    def applied_and_all_controls():
        window = windows[0]
        assert not window._dirty, (window._dirty, window.feedback_label.get_text())
        ops = [op for op, _ in client.calls if op != "status"]
        assert ops == ["perf.set", "fan.offset", "led.set", "settings.restore"], ops
        assert "上次应用设置" in window.led_state_label.get_text()
        assert "#AABBCC" in window.led_state_label.get_text()

        def validate_generated():
            for operation in window._collect_operations():
                client.backend.request(operation.op, **operation.kwargs)
            window._dirty.clear()

        for mode, *_ in PERFORMANCE:
            window.performance_buttons[mode].set_active(True)
            validate_generated()
        for index, _ in enumerate(FAN_MODES):
            window.fan_mode.set_selected(index)
            validate_generated()
        for value in (0, 100):
            window.offset_scale.set_value(value)
            validate_generated()
        assert window._pstate_available, "Demo status should expose Pstate"
        window.pstate_max.set_value(75)
        window.pstate_min.set_value(15)
        window.pstate_turbo.set_active(True)
        window.pstate_epp.set_selected(2)
        validate_generated()
        for maximum in (10, 100):
            window.pstate_max.set_value(maximum)
            validate_generated()
        for minimum in (5, 100):
            window.pstate_min.set_value(minimum)
            validate_generated()
        for index in range(len(window._pstate_names)):
            window.pstate_epp.set_selected(index)
            validate_generated()
        for enabled in (False, True):
            window.pstate_turbo.set_active(enabled)
            validate_generated()
        for index, (mode, _) in enumerate(LED_MODES):
            window.led_mode.set_selected(index)
            window.led_switch.set_active(index % 2 == 0)
            window._mark_dirty("led")
            operations = window._collect_operations()
            if mode != "custom":
                assert all("color" not in op.kwargs for op in operations if op.op == "led.set"), mode
            validate_generated()
        for index in range(4):
            window.brightness.set_selected(index)
            window._mark_dirty("led")
            validate_generated()
        window.led_mode.set_selected(0)
        for zone, _ in ZONES:
            window.zone_entries[zone].set_text("#112233")
        validate_generated()
        for value in (False, True):
            window.restore_switch.set_active(value)
            window._mark_dirty("restore")
            validate_generated()
        print("All performance/fan/LED effects/brightness/toggle/zones/restore requests: OK")
        window.color_entry.set_text("#DDCCAA")
        client.fail = True
        window._apply()
        schedule(failed_apply)

    def failed_apply():
        window = windows[0]
        assert "led" in window._dirty
        assert window.color_entry.get_text() == "#DDCCAA"
        assert "应用失败" in window.feedback_label.get_text()
        assert "先刷新确认" in window.feedback_label.get_text()
        window._refresh()
        schedule(offline)

    def offline():
        window = windows[0]
        assert not window._available
        assert "未连接" in window.status_title.get_text()
        assert "验证用" in window.diagnostic_label.get_text()
        assert window.sensor_widgets["CPU"]["temperature"].get_text() == "— °C"
        assert window.color_entry.get_text() == "#DDCCAA"
        assert not window.apply_button.get_sensitive()
        missing = client.backend.request("status")
        missing.update(available=False, backend="hardware", error="未发现测试硬件")
        missing["fan"] = dict(missing["fan"], fans=[])
        window._render_status(missing)
        window._update_actions()
        assert "未发现测试硬件" in window.diagnostic_label.get_text(), window.diagnostic_label.get_text()
        assert not window.apply_button.get_sensitive()
        print("GUI behavior validation: OK (deferred writes, pending edits, asynchronous apply, retained failures, offline/missing hardware diagnostics)")
        if args.screenshot_led:
            client.fail = False
            client.backend.request("led.set", enabled=True, brightness=3, color=[121, 184, 232], mode="custom")
            for zone, rgb in (("left", [236, 150, 150]), ("mid", [133, 204, 177]), ("right", [181, 160, 224])):
                client.backend.request("led.zone", zone=zone, color=rgb)
            window._dirty.clear()
            window._render_status(client.backend.request("status"))
            window._update_actions()
            window.stack.set_visible_child_name("led")
            window.feedback_revealer.set_reveal_child(False)
            for widget in descendants(window):
                if isinstance(widget, Gtk.Expander):
                    widget.set_expanded(True)
            schedule(scroll_for_preview, 350)
        else:
            window.close()

    def scroll_for_preview():
        window = windows[0]
        adjustment = window.led_scroller.get_vadjustment()
        adjustment.set_value(adjustment.get_upper() - adjustment.get_page_size())
        # Re-map once so suspended Wayland windows receive a fresh complete frame.
        window.set_visible(False)
        window.options.screenshot = args.screenshot_led
        window._screenshot_paintable = Gtk.WidgetPaintable.new(window)
        window._screenshot_primed = False
        window._screenshot_attempts = 0
        window.present()

        def capture():
            again = window._capture_screenshot()
            if not again:
                if not window._screenshot_done:
                    failures.append("LED screenshot failed")
                window.close()
            return again

        window._screenshot_source = GLib.timeout_add(1000, capture)

    def activate(app):
        window = ControlWindow(app, client, Namespace(demo=True, screenshot=None, smoke_test=False))
        windows.append(window)
        GLib.source_remove(window._poll_source)
        window._poll_source = 0
        window.present()
        schedule(initial_state_and_edit, 800)

    def timed_out():
        fail(RuntimeError("GUI validation exceeded 15 seconds"))
        return GLib.SOURCE_REMOVE

    application.connect("activate", activate)
    GLib.timeout_add(15000, timed_out)
    application.run(["hasee-gui-validation"])
    return 1 if failures else 0


if __name__ == "__main__":
    raise SystemExit(main())
