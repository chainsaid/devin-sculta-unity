#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
VALIDATION_ROOT="$ROOT/build/unity-validation"
PROJECT="$VALIDATION_ROOT/DeepOrbitValidation"
UNITY="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.6.0f1/Unity.app/Contents/MacOS/Unity}"
LOG="$VALIDATION_ROOT/logs/unity-reference02-same-angle.log"

if [[ ! -x "$UNITY" ]]; then
  echo "Unity editor not found/executable: $UNITY" >&2
  exit 1
fi

"$ROOT/tools/unity-validation/create_project.sh"
mkdir -p "$VALIDATION_ROOT/logs" "$VALIDATION_ROOT/screenshots"

set +e
"$UNITY" \
  -batchmode \
  -projectPath "$PROJECT" \
  -logFile "$LOG" \
  -executeMethod DeepOrbitValidation.ReferenceTwoSameAngleShot.RenderReferenceTwoSameAngle \
  -quit
status=$?
set -e

echo "Unity exit status: $status"
echo "Unity log: $LOG"
echo "Same-angle screenshot: $VALIDATION_ROOT/screenshots/reference02_same_angle.png"
exit "$status"
