#!/usr/bin/python3 -I
"""Isolated privileged service entry; never import from cwd/PYTHONPATH."""
from pathlib import Path
import sys
sys.path.insert(0, str(Path(__file__).resolve().parent))
from hasee_control.daemon import main
from hasee_control.protocol import ControlError
if __name__ == "__main__":
    try:
        main()
    except ControlError as exc:
        print(f"hasee-control service: {exc}", file=sys.stderr)
        sys.exit(1)
