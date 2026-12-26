#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
VALIDATION_ROOT="$ROOT/build/unity-validation"
PROJECT="$VALIDATION_ROOT/DeepOrbitValidation"
UNITY="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.6.0f1/Unity.app/Contents/MacOS/Unity}"
LOG="$VALIDATION_ROOT/logs/unity-reference06-same-angle.log"

SCENE06_GLBS=(
  cryo_archive_pod
  cryo_archive_bay
  cryo_archive_endwall
  tactical_flashlight
  cryo_umbilical_plugs
)

if [[ ! -x "$UNITY" ]]; then
  echo "Unity editor not found/executable: $UNITY" >&2
  exit 1
fi

for name in "${SCENE06_GLBS[@]}"; do
  if [[ ! -f "$ROOT/build/sculta/$name.glb" ]]; then
    echo "Missing required GLB: $ROOT/build/sculta/$name.glb" >&2
    echo "Run tools/validate_sculta_assets.sh first." >&2
    exit 1
  fi
done

"$ROOT/tools/unity-validation/create_project.sh"
EVA_REV=09c8e545bb031ec068369f78db53167bef3a6134
git -C "$ROOT" show "${EVA_REV}:tools/unity-validation/stage_eva_hands.sh" | bash -s -- "$ROOT" "$EVA_REV"

# Copy Scene 06 GLBs directly without editing create_project.sh or ValidationRunner.cs
# to avoid cross-branch merge conflicts.
mkdir -p "$PROJECT/Assets/ValidationContent/GLB" "$VALIDATION_ROOT/logs" "$VALIDATION_ROOT/screenshots"
rm -f "$PROJECT/Assets/ValidationContent/GLB/eva_flashlight_arm_proxy.glb"
for name in "${SCENE06_GLBS[@]}"; do
  cp -f "$ROOT/build/sculta/$name.glb" "$PROJECT/Assets/ValidationContent/GLB/$name.glb"
done

set +e
"$UNITY" \
  -batchmode \
  -projectPath "$PROJECT" \
  -logFile "$LOG" \
  -executeMethod DeepOrbitValidation.ReferenceSixSameAngleShot.RenderReferenceSixSameAngle \
  -quit
status=$?
set -e

echo "Unity exit status: $status"
echo "Unity log: $LOG"
echo "Same-angle screenshot: $VALIDATION_ROOT/screenshots/reference06_same_angle.png"
exit "$status"
