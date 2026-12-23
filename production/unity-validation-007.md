# Unity validation 007 — reference-02 production mouth, hull wall, and far-gate integration

- Date: 2026-12-23
- Validation command: `tools/unity-validation/run_validation.sh`
- Final machine-report timestamp: `2026-12-23T12:25:54Z`
- Machine report: `build/unity-validation/reports/validation-report.json`
- Screenshot directory: `build/unity-validation/screenshots/`
- Repeatable same-angle command: `tools/unity-validation/run_reference02_same_angle.sh`
- Final same-angle render: `build/unity-validation/screenshots/reference02_same_angle.png`

## Scope and current result

This seventh rendered Unity validation pass integrates the three reference-02 production masters documented in `production/asset-review-026.md`:

1. `docking_mouth_armor_collar` — segmented pressure-vessel mouth armor, service hardware, physical strip lights and constructed missing-panel damage;
2. `gf731_hull_service_wall` — large manufactured right-side GF-731 hull/service wall with paneling, vents, pipes, recessed maintenance cavity and raised identity graphics;
3. `docking_tunnel_far_end_gate` — circular tunnel interface plus deep rectangular far-end transfer throat/gate.

The final full validation run imported **30 GLBs**, built **39 validation scenes**, rendered **162 PNG screenshots**, wrote **57 numerical measurements** and recorded **15 articulation/pivot results**. All scenes completed with status `ok` and Unity exited with status `0`.

Compared with validation 006, the asset count rose from 27 to 30, the scene count from 36 to 39, and the screenshot count from 151 to 162. The three new scenes are exactly the three new hero scenes. The eleven new screenshots are three overviews plus eight targeted close-up/detail shots.

Validated asset set:

- `unity_calibration_assembly`
- `tiling_validation_assembly`
- `airlock_corridor_module`
- `airlock_corridor_plain_variant`
- `airlock_corridor_damaged_variant`
- `airlock_corridor_connection_trim`
- `airlock_door_corridor_adapter`
- `tunnel_corridor_transition_adapter`
- `airlock_pressure_door`
- `eva_service_platform`
- `docking_tunnel_midsection`
- `docking_tunnel_ring`
- `docking_mouth_armor_collar`
- `docking_tunnel_far_end_gate`
- `gf731_hull_service_wall`
- `hull_breach_fragment_kit`
- `hull_breach_noncircular_variant`
- `hull_breach_tear_presets`
- `gf731_wayfinding_kit`
- `gf731_curved_wayfinding_variant`
- `cryo_pod`
- `data_core_rack`
- `data_core_lock_variants`
- `recovery_drone`
- `eva_tether_winch`
- `cargo_canister`
- `drone_workbench_kit`
- `ghost_ring_exterior_segment`
- `cockpit_console_canopy`
- `cockpit_canopy_service_kit`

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

All 30 assets report successful copy, SHA-256 match and editor import. There are zero missing material slots, zero missing/error shaders, zero missing scripts, zero material-slot-count mismatches and zero axis-size warnings. Exact world-space mesh vertex bounds match the source GLB dimensions within floating-point precision for the three new assets.

## Import health for new assets

| Asset | Unity/glTF-axis measured size X × Y × Z | Unity transforms | Mesh renderers | Unique meshes | Unique materials | Winding diagnostic consistent/mixed/inverted | Import health |
|---|---|---:|---:|---:|---:|---|---|
| `docking_mouth_armor_collar` | `6.476 × 6.414 × 1.136 m` | 281 | 253 | 49 | 47 | `49/0/0` | pass |
| `docking_tunnel_far_end_gate` | `5.160 × 5.160 × 1.425 m` | 139 | 119 | 46 | 31 | `46/0/0` | pass |
| `gf731_hull_service_wall` | `7.360 × 4.560 × 0.752 m` | 221 | 182 | 74 | 49 | `74/0/0` | pass |

For all three: copied byte counts match, SHA-256 hashes match, editor import succeeds, material slots exist, shaders resolve through `Shader Graphs/glTF-pbrMetallicRoughness`, no scripts are missing, no duplicate material names were found in source GLB inspection, and all unique meshes are classified as winding-consistent by the diagnostic.

Hierarchy preservation is exact at the transform-count level: the collar imports 281 Unity transforms for 281 glTF nodes, the gate imports 139 for 139, and the wall imports 221 for 221. The multi-level manufacturing groups (`damage`, `lighting`, `services`, `identity_band`, `throat`, and so on) therefore survive into Unity instead of being flattened away.

## Hero-scene evidence

Final screenshots personally inspected:

- `build/unity-validation/screenshots/docking_mouth_armor_collar_overview.png`
- `build/unity-validation/screenshots/docking_mouth_armor_collar_armor_panel_closeup.png`
- `build/unity-validation/screenshots/docking_mouth_armor_collar_damage_cavity_closeup.png`
- `build/unity-validation/screenshots/docking_mouth_armor_collar_service_port_closeup.png`
- `build/unity-validation/screenshots/gf731_hull_service_wall_overview.png`
- `build/unity-validation/screenshots/gf731_hull_service_wall_identity_band_closeup.png`
- `build/unity-validation/screenshots/gf731_hull_service_wall_service_cavity_closeup.png`
- `build/unity-validation/screenshots/gf731_hull_service_wall_vent_pipe_closeup.png`
- `build/unity-validation/screenshots/docking_tunnel_far_end_gate_overview.png`
- `build/unity-validation/screenshots/docking_tunnel_far_end_gate_throat_depth_closeup.png`
- `build/unity-validation/screenshots/docking_tunnel_far_end_gate_machinery_pipe_closeup.png`

Final keyword-match counts:

| Shot | Matches |
|---|---:|
| mouth armor panel closeup | 4 |
| mouth damage cavity closeup | 5 |
| mouth service-port closeup | 2 |
| wall identity-band closeup | 2 |
| wall service-cavity closeup | 41 |
| wall vent/pipe closeup | 2 |
| far-gate throat-depth closeup | 14 |
| far-gate machinery/pipe closeup | 3 |

Visual verdicts after inspection:

- **Mouth collar:** the overview reads as a thick layered circular assembly rather than a torus. The final armor closeup resolves ochre and ivory segmented panel sheets, black radial bedding/seams, raised center ribs, paired hex fasteners, an inner strip-light lens and the continuous rim layers. The damage closeup resolves the missing-panel sector, exposed hoops/ribs, empty studs, peeled armor edges, torn insulation layers, a thick hanging tongue and separate cable/pipe tails. The service-port closeup resolves a bolted box/cover assembly seated into the collar face.
- **GF-731 wall:** the overview reads as a manufactured hull-service plane. The identity closeup resolves raised `GF-731` block lettering and the warning triangle against the segmented ochre band. The service-cavity closeup resolves the recessed bay, inverter/accumulator/connector hardware, pipe connections, status lenses and the thick open hinged cover. The vent closeup resolves frame depth and repeated angled louvers.
- **Far-end gate:** the overview reads as a circular tunnel interface containing a constructed rectangular throat. The throat closeup resolves posts, lintel/sill, inner liners, corner braces, frame bolts, rear-frame depth, guide rails and warm service lights. The machinery closeup resolves the upper machine housing, right valve body/cap, pipe routing and adjacent ring/frame context.

A contact sheet of the eleven new-asset screenshots is retained as a disposable review aid at `build/unity-validation/reports/reference02_new_assets_contact_sheet.jpg`; the individual PNGs remain the primary evidence.

## Reference-02 same-angle integration

`tools/unity-validation/Editor/ReferenceTwoSameAngleShot.cs` now uses production geometry in place of the largest primitive placeholders:

- the former 32 primitive ochre docking-mouth cladding cubes are replaced by `docking_mouth_armor_collar` at `(0, 1.30, 5.55)`, yawed 180 degrees so its source `-Y` exposed face points back toward the seated camera;
- the primitive flat GF-731 hull plane, band, seams and primitive stencil text are replaced by `gf731_hull_service_wall` at `(3.15, 2.10, 6.70)`, yawed -108 degrees so its detailed face turns inward toward the cockpit/tunnel;
- the primitive black far-end cap and colored slit boxes are replaced by `docking_tunnel_far_end_gate` at `(0, 1.30, 21.04)`, yawed 180 degrees toward the camera;
- `tools/unity-validation/create_project.sh` now copies all three GLBs and writes them into the validation asset manifest;
- `tools/unity-validation/run_reference02_same_angle.sh` is now a repeatable local harness for rebuilding the disposable project and rendering the seated reference composition.

The main same-angle camera is `(0, 1.160, -0.700)` looking at `(0, 1.130, 7.4)` with FOV `66`. A second diagnostic variant remains, but the required output is the main 1600×900 PNG.

Final output personally inspected:

- `build/unity-validation/screenshots/reference02_same_angle.png`
- `build/unity-validation/screenshots/reference02_test_lower_same_exterior.png`

The final main render now shows the seated cockpit/canopy frame, central tiled tunnel, detailed production mouth collar, manufactured GF-731 wall with legible `GF-731`, floating cargo/ring exterior cues, and a constructed far-end gate. The structural gap versus `references/02-Docking-Approach.png` is visibly smaller than in validation 006: the mouth is no longer simple yellow blocks, the right wall is no longer blank, and the tunnel no longer ends in a featureless cap.

## Iteration record

This pass required repeated render-inspect-correct cycles rather than a single technically successful render:

- the mouth collar was oriented after applying the established source `-Y` to Unity `+Z` conversion and placed slightly ahead of the modular docking ring;
- collar density was increased around the armor perimeter with additional fasteners, rim seams, service ports and damaged-sector hardware;
- the camera was lowered incrementally to reduce lower-console dominance while preserving the seated reference framing;
- the hull wall was moved closer/larger and rotated inward after the first integration read as a distant narrow panel;
- a low-intensity warm validation-only directional key was added because the wall's detailed inward face was otherwise edge-on to the exterior sun;
- the physical `GF-731` lettering was moved along the wall multiple times and finally verified as complete, unmirrored and uncropped in the render;
- the far gate was thickened/rerouted to remove early thin-wall and clearance problems, then rear throat lights were enlarged so the distant opening retains depth cues;
- hero close-up keyword sets were narrowed or re-targeted after contact-sheet inspection showed broad fallback framing; the final armor macro uses one complete armor sector at a common angular position, while the vent, identity, service-port and machinery macros use tighter local targets.

No random clutter was added to the tunnel. The far-end work is manufactured structure tied to the tunnel interface and service routing.

## Coordinate-conversion notes

The same conversion rule remains essential: glTFast inversion flips glTF/Unity X node positions, Sculta source Z-up becomes Unity `+Y`, and Sculta source `-Y` front becomes Unity `+Z`.

This had three practical consequences:

1. the mouth collar and far gate must be yawed 180 degrees in the seated scene;
2. the wall needs a large negative yaw rather than the small primitive-plane angle used in the first placeholder composition;
3. source-side text placement cannot be judged by X sign intuition because conversion inverts node X positions; final confirmation must be visual.

The final same-angle render confirms the `GF-731` string is not mirrored and is fully visible.

## Articulation status

No new kinematic behavior is claimed. The 15 existing articulation records remain the drone/docking pivot-chain results from earlier validation. The open GF-731 service cover, mouth damage parts, gate machinery and strip-light assemblies are static pivot-ready hierarchies only. No hinge travel, gate opening, clamp actuation, cable dynamics or cloth/insulation simulation is encoded.

## Remaining validation gaps

- This is editor-rendered visual/import/hierarchy validation, not collision, pilot clearance, docking mechanics, physics or gameplay validation.
- The reference-02 composition still uses validation materials. Grime, soot, rust, paint wear, decals, roughness variation, atmospheric depth and final cinematic color grading remain downstream.
- The tunnel interior reads brighter/more chrome-like than the reference because the current simple materials and validation lighting are not final; this is a material/lighting gap rather than missing structure.
- The warm hull key is validation-only and slightly idealized; final lighting should derive from scene fixtures/sun instead of a composition helper.
- The canopy horizontal frame still occludes part of the upper mouth/damage sector. The camera has been adjusted within the same-angle constraint, but exact reference framing may require cockpit-frame or camera refinement later.
- The far gate's central opening remains very dark because no illuminated downstream room or deep interior set exists yet.
- The hanging insulation tongue and cables are rigid modeled silhouettes; cloth/foil and flexible cable behavior remain unvalidated.
- The hull wall is a service slice, not a curved fuselage shell. It is appropriate for this shot but not yet a complete GF-731 exterior.
- Sculta lint warnings for intentional intersections and a small number of thin/high-aspect sheet or service-line parts are documented in `production/asset-review-026.md`; strict watertight/manifold validation remains clean.
