"""Unified CLI and compatibility dispatch for the two previous programs."""
import argparse
import json
from pathlib import Path
import sys
import time

from . import __version__
from .client import ControlClient
from .protocol import ControlError, EPP_CHOICES, FAN_MODES, LED_MODES, PERF_MODES, ZONES, validate


def number(text):
    try:
        return int(text, 0)
    except ValueError as exc:
        raise argparse.ArgumentTypeError("需要整数（也接受 0x 十六进制）") from exc


def parser():
    p = argparse.ArgumentParser(prog="hasee-control", description="神舟控制中心：性能、风扇与键盘灯光（普通用户运行）")
    p.add_argument("--version", action="version", version=__version__)
    p.add_argument("--demo", action="store_true", help="仅在内存中演示，不访问硬件")
    p.add_argument("--json", action="store_true", help="输出 JSON")
    p.add_argument("--socket", help="服务 socket 路径（诊断用途）")
    p.add_argument("-n", "--dry-run", action="store_true", help="验证并显示计划，不发送请求")
    commands = p.add_subparsers(dest="command", required=True)
    for name in ("status", "info", "dump", "apply"):
        commands.add_parser(name)
    monitor = commands.add_parser("monitor")
    monitor.add_argument("interval", nargs="?", type=float, default=2.0, help="刷新秒数，最少 0.5")
    perf = commands.add_parser("perf")
    perf.add_argument("mode", nargs="?", choices=list(PERF_MODES) + ["balanced", "silent", "perf", "saver"])
    perf.add_argument("--no-os", action="store_true", help="仅调整固件，不调整 CPU EPP/Pstate")
    pstate = commands.add_parser("pstate", help="查看/预览/修改 Intel Pstate（自动安全钳位）")
    pstate.add_argument("action", nargs="?", default="status", choices=["status", "preview", "set"])
    pstate.add_argument("--no-turbo", choices=["on", "off"], help="禁用或允许 Turbo")
    pstate.add_argument("--max", dest="max_pct", type=number, help="最大性能百分比（安全范围 10–100）")
    pstate.add_argument("--min", dest="min_pct", type=number, help="最小性能百分比（安全范围 5–max）")
    pstate.add_argument("--epp", choices=sorted(EPP_CHOICES), help="energy_performance_preference")
    fan = commands.add_parser("fan").add_subparsers(dest="fan_command", required=True)
    fan.add_parser("status")
    fm = fan.add_parser("mode")
    fm.add_argument("mode", choices=FAN_MODES)
    fm.add_argument("--expert", action="store_true", help="显式启用未可靠支持的模式")
    fo = fan.add_parser("offset")
    fo.add_argument("percent", type=number)
    mon = fan.add_parser("monitor")
    mon.add_argument("milliseconds", nargs="?", type=number, default=2000)
    curve = fan.add_parser("curve")
    curve.add_argument("curve_command", nargs="?", choices=["save", "load", "set"])
    curve.add_argument("file", nargs="?")
    curve.add_argument("--cpu")
    curve.add_argument("--gpu")
    curve.add_argument("--fan3")
    curve.add_argument("--expert", action="store_true", help="允许写入曲线；不会自动启用不稳定的 custom 模式")
    reset = fan.add_parser("reset")
    reset.add_argument("--expert", action="store_true")
    dust = fan.add_parser("dust")
    dust.add_argument("action", nargs="?", default="status", choices=["run", "status"])
    led = commands.add_parser("led").add_subparsers(dest="led_command", required=True)
    for name in ("status", "on", "off", "demo"):
        led.add_parser(name)
    bright = led.add_parser("bright", aliases=["brightness"])
    bright.add_argument("level", type=number)
    rgb = led.add_parser("color")
    rgb.add_argument("rgb", nargs=3, type=number)
    zone = led.add_parser("zone")
    zone.add_argument("zone", choices=ZONES)
    zone.add_argument("rgb", nargs=3, type=number)
    mode = led.add_parser("mode")
    mode.add_argument("mode", choices=sorted(LED_MODES))
    boot = commands.add_parser("boot")
    boot.add_argument("action", nargs="?", default="status", choices=["enable", "disable", "status"])
    raw = commands.add_parser("raw", help="管理员专用的原始 ACPI 调用")
    raw.add_argument("fn", type=number)
    raw.add_argument("value", type=number, nargs="?", default=0)
    return p


def curve_points(text):
    try:
        points = [[int(part, 0) for part in point.split(":")] for point in text.split(",")]
    except ValueError as exc:
        raise ControlError("曲线格式为 T:百分比,T:百分比，例如 60:50,80:90", "invalid") from exc
    return points


def read_backup(path):
    if path.stat().st_size > 16384:
        raise ControlError("曲线备份过大", "invalid")
    text = path.read_text()
    try:
        data = json.loads(text)
    except ValueError:
        data = None
    if isinstance(data, dict) and data.get("schema") == 1 and "tables" in data:
        return data["tables"]
    # Accept the old clevoctl byte-exact text backup format.
    tables = {}
    for line in text.splitlines():
        if not line.strip() or line.lstrip().startswith("#"):
            continue
        words = line.split()
        if len(words) != 9 or words[0] not in {"fan1", "fan2", "fan3"} or words[0] in tables:
            raise ControlError("无效的旧版曲线备份", "invalid")
        try:
            values = [int(value) for value in words[1:]]
        except ValueError as exc:
            raise ControlError("曲线备份包含无效整数", "invalid") from exc
        tables[words[0]] = [values[i:i + 2] for i in range(0, 8, 2)]
    if len(tables) != 3:
        raise ControlError("备份必须包含 fan1、fan2、fan3 三个槽位", "invalid")
    return [tables[f"fan{i}"] for i in range(1, 4)]


def operation(a):
    command = a.command
    if command in {"status", "info"}:
        return "status", {}
    if command == "perf":
        if a.mode is None:
            return "status", {}
        mode = {"balanced": "entertainment", "silent": "quiet", "perf": "performance", "saver": "powersave"}.get(a.mode, a.mode)
        return "perf.set", {"mode": mode, "no_os": a.no_os}
    if command == "pstate":
        if a.action == "status":
            return "status", {}
        args = {}
        if a.no_turbo is not None:
            args["no_turbo"] = a.no_turbo == "on"
        if a.max_pct is not None:
            args["max_perf_pct"] = a.max_pct
        if a.min_pct is not None:
            args["min_perf_pct"] = a.min_pct
        if a.epp is not None:
            args["epp"] = a.epp
        if a.action == "preview":
            return "pstate.preview", args
        if not args:
            raise ControlError("pstate set 至少需要 --max、--min、--no-turbo 或 --epp 之一", "invalid")
        return "pstate.set", args
    if command == "fan":
        sub = a.fan_command
        if sub == "status":
            return "status", {}
        if sub == "mode":
            return "fan.mode", {"mode": a.mode, "expert": a.expert}
        if sub == "offset":
            return "fan.offset", {"percent": a.percent}
        if sub == "dust":
            return "fan.dust." + a.action, {}
        if sub == "reset":
            return "fan.reset", {"expert": a.expert}
        if sub == "curve":
            if a.curve_command in {None, "save"}:
                if a.curve_command == "save" and not a.file:
                    raise ControlError("请指定备份文件路径", "invalid")
                return "fan.curve.export", {}
            if a.curve_command == "load":
                if not a.file:
                    raise ControlError("请指定备份文件路径", "invalid")
                return "fan.curve.import", {"tables": read_backup(Path(a.file)), "expert": a.expert}
            return "fan.curve.set", {"updates": {name: curve_points(getattr(a, name)) for name in ("cpu", "gpu", "fan3") if getattr(a, name)}, "expert": a.expert}
    if command == "led":
        sub = a.led_command
        if sub == "status":
            return "status", {}
        if sub in {"on", "off"}:
            return "led.set", {"enabled": sub == "on"}
        if sub in {"bright", "brightness"}:
            return "led.set", {"brightness": a.level, "enabled": True}
        if sub == "color":
            return "led.set", {"color": a.rgb, "enabled": True, "mode": "custom"}
        if sub == "zone":
            return "led.zone", {"zone": a.zone, "color": a.rgb}
        if sub == "mode":
            return "led.set", {"mode": a.mode, "enabled": True}
    if command == "boot":
        if a.action == "status":
            return "status", {}
        return "settings.restore", {"enabled": a.action == "enable"}
    if command == "apply":
        return "restore", {}
    if command == "dump":
        return "dump", {}
    if command == "raw":
        return "raw", {"fn": a.fn, "value": a.value}
    raise ControlError("操作不受支持", "invalid")


def display_preview(data):
    if not data.get("available"):
        print(f"Intel Pstate 不可用：{data.get('reason') or '未启用'}")
        return
    current, target = data["current"], data["target"]
    print("Intel Pstate 预览（尚未写入）")
    print(f"  当前：max {current['max_perf_pct']}% · min {current['min_perf_pct']}% · "
          f"Turbo {'禁用' if current['no_turbo'] else '允许'} · 驱动 {current['driver']}/{current['status']}")
    print(f"  目标：max {target['max_perf_pct']}% · min {target['min_perf_pct']}% · "
          f"Turbo {'禁用' if target['no_turbo'] else '允许'} · EPP {target.get('epp') or '保持当前'}")
    if data.get("clamped"):
        print("  安全钳位：" + "，".join(f"{key}={value}" for key, value in data["clamped"].items()))
    else:
        print("  安全钳位：无")
    print("  实际写入时服务端会再次钳位并读回验证。")


def display(data):
    if "available" not in data:
        print(json.dumps(data, ensure_ascii=False, indent=2))
        return
    print(f"神舟控制中心 {data['version']} · {data['machine']}")
    if data["backend"] == "demo":
        print("演示模式（不访问硬件）")
    if data["error"]:
        print(f"硬件不可用：{data['error']}")
    print(f"性能模式：{data['performance']['mode'] or '未知'}  EPP：{', '.join(data['performance']['epp']) or '不支持'}")
    pstate = data.get("pstate") or {}
    if pstate.get("available"):
        print(f"Intel Pstate：max {pstate['max_perf_pct']}% · min {pstate['min_perf_pct']}% · "
              f"Turbo {'禁用' if pstate['no_turbo'] else '允许'} · EPP {', '.join(pstate['epp']) or '不支持'}")
    else:
        print(f"Intel Pstate：不可用（{pstate.get('reason') or '未启用'}）")
    fan = data["fan"]
    print(f"风扇模式：{fan['mode'] or '未知'}  偏置（上次设置）：{fan['offset_percent'] if fan['offset_percent'] is not None else '未知'}")
    for item in fan["fans"]:
        print(f"  {item['name']}: {item['temperature_c']}°C · {item['duty_percent']}% · tach {item['tach']} · 约 {item['rpm_estimate']} RPM（估计）")
    led = data["led"]
    if led["state_source"] == "unknown":
        print(f"键盘灯：类型 {led['keyboard_type']}；尚无已保存设置，固件不提供颜色/亮度读回")
    else:
        print(f"键盘灯（上次应用设置）：{'开' if led['enabled'] else '关' if led['enabled'] is False else '未知'} · 亮度 {led['brightness']} · RGB {led['color']} · {led['mode']}")
    print(f"开机恢复：{'启用' if data['restore_enabled'] else '关闭'}")
    for warning in data["warnings"]:
        print(f"提示：{warning}")


def main(argv=None, compatibility=None):
    argv = list(sys.argv[1:] if argv is None else argv)
    if compatibility == "ledctl":
        # Preserve global options before the old LED subcommand.
        position = 0
        while position < len(argv) and argv[position].startswith("-"):
            if argv[position] == "--socket":
                position += 2
            elif argv[position] in {"--demo", "--json", "--dry-run", "-n"}:
                position += 1
            else:
                break
        if position < len(argv) and argv[position] != "raw":
            argv.insert(position, "led")
    p = parser()
    a = p.parse_args(argv)
    try:
        client = ControlClient(demo=a.demo, socket_path=a.socket)
        # Old rc.local hooks invoke clevoctl apply. Respect the new explicit
        # restore switch so a preserved legacy hook cannot bypass it.
        if compatibility == "clevoctl" and a.command == "apply" and not a.dry_run:
            current = client.request("status")
            if not current["restore_enabled"]:
                print("开机恢复已关闭；旧 clevoctl apply 挂钩不执行设置。手动恢复可使用 hasee-control apply。")
                return 0
        monitoring = a.command == "monitor" or (a.command == "fan" and a.fan_command == "monitor")
        if monitoring:
            interval = a.interval if a.command == "monitor" else a.milliseconds / 1000
            if not 0.5 <= interval <= 3600:
                raise ControlError("刷新间隔需要在 0.5–3600 秒之间", "invalid")
            if a.dry_run:
                print("dry-run: status monitor", interval)
                return 0
            while True:
                result = client.request("status")
                print(json.dumps(result, ensure_ascii=False)) if a.json else display(result)
                sys.stdout.flush()
                time.sleep(interval)
        if a.command == "led" and a.led_command == "demo":
            if a.dry_run:
                print("dry-run: six LED colors (one second each)")
                return 0
            for rgb in ([255, 0, 0], [0, 255, 0], [0, 0, 255], [255, 255, 0], [0, 255, 255], [255, 0, 255]):
                result = client.request("led.set", color=rgb, enabled=True, brightness=4, mode="custom")
                time.sleep(1)
        else:
            op, args = operation(a)
            validate(op, args)
            if a.dry_run:
                print(json.dumps({"dry_run": True, "op": op, "args": args}, ensure_ascii=False, indent=2))
                return 0
            result = client.request(op, **args)
        if a.command == "pstate" and a.action == "preview":
            if a.json:
                print(json.dumps(result, ensure_ascii=False, indent=2))
            else:
                display_preview(result)
            return 0
        if a.command == "fan" and a.fan_command == "curve" and a.curve_command == "save":
            # File IO occurs in the unprivileged client, never in the service.
            with Path(a.file).open("x") as stream:
                json.dump(result, stream, ensure_ascii=False, indent=2)
                stream.write("\n")
            if not a.json:
                print(f"曲线已备份至 {a.file}；现有文件不会被覆盖")
                return 0
        print(json.dumps(result, ensure_ascii=False, indent=2)) if a.json else display(result)
        return 3 if result.get("available") is False else 0
    except ControlError as exc:
        if a.json:
            print(json.dumps({"ok": False, "error": {"code": exc.code, "message": str(exc)}}, ensure_ascii=False))
        else:
            print(f"hasee-control: {exc}", file=sys.stderr)
        return 2 if exc.code in {"invalid", "unsupported"} else 1
    except (OSError, ValueError) as exc:
        print(f"hasee-control: {exc}", file=sys.stderr)
        return 1
    except KeyboardInterrupt:
        return 130


if __name__ == "__main__":
    sys.exit(main())
