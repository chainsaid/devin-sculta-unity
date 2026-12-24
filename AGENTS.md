# Agent notes

These notes are the operating manual for agents or developers continuing this repository. Read them before making changes.

## Project intent

- This is a **modeling-first Deep Orbit asset-production repository**, not a complete game project. The user does not plan to build the full game at this stage.
- The original `DeepOrbit-Prompt.md` still defines the visual target. It explicitly makes photorealism the primary objective and says Unity materials, decals, wear masks and lighting are the final appearance. Therefore **material/lookdev validation is allowed and expected** when it helps evaluate or improve the assets. Do not use “modeling-only” as a reason to refuse material, texture, lighting or reflection work.
- Use Sculta as the exclusive external modeling tool for original hard-surface geometry. Do not install or use Blender or Blender-only conversion dependencies.
- Unity 6000.6.0f1 is the preferred downstream preview/assembly/lookdev validation target. Unity validation is not gameplay, collision, final rendering or Windows-player acceptance proof.

## Handoff reading order

Do not treat `README.md` as the current production state; it mostly preserves the original prompt. Read in this order:

1. `AGENTS.md` — this file.
2. `production/continuation.md` — current production state and next work.
3. `production/asset-review-031.md` — latest reference-02 production/asset review at the time of writing.
4. `production/unity-validation-012.md` — latest Unity validation review at the time of writing.
5. `production/sculta-pipeline.md` — Sculta authoring and validation pipeline.
6. `tools/unity-validation/README.md` — Unity validation harness usage.
7. `DeepOrbit-Prompt.md` and `references/` — original visual targets and long-term quality bar.

## Repository layout

| Path | Meaning |
|---|---|
| `assets/sculta/` | Authoritative editable `.sculta` masters. There are 33 at the time of writing. |
| `references/` | Eight visual target images. Keep originals unchanged. |
| `production/` | Human production notes, asset reviews, Unity validation reviews and continuation state. |
| `tools/` | Authoritative validation/inspection scripts. |
| `tools/unity-validation/Editor/` | Authoritative Unity editor validation code copied into the generated validation project. |
| `build/` | Generated local artifacts only. Ignored by git; never authoritative. |

Important generated paths include `build/sculta/`, `build/unity-validation/DeepOrbitValidation/`, screenshots, logs and reports. They are reproducible outputs, not source. A fresh clone will not contain them.

## Required environment

- `sculta` CLI available on `PATH`.
- Python 3.
- bash.
- Unity `6000.6.0f1`.
- Unity glTFast package support; the validation project pins package versions through `tools/unity-validation/packages.manifest.json`.

The Unity scripts default to this macOS editor path:

```text
/Applications/Unity/Hub/Editor/6000.6.0f1/Unity.app/Contents/MacOS/Unity
```

If Unity is elsewhere, set:

```bash
export UNITY_EDITOR=/path/to/Unity
```

On non-macOS systems, preserve the batchmode method and adjust the executable path rather than silently substituting another Unity version.

## Validation commands

After editing any `assets/sculta/*.sculta` source, always run:

```bash
tools/validate_sculta_assets.sh
```

Strict output must remain:

```text
WT=ok
NM=0
```

Do not deliver assets that fail strict mode. Intersection/critique warnings may be acceptable only when already documented as intentional hard-surface embedding in the relevant `production/asset-review-*.md` files.

For the repeatable reference-02 composition render, run:

```bash
tools/unity-validation/run_reference02_same_angle.sh
```

The output is:

```text
build/unity-validation/screenshots/reference02_same_angle.png
```

For full Unity import/composition validation, run:

```bash
tools/unity-validation/run_validation.sh
```

The machine report is:

```text
build/unity-validation/reports/validation-report.json
```

As of the 2026-12-24 sixth-phase baseline, full validation passed with 33 assets, 42 scenes, 178 screenshots, zero missing materials/shaders/scripts, zero material-slot mismatches and zero winding failures. Treat that as a dated baseline, not a permanent guarantee; check `production/continuation.md` for the latest state.

## Editing rules

- Edit authoritative files only:
  - `.sculta` masters in `assets/sculta/`;
  - validation scripts in `tools/`;
  - Unity validation editor code in `tools/unity-validation/Editor/`.
- Never edit generated copies under `build/unity-validation/DeepOrbitValidation/`; they are overwritten.
- Do not commit `build/`, Unity cache/output, screenshots, generated GLBs or logs.
- Keep Sculta sources parametric, dimensioned and modular.
- Sculta materials are preview/identification materials only. Final surface quality must come from Unity materials, decals, wear masks, lighting and physically correct scale.
- Do not project reference images, use screenshots as the environment or otherwise fake playable/detail evidence.
- Do not continue stacking ad-hoc noise or one-off material tweaks into `ReferenceTwoSameAngleShot.cs`. The next material work should first establish a maintainable validation material pipeline.
- For cloth, rigged hands, organic forms, flexible cables or complex damage beyond credible Sculta authoring, the original prompt permits Unity-native solutions, appropriately licensed Unity-ready assets, procedural materials/decals or deliberate simplification. Document substitutions and licensing.

## Current priorities

Check `production/continuation.md` first; it is the live list. At the time of writing, the highest-value next work is:

1. Establish a maintainable material/lookdev validation pipeline:
   - determine whether Sculta/glTF can carry authored UVs;
   - otherwise choose validation-side UV, triplanar/world-space, trim-sheet, decal or procedural-mask routes;
   - define material classes for painted metal, bare metal, anodized fittings, polymer/rubber, fabric, glass, foil and insulation;
   - refactor temporary reference-02 material logic into reusable validation components.
2. Continue reference-02 visual convergence:
   - real canopy glass/reflection treatment;
   - curved GF-731 hull/fuselage context;
   - less repetitive tunnel lighting and dressing;
   - better grime/roughness/edge wear;
   - better Earth atmosphere/cloud layering.
3. Fill remaining geometric gaps:
   - neighboring GF-731 hull modules;
   - irregular tunnel side bays/damage/cable bundles/platforms;
   - denser exterior station/debris construction.
4. Generalize successful material/validation methods back to the other assets.

## Git workflow

- Commit coherent checkpoints locally when work is completed.
- Do not push unless the user explicitly says push/推送.
- Do not rewrite, squash or force-push existing history unless the user explicitly asks.
- Do not commit generated artifacts.
- On this machine the GitHub remote may use an SSH host alias such as `github-chainsaid`; do not change remote authentication unless the user asks.

## Completion checklist for visual/asset work

Before claiming a checkpoint complete:

1. Run the relevant strict Sculta validation and/or Unity validation command.
2. Inspect the actual rendered screenshot, not only logs or numerical reports.
3. Compare against the relevant reference image at comparable framing.
4. Record important failures, reversions and substitutions in `production/`.
5. Update `production/continuation.md` when the production state or next priorities change.
