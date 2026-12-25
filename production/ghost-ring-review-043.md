# Ghost-ring review 043 — segmented and selectively omitted hoop armor seams

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-042.md`. The target was the remaining long hoop-direction armor seam logic. Before this pass the front annular face, rear annular face, outer cylindrical rim and inner cylindrical rim each used mostly continuous arc-tube seams across every closed armor bay. At ring scale those continuous concentric witness lines reinforced a manufactured, lathe-like read instead of Reference-01's repaired, segmented and partly buried armor construction.

The work remains validation-proxy geometry. It improves construction rhythm and seam continuity; it does not claim final plate-edge damage, weld beads, fasteners or production wear masks.

## Geometry changes

### Front annular hoop seams

Replaced the two continuous front hoop seam systems with eight segmented systems:

- inner radius `51.30`: four uneven arc segments with multiple gaps;
- outer radius `56.70`: four uneven arc segments with different gap positions.

The segments remain embedded in the front armor skin and retain the existing dark seam material. They no longer form uninterrupted circles through each closed bay.

### Rear annular hoop seams

Replaced the three continuous rear hoop seam systems with fourteen segmented systems:

- inner radius `51.30`: four uneven segments;
- mid radius `54.00`: five uneven segments;
- outer radius `56.70`: five uneven segments.

Several initially longer rear segments produced paper-thin proxy warnings. They were split shorter rather than thickened, preserving the fine seam scale while keeping the strict proxy cleaner.

### Outer and inner cylindrical rim hoop seams

Replaced the continuous front/mid/rear hoop seam tubes on both cylindrical rim surfaces with segmented arcs:

- outer rim: eleven segmented systems;
- inner rim: eleven segmented systems.

These are the most visible hoop-direction lines in oblique armor-detail views. Segment lengths and gap locations differ between front, center and rear axial positions so the lines no longer read as a single continuous lathe groove around a bay.

### Selective center-seam omission

Added paired skip-cohort placement arrays for both closed-bay and outer-closed module sets. The optional center-hoop span segments now use complementary partial cohorts rather than appearing on every module. As a result, some bays keep only part of the center witness line, some carry a longer interrupted run, and some lose longer stretches entirely where replacement plating would plausibly have covered the seam.

This is still repetitive at the systemic level because the segment lengths are shared within each cohort. It is not yet per-plate unique damage. The important improvement is that the seam graph is no longer a complete continuous concentric grid.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets; no strict `WT` failure or nonzero `NM` count was found.

Current assembly compile:

```text
OK parts=10 insts=10271
```

The instance-count increase from review 042 is `+522`, caused by splitting continuous seam tubes into separate watertight segment parts. This cost is deliberate: separate parts avoid introducing multi-shell floating fragments inside one seam part.

Current assembly critique warnings:

```text
1    lint[WARN|CONTACT_CHECK_INCOMPLETE]
1093 lint[WARN|PART_INTERSECTION]
42   lint[WARN|FLOATING_SHELL] total pre-existing warning count
1    lint[WARN|THIN_WALL] total remaining warning count
0    segmented front/rear/outer/inner hoop-seam FLOATING_SHELL or THIN_WALL warnings
```

The total thin-wall count dropped from `12` in review 042 to `1`. The remaining warning is the pre-existing `assembly_open_copper_service_line` threshold-edge case. Segmenting the seam tubes removed the seam-related thin-wall warnings rather than hiding them with thicker geometry.

The intersection count increased from `1079` to `1093` because the seam segments remain intentionally embedded in armor panels as hard-surface proxy construction. This remains the documented validation-proxy warning category, not final clean contact modeling. The contact checker still reaches its pair budget once, so the exact count is not a stable quality metric.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=10281 slots=14367 material variants=834 aged meshes=2373 authored uv source meshes=424 (planar aging override)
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

## Visual assessment against Reference-01

Improvements:

- the oblique outer/inner rim seam lines now have real breaks instead of uninterrupted circular tube runs;
- selective omission makes the center witness lines uneven between bays, closer to partially covered or replaced panel seams;
- front/rear seam segmentation removes another source of perfect concentric manufacturing rhythm;
- the cleaner thin-wall state confirms that the new segmentation is geometrically tighter, not merely a visual cheat.

Remaining major gaps:

1. The change is subtle in the armor-detail crop because the seam tubes are thin relative to the ring scale and much of the frontal armor is already covered by the tile/patch field.
2. The replacement-plate field itself remains too regular and too clean. Reference-01 has larger tonal variation, stains, edge wear, missing patches, fasteners and less rectangular order.
3. Segmented arcs still repeat shared length patterns inside each cohort. A later pass should add per-module omission/phase variation or cover selected breaks with small lap plates rather than relying only on systematic gaps.
4. Large flat side plates and broad smooth armor fields still dominate the close view; the seam treatment alone cannot produce Reference-01's layered repaired-metal surface.
5. Missing-armor cavities still need irregular chipped edges and internal pipe stubs; continuous terrace backing planes, primitive spine ends, final material wear and final lighting remain unresolved.

## Recommended next pass

1. Add irregular chipped edge fragments and short internal pipe stubs around missing-armor cavities.
2. Add sparse lap plates/cover straps over selected hoop-seam breaks, with per-cohort omission so they do not become another repeated grid.
3. Reduce the regularity of the armor tile field itself: larger plate-size variation, occasional missing/offset tiles and stronger tonal/value grouping.
4. Segment and radially step the continuous terrace backing/lattice planes that still flatten the inhabited arcs.
5. Rebalance fill lighting/dark-structure response and the tank ochre oxidation treatment after the geometric damage pass.
