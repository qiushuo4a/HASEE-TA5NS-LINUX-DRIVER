#!/usr/bin/env python3
"""Create a self-contained source archive and SHA256SUMS after building .debs."""
import hashlib
import os
from pathlib import Path
import tarfile

ROOT = Path(__file__).resolve().parent.parent
VERSION = "2.0.1"
DRIVER_VERSION = "2.0.0"
EPOCH = int(os.environ.get("SOURCE_DATE_EPOCH", "1796688000"))


def included(path):
    relative = path.relative_to(ROOT)
    if path.is_symlink() or not path.is_file() or any(part in {"__pycache__", ".venv", ".git"} for part in relative.parts):
        return False
    first = relative.parts[0]
    if first == "kernel":
        return path.name in {"clevo_kbd.c", "clevo_kbd.h", "Makefile", "dkms.conf"}
    if first in {"python", "tests", "tools"}:
        return path.suffix == ".py"
    if first == "docs":
        return path.suffix in {".md", ".png", ".json", ".log", ".txt"}
    if first in {"bin", "packaging", "data"}:
        return path.suffix not in {".pyc", ".pyo"}
    return len(relative.parts) == 1 and path.name in {"README.md", "LICENSE", "Makefile", ".gitignore"}


def main():
    out = ROOT / "dist"
    out.mkdir(exist_ok=True)
    archive = out / f"hasee-control-center-{VERSION}-source.tar.xz"
    sources = sorted(path for path in ROOT.rglob("*") if included(path))
    with tarfile.open(archive, "w:xz", format=tarfile.PAX_FORMAT) as bundle:
        for path in sources:
            name = f"hasee-control-center-{VERSION}/{path.relative_to(ROOT).as_posix()}"
            info = bundle.gettarinfo(str(path), arcname=name)
            info.uid = info.gid = 0
            info.uname = info.gname = "root"
            info.mtime = EPOCH
            info.mode = 0o755 if path.parent.name == "bin" or path.name in {"postinst", "prerm", "postrm"} else 0o644
            with path.open("rb") as stream:
                bundle.addfile(info, stream)
    artifacts = [out / f"clevo-kbd-dkms_{DRIVER_VERSION}_all.deb", out / f"hasee-control-center_{VERSION}_all.deb", archive]
    for path in artifacts:
        if not path.is_file():
            raise SystemExit(f"Missing package: {path}; run packaging/build_deb.py first")
    sums = "".join(f"{hashlib.sha256(path.read_bytes()).hexdigest()}  {path.name}\n" for path in artifacts)
    (out / "SHA256SUMS").write_text(sums)
    print(f"Archived {len(sources)} source files: {archive}")
    print(sums, end="")


if __name__ == "__main__":
    main()
