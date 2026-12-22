# Unity validation scaffold

This directory contains the reusable automation for the disposable Unity 6000.6.0f1 preview/validation project.

- `create_project.sh` creates or refreshes `build/unity-validation/DeepOrbitValidation`, copies the current `build/sculta/*.glb` validation inputs into `Assets/ValidationContent/GLB`, extracts the small local URP settings subset from the installed Unity Hub template into the disposable project, and writes `validation_assets.json` with hashes/hierarchy statistics.
- `run_validation.sh` launches Unity in `-batchmode` (intentionally without `-nographics`), runs `DeepOrbitValidation.ValidationRunner.RunValidation`, renders PNG screenshots to `build/unity-validation/screenshots`, and writes machine/human inspection artifacts to `build/unity-validation/reports`.
- `packages.manifest.json` pins `com.unity.cloud.gltfast` to `6.22.0` and URP to the editor-local `17.6.0`.
- `Editor/*.cs` is copied into the generated project; edit the authoritative copies here, not the generated copies.

Typical use:

```bash
tools/unity-validation/run_validation.sh
```

Use `tools/unity-validation/create_project.sh --clean` only when the disposable generated project must be rebuilt from scratch. Nothing under `build/unity-validation/` is authoritative or committed.
