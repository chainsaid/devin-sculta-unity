#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
VALIDATION_ROOT="$ROOT/build/unity-validation"
PROJECT="$VALIDATION_ROOT/DeepOrbitValidation"
GLB="$PROJECT/Assets/ValidationContent/GLB"
UNITY="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.6.0f1/Unity.app/Contents/MacOS/Unity}"
LOG="$VALIDATION_ROOT/logs/unity-shared-props-lookdev.log"

if [[ ! -x "$UNITY" ]]; then
  echo "Unity editor not found/executable: $UNITY" >&2
  exit 1
fi

"$ROOT/tools/unity-validation/create_project.sh"
"$ROOT/tools/unity-validation/stage_eva_hands.sh" "$ROOT"

for name in eva_gloved_hand_open_right eva_gloved_hand_grip_right eva_tether_carabiner eva_datapad gf731_hull_shoulder_module; do
  src="$ROOT/build/sculta/$name.glb"
  if [[ ! -f "$src" ]]; then
    echo "Missing $src. Run tools/validate_sculta_assets.sh first." >&2
    exit 1
  fi
  if ! cmp -s "$src" "$GLB/$name.glb"; then
    cp -p "$src" "$GLB/$name.glb"
  fi
done

mkdir -p "$VALIDATION_ROOT/logs" "$VALIDATION_ROOT/screenshots"
status=0
"$UNITY" \
  -batchmode \
  -projectPath "$PROJECT" \
  -logFile "$LOG" \
  -executeMethod DeepOrbitValidation.SharedPropsLookdevShot.RenderSharedPropsLookdev \
  -quit || status=$?

echo "Unity exit status: $status"
echo "Unity log: $LOG"
for shot in hand_open_right hand_grip_right tether_carabiner datapad semantic_uv_pilot; do
  echo "  $VALIDATION_ROOT/screenshots/shared_props_${shot}.png"
done
exit "$status"
