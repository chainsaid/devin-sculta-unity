# Ghost-ring review 047 — sparse hoop-seam cover straps

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-046.md` and addresses the remaining segmented front hoop seams. Review 043 had already broken those seams into shorter arc segments and selectively omitted rim hoop segments. The remaining problem was not continuity alone: the breaks still looked like procedural gaps in a manufactured pattern rather than repaired armor. Reference-01 has many small maintenance plates and cover pieces that interrupt seams without forming a second regular tiling system.

This pass adds only validation-proxy sheet geometry. It does not claim production fasteners, weld beads, buckling, gasket compression, paint breakdown or final edge wear.

## Geometry changes

Added four sparse curved cover-strap families under `ghost_ring_assembly/rings/armor_paneling/hoop_lap_straps`:

- inner-band light strap at the first inner seam gap: 5 instances;
- inner-band mid-tone strap at the second inner seam gap: 4 instances;
- outer-band dark strap at the first outer seam gap: 4 instances;
- outer-band warm strap at the third outer seam gap: 3 instances.

Total: 16 independent strap instances across the three ring stations.

The straps are small curved armor sheets oriented radially across the hoop-direction seam line. Their angular widths, radial widths, axial positions, thicknesses and tonal families differ. Placement is deliberately sparse and mixed between modules so one repeated repair motif does not appear at every seam break.

## Physical layering correction

The first implementation placed the straps too far outward. They rendered as small patches, but mesh-bound inspection showed roughly 8–10 cm of clearance above the standard armor tile surfaces, making them floating appliqués rather than attached cover plates.

The straps were lowered into the armor/seam layer before acceptance. Final local axial ranges are approximately:

```text
inner light:  z 4.968–5.042
inner mid:    z 4.961–5.029
outer dark:   z 4.965–5.035
outer warm:   z 4.972–5.048
```

For comparison, the standard front armor tiles generally end near z `4.935–4.978`, while older repair plates extend to roughly z `4.995–5.027`. The straps therefore overlap the tile/seam layer instead of hovering above it, while remaining slightly proud enough to read as added repair sheets.

## Validation material classification

`tools/unity-validation/Editor/GhostRingLookdevShot.cs` now classifies material names containing `hoop_lap` as armor for both procedural aging selection and material response. Without this correction the straps fell through to the hoop/structure branch because of their names, receiving the wrong validation aging scale and metal response even though they are armor plates.

This is validation-only classification, not final production texturing.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets.

Current assembly compile:

```text
OK parts=10 insts=10353
```

The instance-count increase from review 046 is `+16`, matching the 16 independent cover-strap instances.

Current assembly critique warning totals:

```text
1    lint[WARN|CONTACT_CHECK_INCOMPLETE]
1105 lint[WARN|PART_INTERSECTION]
42   lint[WARN|FLOATING_SHELL] total pre-existing warning count
1    lint[WARN|THIN_WALL] total remaining warning count
0    hoop-lap FLOATING_SHELL warnings
0    hoop-lap THIN_WALL warnings
0    hoop-lap GRAZING_GAP warnings
```

The intersection total rose only from `1104` to `1105`. This is not a precise measure of strap contact because the contact checker still reaches its pair budget once. Direct mesh-bound inspection was therefore used to verify the corrected strap/tile layering.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=10363 slots=14537 material variants=877 aged meshes=2435 authored uv source meshes=440 (planar aging override)
```

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_habitat_arc.png`
- `build/unity-validation/screenshots/ghost_ring_unity_service_detail.png`
- `build/unity-validation/screenshots/ghost_ring_unity_armor_detail.png`
- `build/unity-validation/screenshots/ghost_ring_unity_tank_close.png`

Temporary enlarged armor crops were also inspected. They are generated inspection artifacts only, not authoritative validation cameras.

## Visual assessment against Reference-01

Improvements:

- selected hoop-seam gaps are now visibly interrupted by small rectangular curved cover sheets rather than remaining bare procedural break points;
- the straps cross the seam radially instead of extending it, so they do not recreate the rejected continuous black-line/crosshair language;
- the low relief is believable at the current armor-detail camera scale and does not turn into graphic striping;
- mixed light/mid/dark/warm material families keep the repair pieces from reading as one stamped repeated kit part;
- the wide reference-axis view remains dominated by large patch masses, while the straps provide a second smaller maintenance scale.

Remaining major gaps:

1. The straps are still crisp rectangular sheets with no fasteners, spot welds, curled corners, buckling or scorching.
2. Each family repeats one shape; sparse placement hides this at wide scale but not in a dedicated hero close-up.
3. Coverage is front-face only. Rear-face hoop seams and inner/outer cylindrical rim seams do not yet have equivalent repair straps.
4. Interaction with the larger overlapped replacement plates is incidental rather than deliberately staged per repair story.
5. The base armor tile rows underneath still need direct rearrangement; cover straps are only a sparse overlay.
6. Continuous terrace backing planes, lattice planes and opposite-face facade relief remain larger unresolved Reference-01 gaps.

## Recommended next pass

1. Segment and radially step the remaining continuous terrace backing/lattice planes, then add relief on opposite-face inhabited surfaces.
2. Rework selected base armor tile rows directly with occasional larger missing panels, stronger offsets and per-row size variation.
3. Add equivalent sparse cover straps or repair plates to selected rear/rim hoop seams only after confirming which ones are visible in the main validation views.
4. If a hero armor camera is later required, add fastener rows/spot-weld witnesses and slight corner lifting to a very small number of straps rather than distributing them uniformly.
