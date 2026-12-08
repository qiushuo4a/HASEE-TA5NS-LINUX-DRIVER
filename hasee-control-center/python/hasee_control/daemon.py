"""Root service with bounded Unix IPC and kernel-provided peer credentials."""
import argparse
import fcntl
import grp
import json
import logging
import os
from pathlib import Path
import pwd
import signal
import socket
import socketserver
import stat
import struct
import subprocess
import threading
import time

from .core import ControlCore, StateStore
from .protocol import ControlError, MAX_MESSAGE, READ_OPS, SOCKET_PATH, validate
from .transport import HardwareTransport

LOG = logging.getLogger(__name__)


def process_identity(pid, uid):
    """polkit's PID/start-time/UID tuple prevents authorization after PID reuse."""
    path = Path(f"/proc/{pid}/stat")
    try:
        if path.stat().st_uid != uid:
            raise ValueError("process owner changed")
        fields = path.read_text().rsplit(")", 1)[1].split()
        return f"{pid},{int(fields[19])},{uid}"
    except (OSError, ValueError, IndexError) as exc:
        raise ControlError("无法验证客户端进程身份", "permission") from exc


def authorized(pid, uid, gid):
    if uid == 0:
        return True
    try:
        user = pwd.getpwuid(uid).pw_name
        control_gid = grp.getgrnam("hasee-control").gr_gid
        # Membership is deliberately configured by an administrator, not the client.
        if control_gid in os.getgrouplist(user, gid):
            return True
    except KeyError:
        pass
    identity = process_identity(pid, uid)
    try:
        result = subprocess.run(["/usr/bin/pkcheck", "--action-id", "org.reahasee.control-center.control",
                                 "--process", identity], stdin=subprocess.DEVNULL,
                                stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, timeout=4, check=False)
        return result.returncode == 0
    except (OSError, subprocess.TimeoutExpired):
        return False


class Handler(socketserver.StreamRequestHandler):
    def handle(self):
        self.connection.settimeout(6)
        try:
            pid, uid, gid = struct.unpack("3i", self.connection.getsockopt(socket.SOL_SOCKET, socket.SO_PEERCRED, 12))
            line = self.rfile.readline(MAX_MESSAGE + 1)
            if len(line) > MAX_MESSAGE or not line.endswith(b"\n"):
                raise ControlError("请求过大或缺少消息结尾", "invalid")
            try:
                request = json.loads(line)
            except (ValueError, UnicodeError) as exc:
                raise ControlError("请求不是有效的 JSON", "invalid") from exc
            if not isinstance(request, dict) or set(request) != {"op", "args"}:
                raise ControlError("请求格式不正确", "invalid")
            op = request["op"]
            args = validate(op, request["args"])
            if op == "raw" and uid != 0:
                raise ControlError("原始 ACPI 调用仅允许管理员使用", "permission")
            if op not in READ_OPS and not authorized(pid, uid, gid):
                raise ControlError("当前会话无控制权限。请从本机活动桌面运行；SSH 用户需管理员加入 hasee-control 组", "permission")
            with self.server.core_lock:
                data = self.server.core.handle(op, args)
            response = {"ok": True, "data": data}
            if op not in READ_OPS:
                LOG.info("uid=%s operation=%s completed", uid, op)
        except ControlError as exc:
            response = {"ok": False, "error": {"code": exc.code, "message": str(exc)}}
        except (socket.timeout, ConnectionError):
            return
        except Exception:
            LOG.exception("Unexpected request failure")
            response = {"ok": False, "error": {"code": "internal", "message": "后台服务发生错误，请查看服务日志；请勿自动重试写操作"}}
        try:
            payload = json.dumps(response, ensure_ascii=False).encode() + b"\n"
            if len(payload) > MAX_MESSAGE:
                payload = b'{"ok":false,"error":{"code":"internal","message":"Response too large"}}\n'
            self.wfile.write(payload)
        except (OSError, socket.timeout):
            pass


class Server(socketserver.ThreadingMixIn, socketserver.UnixStreamServer):
    daemon_threads = False
    block_on_close = True
    request_queue_size = 16

    def __init__(self, path, core):
        self.core = core
        self.core_lock = threading.Lock()
        self.slots = threading.BoundedSemaphore(16)
        super().__init__(path, Handler)

    def process_request(self, request, client_address):
        if not self.slots.acquire(blocking=False):
            request.close()
            return
        try:
            super().process_request(request, client_address)
        except Exception:
            self.slots.release()
            raise

    def process_request_thread(self, request, client_address):
        try:
            super().process_request_thread(request, client_address)
        finally:
            self.slots.release()


def secure_directory(path, mode):
    path.mkdir(parents=True, exist_ok=True, mode=mode)
    info = path.lstat()
    if not stat.S_ISDIR(info.st_mode) or info.st_uid != os.geteuid() or info.st_mode & 0o022:
        raise ControlError(f"目录必须由服务用户拥有且不可由其他用户写入：{path}", "permission")


def main(argv=None):
    parser = argparse.ArgumentParser(description="Hasee control privileged service")
    parser.add_argument("--socket", default=SOCKET_PATH)
    parser.add_argument("--state", default="/var/lib/hasee-control/state.json")
    parser.add_argument("--pid-file")
    args = parser.parse_args(argv)
    if os.geteuid() != 0:
        parser.error("后台服务必须由 init 作为 root 启动；普通用户使用 hasee-control 或 GUI")
    logging.basicConfig(level=logging.INFO, format="%(asctime)s %(levelname)s %(message)s")
    socket_path, state_path = Path(args.socket), Path(args.state)
    secure_directory(socket_path.parent, 0o755)
    secure_directory(state_path.parent, 0o700)
    lock_path = Path(args.pid_file) if args.pid_file else socket_path.with_name("daemon.lock")
    lock_fd = os.open(lock_path, os.O_RDWR | os.O_CREAT | os.O_CLOEXEC | os.O_NOFOLLOW, 0o600)
    server = None
    locked = False
    owned_socket = False
    try:
        try:
            fcntl.flock(lock_fd, fcntl.LOCK_EX | fcntl.LOCK_NB)
        except BlockingIOError as exc:
            raise ControlError("后台服务已经运行", "busy") from exc
        locked = True
        os.ftruncate(lock_fd, 0)
        os.write(lock_fd, f"{os.getpid()}\n".encode())
        os.fsync(lock_fd)
        if socket_path.exists() or socket_path.is_symlink():
            info = socket_path.lstat()
            if not stat.S_ISSOCK(info.st_mode) or info.st_uid != 0:
                raise ControlError("拒绝替换非服务拥有的 socket", "permission")
            with socket.socket(socket.AF_UNIX) as probe:
                probe.settimeout(0.5)
                try:
                    probe.connect(str(socket_path))
                except ConnectionRefusedError:
                    socket_path.unlink()
                else:
                    raise ControlError("另一个后台服务正在监听", "busy")
        core = ControlCore(HardwareTransport(), StateStore(state_path))
        server = Server(str(socket_path), core)
        owned_socket = True
        os.chmod(socket_path, 0o666)
        server.timeout = 0.5
        stopping = threading.Event()
        def stop(signum, frame):
            stopping.set()
        signal.signal(signal.SIGTERM, stop)
        signal.signal(signal.SIGINT, stop)
        if core.store.data["restore_enabled"]:
            # Device enumeration may finish slightly after the service starts.
            # Retry only while the device is absent, never after a hardware write.
            for _ in range(20):
                if Path("/dev/clevo_kbd").exists() or stopping.is_set():
                    break
                stopping.wait(0.25)
            if not stopping.is_set():
                try:
                    core.restore()
                    LOG.info("Saved settings restored")
                except ControlError as exc:
                    core.warnings.append(f"开机恢复未完成：{exc}")
                    LOG.warning("Restore failed: %s", exc)
        LOG.info("Listening on %s", socket_path)
        while not stopping.is_set():
            server.handle_request()
    finally:
        if server:
            server.server_close()
        if owned_socket and socket_path.is_socket():
            socket_path.unlink()
        # Keep the inode locked until exit; remove only the PID name we own.
        if args.pid_file and locked:
            try:
                if lock_path.stat().st_ino == os.fstat(lock_fd).st_ino:
                    lock_path.unlink()
            except FileNotFoundError:
                pass
        os.close(lock_fd)


if __name__ == "__main__":
    main()
