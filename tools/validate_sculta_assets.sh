#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")/.."
mkdir -p build/sculta

failed=0
for script in assets/sculta/*.sculta; do
  name="$(basename "$script" .sculta)"
  echo "== $name =="
  if sculta eval --strict --critique --scene \
      --out "build/sculta/$name.glb" \
      --render "build/sculta/$name.png" \
      "$script" > "build/sculta/$name.log" 2>&1; then
    grep -E '^OK ' "build/sculta/$name.log" || true
    if grep -qE 'WT=(bad|fail)|NM=[1-9]' "build/sculta/$name.log"; then
      echo "ERROR: watertight/non-manifold validation failed for $name"
      failed=1
    fi
  else
    echo "ERROR: sculta eval failed for $name"
    cat "build/sculta/$name.log"
    failed=1
  fi
done

exit "$failed"
