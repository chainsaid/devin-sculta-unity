# Ghost-ring review 048 — stepped terrace backing and architectural face bays

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-047.md` and targets two linked open-arc problems documented since review 042:

1. the terrace backing plates and lattice strips still ran as long continuous radial facade planes;
2. many exposed opposite/inhabited faces still read as broad flat tan/orange wall fields rather than multi-story architecture.

The pass remains validation-proxy hard-surface geometry. It does not claim production facade design, final balcony railing systems, interior rooms, final window shading, final thermal/wear states or production architectural detailing.

## Terrace backing and lattice changes

The three terrace backing prototypes — inner, mid and outer — were rewritten from single continuous boxes into three hoop-direction backing segments each:

- each segment is now approximately `0.28 m` thick instead of the older thin facade plane;
- neighboring segments are radially stepped by roughly `0.19–0.25 m`;
- segment heights and axial positions differ slightly;
- the three segments use separate subtle substrate tones (`*_facade_substrate_a/b/c`) so the backing no longer reads as one uniform plane even where the radial step is nearly edge-on.

The warm/cool window strips were moved to follow the face of their corresponding stepped backing segment rather than remaining on the original single plane. This prevents the windows from floating in front of, or disappearing inside, the newly stepped substrate.

The lattice frames were also segmented. Vertical posts and upper/lower rails now follow the same three backing panels. Rail runs were deliberately extended through the transition posts after the first stepped version produced disconnected shells; the final version preserves the visual step while keeping the lattice physically connected.

## Architectural face bays

Added a reusable `terrace_positive_face_bay` prototype under `ghost_ring_assembly/rings/open_habitat/architecture/terrace_rows/opposite_face_bays`.

Each bay is a connected shallow facade assembly containing:

- a dark recessed face-parallel panel;
- a smaller warm emissive window insert;
- three narrow vertical fin strips with alternating dark/ivory tones;
- one deeper cantilevered sunshade plate;
- one lower utility mass.

The helper supports positive or negative radial projection. Six sparse cohort systems were placed:

- three inward/negative-row-face systems aligned to actual exposed terrace row masses;
- three positive/opposite-radial-face systems aligned to the corresponding outer row faces.

The final architectural scale is deliberately larger than the review-035 maintenance panels: approximately `1.3–1.55` times the first test version, giving bays roughly multi-meter facade presence rather than small wall patches. Total placed bay instances increased by `72` across the ring stations.

## Diagnostics and rejected placements

This pass required several visibility corrections rather than blind acceptance:

1. The first positive-face positions used z locations where the corresponding terrace row block did not actually have the assumed positive radial face. Those bays were real geometry but effectively missed the facade surface.
2. A backing-face placement test embedded negative bays behind the inward-facing row masses. The backing itself is not the foremost visible inhabited surface in those areas.
3. Small architectural fins and sunshades are edge-on in the close habitat camera, so coloring only those pieces was not a valid visibility test.
4. A temporary magenta diagnostic material was applied to the face-parallel recess panels. The first attempted diagnostic did not alter the correct material name and was discarded; after correcting it, the recess panels were confirmed visible but too small.
5. The bays were therefore scaled up to architectural size before acceptance. The diagnostic material was fully removed; no magenta/red diagnostic material remains in the authoritative source.

The cohort placement was also corrected so the inner/outer positive-face bays exist in the `skip0` rotation families that contain the approximately `-60°` modules inspected by the close habitat camera.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets.

Current assembly compile:

```text
OK parts=10 insts=10425
```

The instance-count increase from review 047 is `+72`, matching the 72 placed architectural bay instances.

Current assembly critique warning totals:

```text
1    lint[WARN|CONTACT_CHECK_INCOMPLETE]
1116 lint[WARN|PART_INTERSECTION]
42   lint[WARN|FLOATING_SHELL] total pre-existing warning count
1    lint[WARN|THIN_WALL] total remaining warning count
7    lint[WARN|GRAZING_GAP] total pre-existing warning count
0    positive-bay-specific FLOATING_SHELL warnings
0    positive-bay-specific THIN_WALL warnings
0    positive-bay-specific GRAZING_GAP warnings
```

The intersection count increased from `1105` to `1116`. This is consistent with the documented embedded hard-surface proxy approach: backing segments, lattice frames and bays intentionally overlap simplified terrace architecture. The contact checker still reaches its pair budget once, so the exact count is not treated as a precise quality metric.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=10435 slots=15077 material variants=893 aged meshes=2507 authored uv source meshes=440 (planar aging override)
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

Additional temporary habitat/open-arc crops and magenta visibility diagnostics were inspected. Those are generated inspection artifacts only, not authoritative validation cameras.

## Visual assessment against Reference-01

Improvements:

- the inhabited backing is no longer one continuous flat plane; close habitat views now show segment-to-segment tonal/value shifts and small radial offsets;
- the lattice reads more like construction attached to separate backing panels instead of a single printed grid;
- warm windows remain attached to the stepped substrate rather than floating;
- the new bays add occasional fin/sunshade silhouettes and deeper local occlusion in hero/iso open arcs;
- positive/opposite radial faces now have some architectural-scale relief rather than only small maintenance panels;
- the wide silhouette of the ring is unchanged; the additions are inside the inhabited arcs and do not alter the primary three-ring composition.

Remaining major gaps:

1. The final-material bays are still visually restrained. They are confirmed present, but many are small in projection, edge-on or occluded by existing terrace/pipe structure.
2. Large flat tan/orange fields remain in the close habitat view. Some of those are exterior armor/substrate rather than positive radial inhabited facades, so radial-face bays alone cannot solve them.
3. The backing steps are real but shallow relative to the ring scale; at some angles they read more as tonal rectangles than as deep architectural terracing.
4. The bays still use simple rectangular fins and sunshades. They lack railings, staggered balcony depth, interior darkroom cutouts, varied window brightness and imperfect occupancy.
5. Repetition is reduced but not eliminated; the same bay prototype is still recognizable when multiple cohorts are visible.
6. Broad tangential/end-wall surfaces inside the open arcs remain a separate unresolved flatness problem.

## Recommended next pass

1. Rework selected base armor tile rows directly with occasional larger missing panels, stronger offsets and per-row size variation; this is now the clearest remaining armor-side gap.
2. Add relief specifically to the broad tangential/end-wall surfaces visible inside the open arcs instead of assuming every flat facade is a positive radial surface.
3. Deepen a small number of architectural bays into true balcony/room volumes with railings and dark interior recesses, rather than increasing the count of shallow fin panels.
4. Vary bay height, width, window emissive intensity and fin spacing per cohort once the visible surface orientation is confirmed.
5. Keep the current backing segmentation as a base layer, but do not add another uniform lattice/grid system on top of it.
