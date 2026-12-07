#!/bin/sh
# Build a Debian package for clevo-kbd.
#
#   ./packaging/build-deb.sh [output-dir]
#
# Produces clevo-kbd_<version>_amd64.deb containing:
#   /usr/src/clevo-kbd-<version>/   DKMS source tree (rebuilt on every kernel)
#   /usr/bin/ledctl                 userspace tool (kernel independent)
#   /etc/modprobe.d/clevo_kbd.conf
#   /usr/lib/udev/rules.d/99-clevo-kbd.rules
#
# Requires: gcc, dpkg-deb (run it on any Debian/Ubuntu machine).
set -eu

NAME=clevo-kbd
VERSION=1.0.0
ARCH=amd64
HERE=$(cd "$(dirname "$0")/.." && pwd)
OUT=${1:-$HERE/dist}
STAGE=$(mktemp -d)

trap 'rm -rf "$STAGE"' EXIT

echo "== staging in $STAGE"
mkdir -p "$STAGE/DEBIAN"
mkdir -p "$STAGE/usr/src/$NAME-$VERSION"
mkdir -p "$STAGE/usr/bin"
mkdir -p "$STAGE/etc/modprobe.d"
mkdir -p "$STAGE/usr/lib/udev/rules.d"
mkdir -p "$STAGE/usr/share/doc/$NAME"

# --- DKMS source tree -------------------------------------------------------
install -m 644 "$HERE/kernel/clevo_kbd.c"    "$STAGE/usr/src/$NAME-$VERSION/"
install -m 644 "$HERE/kernel/clevo_kbd.h"    "$STAGE/usr/src/$NAME-$VERSION/"
install -m 644 "$HERE/debian/dkms.conf"      "$STAGE/usr/src/$NAME-$VERSION/"
# kbuild needs a Makefile that names the module; DKMS supplies -C/-M itself
printf 'obj-m += clevo_kbd.o\n' > "$STAGE/usr/src/$NAME-$VERSION/Makefile"

# --- userspace --------------------------------------------------------------
echo "== building ledctl"
cc -O2 -Wall -Wextra -o "$STAGE/usr/bin/ledctl" "$HERE/src/ledctl.c"
chmod 755 "$STAGE/usr/bin/ledctl"

# --- config -----------------------------------------------------------------
install -m 644 "$HERE/modprobe.d/clevo_kbd.conf"        "$STAGE/etc/modprobe.d/clevo_kbd.conf"
install -m 644 "$HERE/debian/clevo-kbd.rules"           "$STAGE/usr/lib/udev/rules.d/99-clevo-kbd.rules"
install -m 644 "$HERE/README.md"                        "$STAGE/usr/share/doc/$NAME/README.md"

# --- control files ----------------------------------------------------------
install -m 644 "$HERE/debian/control" "$STAGE/DEBIAN/control"
for f in postinst prerm postrm; do
	install -m 755 "$HERE/debian/$f" "$STAGE/DEBIAN/$f"
done

cat > "$STAGE/DEBIAN/conffiles" <<'EOF'
/etc/modprobe.d/clevo_kbd.conf
EOF

# --- build ------------------------------------------------------------------
mkdir -p "$OUT"
DEB="$OUT/${NAME}_${VERSION}_${ARCH}.deb"
echo "== building $DEB"
dpkg-deb --root-owner-group -Zxz --build "$STAGE" "$DEB"
dpkg-deb --info "$DEB"
echo
echo "== done: $DEB"
