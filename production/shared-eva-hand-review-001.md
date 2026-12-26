# Shared EVA Gloved Hand Review 001

Date: 2026-12-26  
Branch: `modeling/ghost-ring`

## Goal

Build the first high-priority cross-scene shared hero asset suite—the iconic **EVA pressure-suit gloved hand, cobalt-blue anodized mechanical wrist disconnect locking ring, and orange-striped ribbed forearm sleeve**—alongside reusable procedural PBR material classes in `ValidationProceduralAgingUtility.cs` (`AGENTS.md` Priority #1) and a repeatable Unity macro lookdev validation harness.

## Authoritative deliverables

- **Sculta masters** (strict `WT=ok`, `NM=0`, Sculta-only, zero Blender):
  - `assets/sculta/eva_gloved_hand_left.sculta` (`side = -1`, power-grip pose for `01-Ghost-Fleet` rail, `02-Docking-Approach` stick, `04-Data-Core-Recovery` cartridge handle, `07-Hull-Breach` winch handle)
  - `assets/sculta/eva_gloved_hand_right.sculta` (`side = +1`, native CCW tactical tool/semi-curled pose for `05-Habitat-Ring` tablet, `06-Cryogenic-Archive` flashlight, `08-Drone-Upgrade` precision handling)
- **Shared reusable PBR material classes** in `tools/unity-validation/Editor/ValidationProceduralAgingUtility.cs` (all existing public signatures preserved verbatim; uses `SmoothRange` instead of `Mathf.SmoothStep`):
  - `CreateSuitFabricWeatheringSet(namePrefix, seed, grimeStrength)` — `512×512` repeat woven pressurized canvas twill/ripstop (`threadFreq = 96`), domain-warped orbital dust/handling grime, matte roughness `0.84..0.96`, metallic `0`.
  - `CreateSuitOrangeBandWeatheringSet(namePrefix, seed, wearStrength)` — matching `96`-thread woven burnt-orange band fabric with subtle UV fade/chafe and crease grime, roughness `0.80..0.94`, metallic `0`.
  - `CreateGripRubberWeatheringSet(namePrefix, seed, scuffStrength)` — `44`-cell Voronoi pebble-stipple charcoal elastomer with dusty contact scuffs (`roughness 0.62..0.86`, `metallic 0.02`).
  - `CreateAnodizedMetalWeatheringSet(namePrefix, seed, baseTint, chipStrength)` — fine directional brushed anodized aluminum with bare-silver chipped streaks (`metallic 0.74 -> 0.94`, `roughness 0.36..0.48 -> 0.24`).
  - `ApplyWeatheringSetToGltfMaterial(...)` + private `PackRepeatWeatheringSet(...)` — shared glTFast ShaderGraph PBR binder (`baseColorTexture`, `metallicRoughnessTexture`, `normalTexture`, `occlusionTexture`, `*_ST`, `_OCCLUSION`, `_TEXTURE_TRANSFORM`).
- **Repeatable Unity macro lookdev harness** (leaves `create_project.sh` and `ValidationRunner.cs` untouched):
  - `tools/unity-validation/run_eva_hand_lookdev.sh`
  - `tools/unity-validation/Editor/EvaHandLookdevShot.cs`

## Canonical coordinate frame, chirality & grip targets

Verified empirically against `pilot_station_crew.glb` and Unity glTFast (`(ux, uy, uz) = (-sx, sz, -sy)`):

| Axis / Anchor | Sculta (Z-up, m) | Unity (Y-up, LH, m) |
|---|---|---|
| Origin (blue wrist disconnect ring center) | `(0, 0, 0)` | `(0, 0, 0)` |
| Forward (wrist → fingertips) | `-Y` | `+Z` |
| Forearm (wrist → elbow) | `+Y` (`+0.026..+0.242`) | `-Z` (`-0.242..-0.026`) |
| Dorsal (knuckle domes & latch) | `+Z` | `+Y` |
| Palmar (rubber palm & grip wrap) | `-Z` | `-Y` |
| Left Hand thumb / pinky (`side = -1`) | `-X` / `+X` | `+X` / `-X` |
| Right Hand thumb / pinky (`side = +1`) | `+X` / `-X` | `-X` / `+X` |
| Left power-grip cylinder (`axis = X`) | `(0, -0.140, -0.026)`, `r = 0.021` | `(0, -0.026, +0.140)`, `r = 0.021` |
| Right tool-grip cylinder (`axis = X`) | `(0, -0.142, -0.026)`, `r = 0.019` | `(0, -0.026, +0.142)`, `r = 0.019` |

Both hands generate every `loft()`/`sweep()` cross-section parametrically as a strictly CCW angular loop (`0..2π`) rather than mirroring via negative scale or negated vertex order.

## Hierarchy & materials

- **Articulated glTF/Unity groups** (`85` finger/wrist nodes logged per hand):
  - `eva_hand/forearm/{sleeve,orange_band,gasket}`
  - `eva_hand/wrist_ring/{core,lugs,latch,bolts,gasket}` (15 beveled castellation lugs, dark slot liner, front/rear bearing flanges, dorsal bayonet latch + stainless pins/clips, radial index boss, 16 rim bolts via `inst()`)
  - `eva_hand/palm/{cuff,core,dorsal_pad,rubber_wrap}`
  - `eva_hand/knuckles/{index,middle,ring,pinky}` (4 graduated molded domes + stitched bezel collars)
  - `eva_hand/fingers/{thumb,index,middle,ring,pinky}/{base|proximal,intermediate,distal}` — every finger segment places `| pivot((jx, jy, jz))` **last** at its joint hinge center.
- **10 unique merged GLB materials**: `eva_suit_fabric_ivory`, `eva_suit_fabric_shadow`, `eva_suit_orange_band`, `eva_wrist_gasket_rubber`, `eva_wrist_ring_blue`, `eva_wrist_ring_dark`, `eva_wrist_latch_steel`, `eva_knuckle_dome_rubber`, `eva_glove_palm_rubber`, `eva_fingertip_grip_rubber`.

## Validation metrics

### Full repository strict Sculta validation (`tools/validate_sculta_assets.sh`)

- Result: **exit `0`**, **47 / 47** `.sculta` assets passed strict `WT=ok`, `NM=0`.
- `eva_gloved_hand_left`: `OK [606.99ms] parts=73 insts=35`, `WT=ok NM=0`, **0** `FLOATING_SHELL`, **0** `THIN_WALL`, **0** `GRAZING_GAP`, `PART_INTERSECTION=264` (intentional overlapping hard-surface/glove layering: joint bellows, palmar grip strips, collars, latch pins/bolts, wrist flanges).
- `eva_gloved_hand_right`: `OK [506.31ms] parts=73 insts=35`, `WT=ok NM=0`, **0** `FLOATING_SHELL`, **0** `THIN_WALL`, **0** `GRAZING_GAP`, `PART_INTERSECTION=285` (same intentional overlapping layering).
- Exported GLB verification:
  - `eva_gloved_hand_left.glb`: `1,380,620` bytes, `primitives=77`, `TEXCOORD_0=77/77`, `TANGENT=77/77`, `materials=10`, `nodes=150`.
  - `eva_gloved_hand_right.glb`: `1,377,728` bytes, `primitives=77`, `TEXCOORD_0=77/77`, `TANGENT=77/77`, `materials=10`, `nodes=150`.

### Unity 6000.6.0f1 macro lookdev (`tools/unity-validation/run_eva_hand_lookdev.sh`)

- Result: **exit `0`**, zero C# compile errors, zero runtime exceptions.
- `EvaHandLookdev[LEFT]`: `renderers=108 authoredUv=108 fallbackUv=0 materialVariants=40 boundsCenter=(0.004,-0.002,-0.028) boundsSize=(0.137,0.133,0.429) articulatedNodes=85`
- `EvaHandLookdev[RIGHT]`: `renderers=108 authoredUv=108 fallbackUv=0 materialVariants=39 boundsCenter=(-0.003,0.003,-0.021) boundsSize=(0.136,0.122,0.443) articulatedNodes=85`
- Rendered `1600×1000` screenshots under `build/unity-validation/screenshots/`:
  - `eva_hand_left_dorsal_3q.png` (yellow `OD = 42 mm` orbital rail witness + Earth limb)
  - `eva_hand_left_palmar_3q.png` (dark pebble-rubber palm, thumb C-webbing, bellows, fingertip caps)
  - `eva_hand_left_wrist_macro.png` (blue anodized castellations, latch, pins, gasket, orange band)
  - `eva_hand_left_side_profile.png` (thumb-side contact wrap check)
  - `eva_hand_right_tool_3q.png` (dark `OD = 38 mm` tactical flashlight witness)
  - `eva_hand_pair_overview.png` (native Left/Right pair framing)

## Iteration highlights & fixes

1. **Sculta compile syntax/limits**: replaced `if i != 4` list filter with explicit lug angle indices and inlined `sleeve_fold` into `sleeve_ring` to stay under Sculta's 2,048 macro-call limit.
2. **Round 1 visual fixes**: rounded bullet-like fingertips into broad pressurized cushion domes; converted `union()` disconnected wrist lugs/bolts/flanges/latches/welts into `inst()` or separate parts (zero `FLOATING_SHELL`); standardized exact material params so GLB merged from 16 down to 10 unique materials; refined overly coarse burlap weave (`64 -> 96` threads + lower normal scale) and overly pebbled knuckle domes/gasket (separated smooth satin polymer vs matte silicone vs stippled palm/tip grip); muted wrist-ring cobalt hue and scratch depth; shortened dorsal seam cords so they stop behind knuckle domes; fixed `pair_overview` X placement so thumbs face inward; repositioned `right_tool_3q` camera to reveal the flashlight bezel and lens.
3. **Final polish pass**: tucked `forearm_sleeve_fabric` `t=0` edge `-5.8 mm` inside shortened `forearm_wrist_gasket` (`y=0.010..0.029`) to eliminate the tiny white cuff sliver on side profile; pulled `thumb_base_fabric` root inward (`side * 0.025, -0.047`) to remove the exposed flat rear cap lip; lowered `glove_dorsal_quilt_pad` (`-2 mm`) and tightened `knuckle_collar_*`; rotated the Earth limb backdrop in `eva_hand_left_dorsal_3q.png` so broken clouds frame the rail rather than placing a cyclone disk behind the knuckles.

## Honest visual assessment & remaining limits

Compared against `/tmp/ref_hand_01.png`, `/tmp/ref_hand_04.png`, `/tmp/ref_hand_06.png`, and `references/08-Drone-Upgrade.png`:

- **Strong wins**: silhouette, proportions, anatomical chirality, blue castellated locking ring with stainless latch hardware, orange-striped accordion canvas sleeve, smooth satin knuckle domes, high-contrast rubber palm/C-webbing/fingertip caps, and snug rail/tool wrap all read credibly at 1:1 macro scale with real authored UVs and tangents.
- **Honest remaining gaps**:
  - Still a **static articulated loft/hard-surface asset**, not a skinned soft-body cloth mesh: flexing fingers far from their authored pose in Unity will reveal rigid seam edges between phalanges and bellows.
  - On `eva_hand_left_side_profile.png`, the thin side rim of `glove_dorsal_quilt_pad` catches a subtle blue Earthshine strip behind the knuckle domes, and the procedural ripstop/twill pattern lacks true directional seam-edge stitching threads (dotted thread dashes), localized wear grime along knuckle rims, and real fabric fuzz/sheen shader response.
  - The witness yellow rail and witness flashlight are simple disposable lookdev primitives in `EvaHandLookdevShot.cs`; final scene props should use shared authored Sculta assets (e.g., `eva_service_platform`, `eva_tether_winch`, and a future shared tactical flashlight / tether carabiner).
  - Unity lookdev background for `palmar_3q`/`wrist_macro`/`side_profile`/`right_tool_3q`/`pair_overview` stays dark/near-black in ACES exposure rather than full scene context.
  - `pilot_station_crew.sculta` has **not** yet been retrofitted to use these new shared hands; that remains an explicit follow-up once `01`/`02` integration begins.
