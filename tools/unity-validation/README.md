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

## Shared reference rendering

Run the same-angle views sequentially. They use one generated Unity project.
Run the common validation first if you want to keep all images in one directory.

```bash
tools/validate_sculta_assets.sh
tools/unity-validation/run_validation.sh
for scene in 02 03 04 05 06 07 08; do
  tools/unity-validation/run_reference_same_angle.sh "$scene" || exit 1
done
```

The original per-scene commands remain available (`run_reference0{2..8}_same_angle.sh`). Each calls `run_reference_same_angle.sh`, which loads `tools/unity-validation/scenes/scene_XX.env` (`WORD` and `MESHES` outside the common manifest). Scene 02 builds
`build/reference02_tunnel/reference02_tunnel.glb` and copies
`gf731_hull_shoulder_module.glb`; Scene 04 retains its automatic strict rebuild.
All seven scenes stage the pinned shared EVA hand kit last. Run `python3 tools/check_shared_architecture.py` to verify manifest/wrapper parity and shared-module rules.

### Where to put changes

| Component | Responsibility |
| --- | --- |
| `ReferenceShot` | Batch entry, camera setup and diagnostic views. `Run` saves the scene. `RunLookdev` renders standalone previews. Diagnostics restore the previous camera pose and field of view. |
| `ValidationUtility` | Synchronous GLB loading, hierarchy selection, renderer bounds, lights, base materials and PNG capture. |
| `ReferenceLookdev` | ACES, bloom, film grain, vignette and HDR cubemap generation. Scenes supply grading values and a function that samples the environment by direction. |
| `BoxProjection` | Reuse one local projection cache per scene, keyed by source mesh and UV scale. Use `ApplyWorld` for continuous surfaces across modules. It creates a separate mesh per renderer. |
| `OrbitalBackdrop` | Shared procedural starfield dome, sunlit curved Earth sphere (`CreateEarthWithAtmosphere`), and night Earth with city lights/emerald aurora/horizon flare (`CreateNightEarthWithAurora`) using dual-layer Rayleigh Fresnel shells (`Hidden/DeepOrbit/*`). |
| `ValidationMaterials` | Shared procedural PBR material-class maps (quilted pads, scratched steel, worn enamel, painted metal, brushed metal, weathered paint, woven canvas, grime drips, crinkled foil normal, wet concrete, night Earth city lights). |
| `ValidationVolumetrics` | Shared `DeepOrbit/VolumetricBeam` shader, open cone meshes, beam ribbons, lens flares, haze cards, sun-shaft slices and dust motes. |
| `SharedEvaTools` | Reusable rigid mounts combining pinned `SharedEvaHands`, pose variants (`MountHandPose`), cross-scene Sculta tools (`MountTacticalFlashlight`, `MountRailTether`, `MountDatapad` with procedural orbital schematic UI). |
| `SemanticMaterialProfiles` | Explicit `(assetKey, materialName)` semantic PBR applicator (9 classes including `Foil`, `Glass`, `Insulation`) with `RegisterAsset`/`ApplyWithTable`, preserving native Sculta `TEXCOORD_0` + `TANGENT` with seamless non-paneled paint wear and `BoxProjection` fallback. |
| `ValidationSurface` | Material setup, base color/metallic/smoothness/emissive/glTF texture binding, transparent material builders, deterministic variation and height-to-normal baking. Airlock maps need `xInAlpha: true`. |
| `ValidationMapMath` | Existing tileable noise, lattice hash and smooth transitions. This file also ships in the pinned hand kit. |

All four reference scenes (`02`, `03`, `04`, `06`) now run with zero URP additional-light shadow-atlas reduction warnings.

For isolated lookdev of the newly authored shared EVA hand poses, tether carabiner, datapad, and native-UV `SemanticMaterialProfiles` pilot (`gf731_hull_shoulder_module`), run:

```bash
tools/unity-validation/run_shared_props_lookdev.sh
```

This writes `shared_props_{hand_open_right,hand_grip_right,tether_carabiner,datapad,semantic_uv_pilot}.png` under `build/unity-validation/screenshots/`.

Keep composition, prop placement, material classification, lighting positions and
scene-specific shading in the scene files. To check a refactor, back up the PNGs
outside `screenshots/`, rerun the same views and compare decoded RGB pixels at
the original dimensions. Small per-run rendering differences can change PNG bytes.

## Shared EVA hands

The hand kit is maintained on `modeling/ghost-ring`. Scene branches consume one
pinned release. Keep scene-specific transforms, lights, props and camera setup
in the scene. Do not fork the hand meshes, joints, UVs, material definitions or
loader. Ask the owner for another pose or surface change.

### Consumer setup

Scenes 02, 03, 04 and 06 share one `EVA_REV` in `run_reference_same_angle.sh`.
The runner stages the kit last, after copying scene-specific meshes. Fetch the
release with `git fetch origin modeling/ghost-ring` if the commit is missing.
When extending the shared map helpers, account for the staged copy of
`ValidationMapMath.cs` that Unity compiles in these three scenes.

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
