# Unity validation 005 — EVA/cargo/workbench/ring hero asset evidence pass

- Date: 2026-12-23
- Validation command: `tools/unity-validation/run_validation.sh`
- Final machine-report timestamp: `2026-12-23T06:06:40Z`
- Machine report: `build/unity-validation/reports/validation-report.json`
- Screenshot directory: `build/unity-validation/screenshots/`

## Scope and current result

This fifth rendered Unity validation pass integrates the four new static breadth assets documented in `production/asset-review-024.md`:

1. `eva_tether_winch` — hand-scale/deck-mount EVA tether winch;
2. `cargo_canister` — medium and small floating cargo-canister variants;
3. `drone_workbench_kit` — dense static drone-workbench prop kit;
4. `ghost_ring_exterior_segment` — large panelized ring/spine construction segment.

The final run imported **25 GLBs**, built **34 validation scenes**, rendered **139 PNG screenshots**, wrote **57 numerical measurements** and recorded **15 articulation/pivot results**. All scenes completed with status `ok` and Unity exited with status `0`.

Compared with validation 004, the asset count rose from 21 to 25, the scene count from 30 to 34, and the screenshot count from 118 to 139. The scene increase is exactly the four new hero scenes. The 21 new screenshots are four asset overviews plus 17 targeted close-up/detail shots, all listed below.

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

All 25 assets report successful copy, SHA-256 match and editor import. There are zero missing material slots, zero missing/error shaders, zero missing scripts, zero material-slot-count mismatches and zero axis-size warnings. Exact world-space mesh vertex bounds match the source GLB dimensions within floating-point precision for the four new assets.

## Scaffold integration and coordinate-conversion notes

The first integration attempt exposed a scaffold completeness error rather than an asset error: `tools/unity-validation/create_project.sh` did not yet copy the four new GLBs, so the automatically generated hero scenes failed with dictionary-key errors. The asset list was corrected and the project was regenerated.

The successful render pass then confirmed the existing coordinate-conversion rule recorded in the machine report: glTFast inversion flips glTF/Unity X node positions, Sculta source Z-up becomes Unity `+Y`, and Sculta source `-Y` front becomes Unity `+Z`. Several first-pass detail cameras therefore looked at the wrong side of asymmetric hardware. Final camera directions and keyword targets were corrected after personal contact-sheet inspection; no mesh transform was changed merely to satisfy a camera.

## Import health for new assets

| Asset | Unity/glTF-axis measured size X × Y × Z | Unity transforms | Mesh renderers | Unique meshes | Unique materials | Winding diagnostic consistent/mixed/inverted | Import health |
|---|---|---:|---:|---:|---:|---|---|
| `eva_tether_winch` | `0.462 × 0.303 × 0.620 m` | 92 | 72 | 46 | 39 | `46/0/0` | pass |
| `cargo_canister` | `1.201 × 0.408 × 0.403 m` | 144 | 117 | 60 | 30 | `60/0/0` | pass |
| `drone_workbench_kit` | `1.250 × 1.121 × 0.697 m` | 184 | 143 | 77 | 58 | `77/0/0` | pass |
| `ghost_ring_exterior_segment` | `6.715 × 6.622 × 1.300 m` | 170 | 140 | 36 | 32 | `36/0/0` | pass |

For all four assets: copied byte counts match, SHA-256 hashes match, editor import succeeds, material slots exist, shaders resolve, no scripts are missing, no duplicate material names were found in source GLB inspection, and all unique meshes are classified as winding-consistent by the diagnostic.

The cargo transform count is one higher than its GLB node count because that master has two top-level glTF scene roots (medium and small variants); the imported Unity hierarchy adds one shared container transform relative to the raw node count. This is bookkeeping only, not an extra mesh or import fault.

## EVA tether-winch evidence

Final screenshots personally inspected:

- `build/unity-validation/screenshots/eva_tether_winch_overview.png`
- `build/unity-validation/screenshots/eva_tether_winch_spool_ratchet_closeup.png`
- `build/unity-validation/screenshots/eva_tether_winch_crank_cable_guide_closeup.png`
- `build/unity-validation/screenshots/eva_tether_winch_tether_hardware_closeup.png`
- `build/unity-validation/screenshots/eva_tether_winch_control_serial_closeup.png`

Final keyword-match counts: spool/ratchet `5`, crank/guide `6`, tether hardware `5`, control/serial `4`.

Final visual verdict: the winch reads as a compact hard-surface tool rather than a smooth prop block. The overview establishes the mounting plate, yellow frame/carry handle, spool and short tether. The spool/ratchet close-up resolves the cable winding, bearing cap, toothed ratchet wheel, pawl and brake-side hardware. The crank/guide close-up resolves the forged crank, ribbed rotating knob and paired black guide rollers. The tether close-up resolves the rigid outgoing segment, orange marker, swivel and carabiner/gate scale relationship. The control close-up resolves the green/amber/red control hardware and raised `TW-07` plate marking.

Composition iteration: the first spool and crank cameras used the wrong X side after the glTFast conversion. The tether-hardware target was narrowed to the outgoing marker/end swivel/carabiner instead of the distributed cable path, and the control/serial camera was widened slightly so both the control block and serial plate fit without cropping.

## Cargo-canister evidence

Final screenshots personally inspected:

- `build/unity-validation/screenshots/cargo_canister_overview.png`
- `build/unity-validation/screenshots/cargo_canister_medium_latch_stencil_closeup.png`
- `build/unity-validation/screenshots/cargo_canister_medium_hardpoint_closeup.png`
- `build/unity-validation/screenshots/cargo_canister_small_variant_front_closeup.png`
- `build/unity-validation/screenshots/cargo_canister_small_hardpoint_closeup.png`

Final keyword-match counts: medium latch/stencil `6`, medium hardpoint `7`, small front `6`, small hardpoint `2`.

Final visual verdict: the medium and small variants are visually distinct and plausibly grabbable. The overview establishes the size difference, reinforced cages, corner protectors and contrasting yellow/ivory shells. The medium close-up resolves twin latches, panel seams, green status lens and readable raised `GF-731` text. The top hardpoint close-up resolves the ring, ears, pin, plate and bolted contact. The small front shot resolves the central latch, amber status lens and blank manifest plate; the small hardpoint shot resolves the side ring and reinforced mounting plate.

Composition iteration: the first small-hardpoint camera looked from the opposite side because of the X conversion. Its final direction uses the positive-X side and the keyword set is intentionally narrow, so the ring fills the frame rather than the entire canister.

## Drone-workbench evidence

Final screenshots personally inspected:

- `build/unity-validation/screenshots/drone_workbench_kit_overview.png`
- `build/unity-validation/screenshots/drone_workbench_kit_upgrade_module_closeup.png`
- `build/unity-validation/screenshots/drone_workbench_kit_hand_tools_closeup.png`
- `build/unity-validation/screenshots/drone_workbench_kit_multimeter_closeup.png`
- `build/unity-validation/screenshots/drone_workbench_kit_parts_tray_closeup.png`
- `build/unity-validation/screenshots/drone_workbench_kit_rear_services_closeup.png`

Final keyword-match counts: upgrade module `15`, hand tools `16`, multimeter `7`, parts tray `32`, rear services `18`.

Final visual verdict: the bench has the dense small-scale organization needed for reference 08 without becoming random clutter. The overview establishes the bench, cutting mat, drone cradle, tool zones, rear lip and lamp. The upgrade-module shot resolves the blue board, connector teeth, foam pad, cradle rails and surrounding mat grid. The hand-tools shot gives readable wrench/pliers/screwdriver silhouettes. The multimeter shot resolves the yellow boot, dark face, screen, dial, input jacks, probes and rigid leads. The tray shot resolves individual screws, bearings, copper springs, red O-rings, washers and heat-sink fins. The rear-services shot resolves binding-post caps/hexes and the segmented clipped cable.

Composition iteration: the first rear-services camera looked from the occluded outer back side of the rear lip and mostly framed the lamp/lip. The target was narrowed to binding posts/cable clips and the camera moved to the inward-facing side. The final image still includes useful lamp/mug context, but the service hardware is visible and readable.

## Ghost-ring exterior-segment evidence

Final screenshots personally inspected:

- `build/unity-validation/screenshots/ghost_ring_exterior_segment_overview.png`
- `build/unity-validation/screenshots/ghost_ring_exterior_segment_open_bay_closeup.png`
- `build/unity-validation/screenshots/ghost_ring_exterior_segment_spine_interface_closeup.png`
- `build/unity-validation/screenshots/ghost_ring_exterior_segment_pipe_panel_closeup.png`
- `build/unity-validation/screenshots/ghost_ring_exterior_segment_rim_endcap_closeup.png`

Final keyword-match counts: open bay `4`, spine interface `20`, pipe/panel `3`, rim endcap `1`.

Final visual verdict: the segment is structurally hierarchical rather than a thin decorative torus. The overview shows the spine interface, six-spoke/truss fan, thick curved rim, segmented panels, windows and exterior pipe line. The open-bay close-up resolves the rectangular frame, recessed backing, deck grate and green service light in context. The spine close-up resolves the core/collar/flange/bolt circle. The pipe/panel shot resolves clamped red/copper pipe runs, lit windows, fasteners and access-hatch/panel layering. The final endcap shot resolves layered deck strips and bright radial ribs instead of the previously blank cap face.

Composition and asset iteration: the first endcap camera proved that the end cap was too plain for a close-up. This was treated as a real asset-quality finding rather than only a camera problem. Raised deck layers and radial ribs were added to the Sculta source, the GLB was regenerated, strict validation was rerun, and the final shot verifies the improvement. The endcap keyword remains narrow (`end_cap_positive`) because the shot is specifically evidence for cap/thickness construction.

## Contact-sheet review artifacts

Disposable contact sheets used for personal inspection remain available under the ignored build tree:

- `build/unity-validation/reports/winch_unity_contact_sheet.png`
- `build/unity-validation/reports/cargo_unity_contact_sheet.png`
- `build/unity-validation/reports/workbench_unity_contact_sheet.png`
- `build/unity-validation/reports/ring_unity_contact_sheet.png`

They are review aids only; the individual PNGs in `build/unity-validation/screenshots/` are the primary evidence.

## Articulation status

No new kinematic behavior is claimed in this pass. The 15 existing articulation records remain the drone/docking pivot-chain results from validation 003. The winch spool/crank/ratchet/brake/carabiner, cargo latch/handle/hardpoint, workbench pliers/lamp/dial/upgrade-board and ring/spine grouping are static pivot-ready hierarchies only. No rotation limits, ratchet engagement, cable payout, latch motion or lamp IK are encoded.

## Composition and lighting iteration record

The final screenshot set required multiple scaffold iterations after personal inspection:

- the first hero-scene run failed because the four new GLBs were not copied into the disposable project; `create_project.sh` now includes them;
- winch spool/crank camera X directions were sign-corrected for the glTFast conversion;
- winch tether keywords were narrowed to the outgoing marker, swivel and carabiner hardware;
- winch control/serial framing was widened and repositioned to avoid cropping;
- cargo small-hardpoint camera X direction was sign-corrected;
- workbench rear-services keywords no longer include the distracting lamp shade, and the camera uses the inward-facing side of the rear lip;
- ring endcap targeting was narrowed to the positive cap;
- the ring endcap geometry itself was refined after the close-up exposed an overly blank surface.

These corrections improve evidence quality without weakening the underlying strict Sculta validation. The final run has zero scene errors and zero import axis warnings.

## Remaining validation gaps

- This is editor-rendered visual/import/hierarchy validation, not gameplay collision, traversability, load-bearing or physics validation.
- The winch cable and cargo tether relationships are rigid static geometry; no cable sag, tension solver, spool payout or grab constraint is validated.
- Cargo canisters have no interior contents or opening latch states in this pass.
- Workbench wires/leads are short rigid display geometry; no cloth, cable dynamics, hands or final drone insertion interaction are validated.
- The ring segment is a local construction kit, not a continuous ring ship. Full ring curvature continuity, adjoining-segment interfaces, dense habitat interior layers, exterior tanks/antennae and final cinematic wear remain unvalidated.
- Sculta preview materials remain simple identification materials. Glass transmission, soot, edge wear, dust, decals, volumetrics and final lighting remain downstream Unity work.
- Interactive/video grazing-angle behavior is not proven by still frames.
