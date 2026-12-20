#!/usr/bin/env python3
"""Verify that the committed catalogue files can be regenerated reproducibly.

The generated files are written to a temporary directory and compared with
the committed copies. This script never writes to Server/Data.
"""

from __future__ import annotations

import argparse
import json
import subprocess
import sys
import tempfile
from pathlib import Path

from generate_catalog import DEFAULT_DATA_DIR, REPO_ROOT


GENERATED_FILES = ("catalog.json", "sicc-keys.json")


def same_json(left: Path, right: Path) -> bool:
    """Compare parsed JSON, ignoring line endings and trailing-newline differences."""
    try:
        with left.open("r", encoding="utf-8") as handle:
            left_data = json.load(handle)
        with right.open("r", encoding="utf-8") as handle:
            right_data = json.load(handle)
    except (OSError, json.JSONDecodeError):
        return False
    return left_data == right_data


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--data-dir", type=Path, default=DEFAULT_DATA_DIR)
    parser.add_argument(
        "--repo-root",
        type=Path,
        default=REPO_ROOT,
        help="Repository root containing committed Server/Data files.",
    )
    args = parser.parse_args()

    generator = Path(__file__).resolve().parent / "generate_catalog.py"
    committed_dir = args.repo_root.resolve() / "Server" / "Data"

    missing = [name for name in GENERATED_FILES if not (committed_dir / name).is_file()]
    if missing:
        print("missing committed files: " + ", ".join(missing), file=sys.stderr)
        return 1

    with tempfile.TemporaryDirectory(prefix="furina-catalog-check-") as tmp:
        result = subprocess.run(
            [sys.executable, str(generator), "--data-dir", str(args.data_dir), "--out-dir", tmp],
            check=False,
            capture_output=True,
            text=True,
        )
        if result.returncode != 0:
            print("catalog regeneration failed:", file=sys.stderr)
            print(result.stderr.strip(), file=sys.stderr)
            return 1

        mismatches = []
        for name in GENERATED_FILES:
            generated = Path(tmp) / name
            committed = committed_dir / name
            if not generated.is_file():
                mismatches.append(f"{name}: not generated")
            elif not same_json(generated, committed):
                mismatches.append(f"{name}: differs from committed file")

        if mismatches:
            print("catalog reproducibility check failed:", file=sys.stderr)
            for item in mismatches:
                print("  - " + item, file=sys.stderr)
            return 1

    print("catalog reproducibility check passed: " + ", ".join(GENERATED_FILES))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
