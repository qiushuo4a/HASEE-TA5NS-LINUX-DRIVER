#!/usr/bin/python3
"""Run as root ONLY on the disposable Debian validation VM after installation.

No hardware writes: the only authorized mutation disables settings restoration.
Pass --grant-user xian to explicitly test headless control-group authorization.
"""
import argparse
import json
import os
from pathlib import Path
import pwd
import stat
import subprocess
import sys


def run(*args):
    proc = subprocess.run(args, capture_output=True, text=True, timeout=25)
    return {"args": list(args), "returncode": proc.returncode, "stdout": proc.stdout, "stderr": proc.stderr}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--grant-user")
    parser.add_argument("--output", required=True)
    args = parser.parse_args()
    if os.geteuid() != 0:
        parser.error("Requires root on the validation VM")
    evidence = {"checks": [], "commands": []}
    def check(name, condition, detail=None):
        evidence["checks"].append({"name": name, "passed": bool(condition), "detail": detail})
    def command(*cmd):
        result = run(*cmd)
        evidence["commands"].append(result)
        return result
    sock = Path("/run/hasee-control/control.sock")
    info = sock.stat()
    check("root-owned bounded-API socket", info.st_uid == 0 and stat.S_ISSOCK(info.st_mode) and stat.S_IMODE(info.st_mode) == 0o666)
    parent = sock.parent.stat()
    check("socket directory protected", parent.st_uid == 0 and stat.S_IMODE(parent.st_mode) == 0o755)
    state_dir = Path("/var/lib/hasee-control").stat()
    check("state directory private", state_dir.st_uid == 0 and stat.S_IMODE(state_dir.st_mode) == 0o700)
    status = command("runuser", "-u", "nobody", "--", "/usr/bin/hasee-control", "--json", "status")
    status_data = json.loads(status["stdout"])
    check("unprivileged status diagnosis", status_data.get("backend") == "hardware" and status_data.get("available") is False and status["returncode"] == 3)
    denied = command("runuser", "-u", "nobody", "--", "/usr/bin/hasee-control", "--json", "fan", "offset", "10")
    check("unauthorized write denied", json.loads(denied["stdout"]).get("error", {}).get("code") == "permission")
    malformed = command("runuser", "-u", "nobody", "--", "/usr/bin/hasee-control", "--json", "led", "bright", "9")
    check("invalid brightness rejected", malformed["returncode"] == 2 and json.loads(malformed["stdout"]).get("error", {}).get("code") == "invalid")
    if args.grant_user:
        pwd.getpwnam(args.grant_user)
        granted = command("/usr/sbin/usermod", "-aG", "hasee-control", args.grant_user)
        check("explicit headless group setup", granted["returncode"] == 0)
        allowed = command("runuser", "-u", args.grant_user, "--", "/usr/bin/hasee-control", "--json", "boot", "disable")
        allowed_data = json.loads(allowed["stdout"])
        check("group authorized fixed operation", allowed_data.get("restore_enabled") is False and "error" in allowed_data and allowed_data.get("backend") == "hardware")
        raw = command("runuser", "-u", args.grant_user, "--", "/usr/bin/hasee-control", "--json", "raw", "13", "0")
        check("group cannot invoke arbitrary ACPI", json.loads(raw["stdout"]).get("error", {}).get("code") == "permission")
    state = Path("/var/lib/hasee-control/state.json")
    if state.exists():
        state_info = state.stat()
        check("state file root private", state_info.st_uid == 0 and stat.S_IMODE(state_info.st_mode) == 0o600)
    pidfile = Path("/run/hasee-control/daemon.pid")
    if pidfile.exists():
        pid_before = pidfile.read_text()
        duplicate = command("/usr/bin/python3", "-I", "/usr/lib/hasee-control-center/daemon.py", "--pid-file", str(pidfile))
        check("duplicate launch keeps live pidfile", duplicate["returncode"] != 0 and pidfile.exists() and pidfile.read_text() == pid_before)
        check("live daemon survives duplicate launch", Path(f"/proc/{pid_before.strip()}").exists())
    evidence["passed"] = all(item["passed"] for item in evidence["checks"])
    Path(args.output).write_text(json.dumps(evidence, ensure_ascii=False, indent=2) + "\n")
    print(json.dumps(evidence["checks"], ensure_ascii=False, indent=2))
    return 0 if evidence["passed"] else 1


if __name__ == "__main__":
    sys.exit(main())
