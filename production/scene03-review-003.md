# Scene 03 (Crew Airlock) — Asset & Lookdev Checkpoint Review 003 (Phase 3)

- **Date:** 2026-12-26
- **Branch:** `modeling/scene-03-crew-airlock`
- **Base checkpoint:** `4124c59` (`Upgrade Scene 03 vestibule deck, viewport mullions and Phase 2 lookdev`)
- **Reference target:** `references/03-Crew-Airlock.png` (`1672 × 941`, `2,694,329` bytes)
- **Final same-angle render:** `build/unity-validation/screenshots/reference03_same_angle.png` (`1600 × 900`, `1,725,747` bytes)
- **Diagnostic renders:**
  - `build/unity-validation/screenshots/reference03_diag_door_lockers.png` (`1,059,626` bytes)
  - `build/unity-validation/screenshots/reference03_diag_viewports_props.png` (`1,028,110` bytes)
  - `build/unity-validation/screenshots/reference03_diag_glove_closeup.png` (`1,059,351` bytes)
  - `build/unity-validation/screenshots/reference03_diag_corridor_reverse.png` (`898,636` bytes)

## Reproducible Commands

```bash
tools/validate_sculta_assets.sh
tools/unity-validation/run_reference03_same_angle.sh
```

`run_reference03_same_angle.sh` still copies only the Scene 03 GLBs directly into the disposable validation project. It now also stages the shared EVA hand kit from the immutable commit below, immediately after `create_project.sh` and before launching Unity:

```bash
EVA_REV=09c8e545bb031ec068369f78db53167bef3a6134
git -C "$ROOT" show "${EVA_REV}:tools/unity-validation/stage_eva_hands.sh" | bash -s -- "$ROOT" "$EVA_REV"
```

No file under `build/unity-validation/DeepOrbitValidation/` is authoritative or edited by hand.

## Final Validation Results

| Check | Result |
|---|---|
| `tools/validate_sculta_assets.sh` | exit `0`; **37 / 37** `.sculta` assets `OK`; zero `WT=bad/fail` or nonzero `NM` matches |
| Scene 03 GLB material audit | `duplicate materials: none` for `crew_airlock_vestibule_bay`, all three corridor variants and `airlock_corridor_connection_trim` |
| `tools/unity-validation/run_reference03_same_angle.sh` | exit `0`; hero + four diagnostic screenshots rendered |
| Shared EVA hand staging | exit `0`; pinned kit staged from `09c8e545bb031ec068369f78db53167bef3a6134` |
| Shared hand grip self-check | right index `+20.38 mm (extended)`; other right fingertips within approximately `-0.18..+0.14 mm` of the target cylinder; no scene-specific hand modification |

Final GLB statistics relevant to edited assets:

| Asset | Nodes / Mesh Nodes / Meshes / Primitives | Materials | GLB Size (`X × Y × Z`, m) | Duplicate Materials |
|---|---:|---:|---:|---|
| `crew_airlock_vestibule_bay.glb` | `262 / 239 / 84 / 239` | `38` | `2.580 × 2.700 × 3.380` | none |
| `airlock_corridor_module.glb` | `115 / 98 / 35 / 98` | `33` | `1.680 × 2.460 × 1.200` | none |
| `airlock_corridor_plain_variant.glb` | `133 / 109 / 48 / 109` | `36` | `1.680 × 2.460 × 1.200` | none |
| `airlock_corridor_damaged_variant.glb` | `170 / 137 / 75 / 139` | `43` | `1.680 × 2.460 × 1.200` | none |
| `airlock_corridor_connection_trim.glb` | `59 / 48 / 23 / 48` | `19` | `1.730 × 2.525 × 0.288` | none |

## Phase 3 Sculta Hard-Surface Changes

### Coordinated corridor rounded-frame pass

The corridor family now uses a consistent `inner_r = 0.20` rounded clear-opening language instead of the previous tighter `0.14` radius:

- `assets/sculta/airlock_corridor_module.sculta`
- `assets/sculta/airlock_corridor_plain_variant.sculta`
- `assets/sculta/airlock_corridor_damaged_variant.sculta`
- `assets/sculta/airlock_corridor_connection_trim.sculta`
- `assets/sculta/crew_airlock_vestibule_bay.sculta` (`corr_inner_r = 0.20`)

Matching gasket/hoop radii were enlarged with it: end-gasket outer radius `0.16 → 0.21`, center-hoop hole radius `0.145/0.14 → 0.20`, and connection-trim opening/gasket radii moved to `0.20/0.21`. This makes the nested corridor frames read closer to the reference's soft rounded-square pressure-vessel frames rather than sharp rectangular ducting.

### Vestibule additions

`crew_airlock_vestibule_bay.sculta` also gained:

- rows of replaceable structural-rib bolts along both side ribs;
- diagonal black caution inlays over the yellow floor-edge hazard strips;
- substantially enlarged hero-door slab, armor and gasket corner radii;
- a detailed outer door face visible when the leaf is open: yellow tubular grab rail, three horizontal stiffener ribs, center spine, two dark recessed pull/inspection pockets, outer latch plate/handle and ten outer-face rivets;
- a more compact right-wall utility anchor plate and D-ring so the wall pouch/carabiner no longer reads as an oversized rail.

All of these remain parametric Sculta hard-surface geometry and pass strict validation.

## Shared EVA Right Hand Integration

The old scene-specific procedural glove invocation **and its dead hand-specific mesh builders were removed**. The scene now performs only the permitted rigid placement call:

```csharp
var sharedEvaHands = new SharedEvaHands();
Vector3 gloveWrist = new Vector3(0.352f, 1.018f, -1.506f);
Quaternion gloveRotation = Quaternion.LookRotation(reachDir, new Vector3(0.30f, 0.88f, -0.36f));
GameObject gloveRoot = sharedEvaHands.AtWrist(EvaHand.Right, root.transform, gloveWrist, gloveRotation);
```

Compliance notes:

- no edit to `assets/sculta/eva_gloved_hand_{left,right}.sculta`;
- no copy, patch or rewrite of `SharedEvaHands.cs`, `EvaHandMaterials.cs`, `EvaSuitMaps.cs` or `ValidationMapMath.cs`;
- no scene material replacement on the hand;
- no hand scaling, finger-pose editing or mesh modification;
- only whole-hand world placement/orientation in `ReferenceThreeSameAngleShot.cs`;
- the only retained `BuildOrganicTubeDualMat` helper is for the spilled-coffee ribbon and is not a hand mesh path.

The extended-index shared right hand now enters from the lower-right foreground and points along the floating family photograph. It is still a static hand/cuff asset rather than a full rigged astronaut arm; that is intentional under the shared-hand ownership rule.

## Unity Lookdev / Composition Final State

Final key constants in `tools/unity-validation/Editor/ReferenceThreeSameAngleShot.cs`:

| Parameter | Final value |
|---|---|
| `HeroCamPos` | `(0.02, 1.14, -1.95)` |
| `HeroCamTarget` | `(0.14, 0.82, 6.20)` |
| `HeroCamFov` | `64°` |
| `HeroCamRollDeg` | `20°` |
| `SunTravelDir` | `(-0.56, -0.815, -0.045).normalized` |
| Hero door swing | `+95°` |
| `ArchWidthScale` | `1.38` validation-only proportional study |

The final pass includes:

- continuous procedural quilted cloth panels over the right-wall hard-surface padding, with metre-space pillow cells, wrinkles and stains;
- a transparent hinge-local hero-door wear decal that rotates with the door leaf (not a projected reference image);
- neutral-cooler metal/locker/door tints and stronger enamel wear;
- cool-neutral ambient trilight, exponential fog, ACES, mild contrast, `-28` saturation, split toning, bloom, vignette and grain;
- a shadow-only corridor roof blocker so the sun does not leak through the ceiling grate;
- real directional sun plus explicit 3-pane mullion-cookie spot projectors for foreground viewport and corridor floor bars;
- solid corridor subfloor decks beneath open gratings so the bars remain readable;
- brighter sparse warm corridor practicals and a ceiling-plenum fill to prevent the upper plenum collapsing into a black void;
- final shadow strength `0.91` rather than a pitch-black `0.96` shadow floor.

## Iteration / Experiment Audit

Several composition experiments were tried and either kept or rejected:

1. `ArchWidthScale` studies at `1.22` and `1.38` showed that the reference reads much wider than the legacy `1.24 m` service-duct opening. Final validation uses `1.38`.
2. Camera positions around `z=-1.65`, `-1.95`, `-2.15` and `-2.32` were compared. `z=-1.95` was kept as a compromise between visible door/locker detail and a large nested-corridor read.
3. Camera target x values around `0.05` and `0.28` were compared. Final `0.14` shifts the frame slightly toward the right viewports without over-compressing the hatch opening.
4. Hero-door angles `88°`, `95°` and `124°` were compared. Final `95°` preserves readable outer-face hardware while opening the corridor silhouette.
5. Moving the shared hand closer without changing its projection wrongly pushed it out of frame; final wrist placement was projection-corrected to `(0.352, 1.018, -1.506)` so the cuff exits lower-right and the index finger leads toward the photograph.
6. Floor sunlight projectors were tightened from broad soft cones to narrower `20°` cones and then rebalanced; this improved rectangular patch separation, though the foreground patches remain broader than the reference.
7. A final shadow/corridor-practical lift raised mean exposure but left deep-shadow percentile low; it was kept because the corridor structure is more legible, not because the numeric luminance match is exact.

## Luminance Statistics (Guide Only)

| Image | Mean | p10 | p50 | p90 | p99 |
|---|---:|---:|---:|---:|---:|
| Reference | `0.264` | `0.102` | `0.231` | `0.463` | `0.918` |
| Final Unity render | `0.295` | `0.055` | `0.282` | `0.518` | `0.835` |

Interpretation: the final render is now slightly brighter in mean/median and has strong floor-patch punch, but deep shadows still crush lower than the reference and the brightest sunlit/window highlights lack the reference's peak. These numbers are diagnostic only; the visual comparison remains the primary acceptance evidence.

## Honest Remaining Gaps

- **`ArchWidthScale = 1.38` is the largest validation-only compromise.** It scales architectural widths in Unity but does not rewrite the authored Sculta dimensions. Lockers and props remain natural scale. This is useful for composition validation, but production must decide whether crew-passage width should be changed parametrically in Sculta rather than relying on the harness.
- The open hero door still occupies a large portion of the left foreground and hides much of the locker bank in the hero framing. Its outer face now has real stiffeners/latches/rivets/grab hardware, but the exact reference leaf angle and smaller screen footprint are not fully matched.
- Foreground floor sunlight patches are clearer and more rectangular, yet still broader/softer than the reference because they combine real sun shadows with cookie-spot projectors.
- The family portrait is still a procedural painterly substitute, not a photograph.
- The coffee stream/droplets are static procedural meshes without fluid metaballs/refraction.
- The continuous quilted right-wall cloth is a Unity-native substitution with procedural UVs, not authored cloth simulation/UVs.
- No baked GI, authored production UVs, decal atlases or final game lighting exist yet; this remains a validation lookdev harness.
- The shared EVA hand is correctly integrated but remains a static hand/cuff. There is no full forearm/armature, cloth compression against a prop or interactive gripping behavior.

## Cross-Branch / Repository Hygiene

- `production/continuation.md` is intentionally **unchanged** on this branch, following the original Scene 03 instruction to avoid cross-branch merge conflicts.
- `tools/unity-validation/create_project.sh` and `tools/unity-validation/Editor/ValidationRunner.cs` are unchanged.
- No `build/` output, screenshots, logs or temporary comparison files are intended for commit.
- The shared EVA hand implementation is not vendored into authoritative source; it is staged into ignored `build/` from the pinned commit at render time.
