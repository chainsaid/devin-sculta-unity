# Deep Orbit continuation notes

Last updated: 2026-12-22

## Current production state

The prompt has been adapted to a **Sculta-only external modeling pipeline**; Blender must not be installed or used. Local production has started on macOS despite the UE/Windows blocker.

Completed locally:

1. Machine/environment scan: `production/machine-scan.md`.
2. Eight-image reference breakdown: `production/reference-breakdown.md`.
3. Sculta pipeline rules: `production/sculta-pipeline.md`.
4. First strict-validated hard-surface batch: `production/asset-review-001.md`.
5. Reproducible validation script: `tools/validate_sculta_assets.sh`.

Current Sculta masters:

- `assets/sculta/airlock_pressure_door.sculta`
- `assets/sculta/eva_service_platform.sculta`
- `assets/sculta/data_core_rack.sculta`
- `assets/sculta/ue_calibration_assembly.sculta`

Generated GLB/PNG/log artifacts are disposable under ignored `build/sculta/`.

## Hard blocker

This machine is macOS and has no detected Epic/UE installation. The target remains **Windows + Unreal Engine 5.9**. Do not claim editor, PIE, rendering, gameplay, performance or packaging verification until a real Windows UE 5.9 machine/session is available.

When UE access exists, the first tasks are:

1. Verify actual UE 5.9 build, GPU, rendering backend and active device.
2. Create isolated UE project `DeepOrbit` on the Windows machine.
3. Import `build/sculta/ue_calibration_assembly.glb` before any mass production.
4. Check meters, axis conversion, winding/normals, material slots, node hierarchy, pivots, collision and close-up shading.
5. Record corrected import settings in the project and in `production/machine-scan.md` or a new UE calibration note.

## Immediate next independent work

These can continue without UE:

1. `recovery_drone` hero asset: separable shell, hatch, lamps, limbs, claws, upgrade bay.
2. `cryo_pod` hero asset: hard shell, canopy frame, hinge, base machinery, frost-ready material slots.
3. Docking tunnel ring module: repeated structural ring, rails, lights, damaged insulation attachment points.
4. Airlock corridor continuation modules and floor/ceiling grates.
5. Data-core refinement: rear connector, locking solenoid, richer circuit layering.
6. Hull breach structural fragment kit: outer skin, honeycomb core, frame pieces, cable attachment points.
7. Wayfinding system plan for GF-731 labels, compartment codes, warning triangles, arrows and stencil hierarchy.

## Validation habit

After changing any Sculta source, run:

```bash
tools/validate_sculta_assets.sh
```

Do not deliver assets that fail strict mode or show `WT` other than `ok` / `NM` above zero. Generated lint warnings about part intersections are currently documented in `production/asset-review-001.md`; revisit them during UE close-up import review.

## Important interaction rule

Sculta materials are preview/identification materials only. Final photorealism must come from UE materials, decals, wear masks, lighting, volumetrics and physically correct scale. Do not use reference images as projected gameplay shortcuts.
