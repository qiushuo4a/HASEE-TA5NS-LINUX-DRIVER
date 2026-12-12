"""Protocol, firmware encoding, persistence and IPC permission regressions."""
import ctypes
import json
from pathlib import Path
import socket
import subprocess
import sys
import tempfile
import threading
import unittest
from unittest.mock import patch

from hasee_control.client import ControlClient
from hasee_control.core import ControlCore, StateStore
from hasee_control.daemon import Server, process_identity
from hasee_control.protocol import ControlError, MAX_MESSAGE, validate
from hasee_control.transport import DemoTransport, HardwareTransport, IOCTL_SEND, IoctlRequest


class FirmwareTests(unittest.TestCase):
    def setUp(self):
        self.transport = DemoTransport()
        self.core = ControlCore(self.transport)

    def test_ioctl_layout_matches_legacy_c(self):
        self.assertEqual(ctypes.sizeof(IoctlRequest), 532)
        self.assertEqual(IoctlRequest.acpi_status.offset, 264)
        self.assertEqual(IoctlRequest.out.offset, 276)
        self.assertEqual(IOCTL_SEND, 0xC2144B01)

    def test_telemetry_is_big_endian_and_rpm_is_estimate(self):
        data = self.core.status()
        self.assertEqual(data["fan"]["fans"][0]["tach"], 989)
        self.assertEqual(data["fan"]["fans"][0]["rpm_estimate"], 1011)
        self.assertEqual(data["fan"]["fans"][0]["duty_percent"], 35)
        self.assertEqual(data["led"]["state_source"], "unknown")
        self.assertIsNone(data["led"]["color"])

    def test_four_performance_modes_and_coupled_fan_state(self):
        for name, raw in (("quiet", 128), ("powersave", 2), ("performance", 8), ("entertainment", 2)):
            data = self.core.handle("perf.set", {"mode": name})
            self.assertEqual(data["performance"]["mode"], name)
            self.assertEqual(data["fan"]["mode_raw"], raw)

    def test_color_encoding_and_brightness_low_byte(self):
        data = self.core.handle("led.set", {"color": [10, 20, 30], "brightness": 4})
        writes = [(fn, value) for fn, value, _ in self.transport.calls if fn == 103]
        self.assertIn((103, 0xF01E0A14), writes)
        self.assertIn((103, 0xF11E0A14), writes)
        self.assertIn((103, 0xF21E0A14), writes)
        self.assertEqual(writes[-1], (103, 0xF40000BF))
        self.assertFalse(data["led"]["hardware_readback"])
        self.core.handle("led.set", {"enabled": False})
        self.assertIn((103, 0xF4000000, b""), self.transport.calls)

    def test_led_off_on_replays_saved_color_and_level(self):
        self.core.handle("led.set", {"color": [10, 20, 30], "brightness": 3})
        self.core.handle("led.set", {"enabled": False})
        self.transport.calls.clear()
        self.core.handle("led.set", {"enabled": True})
        self.assertIn((103, 0xF01E0A14, b""), self.transport.calls)
        self.assertIn((103, 0xF400008F, b""), self.transport.calls)

    def test_effect_then_state_reload_is_valid(self):
        with tempfile.TemporaryDirectory() as folder:
            state = StateStore(Path(folder) / "state.json")
            core = ControlCore(self.transport, state)
            core.handle("led.set", {"color": [20, 30, 40]})
            core.handle("led.set", {"mode": "breath"})
            loaded = StateStore(state.path)
            self.assertIsNone(loaded.warning)
            self.assertNotIn("color", loaded.data["led"])
            self.assertEqual(loaded.data["led"]["mode"], "breath")
            self.assertEqual(state.path.stat().st_mode & 0o777, 0o600)

    def test_curve_encoding_validates_last_segment_and_keeps_safe_mode(self):
        before = self.core.handle("fan.curve.export", {})
        tables = before["tables"]
        tables[0][1] = [60, 128]
        tables[0][2] = [80, 230]
        self.core.handle("fan.curve.import", {"tables": tables, "expert": True})
        write = next(call for call in self.transport.calls if call[0] == 14)
        payload = write[1].to_bytes(4, "little") + write[2]
        self.assertEqual(payload[:6], bytes([0, 0, 60, 128, 80, 230]))
        self.assertEqual(self.transport.mode_raw, 2)
        self.assertEqual(self.core.handle("fan.curve.export", {})["tables"], tables)
        tables[0][2][0] = 101
        calls = len(self.transport.calls)
        with self.assertRaises(ControlError):
            self.core.handle("fan.curve.import", {"tables": tables, "expert": True})
        self.assertFalse(any(c[0] == 14 for c in self.transport.calls[calls:]))

    def test_restore_order_is_performance_fan_offset_led(self):
        self.core.handle("perf.set", {"mode": "performance"})
        self.core.handle("fan.mode", {"mode": "max"})
        self.core.handle("fan.offset", {"percent": 20})
        self.core.handle("led.set", {"color": [0, 255, 0]})
        self.transport.calls.clear()
        self.core.restore()
        writes = [(fn, value) for fn, value, _ in self.transport.calls if fn in (103, 121)]
        self.assertEqual(writes[:3], [(121, 0x19000002), (121, 0x01000001), (121, 0x0E000033)])
        self.assertEqual(writes[3][0], 103)

    def test_restore_off_profile_does_not_enable_saved_zones(self):
        self.core.handle("led.set", {"color": [1, 2, 3]})
        self.core.handle("led.zone", {"zone": "left", "color": [4, 5, 6]})
        self.core.handle("led.set", {"enabled": False})
        saved = dict(self.core.store.data["led"]["zones"])
        self.transport.calls.clear()
        self.core.restore()
        self.assertEqual(self.transport.calls, [(103, 0xF4000000, b"")])
        self.assertEqual(self.core.store.data["led"]["zones"], saved)

    def test_restore_verifies_performance_before_later_writes(self):
        self.core.store.data.update(performance="quiet", fan_offset=10)
        with patch.object(self.core, "_ec_read", return_value=0):
            with self.assertRaises(ControlError) as context:
                self.core.restore()
        self.assertEqual(context.exception.code, "verification")
        self.assertEqual(self.transport.calls, [(121, 0x19000000, b"")])

    def test_restore_verifies_fan_mode(self):
        self.core.store.data["fan_mode"] = "max"
        conf = bytes(self.transport.conf[:14]) + bytes([2]) + bytes(self.transport.conf[15:])
        with patch.object(self.transport, "package", return_value=conf):
            with self.assertRaises(ControlError) as context:
                self.core.restore()
        self.assertEqual(context.exception.code, "unsupported")

    def test_no_os_setting_survives_restore_without_pstate(self):
        with patch.object(self.core, "_apply_pstate_preset") as apply:
            self.core.handle("perf.set", {"mode": "quiet", "no_os": True})
            self.core.restore()
            apply.assert_not_called()
        self.assertTrue(self.core.store.data["performance_no_os"])

    def test_startup_does_not_write_default_settings(self):
        self.assertFalse(self.core.store.data["restore_enabled"])
        self.assertEqual(self.transport.calls, [])

    def test_unstable_modes_are_not_automatically_restored(self):
        with self.assertRaises(ControlError):
            self.core.handle("fan.mode", {"mode": "custom"})
        self.core.handle("fan.mode", {"mode": "custom", "expert": True})
        self.assertIsNone(self.core.store.data["fan_mode"])

    def test_missing_hardware_does_not_silently_enter_demo(self):
        with tempfile.TemporaryDirectory() as folder:
            core = ControlCore(HardwareTransport(str(Path(folder) / "missing")))
            status = core.status()
            self.assertFalse(status["available"])
            self.assertEqual(status["backend"], "hardware")
            self.assertIn("DKMS", status["error"])
            self.assertEqual(status["fan"]["fans"], [])

    def test_short_packet_is_rejected(self):
        with patch.object(self.transport, "package", side_effect=ControlError("short", "hardware")):
            self.assertFalse(self.core.status()["available"])

    def test_invalid_saved_settings_do_not_apply(self):
        with tempfile.TemporaryDirectory() as folder:
            path = Path(folder) / "state.json"
            path.write_text('{"schema":1,"restore_enabled":true,"fan_mode":"custom"}')
            store = StateStore(path)
            self.assertFalse(store.data["restore_enabled"])
            self.assertIsNotNone(store.warning)

    def test_invalid_requests_have_zero_hardware_effects(self):
        for op, args in [
            ("fan.offset", {"percent": True}), ("fan.offset", {"percent": -1}),
            ("led.set", {"color": [256, 0, 0]}), ("led.set", {"brightness": 0}),
            ("led.set", {"enabled": "true"}), ("led.set", {"path": "/etc/passwd"}),
            ("perf.set", {"mode": "performance;id"}), ("fan.mode", {"mode": "custom"}),
            ("settings.restore", {"enabled": 1}), ("raw", {"fn": -1, "value": 0}),
            ("raw", {"fn": 1, "value": 0, "extra": [0] * 253}),
        ]:
            with self.subTest(op=op, args=args), self.assertRaises(ControlError):
                self.core.handle(op, args)
            self.assertEqual(self.transport.calls, [])


class IPCTests(unittest.TestCase):
    def setUp(self):
        self.folder = tempfile.TemporaryDirectory()
        self.path = str(Path(self.folder.name) / "control.sock")
        self.transport = DemoTransport()
        self.server = Server(self.path, ControlCore(self.transport))
        self.thread = threading.Thread(target=self.server.serve_forever, daemon=True)
        self.thread.start()
        self.client = ControlClient(socket_path=self.path)

    def tearDown(self):
        self.server.shutdown()
        self.server.server_close()
        self.thread.join()
        self.folder.cleanup()

    def test_socket_read_and_authorized_write(self):
        self.assertTrue(self.client.request("status")["available"])
        with patch("hasee_control.daemon.authorized", return_value=True):
            data = self.client.request("fan.offset", percent=20)
        self.assertEqual(data["fan"]["offset_percent"], 20)

    def test_socket_denied_write_does_not_reach_hardware(self):
        with patch("hasee_control.daemon.authorized", return_value=False):
            with self.assertRaises(ControlError) as context:
                self.client.request("led.set", enabled=True)
        self.assertEqual(context.exception.code, "permission")
        self.assertEqual(self.transport.calls, [])

    def test_oversized_and_malformed_messages_are_bounded(self):
        for payload in (b'{"op":"status","args":{},"uid":0}\n', b'x' * (MAX_MESSAGE + 1) + b'\n'):
            with socket.socket(socket.AF_UNIX) as conn:
                conn.connect(self.path)
                conn.sendall(payload)
                reply = conn.recv(4096)
            self.assertFalse(json.loads(reply)["ok"])
        self.assertEqual(self.transport.calls, [])

    def test_process_identity_is_current_kernel_identity(self):
        import os
        identity = process_identity(os.getpid(), os.getuid())
        self.assertTrue(identity.startswith(str(os.getpid()) + ","))
        self.assertTrue(identity.endswith("," + str(os.getuid())))


class PstateTests(unittest.TestCase):
    def setUp(self):
        self.transport = DemoTransport()
        self.core = ControlCore(self.transport)

    def test_status_reports_pstate_and_presets(self):
        pstate = self.core.status()["pstate"]
        self.assertTrue(pstate["available"])
        self.assertEqual(pstate["max_perf_pct"], 100)
        self.assertEqual(pstate["min_perf_pct"], 10)
        self.assertEqual(pstate["presets"]["performance"]["max_perf_pct"], 100)
        self.assertIn("performance", pstate["epp_available"])

    def test_preview_clamps_extreme_values_without_writing(self):
        preview = self.core.pstate_preview({"max_perf_pct": 1, "min_perf_pct": 200})
        self.assertTrue(preview["available"])
        self.assertEqual(preview["target"]["max_perf_pct"], 10)
        self.assertEqual(preview["target"]["min_perf_pct"], 10)
        self.assertEqual(preview["clamped"], {"max_perf_pct": 10, "min_perf_pct": 10})
        self.assertEqual(self.transport.pstate["max_perf_pct"], 100)

    def test_set_clamps_and_persists_custom_profile(self):
        with tempfile.TemporaryDirectory() as folder:
            store = StateStore(Path(folder) / "state.json")
            core = ControlCore(self.transport, store)
            status = core.handle("pstate.set", {"max_perf_pct": 70, "min_perf_pct": 90,
                                                "no_turbo": True, "epp": "power"})
            self.assertEqual(status["pstate"]["max_perf_pct"], 70)
            self.assertEqual(status["pstate"]["min_perf_pct"], 70)
            self.assertTrue(status["pstate"]["no_turbo"])
            self.assertEqual(store.data["pstate_custom"]["max_perf_pct"], 70)
            self.assertEqual(store.data["pstate_custom"]["min_perf_pct"], 70)
            self.assertEqual(store.data["pstate_custom"]["epp"], "power")

    def test_perf_switch_overwrites_pstate_and_clears_custom(self):
        self.core.handle("pstate.set", {"max_perf_pct": 70, "epp": "power"})
        self.assertIsNotNone(self.core.store.data["pstate_custom"])
        status = self.core.handle("perf.set", {"mode": "performance"})
        self.assertEqual(status["pstate"]["max_perf_pct"], 100)
        self.assertEqual(status["pstate"]["min_perf_pct"], 20)
        self.assertFalse(status["pstate"]["no_turbo"])
        self.assertIn("performance", status["pstate"]["epp"])
        self.assertIsNone(self.core.store.data["pstate_custom"])

    def test_restore_applies_preset_then_custom_pstate(self):
        self.core.handle("perf.set", {"mode": "quiet"})
        self.core.handle("pstate.set", {"max_perf_pct": 55, "min_perf_pct": 15})
        self.transport.pstate.update({"max_perf_pct": 100, "min_perf_pct": 10, "no_turbo": False})
        self.core.restore()
        self.assertEqual(self.transport.pstate["max_perf_pct"], 55)
        self.assertEqual(self.transport.pstate["min_perf_pct"], 15)

    def test_kernel_floor_is_reported_as_effective_clamp(self):
        current = {"available": True, "no_turbo": True, "max_perf_pct": 100,
                   "min_perf_pct": 17, "turbo_pct": 48, "status": "active",
                   "driver": "intel_pstate", "epp_available": ["power"]}
        accepted = {"available": True, "no_turbo": False, "max_perf_pct": 70,
                    "min_perf_pct": 17, "turbo_pct": 48, "status": "active",
                    "driver": "intel_pstate", "epp_available": ["power"]}
        self.transport.demo = False
        with patch.object(self.core, "_pstate_current", side_effect=[current, accepted, accepted]), \
             patch.object(self.core, "_write_epp", return_value=0), \
             patch.object(self.core, "_epp_status", return_value=["power"]), \
             patch("pathlib.Path.write_text"):
            status = self.core.handle("pstate.set", {"max_perf_pct": 70, "min_perf_pct": 15,
                                                     "no_turbo": False})
        self.assertEqual(status["pstate"]["min_perf_pct"], 17)
        self.assertIn("min_perf_pct 15→17", status["warnings"][-1])
        self.assertEqual(self.core.store.data["pstate_custom"]["min_perf_pct"], 17)

    def test_pstate_schema_rejects_bad_values(self):
        for args in ({"max_perf_pct": 101}, {"min_perf_pct": -1},
                     {"no_turbo": "yes"}, {"epp": "bogus"}, {}):
            with self.subTest(args=args), self.assertRaises(ControlError):
                validate("pstate.set", args)
        self.assertEqual(self.transport.pstate["max_perf_pct"], 100)


class DaemonLifecycleTests(unittest.TestCase):
    def test_shutdown_during_device_wait_skips_restore(self):
        from hasee_control import daemon
        stopping = threading.Event()
        stopping.set()
        core = ControlCore(DemoTransport())
        core.store.data["restore_enabled"] = True
        with tempfile.TemporaryDirectory() as folder:
            with patch.object(daemon.os, "geteuid", return_value=0), \
                 patch.object(daemon, "secure_directory"), \
                 patch.object(daemon.signal, "signal"), \
                 patch.object(daemon.threading, "Event", return_value=stopping), \
                 patch.object(daemon, "ControlCore", return_value=core), \
                 patch.object(core, "restore") as restore:
                daemon.main(["--socket", str(Path(folder) / "control.sock"),
                             "--state", str(Path(folder) / "state.json")])
                restore.assert_not_called()


class CLITests(unittest.TestCase):
    def test_invalid_cli_range_exits_before_connecting(self):
        proc = subprocess.run([sys.executable, "-m", "hasee_control.cli", "--dry-run", "led", "bright", "5"], capture_output=True, text=True)
        self.assertEqual(proc.returncode, 2)
        self.assertIn("亮度", proc.stderr)

    def test_demo_json_and_legacy_led_alias(self):
        from hasee_control.cli import main
        from contextlib import redirect_stdout
        import io
        stream = io.StringIO()
        with redirect_stdout(stream):
            rc = main(["--demo", "--json", "color", "1", "2", "3"], compatibility="ledctl")
        self.assertEqual(rc, 0)
        self.assertEqual(json.loads(stream.getvalue())["led"]["color"], [1, 2, 3])


if __name__ == "__main__":
    unittest.main()
