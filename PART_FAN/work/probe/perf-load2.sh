#!/bin/sh
# quiet vs performance thermal policy under identical full CPU load.
BIN=/tmp/clevo-build/clevo-ctl/clevoctl
N=$(nproc)

temp() { cat /sys/class/thermal/thermal_zone*/temp 2>/dev/null | sort -n | tail -1; }
fan()  { "$BIN" fan status | sed -n '2,4p' | tr '\n' ' '; }

restore() {
	"$BIN" perf entertainment >/dev/null 2>&1
	"$BIN" fan mode auto >/dev/null 2>&1
	echo "--- restored: entertainment + fan auto"
}
trap restore EXIT INT TERM

load() {	# $1 seconds
	i=0
	while [ $i -lt "$N" ]; do
		timeout "$1" yes >/dev/null 2>&1 &
		i=$((i + 1))
	done
	sleep $(( $1 - 3 ))
	echo "    mid: $(temp) m°C | $(fan)"
	sleep 3
	wait
	echo "    end: $(temp) m°C | $(fan)"
}

for m in quiet performance; do
	"$BIN" perf "$m" >/dev/null
	echo "== $m  ($("$BIN" perf | head -1))"
	sleep 2
	load 15
	echo "    cooling 10s"
	sleep 10
done
trap - EXIT
restore
