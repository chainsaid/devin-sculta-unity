# Unity validation 001 — GLB import, tiling and hero close-up pass

Date: 2026-12-23  
Validation command: `tools/unity-validation/run_validation.sh`  
Machine report: `build/unity-validation/reports/validation-report.json`  
Screenshot directory: `build/unity-validation/screenshots/`

## Scope and result

This was the first rendered Unity validation pass for the current Sculta batch. The reusable scaffold in `tools/unity-validation/` generated the disposable project at `build/unity-validation/DeepOrbitValidation`, imported 14 GLBs through Unity editor import, built 15 validation scenes and rendered 47 PNG shots. The important screenshots were visually inspected, and multiple composition/lighting correction iterations were performed before accepting the final set.

Validated assets:

- `unity_calibration_assembly`
- `tiling_validation_assembly`
- `airlock_corridor_module`
- `airlock_corridor_connection_trim`
- `docking_tunnel_midsection`
- `docking_tunnel_ring`
- `hull_breach_fragment_kit`
- `hull_breach_noncircular_variant`
- `gf731_wayfinding_kit`
- `gf731_curved_wayfinding_variant`
- `cryo_pod`
- `data_core_rack`
- `data_core_lock_variants`
- `recovery_drone`

Environment reported by the final run:

| Item | Value |
|---|---|
| Unity editor | `6000.6.0f1` |
| glTFast | `6.22.0` |
| Universal Render Pipeline | `17.6.0` |
| Render pipeline asset | `PC_RPAsset` |
| Color space | Linear |
| Quality level | `PC` |
| Unity project | `build/unity-validation/DeepOrbitValidation` |

All 14 assets report successful copy, SHA-256 match and editor import. There are zero missing material slots, zero missing/error shaders, zero missing scripts and zero material-slot-count mismatches. Mesh-renderer counts and unique-material counts match the glTF expectations. The final Unity editor log contains no GLB import warning or error lines. It does contain one non-fatal licensing line, `[Licensing::Module] Error: Access token is unavailable; failed to update`, immediately followed by successful entitlement resolution and license update; the batch exited with status 0.

No `.sculta` source was edited in this round. No small geometry defect was sufficiently unambiguous to justify a source fix, so `tools/validate_sculta_assets.sh` did not need to be rerun.

## Coordinate conversion and pivot calibration

The calibration assembly now passes all six pivot checks (`6/6`) after accounting for Unity glTFast's documented handedness conversion rather than treating raw glTF coordinates as Unity coordinates.

Observed/validated mapping:

- Sculta source vertical `+Z` becomes Unity `+Y`.
- Sculta source longitudinal/front direction `-Y` becomes glTF/Unity `+Z` for these assets.
- glTFast aligns glTF/Unity front `+Z`, but converts right-handed glTF coordinates to Unity's left-handed coordinates by inverting the X component of positions/directions.
- Consequently a raw glTF node position such as `x=-1.0` appears in Unity as `x=+1.0`. This is expected conversion behavior, not pivot loss or random mirroring.
- The wayfinding faces are correctly readable when viewed from Unity `+Z`; text is not visually mirrored.

The first scaffold iteration incorrectly treated those X signs as failures. The corrected test now passes:

- `calibration_cube=(1,0,0)`
- `calibration_cylinder=(0.25,0,0)`
- `assembly_base=(-0.72,0,0)`
- `assembly_pin=(-0.72,0.04,0)`
- `assembly_ring=(-0.72,0.4,0)`
- `calibration_bolt_0=(-0.48,0.07,0.15)`

Relevant screenshots:

- `build/unity-validation/screenshots/calibration_iso.png`
- `build/unity-validation/screenshots/calibration_front.png`
- `build/unity-validation/screenshots/calibration_right.png`
- `build/unity-validation/screenshots/calibration_fit_closeup.png`

The close-up shows clean pin/ring/base contact shadows and readable separate red/blue/yellow/steel materials. No axis, scale or pivot defect is indicated.

## Automated import matrix

Sizes below are Unity/glTF-axis sizes (`X`, `Y-up`, `Z-forward`), not the original Sculta Z-up ordering. “Missing” is material slots / shaders / scripts.

| Asset | Unity size (m) | Size check | Unity transforms / glTF nodes (scene roots) | Renderers / unique materials | Missing |
|---|---:|---|---:|---:|---:|
| `unity_calibration_assembly` | 2.280 × 0.500 × 0.500 | pass | 12 / 12 (1) | 9 / 6 | 0/0/0 |
| `tiling_validation_assembly` | 7.940 × 5.400 × 3.720 | pass | 320 / 320 (1) | 299 / 36 | 0/0/0 |
| `airlock_corridor_module` | 1.680 × 2.460 × 1.200 | pass | 115 / 115 (1) | 98 / 33 | 0/0/0 |
| `airlock_corridor_connection_trim` | 1.730 × 2.525 × 0.288 | pass | 59 / 59 (1) | 48 / 19 | 0/0/0 |
| `docking_tunnel_midsection` | 5.454 × 5.440 × 0.980 | pass | 184 / 184 (1) | 174 / 28 | 0/0/0 |
| `docking_tunnel_ring` | 5.792 × 5.792 × 1.194 | pass | 198 / 198 (1) | 185 / 30 | 0/0/0 |
| `hull_breach_fragment_kit` | 3.400 × 2.788 × 1.030 | pass | 218 / 218 (1) | 197 / 41 | 0/0/0 |
| `hull_breach_noncircular_variant` | 1.360 × 1.565 × 0.519 | pass | 79 / 79 (1) | 66 / 18 | 0/0/0 |
| `gf731_wayfinding_kit` | 2.460 × 1.080 × 0.056 | pass | 220 / 220 (1) | 165 / 12 | 0/0/0 |
| `gf731_curved_wayfinding_variant` | 0.754 × 0.810 × 0.176 | pass | 40 / 40 (1) | 28 / 10 | 0/0/0 |
| `cryo_pod` | 2.114 × 1.819 × 1.969 | warning | 207 / 207 (1) | 171 / 39 | 0/0/0 |
| `data_core_rack` | 1.160 × 1.550 × 0.982 | pass | 274 / 273 (2) | 255 / 45 | 0/0/0 |
| `data_core_lock_variants` | 0.728 × 0.166 × 0.240 | pass | 56 / 56 (1) | 36 / 15 | 0/0/0 |
| `recovery_drone` | 0.840 × 0.454 × 0.503 | pass | 163 / 163 (1) | 138 / 35 | 0/0/0 |

The `data_core_rack` transform count is explained rather than a defect: the glTF has two scene roots (`rack` and `core`) so glTFast/Unity adds one wrapper transform. This is useful behavior for downstream work because the cartridge remains independently movable from the rack.

## Visual correction iterations performed

The accepted screenshots are not the first unchecked output. The correction loop included:

1. Correcting the pivot test and camera-side interpretation for glTFast X inversion.
2. Reversing planar/sign close-ups from the initial `-Z` side to the correct Unity `+Z` front. The first wayfinding images showed blank backing; the corrected images show the actual sign faces.
3. Swapping the simplified tiling-assembly interior camera X positions after the same conversion was recognized.
4. Reframing broad group targets into local targets: single honeycomb cells, local midsection seam/light hardware, exact hinge/lock/bearing hardware and the docking clamp.
5. Replacing close-range point-light fill with a camera-aligned low-intensity directional fill. This removed the severe white clipping in copper/honeycomb/hydraulic close-ups while keeping dark trim readable.
6. Lowering hero assets onto the validation floor instead of leaving a visible hover gap.
7. Using a wider 65° macro lens for the data-core connector shots so the camera sits inside the rack frame rather than outside its side posts.

The final screenshots are visually usable for the intended inspection. A few mechanical interiors are necessarily edge-on or partially occluded because they are inside a partially inserted cartridge/rack; the important pins, springs, gap and hardware are visible.

## Tiling validation

Relevant screenshots:

- `build/unity-validation/screenshots/tiling_validation_iso.png`
- `build/unity-validation/screenshots/tiling_validation_corridor_axis.png`
- `build/unity-validation/screenshots/tiling_validation_docking_axis.png`
- `build/unity-validation/screenshots/production_tiling_exterior_iso.png`
- `build/unity-validation/screenshots/production_corridor_axis_tiling.png`
- `build/unity-validation/screenshots/production_docking_axis_tiling.png`
- `build/unity-validation/screenshots/production_trim_joint_closeup.png`
- `build/unity-validation/screenshots/production_docking_splice_closeup.png`

Findings:

- The simplified dimensional validation assembly imports at the expected overall size and axis orientation. After correcting camera X placement, both corridor and docking axis views look down the intended rows rather than the wrong adjacent assembly.
- Production corridor modules tile cleanly at the intended `1.20 m` pitch. Repeated wall frames, ceiling grates, floor grates, windows and handrails maintain cadence without visible doubled surfaces.
- Production docking midsections tile cleanly at the intended `0.98 m` pitch. The hoop cadence is continuous and the entry ring reads as a distinct end assembly.
- Sparse `airlock_corridor_connection_trim` placement at `z=-0.60` and `z=1.80` reads correctly as selected bolted joints rather than uniform repetition.
- The docking splice close-up shows layered compression/liner/gasket construction. No moiré, speckling or obvious coplanar flicker surrogate is visible in the rendered still.

## Asset close-up conclusions

### `airlock_corridor_module`

Screenshots:

- `build/unity-validation/screenshots/airlock_corridor_module_overview.png`
- `build/unity-validation/screenshots/airlock_corridor_module_window_detail.png`

The window frame, recessed glass and surrounding wall thickness read as a layered manufactured assembly rather than floating appliqué. Contact shadows around the frame and handrail standoffs are visible. Material indices look correct: ivory wall panels, dark frame, blue glass, ochre accents and black fasteners are distinguishable. No z-fighting is evident in the frame/wall contact.

### `airlock_corridor_connection_trim`

Screenshots:

- `build/unity-validation/screenshots/airlock_corridor_connection_trim_overview.png`
- `build/unity-validation/screenshots/airlock_corridor_connection_trim_service_connector_closeup.png`
- `build/unity-validation/screenshots/airlock_corridor_connection_trim_threshold_closeup.png`

The service cassette, three socket shells, black/red/copper inserts, hanging cover hinge and short cable loop are readable after the front-direction correction. The threshold bridge, raised cleats, hinge barrels, fishplates and screw heads are also readable. The asset is intentionally dark; it benefits from the added validation fill but does not show missing-material or inverted-normal symptoms. Fishplate/frame and cleat/bridge contact shadows are present. No z-fighting is evident at these captured angles.

### `docking_tunnel_midsection`

Screenshots:

- `build/unity-validation/screenshots/docking_tunnel_midsection_overview.png`
- `build/unity-validation/screenshots/docking_tunnel_midsection_liner_hoop_detail.png`

The first broad target selected the entire circular liner and was not useful; the corrected local seam/light target shows housing, lens, liner ribs and panel layering at close range. Emissive lens material is correctly assigned. No seam doubling or material-index error is evident.

### `docking_tunnel_ring`

Screenshots:

- `build/unity-validation/screenshots/docking_tunnel_ring_overview.png`
- `build/unity-validation/screenshots/docking_tunnel_ring_docking_clamp_closeup.png`

The corrected outside/front-quarter view shows the clamp body, jaw plate, pin/hydraulic barrel and orange accent relationship clearly. Contact shadows around the clamp mounting hardware are plausible. No confirmed clamp intersection or z-fighting artifact is visible in this pose. A downstream pose/clearance test is still needed if the clamp will articulate.

### `hull_breach_fragment_kit`

Screenshots:

- `build/unity-validation/screenshots/hull_breach_fragment_kit_overview.png`
- `build/unity-validation/screenshots/hull_breach_fragment_kit_rim_doubler_closeup.png`
- `build/unity-validation/screenshots/hull_breach_fragment_kit_copper_crimp_closeup.png`
- `build/unity-validation/screenshots/hull_breach_fragment_kit_honeycomb_closeup.png`

The edge-on corrected rim shot makes the bolted doubler plate on the curled petal readable despite the intentionally cluttered fracture layers. The copper crimp shot clearly shows red cable insulation, metal collar/crimp and separated copper strands. The honeycomb close-up shows nested exposed cells, bright fracture metal and orange insulation/backing with strong contact layering.

No speckled coplanar z-fighting is visible in these stills. The doubler/petal and honeycomb/backing overlaps remain deliberate manufactured/contact overlaps rather than automatic defects. Because z-fighting is view- and motion-dependent, these two areas should still receive an interactive grazing-angle check if they become hero camera shots.

### `hull_breach_noncircular_variant`

Screenshots:

- `build/unity-validation/screenshots/hull_breach_noncircular_variant_overview.png`
- `build/unity-validation/screenshots/hull_breach_noncircular_variant_nc_honeycomb_doubler_closeup.png`
- `build/unity-validation/screenshots/hull_breach_noncircular_variant_nc_copper_closeup.png`

The non-circular reuse variant preserves readable honeycomb, fracture backing, crimp and exposed copper detail. The final directional-fill iteration removed the earlier white clipping. No source-scale or material assignment problem is evident.

### `gf731_wayfinding_kit`

Screenshots:

- `build/unity-validation/screenshots/gf731_wayfinding_kit_overview.png`
- `build/unity-validation/screenshots/gf731_wayfinding_kit_airlock_small_text.png`
- `build/unity-validation/screenshots/gf731_wayfinding_kit_danger_exit_text.png`

The corrected front view confirms the important axis result: `AIRLOCK`, `DANGER`, `EXIT`, `GF-731`, arrows and small labels face the correct way and are not mirrored. Small segmented text remains readable at the captured resolution. Screw heads, washers, backing plates and text sit in visually distinct layers with no evident z-fighting. The segmented font is stylized but legible; a continuous-stroke block-letter library remains an aesthetic option, not a required correctness fix.

### `gf731_curved_wayfinding_variant`

Screenshots:

- `build/unity-validation/screenshots/gf731_curved_wayfinding_variant_overview.png`
- `build/unity-validation/screenshots/gf731_curved_wayfinding_variant_curved_insert_closeup.png`

The curved sheet shading is smooth and the insert `EXIT` text, arrows, screws and curved backing remain crisp. Layer offsets are physically visible rather than coplanar. No curved-surface shading collapse or text mirroring is evident.

### `cryo_pod`

Screenshots:

- `build/unity-validation/screenshots/cryo_pod_overview.png`
- `build/unity-validation/screenshots/cryo_pod_canopy_hinge_closeup.png`
- `build/unity-validation/screenshots/cryo_pod_tray_seal_closeup.png`

The transparent canopy material, dark frame, hinge shaft/blocks, lift struts, tray seal, control display, warning label and closed/open pod variants all render coherently. The hinge close-up is mechanically readable and the seal is visible as a seated perimeter component. No transparency missing-material problem or obvious inverted canopy normal is evident.

One measurement warning remains: Unity's aggregate renderer bounds are approximately `+12.269 mm` in X and `+7.855 mm` in Y relative to the independently parsed glTF vertex bounds, while Z matches exactly. Renderer-level extremes isolate the difference to the rotated `cryo_valve_wheel_1` and rotated open-canopy `canopy_foot_hoop_hero` contributors. Because all non-rotated/simple assets match tightly and the visual pose is correct, this is currently treated as a suspected rotated shared-instance/coordinate-conversion measurement nuance, not a confirmed Sculta geometry error. It should be investigated further only if millimeter-level rotated-instance bounds become important.

### `data_core_rack`

Screenshots:

- `build/unity-validation/screenshots/data_core_rack_overview.png`
- `build/unity-validation/screenshots/data_core_rack_rear_connector_closeup.png`
- `build/unity-validation/screenshots/data_core_rack_rack_socket_closeup.png`
- `build/unity-validation/screenshots/data_core_rack_service_lock_closeup.png`
- `build/unity-validation/screenshots/data_core_rack_bearing_cage_closeup.png`

The wide-macro side shots now show the gold rear-connector pin field, tapered pin tips, dark plug/socket bodies and socket contact springs edge-on. The visible separation between pin tips and socket contacts is consistent with the intentionally partially extracted cartridge pose documented in review 016; it is not a missing connector or accidental offset.

The service-lock shot shows the solenoid coil, plunger/spring train, cartridge lock plate and red wire tail clearly. The bearing-cage shot shows carriage blocks, cage frames and needle rollers with readable contact shadow. The small loose bolts visible near the rack are the intentional `rack/loose_hardware` zero-G storytelling pieces documented in the source, not accidentally detached rails.

No z-fighting is evident in the bearing cage, rail end, lock or connector close-ups. The connector remains mechanically cramped by design; if it becomes a hero interaction point, the previously planned true sloped keyway lead-ins and connector latch shell are still appropriate modeling enhancements.

### `data_core_lock_variants`

Screenshots:

- `build/unity-validation/screenshots/data_core_lock_variants_overview.png`
- `build/unity-validation/screenshots/data_core_lock_variants_engaged_lock_closeup.png`
- `build/unity-validation/screenshots/data_core_lock_variants_travel_scale_closeup.png`

`ENGAGED` and `RETRACTED` text reads correctly. The plunger/spring/lock-plate relationship, compressed versus extended spring pose, witness rails, yellow pointers and travel ticks are legible. No text mirroring or scale-label orientation problem is present.

### `recovery_drone`

Screenshots:

- `build/unity-validation/screenshots/recovery_drone_overview.png`
- `build/unity-validation/screenshots/recovery_drone_left_manipulator_closeup.png`
- `build/unity-validation/screenshots/recovery_drone_hydraulic_hose_closeup.png`

The split claw wrist/knuckle/tip hierarchy, hardened tips, limb armor, blue joint collars, hydraulic hose slack and end fittings are readable. Contact shadows at the foot treads and arm joints are plausible. Hose segments and fittings meet cleanly; no missing material, inverted surface or obvious intersection artifact is evident. Per-pincer articulation still needs downstream pivot/animation validation if the drone will move.

## Z-fighting and contact-shadow classification

Batch screenshots are still images, so they cannot prove the absence of temporal flicker at every grazing angle. The classification below is therefore visual evidence from the rendered validation angles, not a substitute for later interactive inspection.

| Area | Z-fighting classification | Contact-shadow/material-layer result |
|---|---|---|
| Production corridor tiling seams | **Not evident** | continuous repeated frames/grates; no seam doubling visible |
| Production docking tiling/splice seams | **Not evident** | compression/liner layers read cleanly |
| Trim fishplates, gasket, threshold and service connector | **Not evident** | mounted contact shadows visible; dark materials remain distinguishable |
| Hull rim doubler on curled petal | **Not evident in captured edge-on view** | bolted plate/petal layering readable; deliberate overlap remains a coverage suspect for later grazing-angle motion inspection |
| Hull/non-circular honeycomb and backing | **Not evident** | nested cells/backing readable with strong contact layering |
| Wayfinding screw/washer/text stacks | **Not evident** | plates, washers, screws and raised text separate cleanly |
| Cryo hinge, struts and tray seal | **Not evident** | hinge/seal seating and transparent canopy layers readable |
| Data-core connector, bearing cages and service lock | **Not evident** | pins/springs/rollers/plunger contacts readable; connector gap intentionally visible |
| Drone claw, hydraulic hose and end fittings | **Not evident** | joint/hose/fitting contact shadows readable |

Summary:

- **Confirmed z-fighting:** none in the final rendered set.
- **Visually suspected z-fighting:** none. The only unresolved coverage risk is view-dependent flicker at deliberate hull doubler/petal, honeycomb/backing and docking gasket overlaps; these are not observed artifacts in the captures.
- **Contact shadows:** confirmed/visible in the important manufactured-contact areas after lighting correction.

## Winding/normal diagnostic interpretation

The scaffold's experimental Unity-side winding metric is high for most hard-surface assets but low/mixed for `data_core_rack` (`0.291`), `gf731_wayfinding_kit` (`0.452`), `gf731_curved_wayfinding_variant` (`0.481`) and `data_core_lock_variants` (`0.590`). This is **not** being treated as confirmed inverted geometry for three reasons:

1. Direct source-side sampling of the glTF POSITION/NORMAL/index data during this review found internally consistent authored normals across the batch.
2. The final Unity renders show correct visible exterior faces, correct text orientation, correct lighting response and no broad missing/culled surfaces.
3. The metric is an experimental geometric-winding-vs-authored-normal comparison, not a direct renderability test; importer coordinate conversion and combined/shared mesh handling can make it difficult to interpret without per-mesh decomposition.

The correct interpretation is therefore: no visual or import evidence of inverted normals, but the scaffold metric needs refinement before it can be used as a pass/fail diagnostic. This is a validation-tool issue, not a confirmed Sculta defect.

## Captured-log limitation

`build/unity-validation/reports/validation-captured-editor-log.txt` is empty because the in-editor callback is attached only during the validation runner and the runner produced no warnings/errors of its own. It does not capture the earlier package/import phase. The authoritative log for this round is therefore:

- full log: `build/unity-validation/logs/unity-editor.log`
- extracted relevant lines: `build/unity-validation/reports/unity-editor-log-excerpts.txt`

The extraction contains the licensing/package/project lines and no GLB import warnings/errors. A future scaffold iteration should either write explicit start/end marker lines into the captured log or copy the batch log after completion so an empty file is not ambiguous.

## Source-versus-Unity-layer recommendations

No immediate Sculta source correction is required from this pass.

Handle downstream in Unity/materials/lighting:

- final wear, roughness variation, decals, dirt, edge aging and photorealistic material response;
- production interior lighting/exposure rather than validation fill lights;
- collision/walkability proxies for corridor, trim threshold, tunnel walkway and hero props;
- interactive/grazing-angle z-fighting inspection if hull doubler, honeycomb or gasket seams become hero shots;
- articulation poses for drone pincers, docking clamps, cryo canopy and data-core lock/cartridge;
- any gameplay-specific LOD/instancing/kit assembly optimization.

Possible future Sculta modeling improvements, none required as correctness fixes:

1. true sloped keyway lead-ins and connector latch shell for a hero data-core connector interaction;
2. continuous-stroke block-letter option if segmented small text is too stylized at very close range;
3. generalized small/medium/large non-circular hull tear presets;
4. plain/no-window and fully damaged/light-out corridor variants;
5. tunnel-to-corridor transition adapter;
6. additional cryo latch linkage, manifold gauge and valve packing detail.

## Remaining validation/modeling queue

Not yet part of this Unity batch:

- `airlock_pressure_door`
- `eva_service_platform`

Recommended next validation work:

1. Import those two remaining masters into the same scaffold and compare their pivots/materials/close-up hardware.
2. Build a door-plus-corridor tiling assembly and a tunnel-to-corridor transition mockup.
3. Perform interactive or multi-angle z-fighting inspection only for the deliberate overlap areas identified above.
4. Validate collision and traversability separately; this round was visual/import validation, not collision validation.
5. Investigate the small rotated-instance cryo bounds delta only if precise rotated-part bounding boxes matter downstream.
6. Refine or replace the experimental winding metric before using it in automated pass/fail reporting.

## Generated validation artifacts

Disposable generated project and outputs:

- project: `build/unity-validation/DeepOrbitValidation`
- screenshots: `build/unity-validation/screenshots/`
- machine report: `build/unity-validation/reports/validation-report.json`
- TSV summary: `build/unity-validation/reports/asset-import-summary.tsv`
- hierarchy dumps: `build/unity-validation/reports/hierarchy/`
- editor log: `build/unity-validation/logs/unity-editor.log`
- extracted log lines: `build/unity-validation/reports/unity-editor-log-excerpts.txt`

Reusable committed scaffold:

- `tools/unity-validation/create_project.sh`
- `tools/unity-validation/run_validation.sh`
- `tools/unity-validation/extract_unity_log.py`
- `tools/unity-validation/packages.manifest.json`
- `tools/unity-validation/Editor/ValidationModels.cs`
- `tools/unity-validation/Editor/ValidationRunner.cs`
- `tools/unity-validation/Editor/ValidationScenes.cs`
- `tools/unity-validation/Editor/ValidationUtility.cs`
- `tools/unity-validation/README.md`
