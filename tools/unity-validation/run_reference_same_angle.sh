#!/usr/bin/env bash
# Shared batch runner. Per-scene lists contain only meshes outside create_project.sh.
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
TOOLS="$ROOT/tools/unity-validation"
VALIDATION_ROOT="$ROOT/build/unity-validation"
PROJECT="$VALIDATION_ROOT/DeepOrbitValidation"
GLB="$PROJECT/Assets/ValidationContent/GLB"
UNITY="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.6.0f1/Unity.app/Contents/MacOS/Unity}"
EVA_REV=09c8e545bb031ec068369f78db53167bef3a6134

scene="${1:-}"
scene_env="$TOOLS/scenes/scene_${scene}.env"
if [[ -z "$scene" || ! "$scene" =~ ^[0-9]{2}$ || ! -f "$scene_env" ]]; then
  echo "Usage: $0 {scene-number} (available: $(ls "$TOOLS/scenes"/scene_*.env | sed -E 's/.*scene_([0-9]{2})\.env/\1/' | paste -sd'|' -))" >&2
  exit 2
fi
# shellcheck source=/dev/null
source "$scene_env"
word="$WORD"
meshes=("${MESHES[@]}")
if [[ ! -x "$UNITY" ]]; then
  echo "Unity editor not found/executable: $UNITY" >&2
  exit 1
fi

# Preserve the data-core runner's automatic rebuild; Scene 02 builds its composite tunnel GLB.
if [[ "$scene" == 02 ]]; then
  python3 "$ROOT/tools/build_reference02_tunnel.py" --no-previews
elif [[ "$scene" == 04 ]]; then
  "$ROOT/tools/validate_sculta_assets.sh"
fi
"$TOOLS/create_project.sh"
if [[ "$scene" == 06 ]]; then
  rm -f "$GLB/eva_flashlight_arm_proxy.glb"
fi
if [[ "$scene" == 02 ]]; then
  tunnel_src="$ROOT/build/reference02_tunnel/reference02_tunnel.glb"
  if [[ ! -f "$tunnel_src" ]]; then
    echo "Missing $tunnel_src after build_reference02_tunnel.py." >&2
    exit 1
  fi
  if ! cmp -s "$tunnel_src" "$GLB/reference02_tunnel.glb"; then
    cp -p "$tunnel_src" "$GLB/reference02_tunnel.glb"
  fi
fi
for name in "${meshes[@]}"; do
  src="$ROOT/build/sculta/$name.glb"
  if [[ ! -f "$src" ]]; then
    echo "Missing $src. Run tools/validate_sculta_assets.sh first." >&2
    exit 1
  fi
  if ! cmp -s "$src" "$GLB/$name.glb"; then
    cp -p "$src" "$GLB/$name.glb"
  fi
done
# Stage last so a scene cannot replace the released hand meshes or editor files.
git -C "$ROOT" show "${EVA_REV}:tools/unity-validation/stage_eva_hands.sh" | bash -s -- "$ROOT" "$EVA_REV"

log="$VALIDATION_ROOT/logs/unity-reference${scene}-same-angle.log"
result=0
"$UNITY" -batchmode -projectPath "$PROJECT" -logFile "$log" \
  -executeMethod "DeepOrbitValidation.Reference${word}SameAngleShot.RenderReference${word}SameAngle" \
  -quit || result=$?
echo "Unity exit status: $result"
echo "Unity log: $log"
echo "Same-angle screenshot: $VALIDATION_ROOT/screenshots/reference${scene}_same_angle.png"
if [[ "$scene" == 02 ]]; then
  echo "Hands/controls diagnostic: $VALIDATION_ROOT/screenshots/reference02_diag_hands_controls.png"
  echo "Mouth/tunnel diagnostic: $VALIDATION_ROOT/screenshots/reference02_diag_mouth_tunnel.png"
  echo "Exterior wide diagnostic: $VALIDATION_ROOT/screenshots/reference02_diag_exterior_wide.png"
elif [[ "$scene" == 04 ]]; then
  echo "Cartridge detail: $VALIDATION_ROOT/screenshots/reference04_detail_cartridge.png"
  echo "Overview screenshot: $VALIDATION_ROOT/screenshots/reference04_overview.png"
elif [[ "$scene" == 05 ]]; then
  echo "Datapad/hand diagnostic: $VALIDATION_ROOT/screenshots/reference05_diag_datapad_hand.png"
  echo "Viaduct/vault diagnostic: $VALIDATION_ROOT/screenshots/reference05_diag_viaduct_vault.png"
  echo "Walkway/bicycle diagnostic: $VALIDATION_ROOT/screenshots/reference05_diag_walkway_bicycle.png"
elif [[ "$scene" == 07 ]]; then
  echo "Winch/hand diagnostic: $VALIDATION_ROOT/screenshots/reference07_diag_winch_hand.png"
  echo "Breach rim diagnostic: $VALIDATION_ROOT/screenshots/reference07_diag_breach_rim.png"
  echo "Drone/cargo diagnostic: $VALIDATION_ROOT/screenshots/reference07_diag_drone_cargo.png"
elif [[ "$scene" == 08 ]]; then
  echo "Bay/module diagnostic: $VALIDATION_ROOT/screenshots/reference08_diag_bay_module.png"
  echo "Porthole/bench diagnostic: $VALIDATION_ROOT/screenshots/reference08_diag_porthole_bench.png"
  echo "Parts/tools diagnostic: $VALIDATION_ROOT/screenshots/reference08_diag_parts_tools.png"
fi
exit "$result"
