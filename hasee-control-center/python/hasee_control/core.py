"""Privileged operations; this module accepts structured values, never shell text."""
import copy
import json
import logging
import math
import os
from pathlib import Path
import platform
import struct
import tempfile

from . import __version__
from .protocol import ControlError, FAN_MODES, FAN_RAW, PERF_MODES, ZONES, validate

LOG = logging.getLogger(__name__)
LED_WORDS = {"random": 0x70000000, "dance": 0x80000000, "tempo": 0x90000000,
             "flash": 0xA0000000, "wave": 0xB0000000, "cycle": 0x33000000, "breath": 0x1002A000}

# Intel Pstate safety envelope.  The service always clamps user input into
# these absolute bounds and additionally enforces min_perf_pct <= max_perf_pct.
PSTATE_MIN = 5
PSTATE_MAX_MIN = 100
PSTATE_MAX_MIN_PCT = 10
PSTATE_EPP_ORDER = ("performance", "balance_performance", "balance_power", "power", "default")
PSTATE_PRESETS = {
    # mode: (no_turbo, min_perf_pct, max_perf_pct, epp)
    "quiet": (True, 5, 40, "power"),
    "powersave": (True, 8, 60, "power"),
    "entertainment": (False, 10, 90, "balance_performance"),
    "performance": (False, 20, 100, "performance"),
}
DEFAULT_STATE = {"schema": 1, "restore_enabled": False, "performance": None, "performance_no_os": False,
                 "fan_mode": None, "fan_offset": None, "led": {}, "pstate_custom": None}



class StateStore:
    def __init__(self, path=None):
        self.path = Path(path) if path else None
        self.data = copy.deepcopy(DEFAULT_STATE)
        self.warning = None
        if self.path and self.path.exists():
            try:
                if self.path.is_symlink() or self.path.stat().st_size > 16384:
                    raise ValueError("状态文件不安全或过大")
                loaded = json.loads(self.path.read_text())
                if not isinstance(loaded, dict) or loaded.get("schema") != 1:
                    raise ValueError("不支持的状态文件版本")
                for key in DEFAULT_STATE:
                    if key in loaded:
                        self.data[key] = loaded[key]
                self._validate()
            except (OSError, ValueError, TypeError, ControlError) as exc:
                self.data = copy.deepcopy(DEFAULT_STATE)
                self.warning = f"保存的设置无效，未自动应用：{exc}"
                LOG.warning(self.warning)

    def _validate(self):
        validate("settings.restore", {"enabled": self.data["restore_enabled"]})
        validate("perf.set", {"mode": "quiet", "no_os": self.data["performance_no_os"]})
        if self.data["performance"] is not None:
            validate("perf.set", {"mode": self.data["performance"]})
        if self.data["fan_mode"] is not None:
            validate("fan.mode", {"mode": self.data["fan_mode"]})
        if self.data["fan_offset"] is not None:
            validate("fan.offset", {"percent": self.data["fan_offset"]})
        led = self.data["led"]
        if not isinstance(led, dict) or led.keys() - {"enabled", "brightness", "color", "mode", "zones"}:
            raise ValueError("无效的灯光状态")
        base = {k: v for k, v in led.items() if k != "zones"}
        if base:
            validate("led.set", base)
        zones = led.get("zones", {})
        if not isinstance(zones, dict):
            raise ValueError("无效的灯光分区")
        for zone, rgb in zones.items():
            validate("led.zone", {"zone": zone, "color": rgb})
        custom = self.data.get("pstate_custom")
        if custom is not None:
            if not isinstance(custom, dict) or custom.keys() - {"no_turbo", "max_perf_pct", "min_perf_pct", "epp"}:
                raise ValueError("无效的 Pstate 保存设置")
            validate("pstate.set", custom)

    def save(self):
        if not self.path:
            return
        # Parent is a daemon-owned directory, not caller-controlled IPC input.
        self.path.parent.mkdir(mode=0o700, parents=True, exist_ok=True)
        if self.path.parent.is_symlink():
            raise ControlError("状态目录不能是符号链接", "storage")
        fd, name = tempfile.mkstemp(prefix=".state-", dir=self.path.parent)
        try:
            with os.fdopen(fd, "w") as stream:
                json.dump(self.data, stream, ensure_ascii=False, indent=2)
                stream.write("\n")
                stream.flush()
                os.fsync(stream.fileno())
            os.replace(name, self.path)
            directory = os.open(self.path.parent, os.O_DIRECTORY)
            try:
                os.fsync(directory)
            finally:
                os.close(directory)
        except OSError as exc:
            raise ControlError(f"操作可能已生效，但保存设置失败：{exc.strerror}", "storage") from exc
        finally:
            leftover = Path(name)
            if leftover.exists():
                leftover.unlink()


class ControlCore:
    def __init__(self, transport, store=None, sysfs=Path("/sys/devices/system/cpu/cpufreq")):
        self.transport = transport
        self.store = store or StateStore()
        self.sysfs = Path(sysfs)
        self.warnings = []
        self.applied_led = False
        self.applied_offset = False

    def _scmd(self, sub, value):
        self.transport.call(121, (sub << 24) | value)

    def _ec_read(self, command, data=0):
        _, result = self.transport.call(4, 1 | (data << 8), bytes([0, 0, command, 0]))
        if len(result) < 6:
            raise ControlError("EC 读回数据过短", "hardware")
        return result[2]

    def _tables(self, conf):
        return [[[conf[16 + f * 8 + p * 2], conf[17 + f * 8 + p * 2]] for p in range(4)] for f in range(3)]

    def _epp_paths(self):
        return sorted(self.sysfs.glob("policy*/energy_performance_preference"))

    def _epp_status(self):
        if self.transport.demo:
            return list(self.transport.pstate["epp"])
        values = set()
        for path in self._epp_paths():
            try:
                values.add(path.read_text().strip())
            except OSError:
                pass
        return sorted(values)

    def _write_epp(self, name):
        if self.transport.demo:
            self.transport.pstate["epp"] = [name]
            return 0
        paths = self._epp_paths()
        if not paths:
            self.warnings.append("系统没有可写的 EPP 策略")
            return 0
        applied = 0
        for path in paths:
            available = path.with_name("energy_performance_available_preferences")
            try:
                available_values = available.read_text().split() if available.exists() else [name]
            except OSError:
                available_values = [name]
            if name not in available_values:
                self.warnings.append(f"{path.parent.name} 不支持 EPP {name}")
                continue
            try:
                path.write_text(name + "\n")
                applied += 1
            except OSError as exc:
                self.warnings.append(f"{path.parent.name} EPP 写入失败：{exc.strerror}")
        if applied and applied < len(paths):
            self.warnings.append(f"EPP 仅写入 {applied}/{len(paths)} 个 CPU 策略")
        return applied

    @staticmethod
    def _read_int(path):
        try:
            return int(Path(path).read_text().strip())
        except (OSError, ValueError):
            return None

    def _pstate_current(self):
        if self.transport.demo:
            demo = self.transport.pstate
            return {key: copy.deepcopy(demo[key]) for key in (
                "no_turbo", "max_perf_pct", "min_perf_pct", "turbo_pct",
                "status", "driver", "epp_available")} | {"available": True}
        root = Path("/sys/devices/system/cpu/intel_pstate")
        if not root.is_dir():
            return {"available": False, "reason": "未找到 intel_pstate；系统可能使用 AMD pstate 或被动调频"}
        no_turbo = self._read_int(root / "no_turbo")
        max_pct = self._read_int(root / "max_perf_pct")
        min_pct = self._read_int(root / "min_perf_pct")
        if None in (no_turbo, max_pct, min_pct):
            return {"available": False, "reason": "intel_pstate 控制文件不可读"}
        driver = "intel_pstate"
        try:
            driver = (self.sysfs / "policy0" / "scaling_driver").read_text().strip()
        except OSError:
            pass
        epp_available = []
        try:
            epp_available = (self.sysfs / "policy0" /
                             "energy_performance_available_preferences").read_text().split()
        except OSError:
            pass
        return {"available": True, "no_turbo": bool(no_turbo),
                "max_perf_pct": max_pct, "min_perf_pct": min_pct,
                "turbo_pct": self._read_int(root / "turbo_pct"),
                "status": (root / "status").read_text().strip()
                if (root / "status").exists() else "unknown",
                "driver": driver, "epp_available": epp_available}

    @staticmethod
    def _order_epp(values):
        unique = list(dict.fromkeys(values))
        return sorted(unique, key=lambda item: (
            PSTATE_EPP_ORDER.index(item) if item in PSTATE_EPP_ORDER else len(PSTATE_EPP_ORDER), item))

    def pstate_status(self):
        current = self._pstate_current()
        result = {
            "available": bool(current.get("available")),
            "reason": current.get("reason"),
            "driver": current.get("driver", "intel_pstate"),
            "status": current.get("status", "unknown"),
            "no_turbo": current.get("no_turbo"),
            "max_perf_pct": current.get("max_perf_pct"),
            "min_perf_pct": current.get("min_perf_pct"),
            "turbo_pct": current.get("turbo_pct"),
            "epp": self._epp_status(),
            "epp_available": self._order_epp(current.get("epp_available", [])),
            "safety": {"min_perf_pct": [PSTATE_MIN, PSTATE_MAX_MIN],
                       "max_perf_pct": [PSTATE_MAX_MIN_PCT, 100]},
            "presets": {mode: {"no_turbo": preset[0], "min_perf_pct": preset[1],
                                "max_perf_pct": preset[2], "epp": preset[3]}
                        for mode, preset in PSTATE_PRESETS.items()},
            "custom": copy.deepcopy(self.store.data.get("pstate_custom")),
        }
        return result

    def _clamp_pstate(self, args, current):
        if not current.get("available"):
            raise ControlError(current.get("reason") or "Intel Pstate 不可用", "unsupported")
        requested_max = args.get("max_perf_pct", current["max_perf_pct"])
        max_pct = max(PSTATE_MAX_MIN_PCT, min(100, int(requested_max)))
        requested_min = args.get("min_perf_pct", current["min_perf_pct"])
        min_pct = max(PSTATE_MIN, min(max_pct, int(requested_min)))
        no_turbo = bool(args.get("no_turbo", current["no_turbo"]))
        epp = args.get("epp")
        if epp is not None and epp not in current.get("epp_available", []):
            raise ControlError(f"EPP {epp} 在当前系统不可用", "unsupported")
        clamped = {}
        if "max_perf_pct" in args and max_pct != args["max_perf_pct"]:
            clamped["max_perf_pct"] = max_pct
        if min_pct != args.get("min_perf_pct", current["min_perf_pct"]):
            clamped["min_perf_pct"] = min_pct
        return {"no_turbo": no_turbo, "max_perf_pct": max_pct,
                "min_perf_pct": min_pct, "epp": epp}, clamped

    def pstate_preview(self, args):
        current = self._pstate_current()
        if not current.get("available"):
            return {"available": False, "reason": current.get("reason"),
                    "current": None, "target": None, "clamped": {}}
        target, clamped = self._clamp_pstate(args, current)
        visible = {key: current[key] for key in (
            "no_turbo", "max_perf_pct", "min_perf_pct", "turbo_pct", "status", "driver")}
        return {"available": True, "current": visible, "target": target,
                "clamped": clamped, "safety": self.pstate_status()["safety"]}

    def _pstate_write(self, target, current=None):
        if self.transport.demo:
            demo = self.transport.pstate
            demo.update({"no_turbo": target["no_turbo"],
                         "max_perf_pct": target["max_perf_pct"],
                         "min_perf_pct": target["min_perf_pct"]})
            if target.get("epp"):
                demo["epp"] = [target["epp"]]
            return dict(target)
        root = Path("/sys/devices/system/cpu/intel_pstate")
        current = current or self._pstate_current()
        if not current.get("available"):
            raise ControlError(current.get("reason") or "Intel Pstate 不可用", "unsupported")

        def write(name, value):
            try:
                (root / name).write_text(f"{value}\n")
            except OSError as exc:
                raise ControlError(f"Pstate {name} 写入失败：{exc.strerror}", "hardware") from exc

        if target["no_turbo"] != current["no_turbo"]:
            write("no_turbo", 1 if target["no_turbo"] else 0)
        want_min, want_max = target["min_perf_pct"], target["max_perf_pct"]
        cur_min, cur_max = current["min_perf_pct"], current["max_perf_pct"]
        # intel_pstate rejects max < min, so lower min first when shrinking the
        # ceiling, and raise max first when lifting the floor.
        if want_min > cur_max:
            write("max_perf_pct", want_max)
            write("min_perf_pct", want_min)
        elif want_max < cur_min:
            write("min_perf_pct", want_min)
            write("max_perf_pct", want_max)
        else:
            write("min_perf_pct", want_min)
            write("max_perf_pct", want_max)
        if target.get("epp"):
            self._write_epp(target["epp"])
        after = self._pstate_current()
        effective = dict(target)
        if after.get("available"):
            # The kernel may enforce a platform floor (this CNH5S reports 17%
            # even when 5–15% is written).  Treat that as an effective clamp,
            # not a failed write; surface it as a warning and persist what the
            # hardware actually accepted.
            changes = []
            for key in ("no_turbo", "max_perf_pct", "min_perf_pct"):
                value = after.get(key)
                if value is None:
                    continue
                effective[key] = value
                if value != target[key]:
                    changes.append(f"{key} {target[key]}→{value}")
            if changes:
                self.warnings.append("内核/固件进一步调整了 Pstate：" + "，".join(changes))
            epp_values = self._epp_status()
            if target.get("epp"):
                if epp_values and (len(epp_values) != 1 or epp_values[0] != target["epp"]):
                    self.warnings.append(f"EPP 读回为 {'/'.join(epp_values)}（请求 {target['epp']}）")
                effective["epp"] = epp_values[0] if len(epp_values) == 1 else target["epp"]
        return effective

    def _apply_pstate_preset(self, mode):
        preset = PSTATE_PRESETS.get(mode)
        if preset is None:
            return
        no_turbo, min_pct, max_pct, epp = preset
        target = {"no_turbo": no_turbo, "min_perf_pct": min_pct,
                  "max_perf_pct": max_pct, "epp": epp}
        try:
            current = self._pstate_current()
            if not current.get("available"):
                return
            if epp not in current.get("epp_available", []):
                target["epp"] = None
                self.warnings.append(f"当前系统不支持 EPP {epp}；仅覆写 Pstate 百分比")
            self._pstate_write(target, current)
        except ControlError as exc:
            self.warnings.append(f"性能模式已设置，但 Pstate 预设未完全应用：{exc}")


    def status(self):
        saved_led = self.store.data["led"]
        led = {"keyboard_type": None, "hardware_readback": False,
               "state_source": "last_applied" if saved_led else "unknown",
               "applied_this_session": self.applied_led,
               "enabled": None, "brightness": None, "color": None, "mode": None, "zones": {}}
        led.update(copy.deepcopy(saved_led))
        warnings = list(self.warnings)
        if self.store.warning:
            warnings.append(self.store.warning)
        result = {"version": __version__, "available": False,
                  "backend": "demo" if self.transport.demo else "hardware",
                  "machine": "HASEE CNH5S · 演示" if self.transport.demo else platform.node(),
                  "error": None, "performance": {"mode": None, "epp": self._epp_status(),
                                                   "saved": self.store.data["performance"]},
                  "fan": {"mode": None, "mode_raw": None, "fans": [],
                          "offset_percent": self.store.data["fan_offset"],
                          "offset_source": "last_applied" if self.store.data["fan_offset"] is not None else "unknown",
                          "applied_this_session": self.applied_offset},
                  "led": led, "restore_enabled": self.store.data["restore_enabled"],
                  "pstate": self.pstate_status(), "warnings": warnings}
        try:
            conf = self.transport.package(13, 40)
            tele = self.transport.package(12, 25)
            count = conf[12]
            if count not in {1, 2, 3}:
                raise ControlError(f"固件返回不受支持的风扇数量 {count}", "unsupported")
            result["available"] = True
            result["led"]["keyboard_type"] = conf[15]
            result["fan"].update(mode=FAN_RAW.get(conf[14], "unknown"), mode_raw=conf[14])
            tables = self._tables(conf)
            for i in range(count):
                tach = int.from_bytes(tele[2 + i * 2:4 + i * 2], "big")
                result["fan"]["fans"].append({"name": ["CPU", "GPU", "FAN3"][i],
                    "temperature_c": tele[18 + i * 3], "duty_percent": (tele[16 + i * 3] * 100 + 127) // 255,
                    "tach": tach, "rpm_estimate": (1000000 + tach // 2) // tach if tach else 0, "curve": tables[i]})
            try:
                mode = self._ec_read(0xD8)
                if mode > 3:
                    raise ControlError(f"固件返回未知性能模式 {mode}", "hardware")
                result["performance"]["mode"] = ["entertainment", "performance", "quiet", "powersave"][mode]
            except ControlError as exc:
                warnings.append(str(exc))
        except ControlError as exc:
            result["error"] = str(exc)
        if self.transport.demo:
            warnings.insert(0, "演示模式：所有状态与操作均在内存中模拟，不访问硬件")
        return result

    def _led_set(self, args):
        old = self.store.data["led"]
        effective = copy.deepcopy(old)
        effective.update(args)
        if "enabled" not in args and any(k in args for k in ("color", "brightness", "mode")):
            effective["enabled"] = True
        # Explicit color selects static mode and removes obsolete zone overrides.
        if "color" in args:
            effective["mode"] = args.get("mode", "custom")
            effective.pop("zones", None)
        if args.get("mode") == "all":
            effective["color"] = [255, 255, 255]
            effective.pop("zones", None)
        elif args.get("mode") in LED_WORDS:
            effective.pop("color", None)
            effective.pop("zones", None)
        elif args.get("mode") == "custom" and "color" not in effective:
            effective["color"] = [255, 255, 255]
        # A fresh operation must not fabricate unknown hardware color or effects.
        if effective.get("enabled", True):
            self.transport.call(103, 0xE0071000)
            if "color" in effective:
                rgb = effective["color"]
                for zone in range(3):
                    self.transport.call(103, ((0xF0 + zone) << 24) | (rgb[2] << 16) | (rgb[0] << 8) | rgb[1])
            for zone, rgb in effective.get("zones", {}).items():
                self.transport.call(103, ((0xF0 + ZONES[zone]) << 24) | (rgb[2] << 16) | (rgb[0] << 8) | rgb[1])
            if effective.get("mode") in LED_WORDS:
                self.transport.call(103, LED_WORDS[effective["mode"]])
            level = effective.get("brightness", 2)
            self.transport.call(103, 0xF4000000 | [0, 47, 95, 143, 191][level])
            effective["enabled"] = True
            effective["brightness"] = level
        else:
            self.transport.call(103, 0xF4000000)
        self.store.data["led"] = effective
        self.applied_led = True

    def _write_tables(self, tables, conf):
        current = self._tables(conf)
        for i, table in enumerate(tables):
            if i >= conf[12]:
                if table != current[i]:
                    raise ControlError("不能修改不存在的风扇槽位", "invalid")
                continue
            if table[0] != current[i][0] or table[3] != current[i][3]:
                raise ControlError("固件固定首尾曲线点；备份必须匹配当前硬件", "invalid")
            if any(table[p][0] >= table[p + 1][0] or table[p][1] > table[p + 1][1] for p in range(3)):
                raise ControlError("四个温度必须严格递增，占空比不能下降", "invalid")
        payload = bytearray(32)
        for i, table in enumerate(tables):
            payload[2 + i * 4:6 + i * 4] = bytes(table[1] + table[2])
            for j in range(3):
                dt = table[j + 1][0] - table[j][0]
                dd = table[j + 1][1] - table[j][1]
                slope = min(65535, max(0, math.floor(dd * 16 / dt + 0.5))) if dt > 0 else 0
                struct.pack_into("<H", payload, 14 + 6 * i + 2 * j, slope)
        self.transport.call(14, int.from_bytes(payload[:4], "little"), payload[4:])
        # Do not auto-switch to the known unstable custom control loop.
        verify = self._tables(self.transport.package(13, 40))
        if verify != tables:
            raise ControlError("曲线已发送但读回不一致；请检查原始备份", "verification")
        self.warnings.append("已写入曲线，未切换 custom；CNH5S 上该模式已知会持续升速，auto 不使用此表")

    def _set_performance(self, mode):
        """Set the firmware mode only; Pstate is applied separately."""
        self._scmd(25, PERF_MODES[mode])
        actual = self._ec_read(0xD8)
        if actual != [2, 3, 1, 0][PERF_MODES[mode]]:
            raise ControlError("固件性能模式读回不一致，未记录为成功", "verification")

    def _set_fan_mode(self, mode):
        self._scmd(1, FAN_MODES[mode])
        actual = self.transport.package(13, 40)[14]
        expected = {"auto": 2, "max": 16, "normal": 8, "maxq": 1, "custom": 4, "turbo": 64}[mode]
        if actual != expected:
            raise ControlError(f"固件未采用该风扇模式（读回 0x{actual:02x}）", "unsupported")

    def restore(self):
        state = copy.deepcopy(self.store.data)
        if state["performance"]:
            self._set_performance(state["performance"])
            if not state["performance_no_os"]:
                self._apply_pstate_preset(state["performance"])
                if state.get("pstate_custom"):
                    try:
                        self._pstate_write(state["pstate_custom"])
                    except ControlError as exc:
                        self.warnings.append(f"自定义 Pstate 恢复失败：{exc}")
        if state["fan_mode"]:
            self._set_fan_mode(state["fan_mode"])
        if state["fan_offset"] is not None:
            self._scmd(14, (state["fan_offset"] * 255 + 50) // 100)
            self.applied_offset = True
        if state["led"]:
            if state["led"].get("enabled") is False:
                # An off profile must stay off, including profiles with zones.
                # Keep the saved colors for a later explicit LED-on operation.
                self.transport.call(103, 0xF4000000)
                self.applied_led = True
            else:
                led = {k: v for k, v in state["led"].items() if k != "zones"}
                if led:
                    self._led_set(led)
                for zone, rgb in state["led"].get("zones", {}).items():
                    self._set_zone(zone, rgb)

    def _set_zone(self, zone, rgb):
        self.transport.call(103, 0xE0071000)
        self.transport.call(103, ((0xF0 + ZONES[zone]) << 24) | (rgb[2] << 16) | (rgb[0] << 8) | rgb[1])
        self.store.data["led"].setdefault("zones", {})[zone] = rgb
        self.applied_led = True

    def handle(self, op, args):
        args = validate(op, args)
        if op == "status":
            return self.status()
        self.warnings = []
        if op == "settings.restore":
            self.store.data["restore_enabled"] = args["enabled"]
        elif op == "perf.set":
            self._set_performance(args["mode"])
            self.store.data["performance"] = args["mode"]
            self.store.data["performance_no_os"] = args.get("no_os", False)
            # Firmware changes fan mode as part of the profile transition.
            self.store.data["fan_mode"] = None
            if not args.get("no_os", False):
                # The mode owns the Pstate profile: overwrite any manual tuning.
                self._apply_pstate_preset(args["mode"])
                self.store.data["pstate_custom"] = None
        elif op == "pstate.set":
            current = self._pstate_current()
            target, clamped = self._clamp_pstate(args, current)
            effective = self._pstate_write(target, current)
            stored = dict(effective)
            if stored.get("epp") is None:
                epp_values = self._epp_status()
                if len(epp_values) == 1:
                    stored["epp"] = epp_values[0]
                else:
                    stored.pop("epp", None)
            self.store.data["pstate_custom"] = stored
            if clamped:
                detail = "，".join(f"{key}={value}" for key, value in clamped.items())
                self.warnings.append(f"Pstate 已按安全范围钳位：{detail}")
        elif op == "pstate.preview":
            return self.pstate_preview(args)
        elif op == "fan.mode":
            self._set_fan_mode(args["mode"])
            self.store.data["fan_mode"] = args["mode"] if args["mode"] not in {"custom", "maxq"} else None
        elif op == "fan.offset":
            self._scmd(14, (args["percent"] * 255 + 50) // 100)
            self.store.data["fan_offset"] = args["percent"]
            self.applied_offset = True
        elif op == "led.set":
            self._led_set(args)
        elif op == "led.zone":
            self._set_zone(args["zone"], args["color"])
        elif op == "fan.curve.export":
            conf = self.transport.package(13, 40)
            return {"schema": 1, "tables": self._tables(conf), "fan_count": conf[12], "units": "raw-0-255"}
        elif op in {"fan.curve.import", "fan.curve.set"}:
            conf = self.transport.package(13, 40)
            if op == "fan.curve.import":
                tables = args["tables"]
            else:
                tables = self._tables(conf)
                for name, points in args["updates"].items():
                    i = ["cpu", "gpu", "fan3"].index(name)
                    if i >= conf[12]:
                        raise ControlError("本机没有该风扇", "unsupported")
                    tables[i][1:3] = [[t, (d * 255 + 50) // 100] for t, d in points]
            self._write_tables(tables, conf)
        elif op == "fan.reset":
            self._scmd(34, 1)
        elif op == "fan.dust.run":
            self._scmd(41, 1)
        elif op == "fan.dust.status":
            return {"running": bool(self._ec_read(0xB8, 0xA3))}
        elif op == "restore":
            self.restore()
        elif op == "dump":
            return {str(fn): self.transport.package(fn).hex() for fn in (12, 13, 17)}
        elif op == "raw":
            ret, data = self.transport.call(args["fn"], args["value"], bytes(args.get("extra", [])))
            return {"ret": ret, "buffer": data.hex()}
        else:
            raise ControlError("未实现的操作", "invalid")
        self.store.save()
        return self.status()
