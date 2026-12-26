# Scene 07 Review 001 — Hull Breach

Date: 2026-12-26
Reference: `references/07-Hull-Breach.png`
Unity: `6000.6.0f1` (glTFast `6.22.0`, URP `17.6.0`)
Sculta: `0.4.7` (strict mode, no Blender)
Pinned shared EVA hand kit: `09c8e545bb031ec068369f78db53167bef3a6134`

## Disjoint New Files (5)

No existing or shared repository files were modified. No commits or pushes were made.

1. `assets/sculta/hull_breach_corridor_shell.sculta`
2. `assets/sculta/hull_breach_debris_rig.sculta`
3. `tools/unity-validation/Editor/ReferenceSevenSameAngleShot.cs`
4. `tools/unity-validation/run_reference07_same_angle.sh` (`chmod +x`)
5. `production/scene07-review-001.md`

## Sculta Strict Metrics & UV/Tangent Audit

Both new masters passed `sculta eval --strict --critique --scene` and the full `tools/validate_sculta_assets.sh` pass (`VALIDATE_ALL_OK`).

| Asset | Parts | Insts | GLB Nodes | Mesh Nodes | Meshes | Primitives | UV0 | Tangents | Materials | glTF Size X×Y×Z (m) | WT / NM | Lint Warnings |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|---|---|
| `hull_breach_corridor_shell` | 80 | 164 | 269 | 244 | 91 | 99 | 55 | 55 | 50 | `4.200 × 4.244 × 17.070` | `ok / 0` | `540 PART_INTERSECTION`; **0** `FLOATING_SHELL`, **0** `GRAZING_GAP`, **0** `THIN_WALL`, **0** `EXTREME_ASPECT` |
| `hull_breach_debris_rig` | 21 | 10 | 36 | 31 | 23 | 26 | 16 | 16 | 14 | `3.105 × 2.212 × 1.703` | `ok / 0` | `37 PART_INTERSECTION`; **0** `FLOATING_SHELL`, **0** `GRAZING_GAP`, **0** `THIN_WALL`, **0** `EXTREME_ASPECT` |

Notes:
- `hull_breach_corridor_shell.sculta` includes the curved left GF-731 wall, dedicated ochre identity band panel, strapped armored equipment pack, near-left junction box, recessed amber floor strip lights, overhead warm light bars, perforated walkway apron with white `>>>` directional chevrons, blown-out right breach arch with 36 instanced hexagonal honeycomb cells, curved cable bundles with trailing severed loops, low-profile ragged lower-right hull petals + fractured flange ribs, bent steel ribs, deep receding intact tunnel, and rear/far seals.
- `hull_breach_debris_rig.sculta` anchors local `(0, 0, 0)` at the top-face center of `cargo_canister_medium`, connecting 4 corner clevis lugs via a taut 4-leg bridle and collector swivel straight to `drone_tow_shackle` (with swaged ferrules and orange tension sleeves), plus well-separated single-shell zero-G hull skin shards, rib scraps, and chips.
- `PART_INTERSECTION` warnings represent intentional mechanical embedding (bolts, straps, brackets, rib caps, ferrules, clamped seams).

## Unity Verification

Runner: `tools/unity-validation/run_reference07_same_angle.sh`
Log: `build/unity-validation/logs/unity-reference07-same-angle.log`

- Unity exit status: `0`
- `error CS`: `0`
- `warning CS`: `0`
- Runtime `Exception` (excluding UPM `ValidationExceptions.json` importer paths): `0`
- `Shader error`: `0`
- `Reduced additional` shadow-atlas warnings: `0`
- Lighting budget: 1 shadow-casting Directional (`horizon orbital sunrise sun`) + 1 shadow-casting Spot (`corridor breach warm key spot`); all Point lights use `shadows: false`.
- Corridor material pass: `authoredUvKept=40 boxUv=203 variants=49` (preserving Sculta `TEXCOORD_0` + `TANGENT` on unwrapped parts; world-space `BoxProjection.ApplyWorld` on deck plates for continuous perforation tiling).
- Shared EVA hand staging: `Shared EVA hands staged from 09c8e545bb031ec068369f78db53167bef3a6134`, mounted via `new SharedEvaHands().AtGrip(EvaHand.Left, ...)` onto `carry_handle_grip` with unmodified hand materials.

## Rendered Screenshots (1600×900)

- `build/unity-validation/screenshots/reference07_same_angle.png`
- `build/unity-validation/screenshots/reference07_diag_winch_hand.png`
- `build/unity-validation/screenshots/reference07_diag_breach_rim.png`
- `build/unity-validation/screenshots/reference07_diag_drone_cargo.png`

## Iteration History

1. **Initial geometry & Unity pass**: Fixed Sculta syntax/winding issues (removed vertical `rot(90,0,0)` on ragged deck plates, split long stringers/rails/curb to clear `THIN_WALL`/`EXTREME_ASPECT`, embedded `floor_lamp_lens` and `left_stringer` to clear `GRAZING_GAP`, thickened `main_tow_tether` to `r=0.0105` to clear `THIN_WALL`). First Unity render passed with `0` errors/warnings/shadow warnings, but exposed five visual/composition issues plus a cargo-to-bridle offset bug.
2. **Master Controller polish pass**:
   - **Left-wall `△ GF-731 △`**: Removed the intermediate ring rib at `s = 1.95`, eliminated the vertical texture seam groove at `u = 0.30/0.70` and the right-edge `≡` bars, replaced `InverseLerp` (which stretched the stencil across the whole `0.05..2.88 m` two-ring `extrude2d` face) with unclamped `(wp.z - 1.56f) / (2.84f - 1.56f)` clamped cleanly by `TextureWrapMode.Clamp`, and pulled `HeroEye` back slightly to `(-1.36 m Z)` so the entire upright left-to-right `△ GF-731 △` reads clearly in the unobstructed bay.
   - **Winch green bleed removal**: Deleted the `"winch status green fill"` point light, reduced green LED emissive scale to `1.15f`, and switched winch yellow paint to seamless `ValidationMaterials.CreateWeatheredPaintAlbedo`/`Normal`.
   - **Lower-right Earth horizon clearance**: Replaced the smooth curved `lower_right_rim_shell` in Sculta with low jagged `torn_hull_petal` pieces (`sz < 0.42 m`) and fractured flange ribs; repositioned `reused_breach_tear_lower_right` low below the torn deck (`y = -0.26 m`, pitched `-78°`, scaled `0.56`) so Earth's blue limb sweeps unobstructed across the breach.
   - **Glare, night Earth & aurora rebalance**: Replaced the oversized sunrise quad (`11.5×7.2 m`) with a tight Limb-solved starburst (`4.2×2.8 m`), dropped drone `ValidationVolumetrics` beam intensities ~4× and tightened bloom (`threshold=1.12, intensity=0.26`), refined night Earth city lights into finer golden pinpoint clusters + delicate arterial webs, and shifted the double emerald aurora curtains rightward over the open limb (`vp ≈ 0.67..0.78, 0.56..0.58`).
   - **Cargo-to-bridle fix & `R-47` drone framing**: Fixed `MountCargoOnBridle` to instantiate in local space (`localPosition = Vector3.zero`) before offsetting by `-topCenterLocal` (`(0.3, 0.345, 0) -> (-0.3, -0.345, 0)`), moved `debrisRig` closer (`(4.35, 0.55, 4.10)`, scale `1.12`), angled `recovery_drone` (`scale=1.55`) into a clear 3/4 profile with `R-47` flank visible, and added non-shadow golden rim + cool aurora fill lights on `LayerExteriorRig`.

## Visual Comparison vs `references/07-Hull-Breach.png` & Honest Remaining Gaps

What matches well:
- Wide first-person edge-of-deck framing with slight roll (`-4°`), left curved `GF-731` wall (`△ GF-731 △` upright and left-to-right), strapped equipment pack below the band, receding ribbed tunnel on the left-center, perforated steel deck grating with white `>>>` chevrons.
- Unmodified shared EVA left glove gripping the yellow tether winch handle cleanly in lower-left foreground with zero green color bleed.
- Open ragged right breach exposing 36 hexagonal honeycomb cells, curved cable bundles, torn petals, crinkled gold MLI foil flaps, and unobstructed night Earth horizon with blue Rayleigh rim, golden city lights, delicate sunrise star burst, and waving emerald aurora curtains.
- `R-47` drone (`scale=1.55`) with dual translucent ice-blue volumetric headlight cones connected by a taut tow tether and millimeter-aligned 4-leg bridle to the suspended yellow cargo crate against starry black space.

Honest remaining gaps:
- **Foil & torn-edge micro-detail**: Procedural crinkled gold MLI foil flaps and Sculta rigid torn skin/cable loops are simpler and thicker than the shredded, fibrous Mylar sheets and delicate frayed wire nests in `references/07-Hull-Breach.png`.
- **Deep receding tunnel**: The far tunnel interior fades dark without the reference's deeper receding amber strip-light glow and slightly narrower left-shifted vanishing point (`vx ≈ 0.40` vs reference `~0.27`).
- **Equipment pack & wall weathering**: The strapped left-wall case reads slightly dark/contrasty in shadow (high saturation on the red/orange straps), and the hull wall panel grime is softer/less rust-streaked than the heavily oxidized painted metal in the reference.
- **`GF-731` angle & width**: `△ GF-731 △` is crisp and readable left-to-right, but slightly compressed horizontally at the steep grazing angle near the left border (`vx ≈ 0.00..0.14`).
- **Night Earth city lights**: Metropolitan hubs and arterial networks read crisply from the hero shot, but still look slightly geometric/sparse up close in `reference07_diag_drone_cargo.png` compared to photographic coastlines and denser cloud-veiled city glow.
- **Debris alignment in diagnostic close-up**: One small floating shard in `hull_breach_debris_rig` grazes in front of the drone's front headlamp bezel in `reference07_diag_drone_cargo.png` (clear in the hero view).
- **Winch framing**: The bottom of the winch spool and green status LED bar are slightly cropped by the bottom border in `reference07_same_angle.png`; raising the winch ~`0.05 m` or tilting pitch would expose more of the coiled rope and LED readout.
