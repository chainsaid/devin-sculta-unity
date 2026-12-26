# Shared EVA hands 005 — read-only scene integration

2026-12-26 · Geometry baseline 97b1718 · Kit release 09c8e545bb031ec068369f78db53167bef3a6134

The owner branch is `modeling/ghost-ring`. The two Sculta masters are unchanged
from 004. Scene owners place complete instances and adjust their props. Changes to
geometry, pose, material profiles and UVs belong in the owner branch. See the
[consumer instructions](../tools/unity-validation/README.md#shared-eva-hands).

## Refactor

- `SharedEvaHands` owns prefab lookup, wrist and grip transforms, and unit-scale
  validation. The material pass runs on an unrotated instance before placement.
  This keeps the texture size buckets independent of world rotation.
- `EvaHandMaterials` owns per-instance UV meshes and material variants. Imported
  assets remain untouched. Missing UVs, unsupported shaders and unknown slots
  now fail validation. `EvaSuitMaps` holds the suit PBR routines previously
  embedded in `ValidationProceduralAgingUtility`. `ValidationMapMath` holds
  common noise and map helpers. The scene branch needs neither the station
  renderer nor the isolated hand camera code.
- `stage_eva_hands.sh` exports both masters, checks topology and runs the grip
  regression. The pinned path reads only the named Git revision. The local
  owner path tests edits before publishing. The generated project is disposable.
- Shared release instructions went to scenes 03, 04 and 06. Their integration
  results belong in their own branches. Delivery of instructions alone does
  not establish that those scenes have switched.

## Checks

- The fixed revision staged successfully. Supplying a branch name or an older
  commit without the kit failed before any staged editor file changed.
- The hand pair passed strict Sculta and grip checks. The nine gripping tips
  remained within 0.18 mm of their reference cylinders. The minimum pad
  clearances remained -0.68 mm left and -0.79 mm right.
- Unity 6000.6.0f1 rendered all eight isolated views. Compared with 004, seven
  were pixel-identical. Three pixels in the pair overview differed by at most
  one channel level. Both hands still reported 112 renderers with authored UVs,
  45 material variants and 85 articulated nodes.
- The Ghost Ring runner rendered nine existing views plus
  `ghost_ring_unity_ref01_eva.png`. The extra shot uses the same camera as
  `ghost_ring_unity_ref01_framing.png`, a real service platform, the left hand
  and a short-range bounce light. The first version cropped too much of the
  sleeve and left the wrist dark. The final camera-relative platform position
  and a 17-degree wrist roll retain the cuff and more closely follow reference 01.
  The measured grip centre error was zero. The previous nine renders showed
  sparse pixel changes between runs, with no camera or composition changes.

## Limits

The platform tube has 22 mm radius while the isolated grip witness has 21 mm
radius. The 1 mm extra radial compression is an approximation for the static
shot. Centre alignment is not a surface clearance or collision guarantee.
The right glove has an extended index but is still a tool grip. It cannot
supply an open reaching pose. The cockpit has its own seated pilot geometry
and needs a separate fit check before replacing those gloves.
