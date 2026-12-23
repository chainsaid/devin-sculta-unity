# Asset review 031 — reference-02 repetition, aging, hull, canopy and earth convergence

- Date: 2026-12-24 local validation round; machine-report timestamps remain UTC
- Authoritative sources changed this phase:
  - `assets/sculta/docking_tunnel_service_dressing.sculta`
  - `assets/sculta/gf731_hull_service_wall.sculta`
- Validation-only implementation changed this phase:
  - `tools/unity-validation/Editor/ReferenceTwoSameAngleShot.cs`
- Generated review artifacts: ignored `build/sculta/*.glb`, `build/sculta/*.png`, `build/sculta/*.log`
- Unity validation counterpart: `production/unity-validation-012.md`

## Scope

This is the sixth-phase reference-02 continuation. Phase 5 established that validation-only post-processing, separated lighting and procedural aging could materially improve the frame, but it also exposed new artifacts:

1. the procedural grime could read as regular horizontal wood grain or sensor noise;
2. the tunnel still read as exact concentric repeated hoops with too little occlusion;
3. hidden canopy glazing made the cockpit read as an open frame rather than a glazed pressure canopy;
4. the right GF-731 wall still risked reading as a flat exhibition panel rather than the near surface of a very large ship;
5. Earth/clouds remained too graphic and hard-edged;
6. bloom needed tighter control around emissive details.

This phase therefore focuses on reducing procedural, repetitive and low-poly validation cues rather than simply adding more noise. The fixed camera/composition is unchanged: position `(0, 1.170, -0.900)`, target `(0, 1.120, 7.4)`, FOV `69`, output `1600 × 900`.

Sculta remains the exclusive production modeling tool. No Blender or external texture assets were used. The `.sculta` masters remain authoritative. All lighting, post-processing, generated UVs, generated textures, material clones, visibility masks and per-renderer variation described here are disposable Unity validation preview treatment, **not** a production texture/decal/material phase.

## Production geometry versus validation-only treatment

### Authoritative production geometry changed

Two production masters changed:

- `assets/sculta/docking_tunnel_service_dressing.sculta`
- `assets/sculta/gf731_hull_service_wall.sculta`

The tunnel service dressing gained two small but important manufactured occlusion silhouettes:

- `temporary_air_line_drop`: a yellow temporary service/air line looping inward from the duct side;
- `loose_tray_cable_loop`: a red loose cable loop hanging inward from the cable-tray side;
- each received a small end coupler;
- the two lines were thickened after the first rendered pass so they remain legible at docking distance.

Final strict evidence:

- `temporary_air_line_drop`: `V=72 F=62 WT=ok NM=0`, bbox `[0.86,-0.44,0.66]..[1.41,0.37,1.50]`, size `[0.55,0.82,0.84]`;
- `loose_tray_cable_loop`: `V=60 F=50 WT=ok NM=0`, bbox `[-1.44,-0.43,0.80]..[-1.02,0.37,1.51]`, size `[0.42,0.80,0.70]`.

The hull wall's dark panel-seam backing strips were corrected from thin surface-applied-looking strips into better seated recess backing:

- seam prototype widths reduced from `0.036` to `0.030`;
- backing depth/position moved from `y=-0.126` to `y=-0.0925` in source coordinates;
- the change removes the worst grazing-gap/surface-line read while preserving the physical panel-layout cadence.

No gloves were further micro-sculpted. No random prop clutter batch was added.

### Validation-only preview treatment changed

Everything below exists only inside the disposable Unity validation composition:

- rewritten deterministic grime generation;
- generated planar UV copies and per-renderer texture-scale/offset variation;
- service-dressing visibility masks and small deterministic rotations per tunnel repeat;
- tunnel practical-light intensity/position/radius jitter and selective dimming;
- per-module tunnel value scaling and emissive lamp-lens variation;
- validation-only hull scale/yaw composition, material muting and identity-band emphasis;
- generated Earth texture distribution;
- very low-alpha canopy glazing copies;
- restrained bloom values.

None of that is written back into `.sculta`, GLB production materials, or a reusable production texture pipeline.

## Strict validation status

After the final `.sculta` edit, `tools/validate_sculta_assets.sh` completed with exit status `0` for all **33** masters. A scan of all generated strict logs found **zero** parts with `WT` other than `ok` or `NM` other than zero.

| Asset | Sculta strict result | Parts | Instances | Generated GLB size | GLB nodes / mesh nodes | Unique meshes / primitives | GLB materials |
|---|---:|---:|---:|---:|---:|---:|---:|
| `docking_mouth_armor_collar` | pass, unchanged this phase | 27 | 226 | 300,040 bytes | 281 / 253 | 49 / 300 | 47 |
| `gf731_hull_service_wall` | pass | 56 | 126 | 317,056 bytes | 221 / 182 | 74 / 182 | 49 |
| `docking_tunnel_midsection` | pass, unchanged this phase | 29 | 238 | 302,480 bytes | 296 / 267 | 72 / 267 | 56 |
| `docking_tunnel_service_dressing` | pass | 33 | 85 | 183,268 bytes | 149 / 118 | 54 / 118 | 37 |
| `cockpit_console_canopy` | pass, unchanged this phase | 128 | 307 | 994,776 bytes | 538 / 435 | 173 / 447 | 78 |
| `pilot_station_crew` | pass, unchanged this phase | 51 | 84 | 258,616 bytes | 190 / 135 | 58 / 135 | 33 |

The tunnel dressing lint output includes documented `PART_INTERSECTION` records where the new loose cable loop and temporary air line emerge from or contact their tray/duct/coupler hosts. Those intersections are intentional hard-surface contact/emergence for this static validation geometry, not watertight or manifold failures.

The hull wall lint output still includes documented seam/cavity/fastener intersection records. The remaining contacts are intentional layered manufacturing: recess backing, panel edges, cavity liners, cover hardware, fasteners and service equipment bedding into one another. Strict watertight/non-manifold status remains clean.

## Validation-only aging correction

The phase-5 grime texture had too much directional continuity. On the large right hull it could visually organize into horizontal banding, reading more like wood grain or sensor noise than dirt, old paint or metal wear.

The sixth-phase generated texture was rewritten rather than intensified:

- noise coordinates are domain-warped by two independent tileable fBm fields;
- streaks are no longer a single dominant direction: separate elongated noise fields at approximately `5 × 13` and `13 × 5` frequencies are thresholded and mixed;
- broad blotches dominate over fine detail;
- medium-frequency patchiness contributes dirt without high-contrast striping;
- fine noise contribution is only `0.05` of the dirt mixture;
- scratch contribution was reduced and thresholded much more aggressively;
- heavy/medium/subtle amplitudes are now approximately `0.34 / 0.23 / 0.14` in the generator call, with the actual dirt scale lowered inside the texture formula;
- each non-luminous validation material clone receives deterministic texture offsets and a tile-scale variation in the `0.88–1.14` range.

This is still multiply-only preview color variation over generated planar UVs. It is not triplanar world-space shading, authored UV texturing, baked dirt, roughness variation, normal/AO mapping, edge wear or decals. The accepted result is intentionally subtle; reducing false artifact readability was prioritized over maximum visible grime.

## Tunnel repetition and occlusion correction

The validation composition no longer spares most repeated modules from dressing. All **15** tunnel repetitions now instantiate the production service-dressing tile, but validation-only visibility masks deliberately stagger continuous systems:

- pipe modules: `0,1,2,4,5,6,8,9,11,12,13`;
- cable-tray modules: `1,2,3,5,6,8,9,10,12,13`;
- service-duct modules: `0,1,3,4,5,7,8,10,11,13,14`;
- walkway modules: `2,3,4,7,8,11,12`;
- patch panels: `0,3,5,8,10,13`;
- floor dressing: alternating even modules;
- work lights: most but not all modules;
- diagnostic drops: `1,6,10`;
- temporary air-line drops: `3,8,12`;
- loose cable loops: `5,11`.

Pipe, tray and duct groups also receive small deterministic rotations of roughly ±1.4–2.2 degrees around the tunnel axis. This does not alter the underlying `0.98 m` tunnel pitch or alignment; it interrupts the exact visual repetition of service lines.

Practical-light placement, radius and intensity are now deterministically jittered. Two practicals are selectively weakened, creating partial light-out pockets instead of a perfectly regular alternating cadence. Tunnel modules additionally receive deterministic per-module value scaling, while lamp lenses receive per-renderer emissive variation and occasional strong dropouts.

These are arrangement/lookdev measures only. The tunnel remains fundamentally modular and much cleaner than the reference.

## Hull, mouth, canopy and earth treatment

### Right GF-731 hull

The validation composition now uses the production service wall at position `(3.48, 2.10, 7.15)`, yaw `-108` degrees and validation scale `1.18`. The scale/yaw are composition transforms only; the authoritative master remains its validated physical service-wall size. The hull key light and broad grime remain restrained, while the identity band keeps more of its ochre/yellow paint value so `GF-731` remains readable.

The result is improved: the wall reads more like a large sunlit ship surface cropping the frame. It still does not become a curved fuselage; the flat-service-wall limitation remains structural.

### Mouth damage silhouette

No additional mouth production geometry was added in phase 6. The phase-5 inward-drooping damage cables remain visible. Validation aging/lighting and the hull scale revision preserve them without making them the main subject. They remain rigid hard-surface tubes rather than flexible cables.

### Canopy glazing experiment

Canopy glazing was re-enabled only as very low-alpha validation copies:

- front panes alpha `0.060`;
- side panes alpha `0.080`;
- other panes alpha `0.065`;
- edge material alpha `0.22`;
- high smoothness `0.88` on panes, lower on edges;
- metallic forced to zero;
- cast/receive shadows disabled.

The HUD combiner remains hidden. Artificial reflection-streak geometry was tried and then reverted because it did not produce a convincing glass layer in the fixed validation render. Keeping the subtle glazing is harmless but still not a real glass shader; there are no reflection probes, screen-space/ray-traced reflections, smudges or physically meaningful canopy transmission. This failed reflection experiment is recorded rather than treated as a blocker.

### Earth and exterior

The generated Earth texture now uses domain-warped ocean and cloud noise with broader cloud masks and softened detail. The texture is offset in UV so the camera-facing portion contains a less uniform cloud mass. The coarse geometric cirrus strip overlays remain reduced rather than removed.

The final horizon no longer reads primarily as hard-edged sticker strips at first glance, but it is still a primitive-sphere/texture validation approximation rather than volumetric atmosphere or real cloud cover.

Exterior cargo and ring fragments retain the phase-5 preview aging and remain sparse. They were not substantially expanded in this phase because adding debris density would risk distracting from the docking read.

## Controlled bloom/post-processing

The post stack remains ACES/contrast/vignette/thin-grain based, but bloom was tightened:

- threshold `0.78` instead of `0.72`;
- intensity `0.52` instead of `0.62`;
- scatter `0.55` instead of `0.62`.

Console button/lens emissive materials are also selectively damped. The final frame keeps local practical glow without broad full-frame fogging.

## Visual iteration record

Multiple complete `reference02_same_angle.png` frames were generated and inspected during the phase. Macro crops were diagnostic only; acceptance was based on the full frame.

1. **Aging-texture proof:** candidate generated textures were inspected directly before scene integration. The revised texture had broader stains/blotches rather than the old dominant horizontal banding.
2. **First full de-repetition render:** tunnel dressing appeared at every repeat with staggered runs; occlusion improved, but the new service lines were initially too thin and some surface aging still felt overly fine.
3. **Silhouette correction:** temporary air-line and loose cable loop radii were thickened in authoritative geometry and strict validation was rerun.
4. **Hull-seam correction:** the seam backing was reseated and the result no longer read as strongly surface-applied graphic striping.
5. **Hull/earth/canopy iteration:** hull scale and identity color, earth cloud alignment/detail, low-alpha glazing and bloom were adjusted through several full renders.
6. **Reflection-streak experiment:** artificial streak overlays were tested, judged unsuccessful in the fixed frame and reverted.
7. **Final post-revert render:** the accepted frame uses the low-alpha glazing, no artificial reflection streak overlay, stronger hull identity color and the softer Earth treatment.

At least two complete-frame visual iterations were exceeded. The final accepted image was inspected again after the final full Unity validation and same-angle rerender.

## Objective tonal comparison

Approximate Rec.709 PNG luminance statistics over the full frame, using the same simple measurement method as the prior report rather than a color-managed scene-linear measurement:

| Image | Mean | p10 | p90 | Std dev |
|---|---:|---:|---:|---:|
| phase-5 final | `0.1516` | `0.0000` | `0.4488` | `0.1810` |
| phase-6 final | `0.1603` | `0.0039` | `0.4539` | `0.1773` |
| reference | `0.2537` | `0.0577` | `0.5595` | `0.1987` |

The numerical change is modest because phase 6 was not intended as another brightness/contrast push. The improvement is primarily qualitative: less false directional aging, more irregular tunnel service occlusion, a stronger large-hull read and a less sticker-like Earth. The final image remains darker and less tonally rich than the reference.

Final same-angle log summary: **464 shared materials scanned, 396 tuned, 68 luminous skipped/categorized, 6,199 piecewise variants, 6,026 procedural-aging mesh assignments, 375 tunnel lamp-lens variations**. These counts measure validation-scene copies/assignments only.

## Visual result: honest judgment

The final image has visible improvement over phase 5 in the specific problem areas targeted by this phase:

- grime no longer dominates the right hull as obvious horizontal wood grain or sensor noise;
- tunnel repetition is visibly weakened by staggered pipes/trays/ducts/walkways, localized occlusion loops/drops, per-module value differences and uneven practical/lens intensity;
- the right hull crops the frame more like a large ship surface and retains readable `GF-731` identity;
- panel seams read more as physical recesses and less like surface graphics;
- Earth has softer cloud masses and less hard-edged sticker behavior;
- bloom is more controlled around practicals and console lights;
- mouth damage cables remain present without taking over the composition.

The image is still clearly a validation/low-poly render. The tunnel remains circularly modular, the hull is still a flat slice, glass has no convincing reflected environment, surface aging is still procedural color multiplication, and the exterior/Earth remain approximations. This phase reduces false artifacts; it does not reach final cinematic production lookdev.

## Remaining gaps

- Generated planar UVs can still seam, stretch or orient grime inconsistently across complex parts.
- The aging texture is not an authored PBR set: no production albedo/roughness/normal/AO/edge-wear/decal workflow exists yet.
- There is no true triplanar/world-space production material system or baked large-scale dirt continuity across separate parts.
- The tunnel remains a repeated `0.98 m` module with limited kit variation; real reference-like density would require authored damage, cable bundles, construction platforms, deeper side bays and much more irregular occlusion.
- The loose service lines are rigid hard-surface tubes, not flexible cable simulation.
- The right GF-731 hull remains a flat service-wall slice rather than a curved fuselage shell or neighboring hull-module system.
- Canopy glazing is only a subtle transparent preview; the reflection-streak experiment failed and was reverted. Real glass requires reflection probes/SSR/ray tracing or authored reflection cards, correct transmission, smudges and edge lighting.
- Earth remains a primitive sphere with generated color texture plus reduced geometric cirrus strips; no volumetric atmosphere/cloud layer is present.
- Exterior station/debris construction remains too sparse.
- Console/HUD/screen graphics remain validation geometry/materials; no final shader, scanline, smudge, reflection, label/decal or font system is present.
- Gloves remain the accepted phase-4 validation-grade padded forms and were intentionally not further micro-sculpted.
- No production texture/decal phase, collision validation, hand rig, cable dynamics or gameplay validation is claimed.
