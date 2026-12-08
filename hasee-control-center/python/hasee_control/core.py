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
DEFAULT_STATE = {"schema": 1, "restore_enabled": False, "performance": None, "performance_no_os": False,
                 "fan_mode": None, "fan_offset": None, "led": {}}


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

    def _epp_status(self):
        if self.transport.demo:
            return ["demo"]
        result = set()
        for path in sorted(self.sysfs.glob("policy*/energy_performance_preference")):
            try:
                result.add(path.read_text().strip())
            except OSError:
                pass
        return sorted(result)

    def _apply_epp(self, mode):
        if self.transport.demo:
            return
        want = {"quiet": "power", "powersave": "power", "performance": "performance",
                "entertainment": "balance_performance"}[mode]
        paths = sorted(self.sysfs.glob("policy*/energy_performance_preference"))
        if not paths:
            self.warnings.append("本机未提供 CPU EPP；已设置固件性能模式")
        for path in paths:
            try:
                available = path.with_name("energy_performance_available_preferences")
                if available.exists() and want not in available.read_text().split():
                    self.warnings.append(f"{path.parent.name} 不支持 EPP {want}；固件模式已设置")
                    continue
                path.write_text(want + "\n")
            except OSError as exc:
                self.warnings.append(f"固件已设置，但 {path.parent.name} EPP 写入失败：{exc.strerror}")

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
                  "led": led, "restore_enabled": self.store.data["restore_enabled"], "warnings": warnings}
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

    def _set_performance(self, mode, no_os=False):
        self._scmd(25, PERF_MODES[mode])
        actual = self._ec_read(0xD8)
        if actual != [2, 3, 1, 0][PERF_MODES[mode]]:
            raise ControlError("固件性能模式读回不一致，未记录为成功", "verification")
        if not no_os:
            self._apply_epp(mode)

    def _set_fan_mode(self, mode):
        self._scmd(1, FAN_MODES[mode])
        actual = self.transport.package(13, 40)[14]
        expected = {"auto": 2, "max": 16, "normal": 8, "maxq": 1, "custom": 4, "turbo": 64}[mode]
        if actual != expected:
            raise ControlError(f"固件未采用该风扇模式（读回 0x{actual:02x}）", "unsupported")

    def restore(self):
        state = copy.deepcopy(self.store.data)
        if state["performance"]:
            self._set_performance(state["performance"], state["performance_no_os"])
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
            self._set_performance(args["mode"], args.get("no_os", False))
            self.store.data["performance"] = args["mode"]
            self.store.data["performance_no_os"] = args.get("no_os", False)
            # Firmware changes fan mode as part of the profile transition.
            self.store.data["fan_mode"] = None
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
