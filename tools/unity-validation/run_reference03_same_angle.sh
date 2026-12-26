#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
VALIDATION_ROOT="$ROOT/build/unity-validation"
PROJECT="$VALIDATION_ROOT/DeepOrbitValidation"
UNITY="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.6.0f1/Unity.app/Contents/MacOS/Unity}"
LOG="$VALIDATION_ROOT/logs/unity-reference03-same-angle.log"

if [[ ! -x "$UNITY" ]]; then
  echo "Unity editor not found/executable: $UNITY" >&2
  exit 1
fi

SCENE03_GLBS=(
  crew_airlock_vestibule_bay
  crew_locker_bank
  crew_viewport_bay_frame
  crew_zero_g_props_kit
)

for name in "${SCENE03_GLBS[@]}"; do
  if [[ ! -f "$ROOT/build/sculta/$name.glb" ]]; then
    echo "Missing $ROOT/build/sculta/$name.glb — run tools/validate_sculta_assets.sh first." >&2
    exit 1
  fi
done

"$ROOT/tools/unity-validation/create_project.sh"
EVA_REV=09c8e545bb031ec068369f78db53167bef3a6134
git -C "$ROOT" show "${EVA_REV}:tools/unity-validation/stage_eva_hands.sh" | bash -s -- "$ROOT" "$EVA_REV"
mkdir -p "$VALIDATION_ROOT/logs" "$VALIDATION_ROOT/screenshots" "$PROJECT/Assets/ValidationContent/GLB"

for name in "${SCENE03_GLBS[@]}"; do
  src="$ROOT/build/sculta/$name.glb"
  dst="$PROJECT/Assets/ValidationContent/GLB/$name.glb"
  if [[ ! -f "$dst" ]] || ! cmp -s "$src" "$dst"; then
    cp -p "$src" "$dst"
    echo "Copied Scene 03 GLB: $name.glb"
  fi
done

set +e
"$UNITY" \
  -batchmode \
  -projectPath "$PROJECT" \
  -logFile "$LOG" \
  -executeMethod DeepOrbitValidation.ReferenceThreeSameAngleShot.RenderReferenceThreeSameAngle \
  -quit
status=$?
set -e

echo "Unity exit status: $status"
echo "Unity log: $LOG"
echo "Same-angle screenshot: $VALIDATION_ROOT/screenshots/reference03_same_angle.png"
exit "$status"
