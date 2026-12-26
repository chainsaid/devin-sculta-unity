# Scene 08 checkpoint review 001 — Drone Upgrade

- Date: 2026-12-26
- Branch: `t3/scene08-drone-upgrade` (base `0b1ce12`)
- Worktree: `/Volumes/SSD/zhaozhenlong/.t3/worktrees/deep-orbit-ghost-fleet-prompt/t3-a426f6d1-b210ab859aa9ae1f`
- Target reference: `references/08-Drone-Upgrade.png` (`1672 × 941`)
- Toolchain: `sculta 0.4.7` (exclusive external modeling tool, no Blender), Unity `6000.6.0f1`, glTFast `6.22.0`, URP `17.6.0`
- Pinned shared EVA hands kit: `09c8e545bb031ec068369f78db53167bef3a6134`
- Strict Sculta validation: `tools/validate_sculta_assets.sh` — **75/75 assets pass (`WT=ok`, `NM=0`)**
- Repeatable Unity command: `tools/unity-validation/run_reference08_same_angle.sh`
- Final Unity exit status: `0` (Pass 2 duration `30s`)
- Final outputs (gitignored under `build/unity-validation/screenshots/`):
  - `reference08_same_angle.png` (`1600 × 900`, `1,764,513` bytes)
  - `reference08_diag_bay_module.png` (`1600 × 900`, `1,617,039` bytes)
  - `reference08_diag_porthole_bench.png` (`1600 × 900`, `1,382,737` bytes)
  - `reference08_diag_parts_tools.png` (`1600 × 900`, `1,826,422` bytes)

## Strict disjoint ownership

Only these 6 new files were created; zero existing or shared files were modified:

1. `assets/sculta/drone_workshop_bulkhead.sculta`
2. `assets/sculta/drone_upgrade_bay_kit.sculta`
3. `assets/sculta/eva_gloved_hand_pinch_right.sculta`
4. `tools/unity-validation/Editor/ReferenceEightSameAngleShot.cs`
5. `tools/unity-validation/run_reference08_same_angle.sh` (`chmod +x`)
6. `production/scene08-review-001.md`

No reference image projection was used. No `git commit` or `git push` was run.

## Sculta strict validation & GLB audit

Metrics collected from `build/sculta/*.log` and `tools/inspect_sculta_glb.py` + attribute scan (`TEXCOORD_0`, `TANGENT`):

| Asset | Status | Parts | Insts | GLB nodes | Mesh nodes | Meshes | Prims | UV0 | TANGENT | Mats (unique / dup) | glTF size X×Y×Z (m) | `WT / NM` | Lint warnings |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---|---|---|
| `drone_workshop_bulkhead` | **New** | 76 | 64 | 161 | 140 | 78 | 78 | 16 | 16 | 53 (`35` / `10`) | `2.483 × 1.380 × 0.665` | `ok / 0` | `PART_INTERSECTION: 265`, `EXTREME_ASPECT: 1` (`rib_mid_right_flange`, `52.4:1`) |
| `drone_upgrade_bay_kit` | **New** | 31 | 64 | 110 | 95 | 43 | 43 | 14 | 14 | 26 (`17` / `4`) | `0.802 × 0.501 × 0.304` | `ok / 0` | `PART_INTERSECTION: 127` |
| `eva_gloved_hand_pinch_right` | **New** | 77 | 35 | 154 | 112 | 81 | 81 | 81 | 81 | 13 (`13` / `0`) | `0.136 × 0.137 × 0.453` | `ok / 0` | `PART_INTERSECTION: 309` |
| `recovery_drone` | Reused | 56 | 82 | 163 | 138 | 71 | 71 | 0 | 0 | 35 (`35` / `0`) | `0.840 × 0.454 × 0.503` | `ok / 0` | `PART_INTERSECTION: 260` |
| `drone_workbench_kit` | Reused | 53 | 90 | 184 | 143 | 77 | 77 | 0 | 0 | 58 (`58` / `0`) | `1.250 × 1.121 × 0.698` | `ok / 0` | `PART_INTERSECTION: 90` |
| `ghost_ring_exterior_segment` | Reused | 21 | 119 | 170 | 140 | 36 | 41 | 0 | 0 | 32 (`32` / `0`) | `6.715 × 6.622 × 1.300` | `ok / 0` | `PART_INTERSECTION: 68` |

All three new masters report **`WT=ok`**, **`NM=0`**, **0 `FLOATING_SHELL`**, **0 `GRAZING_GAP`**, and **0 `THIN_WALL`**. `PART_INTERSECTION` entries represent intentional mechanical seating (fasteners, flanges, hinges, joints, tool loops, clamp straps). The single `EXTREME_ASPECT` warning (`rib_mid_right_flange` `52.4:1`) reflects the physically slender 1.34 m structural wall flange.

### New asset summaries

- **`assets/sculta/drone_workshop_bulkhead.sculta`:** Curved concave rear workshop wall (`R_in = 2.10 m`, `R_out = 2.22 m`, `-34°..+34°`, `Z = 0.40..1.78 m`) clearing the workbench rear corners; boolean circular porthole (`r = 0.225 m`) with stepped barrel, outer flange, 18 hex bolts, 4 dog clamps, rubber gasket, and glazing disk (`porthole_glazing_disk`); recessed diagnostic monitor housing with perimeter bezel, separate flat `monitor_screen_panel`, switches/knobs/LEDs, and side cable; caged warm bulkhead work lamp with gooseneck bracket, bulb, filament, guard rings, and 6 curved cage rods; rail-mounted olive canvas wall tool organizer holding 7 vertical tools (chisel, 2 screwdrivers, probe, yellow-grip needle-nose pliers, adjustable crescent wrench, oil/gauge tube); left brushed-steel canister with pressure valve cap seated on benchtop (`Z = 0.785 m`); right yellow hard tool case with latches/handle and cylindrical barrel tool.
- **`assets/sculta/drone_upgrade_bay_kit.sculta`:** Authored in `recovery_drone.sculta`'s exact local coordinate space (feet `Z = 0`, body top `Z = 0.300 m`); open hinged top armor hatch tilted back at `-98°` with clevis brackets, axle rod, flat `hatch_inner_diagram_plate`, perimeter gasket/bolts, and gas-spring stay strut; recessed PCB socket bay bezel, motherboard, IC chips/caps, upright card-edge socket with 12 gold pins, curved copper busbars, and front green/amber status-bar housing; removable glowing blue PCB upgrade cartridge (`upgrade_kit/pcb_cartridge`) with protective rails, gold edge contacts, cyan traces, ICs, and **9 copper cooling fins** (`5.2 mm` thick, crisp at `0.63×–0.70×`) with 2 steel tie rods; twin bolted workbench clamp jigs with 4 hex socket bolts, upright clamp towers, overhead L-arms, blue anodized yoke blocks, and rear foot hold-down straps.
- **`assets/sculta/eva_gloved_hand_pinch_right.sculta`:** Right hand (`side = +1`) preserving the canonical wrist origin `(0, 0, 0)`, mesh structure, native `unwrap(angle=45, margin=0.01)` (`81/81` primitives carry `TEXCOORD_0` and `TANGENT`), and **exact 13 unique material names** (0 duplicates) of `eva_gloved_hand_right.sculta`, so `SharedEvaTools.MountHandPose("eva_gloved_hand_pinch_right", "RIGHT", ...)` binds cleanly unmodified. Fingers are re-posed into a precision thumb-and-index/middle pinch (`idx_p1=-20, idx_p2=8, idx_p3=32`, `mid_p1=-12, mid_p2=18, mid_p3=46`, ring/pinky curled out of the way, thumb opposing below).

## Unity validation & log verification

`tools/unity-validation/run_reference08_same_angle.sh` calls `create_project.sh`, copies the 3 new GLBs from `build/sculta/`, stages the immutable shared EVA hands kit last from `EVA_REV=09c8e545bb031ec068369f78db53167bef3a6134`, and executes `DeepOrbitValidation.ReferenceEightSameAngleShot.RenderReferenceEightSameAngle`.

Shared helpers reused unmodified (no local duplicates): `ReferenceShot` (`Run`, `CreateCamera`, `SetPose`, `Diagnostic`), `ReferenceLookdev` (`ConfigureUrp`, `ReflectionMap`, `CreateProfile`, `AddBloom`, `AddFilm`), `BoxProjection`, `ValidationMaterials`, `ValidationVolumetrics`, `ValidationSurface`, `ValidationUtility`, `SharedEvaTools.MountHandPose`, and `OrbitalBackdrop`.

Pass 2 log verification (`build/unity-validation/logs/unity-reference08-same-angle.log`):

| Check | Count |
|---|---:|
| `error CS` | **0** |
| `warning CS` | **0** |
| Runtime `Exception` (excluding UPM `*Exceptions.json` asset filenames) | **0** |
| `Shader error` | **0** |
| `Reduced additional` (URP shadow atlas reduction) | **0** |

Additional checks:
- `OrbitalBackdrop` compiled `Hidden/DeepOrbit/StarfieldDome`, `Hidden/DeepOrbit/InnerRayleighRim`, and `Hidden/DeepOrbit/OuterAtmosphereHalo`.
- `ValidationVolumetrics` compiled `DeepOrbit/VolumetricBeam`.
- `EvaHandLookdev[RIGHT]`: `renderers=112 authoredUv=112 materialVariants=47 articulatedNodes=85`.
- Shadow casters: 1 Directional (`workshop_soft_key`, `shadows: true`) + 1 Spot (`caged_lamp_hero_spot`, `shadows: true`); all Point lights and `drone_headlights_spot` use `shadows: false`.

### Honest Unity-native substitutions

- Procedural textures (zero reference projection): green ruled cutting-mat grid, dark-teal wall diagnostic monitor wireframe schematic, hatch inner module-insertion diagram, glowing sapphire-blue PCB circuit traces & barcode sticker, analog multimeter dial face, recessed warm halogen lens Fresnel texture, `UT-4` stencil + yellow hazard stripes decal, blue ringed-planet emblems on mug and canister, chipped ivory armor albedo/normal, and weathered ochre paint albedo.
- Lightweight distant Ghost Fleet spine & 3 receding far rings (`PrimitiveType.Cylinder` / `Cube`) extending the 2 hero `ghost_ring_exterior_segment` rings (`6 × 60°` each) visible through the rear porthole.
- Subtle additive volumetric glow cones on the twin drone headlights and soft lens-flare halo billboard on the caged bulkhead lamp.

## Iteration log (Pass 1 → Pass 2)

1. **Pass 1:** End-to-end compile and render succeeded (`exit 0`, zero warnings/errors), with porthole, Earth limb, Ghost Fleet station, hatch diagram, caged lamp, tool organizer, and mug already reading closely to reference. Visual review flagged 5 issues:
   - Floating air gap between the pinched right glove and the blue PCB cartridge (`handFwd` too flat).
   - Blank grey wall monitor screen (`monitor_housing` front face `r_in - 0.071` sat 6 mm ahead of `monitor_screen_panel` `r_in - 0.065`).
   - Drone headlights read as flat pure-white discs.
   - Lower-left stainless parts tray cropped/shadowed at the frame corner.
   - Overbright glove sleeve highlight, neon-orange yellow paint, bright red copper wall pipes, and dark/charcoal brushed steel due to dim reflection cubemap.
2. **Pass 2 (Final):**
   - Re-aimed `eva_gloved_hand_pinch_right` diagonally from lower-right (`handFwd=(0.72, 0.56, -0.41)`) and locked `pcb_cartridge` (`scale 0.70`) directly between `index_distal_cap` and `thumb_distal_cap` world centers with orthonormal jaw alignment. Verified visually in `reference08_diag_bay_module.png`: **zero air gap** — rubber thumb and index pads press cleanly onto the copper heatsink end of the cartridge. (Note: the custom C# format string `0.1` printed `01mm` due to `.` literalizing `1`; bounding-box contact is flush in the close-up diagnostic.)
   - Shifted `monitor_screen_panel` `+11 mm` forward along wall normal (proud of housing, still 4 mm recessed inside dark bezel) and upgraded the cyan/amber drone schematic wireframe UI.
   - Recessed `headlamp_lens` `-6 mm` into darkened gunmetal bezels, remapped front UVs, and bound a procedural warm incandescent halogen Fresnel texture with controlled HDR emission and softer beam cones.
   - Pulled hero camera slightly back (`HeroEye=(0.13, 1.24, 0.79)`, `fov=48°`), moved `parts_tray` to `(0.320, 0.786, 0.195)`, added gentle non-shadow `parts_tray_fill`, scaled multimeter slightly taller, and hid `mug_blue_mark` so the ringed-planet emblem reads cleanly.
   - Lifted reflection cubemap front/room bounce so stainless steel reads metallic; added chipped ivory grime/normal maps on the drone shell/bulkhead; shifted yellow props to dusty ochre; oxidized horizontal copper conduit pipes to dark bronze-steel; lowered caged-lamp emission (`2.4`) and halo alpha (`0.42`); reduced `bay_status_green_glow` range, `workshop_soft_key`, `eva_sleeve_warm_fill`, and post-exposure (`0.18`).

## Visual comparison & honest remaining gaps vs `references/08-Drone-Upgrade.png`

Pass 2 converges strongly in layout, scale, focal hierarchy, porthole vista, wireframe diagnostic monitor, caged lamp, tool organizer silhouette, recessed halogen drone headlights, zero-gap pinch contact, and warm-cabin vs cool-orbital contrast. Honest remaining gaps:

1. **Right forearm cut-off inside frame:** At `reference08_same_angle.png`'s lower-right (`vp≈(0.95, 0.20)`), the forearm sleeve terminates visibly inside the frame instead of continuing off the bottom-right edge (extending sleeve/wrist pose or adding an upper-arm segment would eliminate this).
2. **Parts tray / left clamp proximity:** Moving `parts_tray` inward made its compartments clearly visible, but its rear-right corner sits very close to / visually overlaps the front corner of the left blue clamp jig (`upgrade_kit/clamp_jigs/left`). Slightly tighter tray scale or shifting camera left would separate them cleanly.
3. **Bulkhead grime scale & hatch teal bounce:** `ChippedIvoryAlb` displays slightly broad blotching on the large rear bulkhead panels behind the tool organizer, and cool bounce/PCB emission still gives the open hatch's inner charcoal diagram plate a faint teal sheen rather than neutral matte black.
4. **Dressing & hero clutter density:** Compared with the richly packed reference bench, the scene lacks a draped cloth rag under the multimeter, densely stacked screws/batteries/coils/heatsinks filling every parts-tray compartment, coiled red/black multimeter test leads draped organically, and crisp stenciled panel seams/fasteners across the bulkhead and cutting mat border markings.
5. **Porthole station framing & detail:** `reference08_diag_porthole_bench.png` frames 3 habitat rings cleanly above Earth, whereas from the hero eye only the upper 2 rings peek cleanly over the upper rim; distant rings remain simple box/spoke stand-ins, and the porthole glass lacks subtle dust/reflection streaks.
6. **Duplicate GLB material names & runtime physics:** `drone_workshop_bulkhead` (`10`) and `drone_upgrade_bay_kit` (`4`) contain duplicate material names emitted by Sculta across separate parts/instances; consolidating them, plus collision/cartridge-insertion animation and Windows player validation, remain downstream tasks.
