# Ghost-ring review 049 — base armor filler rows

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-048.md` and targets the front armor tile field itself rather than adding another repair applique layer. The armor already had multi-size tiles, oversized replacement plates, hoop-seam straps and damaged cavities, but large areas of continuous pressure shell still remained visible as flat ivory/tan fields.

The goal of this pass was narrow: cover selected shell expanses with larger base-row armor sheets, expose one aligned missing-tile cavity, and avoid the checkerboard artifact that a stronger tonal experiment produced.

This remains validation-proxy curved sheet geometry. It does not claim production fasteners, weld seams, buckling, paint breakdown, final edge wear or final damage narration.

## Rejected experiment

The first attempt changed all nine base tile prototypes at once:

- narrow/medium tiles became smaller;
- wide tiles became broader;
- axial offsets were strengthened;
- each family received a more distinct tonal value.

A/B inspection against the review-048 render showed that this was not a clear improvement. The smaller narrow/medium tiles increased the mosaic/checkerboard feeling, especially in the armor-detail view, while the wide reference-axis view barely improved. The tonal grouping also risked reading as pasted dark rectangles rather than aged manufactured armor.

That experiment was rejected. The nine original base tile prototypes were restored instead of committing the weak version.

## Final geometry changes

### Large base filler rows

Added three large filler-tile prototypes under `ghost_ring_assembly/rings/front_armor_tiles/filler_rows`:

- inner filler row: radially approximately `49.02–52.08`, angular width `8.8°`;
- mid filler row: radially approximately `51.95–55.35`, angular width `9.6°`;
- outer filler row: radially approximately `55.22–58.72`, angular width `9.2°`.

These are part of the base armor rows, not cross-row repair plates. They use restrained inner/mid/outer armor tonal families and the same edge-material language as the existing tiles.

Each family has nine placements distributed across the three ring stations. The closed central module around `-50°` receives three brick-staggered hoop positions per radial band; other closed modules remain sparse. This is deliberately uneven rather than a complete uniform second tiling system.

### Missing-tile exposure

Removed one wide base tile from each of the inner/mid/outer rows in the central ring near `-50°`. Those tiles were covering the already existing jagged missing-armor cavity at that location.

The central `midouter` oversized replacement plate was also moved from `-52°` to `-262°`, within another closed armor module. This preserves the sparse repair-plate count but stops it from hiding the cavity and dominating the armor-detail view.

### Grazing correction

The first outer filler placement produced one new `GRAZING_GAP` warning against an oversized plate at only about `0.002 m` separation. The outer filler tile was rotated farther away from that plate. The warning total returned to the pre-pass baseline.

## Visibility diagnostic

A temporary magenta filler-tile material was used only to verify whether these large base-row sheets were actually visible in the validation cameras. The diagnostic showed strong visibility in `armor_detail`, `reference_axis` and `hero`, particularly on the central closed module. The magenta material was then fully removed and replaced with restrained armor materials.

No diagnostic red/magenta material remains in the authoritative source.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets.

Current assembly compile:

```text
OK parts=10 insts=10449
```

Net instance-count change from review 048:

```text
+27 filler row instances
- 3 omitted wide base tiles
= +24 net instances
```

Current assembly critique warning totals:

```text
1    lint[WARN|CONTACT_CHECK_INCOMPLETE]
1125 lint[WARN|PART_INTERSECTION]
42   lint[WARN|FLOATING_SHELL] total pre-existing warning count
1    lint[WARN|THIN_WALL] total remaining warning count
7    lint[WARN|GRAZING_GAP] total pre-existing warning count
0    filler-row FLOATING_SHELL warnings
0    filler-row THIN_WALL warnings
0    filler-row GRAZING_GAP warnings
```

The intersection count increased from `1116` to `1125` because the filler rows intentionally overlap the simplified pressure shell and existing tile layers. This remains the documented embedded hard-surface proxy warning category. The contact checker still reaches its pair budget once, so the exact count is not a stable quality metric.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=10459 slots=15125 material variants=897 aged meshes=2531 authored uv source meshes=464 (planar aging override)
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

Additional temporary A/B composites against the review-048 baseline were inspected. They are generated inspection artifacts only, not authoritative validation cameras.

## Visual assessment against Reference-01

Improvements:

- selected continuous pressure-shell expanses are now interrupted by larger curved base-armor sheets rather than only small repair pieces;
- the visible central closed module has more brick-like hoop staggering without becoming a uniform second grid;
- the filler rows remain tonally restrained, avoiding the rejected checkerboard/pasted-rectangle artifact;
- the `-50°` missing-tile cavity is no longer intentionally covered by the large central `midouter` replacement plate;
- wide ring views remain visually close to the prior silhouette while gaining small additional panel-scale variation.

Remaining major gaps:

1. The improvement is still subtle in the armor-detail camera. Large flat shell/plate areas remain, especially in the upper central closed module.
2. The exposed `-50°` cavity is geometrically real but still not a strong hero read at the current camera angle; other tile layers and the viewing angle reduce its impact.
3. The filler rows share one shape per radial band, so their repetition can still be recognized in close-up.
4. The continuous pressure shell itself is still visually too clean; base tiles alone cannot produce Reference-01's layered grime, streaking, edge wear and repaired-metal history.
5. Broad tangential/end-wall surfaces inside open arcs remain unresolved and are now a higher-value target than further small armor tiling changes.

## Recommended next pass

1. Add relief specifically to the broad tangential/end-wall surfaces visible inside the open arcs; do not continue pushing small armor-tile variations until those flat architectural walls are addressed.
2. Deepen a small number of shallow architectural fin bays into true balcony/room volumes with railings and dark interior recesses.
3. If another armor pass is needed, vary filler-row width/height per prototype and add sparse fasteners/edge wear only after checking that they are visible at the validation camera scale.
4. Consider validation-material grime/streaking on the continuous pressure shell itself, since geometry-only panel coverage cannot solve all flatness.
