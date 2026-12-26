# Scene 06 review 001 — Cryogenic Archive Sculta + Unity same-angle checkpoint

- Date: 2026-12-26 (local validation round; branch `modeling/scene-06-cryo-archive`)
- Visual target: `references/06-Cryogenic-Archive.png`
- Authoritative Sculta masters added (6 new; all 33 existing masters kept untouched):
  - `assets/sculta/cryo_archive_pod.sculta`
  - `assets/sculta/cryo_archive_bay.sculta`
  - `assets/sculta/cryo_archive_endwall.sculta`
  - `assets/sculta/tactical_flashlight.sculta`
  - `assets/sculta/cryo_umbilical_plugs.sculta`
  - `assets/sculta/eva_flashlight_arm_proxy.sculta`
- Unity same-angle harness added (zero edits to `create_project.sh`, `ValidationRunner.cs`, or `production/continuation.md`):
  - `tools/unity-validation/run_reference06_same_angle.sh`
  - `tools/unity-validation/Editor/ReferenceSixSameAngleShot.cs`
- Generated (gitignored) review outputs:
  - `build/unity-validation/screenshots/reference06_same_angle.png` (`1600 × 900`)
  - `build/unity-validation/screenshots/reference06_overview_elevated.png`
  - `build/unity-validation/screenshots/reference06_pod_closeup.png`
  - `build/unity-validation/screenshots/reference06_flashlight_hand_closeup.png`
  - `build/unity-validation/logs/unity-reference06-same-angle.log`

## Audit of existing assets

1. **`assets/sculta/cryo_pod.sculta` (kept untouched)**:
   - Validated horizontal two-pod pair (`CA-735` closed + `CA-734` open at `42°`, `0.82 × 1.92 m` flat slab with center canopy spine).
   - **Architectural divergence**: In `references/06-Cryogenic-Archive.png`, the archive pods are semi-reclined upright cradles (~`56°` incline) with a prominent cyan-blue crown beacon hood, symmetrical side-flank ochre ID bands (`CA-734`, `CA-735`, ...), recessed flank telemetry displays, lower bolted coolant flange manifolds, and a wide unobstructed rounded canopy dome without a center spine bar.
   - Left `cryo_pod.sculta` untouched so existing `ValidationRunner.cs` / `ValidationScenes.cs` bounds and articulation tests remain unaffected, and authored the Scene 06 upright pod as `assets/sculta/cryo_archive_pod.sculta`.
2. **`assets/sculta/airlock_corridor_module.sculta` & `assets/sculta/airlock_pressure_door.sculta` (reused directly)**:
   - Tiled 6 corridor modules plus a terminating pressure door behind `cryo_archive_endwall` to create genuine receding warm-lit industrial depth beyond the open doorway.
3. **`assets/sculta/gf731_wayfinding_kit.sculta` (reused sub-hierarchy)**:
   - Instantiated only the `compartment_cryo` (`CRYO`) plate on the left archive bulkhead pier, clear of the chamfered doorway frame.
4. **`assets/sculta/pilot_station_crew.sculta` (not reused for flashlight grip)**:
   - Seated cockpit hand/arm posture does not match a forward-left tactical flashlight grip. Authored a dedicated static hard-surface padded glove & forearm sleeve embodiment proxy (`eva_flashlight_arm_proxy.sculta`) sharing the exact local coordinate frame of `tactical_flashlight.sculta`, following the same Sculta precedent.

## New Sculta assets — strict validation & GLB stats

Full repository validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: **exit status `0`** across all **39** `.sculta` masters (33 existing + 6 new). Every exported part passed strict mode with `WT=ok` and `NM=0`. No Blender or external geometry tools were used.

| Asset | Strict eval | Parts / Insts | GLB nodes / mesh nodes | Unique meshes / primitives | GLB materials | glTF-axis size X × Y × Z (m) |
|---|---|---:|---:|---:|---:|---|
| `cryo_archive_pod` | pass (`WT=ok NM=0`) | `17 / 77` | `103 / 94` | `43 / 95` | `33` | `1.198 × 2.171 × 1.589` |
| `cryo_archive_bay` | pass (`WT=ok NM=0`) | `2 / 88` | `95 / 90` | `24 / 90` | `24` | `5.960 × 4.490 × 2.440` |
| `cryo_archive_endwall` | pass (`WT=ok NM=0`) | `7 / 24` | `36 / 31` | `16 / 31` | `14` | `5.900 × 4.350 × 0.662` |
| `tactical_flashlight` | pass (`WT=ok NM=0`) | `11 / 12` | `27 / 23` | `13 / 23` | `13` | `0.078 × 0.094 × 0.241` |
| `cryo_umbilical_plugs` | pass (`WT=ok NM=0`) | `13 / 44` | `61 / 57` | `10 / 57` | `8` | `0.337 × 0.144 × 0.309` |
| `eva_flashlight_arm_proxy` | pass (`WT=ok NM=0`) | `18 / 6` | `28 / 24` | `20 / 24` | `10` | `0.284 × 0.255 × 0.389` |

All six Sculta preview PNGs (`build/sculta/<name>.png`, 768 px quad view) were inspected directly before moving to Unity. Key pre-Unity corrections made after visual preview review:

- `cryo_archive_pod.sculta`: corrected cradle tilt sign from `-(90 - 56)` to `+56°` so the sculpted cavity rises upward above the plinth; converted paired unions into `inst(...)` to eliminate `FLOATING_SHELL` warnings; enlarged `rim_bolts` to eliminate `THIN_WALL`; moved `canopy_latch_*` into hinge-local coordinates; tucked closed `canopy_strut_*` flush along the cradle side rails; seated the flank ochre ID plate cleanly inside the cheek bevel; clamped `headrest_pillow` bevel to `0.010` (zero bevel clamp warnings).
- `cryo_umbilical_plugs.sculta`: flipped rubber strain-relief boot rotation (`rot(-90,0,0)`) so the wide end seats against the hex nut; consolidated `pin_offsets` onto one line so all **19** distinct brass pins per plug (38 total) emit correctly.
- `eva_flashlight_arm_proxy.sculta`: rebuilt sleeve fabric folds, rust-orange identification band, and 12-rib cobalt-blue wrist disconnect collar as coaxial `sweep(...)` rings along the exact forearm centerline to eliminate Euler skew and tighten glove contact around the flashlight barrel; in Pass 5 moved `orange_band` forward to `t = 0.56..0.69` (`r = 0.0568`, `scale_end=0.98`) flanked by shifted fold rings (`t = 0.42..0.465`, `0.74..0.785`) so the rust-orange stripe reads cleanly inside the lower-right foreground.

GLB metadata for `eva_flashlight_arm_proxy.glb` remained `nodes=28`, `mesh_nodes=24`, `meshes=20`, `primitives=24`, `materials=10`, `gltf_size_xyz=0.284 × 0.255 × 0.389 m` after the Pass 5 band shift.

`PART_INTERSECTION` lint warnings remain only for deliberate hard-surface embedding/assembly contacts (bolts, gaskets, clamps, flanges, seams, cuff/glove overlap).

## Coordinate conversion & articulation notes

- Sculta Z-up `(x_s, y_s, z_s)` imports via glTFast 6.22.0 into Unity Y-up as `(-x_s, z_s, -y_s)`.
- Left-wall pods (`X = -2.06 m`, `Euler(0, 90, 0)`) and right-wall pods (`X = +2.06 m`, `Euler(0, -90, 0)`) face inward toward the walkway while exposing symmetrical flank ID plates, recessed screens, and lower coolant flanges toward `-Z` (camera).
- Hero `CA-734` canopy nodes rotate synchronously `-74°` around hinge-local X to swing the rounded dome overhead; telescopic struts are repositioned in Unity between the cradle rim and raised canopy rails.
- `cryo_archive_endwall` is rotated `180°` around Unity Y to face `-Z`; its right-jamb `door_leaf` hinges inward (`+78°` around local Y) into the warm-lit corridor.
- `eva_flashlight_arm_proxy` extends toward Sculta `(-X_s, +Y_s, -Z_s)` so the right forearm enters cleanly from Unity lower-right (`+X_u, -Y_u, -Z_u`) sharing the origin of `tactical_flashlight`.

## Unity-native substitutions (honest accounting)

Everything below is procedurally generated inside `ReferenceSixSameAngleShot.cs` (no reference image projection, no external textures):

- **Weathered PBR surfaces**: in-memory box-projected UVs + `RecalculateTangents()` with domain-warped fBm grime/rust/oil maps on `URP/Lit` materials.
- **Wet dark floor**: procedural puddle roughness (`_MetallicGlossMap`, smoothness `0.42–0.96`), normal map, and a realtime `ReflectionProbe` capturing the blazing orange doorway streak.
- **Diamond-quilted frosted pod interior**: procedural `512 × 512` pillowed diamond quilt albedo + linear tangent-space `_BumpMap` on the Sculta backrest/bolsters (smooth frosted fabric on the headrest pillow).
- **Canopy frost, rim crust & hanging icicles**: procedural dendritic frost-edge alpha/albedo texture on transparent `URP/Lit` canopy glass; irregular crystal clusters and tapered icicles placed via area-weighted triangle sampling (`SampleMeshSurfacePointsAreaWeighted`) across `tray_gasket` (320 fine crystals), `canopy_foot_hoop`, and `canopy_rail_*` (90 icicles + 160 crystals total) so rime encrusts the whole curved rim evenly without corner clustering or floating bounds-box icicles.
- **Pod ID stencils & diagnostic displays**: procedural `512 × 256` weathered ochre plates with left-to-right bitmap stencil markings (`CA-734`..`CA-751`) + warning triangle, plus `256 × 256` cyan-green telemetry screen graphics.
- **Draped cables & corrugated floor coolant hoses**: Catmull-Rom procedural tubes connecting `CA-734`'s interior ports to two instantiated `cryo_umbilical_plugs` multi-pin plugs resting on the front of the quilted mattress, and three heavy ribbed floor hoses emerging from lower flank flanges with two flanged steel couplers.
- **Barefoot wet footprint trail**: 16 alternating anatomically shaped left/right footprint decal quads (heel, arch, ball, 5 toes) exiting `CA-734` along the walkway toward the doorway, rendered as solid dark wet glossy puddle imprints (`_Metallic = 0.25`, `_Smoothness = 0.98`, max alpha `0.90`) with subtle damp inner sheen rather than white chalk outlines.
- **Low floor cryo-mist & flashlight beam**: subtle exponential-squared fog, soft radial-faded fBm mist quads hugging the floor, and 24 camera-facing radial-Gaussian additive billboard slices (`linear: true`, `z = 0.11..2.60 m`, `Blend One One`) projecting forward-left from the flashlight bezel without polygonal cone fan lines.
- **Safe smoothstep**: uses a dedicated `GlslSmoothStep(edge0, edge1, x)` helper throughout (never Unity's `Mathf.SmoothStep`).

## Visual iteration history (Unity 6000.6.0f1, URP 17.6.0)

All runs via `tools/unity-validation/run_reference06_same_angle.sh` exited `0` with zero C# compile errors and zero missing shaders/materials:

1. **Pass 1** (`1m46s` initial import): proved clean assembly of 7 tiled hall bays, 18 pods, open endwall door + receding warm corridor, reflection probe streak, and hand/flashlight rig. Visual defects caught: `CA-734` cropped far left, blocky cube frost clusters + floating icicles, second umbilical plug buried behind the tilted cushion, dark-grid-heavy quilting, faint hollow footprint outlines, severely overexposed forearm/glove with clipped cobalt collar/orange band, mint-green floor spill, and `CRYO` sign overlapping doorway frame.
2. **Pass 2** (`21s`): switched frost/icicles to mesh-vertex sampling with irregular crystal geometry, softened diamond-quilted fabric relief, moved `CRYO` sign clear onto left pier, lowered ambient/ceiling/mint lights for ultra-low-key mood, repositioned camera & hand rig, darkened floor puddles and footprints, and pulled back `FlashlightGloveBounce`. Improved mood dramatically, though vertex-step sampling clustered frost at gasket corners, second plug remained recessed, glove read too dark, and flashlight beam cone was barely legible.
3. **Pass 3** (`19s`): switched frost sampling to uniform random vertex selection across whole rim, surfaced `plug_secondary` + `umbilical_cable_2` cleanly in front of the mattress, pulled camera to `(0.76, 1.32, -1.04)` FOV `49°` so the full `CA-734` stencil and warning triangle read cleanly, restored balanced glove bounce (`1.25`) showing weave/cobalt collar/lanyard ring, brightened floor albedo slightly for footprint contrast, and replaced 3 hard cones with 6 feathered nested cones.
4. **Pass 4** (`18s`): matched `orange_band` via `TransformPath` instead of leaf node name, boosted `FlashlightMainSpot` (`intensity = 46`, `spotAngle = 46°`, `ForcePixel`), increased additive cone emission (`_BaseColor = (2.2, 2.1, 1.9)`), and lifted `postExposure` from `0.08` to `0.42`. Remaining defects noted: `orange_band` still cropped off bottom-right, polygonal fan banding on the 6 additive cones, corner-clustered rim frost, and chalky footprint outlines.
5. **Pass 5** (`20s`) & **Pass 5b** (`22s`, final accepted): moved `orange_band` forward in `eva_flashlight_arm_proxy.sculta` (`t = 0.56..0.69`, revalidated all 39 masters `WT=ok NM=0`), replaced vertex sampling with area-weighted triangle sampling (320 gasket crystals, 90 canopy icicles, 160 canopy rim crystals; removed flat `floor_frost_dust_*` discs), rewrote footprints as solid dark wet glossy imprints over brighter damp slate (`0.155` dry / `0.068` wet) under `FlashlightMainSpot` (`intensity = 58`, `spotAngle = 48°`, `aimWorld = (-0.02, 0.0, 2.35)`), and replaced the 6 open cone meshes with 24 camera-facing radial-Gaussian billboard slices. Pass 5b switched the Gaussian slice texture from sRGB (`linear: false`) to linear (`linear: true`), set explicit `_SrcBlend/_DstBlend` `One/One` ints with `_AlphaClip = 0`, and raised slice intensity (`0.24 / (1 + z * 1.15)`), restoring a silky zero-banding atmospheric beam.

## Objective tonal comparison (Rec.709 PNG luminance)

| Image | Resolution | Mean | p10 | p90 | Std dev |
|---|---:|---:|---:|---:|---:|
| `references/06-Cryogenic-Archive.png` | `1672 × 941` | `0.2106` | `0.0493` | `0.4364` | `0.1588` |
| Pass 3 `reference06_same_angle.png` | `1600 × 900` | `0.1096` | `0.0034` | `0.3205` | `0.1557` |
| Pass 4 `reference06_same_angle.png` | `1600 × 900` | `0.1499` | `0.0039` | `0.4526` | `0.1917` |
| Pass 5 `reference06_same_angle.png` | `1600 × 900` | `0.1385` | `0.0037` | `0.3811` | `0.1750` |
| Pass 5b final `reference06_same_angle.png` | `1600 × 900` | `0.1493` | `0.0037` | `0.4354` | `0.1840` |

Highlights (`p90`) essentially match the target (`0.4354` vs `0.4364`), while shadows remain intentionally deeper/higher-contrast (`p10 = 0.0037` vs `0.0493`) because Unity URP Forward lacks multi-bounce GI and true volumetric scattering inside the dark hall.

## Honest remaining gaps

- **Flashlight volumetric intensity**: the 24 camera-facing linear Gaussian billboards eliminate all polygonal cone fan banding, though the beam reads softer/more diffuse near the bezel than the crisp tight volumetric shaft in `references/06-Cryogenic-Archive.png`; true ray-marched participating-media scattering remains downstream lookdev.
- **Barefoot footprint micro-detail**: footprints now read as solid dark wet glossy prints without chalk outlines, but remain flat decal quads lacking recessed micro-normals, meniscus highlights, or puddle displacement.
- **Frost & ice organic detail**: rim crystal clusters are evenly distributed tiny jittered faceted spheres rather than delicate dendritic hoarfrost cards or translucent refracting ice meshes.
- **Flexible hose/cable physics**: interior umbilical cables and heavy floor coolant hoses are static procedural Unity tubes (no simulation/collision).
- **Hand rig / organic deformation**: `eva_flashlight_arm_proxy` is a static hard-surface padded glove embodiment proxy, not a rigged/skinned hand with realistic finger crease deformation.
- **Lighting & GI**: Unity URP Forward batchmode lacks baked/realtime GI bounce, SSR/planar wet-floor reflections, and true per-pixel volumetric lighting; `p10` remains significantly darker than the reference. Also note the two benign macOS first-import `Shader Compiler IPC Exception` lines in the Pass 1 import log; Passes 2–5b exited `0` cleanly.
