#!/bin/sh
# Raise the fan curve to ~60% at 44C, sample the tach registers, restore the
# raw backup taken beforehand and verify the result is byte identical.
BIN=/tmp/clevo-build/clevo-ctl/clevoctl
BAK=/tmp/fanbak/original.curve

restore() {
	"$BIN" fan curve load "$BAK" >/dev/null 2>&1
	"$BIN" fan mode auto >/dev/null 2>&1
	echo "--- restored from $BAK"
}
trap restore EXIT INT TERM

echo "=== before"
"$BIN" fan status | head -6
echo "=== apply higher curve (cpu 42:60,80:95 / gpu 42:60,80:95)"
"$BIN" fan curve set --cpu 42:60,80:95 --gpu 42:60,80:95
i=0
while [ $i -lt 10 ]; do
	printf '%s  ' "$(date +%T.%N | cut -c1-12)"
	"$BIN" raw 12 | sed -n '3,4p' | tr '\n' ' ' | cut -c1-70
	echo
	i=$((i + 1))
	sleep 0.8
done
echo "=== restore + verify"
restore
trap - EXIT
sleep 1
"$BIN" fan curve save /tmp/fanbak/restored.curve
echo "--- diff original vs restored:"
diff /tmp/fanbak/original.curve /tmp/fanbak/restored.curve && echo "IDENTICAL"
"$BIN" fan status | head -6
