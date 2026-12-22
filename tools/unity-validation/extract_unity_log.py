#!/usr/bin/env python3
"""Extract validation-relevant Unity Editor log lines without copying the whole log."""

import re
import sys
from pathlib import Path

PATTERN = re.compile(
    r"(error|warning|exception|gltf|glb|license|licensing|shader|material|missing|DeepOrbitValidation)",
    re.IGNORECASE,
)


def main() -> int:
    if len(sys.argv) != 3:
        print("usage: extract_unity_log.py editor.log excerpts.txt", file=sys.stderr)
        return 2
    source = Path(sys.argv[1])
    dest = Path(sys.argv[2])
    dest.parent.mkdir(parents=True, exist_ok=True)
    if not source.exists():
        dest.write_text(f"Unity log missing: {source}\n", encoding="utf-8")
        return 1

    lines = source.read_text(encoding="utf-8", errors="replace").splitlines()
    selected = []
    for index, line in enumerate(lines, 1):
        if PATTERN.search(line):
            selected.append(f"{index}: {line}")
    if not selected:
        selected = ["(no validation-relevant warning/error lines matched)"]
    dest.write_text("\n".join(selected) + "\n", encoding="utf-8")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
