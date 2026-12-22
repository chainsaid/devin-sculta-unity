# Deep Orbit continuation notes

Last updated: 2026-12-23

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

Current Sculta masters:

- `assets/sculta/airlock_corridor_connection_trim.sculta`
- `assets/sculta/airlock_corridor_module.sculta`
- `assets/sculta/airlock_pressure_door.sculta`
- `assets/sculta/cryo_pod.sculta`
- `assets/sculta/data_core_rack.sculta`
- `assets/sculta/data_core_lock_variants.sculta`
- `assets/sculta/docking_tunnel_midsection.sculta`
- `assets/sculta/docking_tunnel_ring.sculta`
- `assets/sculta/eva_service_platform.sculta`
- `assets/sculta/gf731_wayfinding_kit.sculta`
- `assets/sculta/gf731_curved_wayfinding_variant.sculta`
- `assets/sculta/hull_breach_fragment_kit.sculta`
- `assets/sculta/hull_breach_noncircular_variant.sculta`
- `assets/sculta/recovery_drone.sculta`
- `assets/sculta/tiling_validation_assembly.sculta`
- `assets/sculta/unity_calibration_assembly.sculta`

Generated GLB/PNG/log artifacts are disposable under ignored `build/sculta/`.

## Engine status

The prompt now targets **Unity 6000.6.0f1** rather than Unreal Engine. Unity Hub and Unity `6000.6.0f1` are installed locally. The first reusable Unity validation scaffold now exists in `tools/unity-validation/`; it creates the disposable project in ignored `build/unity-validation/`, pins glTFast `6.22.0` and URP `17.6.0`, imports the current GLB batch through the editor importer, builds tiling/hero scenes and renders screenshots.

The first rendered validation pass is documented in `production/unity-validation-001.md`. Key results: calibration pivots pass after accounting for glTFast X-handedness conversion, all 14 batch assets import with zero missing materials/shaders/scripts, production corridor and docking tiling read cleanly, wayfinding text faces the correct Unity `+Z` side without visible mirroring, and no z-fighting is confirmed in the final still set. No immediate Sculta source correction was required.

The second rendered validation pass is documented in `production/unity-validation-002.md`. Key results: all 16 current GLBs import successfully, 26 scenes and 90 final screenshots completed, the missing pressure-door/EVA-platform assets are validated, door/corridor and tunnel/corridor interfaces are measured numerically, temporary articulation pivots are audited, and no z-fighting is confirmed or suspected in the final grazing-angle still set. The pressure door is centered and flush-capable but not directly plug-compatible because its threshold overlaps the corridor threshold by 17.5 mm in the renderer-bounds proxy while the apertures differ; a dedicated tunnel-to-corridor transition adapter is definitely required. No `.sculta` source was edited.

Windows player/gameplay acceptance remains a later optional phase and cannot be claimed from macOS editor work alone. Unity visual/import validation likewise does not replace later collision, articulation, lighting or interactive grazing-angle checks.

## Immediate next independent work

These can continue without blocking on further engine setup:

1. Design a production pressure-door/corridor threshold-head-frame adapter or deliberately revise the interface; do not simply translate the door, because validation 002 measured a 17.5 mm renderer-bounds threshold overlap under a flush structural frame placement.
2. Design the required circular-to-rectangular tunnel/corridor transition adapter; validation 002 measured a 1.134 m floor/step tradeoff and a 6.3821 clear-section ratio, so direct abutment is not viable.
3. Articulation follow-up: prepare production rigs or source hierarchies for drone pincer tips/knuckles, docking clamp shear-pin/hydraulic linkage, cryo lift-strut constraints and data-core spring/connector motion.
4. Data-core follow-up: optional true sloped keyway lead-ins and connector latch shell if the rear connector becomes a hero close-up; collision validation remains separate.
5. Hull-breach follow-up: optional generalized small/medium/large non-circular tear presets; interactive/video grazing-angle inspection only if doubler or honeycomb seams become hero shots.
6. Wayfinding follow-up: optional continuous-stroke block-letter library or radius variants if hero placement requires them; current segmented text is validated as readable and correctly oriented.
7. Cryo follow-up: single-pod export/layout if needed, latch linkage, manifold gauge and valve packing; investigate the small rotated-instance bounds delta only if precise rotated-part bounds matter.
8. Docking/airlock follow-up: plain/no-window corridor variant, full damaged/light-out module variant and selective damage/collision pass.
9. Perform collision/traversability validation separately; Unity validation 002 was visual/import/interface/temporary-pose validation, not gameplay collision validation.

## Validation habit

After changing any Sculta source, run:

```bash
tools/validate_sculta_assets.sh
```

Do not deliver assets that fail strict mode or show `WT` other than `ok` / `NM` above zero. Generated lint warnings about part intersections are currently documented in `production/asset-review-001.md` through `production/asset-review-019.md`; the Unity close-up, interface, articulation and grazing-angle interpretations are in `production/unity-validation-001.md` and `production/unity-validation-002.md`.

## Important interaction rule

Sculta materials are preview/identification materials only. Final photorealism must come from Unity materials, decals, wear masks, lighting, volumetrics and physically correct scale. Do not use reference images as projected gameplay shortcuts.
