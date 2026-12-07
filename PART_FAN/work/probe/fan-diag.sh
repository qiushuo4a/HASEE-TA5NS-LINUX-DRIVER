#!/bin/sh
# Diagnostic: switch the fan to max, sample PK0C raw bytes densely, restore auto.
BIN=/tmp/clevo-build/clevo-ctl/clevoctl

restore() {
	"$BIN" fan mode auto >/dev/null 2>&1
	echo "--- restored to auto"
}
trap restore EXIT INT TERM

echo "=== before (auto)"
"$BIN" raw 12 | sed -n '3,4p'
"$BIN" fan mode max
echo "=== sampling during max (every 0.7s)"
i=0
while [ $i -lt 14 ]; do
	printf '%s  ' "$(date +%T.%N | cut -c1-12)"
	"$BIN" raw 12 | sed -n '3p' | cut -c9-50
	i=$((i + 1))
	sleep 0.7
done
echo "=== set back to auto, sample again"
"$BIN" fan mode auto
sleep 2
"$BIN" raw 12 | sed -n '3,4p'
trap - EXIT
