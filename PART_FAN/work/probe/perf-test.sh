#!/bin/sh
# Performance-mode round trip, restoring the original mode at the end.
BIN=/tmp/clevo-build/clevo-ctl/clevoctl

show() {
	echo "  firmware read : $("$BIN" perf | head -1)"
	echo "  epp           : $(cat /sys/devices/system/cpu/cpu0/cpufreq/energy_performance_preference 2>/dev/null)"
	echo "  cpu fan       : $("$BIN" fan status | sed -n '3p')"
	echo "  gpu fan       : $("$BIN" fan status | sed -n '4p')"
	echo "  pkg temp      : $(cat /sys/class/thermal/thermal_zone*/temp 2>/dev/null | sort -n | tail -1)"
}

restore() {
	"$BIN" perf entertainment >/dev/null 2>&1
	"$BIN" fan mode auto >/dev/null 2>&1
	echo "--- restored: entertainment / fan auto"
}
trap restore EXIT INT TERM

echo "=== state before"
show
for m in performance quiet entertainment; do
	echo "=== set $m"
	"$BIN" perf "$m"
	sleep 4
	show
done
trap - EXIT
echo "=== final"
show
