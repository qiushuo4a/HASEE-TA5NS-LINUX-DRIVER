#!/usr/bin/python3
# SPDX-License-Identifier: GPL-2.0-only
"""SysV lifecycle helper; the daemon itself stays foreground-only.

Require a locked, root-owned pidfile AND the exact daemon argv before acting.
Signals use pidfds, so an exited process cannot turn into an unrelated target
through PID reuse.  Helper actions serialize independently of the daemon lock.
"""
from __future__ import annotations

import fcntl
import os
from pathlib import Path
import select
import signal
import stat
import subprocess
import sys
import time
from contextlib import contextmanager

PYTHON = "/usr/bin/python3"
RUNTIME = Path("/run/hasee-control")
STATE = Path("/var/lib/hasee-control")
PIDFILE = RUNTIME / "daemon.pid"
SOCKET = RUNTIME / "control.sock"
LOG = Path("/var/log/hasee-control.log")
ARGV = [PYTHON, "-I", "/usr/lib/hasee-control-center/daemon.py",
        "--state", str(STATE / "state.json"), "--socket", str(SOCKET),
        "--pid-file", str(PIDFILE)]


def secure_directory(path: Path, mode: int) -> None:
    path.mkdir(mode=mode, parents=False, exist_ok=True)
    info = path.lstat()
    if not stat.S_ISDIR(info.st_mode) or info.st_uid != 0 or info.st_mode & 0o022:
        raise RuntimeError(f"unsafe service directory: {path}")
    path.chmod(mode)


def open_owned(path: Path, flags: int) -> int:
    fd = os.open(path, flags | os.O_NOFOLLOW | os.O_CLOEXEC | os.O_NONBLOCK, 0o600)
    info = os.fstat(fd)
    if not stat.S_ISREG(info.st_mode) or info.st_uid != 0 or info.st_mode & 0o022:
        os.close(fd)
        raise RuntimeError(f"unsafe service file: {path}")
    return fd


@contextmanager
def service_lock():
    secure_directory(RUNTIME, 0o755)
    fd = open_owned(RUNTIME / "service.lock", os.O_CREAT | os.O_RDWR)
    try:
        fcntl.flock(fd, fcntl.LOCK_EX)
        yield
    finally:
        os.close(fd)


def process_exited(pidfd: int, timeout: float = 0) -> bool:
    return bool(select.select([pidfd], [], [], timeout)[0])


def running() -> tuple[int, int] | None:
    try:
        fd = open_owned(PIDFILE, os.O_RDONLY)
    except FileNotFoundError:
        return None
    try:
        raw = os.read(fd, 64).strip()
        if not raw.isdigit() or not 1 < int(raw) < 2**31:
            return None
        pid = int(raw)
        try:
            fcntl.flock(fd, fcntl.LOCK_EX | fcntl.LOCK_NB)
        except BlockingIOError:
            pass
        else:
            # A stale PID is never trusted, even if a Python process reused it.
            fcntl.flock(fd, fcntl.LOCK_UN)
            return None
        try:
            pidfd = os.pidfd_open(pid)
        except ProcessLookupError:
            return None
        try:
            cmdline = Path(f"/proc/{pid}/cmdline").read_bytes()
            expected = b"\0".join(os.fsencode(arg) for arg in ARGV) + b"\0"
            if cmdline != expected or process_exited(pidfd):
                os.close(pidfd)
                return None
        except (FileNotFoundError, ProcessLookupError):
            os.close(pidfd)
            return None
        return pid, pidfd
    finally:
        os.close(fd)


def status() -> int:
    current = running()
    if current is None:
        print("hasee-control is not running")
        return 3
    pid, pidfd = current
    os.close(pidfd)
    print(f"hasee-control is running (pid {pid})")
    return 0


def start() -> int:
    current = running()
    if current is not None:
        pid, pidfd = current
        os.close(pidfd)
        print(f"hasee-control is already running (pid {pid})")
        return 0
    secure_directory(STATE, 0o700)
    logfd = open_owned(LOG, os.O_WRONLY | os.O_APPEND | os.O_CREAT)
    try:
        child = subprocess.Popen(ARGV, stdin=subprocess.DEVNULL,
                                 stdout=logfd, stderr=logfd,
                                 close_fds=True, start_new_session=True,
                                 cwd="/")
    finally:
        os.close(logfd)
    deadline = time.monotonic() + 10
    while time.monotonic() < deadline:
        if child.poll() is not None:
            print(f"hasee-control failed to start; see {LOG}", file=sys.stderr)
            return 1
        current = running()
        if current is not None:
            pid, pidfd = current
            try:
                try:
                    info = SOCKET.lstat()
                except FileNotFoundError:
                    info = None
                if (pid == child.pid and info is not None and
                        stat.S_ISSOCK(info.st_mode) and info.st_uid == 0 and
                        stat.S_IMODE(info.st_mode) == 0o666):
                    print(f"Started hasee-control (pid {pid})")
                    return 0
            finally:
                os.close(pidfd)
        time.sleep(0.05)
    # Popen tracks this child. Do not leave an unreported daemon behind.
    child.terminate()
    try:
        child.wait(timeout=5)
    except subprocess.TimeoutExpired:
        child.kill()
        child.wait(timeout=5)
    print(f"hasee-control startup timed out; see {LOG}", file=sys.stderr)
    return 1


def stop() -> int:
    current = running()
    if current is None:
        print("hasee-control is already stopped")
        return 0
    pid, pidfd = current
    try:
        try:
            signal.pidfd_send_signal(pidfd, signal.SIGTERM)
        except ProcessLookupError:
            return 0
        if not process_exited(pidfd, 12):
            signal.pidfd_send_signal(pidfd, signal.SIGKILL)
            if not process_exited(pidfd, 3):
                raise RuntimeError("daemon did not exit after SIGKILL")
    finally:
        os.close(pidfd)
    # The daemon cleans up its own pidfile/socket. Never unlink a pidfile here:
    # another manually started daemon could already hold its inode's lock.
    print(f"Stopped hasee-control (pid {pid})")
    return 0


def main() -> int:
    if os.geteuid() != 0:
        print("Use the service manager as root", file=sys.stderr)
        return 4
    if not hasattr(os, "pidfd_open") or not hasattr(signal, "pidfd_send_signal"):
        print("SysV service management needs Linux pidfd support", file=sys.stderr)
        return 1
    if len(sys.argv) != 2 or sys.argv[1] not in {
            "start", "stop", "status", "restart", "force-reload", "try-restart"}:
        print("Usage: service_helper.py {start|stop|status|restart|force-reload|try-restart}",
              file=sys.stderr)
        return 2
    try:
        with service_lock():
            action = sys.argv[1]
            if action == "start":
                return start()
            if action == "stop":
                return stop()
            if action == "status":
                return status()
            if action == "try-restart":
                current = running()
                if current is None:
                    return 0
                os.close(current[1])
            result = stop()
            return result if result else start()
    except (OSError, RuntimeError) as exc:
        print(f"hasee-control service: {exc}", file=sys.stderr)
        return 1


if __name__ == "__main__":
    raise SystemExit(main())
