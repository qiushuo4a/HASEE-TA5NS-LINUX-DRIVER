"""Bounded public command schema, shared by clients and the privileged service."""

SOCKET_PATH = "/run/hasee-control/control.sock"
MAX_MESSAGE = 32768
PERF_MODES = {"quiet": 0, "powersave": 1, "performance": 2, "entertainment": 3}
FAN_MODES = {"auto": 0, "max": 1, "normal": 2, "maxq": 5, "custom": 6, "turbo": 7}
FAN_RAW = {2: "auto", 16: "max", 8: "normal", 1: "maxq", 4: "custom", 64: "turbo", 128: "silent"}
LED_MODES = {"custom", "all", "breath", "random", "wave", "cycle", "dance", "tempo", "flash"}
ZONES = {"left": 0, "mid": 1, "right": 2, "bar": 3, "logo": 6}
EPP_CHOICES = {"default", "performance", "balance_performance", "balance_power", "power"}
READ_OPS = {"status", "fan.curve.export", "fan.dust.status", "dump", "pstate.preview"}


class ControlError(Exception):
    def __init__(self, message, code="failed"):
        super().__init__(message)
        self.code = code


def integer(value, low, high, label):
    if type(value) is not int or not low <= value <= high:
        raise ControlError(f"{label} 必须是 {low}–{high} 的整数", "invalid")
    return value


def boolean(value, label):
    if type(value) is not bool:
        raise ControlError(f"{label} 必须是布尔值", "invalid")
    return value


def choice(value, choices, label):
    if not isinstance(value, str) or value not in choices:
        raise ControlError(f"{label} 不受支持", "invalid")
    return value


def color(value):
    if not isinstance(value, list) or len(value) != 3:
        raise ControlError("颜色必须为 [R, G, B]", "invalid")
    return [integer(c, 0, 255, "RGB") for c in value]


def validate(op, args):
    """Reject extra keys and malformed values before any hardware side effect."""
    if not isinstance(op, str) or not isinstance(args, dict):
        raise ControlError("请求格式不正确", "invalid")
    schemas = {
        "status": (set(), set()), "perf.set": ({"mode"}, {"no_os"}),
        "fan.mode": ({"mode"}, {"expert"}), "fan.offset": ({"percent"}, set()),
        "led.set": (set(), {"enabled", "brightness", "color", "mode"}),
        "led.zone": ({"zone", "color"}, set()),
        "fan.curve.export": (set(), set()),
        "fan.curve.import": ({"tables", "expert"}, set()),
        "fan.curve.set": ({"updates", "expert"}, set()),
        "fan.reset": ({"expert"}, set()), "fan.dust.run": (set(), set()),
        "fan.dust.status": (set(), set()), "settings.restore": ({"enabled"}, set()),
        "restore": (set(), set()), "dump": (set(), set()),
        "pstate.set": (set(), {"no_turbo", "max_perf_pct", "min_perf_pct", "epp"}),
        "pstate.preview": (set(), {"no_turbo", "max_perf_pct", "min_perf_pct", "epp"}),
        "raw": ({"fn", "value"}, {"extra"}),
    }
    if op not in schemas:
        raise ControlError("未知操作", "invalid")
    required, optional = schemas[op]
    if required - args.keys() or args.keys() - (required | optional):
        raise ControlError("参数缺失或包含未知参数", "invalid")
    a = dict(args)
    if op == "perf.set":
        choice(a["mode"], PERF_MODES, "性能模式")
        if "no_os" in a:
            boolean(a["no_os"], "no_os")
    elif op == "fan.mode":
        choice(a["mode"], FAN_MODES, "风扇模式")
        if "expert" in a:
            boolean(a["expert"], "expert")
        if a["mode"] in {"custom", "maxq"} and a.get("expert") is not True:
            raise ControlError("该模式在 CNH5S 上不可靠；仅可通过 CLI --expert 显式使用", "unsupported")
    elif op == "fan.offset":
        integer(a["percent"], 0, 100, "风扇偏置百分比")
    elif op == "led.set":
        if not a:
            raise ControlError("至少需要一个灯光设置", "invalid")
        if "enabled" in a:
            boolean(a["enabled"], "enabled")
        if "brightness" in a:
            integer(a["brightness"], 1, 4, "亮度")
        if "color" in a:
            a["color"] = color(a["color"])
        if "mode" in a:
            choice(a["mode"], LED_MODES, "灯光效果")
        if "color" in a and a.get("mode", "custom") not in {"custom", "all"}:
            raise ControlError("固定颜色与动态效果请分开应用", "invalid")
    elif op == "led.zone":
        choice(a["zone"], ZONES, "分区")
        a["color"] = color(a["color"])
    elif op.startswith("fan.curve.") and op != "fan.curve.export":
        if a["expert"] is not True:
            raise ControlError("曲线写入需要显式 --expert；CNH5S 的 custom 模式会持续升速", "unsupported")
        if op == "fan.curve.import":
            tables = a["tables"]
            if not isinstance(tables, list) or len(tables) != 3:
                raise ControlError("曲线备份必须有三个风扇槽位", "invalid")
            for table in tables:
                if not isinstance(table, list) or len(table) != 4:
                    raise ControlError("每个风扇必须有四个 [温度, 原始占空比] 点", "invalid")
                for point in table:
                    if not isinstance(point, list) or len(point) != 2:
                        raise ControlError("无效的曲线点", "invalid")
                    integer(point[0], 0, 125, "温度")
                    integer(point[1], 0, 255, "占空比原始值")
        else:
            updates = a["updates"]
            if not isinstance(updates, dict) or not updates or updates.keys() - {"cpu", "gpu", "fan3"}:
                raise ControlError("曲线更新需要 cpu/gpu/fan3", "invalid")
            for points in updates.values():
                if not isinstance(points, list) or len(points) != 2:
                    raise ControlError("需提供两个中间曲线点", "invalid")
                for point in points:
                    if not isinstance(point, list) or len(point) != 2:
                        raise ControlError("无效的曲线点", "invalid")
                    integer(point[0], 1, 100, "温度")
                    integer(point[1], 0, 100, "占空比百分比")
    elif op == "fan.reset":
        if a["expert"] is not True:
            raise ControlError("恢复出厂曲线需要显式 --expert", "unsupported")
    elif op == "settings.restore":
        boolean(a["enabled"], "enabled")
    elif op in {"pstate.set", "pstate.preview"}:
        if op == "pstate.set" and not a:
            raise ControlError("至少需要一个 Pstate 设置", "invalid")
        if "no_turbo" in a:
            boolean(a["no_turbo"], "no_turbo")
        for name in ("max_perf_pct", "min_perf_pct"):
            if name in a:
                integer(a[name], 0, 100, "Pstate 百分比")
        if "epp" in a:
            choice(a["epp"], EPP_CHOICES, "EPP")
    elif op == "raw":
        integer(a["fn"], 0, 0xFFFFFFFF, "函数编号")
        integer(a["value"], 0, 0xFFFFFFFF, "命令字")
        extra = a.get("extra", [])
        if not isinstance(extra, list) or len(extra) > 252:
            raise ControlError("原始载荷最多 252 字节", "invalid")
        for byte in extra:
            integer(byte, 0, 255, "字节")
    return a
