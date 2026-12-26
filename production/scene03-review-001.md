# Scene 03 (Crew Airlock) — Asset & Lookdev Checkpoint Review 001

- **Date:** 2026-12-26
- **Branch:** `modeling/scene-03-crew-airlock`
- **Reference target:** `references/03-Crew-Airlock.png` (`1672 × 941`, `2,694,329` bytes)
- **Final same-angle render:** `build/unity-validation/screenshots/reference03_same_angle.png` (`1600 × 900`, `1,821,962` bytes)
- **Diagnostic renders:** `reference03_diag_door_lockers.png`, `reference03_diag_viewports_props.png`, `reference03_diag_glove_closeup.png`, `reference03_diag_corridor_reverse.png`

## Environment & Reproducible Commands

| Item | Value |
|---|---|
| Sculta CLI | `sculta 0.4.7` (exclusive external hard-surface modeling tool; no Blender) |
| Unity Editor | `6000.6.0f1` (`/Applications/Unity/Hub/Editor/6000.6.0f1/Unity.app/Contents/MacOS/Unity` or `UNITY_EDITOR`) |
| Render Pipeline | Universal Render Pipeline `17.6.0` (`PC_RPAsset`, Linear color space, PC quality level) |
| glTF Importer | `com.unity.cloud.gltfast` `6.22.0` |
| Validation Project | Disposable `build/unity-validation/DeepOrbitValidation` (gitignored, never edited directly) |

Reproduce from a clean clone:

```bash
tools/validate_sculta_assets.sh
tools/unity-validation/run_reference03_same_angle.sh
```

Note: `build/` is gitignored, so `tools/validate_sculta_assets.sh` must be run before `run_reference03_same_angle.sh`. To avoid cross-branch merge conflicts, `tools/unity-validation/run_reference03_same_angle.sh` copies only the 4 newly authored Scene 03 GLBs (`crew_airlock_vestibule_bay.glb`, `crew_locker_bank.glb`, `crew_viewport_bay_frame.glb`, `crew_zero_g_props_kit.glb`) directly into `$PROJECT/Assets/ValidationContent/GLB/`.

## Cross-Branch Safety Verification

The following shared files were **NOT** modified:

- `tools/unity-validation/create_project.sh`
- `tools/unity-validation/Editor/ValidationRunner.cs`
- `production/continuation.md`
- `build/unity-validation/DeepOrbitValidation/` (generated output only)

## Audit of Existing Airlock & Corridor Sculta Assets vs. `references/03-Crew-Airlock.png`

| Existing Asset | Role in Scene 03 | Audit Finding |
|---|---|---|
| `airlock_corridor_module.sculta` | Receding corridor bays 0–2, 4, 6 | Strong nested rounded-square frame language, open grating, and right window cutouts (`1.24 × 2.10 m`, `1.20 m` pitch, grate datum `Z = 0.116 m`). Default red frame squares & bright warm ceiling lamps are repetitive when tiled; Scene 03 harness suppresses redundant corridor red lenses and dims near ceiling lamps so the hero beacon dominates. |
| `airlock_corridor_plain_variant.sculta` | Bays 3, 7 | Provides solid no-window cadence breaks behind the mid-corridor door. |
| `airlock_corridor_damaged_variant.sculta` | Bay 5 | Adds subtle asymmetric damage depth downrange. |
| `airlock_corridor_connection_trim.sculta` | Joint collars (`Z = 1.80, 4.20, 6.82`) | Breaks visual tiling pitch cleanly between corridor modules. |
| `airlock_pressure_door.sculta` | Mid-corridor open door (`Z = 5.51`, swung `+82°`) | Good mid-distance silhouette, but contains a rectangular door window and locking wheel that differ from the thick windowless rounded-corner hero pressure door in `references/03-Crew-Airlock.png`. |
| `airlock_door_corridor_adapter.sculta` | Mid-corridor adapter (`Z = 5.40`) | Correctly bridges corridor-to-door aperture step. |
| `gf731_wayfinding_kit.sculta` | Extracted `warning_plate` & `compartment_a07` | Provides physical raised triangular warning sign and compartment code without decal hacks. |
| `gf731_curved_wayfinding_variant.sculta` | Audited (not placed in vestibule) | Curved EXIT plaque retained for corridor curves; not needed in the flat bulkhead frame of shot 03. |
| `pilot_station_crew.sculta` | Audited (not reused for Scene 03 hand) | Seated mitten-style joystick-grip gloves are too rigid/closed for the reaching open-finger hero hand in shot 03. |

**Gaps identified against `references/03-Crew-Airlock.png`:** no wider canted-wall foreground vestibule bay, no hero thick windowless rounded-corner pressure door leaf with locking dogs and caged red emergency beacon, no left-wall 3-column crew locker bank with louver vents and top stowage packs, no deep recessed oblong right-wall viewport bay frames with sun-entry coaming, and no hard-surface zero-G props (mug, hex pencil, red duffel proxy, clipboard, carabiner/tool).

## New Modular Parametric Sculta Assets (All `WT=ok`, `NM=0`)

All 4 assets are authored in meters, Z-up, with `Quaternion.Euler(0, 180, 0)` Unity instantiation mapping Sculta `(sx, sy, sz)` 1:1 to Unity `(sx, sz, sy)`.

| Asset | `validate_sculta_assets.sh` | GLB Size (`X × Y × Z`, m) | Nodes / Mesh Nodes / Meshes | Materials | Duplicate Materials |
|---|---|---:|---:|---:|---|
| `assets/sculta/crew_airlock_vestibule_bay.sculta` | `OK` (`WT=ok`, `NM=0`, 49 parts, 96 insts) | `2.580 × 2.700 × 3.380` | `167 / 145 / 69` | `36` | `none` |
| `assets/sculta/crew_locker_bank.sculta` | `OK` (`WT=ok`, `NM=0`, 25 parts, 31 insts) | `0.363 × 2.066 × 1.560` | `64 / 56 / 30` | `8` | `none` |
| `assets/sculta/crew_viewport_bay_frame.sculta` | `OK` (`WT=ok`, `NM=0`, 6 parts, 18 insts) | `0.236 × 0.380 × 0.840` | `30 / 24 / 8` | `6` | `none` |
| `assets/sculta/crew_zero_g_props_kit.sculta` | `OK` (`WT=ok`, `NM=0`, 23 parts, 4 insts) | `0.964 × 0.291 × 0.715` | `33 / 27 / 25` | `18` | `none` |

All **37** `.sculta` masters in `assets/sculta/` pass `tools/validate_sculta_assets.sh` with exit code `0`, `WT=ok`, and `NM=0` (standard intentional hard-surface embedding `PART_INTERSECTION` / `EXTREME_ASPECT` / `THIN_WALL` lint warnings are expected on nested hardware, conduits, and grates).

### Sculta Inspection Fixes Applied Before Unity Lookdev

- **`def` macro syntax:** collapsed multi-line macro signatures onto the `=` line where required by Sculta `0.4.7`.
- **`crew_locker_bank.sculta`:** reordered `rot(0, -18, 0) | move(...)` on door louver slats so slats sit flush inside each door instead of orbiting the world origin.
- **`crew_zero_g_props_kit.sculta`:** rotated `carabiner_ring` vertically (`rot(90, 0, 0)`) and replaced clamped boxy duffel straps with rounded `pipe(...)` compression bands hugging the duffel barrel snugly.
- **Material consolidation:** unified `metallic`/`roughness` constants per material name across all 4 scripts so `tools/inspect_sculta_glb.py` exits `0` with `duplicate materials: none`.

## Honest Disclosure of Unity-Native Procedural Substitutions

Per `AGENTS.md`, soft/organic forms, cloth/paper curl, liquid droplets, volumetric rays, and lookdev shaders outside credible Sculta authoring are implemented procedurally inside `tools/unity-validation/Editor/ReferenceThreeSameAngleShot.cs`. **Zero reference images are projected or sampled anywhere in the scene.**

| Element | Substitution Method | Limitation vs. Production Target |
|---|---|---|
| Reaching right EVA gloved hand & forearm sleeve | Procedural lofted pleated sleeve, hollow torus cobalt wrist lock ring + 10 radial clamp lugs, hollow orange stripe, continuous lofted palm & 5 closed-dome curved fingers with tucked matte-graphite inner distal pads | Static unrigged pose; lacks sculpted leather wrinkles, knuckle bellows, stitching geometry, and anatomical IK thumb webbing |
| Floating curved family photograph | `18 × 14` bicubic-curled double-sided mesh + original `512 × 384` procedural warm-lit Kodachrome portrait texture | Painterly impressionistic faces only; not a real photographic portrait or scanned print |
| Lower-left ring-ship schematic & drifting notes | Curved double-sided sheets + procedural grid/concentric ring/stain textures | Simplified geometric blueprint lines rather than dense legible engineering typography |
| Left locker pinned drawing & card | Flat quads + procedural crayon-rocket / card textures | Lacks tape strips, curled corners, and realistic hand-drawn detail |
| Right-wall utility pouch | Capsule + flap + strap primitives with procedural subtle canvas texture | Hard proxy silhouette; no real cloth folds or zipper teeth |
| Spilled coffee stream | 24 glossy amber-brown scaled sphere droplets exiting the mug mouth | Stylized static zero-G chain; no fluid metaball meniscus or surface tension refraction |
| Volumetric sun shafts & dust motes | 6 nested additive quad slices per aperture extruded along `SunTravelDir` + small unlit sphere specks | Analytical layered cards rather than raymarched frosted-air scattering |
| Surface PBR textures & reflections | Box-projected UVs + procedural `512/256` albedo, Metal-safe `R+A`-packed normal maps, metallic/smoothness maps, and a `128×128` procedural interior reflection cubemap | Preview-level procedural material classes (no authored UVs, decals, AO maps, or baked GI/probe bounce) |
| Far-end corridor destination | Quad with procedural radial-vignetted warm passage texture | Placeholder vanishing-point backdrop rather than a full downstream room |

## Visual Iteration Record (6 Unity Passes)

1. **Pass 1 (`1m18s`, after fixing one obsolete `GetInstanceID()` call):** Established overall tilted zero-G framing (`FOV 59°`, `+20–22°` CCW roll), vestibule geometry, bolted viewport frames, sun shafts, corridor left-wall sun patches, and locker vents. Exposed major issues: `SpawnIsolatedProp` overwriting holder rotation in world space (props stuck level), coarse checkerboard weave creating striped duffel/rails/glove, polka-dot sphere glove fingers, cartoon smiley faces on the family photo, loud corridor red ceiling lamps, and pure black corridor far end.
2. **Pass 2 (`12s`):** Fixed `SpawnIsolatedProp` local centering before world rotation (coffee mug now tilts and spills droplets along its mouth axis; duffel and pencil float naturally), rebuilt fine micro-weave / painted ochre materials, silenced redundant corridor red lenses & dimmed near lamps, switched to soft chiaroscuro painterly portraits on the photo, and added a lit far-end passage.
3. **Pass 3 (`10s`):** Fixed inside-out torus winding on `BuildHollowTorusRing` so the cobalt wrist lock and orange forearm stripe wrap solidly around the sleeve; mounted the caged red emergency beacon visibly on the forward-left steel rib (`Z = -0.74`); steepened sunlight toward `(-0.42, -0.90, -0.12)`; shrunk/dimmed far-end doorway glow; lifted the curled blueprint into lower-left foreground (exposed black back side).
4. **Pass 4 (`12s`):** Lowered rib-mounted beacon cleanly inside the hero frame with aligned crimson point light; flipped/lit the curled ring-ship blueprint so the schematic reads beneath the duffel; softened palm grip pad and fingertip tint.
5. **Pass 5 (`14s`):** Tilted `SunTravelDir` to `(-0.56, -0.81, -0.16)`, boosted sun intensity to `11.5`, and disabled shadow casting on deep viewport inner coaming/gasket/lip pieces (keeping outer hull & flange casting crisp window shadows) so full-width sunlight hits the vestibule grating; extended forearm sleeve through wrist ring to close the wrist seam; closed rounded glove finger dome caps; replaced flat far-end quad with a radial-vignetted warm passage texture; muted blueprint emission (`0.07`); textured the right-wall pouch. Caught one new artifact: protruding dark oval `eva_glove_palm_reinforcement` sphere on the palm center.
6. **Pass 6 (`16s`, final accepted checkpoint):** Deleted `eva_glove_palm_reinforcement` cleanly so the palm reads as a smooth continuous woven surface, and flattened/lightened `finger_*_grip_pad` (`Color(0.32, 0.32, 0.33)`). Visually verified in both `reference03_same_angle.png` and `reference03_diag_glove_closeup.png`.

## Candid Visual Assessment vs. `references/03-Crew-Airlock.png`

**Converged strongly:**

- Tilted zero-G corridor composition receding through nested rounded-square frames into a moody warm-lit distant passage.
- Thick open rounded-corner pressure door on the left with beveled steel armor, black rubber compression gasket, 3 locking dogs, inner ribs, and yellow vertical grab rail.
- Left 3-column crew locker bank with flush angled louver vents, handles/locks, top stowage packs, and glowing caged red emergency beacon casting localized crimson wash.
- Right canted wall with quilted, stained off-white padding, rust-orange restraint straps, bolted recessed oblong viewport bay frames, frosted backlit glass, multi-slice volumetric sun shafts, and floating dust motes.
- Zero-G foreground narrative cluster: red duffel bag with rounded straps and white ID tag, tilted thermal coffee mug spilling glossy droplets, diagonal yellow pencil, curled ring-ship blueprint, drifting notes, clipboard, textured right-wall pouch with carabiner/red tool, curved family photo in the sun shaft, and reaching EVA gloved hand with solid cobalt wrist lock and orange sleeve stripe.
- Explicit GLSL-style `Smoothstep01` used throughout; Metal-safe `R+A` normal map packing used for all procedural normals; zero console shader errors.

**Honest remaining gaps (toward final photoreal gameplay quality):**

- Vestibule foreground floor sunlight patches illuminate the central grating bars brightly, but lack the wide stark sunlit-vs-shadowed solid deck patches wrapping across the left steel deck plates visible in `references/03-Crew-Airlock.png`.
- Reaching EVA glove still reads as clean procedural geometry rather than a high-poly scanned/rigged cloth glove with crease folds, stitching, and organic thumb webbing.
- Family photograph portraits remain softly painted impressionistic silhouettes rather than photorealistic faces.
- Materials rely on procedural planar-UV tile maps without authored UV seams, edge-wear masks, decals (stencils, tape strips, peeled warning labels), rust drips, or baked indirect bounce.
- Viewport glazing is backlit frosted emission rather than true exterior space/hull geometry seen through refracted dusty double-pane glass.
- Dynamic interaction, zero-G rigidbody physics, cloth/cable simulation, and collision/traversability remain outside this lookdev validation checkpoint.
