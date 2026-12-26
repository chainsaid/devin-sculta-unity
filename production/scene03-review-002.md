# Scene 03 (Crew Airlock) — Asset & Lookdev Checkpoint Review 002 (Phase 2)

- **Date:** 2026-12-26
- **Branch:** `modeling/scene-03-crew-airlock`
- **Base commit:** `df96a5b` (`Add Scene 03 crew airlock Sculta kit and Unity same-angle harness`)
- **Reference target:** `references/03-Crew-Airlock.png` (`1672 × 941`, `2,694,329` bytes)
- **Final same-angle render:** `build/unity-validation/screenshots/reference03_same_angle.png` (`1600 × 900`, `1,840,387` bytes)
- **Diagnostic renders:**
  - `build/unity-validation/screenshots/reference03_diag_door_lockers.png` (`1,093,501` bytes)
  - `build/unity-validation/screenshots/reference03_diag_viewports_props.png` (`1,023,888` bytes)
  - `build/unity-validation/screenshots/reference03_diag_glove_closeup.png` (`1,187,580` bytes)
  - `build/unity-validation/screenshots/reference03_diag_corridor_reverse.png` (`897,682` bytes)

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

Note: `build/` is gitignored, so `tools/validate_sculta_assets.sh` must be run before `run_reference03_same_angle.sh`. Updated Scene 03 GLBs (`crew_airlock_vestibule_bay.glb`, `crew_viewport_bay_frame.glb`, plus unchanged `crew_locker_bank.glb` and `crew_zero_g_props_kit.glb`) are copied into `$PROJECT/Assets/ValidationContent/GLB/` directly inside `run_reference03_same_angle.sh`.

## Cross-Branch Safety Verification

The following shared/generated paths were **NOT** modified:

- `tools/unity-validation/create_project.sh`
- `tools/unity-validation/Editor/ValidationRunner.cs`
- `production/continuation.md`
- `build/unity-validation/DeepOrbitValidation/` (generated output only)

## Phase 2 Sculta Hard-Surface Upgrades (All `WT=ok`, `NM=0`)

Both edited `.sculta` masters pass strict validation (`tools/validate_sculta_assets.sh` exit code `0` across all **37** `.sculta` assets, `WT=ok`, `NM=0`) and `python3 tools/inspect_sculta_glb.py build/sculta/crew_*.glb` reports **zero duplicate materials**:

| Asset | Key Phase 2 Geometry Changes | GLB Size (`X × Y × Z`, m) | Nodes / Mesh Nodes / Meshes / Primitives | Materials | Duplicate Materials |
|---|---|---:|---:|---:|---|
| `assets/sculta/crew_airlock_vestibule_bay.sculta` | Enlarged right canted viewport through-cut (`vp_cut_h = 0.27`); adjusted surrounding `cant_pad_*` & upper straps; replaced full-length open floor grating with solid brushed-steel floor plates A (`Y=-1.26, len=0.92`) & B (`Y=-0.14, len=1.20`) with seams and 12 deck bolts, foreground rear open grating (`Y=-2.48..-1.78`), and right-side cut pocket with inset grating panel. | `2.580 × 2.700 × 3.380` | `185 / 163 / 74 / 163` | `36` | `none` |
| `assets/sculta/crew_viewport_bay_frame.sculta` | Enlarged aperture (`outer_h=0.40, mid_h=0.29, inner_h=0.245`, updated coaming steps/gasket/lip/glass & bolt spacing) and added 2 vertical steel mullion bars (`viewport_mullion_bars` at `Y=-0.14, +0.14`, reusing `viewport_flange_steel`). | `0.236 × 0.400 × 0.840` | `33 / 26 / 9 / 26` | `6` | `none` |
| `assets/sculta/crew_locker_bank.sculta` | Unchanged in Phase 2 (re-validated in full 37-asset sweep). | `0.363 × 2.066 × 1.560` | `64 / 56 / 30 / 56` | `8` | `none` |
| `assets/sculta/crew_zero_g_props_kit.sculta` | Unchanged in Phase 2 (re-validated in full 37-asset sweep). | `0.964 × 0.291 × 0.715` | `33 / 27 / 25 / 27` | `18` | `none` |

Updated Sculta renders `build/sculta/crew_airlock_vestibule_bay.png` and `build/sculta/crew_viewport_bay_frame.png` were visually inspected prior to Unity lookdev.

## Phase 2 Unity Lookdev & Procedural Substitution Upgrades

All lookdev updates live inside `tools/unity-validation/Editor/ReferenceThreeSameAngleShot.cs`. **Zero reference images are projected or sampled anywhere in the scene.**

| Area | Phase 2 Implementation | Honest Substitution / Limitation |
|---|---|---|
| Orbital sun & corridor light control | Added shadow-only `corridor_sun_blocker_roof` (`y=2.30, 1.68 × 0.04 × 10.2 m`) so sunlight cannot leak through the open ceiling maintenance grating; tuned `SunTravelDir = (-0.56, -0.815, -0.12).normalized` (`intensity=16.5`) and disabled shadow casting on deep window bevel/frame pieces (`coaming_step_*`, `pressure_gasket`, `exterior_lip`, `outer_flange`, `window_frame_top/bottom`) while keeping hull walls, `viewport_mullion_bar`, and `window_retainer` casting shadows. Added solid brushed-steel `corridor_subfloor_deck_0..6` beneath corridor open gratings plus 4 procedural 3-pane mullion cookie spot projectors (`corridor_window_sun_projector_0..3`, bays 0/1/2/4). | Because `airlock_corridor_module` has narrow recessed `0.14 m` tall side windows inside `0.10 m` thick walls, the receding bright floor bars rely on procedural 3-pane cookie spot projectors alongside the real directional key light (which casts genuine twin-mullioned bright bars on the foreground vestibule solid steel deck). |
| Reaching right EVA gloved hand & forearm | Refactored to upright radial-side reaching pose (`Euler(4, -16, 34)` at `(0.35, 0.94, -1.70)`); closed sculpted palm (`BuildSculptedPalmMesh`) using a single smooth `512×512` UV-painted worn Nomex + anatomical crease albedo (`CreatePalmNomexGripAlbedo`, replacing the Phase 1/2 stair-stepped submesh grip patch); smoothed knuckle pleats (`0.00038f`) with clean full-ring dark fingertip grip caps (`tMid > 0.78f`); slimmed anodized cobalt-gunmetal wrist lugs (`0.0044 m` thick) with flush silver pins. | Still static/unrigged procedural geometry; close-up diagnostic shows slight knuckle crease shading and red beacon rim catching the distal palm ridge. |
| Family photo & floating papers | Upgraded curved family portrait to `0.22 × 0.165 m` with `768×576` original procedural Kodachrome portrait texture (layered strand hair, brow/eye/catchlight/nose/smile shading, sepia foxing, grain); upgraded lower-left curled blueprint to an isometric 3D-projected rotating-ring space-station schematic with double outer rim, hub cylinder, 6 radial spokes, dashed axis, title block, and coffee-ring stain; moved drifting clipboard clear of fingertips (`(0.46, 0.50, 0.25)`). | Painterly procedural faces rather than a real photograph; simplified engineering blueprint lines. |
| Spilled coffee, mug, duffel & locker dressing | Switched mug body override to weathered cream ceramic (`#D6CFC0` satin); replaced discrete coffee spheres with a tapered glossy dark-espresso liquid ribbon (`coffee_main_ribbon`) + 20 stretched droplets; rotated red duffel (`Euler(14, 44, 18)`) and printed triangle patch + barcode crew luggage tag textures; lowered pinned crayon rocket drawing (`y=1.24`) with masking-tape strip cleanly into top-left frame. | Static zero-G liquid mesh without metaball refraction; simplified cloth/bag silhouette. |
| Right-wall pouch & leak stains | Built multi-part stitched canvas right-wall tool pouch (body, front gusset pocket, overhanging tilted flap, twin webbing straps, steel snaps); added procedural watercolor coffee/rust drip stain decal quads (`procedural_wall_stain_bay_a_cant`, `bay_a_lower`, `bay_b_lower`) placed directly beneath the right viewports. | Flat transparent decal quads rather than authored UVs/AO/lightmaps; lower decal top edge sits near the panel knee seam. |
| Wayfinding, lighting balance & grading | Mounted `wayfinding_warning_triangle_only` visibly on the upper-left front bulkhead above the door arch (`(-0.56, 1.98, 0.426)`, scale `0.60`) with crimson-painted emissive face (`(1.05, 0.13, 0.07)`); restrained floor/viewport bounce lights (`0.36/0.38`, `0.42/0.46`) and lowered floor steel smoothness (`0.24..0.42`) to prevent specular whiteout; added ACES `Tonemapping`, `SplitToning` (cool slate shadows / warm highlights, `balance=-12`), `contrast=20`, `saturation=-8`, `postExposure=0.10`, and `Bloom` (`threshold=1.15, intensity=0.40`). | Preview-level procedural material pipeline (box-projected UVs, Metal-safe `R+A`-packed normal maps); no baked GI. |

## Phase 2 Visual Iteration Log (4 Unity Passes)

1. **Pass 1 (`task-224`, `18s`, exit `0`):** Verified updated GLB imports (`crew_airlock_vestibule_bay.glb`, `crew_viewport_bay_frame.glb`), twin vertical viewport mullions, foreground solid floor plates, coffee ribbon, multi-part pouch, cobalt wrist lock ring, and family photo. Caught 5 clear defects: open corridor ceiling grating leaking grid-patterned sunlight onto the corridor left wall, warning triangle buried/too dark, blocky rectangular grip patch on the camera-facing palm, nearly spotless white right quilted pad, and slightly washed-out foreground floor glare.
2. **Pass 2 (`task-253` failed with `IndexOutOfRangeException` on `tagTex` stride `160` -> fixed to `96`; `task-263`, `24s`, exit `0`):** Shadow-only `corridor_sun_blocker_roof` eliminated the fake ceiling light leak; isometric ring blueprint, lowered rocket drawing, cream mug, and low-profile wrist lugs all jumped sharply in quality. Caught stair-stepped Minecraft-style cross from coarse palm submesh assignment, steep sun vector (`-0.42, -0.89`) clipping narrow window frames down to thin slits, still-dark warning plate, hollow eyebrow-like stain decal outlines, and caramel-bright coffee ribbon.
3. **Pass 3 (`task-275`, `16s`, exit `0`):** Smooth single-material UV palm eliminated the stair-stepped cross; `SunTravelDir = (-0.56, -0.815, -0.12)` plus disabling thick window frame self-clipping unlocked crisp wide twin-mullioned bright sunlight bars on the foreground solid deck; dark espresso ribbon, filled watercolor stain decals, red warning triangle framing, and cleared fingertip silhouette all improved. Caught a circular bullseye seam ring on the palm UV, slight dark/red pinch seams at distal finger joints, flat top clipping on the lower stain quad, dim crimson warning face, and shadowed receding corridor floor grating.
4. **Pass 4 (`task-287`, `14s`, exit `0`, final Phase 2 checkpoint):** Replaced palm bullseye seam with soft worn Nomex shading + subtle anatomical palm creases; softened finger joint pleats (`0.00038f`); boosted crimson warning plate emission; lowered lower stain decal (`y=1.12, h=0.44`); added 4 procedural 3-pane mullion cookie spot projectors lighting receding corridor floor bays 0, 1, 2, and 4. Visually inspected all 5 screenshots at high resolution against `references/03-Crew-Airlock.png`.

## Candid Assessment vs. `references/03-Crew-Airlock.png`

**Strong convergence vs. Phase 1 (`df96a5b`):**

- Clear **receding row of bright mullioned sunlight bars** down the corridor floor grating alongside **crisp twin-mullioned sunlit patches** on the foreground solid steel plates.
- Zero false ceiling-grating light leak on the corridor left wall; strong dramatic warm-sun-vs-cool-shadow split and localized crimson emergency beacon falloff on the left lockers.
- Vastly cleaner **hero EVA glove**: upright reaching pose toward the family photo, smooth woven Nomex palm with soft creases (no pixelated cross or circular line), clean rounded fingertip caps, machined low-profile cobalt wrist lock ring with silver pins.
- Authentic **zero-G props storytelling**: isometric rotating-ring blueprint, readable rocket drawing with masking tape on locker door, cream thermal mug spilling a dark glossy espresso ribbon + stretched droplets, red duffel with printed triangle patch & crew ID tag, multi-part right-wall pouch with tools, and prominent rusty coffee leak stain beneath the right viewport.
- **Warning triangle** cleanly visible above the upper-left doorway arch beside the beacon glow.

**Honest remaining gaps toward final photoreal gameplay quality:**

- **Hero EVA glove close-up:** still unrigged procedural geometry; `reference03_diag_glove_closeup.png` shows minor pinch creases and red beacon bounce catching the distal palm seam and two middle finger joints. Final game quality would use a sculpted/rigged hand mesh with baked normal/AO maps and real leather stitching.
- **Family photo & printed art:** `768×576` procedural portrait avoids cartoon rings and reads pleasantly at hero framing, but remains clearly painterly rather than photographic when inspected up close.
- **Corridor floor sun bars:** receding bright grating patches in bays 0/1/2/4 are driven by procedural 3-pane cookie spot projectors rather than pure single-sun shadow rays (because `airlock_corridor_module` has `0.14 m` tall recessed windows inside `0.10 m` thick walls).
- **Decals & UVs:** coffee/rust wall stains are transparent decal quads rather than vertex/UV-authored wear masks, and `bay_a_lower` still exhibits a subtle straight horizontal stop near the knee pad seam; scene materials still rely on runtime box-projected UVs rather than authored glTF UV sets, trim sheets, or baked lightmaps.
- **Distant corridor & duffel:** far-end vanishing point remains a warm vignetted placeholder quad, and the duffel bag retains a slightly crisp hard-surface barrel rim rather than soft slumped fabric creases.
