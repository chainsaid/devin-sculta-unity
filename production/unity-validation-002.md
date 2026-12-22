# Unity validation 002 — assembly interfaces, articulation pivots and grazing-angle inspection

- Date: 2026-12-23
- Validation command: `tools/unity-validation/run_validation.sh`
- Final machine-report timestamp: `2026-12-22T20:18:42Z`
- Machine report: `build/unity-validation/reports/validation-report.json`
Screenshot directory: `build/unity-validation/screenshots/`

## Scope and result

This second rendered Unity validation pass extended the reusable scaffold in `tools/unity-validation/` rather than creating a separate validation system. The final run imported **16 GLBs**, built **26 validation scenes**, rendered **90 PNG screenshots**, wrote **24 numerical interface measurements** and recorded **15 temporary articulation/pivot results**. All 26 scenes completed with status `ok`.

The final run exited with Unity status `0`. All 90 screenshot files recorded in the machine report exist; there are no missing or extra top-level PNGs in the final screenshot directory. Every final screenshot was personally inspected with the image-reading tool. The last scaffold edit only corrected recorded camera-target metadata; after that final render, 86/90 PNGs were bit-identical to the already inspected images and the 4 PNGs whose bytes changed were re-opened and inspected individually.

Validated assets:

- `unity_calibration_assembly`
- `tiling_validation_assembly`
- `airlock_corridor_module`
- `airlock_corridor_connection_trim`
- `airlock_pressure_door`
- `eva_service_platform`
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

All 16 assets report successful copy, SHA-256 match and editor import. There are zero missing material slots, zero missing/error shaders, zero missing scripts and zero material-slot-count mismatches. The final Unity editor log contains normal glTFast import lines for all 16 files and no GLB import error. It still contains the same non-fatal licensing line, `[Licensing::Module] Error: Access token is unavailable; failed to update`, immediately followed by successful entitlement resolution and license update. It also contains Unity's unrelated internal `Hidden/ChartRasterizerHardware` conservative-rasterization note; neither line affected the successful batch exit.

No `.sculta` source was edited in this round. Since no Sculta source changed, `tools/validate_sculta_assets.sh` did not need to be rerun for this validation pass.

## Scaffold additions in this pass

The committed scaffold now includes:

- the two missing production assets, `airlock_pressure_door` and `eva_service_platform`;
- a measured `door_plus_corridor` assembly;
- a floor-aligned and centerline-aligned circular-tunnel-to-rectangular-corridor analysis proxy;
- temporary posed articulation scenes for drone pincers, docking clamp hardware, cryo canopy hardware and the data-core cartridge/service lock;
- low-grazing-angle z-fighting scenes for hull layering, trim layering and wayfinding text/hardware stacks;
- numerical measurement and articulation records in `validation-report.json`;
- a replacement Unity-mesh-space winding/normal consistency diagnostic;
- measured inner-aperture extraction for the corridor end ring using mesh/plane intersections, plus box-frame inner-face measurement for the pressure door;
- screenshot cleanup at the start of `run_validation.sh`, preventing stale PNGs from surviving between runs.

## Automated import matrix

Sizes below are Unity/glTF-axis sizes (`X`, `Y-up`, `Z-forward`), not the original Sculta Z-up ordering. “Missing” is material slots / shaders / scripts.

| Asset | Unity size (m) | Size check | Unity transforms / glTF nodes (scene roots) | Renderers / unique materials | Missing |
|---|---:|---|---:|---:|---:|
| `unity_calibration_assembly` | 2.280 × 0.500 × 0.500 | pass | 12 / 12 (1) | 9 / 6 | 0/0/0 |
| `tiling_validation_assembly` | 7.940 × 5.400 × 3.720 | pass | 320 / 320 (1) | 299 / 36 | 0/0/0 |
| `airlock_corridor_module` | 1.680 × 2.460 × 1.200 | pass | 115 / 115 (1) | 98 / 33 | 0/0/0 |
| `airlock_corridor_connection_trim` | 1.730 × 2.525 × 0.288 | pass | 59 / 59 (1) | 48 / 19 | 0/0/0 |
| `airlock_pressure_door` | 3.200 × 2.800 × 0.417 | pass | 45 / 45 (1) | 37 / 13 | 0/0/0 |
| `eva_service_platform` | 2.401 × 1.072 × 1.237 | pass | 34 / 34 (1) | 27 / 14 | 0/0/0 |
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

The previously documented `cryo_pod` aggregate-bounds warning is unchanged: approximately `+12.269 mm` in X and `+7.855 mm` in Y relative to independently parsed glTF vertex bounds, with Z effectively exact. The extremes remain associated with rotated open-canopy/valve contributors. This is still treated as a rotated shared-instance/bounds-measurement nuance, not a confirmed Sculta geometry error.

## Visual correction and inspection loop

The accepted set required several correction rounds rather than acceptance of the first technically successful render:

1. The first pass produced black or blocked door-hardware framing, an unusable frame-joint close-up, overly broad detail framing, shallow edge-on grazing views with insufficient context and dark tunnel/backdrop regions. Cameras, detail keywords, fill lights, backdrops and grazing directions were corrected.
2. The next set exposed validation-only end walls in exterior isometric views. Those walls are useful as neutral interior backdrops but are now hidden only for the exterior iso shots, then restored for interior shots.
3. A further inspection found the simplified tiling iso too tightly cropped and the drone pincer macro closer to a medium shot. The tiling camera was pulled back and the pincer camera moved into true macro range.
4. One redundant data-core connector articulation shot was removed after inspection showed that the fixed rack shell occluded it; the existing unstaged rear-connector and rack-socket hero close-ups provide clearer evidence of that interface.
5. The initial hard-coded clear-opening comparison was replaced by actual mesh/plane and box-inner-face measurements, then validated in the final successful run.

Residual composition limitations were accepted deliberately: the cryo tray-seal shot remains relatively broad because the master contains both closed and open pods, and `production_trim_joint_closeup` reads partly as an axial context shot. Complementary hardware close-ups and the dedicated grazing-trim scene cover the relevant evidence. These are presentation limitations, not hidden import failures.

## Door-plus-corridor interface measurements

Relevant screenshots:

- `build/unity-validation/screenshots/door_corridor_context_iso.png`
- `build/unity-validation/screenshots/door_corridor_interior_approach.png`
- `build/unity-validation/screenshots/door_corridor_threshold_macro.png`
- `build/unity-validation/screenshots/door_corridor_frame_joint_macro.png`
- `build/unity-validation/screenshots/door_corridor_ceiling_axis.png`
- `build/unity-validation/screenshots/door_corridor_hardware_context.png`

The validation placement uses a nominal structural-flush assumption: the nearest pressure-door frame face is flush with the positive end face of the final corridor end frame. Measurements are extracted from Unity renderer bounds, mesh-plane intersections or box-frame inner faces as noted; they are not eyeballed.

| Measurement | Value | Interpretation |
|---|---:|---|
| Door frame to corridor end-frame axial gap | `0.000 m` | nominal structural faces are exactly flush in the test placement |
| Corridor end threshold into door threshold axial overlap | `0.0175 m` | positive overlap along the corridor/door axis |
| Threshold overlap x-direction clearance width | `0.880 m` | the axially overlapping parts also overlap across this width |
| Threshold overlap vertical clearance height | `0.0475 m` | the axially overlapping parts also overlap vertically |
| Threshold volumetric intersection | `confirmed` | conservative renderer-bounds proxy; exact triangle boolean collision was not part of this pass |
| Corridor floor grate top minus door threshold top | `0.006 m` | corridor walking grate is 6 mm higher than the door threshold top |
| Corridor floor grate top minus door frame sill top | `0.016 m` | corridor walking grate is 16 mm higher than the structural sill top |
| Ceiling grate lower surface reference | `2.152 m` | corridor ceiling-grate underside in Unity Y |
| Door frame center x offset from corridor centerline | `0.000 m` | no lateral centering error in the nominal assembly |
| Corridor measured clear opening width | `1.240 m` | mesh-plane inner-aperture measurement, inner sides `-0.620..+0.620 m` |
| Corridor measured clear opening height | `2.100 m` | mesh-plane inner-aperture measurement, inner sill/header `0.100..2.200 m` |
| Door measured clear opening width | `1.080 m` | box-frame inner faces `-0.540..+0.540 m` |
| Door measured clear opening height | `2.050 m` | box-frame inner sill/header `0.100..2.150 m` |
| Corridor width minus door width | `0.160 m` | door aperture is 80 mm narrower per side if centered |
| Corridor height minus door height | `0.050 m` | height difference is at the head because sill datums match |

Interface conclusion:

- The door and corridor are correctly centered and can be placed flush structurally.
- They are **not yet plug-compatible as production assemblies**. The corridor end threshold overlaps the pressure-door threshold by `17.5 mm` over a measured `0.880 m × 0.0475 m` bounds intersection region. Simply translating the door by `17.5 mm` would remove that threshold overlap but reopen the same amount as a structural frame gap, so translation alone is not a valid fix.
- The pressure-door aperture is measurably smaller than the corridor aperture: `160 mm` total width difference and `50 mm` height difference. This is not automatically wrong for a pressure door, but it requires a deliberate trim/adapter reveal rather than pretending the frames are identical.
- The walking-surface mismatch is small but nonzero (`6 mm` to the door threshold, `16 mm` to the structural sill), and the door header underside is below the corridor opening top. A threshold/head transition detail or adapter is required.
- No source geometry edit was made because the correct solution is an interface-design decision, not a definite isolated modeling error.

## Tunnel-to-corridor transition analysis

Relevant screenshots:

- `build/unity-validation/screenshots/transition_mockup_overview.png`
- `build/unity-validation/screenshots/transition_floor_aligned_context.png`
- `build/unity-validation/screenshots/transition_floor_aligned_interior.png`
- `build/unity-validation/screenshots/transition_centerline_floor_step.png`
- `build/unity-validation/screenshots/transition_rectangular_opening_macro.png`

This is a validation proxy, not a production adapter. Two stations compare the same circular docking tunnel and rectangular corridor: one floor-aligned and one centerline-aligned. Cyan rails/witness geometry only make scale and walking-surface relationships readable.

| Measurement | Value | Interpretation |
|---|---:|---|
| Tunnel shell outer x/y extents | `5.240 × 5.240 m` | circular tunnel shell scale excluding small attachments |
| Floor-aligned walkway vertical mismatch | `0.000 m` | the proxy can exactly align the two walking surfaces by raising the tunnel |
| Floor-aligned tunnel center offset above corridor center | `1.134 m` | tunnel center must sit this far above corridor center for walking surfaces to align |
| Centerline-aligned floor step | `1.134 m` | if center axes align instead, the walking surfaces differ by the same amount |
| Tunnel inner diameter minus corridor clear width | `3.360 m` | `4.600 m` circular bore versus `1.240 m` corridor clear width |
| Tunnel inner diameter minus corridor clear height | `2.500 m` | `4.600 m` circular bore versus `2.100 m` corridor clear height |
| Circular tunnel area / corridor opening area | `6.3821` | simple clear-section ratio, not usable walking-width ratio |
| Transition adapter requirement | `required` | direct abutment is not a valid production interface |

Transition conclusion:

- A dedicated circular-to-rectangular transition adapter is definitely required.
- Floor alignment solves the walking surface but leaves a large unsupported annular/vertical opening around the small rectangular corridor mouth.
- Centerline alignment makes the geometric axes neat but creates a measured `1.134 m` floor step, which is not traversable as a normal corridor connection.
- The correct next step is a separate adapter design with a stepped/ramped or bulkheaded transition, not scaling either production module and not treating the cyan validation rails as a finished adapter.

## Articulation and pivot validation

These are temporary validation poses only. They are not production animation rigs and did not modify any `.sculta` file.

Relevant screenshots:

- `build/unity-validation/screenshots/articulation_drone_context.png`
- `build/unity-validation/screenshots/articulation_drone_pincer_macro.png`
- `build/unity-validation/screenshots/articulation_docking_context.png`
- `build/unity-validation/screenshots/articulation_docking_clamp_macro.png`
- `build/unity-validation/screenshots/articulation_cryo_context.png`
- `build/unity-validation/screenshots/articulation_cryo_canopy_macro.png`
- `build/unity-validation/screenshots/articulation_data_core_context.png`
- `build/unity-validation/screenshots/articulation_data_core_lock_macro.png`

### Recovery drone

Four pincer shell nodes were temporarily posed at ±22°. All four shell meshes have their mesh-local origin inside their own bounds (`outside distance 0`), so the shell meshes themselves are suitable pivot candidates. However, claw knuckles and tips are sibling nodes rather than children of the moving shell nodes; they remain static when the shells rotate. The hydraulic rod is likewise a separate rigid node with no encoded telescoping/kinematic constraint.

Conclusion: **pivot-ready shells, but not animation-ready as a hierarchy**. A future rig must either reparent/group the tip/knuckle chain or drive those siblings explicitly. This is a rigging/hierarchy limitation, not evidence of misplaced shell mesh geometry.

### Docking clamp

The clamp jaw, hydraulic barrel and hydraulic rod mesh vertices remain in tunnel-absolute coordinates; their mesh-local origins are meters outside the actual parts (`2.3117 m`, `2.6348 m` and `2.5502 m` respectively in the audited instances). The scaffold used a compensated `RotateAround` pose about the inferred shear-pin axis to test visual clearance, but that compensation is explicitly not a production pivot.

Conclusion: **visual compensated pose only; not production-animation-ready**. The clamp geometry can clear/pose visually, but source or downstream rig preparation must encode an actual shear-pin pivot and a two-pivot hydraulic linkage before animation.

### Cryo canopy

The hero canopy sheet/frame nodes share the same hinge pivot with zero measured pre-pose pivot spread across seven synchronous canopy nodes. A further temporary 28° X-axis pose produced coherent canopy motion when those nodes are driven together. The lift barrel/rod nodes are separate staged transforms and do not kinematically follow the farther-open pose; this is visible in the validation context as detached/static strut relationships.

Conclusion: **canopy pivot-ready only when sheet/frame nodes are driven synchronously; lift struts are not kinematically linked**. The hinge placement itself is plausible. The strut system needs a future two-point constraint/rig or source regrouping if it must remain attached through the full stroke.

### Data-core rack

The cartridge group translated `+0.120 m` along the rack extraction axis and the lock plate followed by the same vector, confirming that simple extraction grouping works. The service-lock plunger has a plausible mesh-end sliding pivot (`outside distance 0`) and accepted a temporary `0.035 m` local-X translation. Its return spring is a sibling fixed mesh and does not compress procedurally.

Conclusion: **simple cartridge extraction and lock-plate following are valid; service-lock sliding pivot is plausible; spring/connector behavior is not yet a constrained mechanism**. The clear rear-connector evidence remains the unstaged hero connector/socket close-ups rather than the removed occluded articulation shot.

## Newly validated hero assets

### `airlock_pressure_door`

Screenshots:

- `build/unity-validation/screenshots/airlock_pressure_door_overview.png`
- `build/unity-validation/screenshots/airlock_pressure_door_door_hardware_closeup.png`
- `build/unity-validation/screenshots/airlock_pressure_door_hinge_line_closeup.png`
- `build/unity-validation/screenshots/airlock_pressure_door_threshold_closeup.png`
- `build/unity-validation/screenshots/airlock_pressure_door_window_seal_closeup.png`

The door imports at `3.200 × 2.800 × 0.417 m`, with 45/45 Unity transforms versus glTF nodes, 37 mesh renderers and 13 unique materials. The window recess, gasket/frame layers, locking wheel, horizontal locking rods, grab rails, hinge barrels, threshold/grate and wall-panel fasteners are readable after the lighting/framing correction. Material assignment is coherent; no missing shader/material or inverted-face symptom is visible.

The pressure door is geometrically valid as a hero asset, but the measured corridor interface above shows that installation requires a deliberate threshold/head/frame adapter rather than direct overlap.

### `eva_service_platform`

Screenshots:

- `build/unity-validation/screenshots/eva_service_platform_overview.png`
- `build/unity-validation/screenshots/eva_service_platform_tether_anchor_closeup.png`
- `build/unity-validation/screenshots/eva_service_platform_pedestal_control_closeup.png`
- `build/unity-validation/screenshots/eva_service_platform_deck_hardware_closeup.png`

The platform imports at `2.401 × 1.072 × 1.237 m`, with 34/34 Unity transforms versus glTF nodes, 27 mesh renderers and 14 unique materials. Safety rails, toe boards, deck grating, tether anchor ring/plate, pedestal control face and status lenses read clearly. The very low deck-hardware view confirms separate bolt/grating/deck layers rather than merged surfaces. No pivot, material, scale or z-fighting defect is evident.

## Grazing-angle z-fighting classification

The final grazing series contains 15 low-angle shots across the three requested layer groups. These are still images, so they cannot prove the absence of temporal flicker in interactive motion. The classification is therefore based on visible moiré, speckling, patchwork coplanar breakup or layer flicker surrogates in the final rendered stills.

| Layer group | Final classification | Visual evidence |
|---|---|---|
| Hull doubler / petal / honeycomb / backing | **Not evident** | bolted doubler/petal layering and nested honeycomb/backing remain spatially separated in the grazing views; no speckled or patchwork coplanar artifact is visible |
| Trim fishplate / gasket / threshold | **Not evident** | fishplate edges, fasteners, gasket/frame shadow lines and threshold slats remain crisp at low angles; no z-fighting pattern is visible |
| Wayfinding screw / washer / text layers | **Not evident** | sign plates, washers, screw heads and raised segmented text remain separate and legible in both moderate and extreme grazing views |

Summary:

- **Confirmed z-fighting:** none.
- **Suspected z-fighting:** none in the final captured evidence.
- **Not evident:** all three requested layer groups.
- Remaining limitation: interactive camera motion or video can still reveal temporal flicker that still frames cannot. Deliberate contact/interpenetrating manufactured overlaps should receive interactive inspection if they become hero camera surfaces.

## Replacement winding/normal diagnostic

The first-pass experimental winding metric has been replaced. The new implementation works in Unity mesh coordinate space, bootstraps the triangle-winding sign from Unity's own cube primitive, computes area-weighted geometric triangle normals from mesh vertex order, and compares them with the imported authored normals per unique mesh definition. It records consistent/mixed/inverted area ratios instead of emitting one opaque batch score.

Final diagnostic totals:

- **582 unique mesh definitions analyzed**
- **582 consistent / 0 mixed / 0 inverted**
- every asset has positive winding/normal area ratio `1.0000` and negative area ratio `0.0000`
- asset-level area-weighted mean dot ranges from `0.9987` to `1.0000`
- lowest individual mesh mean dot is still high: `0.9756` on `nc_insulation_tab_0`
- all mesh vertex/normal data was readable in the editor

This is a substantial improvement over the first-pass false-positive-prone metric and is useful as a consistency diagnostic. It is nevertheless **not used as an absolute pass/fail proof of outward orientation**. If a mesh were globally inverted with normals generated from the same inverted winding, winding and authored normals could agree with each other while both faced inward. The radial-normal ratio is also not meaningful for open plates, interior liners, nested assemblies and non-closed hard-surface parts. The diagnostic therefore remains informational; the final visual renders are still important evidence that no broad missing/culled exterior surface or inverted-normal lighting symptom appeared.

## Tiling and prior hero assets

The existing corridor and docking tiling conclusions from validation 001 remain supported. Production corridor modules maintain frame/grate/window cadence at the intended pitch, docking tunnel hoops maintain continuous cadence, and sparse trim collars read as selected bolted joints rather than accidental duplication. Exterior iso views now show the tiled assets without validation end walls blocking the camera.

The re-rendered hero close-ups continue to show readable corridor windows, trim service connectors, tunnel liner hoops, docking clamp hardware, hull doubler/copper/honeycomb construction, correctly oriented wayfinding text, curved sign layers, cryo hinge/seal hardware, data-core connector/lock/bearing mechanisms and recovery-drone manipulator/hydraulic detail. No new material-index, axis, scale or inverted-face defect was found.

## Captured-log limitation

`build/unity-validation/reports/validation-captured-editor-log.txt` remains empty because no in-runner warnings/errors were emitted. As in validation 001, the authoritative logs are:

- full log: `build/unity-validation/logs/unity-editor.log`
- extracted relevant lines: `build/unity-validation/reports/unity-editor-log-excerpts.txt`

The extracted log contains the licensing/package/project/import lines and no GLB import failure.

## Source-versus-Unity-layer recommendations

No immediate `.sculta` correction is justified by this pass.

Handle next in design/modeling or downstream rig/scene work:

1. Design a production door/corridor threshold-head-frame adapter or revise the interface deliberately; do not simply translate the door.
2. Design a dedicated circular-to-rectangular tunnel/corridor transition adapter.
3. Prepare production articulation rigs or source hierarchies for drone pincer tips/knuckles, docking clamp jaws/hydraulics, cryo lift struts and data-core spring/connector motion.
4. Perform collision/traversability validation separately; this pass did not test collisions or player movement.
5. Perform interactive or video-based grazing-angle inspection if the deliberate overlap areas become hero camera surfaces.
6. Investigate the small rotated-instance cryo bounds delta only if precise rotated-part bounding boxes matter downstream.
7. Replace preview materials with production Unity materials, wear/decals and lighting in a later visual-production phase.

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
