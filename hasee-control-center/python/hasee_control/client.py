"""Unprivileged IPC client. Requests are never retried after transmission."""
import json
import socket

from .protocol import ControlError, MAX_MESSAGE, SOCKET_PATH, validate


class ControlClient:
    def __init__(self, demo=False, socket_path=None):
        self.socket_path = socket_path or SOCKET_PATH
        self.core = None
        if demo:
            from .core import ControlCore
            from .transport import DemoTransport
            self.core = ControlCore(DemoTransport())

    def request(self, op, **kwargs):
        args = validate(op, kwargs)
        if self.core is not None:
            return self.core.handle(op, args)
        payload = json.dumps({"op": op, "args": args}, ensure_ascii=False).encode() + b"\n"
        if len(payload) > MAX_MESSAGE:
            raise ControlError("请求过大", "invalid")
        sent = False
        with socket.socket(socket.AF_UNIX, socket.SOCK_STREAM) as connection:
            connection.settimeout(15)
            try:
                connection.connect(self.socket_path)
                # Mark even a partial send as uncertain; do not resubmit writes.
                sent = True
                connection.sendall(payload)
                with connection.makefile("rb") as stream:
                    line = stream.readline(MAX_MESSAGE + 1)
            except (FileNotFoundError, ConnectionRefusedError) as exc:
                raise ControlError("后台服务未运行；请检查 hasee-control 服务是否已启动", "unavailable") from exc
            except OSError as exc:
                message = "通信中断，操作结果未知。请刷新状态后判断，请勿自动重试" if sent else f"无法连接后台服务：{exc.strerror}"
                raise ControlError(message, "uncertain" if sent else "unavailable") from exc
        if len(line) > MAX_MESSAGE or not line.endswith(b"\n"):
            raise ControlError("后台响应不完整，操作结果未知；请刷新状态", "uncertain")
        try:
            response = json.loads(line)
            if not isinstance(response, dict) or type(response.get("ok")) is not bool:
                raise ValueError("bad response")
            if response["ok"]:
                if not isinstance(response.get("data"), dict):
                    raise ValueError("bad data")
                return response["data"]
            error = response["error"]
            if not isinstance(error, dict) or not isinstance(error.get("message"), str):
                raise ValueError("bad error")
        except (ValueError, KeyError, TypeError, UnicodeError) as exc:
            raise ControlError("后台响应格式错误，操作结果未知", "uncertain") from exc
        raise ControlError(error["message"], error.get("code", "failed"))
