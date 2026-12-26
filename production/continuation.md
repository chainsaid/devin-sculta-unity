# Deep Orbit continuation notes

Last updated: 2026-12-26

## Current production state

The prompt has been adapted to a **Sculta-only external modeling pipeline**; Blender must not be installed or used. Local production has started on macOS; engine validation is optional because the current goal is modeling rather than game production.

Completed locally:

1. Machine/environment scan: `production/machine-scan.md`.
2. Eight-image reference breakdown: `production/reference-breakdown.md`.
3. Sculta pipeline rules: `production/sculta-pipeline.md`.
4. First strict-validated hard-surface batch: `production/asset-review-001.md`.
5. Second hero-asset batch: `production/asset-review-002.md`.
6. Reproducible validation script: `tools/validate_sculta_assets.sh`.
7. Docking-mouth tunnel ring module: `production/asset-review-003.md`.
8. Hull-breach structural fragment kit: `production/asset-review-004.md`.
9. Reusable GLB hierarchy/material inspector: `tools/inspect_sculta_glb.py`.
10. Plain repeated docking-tunnel midsection: `production/asset-review-005.md`.
11. Crew-airlock corridor continuation module: `production/asset-review-006.md`.
12. Docking-ring clamp jaw/hydraulic refinement: `production/asset-review-007.md`.
13. Data-core connector/lock/circuit refinement: `production/asset-review-008.md`.
14. Recovery-drone limb/manipulator refinement: `production/asset-review-009.md`.
15. Cryo closed/partial-open variant master with seals/connectors/valves: `production/asset-review-010.md`.
16. GF-731 raised wayfinding hard-surface master kit: `production/asset-review-011.md`.
17. Hull-breach loose fragments, blackened-edge treatment and service anchors: `production/asset-review-012.md`.
18. Docking/airlock pitch tiling validation assembly: `production/asset-review-013.md`.
19. Data-core connector keying, PCB solder legs and engaged service-lock refinement: `production/asset-review-014.md`.
20. Recovery-drone faceted limb armor, hydraulic hose/end-fitting, tread and split-claw refinement: `production/asset-review-015.md`.
21. Data-core rail bearing/connector contact refinement plus engaged/retracted lock-travel variant master: `production/asset-review-016.md`.
22. Wayfinding small-text, CRYO/B-12/DANGER/EXIT variants and curved corridor-mount master: `production/asset-review-017.md`.
23. Hull-breach doubler/cable-end refinement plus non-circular reuse variant: `production/asset-review-018.md`.
24. Airlock-corridor bolted connection trim with threshold/service connector and restrained light-out cue: `production/asset-review-019.md`.
25. Reusable Unity 6000.6.0f1 validation scaffold: `tools/unity-validation/`.
26. First rendered Unity GLB import/tiling/hero close-up validation pass: `production/unity-validation-001.md`.
27. Second rendered Unity assembly/interface, articulation-pivot and grazing-angle validation pass: `production/unity-validation-002.md`.
28. Production airlock pressure-door/corridor interface adapter with measured Unity closure: `production/asset-review-020.md`.
29. Production circular docking-tunnel/rectangular-corridor transition adapter with measured Unity closure: `production/asset-review-021.md`.
30. Drone claw-chain and docking-clamp shear-pin/hydraulic pivot hierarchy refinement: `production/asset-review-022.md`.
31. Third rendered Unity production interface and articulation closure pass: `production/unity-validation-003.md`.
32. Static corridor breadth variants, hull-breach tear presets and cryo service-detail pass: `production/asset-review-023.md`.
33. Fourth rendered Unity static-breadth/service-detail validation pass: `production/unity-validation-004.md`.
34. EVA tether winch, floating cargo canisters, drone workbench kit and ghost-ring exterior segment: `production/asset-review-024.md`.
35. Fifth rendered Unity hero-static-asset validation pass: `production/unity-validation-005.md`.
36. Reference-02 cockpit console/canopy master plus companion canopy service kit: `production/asset-review-025.md`.
37. Sixth rendered Unity cockpit/canopy validation pass: `production/unity-validation-006.md`.
38. Reference-02 docking-mouth armor collar, GF-731 hull service wall and far-end tunnel gate masters: `production/asset-review-026.md`.
39. Seventh rendered Unity production mouth/hull/far-gate validation pass: `production/unity-validation-007.md`.
40. Repeatable reference-02 same-angle validation render harness: `tools/unity-validation/run_reference02_same_angle.sh`.
41. Reference-02 second-phase cockpit crew, console-density and tunnel-depth masters: `production/asset-review-027.md`.
42. Eighth rendered Unity cockpit-crew/tunnel-depth/downstream-bay validation pass: `production/unity-validation-008.md`.
43. Reference-02 third-phase soft-glove, transfer-path and console/material readability refinement: `production/asset-review-028.md`.
44. Ninth rendered Unity soft-glove/transfer-path/planet-limb validation pass: `production/unity-validation-009.md`.
45. Reference-02 fourth-phase padded pressure-glove redesign and cockpit inner-sidewall subdivision: `production/asset-review-029.md`.
46. Tenth rendered Unity padded-glove/sidewall/material validation pass: `production/unity-validation-010.md`.
47. Reference-02 fifth-phase validation-only visual convergence and mouth damage-cable correction: `production/asset-review-030.md`.
48. Eleventh rendered Unity lookdev-convergence validation pass: `production/unity-validation-011.md`.
49. Reference-02 sixth-phase repetition/aging/hull/canopy/earth convergence: `production/asset-review-031.md`.
50. Twelfth rendered Unity repetition/aging/hull/canopy/earth validation pass: `production/unity-validation-012.md`.
51. Material/UV export readiness audit and native Sculta unwrap probe: `production/material-audit-001.md`; reusable CLI `tools/audit_sculta_materials.py` and regression tests. No Unity material treatment changed in this checkpoint.
52. Ghost-ring branch assembly-scale densification through tank cradle/manifold hardware, facade balcony depth, authored-UV hybrid validation and reference-axis lighting correction: `production/ghost-ring-review-022.md`.
53. Ghost-ring inhabited terrace continuity, architectural cage infill, spine equipment enlargement and glTF albedo/metallic-roughness validation repair: `production/ghost-ring-review-023.md`.
54. Ghost-ring armor-shard, vegetation-scale, practical-light, spine-greeble and validation-grime refinement: `production/ghost-ring-review-024.md`.
55. Ghost-ring spine manifolds, taper equipment and curved procedural Earth backdrop: `production/ghost-ring-review-025.md`.
56. Ghost-ring habitat tower windows, organic vegetation clumps and balanced validation aging: `production/ghost-ring-review-026.md`.
57. Ghost-ring trussed open frames, roof relief and denser garden continuity: `production/ghost-ring-review-027.md`.
58. Ghost-ring broader planted terraces, segmented window scale and shadow-floor lighting: `production/ghost-ring-review-028.md`.
59. Ghost-ring enlarged smooth spine pressure vessels, thinner armor seams, sparse large-scale validation aging and corrected procedural mip generation: `production/ghost-ring-review-029.md`.
60. Ghost-ring axial habitat window fabric, high-rise facade grids and habitat diagnostic view: `production/ghost-ring-review-030.md`.
61. Ghost-ring thinned lattice/spoke structure, reduced web density and segmented red/copper service runs: `production/ghost-ring-review-031.md`.
62. Ghost-ring broader garden substrates and visible clustered front axial planter strips: `production/ghost-ring-review-032.md`.
63. Ghost-ring squat spine pressure-vessel racks, bronze hardware and oxidized-brass validation treatment: `production/ghost-ring-review-033.md`.
64. Ghost-ring broad low-frequency oxidation, softened/staggered armor-panel seams and irregular segmented service runs: `production/ghost-ring-review-034.md`.
65. Ghost-ring high-rise/terrace radial, negative-axial and tangential facade service relief: `production/ghost-ring-review-035.md`.
66. Ghost-ring irregular radial/axial service routing, branch lines, equipment junctions and a dedicated service-detail validation view: `production/ghost-ring-review-036.md`.
67. Ghost-ring multi-size front armor tiles, real covered missing-plate cutouts, recessed cavity ribs, cross-row repair plates and a dedicated armor-detail validation view: `production/ghost-ring-review-037.md`.
68. Ghost-ring service-line elbow ferrules, edge-hoop standoffs, junction-box mounts and uneven parallel service bundles: `production/ghost-ring-review-038.md`.
69. Ghost-ring selective broken front radial armor seams and lifted/bent plate lips at missing-tile cavities: `production/ghost-ring-review-039.md`.
70. Ghost-ring tank end valves, access hardware, hoop straps, X-braced cradle silhouettes and auxiliary micro-bottle clusters: `production/ghost-ring-review-040.md`.
71. Ghost-ring five-per-ring slimmer spoke trusses, slimmer open-arc cage/depth ties and lifted validation structure materials: `production/ghost-ring-review-041.md`.
72. Ghost-ring deep axial inhabited bays, exposed inward-stepping radial pod witnesses and a direction/occlusion diagnostic for open-arc facade depth: `production/ghost-ring-review-042.md`.
73. Ghost-ring segmented/selectively omitted front, rear, outer-rim and inner-rim hoop armor seams: `production/ghost-ring-review-043.md`.
74. Ghost-ring irregular missing-armor cutout silhouettes, cavity edge chips and internal pipe/cable stubs: `production/ghost-ring-review-044.md`.
75. Ghost-ring validation-only fill-light/material rebalance for dark structure and oxidized tank hardware: `production/ghost-ring-review-045.md`.
76. Ghost-ring oversized overlapped front armor replacement plates with tonal separation: `production/ghost-ring-review-046.md`.
77. Ghost-ring sparse embedded front hoop-seam cover straps and corrected validation armor classification: `production/ghost-ring-review-047.md`.
78. Ghost-ring stepped terrace backing/lattice planes plus sparse architectural positive/negative-face bays: `production/ghost-ring-review-048.md`.
79. Ghost-ring large staggered base armor filler rows, a realigned central missing-tile cavity and a rejected checkerboard tile experiment: `production/ghost-ring-review-049.md`.
80. Ghost-ring terminal end-wall inhabited bays and probe-validated open-arc wall orientation: `production/ghost-ring-review-050.md`.
81. Ghost-ring sparse terminal room/balcony volumes with parameterized rail connectivity: `production/ghost-ring-review-051.md`.
82. Ghost-ring recessed terminal rooms, positive-terminal variants and asymmetric secondary utility/balcony attachments: `production/ghost-ring-review-052.md`.
83. Ghost-ring terminal and front-axial multi-story inhabited clusters with integrated planter trays, vegetation clumps and cantilevered maintenance catwalks: `production/ghost-ring-review-053.md`.
84. Ghost-ring validation-only continuous outer armor and spine weathering pipeline (metric polar UVs, brick-staggered seams, soot/rust streaks, tangent-space normals, AO, PBR metallic/roughness, `IsEmissiveSource` fix and `SmoothRange` fix): `production/ghost-ring-review-054.md`.
85. Ghost-ring validation-only large-plate armor weathering refinement, `inner_rim`/`inner_tile`/`ring_rear` classification fix, 160×80 smooth Earth mesh with 2048×1024 cloud/ocean texture, and dual-layer URP Rayleigh Fresnel atmosphere shells: `production/ghost-ring-review-055.md`.
86. Ghost-ring spine amber strip-light housings (bay + core), thick-spine hazard-ochre ID band, expanded spine cladding classification, olive/moss vegetation rebalance, restrained practical lights + Bloom threshold `1.18`, cyclone-eye fix, `4096×2048` pinpoint starfield sky dome, and 9th `ref01_framing` camera: `production/ghost-ring-review-056.md`.
87. Ghost-ring stenciled `⚠ GF-731` lateral spine flank panels (upright left-to-right on both flanks), diagonal amber bay strip lights, 9 sparse open-arc scaffold catwalk bridges/riser ladders, ridged broken-cumulus Earth with isotropic `ST=(2.8,2.8)`, distant 2-station ghost-fleet silhouettes, and calibrated `ref01_framing` composition: `production/ghost-ring-review-057.md`.
88. Shared hero EVA gloved hand suite (`eva_gloved_hand_left.sculta` power-grip + native CCW `eva_gloved_hand_right.sculta` tactical tool-grip, `WT=ok NM=0`, zero floating/thin/grazing warnings, `TEXCOORD_0`/`TANGENT` 77/77, 10 merged GLB materials, 85 articulated nodes/hand), reusable PBR material classes in `ValidationProceduralAgingUtility.cs` (woven suit canvas, orange identity band, pebble grip rubber, brushed anodized metal + glTFast binder), and repeatable 6-shot Unity macro lookdev harness (`tools/unity-validation/run_eva_hand_lookdev.sh` + `EvaHandLookdevShot.cs`): `production/shared-eva-hand-review-001.md`.
89. Shared EVA glove fit and stitched cuffs (see `production/shared-eva-hand-review-002.md`). Both hands retain their original grip targets.
90. Shared glove grip and flexion folds, two additional contact views and a repeatable clearance check (see `production/shared-eva-hand-review-003.md`).
91. Continuous finger panels and stitched knuckle yokes on both shared EVA gloves (see `production/shared-eva-hand-review-004.md`). Panels are fitted to the static grip poses.
92. Shared EVA kit 09c8e54, pinned staging and wrist/grip placement. Reference 01 has an additional platform foreground diagnostic. See `production/shared-eva-hand-review-005.md` and the consumer instructions in `tools/unity-validation/README.md`.
93. Reference-03 crew airlock, vestibule, floating props and shared right-hand placement. See `production/scene03-review-001.md` through `production/scene03-review-003.md`.
94. Reference-04 first-phase data-core cartridge, avionics bulkhead, machinery-shaft and floating-hardware assets: `production/scene04-review-001.md`.
95. Reference-04 second-phase cartridge/bulkhead geometric refinement and material readability pass: `production/scene04-review-002.md`.
96. Reference-04 third-phase abyss-ring, spool-deck, bulkhead and dynamic-range environment pass: `production/scene04-review-003.md`.
97. Reference-04 fourth-phase machinery service-wall, hanging-cable, shaft-haze and cyan/amber lighting convergence pass: `production/scene04-review-004.md`.
98. Reference-04 fifth-phase shared production EVA left-hand staging, grip integration, legacy-hand removal and 42 mm pull-handle sleeve adaptation: `production/scene04-review-005.md`.
99. Reference-06 cryogenic archive, tactical flashlight and shared right-hand placement. See `production/scene06-review-001.md` through `production/scene06-review-005.md`.
100. Unity validation/lookdev shared component refactor (`ReferenceShot.cs`, `ReferenceLookdev.cs`, `BoxProjection.cs`, `ValidationSurface.cs`, `run_reference_same_angle.sh`, and `ValidationUtility.cs` extensions; net `-1,325` lines across `tools/unity-validation/`, dead legacy glove/wrist map cleanup in Scenes `03`/`04`/`06`, `(Mesh, scale)`-keyed local UV cache fix, pixel-verified across all 7 runners and `218` screenshots with max mean RGB diff `0.00659/255` and zero compiler errors/warnings): `production/unity-refactor-001.md`.
101. Combined `main` (`85d281d`) macOS Unity `6000.6.0f1` 7-runner serial validation, data-core cartridge/lock/plunger articulation & 42 mm pull-handle sleeve audit, `67/67` strict Sculta check, `check_eva_grip.py`, and Python suite (`37` passed, `9` skipped without Embree): `production/main-unity-validation-2026-12-26.md`.
102. Scene 02 refactor and cloud-native integration (`OrbitalBackdrop.cs` extracted from `GhostRingLookdevShot.cs` `-277` lines, `run_reference_same_angle.sh` + `README.md` build `reference02_tunnel.glb`, copy `gf731_hull_shoulder_module.glb`, and stage pinned `EVA_REV=09c8e545...` last; `ReferenceTwoSameAngleShot.cs` `1,420 -> 768` lines with single-window canopy, dynamic viewer-left/right shared EVA hands, seamless curved shoulder mating, `HideContextBulkheadCheeks`, and zero URP shadow-atlas reduction warnings via single Spot shadow caster; regression-verified across `common`, `ghost_ring` max diff `0.00064/255`, and `reference02`): `production/scene02-refactor-001.md`.
103. Unity shared-resource consolidation (`ValidationMaterials.cs`, `ValidationVolumetrics.cs`, `SharedEvaTools.cs`; extended `ValidationSurface.cs`, `ReferenceLookdev.cs`, `ValidationUtility.cs`; migrated `OrbitalBackdrop`, `GhostRing`, and Scenes `02`/`03`/`04`/`06`; eliminated URP shadow-atlas reduction warnings across all four reference scenes `02`/`03`/`04`/`06`; all 7 Unity runners exit `0` with zero compiler/runtime/shader errors and zero shadow warnings): `production/unity-refactor-002.md`.
104. Shared EVA assets, semantic material profiles & native Sculta UV pilot (4 new strict-verified `.sculta` assets `eva_gloved_hand_open_right`, `eva_gloved_hand_grip_right`, `eva_tether_carabiner`, `eva_datapad`, native `unwrap()` pilot `17/24` on `gf731_hull_shoulder_module`, reusable `SemanticMaterialProfiles.cs` with seamless non-paneled paint wear, `SharedEvaTools` extensions + `CS0104` fix, standalone `run_shared_props_lookdev.sh`, Scene `01`/`02`/`03` integration, 0 CS/shader/shadow/unclassified warnings, `ghost_ring` non-EVA max diff `0.00058/255`; committed in `0b1ce12`): `production/shared-assets-and-uv-pilot-001.md`.
105. Parallel integration of Scenes `05` (Habitat Ring), `07` (Hull Breach), and `08` (Drone Upgrade) plus Master Controller shared-module upgrades (`ValidationMaterials` foil/wet-concrete/night-city maps, `SemanticMaterialProfiles.RegisterAsset`/`ApplyWithTable` + `Foil`/`Glass`/`Insulation`, `OrbitalBackdrop.CreateNightEarthWithAurora`, externalized `tools/unity-validation/scenes/scene_0{2..8}.env`, `tools/check_shared_architecture.py` + tests); **all 8 Deep Orbit scenes (`01`–`08`) now have repeatable Unity harnesses on `main`**, `79/79` strict Sculta pass, `48` unit tests pass (`9` skipped), `ARCH_OK scenes=7 shots=7 sculta=79`, serial Unity `shared_props`/`05`/`07`/`08`/`02` pass with `0` CS/shader/shadow/unclassified warnings (uncommitted): `production/integration-scenes-05-07-08.md`.

## Scene integration on 2026-12-26

Branch `modeling/ghost-ring` includes Crew Airlock (`b15d3b0`), Data Core Recovery (`6a0bb29`) and Cryogenic Archive (`0c3053e`) through merge `d5a192c`. Run the three `run_reference0{3,4,6}_same_angle.sh` scripts sequentially because they share a Unity project. Scene 04 now copies only its five extra meshes so that local GLBs cannot replace the pinned EVA hands.

- All 62 masters passed strict Sculta evaluation. All reported topology checks showed `WT=ok NM=0`. The instance-only habitat insert emits no per-part topology lines.
- Unity 6000.6.0f1 produced 5 airlock, 3 data-core and 4 cryo images. Compared with the three source branches, every image had mean absolute RGB difference below 0.021 on a 0–255 scale. All three shots used the shared EVA kit at `09c8e54`.
- Comparing the main views to references 03, 04 and 06 still shows a bright, narrow glove silhouette in 03, simpler shaft lighting in 04 and lighter floor haze in 06. The prior URP additional-light shadow-atlas reduction warnings in Scenes `02`, `03`, and `04` are now resolved (`0` warnings across all four reference scenes; see `production/unity-refactor-002.md`).
- The separate common validation run imported 33 assets, passed 42 scenes and rendered 178 images. No missing material slots, shaders or scripts, slot mismatches, winding failures or axis warnings. The common run clears the screenshot directory, so run it before the scene scripts when retaining both sets of images.

Current Sculta masters (79):

- `assets/sculta/airlock_corridor_connection_trim.sculta`
- `assets/sculta/airlock_corridor_damaged_variant.sculta`
- `assets/sculta/airlock_corridor_module.sculta`
- `assets/sculta/airlock_corridor_plain_variant.sculta`
- `assets/sculta/airlock_door_corridor_adapter.sculta`
- `assets/sculta/airlock_pressure_door.sculta`
- `assets/sculta/avionics_bay_bulkhead.sculta`
- `assets/sculta/cargo_canister.sculta`
- `assets/sculta/cockpit_canopy_service_kit.sculta`
- `assets/sculta/cockpit_console_canopy.sculta`
- `assets/sculta/crew_airlock_vestibule_bay.sculta`
- `assets/sculta/crew_locker_bank.sculta`
- `assets/sculta/crew_viewport_bay_frame.sculta`
- `assets/sculta/crew_zero_g_props_kit.sculta`
- `assets/sculta/cryo_archive_bay.sculta`
- `assets/sculta/cryo_archive_endwall.sculta`
- `assets/sculta/cryo_archive_pod.sculta`
- `assets/sculta/cryo_pod.sculta`
- `assets/sculta/cryo_umbilical_plugs.sculta`
- `assets/sculta/data_core_lock_variants.sculta`
- `assets/sculta/data_core_rack.sculta`
- `assets/sculta/docking_gate_deep_service_chamber.sculta`
- `assets/sculta/docking_gate_downstream_bay.sculta`
- `assets/sculta/docking_mouth_armor_collar.sculta`
- `assets/sculta/docking_tunnel_far_end_gate.sculta`
- `assets/sculta/docking_tunnel_lattice_midsection.sculta`
- `assets/sculta/docking_tunnel_midsection.sculta`
- `assets/sculta/docking_tunnel_peeled_liner.sculta`
- `assets/sculta/docking_tunnel_ring.sculta`
- `assets/sculta/docking_tunnel_service_dressing.sculta`
- `assets/sculta/docking_tunnel_side_bay.sculta`
- `assets/sculta/drone_upgrade_bay_kit.sculta`
- `assets/sculta/drone_workbench_kit.sculta`
- `assets/sculta/drone_workshop_bulkhead.sculta`
- `assets/sculta/eva_datapad.sculta`
- `assets/sculta/eva_flashlight_arm_proxy.sculta`
- `assets/sculta/eva_gloved_hand_grip_right.sculta`
- `assets/sculta/eva_gloved_hand_left.sculta`
- `assets/sculta/eva_gloved_hand_open_right.sculta`
- `assets/sculta/eva_gloved_hand_pinch_right.sculta`
- `assets/sculta/eva_gloved_hand_right.sculta`
- `assets/sculta/eva_service_platform.sculta`
- `assets/sculta/eva_tether_carabiner.sculta`
- `assets/sculta/eva_tether_winch.sculta`
- `assets/sculta/gf731_curved_wayfinding_variant.sculta`
- `assets/sculta/gf731_hull_service_wall.sculta`
- `assets/sculta/gf731_hull_shoulder_module.sculta`
- `assets/sculta/gf731_wayfinding_kit.sculta`
- `assets/sculta/ghost_ring_antenna_array.sculta`
- `assets/sculta/ghost_ring_assembly_validation.sculta`
- `assets/sculta/ghost_ring_exterior_segment.sculta`
- `assets/sculta/ghost_ring_habitat_insert.sculta`
- `assets/sculta/ghost_ring_interface_closeup.sculta`
- `assets/sculta/ghost_ring_open_habitat_segment.sculta`
- `assets/sculta/ghost_ring_outer_segment.sculta`
- `assets/sculta/ghost_ring_radiator_wing.sculta`
- `assets/sculta/ghost_ring_service_pallet.sculta`
- `assets/sculta/ghost_ring_spine_node.sculta`
- `assets/sculta/ghost_ring_spine_truss.sculta`
- `assets/sculta/ghost_ring_spoke_truss.sculta`
- `assets/sculta/ghost_ring_tank_cluster.sculta`
- `assets/sculta/habitat_ring_foreground_props.sculta`
- `assets/sculta/habitat_ring_monorail_viaduct.sculta`
- `assets/sculta/habitat_ring_walkway_module.sculta`
- `assets/sculta/hull_breach_corridor_shell.sculta`
- `assets/sculta/hull_breach_debris_rig.sculta`
- `assets/sculta/hull_breach_fragment_kit.sculta`
- `assets/sculta/hull_breach_noncircular_variant.sculta`
- `assets/sculta/hull_breach_tear_presets.sculta`
- `assets/sculta/machinery_shaft_abyss_ring.sculta`
- `assets/sculta/machinery_shaft_service_wall.sculta`
- `assets/sculta/machinery_shaft_spool_deck.sculta`
- `assets/sculta/pilot_station_crew.sculta`
- `assets/sculta/recovery_drone.sculta`
- `assets/sculta/scene04_floating_hardware.sculta`
- `assets/sculta/tactical_flashlight.sculta`
- `assets/sculta/tiling_validation_assembly.sculta`
- `assets/sculta/tunnel_corridor_transition_adapter.sculta`
- `assets/sculta/unity_calibration_assembly.sculta`

Generated GLB/PNG/log artifacts are disposable under ignored `build/sculta/`.

## Engine status

The prompt now targets **Unity 6000.6.0f1** rather than Unreal Engine. Unity Hub and Unity `6000.6.0f1` are installed locally. The first reusable Unity validation scaffold now exists in `tools/unity-validation/`; it creates the disposable project in ignored `build/unity-validation/`, pins glTFast `6.22.0` and URP `17.6.0`, imports the current GLB batch through the editor importer, builds tiling/hero scenes and renders screenshots.

The first rendered validation pass is documented in `production/unity-validation-001.md`. Key results: calibration pivots pass after accounting for glTFast X-handedness conversion, all 14 batch assets import with zero missing materials/shaders/scripts, production corridor and docking tiling read cleanly, wayfinding text faces the correct Unity `+Z` side without visible mirroring, and no z-fighting is confirmed in the final still set. No immediate Sculta source correction was required.

The second rendered validation pass is documented in `production/unity-validation-002.md`. Key results: all 16 then-current GLBs import successfully, 26 scenes and 90 final screenshots completed, the missing pressure-door/EVA-platform assets are validated, door/corridor and tunnel/corridor interfaces are measured numerically, temporary articulation pivots are audited, and no z-fighting is confirmed or suspected in the final grazing-angle still set.

The third rendered validation pass is documented in `production/unity-validation-003.md`. It closes both measured interface problems and re-tests the first refined articulation hierarchies. For the pressure-door/corridor adapter, the structural frame gap remains `0 m`, the real 17.5 mm host-threshold overlap is covered by a removable bridge, bridge end heights are within approximately `2 mm` of both host walking datums, the corridor-to-door drop is `5.8 mm` versus the measured `6 mm`, and the hard reducer preserves the pressure-door bottleneck at a measured `1.0885 m` clear width. For the new tunnel/corridor transition adapter, rectangular and circular structural joints are flush, both bolt systems straddle their interfaces, the measured `1.24 × 2.10 m` and `4.60 m` clear apertures are preserved, the `6.3821` clear-area ratio is retained, the circular center offset is the required `1.134 m`, and both walkway ends close within approximately `2 mm`. Drone claw chains now carry shell+knuckle+tip together, and docking jaw chains carry jaw+drive-pin together under encoded shear-pin pivots; hydraulic telescoping, cryo struts and data-core spring motion remain later rig work.

The fourth rendered validation pass is documented in `production/unity-validation-004.md`. It integrates the plain/damaged corridor variants, hull-breach tear presets and cryo static service-detail pass. Key results: all 21 current GLBs copy/import successfully, 30 scenes and 118 final screenshots complete, 57 measurements and 15 articulation records are written, mixed normal/plain/damaged corridor modules retain exact `1.20 m` pitch and `1.24 × 2.10 m` clear openings, and exact vertex-bound import checks leave zero axis warnings. The pass also corrects detail-shot composition so the plain service hardware, damaged bay/window/lighting/grate evidence, three hull preset scales and cryo gauge/valve/connector/latch details are all separately readable.

The fifth rendered validation pass is documented in `production/unity-validation-005.md`. It integrates the EVA tether winch, medium/small cargo canisters, drone workbench kit and ghost-ring exterior segment. Key results: all 25 then-current GLBs copy/import successfully, 34 scenes and 139 final screenshots complete with zero scene errors, 57 measurements and 15 articulation records are written, and exact vertex-bound import checks leave zero axis warnings. Reference coverage after that pass included the reference-07 hand/deck winch and floating cargo hardware, reference-02 floating cargo scale cues, the reference-08 dense workbench prop layer, and a reference-01 local ring/spine construction segment.

The sixth rendered validation pass is documented in `production/unity-validation-006.md`. It integrates the reference-02 cockpit console/canopy master and companion canopy service kit. Key results: all 27 current GLBs copy/import successfully, 36 scenes and 151 final screenshots complete with zero scene errors, 57 measurements and 15 articulation records are written, and exact vertex-bound import checks leave zero axis warnings. The cockpit now has validated angular canopy frame/glazing/seal geometry, dense physical console controls, dual control columns, HUD combiner/projector hardware, underside service routing and companion maintenance-kit evidence. Remaining reference-02 work is integration/material/contextual rather than another missing isolated static console module.

The seventh rendered validation pass is documented in `production/unity-validation-007.md`. It integrates the reference-02 docking-mouth armor collar, GF-731 hull service wall and far-end tunnel gate. Key results: all 30 then-current GLBs copy/import successfully, 39 scenes and 162 final screenshots complete with zero scene errors, 57 measurements and 15 articulation records are written, and exact vertex-bound import checks leave zero axis warnings. The repeatable seated same-angle render now uses production geometry for the mouth collar, right hull wall and far-end gate instead of the largest primitive placeholder blocks/planes.

The eighth rendered validation pass is documented in `production/unity-validation-008.md`. It integrates the second-phase pilot station, densified cockpit controls, sparse tunnel service dressing and illuminated downstream service bay. Key results: all 33 current GLBs copy/import successfully, 42 scenes and 177 final screenshots complete with zero scene errors, 57 measurements and 15 articulation records are written, and exact vertex-bound import checks leave zero axis warnings. The final same-angle render then had armored gloves/forearms visibly gripping both control columns, a denser physical console foreground, sparse manufactured tunnel depth and warm downstream structure beyond the gate.

The ninth rendered validation pass is documented in `production/unity-validation-009.md`. It integrates the third-phase soft-glove refinement, elevated transfer-deck/guide path, console readability revisions, validation-only material/lighting correction and geometric planet-cirrus treatment. Key results: all 33 current GLBs copy/import successfully, 42 scenes and 178 final screenshots complete with zero scene errors, 57 measurements and 15 articulation records are written, and exact vertex-bound import checks leave zero axis warnings.

The tenth rendered validation pass is documented in `production/unity-validation-010.md`. It integrates the fourth-phase padded pressure-glove redesign, cockpit inner-sidewall subdivision and darker validation-only material/shadow treatment. Key results: all 33 current GLBs copy/import successfully, 42 scenes and 178 final screenshots complete with zero scene errors, 57 measurements and 15 articulation records are written, and exact vertex-bound import checks leave zero axis warnings. In the final same-angle render the two foreground hands now read at validation grade as thick padded gloves gripping the control sticks rather than mechanical claws; however, they remain simplified static hard-surface gloves without anatomical webbing, cloth compression or rigging. Remaining differences are still substantial: final material wear/grime/decals, cinematic lighting/atmosphere, canopy/HUD shader treatment, character-quality hand anatomy and cloth compression, curved fuselage context, denser exterior construction, deeper downstream interior, irregular tunnel occlusion/damage and dynamic cloth/cable behavior.

The eleventh rendered validation pass is documented in `production/unity-validation-011.md`. It integrates the fifth-phase validation-only visual-convergence pass and one small authoritative mouth-damage correction. Key results: all 33 current GLBs copy/import successfully, 42 scenes and 178 final screenshots complete with zero scene errors, 57 measurements and 15 articulation records are written, and exact vertex-bound import checks leave zero axis warnings. The final same-angle render then used restrained ACES/bloom/vignette/grain post-processing, stronger separated hull/mouth sunlight, deterministic planar-UV procedural grime, selective tunnel/mouth reflectivity, generated Earth surface variation and visible inward-drooping mouth damage cables. These are preview lookdev treatments, not production texture/decal work.

The twelfth rendered validation pass is documented in `production/unity-validation-012.md`. It integrates the sixth-phase repetition/aging correction. Key results: all 33 current GLBs copy/import successfully, 42 scenes and 178 final screenshots complete with zero scene errors, 57 measurements and 15 articulation records are written, and exact vertex-bound import checks leave zero axis warnings. The final same-angle render now uses domain-warped multidirectional preview grime rather than obvious horizontal banding, all 15 tunnel repeats carry staggered service-dressing visibility/light/value variation, sparse authoritative temporary air-line drops and loose cable loops interrupt the tunnel silhouette, the GF-731 seam backing is better recessed, the right hull reads larger while retaining `GF-731`, Earth clouds are softer, canopy glazing exists at very low alpha, and bloom is more tightly controlled. An artificial canopy reflection-streak experiment was tried and reverted; the image remains a validation preview rather than final cinematic lookdev.

The reference-04 Scene 04 branch is documented separately in `production/scene04-review-001.md` through `production/scene04-review-005.md`. The fourth-phase checkpoint validates **38** Sculta masters and renders the repeatable data-core same-angle, cartridge-detail and overview images successfully. It adds the machinery-shaft service-wall/cable master, integrates bolted service walls behind the spool tiers, breaks up the abyss-ring neon-cage repetition, adds procedural validation haze, and rebalances cyan/amber shaft lighting. This is a coherent intermediate environment checkpoint, not final cinematic acceptance: the shaft still needs wider luminous industrial midtones, true volumetric scattering, stronger shadow/AO support for wall-panel readability, and a maintainable material/UV/mask pipeline. The fifth-phase checkpoint then replaces the Scene 04 legacy procedural EVA glove with the shared production left hand staged from fixed commit `09c8e545bb031ec068369f78db53167bef3a6134`, removes the old hand implementation, aligns the whole hand to the pull-handle pivot and adapts the cartridge handle with a physically matching 42 mm grip sleeve. Shared hand masters, finger pose, mesh and materials remain untouched.

Windows player/gameplay acceptance remains a later optional phase and cannot be claimed from macOS editor work alone. Unity visual/import validation likewise does not replace later collision, articulation, lighting or interactive grazing-angle checks.

## Cloud Reference-02 isolated environment checkpoint

The native modular tunnel assembly now has a widened suspended damaged
liner and an independent Embree environmental preview with neutral
foreground, warmer rear lighting, localized radial steel grime and
bounded dust scattering. See
`production/asset-review-cloud-reference02-atmosphere.md`.
The next assembly-local geometry pass adds 26 distinct small-gauge
routed NURBS strands, 23 mounting clips and 23 supporting feet, while
subduing the two heavy foreground lines. 38/38 masters and 30/30
regression tests pass; approach and mouth same-camera Embree comparisons
verify increased depth and cable grouping. See
`production/asset-review-cloud-reference02-fine-harness.md`.
The next assembly-local cage pass opens 48 cosmetic panels in two
lattice modules and introduces 58 thin paired annular segments, 51
axial ties and 24 radial mounting feet, with actual native mesh interval,
contact and visual clearance checks. Master scripts and existing fixtures
remain unchanged; 38/38 strict and 31/31 tests pass. See
`production/asset-review-cloud-reference02-open-cage.md`. The remaining
major gaps are irregular surface damage, more suspended hardware and
side/underfloor details; full cockpit/hull integration is still separate.
The next lower walkway pass uses actual recessed plates, narrow muted
guide strips, two organized outboard service galleries, alternating
closed covers/open ribs and low beacons with real metal support
geometry. The Embree wear profile is refined for the lower steel surface.
38/38 strict and 32/32 regression tests pass. See
`production/asset-review-cloud-reference02-walkway.md`. The
original still contains finer irregular debris and surface wear; the
surrounding cockpit/hull scene remains a separate integration task.
The next coating/steel lookdev pass distinguishes the actual native
radial coated panels from exposed frame steel and varies clustered paint
failure, exposed metal and corrosion locally, rather than applying one
generic abrasion pattern. Floor scuffs are also reduced and broken into
isolated groups; geometry and lighting are unchanged. 38/38 strict and
33/33 regression tests pass. See
`production/asset-review-cloud-reference02-coatings.md`. Final UV/material
authoring and surrounding scene integration remain separate.


The subsequent mouth-lighting pass replaces the assembly's short radial
markers with elongated tangential inner-lip strips and independently
modeled housing/clamp geometry; the Embree preview distributes the
neutral light across the actual strip span. 38/38 strict and 35/35
regression tests pass. See
`production/asset-review-cloud-reference02-mouth-strips.md`.
The other ring geometry, material wear and fixed cameras are preserved.

The next mouth context pass adds recessed annular mounting structure,
divided gray/ivory outer plates, ribs, rim, asymmetric service pockets
and buttresses outside the ochre armor. The current camera, inner
geometry and lights are retained. 38/38 strict and 36/36 regression
tests pass. See `production/asset-review-cloud-reference02-context.md`.
The next exterior bulkhead pass adds continuous raked boundary beams,
full-height backing cheeks, trim, segmented access panels and an
asymmetric conduit. 38/38 strict and 37/37 regression passed. See
`production/asset-review-cloud-reference02-bulkhead.md`.
The full irregular station architecture and final material/Unity
integration remain separate.

The exterior lookdev pass reveals the dark right cheek with bounded
mouth-view fills and semantic coating/frame weathering. The inner aperture
crop is pixel-identical in native same-camera render. Strict 38/38 and
regression 38/38 passed. See `production/asset-review-cloud-reference02-exterior-lookdev.md`.
The original's tighter surrounding hull and higher architectural detail
still require further modeling.

The subsequent enclosure pass builds native upper and lower exterior
headers connecting the side cheeks, with separate steel trim and a
small amber status pair. Aperture clearance is verified in the actual
native export. See `production/asset-review-cloud-reference02-header.md`.
The close reference camera and deeper exterior equipment density remain
separate.

The forecourt pass connects the existing walkway to the foreground with
native tapered bedding, divided plates and lateral support structure. See
`production/asset-review-cloud-reference02-forecourt.md`.

The foreground sill pass reduces deck width and adds fasteners and shaped near framing.
See `production/asset-review-cloud-reference02-sill.md`.
The local sill hardware pass adds five native shapes and one bounded mouth-only grazing fill.
See `production/asset-review-cloud-reference02-sill-hardware.md`.

The outer shield pass adds seven pale faceplates, 14 studs and an asymmetric
service rail, with bounded grazing light on worn cladding. See
`production/asset-review-cloud-reference02-outer-shield.md`.

## Immediate next independent work

The material audit established that all current 1,805 GLB primitives lack UV0 and tangents, but native Sculta 0.4.7 can export both after `unwrap()`. The next material checkpoint is an explicit semantic profile mapping and a small, rendered validation pilot, not another one-off composition tweak. See `production/material-audit-001.md`.

These can continue without blocking on further engine setup:

1. **Shared cross-scene assets**. Scenes consume the read-only EVA kit published from `modeling/ghost-ring` at `09c8e54`, plus four new working-tree native-UV shared assets documented in `production/shared-assets-and-uv-pilot-001.md`: `eva_gloved_hand_open_right` (integrated into Scene `03`), `eva_gloved_hand_grip_right` (integrated into Scene `02` viewer-right stick for symmetrical power grips), `eva_tether_carabiner` (clipped to Scene `01` open rail span, pitched down `44°` so the tether exits cleanly off-frame), and `eva_datapad` (standalone lookdev verified with upright amber Ghost-Ring schematic). `SemanticMaterialProfiles.cs` pilots native Sculta UV preservation with seamless non-paneled paint wear across `eva_tether_carabiner`, `eva_datapad`, and `gf731_hull_shoulder_module` (`0` unclassified slots). Legacy `pilot_station_crew.sculta` (common 33-asset manifest) and `eva_flashlight_arm_proxy.sculta` (provenance) remain intentionally retained. Next: consider migrating additional hero hull/prop assets onto `SemanticMaterialProfiles` and expanding native `unwrap()` coverage once committed.
2. Reference-02 integration follow-up: Scene 02 (`production/scene02-refactor-001.md`) now runs on the shared validation components (`ReferenceShot`, `ReferenceLookdev`, `BoxProjection`, `ValidationSurface`, `OrbitalBackdrop`, `SharedEvaHands`), composite `reference02_tunnel`, curved `gf731_hull_shoulder_module`, pinned shared EVA Left & Right hands (`09c8e54`), and zero URP shadow-atlas warnings. Remaining convergence work: tighten the rigid `EvaHand.Left` stick grip (or author a joystick-specific shared pose on the owner branch), clear the outer collar lug grazing the left corner of `△ G`, trim or hide the protruding `reference02_transfer_walkway` forecourt for exterior wide views, deepen Earth cloud layering and left Ghost Ring silhouette detail, add production material wear/grime/decals, authored UV/roughness/normal/AO workflows, real HUD/screen shaders and glass/reflection treatment, and cloth/flexible-cable replacement or simulation.
3. Ring follow-up: continue from `production/ghost-ring-review-057.md`; review-057 reoriented bay amber strip lights to diagonal seam azimuths (`[35,145,215,325]`), converted the thick-spine ochre marking into twin lateral flank panels carrying weathered upright `⚠ GF-731` PBR stencils on both sides (`CreateSpineFlankStencilUvMesh` + `CreateSpineIdBandWeatheringSet`), added 9 sparse open-arc inter-terrace scaffold catwalk bridges with riser ladders and ochre handrails (`insts=10860`, zero new warnings), upgraded Earth clouds with ridged broken-cumulus octaves and isotropic `ST=(2.8,2.8,0.18,0.22)` at `Euler(90,0,0)`, added 2 lightweight distant ghost-fleet sister stations, and calibrated `ref01_framing` (`(-96,18,-142) -> (0,-4,14)`, `fov=48`). Next highest-value ring items: clear the minor `+X` service-module overlap on the far-side `GF-731` panel and top-right `iso.png` sister-station corner graze, add finer multi-scale Earth archipelago/cloud detail, and add a tether to the existing Reference-01 hand and rail view or upgrade distant sister-station detail. The assembly now has partial armor shards, five-per-ring slimmer spoke trusses, thinner/selectively staggered cage structure, irregularly jogged/branching red/copper service runs with ferrules, edge-hoop standoffs, equipment junctions and uneven parallel bundles, multi-size front armor tiles with real covered missing-plate cutouts/recessed ribs, sparse cross-row repair plates, selective broken front radial seams and small lifted cavity fragments, broad layered garden substrates, visible clustered front axial planter strips, ellipsoid plus secondary vegetation canopy clumps, visible axial warm/cool habitat window grids on terrace rows and high-rise infill, tower roof/facade relief, corrected practical placement, dense spine greebles, ring-intersection manifold/bypass clusters, squat individual spine pressure vessels with cradle/manifold hardware and broad low-frequency oxidized-brass validation treatment, ring-tank end valves/access hardware/hoop straps/X-braced cradles and auxiliary micro-bottle clusters, taper-mounted equipment packs, softened/staggered armor-panel seams, balanced planar validation aging, irregular high-rise/terrace radial/axial/tangential service relief, deep axial inhabited bays plus inward-stepping radial pod witnesses, segmented/selectively omitted hoop armor seams, irregular missing-armor cavity edges plus internal pipe/cable stubs, validation-only neutralized fill lighting/lower-metallic dark-structure response plus warmer controlled tank oxidation, sparse oversized overlapped front armor replacement plates with tonal separation, sparse embedded front hoop-seam cover straps, segmented/radially stepped terrace backing and lattice planes, sparse architectural positive/negative-face fin/sunshade bays, large staggered base armor filler rows covering selected continuous shell expanses, sparse probe-validated terminal end-wall inhabited bays, sparse projecting/recessed positive-and-negative terminal room/balcony volumes with asymmetric secondary utility attachments, sparse non-overlapping stepped terminal (`±Z`) and front-axial (`-Y`) inhabited clusters with planter trays/vegetation/catwalks, 9 sparse open-arc scaffold catwalk bridges/riser ladders, diagonal spine amber strip-light housings and weathered `⚠ GF-731` lateral spine flank panels, validation-only large-plate polar-UV riveted/streaked hull armor, inner-rim/rear bulkhead and spine weathering PBR sets with fixed glTFast `_TEXTURE_TRANSFORM`/`_OCCLUSION`/`normalTexture` and `IsEmissiveSource` classification, a `4096×2048` procedural starfield dome, 2 distant ghost-fleet sister-station silhouettes, and a smooth 160×80 broken-cumulus procedural Earth backdrop with dual-layer Rayleigh Fresnel limb scatter, but remains below Reference-01 final cinematic quality.
4. EVA/cargo follow-up: optional hand-authored sagging tether variants, cargo interior/latch-open states, or drone-grab contact staging; dynamic cable/constraint behavior remains outside the static Sculta masters.
5. Workbench follow-up: optional tool-wall/pegboard, viewport bulkhead, cloth rag or additional drone-open-shell staging around the existing bench kit; organic cloth/wire dynamics remain downstream.
6. Articulation follow-up: encode production telescoping constraints for drone leg hydraulics and docking clamp barrel/rod/hose behavior; then prepare cryo lift-strut/latch constraints and data-core spring/connector motion.
7. Data-core follow-up: improve shaft scattering, panel shadows, service-wall readability and modular repetition. See `production/scene04-review-005.md`. Consider true sloped keyway lead-ins and connector latch shell if the rear connector becomes a hero close-up; collision validation remains separate.
8. Hull-breach follow-up: optional integration of the small/medium/large tear presets into specific hull/corridor wall layouts, or additional sector-specific tear shapes; interactive/video grazing-angle inspection only if doubler or honeycomb seams become hero shots.
9. Wayfinding follow-up: optional continuous-stroke block-letter library or radius variants if hero placement requires them; current segmented text is validated as readable and correctly oriented.
10. Cryo follow-up: single-pod export/layout if needed plus production canopy lift-strut/latch kinematics; static gauge/valve/connector/latch detail is already present.
11. Docking/airlock follow-up: optional damage states for other modules or additional selective damage/collision treatment; plain/no-window and damaged/light-out corridor variants are already closed.
12. GF-731 hull follow-up: either wrap/extend the flat service-wall language into a curved fuselage shell or build neighboring hull modules so the wall does not remain a shot-specific slice.
13. Perform collision/traversability validation separately; Unity validation 007 was visual/import/hierarchy validation, not gameplay collision validation.
14. Optional interactive/video grazing-angle pass for adapter interfaces, damaged corridors, hull tear presets, the collar damage sector or the ring segment if any become hero camera routes.

## Validation habit

After changing any Sculta source, run:

```bash
tools/validate_sculta_assets.sh
```

Do not deliver assets that fail strict mode or show `WT` other than `ok` / `NM` above zero. Generated lint warnings about part intersections are currently documented in `production/asset-review-001.md` through `production/asset-review-031.md` and the Scene 04 warnings in `production/scene04-review-001.md` through `production/scene04-review-005.md`; the Unity close-up, interface, articulation, grazing-angle, adapter-closure, static-variant, hero-static-asset and reference-composition interpretations are in `production/unity-validation-001.md` through `production/unity-validation-012.md`.

## Important interaction rule

Sculta materials are preview/identification materials only. Final photorealism must come from Unity materials, decals, wear masks, lighting, volumetrics and physically correct scale. Do not use reference images as projected gameplay shortcuts.

The optional Reference-02 cinematic view now stages the existing native
cockpit in front of the tunnel while retaining the fixed mouth inspection
camera. See `production/asset-review-cloud-reference02-cinematic.md`.

The Ref02 optional cinematic composition uses the single-window inspection
variant and adjusted cockpit staging. The original canopy and mouth assets
remain available unchanged.

Reference-02's independent cinematic preview now includes a procedural distant
planet evaluated only on unobstructed rays; the master models and inspection
camera remain unchanged. See the cinematic review for comparison and limits.

The optional Ref02 cockpit composition now adds existing native GF-731
wall and Ghost Ring sector as exterior context, without changing the
shared masters or tunnel-only inspections.

Reference-02 cinematic V5 repositions the optional outer context and moves
the seated camera/cockpit pair closer to improve aperture dominance and
station silhouette continuity. Fixed inspection camera and masters retained.

Combined main integration and fresh native validation: `production/integration-review-2026-12-26.md`.
Fresh combined `main` (`85d281d`) Unity `6000.6.0f1` 7-runner serial validation and data-core articulation audit: `production/main-unity-validation-2026-12-26.md`.
Scene 02 refactor, `OrbitalBackdrop.cs` extraction, cloud-native tunnel/shoulder integration, pinned shared EVA hands, and shadow-atlas fix: `production/scene02-refactor-001.md`.
Unity shared-resource consolidation (`ValidationMaterials`, `ValidationVolumetrics`, `SharedEvaTools`, `ValidationSurface`/`ReferenceLookdev`/`ValidationUtility` extensions) and zero shadow-atlas warnings across Scenes `02`/`03`/`04`/`06`: `production/unity-refactor-002.md`.
Shared EVA assets (`eva_gloved_hand_open_right`, `eva_gloved_hand_grip_right`, `eva_tether_carabiner`, `eva_datapad`), `SemanticMaterialProfiles.cs`, `gf731_hull_shoulder_module` native `unwrap()` pilot, and Scene `01`/`02`/`03` integration (committed in `0b1ce12`): `production/shared-assets-and-uv-pilot-001.md`.
Parallel integration of Scenes `05`/`07`/`08`, shared-module upgrades, `scenes/*.env` manifests, and static architecture gate (`tools/check_shared_architecture.py`, uncommitted): `production/integration-scenes-05-07-08.md`.
