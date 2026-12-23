# Unity validation 008 — reference-02 cockpit crew, tunnel service depth, and downstream bay

- Date: 2026-12-23
- Validation command: `tools/unity-validation/run_validation.sh`
- Final full-validation machine-report timestamp: `2026-12-23T14:37:45Z`
- Machine report: `build/unity-validation/reports/validation-report.json`
- Screenshot directory: `build/unity-validation/screenshots/`
- Repeatable same-angle command: `tools/unity-validation/run_reference02_same_angle.sh`
- Final same-angle render: `build/unity-validation/screenshots/reference02_same_angle.png`
- Final same-angle file size after the last render: `1,033,265 bytes`, `1600 × 900`

## Scope and current result

This eighth rendered Unity validation pass integrates the second-phase reference-02 assets documented in `production/asset-review-027.md`:

1. `pilot_station_crew` — seat, harness, faceted pressure-suit arms and segmented armored gloves for the cockpit foreground;
2. `cockpit_console_canopy` — revised/densified console, controls, screen geometry, canopy seals and validation-only HUD/screen symbology;
3. `docking_tunnel_service_dressing` — sparse manufactured tunnel interior dressing with walkway, process pipes, cable tray, duct, work lights and patch/inspection hardware;
4. `docking_gate_downstream_bay` — shallow illuminated service volume behind the far-end transfer gate.

The final full validation run imported **33 GLBs**, built **42 validation scenes**, rendered **177 PNG screenshots**, wrote **57 numerical measurements** and recorded **15 articulation/pivot results**. All scenes completed with status `ok` and Unity exited with status `0`.

Compared with validation 007, the asset count rose from 30 to 33, the scene count from 39 to 42, and the screenshot count from 162 to 177. The three new scenes are the hero scenes for the three new masters. The fifteen new screenshots are their overviews plus twelve targeted close-ups.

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
- `docking_tunnel_service_dressing`
- `docking_gate_downstream_bay`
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
- `pilot_station_crew`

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

All 33 assets report successful copy, SHA-256 match and editor import. Totals across the batch are zero missing material slots, zero missing/error shaders, zero missing scripts, zero material-slot-count mismatches and zero axis-size warnings. Exact world-space mesh vertex bounds match source GLB dimensions within floating-point precision for the reviewed assets.

## Import health for second-phase assets

| Asset | Unity/glTF-axis measured size X × Y × Z | Unity transforms | Mesh renderers | Unique meshes | Unique materials | Winding diagnostic consistent/mixed/inverted | Import health |
|---|---|---:|---:|---:|---:|---|---|
| `pilot_station_crew` | `1.233 × 1.009 × 0.792 m` | 225 | 167 | 57 | 31 | `57/0/0` | pass |
| `cockpit_console_canopy` | `1.512 × 1.751 × 1.878 m` | 500 | 399 | 162 | 77 | `162/0/0` | pass |
| `docking_tunnel_service_dressing` | `4.462 × 4.477 × 0.875 m` | 143 | 114 | 50 | 35 | `50/0/0` | pass |
| `docking_gate_downstream_bay` | `1.435 × 2.177 × 2.718 m` | 233 | 207 | 49 | 32 | `49/0/0` | pass |

For all four: copied byte counts match, SHA-256 hashes match, editor import succeeds, material slots exist, shaders resolve through `Shader Graphs/glTF-pbrMetallicRoughness`, no scripts are missing, no duplicate material names were found in source GLB inspection, and all unique meshes are classified as winding-consistent by the diagnostic. Transform counts match glTF node counts exactly, so the manufacturing hierarchy survives into Unity.

## Hero-scene evidence

Final screenshots personally inspected include:

- `build/unity-validation/screenshots/pilot_station_crew_overview.png`
- `build/unity-validation/screenshots/pilot_station_crew_glove_contact_closeup.png`
- `build/unity-validation/screenshots/pilot_station_crew_forearm_armor_closeup.png`
- `build/unity-validation/screenshots/pilot_station_crew_seat_harness_closeup.png`
- `build/unity-validation/screenshots/cockpit_console_canopy_console_macro.png`
- `build/unity-validation/screenshots/cockpit_console_canopy_controls_closeup.png`
- `build/unity-validation/screenshots/cockpit_console_canopy_hud_combiner_closeup.png`
- `build/unity-validation/screenshots/cockpit_console_canopy_canopy_seal_frame_macro.png`
- `build/unity-validation/screenshots/docking_tunnel_service_dressing_overview.png`
- `build/unity-validation/screenshots/docking_tunnel_service_dressing_walkway_closeup.png`
- `build/unity-validation/screenshots/docking_tunnel_service_dressing_process_pipe_closeup.png`
- `build/unity-validation/screenshots/docking_tunnel_service_dressing_cable_tray_closeup.png`
- `build/unity-validation/screenshots/docking_tunnel_service_dressing_service_duct_closeup.png`
- `build/unity-validation/screenshots/docking_tunnel_service_dressing_work_light_closeup.png`
- `build/unity-validation/screenshots/docking_tunnel_service_dressing_patch_inspection_closeup.png`
- `build/unity-validation/screenshots/docking_gate_downstream_bay_overview.png`
- `build/unity-validation/screenshots/docking_gate_downstream_bay_receding_frame_closeup.png`
- `build/unity-validation/screenshots/docking_gate_downstream_bay_downbay_services_closeup.png`
- `build/unity-validation/screenshots/docking_gate_downstream_bay_far_hatch_closeup.png`

Final keyword-match counts:

| Shot | Matches |
|---|---:|
| pilot glove construction closeup | 7 |
| pilot forearm armor closeup | 9 |
| pilot seat/harness closeup | 7 |
| cockpit console macro | 41 |
| cockpit controls closeup | 20 |
| cockpit HUD combiner closeup | 19 |
| cockpit underside service connector closeup | 8 |
| tunnel walkway closeup | 17 |
| tunnel process-pipe closeup | 9 |
| tunnel cable-tray closeup | 8 |
| tunnel service-duct closeup | 10 |
| tunnel work-light closeup | 4 |
| tunnel patch/inspection closeup | 5 |
| downstream receding-frame closeup | 22 |
| downstream services closeup | 18 |
| downstream far-hatch closeup | 7 |

Visual verdicts after inspection:

- **Pilot station:** the rear/dorsal glove closeup now clearly separates the four curled finger tubes, dark joint shells, ivory finger scales, palm shell and blue wrist pressure rings. The forearm closeup resolves faceted suit sweeps, overlapping armor sleeves, fabric-fold rings, elbow pad and orange identity bands. The seat closeup resolves cushion thickness, harness straps, adjusters, buckle and headrest construction. The glove remains chunky and hard-surface rather than anatomically final, but it is no longer a mitten or vague foreground blob.
- **Cockpit:** the console macro resolves physical buttons, toggles, indicators, bezel layers, labels, fasteners, central screen reticle/text and control-column context. The HUD closeup resolves a real thick combiner pane, side rails, hinge blocks, fasteners, projector body and validation-only emissive reticle geometry. The canopy seal/frame macro confirms angular frame thickness, cast corner joints and fasteners. Canopy glass/HUD materials are still validation representations, not final shaders.
- **Tunnel dressing:** the host-context overview shows the dressing mounted inside a real `docking_tunnel_midsection` rather than floating alone. Walkway, pipe, tray, duct and work-light closeups resolve manufactured attachment details. Some service-dressing macro angles remain tight or partially occluded by the host liner because they intentionally validate attachment context; this is acceptable for construction validation but not cinematic presentation.
- **Downstream bay:** the receding-frame and services closeups resolve repeated rectangular hoops, floor rails/grates, wall panel seams, colored pipe/cable separation, clamps, machine/accumulator forms and practical-light geometry. The far-hatch closeup resolves hatch layering, window, hinge/wheel hardware and validation-only edge glow. In isolation the bay reads as a compact cage-like service corridor; in the same-angle composition only its receding illuminated interior is meant to be visible through the gate.

A disposable contact sheet of the fifteen new-asset shots is retained at `build/unity-validation/reports/reference02_phase2_new_assets_contact_sheet.jpg`; the individual PNGs remain the primary evidence.

## Reference-02 same-angle integration

`tools/unity-validation/Editor/ReferenceTwoSameAngleShot.cs` now composes the second-phase geometry as follows:

- `pilot_station_crew` is instantiated in the cockpit coordinate frame at `(0, 0.190, -0.060)` so the gloves align with the raised control grips while the seat/harness remains physically present behind the camera;
- `docking_tunnel_service_dressing` is sparsely instanced on tunnel modules `1`, `4`, `8` and `12` rather than every tile, reducing the overly regular repeated-toy look;
- `docking_gate_downstream_bay` is placed behind the far-end gate at `(0, 1.30, 21.26)` and yawed 180 degrees so it continues away from the camera through the open throat;
- three floating cargo canisters and the local ghost-ring fragment establish layered exterior scale cues at frame left;
- the production mouth collar, GF-731 hull service wall and far-end gate from validation 007 remain in use;
- a large sphere remains a simple validation-only planet-limb approximation outside the left canopy.

The required main output is still the single wide seated image:

- `build/unity-validation/screenshots/reference02_same_angle.png`

Additional diagnostic variants are also written, but they are not deliverable substitutes:

- `reference02_test_close_former_main.png`
- `reference02_test_high_eye.png`
- `reference02_test_high_forward.png`
- `reference02_test_back_wide.png`

The final main render was personally inspected after the last full validation and final re-render. It now shows both armored gloves/forearms gripping the control columns in the lower foreground, a denser console/screen layer, a less regular tunnel interior, warm downstream depth beyond the gate, the detailed mouth collar, the readable `GF-731` hull wall and layered exterior debris/ring cues. The cockpit-foreground and tunnel-depth stopping criteria are both visibly addressed.

## Projection/contact diagnostics

The same-angle harness now logs projected bounds before rendering. Final relevant entries:

- glareshield viewport-Y interval: approximately `[0.3632,0.4458]`;
- left control-grip world vertical interval: `0.9367..1.0633 m`, viewport-Y `[0.2066,0.3837]`;
- matched glove-part world vertical interval: `0.946..1.0535 m`, viewport-Y approximately `[0.1869,0.3628]`;
- nearest glove-part depth is in front of the glareshield, as expected for foreground contact.

Because the glove diagnostic intentionally matches several symmetric glove keywords, its horizontal bounds are not a useful one-hand measurement. The important result is vertical/depth overlap: the tightened gloves occupy the same vertical band as the raised grips and visibly wrap them in the final render rather than floating below the console.

## Validation-only lighting/material tuning

The second-phase composition uses non-authoritative tuning to make the geometry legible and less chrome-like:

- mostly warm orange tunnel practicals, with every third pair biased cool blue;
- subdued cool ambient/fill and a warm exterior sun key;
- validation-only right-hull soft key to expose the physical wall seams and lettering;
- warm downstream-bay point lights and a small cold hatch spill;
- console amber practicals and weak green screen spill;
- tunnel material scan/tuning: **128 shared materials scanned, 108 tuned** in the composition only. Non-light tunnel materials have metallic capped at `0.10`, smoothness capped at `0.14`, and most neutral base colors multiplied by approximately `(0.42,0.46,0.50)` to reduce chrome brightness.

These changes are scene validation presentation only. They are not baked back into the `.sculta` masters and are not final cinematic materials. The central screen reticle/text and HUD reticle are likewise geometric/emissive validation placeholders, not final HUD shaders. No bitmap texture, decal projection or reference-image texture cheat is used.

## Iteration record

This pass required multiple geometry and composition corrections:

- initial glove placement sat below the raised grips; the control-column grips/ribs and crew placement were revised together;
- the pilot crew was raised in two stages and the finger centerlines were tightened around the 54 mm grips;
- the first forward-facing glove hero view exposed the crude palm pad too strongly, so the validation camera was corrected to a rear/dorsal construction view that actually shows the finger segmentation;
- tunnel dressing was first validated as an isolated ring sector, then re-staged inside a host tunnel midsection so attachment context was explicit;
- service-dressing detail keywords were narrowed after broad fallback framing;
- the right hull wall was moved outward and a third smaller deep cargo canister was added to improve exterior layering without losing `GF-731` readability;
- tunnel material tuning was made more aggressive after the interior still read too bright/chrome;
- projection bounds were added specifically to distinguish geometric absence, camera cropping and occlusion rather than guessing.

## Coordinate-conversion notes

The established conversion still applies: glTFast inversion flips glTF/Unity X node positions, Sculta source Z-up becomes Unity `+Y`, and Sculta source `-Y` front becomes Unity `+Z`.

Practical consequences in this pass:

- mouth collar, far gate and downstream bay are yawed 180 degrees toward/away from the seated camera as appropriate;
- pilot crew and cockpit share the same source coordinate frame, so only a small Unity offset is needed for final contact placement;
- tunnel dressing inherits the same module pitch as the host midsections: exactly `0.98 m` center spacing in the scene;
- the downstream bay overlaps the far-gate rear by a few centimeters as bedding/continuation rather than hovering behind a black cap.

## Articulation status

No new kinematic behavior is claimed. The 15 existing articulation records remain the earlier drone/docking pivot-chain results. The seat, harness, gloves, control columns, service duct, inspection cover, downstream hatch and valve hardware are static pivot-ready hierarchies only. No hand rig, finger articulation, control-column travel, hatch opening, valve rotation, cloth behavior or cable dynamics is encoded.

## Remaining validation gaps

- This is editor-rendered visual/import/hierarchy validation, not collision, pilot ergonomics, control kinematics, docking mechanics, physics or gameplay validation.
- The glove/hands are successful foreground hard-surface validation geometry but remain schematic: chunky proportions, rigid segmentation, no deformation and no final character material treatment.
- The pilot body is incomplete beyond the arms/seat implication; there is no torso/helmet/leg geometry because the composition does not currently require it.
- The HUD and central screen symbology are simple emissive geometry, not final shaders, fonts, projected UI or glass interaction.
- Canopy glass and HUD glass are hidden in the same-angle composition to avoid validation-material artifacts; reflections, scratches and correct transparent layering remain downstream.
- Tunnel service dressing still repeats on selected modules. It is less regular than before, but more one-off damage/variation would be needed for final cinematic dressing.
- Some service-dressing closeups remain partially occluded by the host liner; they validate attachment context rather than offering ideal beauty framing.
- The downstream bay is deliberately shallow and validation-lit; final depth should be longer, more occluded and atmospherically integrated.
- Materials remain validation-grade: no final grime, rust, soot, edge wear, decals, roughness variation, volumetrics or cinematic color grade.
- The planet limb is a simple sphere approximation and the exterior debris field remains sparse.
- The GF-731 wall is still a service-wall slice rather than a curved fuselage shell.
- Intentional intersection and minor lint warnings are documented in `production/asset-review-027.md`; strict watertight/manifold validation remains clean.
