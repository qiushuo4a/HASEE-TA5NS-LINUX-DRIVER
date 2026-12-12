#!/usr/bin/env python3
# SPDX-License-Identifier: GPL-2.0-only
"""Build architecture-independent application and DKMS Debian packages.

Run from any directory: python3 packaging/build_deb.py [--output PATH]
No root, pip dependency, network access or target kernel headers are needed.
A TemporaryDirectory owns staging and cleanup; no shell rm is involved.
"""
from __future__ import annotations

import argparse
import ast
from datetime import datetime, timezone
import hashlib
import os
from pathlib import Path
import shutil
import stat
import subprocess
import sys
import tempfile
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parent.parent
VERSION = "2.0.1"
DRIVER_VERSION = "2.0.0"
APP = "hasee-control-center"
DRIVER = "clevo-kbd-dkms"
EPOCH = int(os.environ.get("SOURCE_DATE_EPOCH", datetime(2026, 12, 8, tzinfo=timezone.utc).timestamp()))


class Package:
    def __init__(self, root: Path, name: str):
        self.root = root
        self.name = name
        self.conffiles: list[str] = []
        self.directory("DEBIAN")

    def directory(self, relative: str, mode: int = 0o755) -> Path:
        target = self.root / relative
        if Path(relative).is_absolute() or ".." in Path(relative).parts:
            raise ValueError(f"unsafe staging path: {relative}")
        target.mkdir(parents=True, exist_ok=True)
        target.chmod(mode)
        return target

    def copy(self, source: str | Path, relative: str, mode: int = 0o644,
             config: bool = False) -> None:
        source = ROOT / source
        if source.is_symlink() or not source.is_file():
            raise ValueError(f"required regular input file missing/unsafe: {source}")
        target = self.root / relative
        self.directory(str(Path(relative).parent))
        shutil.copyfile(source, target)
        target.chmod(mode)
        if config:
            self.conffiles.append("/" + relative)

    def text(self, relative: str, text: str, mode: int = 0o644) -> None:
        target = self.root / relative
        self.directory(str(Path(relative).parent))
        target.write_text(text, encoding="utf-8")
        target.chmod(mode)

    def documentation(self) -> None:
        destination = f"usr/share/doc/{self.name}"
        self.copy("LICENSE", f"{destination}/copyright")
        self.copy("README.md", f"{destination}/README.md")
        for source in sorted((ROOT / "docs").rglob("*")):
            if source.is_file() and source.suffix.lower() in {".md", ".txt", ".png"}:
                self.copy(source, f"{destination}/docs/{source.relative_to(ROOT / 'docs')}")

    def finalize(self, fields: dict[str, str]) -> None:
        payload = [p for p in self.root.rglob("*") if p.is_file() and
                   "DEBIAN" not in p.relative_to(self.root).parts]
        size = (sum(p.stat().st_size for p in payload) + 1023) // 1024
        self.text("DEBIAN/control", "\n".join(f"{k}: {v}" for k, v in fields.items()) +
                  f"\nInstalled-Size: {size}\n")
        self.text("DEBIAN/md5sums", "".join(
            hashlib.md5(p.read_bytes()).hexdigest() + "  " +
            p.relative_to(self.root).as_posix() + "\n" for p in sorted(payload)))
        if self.conffiles:
            self.text("DEBIAN/conffiles", "\n".join(sorted(self.conffiles)) + "\n")
        for path in [self.root, *self.root.rglob("*")]:
            os.utime(path, (EPOCH, EPOCH), follow_symlinks=False)


def common_fields(name: str, version: str = VERSION) -> dict[str, str]:
    return {"Package": name, "Version": version, "Section": "utils",
            "Priority": "optional", "Architecture": "all",
            "Maintainer": "Rea-Hasee contributors <maintainers@example.invalid>"}


def application(stage: Path) -> Package:
    package = Package(stage, APP)
    sources = ROOT / "python" / "hasee_control"
    if not (sources / "__init__.py").is_file():
        raise ValueError("python/hasee_control/__init__.py is required")
    for source in sorted(sources.rglob("*.py")):
        if "__pycache__" in source.parts:
            continue
        package.copy(source, f"usr/lib/{APP}/hasee_control/{source.relative_to(sources)}")
    package.copy("python/daemon.py", f"usr/lib/{APP}/daemon.py")
    package.copy("packaging/sysv_service.py", f"usr/lib/{APP}/service_helper.py")
    for command in ("hasee-control", "hasee-control-center", "clevoctl", "ledctl"):
        package.copy(f"bin/{command}", f"usr/bin/{command}", 0o755)
    package.copy("data/hasee-control.service", "lib/systemd/system/hasee-control.service")
    package.copy("data/hasee-control.init", "etc/init.d/hasee-control", 0o755, config=True)
    package.copy("data/hasee-control.logrotate", "etc/logrotate.d/hasee-control-center", config=True)
    package.copy("data/org.reahasee.control-center.policy",
                 "usr/share/polkit-1/actions/org.reahasee.control-center.policy")
    package.copy("data/49-hasee-control.rules", "usr/share/polkit-1/rules.d/49-hasee-control.rules")
    package.copy("data/org.reahasee.ControlCenter.desktop",
                 "usr/share/applications/org.reahasee.ControlCenter.desktop")
    package.copy("data/org.reahasee.ControlCenter.svg",
                 "usr/share/icons/hicolor/scalable/apps/org.reahasee.ControlCenter.svg")
    package.directory("var/lib/hasee-control", 0o700)
    package.documentation()
    for script in ("postinst", "prerm", "postrm"):
        package.copy(f"packaging/app/{script}", f"DEBIAN/{script}", 0o755)
    fields = common_fields(APP)
    fields.update({
        "Depends": f"python3 (>= 3.11), python3-gi, python3-gi-cairo, gir1.2-gtk-4.0, polkitd, {DRIVER} (= {DRIVER_VERSION}), adduser, init-system-helpers (>= 1.54~)",
        # The former clevo-kbd package also owned the ledctl executable.
        "Conflicts": "clevo-ctl, clevo-kbd",
        "Replaces": "clevo-ctl, clevo-kbd",
        "Description": "GTK4 control center for Hasee/Clevo fans, performance and lighting\n"
                       " A small GTK4 interface and unified command line, backed by a privileged\n"
                       " Unix-socket service. Active desktop users are authorized with polkit;\n"
                       " remote users require explicit hasee-control group membership.\n"
                       " Includes systemd and SysV init service integration.",
    })
    package.finalize(fields)
    return package


def driver(stage: Path) -> Package:
    package = Package(stage, DRIVER)
    for name in ("clevo_kbd.c", "clevo_kbd.h", "Makefile", "dkms.conf"):
        package.copy(f"kernel/{name}", f"usr/src/clevo-kbd-{DRIVER_VERSION}/{name}")
    package.copy("LICENSE", f"usr/src/clevo-kbd-{DRIVER_VERSION}/LICENSE")
    package.copy("data/99-clevo-kbd.rules", "usr/lib/udev/rules.d/99-clevo-kbd.rules")
    package.copy("data/hasee-control.modules-load.conf",
                 "etc/modules-load.d/hasee-control.conf", config=True)
    package.documentation()
    for script in ("postinst", "prerm", "postrm"):
        package.copy(f"packaging/dkms/{script}", f"DEBIAN/{script}", 0o755)
    fields = common_fields(DRIVER, DRIVER_VERSION)
    fields.update({
        "Section": "kernel",
        "Depends": "dkms (>= 3.0), kmod",
        "Recommends": "linux-headers-amd64 | linux-headers-generic | linux-headers",
        "Conflicts": "clevo-kbd",
        "Replaces": "clevo-kbd",
        "Description": "DKMS source for the privileged Clevo/Insyde DCHU transport\n"
                       " Rebuilds clevo_kbd for installed and future kernels using DKMS.\n"
                       " Retains the original ioctl ABI while requiring CAP_SYS_ADMIN and a\n"
                       " root-only device node. No hardware settings are changed on module load.",
    })
    package.finalize(fields)
    return package


def validate(package: Package) -> None:
    for path in package.root.rglob("*"):
        relative = path.relative_to(package.root)
        if path.is_symlink() or any(part in {".venv", "__pycache__"} for part in relative.parts):
            raise ValueError(f"unexpected package input: {relative}")
        if path.is_file():
            mode = stat.S_IMODE(path.stat().st_mode)
            if mode & 0o6022:
                raise ValueError(f"unsafe package mode {mode:o}: {relative}")
            if path.suffix == ".py":
                ast.parse(path.read_text(encoding="utf-8"), filename=str(relative),
                          feature_version=(3, 11))
    for name in ("postinst", "prerm", "postrm"):
        subprocess.run(["/bin/sh", "-n", str(package.root / "DEBIAN" / name)], check=True)
    if package.name == APP:
        subprocess.run(["/bin/sh", "-n", str(package.root / "etc/init.d/hasee-control")], check=True)
        policy = ET.parse(package.root / "usr/share/polkit-1/actions/org.reahasee.control-center.policy")
        defaults = policy.find("./action/defaults")
        if defaults is None or {node.tag: node.text for node in defaults} != {
                "allow_any": "no", "allow_inactive": "no", "allow_active": "yes"}:
            raise ValueError("unexpected polkit defaults")
        for required in ("daemon.py", "hasee_control/daemon.py", "hasee_control/gui.py"):
            if not (package.root / "usr/lib" / APP / required).is_file():
                raise ValueError(f"missing application component: {required}")
    else:
        subprocess.run(["/bin/bash", "-n", str(package.root / f"usr/src/clevo-kbd-{DRIVER_VERSION}/dkms.conf")],
                       check=True)


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", type=Path, default=ROOT / "dist")
    parser.add_argument("--component", choices=("all", "app", "dkms"), default="all")
    parser.add_argument("--check", action="store_true", help="stage and validate without producing .deb files")
    args = parser.parse_args()
    if sys.version_info < (3, 11):
        parser.error("Python 3.11 or newer is required")
    dpkg_deb = shutil.which("dpkg-deb")
    if not args.check and dpkg_deb is None:
        parser.error("dpkg-deb is required to produce Debian packages")
    output = args.output.resolve()
    output.mkdir(parents=True, exist_ok=True)
    constructors = {"app": application, "dkms": driver}
    selected = constructors if args.component == "all" else {args.component: constructors[args.component]}
    environment = os.environ.copy()
    environment["SOURCE_DATE_EPOCH"] = str(EPOCH)
    with tempfile.TemporaryDirectory(prefix="hasee-control-deb-") as temporary:
        staging = Path(temporary).resolve()
        for kind, constructor in selected.items():
            package = constructor(staging / kind)
            validate(package)
            if args.check:
                print(f"Validated {package.name} {DRIVER_VERSION if package.name == DRIVER else VERSION} (all)")
                continue
            package_version = DRIVER_VERSION if package.name == DRIVER else VERSION
            result = output / f"{package.name}_{package_version}_all.deb"
            subprocess.run([dpkg_deb, "--root-owner-group", "-Zxz", "--build",
                            str(package.root), str(result)], check=True, env=environment)
            metadata = subprocess.check_output([dpkg_deb, "--field", str(result),
                                                "Package", "Version", "Architecture"], text=True)
            print(metadata.strip())
            print(f"SHA256 {hashlib.sha256(result.read_bytes()).hexdigest()}  {result.name}")
            print(f"Created {result}")
    return 0


if __name__ == "__main__":
    try:
        raise SystemExit(main())
    except (OSError, ValueError, subprocess.CalledProcessError) as exc:
        print(f"Package build failed: {exc}", file=sys.stderr)
        raise SystemExit(1)
