#!/usr/bin/env bash
# Run after create_project.sh. Consumers pass their root and an immutable release
# commit. The owning lookdev harness omits the commit to validate its local edits.
set -euo pipefail

cd "${1:?expected repository root}"
revision="${2:-}"
project=build/unity-validation/DeepOrbitValidation
if [[ ! -f "$project/.deep-orbit-validation-generated" ]]; then
  echo "Run create_project.sh before staging EVA hands." >&2
  exit 1
fi

sources=(assets/sculta/eva_gloved_hand_{left,right}.sculta)
editors=(tools/unity-validation/Editor/{SharedEvaHands,EvaHandMaterials,EvaSuitMaps,ValidationMapMath}.cs)
checks=(tools/check_eva_grip.py tools/inspect_sculta_glb.py)
stage="$(mktemp -d build/unity-validation/eva.XXXXXXXX)"
trap 'rm -rf "$stage"' EXIT

if [[ -n "$revision" ]]; then
  if [[ ! "$revision" =~ ^[0-9a-f]{40}$ ]] || ! git cat-file -e "$revision^{commit}"; then
    echo "Expected a full local commit ID. Fetch origin modeling/ghost-ring for the pinned EVA release." >&2
    exit 1
  fi
  git archive "$revision" -- "${sources[@]}" "${editors[@]}" "${checks[@]}" | tar -xf - -C "$stage"
  source_root="$stage"
else
  source_root=.
fi

# Validate before publishing any part of the kit. A missing or malformed source
# aborts the batch instead of picking up a stale hand from an earlier scene.
for file in "${sources[@]}"; do
  name="$(basename "$file" .sculta)"
  log="$stage/$name.log"
  if ! sculta eval --strict --critique --scene --out "$stage/$name.glb" "$source_root/$file" >"$log" 2>&1 ||
      ! grep -q '^OK ' "$log" || grep -Eq 'WT=(bad|fail)|NM=[1-9]|FLOATING_SHELL|GRAZING_GAP|THIN_WALL' "$log"; then
    cat "$log" >&2
    exit 1
  fi
done
python3 -B "$source_root/tools/check_eva_grip.py" "$stage"
for file in "${editors[@]}"; do
  cp -f "$source_root/$file" "$project/Assets/Editor/"
done
cp -f "$stage"/eva_gloved_hand_*.glb "$project/Assets/ValidationContent/GLB/"
echo "Shared EVA hands staged from ${revision:-working tree}"
