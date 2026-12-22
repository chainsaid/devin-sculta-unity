#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
VALIDATION_ROOT="$ROOT/build/unity-validation"
PROJECT="$VALIDATION_ROOT/DeepOrbitValidation"
UNITY="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.6.0f1/Unity.app/Contents/MacOS/Unity}"
LOG="$VALIDATION_ROOT/logs/unity-editor.log"
EXCERPTS="$VALIDATION_ROOT/reports/unity-editor-log-excerpts.txt"

if [[ ! -x "$UNITY" ]]; then
  echo "Unity editor not found/executable: $UNITY" >&2
  exit 1
fi

"$ROOT/tools/unity-validation/create_project.sh"

mkdir -p "$VALIDATION_ROOT/logs" "$VALIDATION_ROOT/reports" "$VALIDATION_ROOT/screenshots"
python3 - "$VALIDATION_ROOT/screenshots" <<'PY_CLEAN'
import sys
from pathlib import Path
for path in Path(sys.argv[1]).glob("*.png"):
    path.unlink()
PY_CLEAN
rm -f "$EXCERPTS"

set +e
"$UNITY" \
  -batchmode \
  -projectPath "$PROJECT" \
  -logFile "$LOG" \
  -executeMethod DeepOrbitValidation.ValidationRunner.RunValidation \
  -quit
status=$?
set -e

python3 "$ROOT/tools/unity-validation/extract_unity_log.py" "$LOG" "$EXCERPTS" || true

echo "Unity exit status: $status"
echo "Unity log: $LOG"
echo "Log excerpts: $EXCERPTS"
exit "$status"
