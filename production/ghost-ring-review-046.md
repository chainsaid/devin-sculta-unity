# Ghost-ring review 046 — oversized overlapped armor replacement plates

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-045.md` and targets the front armor tile field. The field already had three angular tile widths, radial-row offsets, sparse repair plates, broken seams and real missing-plate cavities, but the broad armor surface still read as a systematic grid of similarly sized plates. Reference-01 armor is more aggressively patched: large replacement sheets overlap smaller panels, adjacent plates have different tonal families, and some panel edges step rather than aligning to the base grid.

The work remains validation-proxy geometry. It does not claim production plate buckling, fractured corners, fasteners, weld beads, scorching, authored UVs or final edge-wear shading.

## Geometry changes

Added five sparse oversized replacement-plate systems on the front armor face, with 26 total instances distributed across the three ring stations:

- inner/mid two-band plates: 6;
- mid/outer two-band plates: 6;
- wide inner-band plates: 5;
- wide outer-band plates: 5;
- narrow-angle full-height plates: 4.

The placements are restricted to existing closed/bay armor modules. They are not randomly peppered across open inhabited arcs.

Each oversized plate prototype is now a small overlapped-sheet assembly rather than one monolithic curved rectangle:

- one sheet carries the main extent;
- a second sheet overlaps it radially or angularly;
- the second sheet is slightly prouder axially and usually has a shortened/inset edge;
- the two sheets use related but distinct warm/light/mid/dark armor material families.

This creates tonal grouping and visible lap seams from actual sheet layering rather than painted seam lines.

## Rejected intermediate experiments

Two intermediate approaches were tested and not retained:

1. The first single-sheet oversized plates improved the wide silhouette but were too clean in close-up; they read as flat rectangular decals.
2. Thin dark lap strips were then added. The first versions were effectively invisible because they projected only about 2–3 cm above the plate. When raised enough to read, they became wide black crosshair-like lines across the plate. That was too graphic and not credible armor construction.

The final overlapped two-sheet construction replaces those strip experiments. The black-cross version is intentionally not part of the final design.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets; no strict `WT` failure or nonzero `NM` count was found.

Current assembly compile:

```text
OK parts=10 insts=10337
```

The instance-count increase from review 045 is `+26`, matching the 26 independent oversized replacement-plate instances.

Current assembly critique warnings:

```text
1    lint[WARN|CONTACT_CHECK_INCOMPLETE]
1104 lint[WARN|PART_INTERSECTION]
42   lint[WARN|FLOATING_SHELL] total pre-existing warning count
1    lint[WARN|THIN_WALL] total remaining warning count
0    oversized-plate FLOATING_SHELL warnings
0    oversized-plate THIN_WALL warnings
0    oversized-plate GRAZING_GAP warnings
```

The intersection count increased from `1099` to `1104`. This is expected because the replacement plates intentionally overlap the existing armor tile field and sometimes each other as embedded hard-surface proxy construction. The contact checker still reaches its pair budget once, so the exact count is not a stable quality metric.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=10347 slots=14505 material variants=872 aged meshes=2419 authored uv source meshes=424 (planar aging override)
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

- the reference-axis and hero views now have larger armor tonal masses instead of only small repeated tile rectangles;
- the armor-detail crop shows clear plate-to-plate tonal grouping without relying on the procedural grime texture alone;
- the visible full-height replacement plate reads as two overlapped curved sheets with different tones rather than a single flat decal;
- additional mid/outer oversized plates break the lower armor field and partially cover the systematic base grid;
- the plates remain sparse enough that they do not become a second uniform tiling scheme.

Remaining major gaps:

1. The new sheets are still crisp rectangular curved panels. They lack buckling, curled corners, irregular perimeter damage, fasteners, spot welds and scorching.
2. Every instance in a family repeats the same internal overlap layout. Rotation and sparse placement hide this at wide scale, but it would become visible in a hero close-up.
3. The base tile grid underneath is still systematic; this pass covers it in places rather than redesigning the tile layout itself.
4. Rear-face and rim armor tiling remain much more uniform than the front face.
5. Some oversized panels may cover existing cavity positions. That is plausible as repair plating, but the interaction is not yet deliberate per-cavity storytelling.
6. Continuous terrace backing planes, opposite-face facade relief and sparse hoop-seam lap straps remain unresolved.

## Recommended next pass

1. Add sparse lap plates/cover straps over selected hoop-seam breaks, using the successful overlapped-sheet approach rather than dark painted strips.
2. Segment and radially step continuous terrace backing/lattice planes that still flatten the inhabited arcs.
3. Continue opposite-face facade relief so inward-looking pod/terrace surfaces do not remain flat embedded walls.
4. Rework selected base tile positions directly: occasional larger missing panels, offset plate rows and stronger per-row size variation rather than relying only on overlay plates.
5. If a future hero armor shot needs it, add sparse fastener rows/spot-weld witnesses and subtle corner lifting to a small number of replacement plates.
