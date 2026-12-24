# Ghost-ring review 037 — multi-size armor tiles and real missing-plate cavities

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-036.md` and targets the closed/service-bay front armor fields. The previous tile system already had seam jitter and tonal patches, but every tile still occupied the same three-by-three radial/angular grid. At wide and close framing the rings therefore retained a stamped honeycomb structure unlike the repaired, uneven armor in Reference-01.

The work remains validation-proxy geometry. It does not claim production pressure-shell damage, final fracture silhouettes, debris, scorching or decal-level edge wear.

## Geometry changes

### Multi-size, staggered armor tiles

The front tile field was regenerated as separate inner/mid/outer and small/wide/medium plate variants rather than one repeated tile prototype:

- angular plate widths now differ by column instead of every column sharing the same `9.3°` footprint;
- radial boundaries overlap or leave narrow shadow gaps instead of forming three perfectly continuous rows;
- each column receives a slightly different axial height, so wide plates can overlap neighboring smaller plates as manufactured replacements;
- per-module angular jitter and row stagger remain deterministic but no longer align vertically across all three radial rows.

Sixteen of the 162 possible front tile positions are omitted. The omissions are distributed across rows/columns and rings rather than clustered as a repeated damage motif.

### Real cutouts behind missing tiles

Added a shared local cutter set to closed and service-bay front panel prototypes. These cutters are normally hidden beneath the raised tile field; when a tile is omitted, the corresponding part of the continuous front skin is already open. This avoids the earlier cheap solution of simply placing a dark rectangle on top of intact armor.

The holes are deliberately smaller than the tile footprints. Present tiles continue to cover them, while omitted tiles expose only the central cavity rather than a perfectly tile-sized rectangular hole.

### Recessed understructure

Each omitted tile position receives a recessed dark backing plate plus hoop/radial ribs:

- backing is placed behind the front skin rather than coplanar with the tile surface;
- ribs sit between the backing and the opening, so close views read as cavity structure rather than flat black markings;
- backing/ribs overlap enough that the exposed-understructure parts no longer add `FLOATING_SHELL` or `THIN_WALL` warnings;
- the result is still a simplified maintenance-cavity proxy, not a fully modeled pressure-shell thickness or damaged edge.

### Cross-row repair plates

Added thirteen sparse cross-row repair plates in three size families. They bridge what were previously strict inner/mid/outer tile bands and sit slightly proud of the smaller tiles. This is the main wide-view break in the old three-row grid.

### Dedicated armor-detail validation view

`GhostRingLookdevShot.cs` now renders `ghost_ring_unity_armor_detail.png`. The view is aimed at a first-ring closed/service-bay armor field so tile size variation, cross-row repair plates and missing-plate cavities can be inspected directly instead of inferred from wide shots.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets; no strict `WT` failure or nonzero `NM` count was found.

Current assembly compile:

```text
OK parts=10 insts=9634
```

Current assembly critique warnings:

```text
1  lint[WARN|CONTACT_CHECK_INCOMPLETE]
1005 lint[WARN|PART_INTERSECTION]
0  exposed-understructure FLOATING_SHELL warnings
0  exposed-understructure THIN_WALL warnings
```

The intersection count remains in the documented intentional embedded-proxy range. The new tiles/repair plates/cavity backs intentionally intersect or embed in simplified host shell geometry. The contact checker still reaches its pair budget once, so the exact total is not a stable quality metric.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=9644 slots=12418 material variants=775 aged meshes=2159 authored uv source meshes=424 (planar aging override)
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

- wide views no longer show one uniform three-by-three tile grid on every closed armor module;
- small, medium, wide and cross-row plates create visible scale variation;
- missing tiles now read as actual small recessed openings in close view instead of flat dark rectangles;
- internal cavity ribs are visible at close range without becoming dominant wide-view noise;
- the armor detail camera confirms that repair plates are subtle tonal/height variations rather than black decals;
- the ring silhouette remains unchanged, so the improvement does not fight the established three-ring composition.

Remaining major gaps:

1. The cavities currently read as very clean maintenance vents. They need irregular edge wear, bent/flapping plate fragments, soot/dirt and less orthogonal internal structure before they can pass as damage or missing armor.
2. Some small black slits remain where fixed cutouts are only partly covered by jittered tiles. At present they are visually acceptable as seams/damage, but they are not yet intentional authored edge chips.
3. Long radial seam lines still cut across multiple plates and reinforce a manufactured grid. They should be broken or locally patched over.
4. The largest dark cross-row repair plate can dominate a module in some framings; material/wear variation should make it read as painted replacement armor rather than a void.
5. Rear armor still uses the older regular tile logic.
6. Cage dominance, facade depth, primitive spine ends, tank microdetail and final material/lighting remain larger unresolved gaps.

## Recommended next pass

1. Add elbow collars/support brackets to the sharpest irregular service-line bends and mount service junction boxes more explicitly to deck/cage structure.
2. Add a small number of parallel bundled service runs with uneven separation rather than more independent wires.
3. Break the long continuous radial armor seams and add a few bent/partially detached plate fragments around the new cavities.
4. Port the multi-size/missing-tile logic selectively to rear armor only where exterior cameras actually see it.
5. Continue tank cradle/manifold microdetail and facade-depth work after the service/armor checkpoint.
