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
51. Reference-04 first-phase data-core cartridge, avionics bulkhead, machinery-shaft and floating-hardware assets: `production/scene04-review-001.md`.
52. Reference-04 second-phase cartridge/bulkhead geometric refinement and material readability pass: `production/scene04-review-002.md`.
53. Reference-04 third-phase abyss-ring, spool-deck, bulkhead and dynamic-range environment pass: `production/scene04-review-003.md`.
54. Reference-04 fourth-phase machinery service-wall, hanging-cable, shaft-haze and cyan/amber lighting convergence pass: `production/scene04-review-004.md`.
55. Reference-04 fifth-phase shared production EVA left-hand staging, grip integration, legacy-hand removal and 42 mm pull-handle sleeve adaptation: `production/scene04-review-005.md`.

Current Sculta masters:

- `assets/sculta/airlock_corridor_connection_trim.sculta`
- `assets/sculta/airlock_corridor_module.sculta`
- `assets/sculta/airlock_corridor_plain_variant.sculta`
- `assets/sculta/airlock_corridor_damaged_variant.sculta`
- `assets/sculta/airlock_door_corridor_adapter.sculta`
- `assets/sculta/tunnel_corridor_transition_adapter.sculta`
- `assets/sculta/airlock_pressure_door.sculta`
- `assets/sculta/avionics_bay_bulkhead.sculta`
- `assets/sculta/cargo_canister.sculta`
- `assets/sculta/cockpit_console_canopy.sculta`
- `assets/sculta/cockpit_canopy_service_kit.sculta`
- `assets/sculta/cryo_pod.sculta`
- `assets/sculta/data_core_rack.sculta`
- `assets/sculta/data_core_lock_variants.sculta`
- `assets/sculta/docking_tunnel_midsection.sculta`
- `assets/sculta/docking_tunnel_ring.sculta`
- `assets/sculta/docking_mouth_armor_collar.sculta`
- `assets/sculta/docking_tunnel_far_end_gate.sculta`
- `assets/sculta/docking_tunnel_service_dressing.sculta`
- `assets/sculta/docking_gate_downstream_bay.sculta`
- `assets/sculta/drone_workbench_kit.sculta`
- `assets/sculta/eva_service_platform.sculta`
- `assets/sculta/eva_tether_winch.sculta`
- `assets/sculta/gf731_wayfinding_kit.sculta`
- `assets/sculta/gf731_curved_wayfinding_variant.sculta`
- `assets/sculta/gf731_hull_service_wall.sculta`
- `assets/sculta/ghost_ring_exterior_segment.sculta`
- `assets/sculta/hull_breach_fragment_kit.sculta`
- `assets/sculta/hull_breach_noncircular_variant.sculta`
- `assets/sculta/hull_breach_tear_presets.sculta`
- `assets/sculta/machinery_shaft_abyss_ring.sculta`
- `assets/sculta/machinery_shaft_service_wall.sculta`
- `assets/sculta/machinery_shaft_spool_deck.sculta`
- `assets/sculta/pilot_station_crew.sculta`
- `assets/sculta/recovery_drone.sculta`
- `assets/sculta/scene04_floating_hardware.sculta`
- `assets/sculta/tiling_validation_assembly.sculta`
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

## Immediate next independent work

These can continue without blocking on further engine setup:

1. Reference integration follow-up: first establish a maintainable material/UV/roughness/normal/AO/mask validation pipeline instead of adding more one-off branches. For reference 02, continue production material wear/grime/decals, final lighting/atmosphere, irregular tunnel dressing, canopy/HUD/glass treatment, curved GF-731 fuselage context and higher-quality hand/cloth solutions. For reference 04, continue from `production/scene04-review-005.md`: true volumetric shaft scattering, shadow/AO-supported service-wall readability, broader luminous midtones, softer redistributed highlights and less modular repetition. The shared production EVA hand is now the required hand dependency; any future body/forearm continuation must not modify the shared hand masters, pose, mesh or materials.
2. Ring follow-up: extend the ghost-ring segment into adjacent segment interfaces or a larger partial arc, then add exterior tanks/antennae and denser interior deck/city layers only after the local construction language remains readable.
3. EVA/cargo follow-up: optional hand-authored sagging tether variants, cargo interior/latch-open states, or drone-grab contact staging; dynamic cable/constraint behavior remains outside the static Sculta masters.
4. Workbench follow-up: optional tool-wall/pegboard, viewport bulkhead, cloth rag or additional drone-open-shell staging around the existing bench kit; organic cloth/wire dynamics remain downstream.
5. Articulation follow-up: encode production telescoping constraints for drone leg hydraulics and docking clamp barrel/rod/hose behavior; then prepare cryo lift-strut/latch constraints and data-core spring/connector motion.
6. Data-core follow-up: optional true sloped keyway lead-ins and connector latch shell if the rear connector becomes a hero close-up; collision validation remains separate.
7. Hull-breach follow-up: optional integration of the small/medium/large tear presets into specific hull/corridor wall layouts, or additional sector-specific tear shapes; interactive/video grazing-angle inspection only if doubler or honeycomb seams become hero shots.
8. Wayfinding follow-up: optional continuous-stroke block-letter library or radius variants if hero placement requires them; current segmented text is validated as readable and correctly oriented.
9. Cryo follow-up: single-pod export/layout if needed plus production canopy lift-strut/latch kinematics; static gauge/valve/connector/latch detail is already present.
10. Docking/airlock follow-up: optional damage states for other modules or additional selective damage/collision treatment; plain/no-window and damaged/light-out corridor variants are already closed.
11. GF-731 hull follow-up: either wrap/extend the flat service-wall language into a curved fuselage shell or build neighboring hull modules so the wall does not remain a shot-specific slice.
12. Perform collision/traversability validation separately; Unity validation 007 was visual/import/hierarchy validation, not gameplay collision validation.
13. Optional interactive/video grazing-angle pass for adapter interfaces, damaged corridors, hull tear presets, the collar damage sector or the ring segment if any become hero camera routes.

## Validation habit

After changing any Sculta source, run:

```bash
tools/validate_sculta_assets.sh
```

Do not deliver assets that fail strict mode or show `WT` other than `ok` / `NM` above zero. Generated lint warnings about part intersections are currently documented in `production/asset-review-001.md` through `production/asset-review-031.md` and the Scene 04 warnings in `production/scene04-review-001.md` through `production/scene04-review-005.md`; the Unity close-up, interface, articulation, grazing-angle, adapter-closure, static-variant, hero-static-asset and reference-composition interpretations are in `production/unity-validation-001.md` through `production/unity-validation-012.md`.

## Important interaction rule

Sculta materials are preview/identification materials only. Final photorealism must come from Unity materials, decals, wear masks, lighting, volumetrics and physically correct scale. Do not use reference images as projected gameplay shortcuts.
