# Scene 05 review 001 — Habitat Ring Sculta + Unity same-angle checkpoint

- Date: 2026-12-26 (local validation round; isolated worktree on top of `main` `0b1ce12`)
- Visual target: `references/05-Habitat-Ring.png`
- Authoritative Sculta masters added (3 new; all existing masters left untouched):
  - `assets/sculta/habitat_ring_walkway_module.sculta`
  - `assets/sculta/habitat_ring_monorail_viaduct.sculta`
  - `assets/sculta/habitat_ring_foreground_props.sculta`
- Unity same-angle harness added (zero edits to any shared/existing files):
  - `tools/unity-validation/Editor/ReferenceFiveSameAngleShot.cs`
  - `tools/unity-validation/run_reference05_same_angle.sh`
- Generated (gitignored) review outputs:
  - `build/unity-validation/screenshots/reference05_same_angle.png` (`1600 × 900`)
  - `build/unity-validation/screenshots/reference05_diag_datapad_hand.png` (`1600 × 900`)
  - `build/unity-validation/screenshots/reference05_diag_viaduct_vault.png` (`1600 × 900`)
  - `build/unity-validation/screenshots/reference05_diag_walkway_bicycle.png` (`1600 × 900`)
  - `build/unity-validation/logs/unity-reference05-same-angle.log`

## New Sculta assets — strict validation & GLB audit

Full validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: **exit status `0`** across all **74** `.sculta` masters (including the 3 new Scene 05 assets). All exported parts reported `WT=ok` and `NM=0`, with **zero** `FLOATING_SHELL`, **zero** `GRAZING_GAP`, and **zero** `THIN_WALL` lint warnings on the three Scene 05 masters. No Blender or external geometry tools were used.

| Asset | Strict eval | Parts / Insts | GLB bytes | GLB nodes / mesh nodes | Unique meshes / primitives | UV0 / TANGENT primitives | GLB materials | glTF-axis size X × Y × Z (m) |
|---|---|---:|---:|---:|---:|---:|---:|---|
| `habitat_ring_walkway_module` | pass (`WT=ok NM=0`) | `52 / 91` | `304,276` | `154 / 143` | `58 / 143` | `22 / 22` (of `58` defs) | `44` | `8.290 × 6.420 × 6.040` |
| `habitat_ring_monorail_viaduct` | pass (`WT=ok NM=0`) | `31 / 80` | `221,108` | `118 / 111` | `39 / 111` | `10 / 10` (of `39` defs) | `32` | `30.680 × 20.080 × 14.350` |
| `habitat_ring_foreground_props` | pass (`WT=ok NM=0`) | `38 / 55` | `316,028` | `102 / 93` | `38 / 93` | `13 / 13` (of `38` defs) | `22` | `0.627 × 1.108 × 1.882` |

`audit_sculta_materials.py` confirmed `primitives_without_material = 0` and `primitives_missing_required_uv = 0` on all three GLBs. Native `unwrap(angle=45, margin=0.01)` UVs and MikkTSpace tangents were authored on hero concrete facades, `a17_sign_band`, paving slabs, drain pipe, bench slats, bollard post/cap, pier/girder/deck, train bodies/stripe, primary vault ribs, bicycle frame/tires/rims/fenders/saddle/chainguard/handlebar/rack/basket rim.

### Shared assets reused (unmodified)
- `eva_datapad.sculta` via `SharedEvaTools.MountDatapad` (`SemanticMaterialProfiles`: `classified=35 unclassified=0 variants=13 authoredUvPreserved=35 boxUvFallback=0`) displaying the amber double-ring habitat schematic.
- `eva_gloved_hand_grip_right.sculta` via `SharedEvaTools.MountHandPose` (`EvaHandLookdev[RIGHT] renderers=112 authoredUv=112 materialVariants=45 articulatedNodes=85`).
- Pinned shared EVA kit staged last from `EVA_REV=09c8e545bb031ec068369f78db53167bef3a6134` (`check_eva_grip.py` passed).
- `eva_gloved_hand_open_right.glb` copied into the disposable validation project per runner spec (available for alternate poses; not mounted in hero shot).

### Sculta pre-Unity & Pass 2 fixes
- Replaced nested Python-style double list comprehensions (unsupported by `sculta 0.4.7`) with flat concatenated comprehensions.
- Separated `bench_frames` and `fender_stays` into individual/instanced named parts (clearing `FLOATING_SHELL`).
- Lowered `drain_pipe_spout` / `drain_pipe_lip` by `20 mm` and shifted `bench_back_slats` inward `-20 mm` (clearing `GRAZING_GAP`).
- Thickened `guideway_rail_top` / `guideway_rail_mid` (`r = 0.044 m`), `vault_flange_in_*`, `vault_mid_rib_*`, and `vault_glazing_panel` (clearing `THIN_WALL`).
- Fixed `residence_door_leaf` rotation order (`rot` before `move`) so the inward-swung door sits inside the doorway behind the interior table/chair instead of projecting onto the walkway.

## Coordinate conversion & ring-curvature assembly

- Sculta Z-up `(sx, sy, sz)` imports through glTFast `6.22.0` as `(-sx, sz, -sy)`.
- Each module is instantiated via `RingChordRotation(s, chordLen)` (`Quaternion.LookRotation(fwd, Vector3.up) * Quaternion.Euler(0, 180, 0)`), mapping Sculta `(+X, +Y, +Z)` to chord `(+right, +forward, +up)`.
- Habitat-ring centerline: flat for `s <= 22 m` (including flat back-extension `walkway_module_neg1` at `s = -6 m` behind the camera), then curving smoothly upward along `R = 152 m` with a gentle leftward sweep `x = -0.0014 * (s - 22)^2`. Aligning each module to the exact chord vector eliminated the inter-module stair-step risers seen in Pass 1.
- Viaduct spans (`17` × `8 m`, starting `s = -2 m`) enable `viaduct/train` on span `1` (hero upper-right twin-car train, `s = 6..20 m`) and span `7` (distant receding train), and enable `viaduct/vault_truss_spoke` on spans `6` and `10`.
- All `vault_glazing_panel`, `residence_window_glass`, and `train_window_glass` renderers disable shadow casting so daylight streams cleanly through the curved steel skylight grid.

## Unity-native organic substitutions (honest accounting)

All generated procedurally inside `ReferenceFiveSameAngleShot.cs` (zero reference image projection, zero external assets):
- **Daylight sky dome, HDR cubemap & local `ReflectionProbe`**: inverted equirectangular sky sphere (`R = 460 m`), custom `ReferenceLookdev.ReflectionMap` HDR cubemap, and baked foreground walkway probe (`256 px`).
- **Volumetric sun shafts & aerial haze**: `ValidationVolumetrics.CreateSunShaftAdditiveMaterial` + `BuildSunShaftSlices` (3 diagonal beams through upper vault ribs) and 2 `CreateAtmosphericHazeCard` planes softening the far curving habitat ring.
- **Wet puddles, fallen leaves & drain water arc**: feathered puddle ribbon strips (`Smoothness = 0.98`, `Metallic = 0.28`, `xInAlpha` ripple normal), 84 alpha-cutout shaped fallen leaves, parabolic aerated pouring water stream (`alpha = 0.36`, `Smoothness = 0.98`, streaked foam texture), 3 concentric splash ripple quads, and 22 translucent splash droplets.
- **Procedural flora & park embankment**: continuous curved moss/earth embankment beneath the right viaduct piers; tapered multi-segment procedural bark trees (hero overhanging tree framing top-left + 13 chord-aligned park trees); double-layered pointed emerald ivy vine cards; alpha-cutout leaf sprigs, fern fronds, purple salvia spikes, pink hydrangeas, white daisies, pink echinacea, and mossy boulder. Foliage materials disable specular highlights & environment reflections (`_SPECULARHIGHLIGHTS_OFF`, `_ENVIRONMENTREFLECTIONS_OFF`) to prevent grazing Fresnel washout.
- **Distant bird silhouettes**: minimal V-wing soaring bird mesh instanced `16` times in the upper-center/right sunlit vault airspace.
- **`A-17` weathered ochre stencil**: procedural `512 × 256` weathered ochre `A-17` bitmap texture mapped upright and left-to-right onto `a17_sign_band` on Module `0` (hidden on receding modules).

## Unity verification & iteration history

Runner: `tools/unity-validation/run_reference05_same_angle.sh` (Unity `6000.6.0f1`, URP `17.6.0`, glTFast `6.22.0`).

- **Pass 1** (`1m14s`, exit `0`): caught critical local-vs-world transform bug in `SpawnBarkSegment` (all 14 tree trunks stacked at world `(0,0,0)` creating a giant beige blocker over the right 35% of the hero shot and blocking `diag_viaduct_vault`), tight `R = 78 m` chord drop-off creating a staircase dead-end down the center walkway, overly bright grazing Fresnel sheen turning hanging vines beige-white, `residence_door_leaf` rotating around origin in Sculta, and `A-17` cropped off the left frame edge.
- **Pass 2** (`29s`, exit `0`): switched to `localPosition`/`localRotation` on tapered branches, upgraded to chord-aligned `R = 152 m` leftward-sweeping ring curve, added `walkway_module_neg1`, moved hero camera back to `(0.32..0.35, 1.48, -2.20)`, re-posed datapad + right hand gripping behind the chassis, cleared all blockers and staircase artifacts; caught mirrored `A-17` (`71-A`), residual Fresnel washout on wall vines, empty sky void beneath right viaduct piers, and gloved thumb tip slightly grazing the schematic rim.
- **Pass 3 (final accepted)** (`32s`, exit `0`): flipped `A-17` `u` coordinate (`1 - InverseLerp`) so `A-17` reads crisply left-to-right, disabled specular/environment reflections on alpha-cutout foliage (restoring deep emerald/olive vines and canopy), layered double vine cards with varied yaw, added continuous curved moss embankment beneath the right viaduct piers, and shifted grip anchor `12 mm` outward (`-0.084 m`) onto the black bezel edge clear of the amber orbital ring.

### Pass 3 log verification (`build/unity-validation/logs/unity-reference05-same-angle.log`)
- Exit status: `0`
- `error CS`: **`0`**
- `warning CS`: **`0`**
- `Exception`: **`0`**
- `Shader error`: **`0`**
- `Reduced additional`: **`0`** (1 Directional shadow caster; `shadows: false` on all point lights)

### Projected hero viewport bounds (`reference05_same_angle.png`)
- `eva_datapad`: `vx=[0.62, 0.93]`, `vy=[0.03, 0.49]`
- `eva_gloved_hand_grip_right`: `vx=[0.73, 1.68]`, `vy=[-0.57, 0.38]` (wrist/orange sleeve exits cleanly bottom-right)
- `bicycle`: `vx=[0.18, 0.35]`, `vy=[0.19, 0.42]`
- `monorail_train_hero`: `vx=[0.60, 0.98]`, `vy=[0.58, 1.06]`

## Objective Rec.709 luminance comparison

| Image | Resolution | Mean | p10 | p90 | Std dev |
|---|---:|---:|---:|---:|---:|
| `references/05-Habitat-Ring.png` | `1672 × 941` | `0.3670` | `0.1399` | `0.6580` | `0.1995` |
| Pass 3 `reference05_same_angle.png` | `1600 × 900` | `0.2456` | `0.0294` | `0.5164` | `0.1858` |

## Honest remaining visual gaps vs `references/05-Habitat-Ring.png`

- **Exposure & indirect foliage bounce**: disabling specular/environment reflections removed grazing glare on the vines, but without baked/realtime GI or leaf subsurface translucency, shadowed left vines and the upper-left tree canopy read darker than the warm backlit sunlit greenery in the reference (`mean 0.2456` vs `0.3670`, `p10 0.0294` vs `0.1399`).
- **Hero framing edges**: the leftmost stroke of the `A` in `A-17` slightly kisses the left frame edge of `reference05_same_angle.png` (fully clear in `reference05_diag_walkway_bicycle.png`), and the upper roof of the foreground monorail train grazes the top-right edge (`vy = 1.06`; fully visible in `reference05_diag_viaduct_vault.png`).
- **Typography**: `A-17` uses a blocky `5×7` procedural bitmap stencil font instead of worn industrial sans-serif signage.
- **Organic botanical fidelity**: trees, vines, ferns, and wildflowers use flat alpha-cutout quad cards and simple tapered branch segments (no branch-level wind, curved bark displacement, subsurface scattering, or sculpted petals), and the right park embankment is a smooth textured ribbon lacking dense grass blades/undergrowth clusters.
- **Wet puddle reflections**: wet paving reflects the baked sky/environment cubemap (`ReflectionProbe`) rather than planar/SSR reflections of the actual residences, overhanging trees, and curved arch ribs.
- **Bicycle micro-detail**: spokes and basket wires are straight cylinders (`r = 4.0–4.2 mm` for strict Sculta manifold/non-thin-wall compliance), and `bike_chainguard` is a beveled rectangular box rather than a rounded pressed-steel shell.
- **Habitat architecture density**: receding left residences use identical `6 m` modules with toggled props rather than varied balconies, broken glass, rooftop clutter, and multi-tiered gardens visible on the curved slope of the reference.
