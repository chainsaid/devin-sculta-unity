# Unity validation scaffold

This directory contains the reusable automation for the disposable Unity 6000.6.0f1 preview/validation project.

- `create_project.sh` creates or refreshes `build/unity-validation/DeepOrbitValidation`, copies the current `build/sculta/*.glb` validation inputs into `Assets/ValidationContent/GLB`, extracts the small local URP settings subset from the installed Unity Hub template into the disposable project, and writes `validation_assets.json` with hashes/hierarchy statistics.
- `run_validation.sh` launches Unity in `-batchmode` (intentionally without `-nographics`), runs `DeepOrbitValidation.ValidationRunner.RunValidation`, deletes stale top-level PNGs from `build/unity-validation/screenshots`, renders the fresh PNG set there, and writes machine/human inspection artifacts to `build/unity-validation/reports`.
- `packages.manifest.json` pins `com.unity.cloud.gltfast` to `6.22.0` and URP to the editor-local `17.6.0`.
- `Editor/*.cs` is copied into the generated project; edit the authoritative copies here, not the generated copies.

Current validation coverage includes:

- GLB copy/hash/import, axis-sized bounds, hierarchy, renderer/material/shader/script and pivot-presence summaries;
- calibration and production/simplified tiling assemblies;
- measured pressure-door-plus-corridor interface assembly;
- circular-docking-tunnel to rectangular-corridor transition analysis proxy;
- temporary articulation/pivot poses for drone pincers, docking clamp hardware, cryo canopy hardware and the data-core cartridge/service lock;
- low-grazing-angle stills for hull, trim and wayfinding layer stacks;
- numerical measurement and articulation records in `validation-report.json`;
- a diagnostic-only Unity-mesh-space triangle-winding/authored-normal consistency report.

The winding metric is not an absolute outward-normal proof and should not be treated as a stand-alone pass/fail criterion. Interface and articulation scenes are validation proxies, not production adapters or animation rigs.

Typical use:

```bash
tools/unity-validation/run_validation.sh
```

Use `tools/unity-validation/create_project.sh --clean` only when the disposable generated project must be rebuilt from scratch. Nothing under `build/unity-validation/` is authoritative or committed.
