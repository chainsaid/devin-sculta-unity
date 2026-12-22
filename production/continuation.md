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

The prompt now targets **Unity 6000.6.0f1** rather than Unreal Engine. Unity Hub and Unity `6000.6.0f1` are installed locally, so import/preview validation is possible when wanted. It is still not a blocker for modeling work.

When Unity preview or assembly validation is desired, the first tasks are:

1. Create or open an isolated Unity 6000.6.0f1 project.
2. Install Unity glTFast (`com.unity.cloud.gltfast`).
3. Import `build/sculta/unity_calibration_assembly.glb` before mass production.
4. Check meters, axis conversion, winding/normals, material slots, node hierarchy, pivots, collision and close-up shading.
5. Record corrected import settings in the project and in `production/machine-scan.md` or a new Unity calibration note.

Windows player/gameplay acceptance remains a later optional phase and cannot be claimed from macOS editor work alone.

## Immediate next independent work

These can continue without any engine work:

1. Drone follow-up: Unity pivot validation, per-pincer knuckle parenting if articulation requires it, plus body panel seams/hatch latch hardware in a later body-focused pass.
2. Data-core follow-up: Unity close-up review of connector gap/bearing cages/contact shadows; optional true sloped keyway lead-ins and connector latch shell if the rear connector becomes a hero close-up.
3. Hull-breach follow-up: Unity close-up review of doubler z-fighting, crimp/copper readability, honeycomb seating and foil scale; optional generalized small/medium/large non-circular tear presets.
4. Wayfinding follow-up: Unity close-up review of segmented small text, screw/washer z-fighting and curved-sheet shading; optional continuous-stroke block-letter library or radius variants if hero placement requires them.
5. Cryo follow-up: single-pod export/layout if needed, latch linkage, manifold gauge, valve packing and Unity close-up review.
6. Docking-tunnel follow-up: clamp pose/clearance test, light-out/damaged variants and Unity close-up intersection review.
7. Airlock-corridor follow-up: door-plus-modules tiling assembly, sparse placement validation for `airlock_corridor_connection_trim`, plain/no-window variant, full damaged/light-out module variant and Unity close-up review.
8. Tiling follow-up: Unity import of production GLBs at the validated pitches, plus a possible tunnel-to-corridor transition adapter.

## Validation habit

After changing any Sculta source, run:

```bash
tools/validate_sculta_assets.sh
```

Do not deliver assets that fail strict mode or show `WT` other than `ok` / `NM` above zero. Generated lint warnings about part intersections are currently documented in `production/asset-review-001.md` through `production/asset-review-014.md`; revisit them during Unity close-up import review.

## Important interaction rule

Sculta materials are preview/identification materials only. Final photorealism must come from Unity materials, decals, wear masks, lighting, volumetrics and physically correct scale. Do not use reference images as projected gameplay shortcuts.
