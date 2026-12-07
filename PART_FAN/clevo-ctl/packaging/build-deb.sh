#!/bin/sh
# Build a small .deb for clevoctl.  Userspace only: the kernel side is the
# existing clevo-kbd DKMS package which provides /dev/clevo_kbd.
#
#   ./packaging/build-deb.sh            # -> dist/clevo-ctl_<ver>_amd64.deb
#
# The package installs BOTH init flavours and activates whichever the running
# system uses (systemd unit + SysV script), so it works on MX/antiX (sysvinit)
# and on systemd distributions alike.
set -eu

here=$(cd "$(dirname "$0")/.." && pwd)
ver=$(sed -n 's/^#define CLEVOCTL_VERSION "\(.*\)"/\1/p' "$here/include/clevoctl.h")
[ -n "${ver:-}" ] || ver=1.0.0
arch=amd64
root=$(mktemp -d)
trap 'rm -rf "$root"' EXIT

make -C "$here" >/dev/null

install -d "$root/DEBIAN" "$root/usr/bin" "$root/lib/systemd/system" \
	"$root/etc/init.d" "$root/usr/share/doc/clevo-ctl" "$root/etc/clevoctl"
install -m 0755 "$here/clevoctl" "$root/usr/bin/clevoctl"
install -m 0755 "$here/init.d/clevoctl" "$root/etc/init.d/clevoctl"
install -m 0644 "$here/systemd/clevoctl.service" \
	"$root/lib/systemd/system/clevoctl.service"
install -m 0644 "$here/README.md" "$root/usr/share/doc/clevo-ctl/README.md"
install -m 0644 "$here/init.d/clevoctl" \
	"$root/usr/share/doc/clevo-ctl/clevoctl.init.d"

cat >"$root/DEBIAN/control" <<EOF
Package: clevo-ctl
Version: $ver
Section: utils
Priority: optional
Architecture: $arch
Depends: clevo-kbd
Maintainer: Rea-Hasee <none@example.invalid>
Description: Clevo/Insyde DCHU fan curve and performance mode control
 User space front end for \_SB.DCHU on Hasee/Clevo laptops: fan speed and
 custom fan curves, fan telemetry and the four firmware performance modes
 (quiet / powersave / performance / entertainment) plus intel_pstate EPP.
 Needs the clevo-kbd kernel module, which provides /dev/clevo_kbd.
 Works under sysvinit (rc.d script) and systemd (unit), and needs no
 writable state directory at run time.
EOF

cat >"$root/DEBIAN/postinst" <<'EOF'
#!/bin/sh
set -e

if [ -d /run/systemd/system ]; then
	systemctl daemon-reload >/dev/null 2>&1 || true
	systemctl enable clevoctl.service >/dev/null 2>&1 || true
else
	if command -v update-rc.d >/dev/null 2>&1; then
		update-rc.d clevoctl defaults >/dev/null 2>&1 || true
	elif command -v rc-update >/dev/null 2>&1; then
		rc-update add clevoctl default >/dev/null 2>&1 || true
	else
		# No rc tool (MX live without sysvinit-utils): the boot hook has to
		# be added explicitly, see the hint printed below.
		RC_HINT=1
	fi
fi

if [ "${RC_HINT:-0}" = 1 ]; then
	echo "no update-rc.d / rc-update found: enable the boot hook with"
	echo "    sudo clevoctl boot enable"
fi

if [ -c /dev/clevo_kbd ] || modprobe -n clevo_kbd >/dev/null 2>&1; then
	echo "clevoctl installed.  Try:  sudo clevoctl fan status"
else
	echo "clevoctl installed, but the clevo-kbd module is missing." >&2
	echo "Install clevo-kbd (DKMS) first, then: sudo modprobe clevo_kbd" >&2
fi
exit 0
EOF
chmod 0755 "$root/DEBIAN/postinst"

cat >"$root/DEBIAN/prerm" <<'EOF'
#!/bin/sh
set -e
if [ -d /run/systemd/system ]; then
	systemctl disable clevoctl.service >/dev/null 2>&1 || true
elif command -v update-rc.d >/dev/null 2>&1; then
	update-rc.d clevoctl remove >/dev/null 2>&1 || true
fi
exit 0
EOF
chmod 0755 "$root/DEBIAN/prerm"

cat >"$root/DEBIAN/postrm" <<'EOF'
#!/bin/sh
set -e
if [ -d /run/systemd/system ]; then
	systemctl daemon-reload >/dev/null 2>&1 || true
fi
exit 0
EOF
chmod 0755 "$root/DEBIAN/postrm"

mkdir -p "$here/dist"
dpkg-deb --root-owner-group -Zxz --build "$root" \
	"$here/dist/clevo-ctl_${ver}_${arch}.deb"
echo "built $here/dist/clevo-ctl_${ver}_${arch}.deb"
