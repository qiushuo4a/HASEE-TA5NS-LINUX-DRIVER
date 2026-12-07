#!/bin/sh
# Switch to maxq (quiet) for ~6s, sample the tach registers, restore auto.
BIN=/tmp/clevo-build/clevo-ctl/clevoctl

restore() {
	"$BIN" fan mode auto >/dev/null 2>&1
	echo "--- restored to auto"
}
trap restore EXIT INT TERM

echo "=== before (auto)"
"$BIN" fan status | head -6
"$BIN" fan mode maxq
echo "=== sampling during maxq"
i=0
while [ $i -lt 9 ]; do
	printf '%s  ' "$(date +%T.%N | cut -c1-12)"
	"$BIN" raw 12 | sed -n '3p' | cut -c9-50
	i=$((i + 1))
	sleep 0.7
done
echo "=== mode readback:"
"$BIN" fan status | head -2
"$BIN" fan mode auto
sleep 2
echo "=== after restore"
"$BIN" raw 12 | sed -n '3,4p'
trap - EXIT
