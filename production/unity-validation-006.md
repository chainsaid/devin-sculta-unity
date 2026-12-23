# Unity validation 006 — reference-02 cockpit/canopy hero asset evidence pass

- Date: 2026-12-23
- Validation command: `tools/unity-validation/run_validation.sh`
- Final machine-report timestamp: `2026-12-23T08:06:45Z`
- Machine report: `build/unity-validation/reports/validation-report.json`
- Screenshot directory: `build/unity-validation/screenshots/`

## Scope and current result

This sixth rendered Unity validation pass integrates the two new static reference-02 assets documented in `production/asset-review-025.md`:

1. `cockpit_console_canopy` — seated cockpit console, dual control columns, HUD hardware and angular canopy/glazing master;
2. `cockpit_canopy_service_kit` — open hard-case canopy-seal service kit.

The final run imported **27 GLBs**, built **36 validation scenes**, rendered **151 PNG screenshots**, wrote **57 numerical measurements** and recorded **15 articulation/pivot results**. All scenes completed with status `ok` and Unity exited with status `0`.

Compared with validation 005, the asset count rose from 25 to 27, the scene count from 34 to 36, and the screenshot count from 139 to 151. The scene increase is exactly the two new hero scenes. The 12 new screenshots are two asset overviews plus ten targeted close-up/detail shots, all listed below.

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

All 27 assets report successful copy, SHA-256 match and editor import. There are zero missing material slots, zero missing/error shaders, zero missing scripts, zero material-slot-count mismatches and zero axis-size warnings. Exact world-space mesh vertex bounds match the source GLB dimensions within floating-point precision for the two new assets.

## Scaffold integration and coordinate-conversion notes

The first integration attempt exposed the same kind of scaffold completeness error seen in the previous round: `tools/unity-validation/create_project.sh` did not yet copy the two new GLBs, so the generated cockpit hero scenes reported dictionary-key errors. The asset list was corrected and the project was refreshed. The final run has no scene errors.

The pass again uses the established conversion rule recorded in the machine report: glTFast inversion flips glTF/Unity X node positions, Sculta source Z-up becomes Unity `+Y`, and Sculta source `-Y` front becomes Unity `+Z`. This mattered for the cockpit: pilot-side cameras generally use negative Unity `Z`, while exterior front/canopy-fastener cameras use positive Unity `Z`.

No cockpit articulation scene was added. The control columns, rotary controls, HUD combiner and case lid/latches are static pivot-ready hierarchy pieces only; encoding control laws or kinematic constraints was explicitly out of scope.

## Import health for new assets

| Asset | Unity/glTF-axis measured size X × Y × Z | Unity transforms | Mesh renderers | Unique meshes | Unique materials | Winding diagnostic consistent/mixed/inverted | Import health |
|---|---|---:|---:|---:|---:|---|---|
| `cockpit_console_canopy` | `1.512 × 1.751 × 1.560 m` | 430 | 338 | 132 | 71 | `132/0/0` | pass |
| `cockpit_canopy_service_kit` | `0.540 × 0.250 × 0.441 m` | 108 | 87 | 50 | 26 | `50/0/0` | pass |

For both assets: copied byte counts match, SHA-256 hashes match, editor import succeeds, material slots exist, shaders resolve through `Shader Graphs/glTF-pbrMetallicRoughness`, no scripts are missing, no duplicate material names were found in source GLB inspection, and all unique meshes are classified as winding-consistent by the diagnostic.

Hierarchy preservation is also exact at the transform-count level: the cockpit imports 430 Unity transforms for 430 glTF nodes, and the service kit imports 108 for 108. The cockpit report records 267 positioned child nodes and 92 empty group nodes; the service kit records 61 positioned child nodes and 21 empty group nodes. This is useful evidence that the pivot/group structure was not flattened away.

## Cockpit console/canopy evidence

Final screenshots personally inspected:

- `build/unity-validation/screenshots/cockpit_console_canopy_overview.png`
- `build/unity-validation/screenshots/cockpit_console_canopy_console_macro.png`
- `build/unity-validation/screenshots/cockpit_console_canopy_canopy_seal_frame_macro.png`
- `build/unity-validation/screenshots/cockpit_console_canopy_controls_closeup.png`
- `build/unity-validation/screenshots/cockpit_console_canopy_hud_combiner_closeup.png`
- `build/unity-validation/screenshots/cockpit_console_canopy_service_connector_closeup.png`

Final keyword-match counts: console macro `41`, canopy seal/frame macro `2`, controls closeup `20`, HUD combiner closeup `9`, service connector closeup `8`. The canopy count is intentionally narrow: the macro targets one cast corner joint and one fastener so the joint/seal/glass-edge relationship fills the frame instead of becoming another overview.

Final visual verdict: the cockpit reads as a physical seated-cockpit module rather than a flat instrument texture. The overview establishes the angular canopy volume, transparent blue glazing, thick dark frame, tub sidewalls and floor/tunnel mass. The console macro resolves layered panel plates, the blank central display, screw fasteners, guarded toggles, square buttons, indicator lamps, blank label strips, side-console hardware and the upper glareshield/HUD context. The canopy macro resolves frame thickness, a cast corner joint, a bright exterior fastener, the glass edge and the narrow rubber seal line. The controls closeup resolves both column bases/boots/shafts, ribbed hand grips, triggers/hat hardware and nearby side consoles. The HUD closeup resolves the transparent combiner plate, metal rails/hinge/supports and physical projector housing/lens without any projected-symbol shortcut. The service-connector closeup resolves the corrected horizontal underside access panel, screws, cable tails, connector block and pipe/clamp context.

Transparent material check: canopy and combiner glass do render as tinted transparent/transmissive materials in URP, not as opaque black planes. The canopy remains intentionally dark/blue in the validation lighting, but interior console elements are visible through it in both overview and interior shots. Final glass coatings, reflections and scratch/fog variation remain downstream material work.

Composition and asset iteration: the first console and control cameras used a higher pilot-side angle and put the lower canopy crossbeam across the densest control rows. Their directions were lowered, keeping the frame as context without hiding the buttons. The first canopy macro targeted too much frame and became a wide overview; the final target is only the lower front corner joint/fastener. The first service-routing camera dropped below the validation floor and was mostly occluded; it was replaced by the narrower service-connector/access-panel shot.

Two real asset corrections also came from this inspection: the underside access panel was rebuilt as a true thin horizontal/sloped underside plate rather than a vertical hanging rectangle, and the canopy front fasteners were moved onto the actual exterior/front faces of the corner joints. The final images verify both corrections.

## Cockpit canopy service-kit evidence

Final screenshots personally inspected:

- `build/unity-validation/screenshots/cockpit_canopy_service_kit_overview.png`
- `build/unity-validation/screenshots/cockpit_canopy_service_kit_spare_seal_tool_closeup.png`
- `build/unity-validation/screenshots/cockpit_canopy_service_kit_fastener_tray_closeup.png`
- `build/unity-validation/screenshots/cockpit_canopy_service_kit_lid_placard_closeup.png`
- `build/unity-validation/screenshots/cockpit_canopy_service_kit_case_hardware_closeup.png`
- `build/unity-validation/screenshots/cockpit_canopy_service_kit_hinge_hardware_closeup.png`

Final keyword-match counts: spare seal/tool `8`, fastener tray `23`, lid placard `4`, case hardware `4`, hinge hardware `3`.

Final visual verdict: the service kit reads as an organized maintenance case rather than random clutter. The overview establishes the open lid, hard tray, foam organizer, front handle/latches and identity plate. The spare-seal closeup resolves a readable flat spiral with yellow end caps plus the yellow/black scraper handle and bright blade. The fastener-tray closeup resolves separate bolts, washers, cast corner joints and compartment rails. The lid-placard closeup resolves the physical ivory plate, red key stripe and raised `CANOPY`/`SEAL KIT` text. The case-hardware closeup resolves one latch body/tab/pin and the adjacent handle mount; the hinge closeup resolves alternating dark barrels and bright pin segments on the exposed rear seam.

Composition and asset iteration: the first coil render read as a single thick torus because the turns were too close together. The coil spacing/radius was increased and the final shot reads as a coiled strip. The front `GF-731` text was recentered onto its plate after inspection. The first rear hinge close-up showed mostly blank lid because the hinge line was hidden behind shell geometry; the hinge barrels/pins/caps and lid pivot metadata were moved onto the exposed rear seam and the barrel material contrast was lifted. The final hinge macro clearly resolves the hardware. Latch/hinge keyword sets were narrowed so the shots are true macros rather than repeated overviews.

## Contact-sheet review artifacts

Disposable contact sheets used for final personal inspection remain available under the ignored build tree:

- `build/unity-validation/reports/cockpit_unity_contact_sheet.png`
- `build/unity-validation/reports/service_kit_unity_contact_sheet.png`

They are review aids only; the individual PNGs in `build/unity-validation/screenshots/` are the primary evidence.

## Articulation status

No new kinematic behavior is claimed in this pass. The 15 existing articulation records remain the drone/docking pivot-chain results from validation 003. Cockpit control columns, grips, rotary knobs, HUD combiner, service-kit lid, latches and handle are static pivot-ready hierarchies only. No rotation limits, spring behavior, control-law linkage, canopy opening constraint, latch motion or lid articulation is encoded.

## Composition and lighting iteration record

The final screenshot set required multiple scaffold and asset iterations after personal inspection:

- the first hero-scene run failed because the two new GLBs were not copied into the disposable project; `create_project.sh` now includes them;
- console/controls camera directions were lowered to reduce lower-crossbeam occlusion;
- canopy macro targeting was narrowed from the distributed frame family to one corner joint/fastener;
- the low service-routing shot was replaced because the validation floor occluded it;
- latch/hinge keyword targeting was narrowed for true close-ups;
- the cockpit underside access panel orientation was corrected in the Sculta source;
- cockpit front canopy fasteners were moved to the correct exterior/front joint faces;
- the service-kit coil spacing, identity-text placement, exposed hinge position/pivot and hinge material contrast were corrected in the Sculta source.

These corrections improve both evidence quality and the assets themselves. The final run has zero scene errors, zero import axis warnings and no missing material/shader/script records.

## Remaining validation gaps

- This is editor-rendered visual/import/hierarchy validation, not gameplay collision, ingress/egress clearance, ergonomics, reachability or physics validation.
- The cockpit is a standalone static module, not yet integrated into a GF-731 nose shell or the reference-02 docking approach scene.
- Transparent glass is validated for presence/readability only; final reflections, scratches, oily/dusty wear, fogging, edge coatings and lighting are downstream Unity material work.
- The central display and HUD are intentionally blank physical hardware. No HUD symbology, screen shader, projection volume or gameplay data binding is validated.
- Control columns and case lid/latches are static pivot-ready hierarchies; no control travel, resistance, centering, latch or hinge kinematics are validated.
- Service cables are rigid segments; flexible cable/hose sag and cloth behavior remain unvalidated.
- Sculta preview materials remain identification materials. Final wear, decals, soot, dust, volumetrics and cinematic lighting remain downstream Unity work.
- Interactive/video grazing-angle behavior is not proven by still frames.
