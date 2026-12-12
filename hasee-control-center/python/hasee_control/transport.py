"""The original 532-byte ioctl ABI and a strictly opt-in firmware simulator."""
import ctypes
import fcntl
import os
import struct

from .protocol import ControlError


class IoctlRequest(ctypes.Structure):
    _fields_ = [
        ("cmd", ctypes.c_uint32), ("value", ctypes.c_uint32),
        ("extra_len", ctypes.c_uint16), ("extra", ctypes.c_uint8 * 252),
        ("acpi_status", ctypes.c_uint32), ("ret", ctypes.c_uint32),
        ("out_len", ctypes.c_uint32), ("out", ctypes.c_uint8 * 256),
    ]


assert ctypes.sizeof(IoctlRequest) == 532
IOCTL_SEND = (3 << 30) | (ctypes.sizeof(IoctlRequest) << 16) | (ord("K") << 8) | 1


class HardwareTransport:
    demo = False

    def __init__(self, path="/dev/clevo_kbd"):
        self.path = path

    def call(self, fn, value=0, extra=b""):
        if len(extra) > 252:
            raise ControlError("硬件载荷过长", "invalid")
        request = IoctlRequest()
        request.cmd, request.value, request.extra_len = fn, value, len(extra)
        request.extra[:len(extra)] = extra
        data = bytearray(bytes(request))
        fd = None
        try:
            fd = os.open(self.path, os.O_RDWR | os.O_CLOEXEC | os.O_NOFOLLOW)
            fcntl.ioctl(fd, IOCTL_SEND, data, True)
        except FileNotFoundError as exc:
            raise ControlError("未发现 /dev/clevo_kbd；请检查 DKMS、模块加载和本机 DCHU 支持", "no_device") from exc
        except PermissionError as exc:
            raise ControlError("后台服务无法访问驱动；请检查服务身份与模块权限", "permission") from exc
        except OSError as exc:
            raise ControlError(f"驱动请求失败：{exc.strerror}", "hardware") from exc
        finally:
            if fd is not None:
                os.close(fd)
        result = IoctlRequest.from_buffer_copy(data)
        if result.acpi_status:
            raise ControlError(f"ACPI 调用失败：0x{result.acpi_status:x}", "hardware")
        if result.out_len > 256:
            raise ControlError("驱动返回了过长数据", "hardware")
        if fn in {103, 121} and result.ret != fn:
            raise ControlError(f"固件未确认操作（返回 0x{result.ret:x}）", "hardware")
        return result.ret, bytes(result.out[:result.out_len])

    def package(self, fn, minimum=0):
        _, data = self.call(fn)
        if len(data) < minimum:
            raise ControlError(f"固件数据包 {fn} 过短：{len(data)} 字节", "hardware")
        return data


class DemoTransport:
    """In-memory fixture, never selected automatically for missing hardware."""
    demo = True

    def __init__(self):
        self.mode_raw = 2
        self.perf = 3
        self.offset = 0
        self.conf = bytearray(256)
        self.conf[12] = 2
        self.conf[15] = 6
        self.conf[16:32] = bytes([40, 89, 60, 122, 80, 224, 100, 255, 40, 89, 60, 128, 80, 255, 95, 255])
        self.calls = []
        self.pstate = {
            "no_turbo": False, "max_perf_pct": 100, "min_perf_pct": 10,
            "turbo_pct": 48, "status": "active", "driver": "intel_pstate",
            "epp_available": ["performance", "balance_performance",
                               "balance_power", "power"],
            "epp": ["balance_performance"],
        }

    def call(self, fn, value=0, extra=b""):
        self.calls.append((fn, value, bytes(extra)))
        if fn == 13:
            self.conf[14] = self.mode_raw
            return 0, bytes(self.conf)
        if fn == 12:
            buf = bytearray(256)
            maximum = self.mode_raw in {16, 64}
            struct.pack_into(">H", buf, 2, 414 if maximum else 989)
            struct.pack_into(">H", buf, 4, 430 if maximum else 1024)
            buf[16], buf[18] = (255 if maximum else min(255, 89 + self.offset)), 43
            buf[19], buf[21] = (255 if maximum else min(255, 92 + self.offset)), 41
            return 0, bytes(buf)
        if fn == 4:
            buf = bytearray(6)
            buf[2] = [2, 3, 1, 0][self.perf] if len(extra) >= 3 and extra[2] == 0xD8 else 0
            return 0, bytes(buf)
        if fn == 17:
            return 0, bytes(256)
        if fn == 121:
            sub, arg = value >> 24, value & 0xFFFFFF
            if sub == 1:
                self.mode_raw = {0: 2, 1: 16, 2: 8, 5: 1, 6: 4, 7: 64}[arg]
            elif sub == 25:
                self.perf = arg
                self.mode_raw = [128, 2, 8, 2][arg]
            elif sub == 14:
                self.offset = arg
            return fn, b""
        if fn == 14:
            payload = struct.pack("<I", value) + extra
            for i in range(3):
                self.conf[18 + i * 8:22 + i * 8] = payload[2 + i * 4:6 + i * 4]
            return fn, b""
        return fn, b""

    def package(self, fn, minimum=0):
        data = self.call(fn)[1]
        if len(data) < minimum:
            raise ControlError("演示数据包过短", "hardware")
        return data
