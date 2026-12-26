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

## Shared EVA hands

The hand kit is maintained on `modeling/ghost-ring`. Scene branches consume one
pinned release. Keep scene-specific transforms, lights, props and camera setup
in the scene. Do not fork the hand meshes, joints, UVs, material definitions or
loader. Ask the owner for another pose or surface change.

### Consumer setup

Fetch the release once with `git fetch origin modeling/ghost-ring` if the
commit is missing. In a scene's Bash runner with `set -euo pipefail`, immediately
after `create_project.sh` and before launching Unity, use the following commands.

```bash
EVA_REV=09c8e545bb031ec068369f78db53167bef3a6134
git -C "$ROOT" show "${EVA_REV}:tools/unity-validation/stage_eva_hands.sh" | bash -s -- "$ROOT" "$EVA_REV"
```

The script uses the local Git object store. It extracts only the pair of Sculta
masters, the two geometry checks and the four editor dependencies to a temporary
directory under `build/`. Both exports must pass strict validation and the grip
check before the script stages the GLBs and editor files. No branch switch,
source checkout, shared working directory or Ghost Ring camera is required.
Use the full reviewed commit ID for the script and its inputs. Do not pipe
a moving remote branch into the shell.

### Scene placement

After the project refresh, use one `DeepOrbitValidation.SharedEvaHands` instance
per scene. Pass an unscaled parent, world-space metres and a world rotation.

```csharp
var hands = new SharedEvaHands();
var left = hands.AtGrip(EvaHand.Left, platform, barCenter, barRotation);
var right = hands.AtWrist(EvaHand.Right, rig, wristPosition, wristRotation);
```

Each call returns a new hand instance. Local +X follows the cylinder, +Y is the
back of the glove and +Z points from wrist toward fingers. The wrist origin is
the centre of the blue coupling. `AtGrip` compensates for the rotated wrist to
grip offset. `AtWrist` uses the wrist directly. The left power grip is fitted to
a 42 mm bar. The right tool grip is fitted to a 38 mm barrel with the index
extended. Align the tool and the hand as rigid objects. Keep scene-wide
material replacement passes off the returned hierarchy.

### Owner validation

Run `tools/validate_sculta_assets.sh` after any master edit. Run
`tools/unity-validation/run_eva_hand_lookdev.sh` for the eight isolated views
and `tools/unity-validation/run_ghost_ring_lookdev.sh` for a world-space
placement on the actual platform. These owner runners stage local sources.
The new composition is `ghost_ring_unity_ref01_eva.png`. The original
`ghost_ring_unity_ref01_framing.png` remains the background control.
