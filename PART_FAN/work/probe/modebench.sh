#!/bin/sh
# One measurement pass: set firmware perf mode, apply CPU load, report clocks.
# usage: modebench.sh <mode>
BIN=/usr/bin/clevoctl
MODE=$1

pkg() {
	for h in /sys/class/hwmon/hwmon*; do
		if [ "$(cat "$h/name" 2>/dev/null)" = coretemp ]; then
			cat "$h/temp1_input" 2>/dev/null
			return
		fi
	done
	echo 0
}

freq() {
	awk -F: '/cpu MHz/{s += $2; n++} END{if (n) printf "%.0f", s / n}' /proc/cpuinfo
}

[ -n "$MODE" ] || { echo "usage: $0 <mode>"; exit 2; }

"$BIN" perf --no-os "$MODE" >/dev/null || exit 1
sleep 2

N=$(nproc)
i=0
while [ $i -lt "$N" ]; do
	timeout 12 yes >/dev/null 2>&1 &
	i=$((i + 1))
done
sleep 9

echo "mode=$MODE  avg=$(freq)MHz  pkg=$(pkg)mC"
"$BIN" fan status | sed -n '2,4p'
wait
