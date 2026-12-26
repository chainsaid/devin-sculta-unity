#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
VALIDATION_ROOT="$ROOT/build/unity-validation"
PROJECT="$VALIDATION_ROOT/DeepOrbitValidation"
UNITY="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.6.0f1/Unity.app/Contents/MacOS/Unity}"
LOG="$VALIDATION_ROOT/logs/unity-reference04-same-angle.log"

if [[ ! -x "$UNITY" ]]; then
  echo "Unity editor not found/executable: $UNITY" >&2
  exit 1
fi

"$ROOT/tools/validate_sculta_assets.sh"
"$ROOT/tools/unity-validation/create_project.sh"
EVA_REV=09c8e545bb031ec068369f78db53167bef3a6134
git -C "$ROOT" show "${EVA_REV}:tools/unity-validation/stage_eva_hands.sh" | bash -s -- "$ROOT" "$EVA_REV"

# Copy Scene 04 newly authored GLBs directly without editing create_project.sh
# to avoid cross-branch merge conflicts.
mkdir -p "$PROJECT/Assets/ValidationContent/GLB"
for extra_glb in "$ROOT/build/sculta/"*.glb; do
  cp -f "$extra_glb" "$PROJECT/Assets/ValidationContent/GLB/"
done

mkdir -p "$VALIDATION_ROOT/logs" "$VALIDATION_ROOT/screenshots"

set +e
"$UNITY" \
  -batchmode \
  -projectPath "$PROJECT" \
  -logFile "$LOG" \
  -executeMethod DeepOrbitValidation.ReferenceFourSameAngleShot.RenderReferenceFourSameAngle \
  -quit
status=$?
set -e

echo "Unity exit status: $status"
echo "Unity log: $LOG"
echo "Same-angle screenshot: $VALIDATION_ROOT/screenshots/reference04_same_angle.png"
echo "Cartridge detail: $VALIDATION_ROOT/screenshots/reference04_detail_cartridge.png"
echo "Overview screenshot: $VALIDATION_ROOT/screenshots/reference04_overview.png"
exit "$status"
