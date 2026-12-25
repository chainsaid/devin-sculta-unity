# Ghost-ring review 029 — smooth spine pressure vessels, thinner armor seams and sparse large-scale aging

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-028.md`. It targets three of the most visible remaining assembly-scale artifacts:

1. the spine tanks still read as segmented copper pipe rather than the large smooth gold/ochre pressure vessels in Reference-01;
2. raised armor seams were so wide that they behaved like black vector lines at close range;
3. the validation grime system either disappeared at distance or returned as dense masonry/cork-like mottling.

## Geometry changes

### Spine pressure vessels

The old small `r=1.45 m`, `8.60 m` spine cylinders were replaced with larger `r=1.72 m`, `7.20 m` pressure-vessel bodies. The new layout uses twelve vessels in main and staggered paired rows around the spine:

- four main vessels on each side of the spine around `y=±20 m` and `±30 m`;
- additional staggered vessels near `y=±25 m`;
- radius-matched squashed spherical end domes;
- sparse center collars rather than dense hoop segmentation;
- split main/staggered support struts;
- small end valves and manifold necks for scale.

The tanks remain simplified assembly-scale proxies. They do not yet have the full cradle/manifold plumbing complexity of Reference-01, but they now read as smooth ochre pressure vessels rather than short copper pipe sections.

### Armor seam width

Reduced the width/radius of the raised armor witness seams:

- front/rear hoop seam pipes approximately halved;
- outer/inner rim hoop seam pipes approximately halved;
- outer axial seam strips reduced from approximately `0.46 m` to `0.20 m` tangential width.

They still provide visible manufactured panel subdivision, but no longer dominate the close-up surface as thick black strokes.

## Unity validation material/texture changes

- Heavy armor aging amplitude is now `0.22` rather than the earlier stronger experimental values.
- Armor aging UV scale is now `0.12`, so one procedural tile spans a much larger surface region.
- Broad blotches and medium patches use higher thresholds, making them sparse instead of covering half the armor.
- Directional staining thresholds were raised and fine speckle weight reduced.
- Generated grime, metallic/roughness and Earth textures now allocate mip chains and call `Apply(true, false)`, so high-frequency noise is actually mip-filtered instead of aliasing into dense pixel speckle.
- The validation camera far plane was extended to `2000 m`.
- The transparent atmosphere shell was separated slightly farther from the Earth surface.

The mip correction also removed the dotted white Earth-limb artifact seen in the previous wide renders. The horizon is still too smooth/simple compared with Reference-01, but it no longer has the obvious dashed silhouette defect.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets; no strict `WT` failure or nonzero `NM` count was found.

Current assembly compile:

```text
OK parts=10 insts=6029
```

Current assembly critique warnings:

```text
1  lint[WARN|CONTACT_CHECK_INCOMPLETE]
1379 lint[WARN|PART_INTERSECTION]
```

The intersection count remains in the intentional embedded-proxy range. The largest families are still vegetation clumps embedded in garden substrates/architecture, habitat detail pieces intersecting architectural masses, and tank/cradle/manifold hardware intentionally penetrating the simplified vessels. The contact checker still reaches its pair budget once; no floating-part failure was reported.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=6039 slots=7110 material variants=648 aged meshes=1962 authored uv source meshes=431 (planar aging override)
```

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_tank_close.png`

## Visual assessment against Reference-01

Improvements:

- spine tanks now read as larger smooth ochre pressure vessels, especially in the tank close-up;
- hoop/collar density no longer turns the tanks into copper pipe segments;
- armor surfaces are much closer to off-white painted metal with sparse directional staining;
- seam lines remain visible but no longer look like heavy vector artwork;
- wide views are cleaner because procedural noise is mip-filtered correctly;
- the Earth limb no longer shows the previous dotted white artifact.

Remaining major gaps:

1. The armor still has a repetitive cellular/panel-grid character. Solving it requires varying panel size, offset and replacement-patch distribution rather than simply changing noise amplitude again.
2. The tank rows can still read as serial sausages from some angles; the next pass should make the parallel-row grouping, cradle frames and manifolds clearer.
3. Interior architecture remains too dark and lacks the dense warm/cool point-window fabric of Reference-01.
4. Black spokes/cage members still dominate several views and need a clearer hierarchy between primary structure, secondary lattice and inhabited interior.
5. Continuous orange service lines still read as wires/rails rather than segmented pipe/cable runs.
6. Vegetation remains broad saturated strips plus ellipsoid blobs, without convincing edge variation or small-scale planting density.
7. The Earth backdrop is improved technically but remains compositionally horizontal and visually simple.

## Recommended next pass

1. Add dense small warm/cool window points across the high-rise and terrace-row clusters.
2. Add a dedicated habitat-arc diagnostic camera instead of relying on the current spine-dominated open-arc close view.
3. Reduce black cage dominance through selective member thinning/value separation rather than deleting the open structural cages.
4. Break continuous orange service lines into segmented pipe/cable runs with clamps and junctions.
5. Vary armor panel sizes/offsets and replacement-patch distribution to reduce the remaining masonry/cellular read.
6. Refine spine-tank parallel grouping, cradles and manifold plumbing rather than adding more hoop collars.
