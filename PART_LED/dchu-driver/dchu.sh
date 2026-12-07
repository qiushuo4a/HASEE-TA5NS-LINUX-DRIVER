#!/bin/sh
# dchu.sh - drive the Clevo/Insyde DCHU keyboard backlight from Linux.
#
# Reverse engineered from Control Center 3.0 (see ../逆向报告.md / 真机测试记录.md).
# Every LED command goes through  \_SB.DCHU._DSM(uuid, 0, 103, buf)  where the
# 4-byte payload encodes a prefix + parameters:
#
#   0xF0|0xF1|0xF2|0xF3|0xF6 + colour   zone colour  (left/mid/right/bar/logo)
#                                        colour = (B<<16)|(R<<8)|G
#   0xF4 + level                        brightness (47/95/143/191 for 1..4)
#   0xE0 + flags                        on/off + per-zone enable bits
#
# Usage (needs root):
#   ./dchu.sh status
#   ./dchu.sh bright 4
#   ./dchu.sh on
#   ./dchu.sh off
#   ./dchu.sh color 255 0 0          # all three zones
#   ./dchu.sh zone 0 255 0 0         # single zone: 0=left 1=mid 2=right
#   ./dchu.sh raw F40000BF           # raw 32-bit little-endian payload
#
# The payload is handed to the probe module, so root and the built .ko are
# required.  Nothing is persisted: a reboot restores the firmware defaults.

set -e
DIR=$(cd "$(dirname "$0")" && pwd)
KO="$DIR/dchu_acpi.ko"
LOAD="$DIR/modload"

[ "$(id -u)" = 0 ] || { echo "must run as root" >&2; exit 1; }
[ -x "$LOAD" ] && [ -f "$KO" ] || { echo "build first: make" >&2; exit 1; }

# currentstate PORTION: issue one _DSM(103) write with a 32-bit value
write32() {
	_hex=$1
	"$LOAD" -r dchu_acpi 2>/dev/null || true
	"$LOAD" "$KO" "cmd=103 payload=$_hex" >/dev/null
	"$LOAD" -r dchu_acpi 2>/dev/null || true
	_rc=$?
	echo "wrote 0x$_hex"
}

# enhex VALUE -> 8 hex digits, little endian (byte order the kernel sees)
le32() {
	v=$1
	b0=$(( v         & 255))
	b1=$(( (v >> 8)  & 255))
	b2=$(( (v >> 16) & 255))
	b3=$(( (v >> 24) & 255))
	printf '%02x%02x%02x%02x' "$b0" "$b1" "$b2" "$b3"
}

cmd=${1:-status}
shift 2>/dev/null || true

case "$cmd" in
status)
	"$LOAD" -r dchu_acpi 2>/dev/null || true
	"$LOAD" "$KO" cmd=13 >/dev/null
	"$LOAD" -r dchu_acpi 2>/dev/null || true
	echo "--- _DSM(13): capability buffer ---"
	dmesg | grep 'dchu: _DSM' | tail -12
	echo "--- _DSM(96) / _DSM(122): capability bitmaps ---"
	for c in 96 122; do
		"$LOAD" "$KO" "cmd=$c" >/dev/null
		"$LOAD" -r dchu_acpi 2>/dev/null || true
	done
	dmesg | grep 'dchu: _DSM integer' | tail -3
	;;
bright)
	lvl=${1:-4}
	case "$lvl" in
	1) v=47 ;; 2) v=95 ;; 3) v=143 ;; 4) v=191 ;; 0) v=0 ;; *) v=$lvl ;;
	esac
	write32 "$(le32 $((0xF4000000 + v)))"
	;;
on)
	# status=1, low bits 7, left/mid/right enabled
	write32 "$(le32 $((0xE0000000 + 7 + 0x1000 + 0x10000 + 0x20000 + 0x40000)))"
	;;
off)
	write32 "$(le32 $((0xE0000007)))"
	;;
color)
	r=${1:-255}; g=${2:-0}; b=${3:-0}
	c=$(( (b << 16) | (r << 8) | g ))
	for part in 0xF0 0xF1 0xF2; do
		write32 "$(le32 $(( (part << 24) + c )))"
	done
	;;
zone)
	z=${1:-0}; r=${2:-255}; g=${3:-0}; b=${4:-0}
	case "$z" in
	0) part=0xF0 ;; 1) part=0xF1 ;; 2) part=0xF2 ;; *) part=0xF0 ;;
	esac
	c=$(( (b << 16) | (r << 8) | g ))
	write32 "$(le32 $(( (part << 24) + c )))"
	;;
raw)
	[ -n "$1" ] || { echo "raw needs 8 hex digits" >&2; exit 1; }
	write32 "$1"
	;;
*)
	sed -n '2,26p' "$0"
	exit 1
	;;
esac
