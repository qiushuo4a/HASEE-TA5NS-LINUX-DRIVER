#!/bin/sh
# Compare thermal policy under identical CPU load in quiet vs performance.
BIN=/tmp/clevo-build/clevo-ctl/clevoctl
NCPU=$(nproc)

load_once() {
	# $1 = seconds, $2 = label
	i=0
	while [ $i -lt "$NCPU" ]; do
		( end=$(( $(date +%s) + $1 )); while [ "$(date +%s)" -lt "$end" ]; do :; done ) &
		i=$((i + 1))
	done
	sleep $(( $1 - 3 ))
	echo "  [$2] $1s in : $(cat /sys/class/thermal/thermal_zone*/temp | sort -n | tail -1) m°C  $("$BIN" fan status | sed -n '3p')"
	sleep 3
	wait
	echo "  [$2] done   : $(cat /sys/class/thermal/thermal_zone*/temp | sort -n | tail -1) m°C  $("$BIN" fan status | sed -n '3p')"
}

restore() {
	"$BIN" perf entertainment >/dev/null 2>&1
	echo "--- restored to entertainment"
}
trap restore EXIT INT TERM

echo "== load test, 15s x $NCPU threads, per mode"
for m in quiet performance; do
	echo "-- mode $m ($("$BIN" perf "$m" >/dev/null; "$BIN" perf | head -1))"
	sleep 2
	load_once 15 "$m"
	sleep 8
done
trap - EXIT
restore
