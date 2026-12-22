# Asset review 017 — wayfinding variants, small-text readability and curved mounting

Date: 2026-12-23
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/gf731_wayfinding_kit.glb build/sculta/gf731_curved_wayfinding_variant.glb`

## Validation result

Both wayfinding assets pass strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. The complete asset batch also passes `tools/validate_sculta_assets.sh`. Both GLB files parse cleanly, preserve shared mesh instancing and have no duplicate material names.

| Asset | Parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | GLB primitives | Materials | Source-space overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| `gf731_wayfinding_kit` | 48 | 117 | 220 | 165 | 40 | 165 | 12 | 2.46 × 0.056 × 1.08 (X width × Y depth × Z height) | 220 |
| `gf731_curved_wayfinding_variant` | 10 | 18 | 40 | 28 | 11 | 28 | 10 | 0.754 × 0.176 × 0.810 (X width × Y depth × Z height) | 23 |

No duplicate glTF material names are present. The inspector reports glTF-axis sizes as `2.460 × 1.080 × 0.056 m` for the flat kit and `0.754 × 0.810 × 0.176 m` for the curved variant; the depth/height axes are reordered by the normal Z-up/glTF export convention.

## Flat-kit expansion and readability refinement

### New modular variants

The existing flat demo wall was extended only to the right, preserving every original sign position. It is now `2.46 m` wide rather than `1.82 m`. The new right-hand variant column contains five independently grouped signs:

- `CRYO` compartment plate, `560 × 180 mm` backing, ivory face and cyan pipe/service key;
- `B-12` compartment plate, `560 × 180 mm` backing, ivory face and ochre priority stripe;
- `DANGER` plate, `560 × 180 mm` backing, red enamel face, black key stripe and white raised text;
- left-direction `EXIT` plate, `560 × 140 mm` backing, arrow-then-text reading order;
- right-direction `EXIT` plate, `560 × 140 mm` backing, text-then-arrow reading order.

All five variants use the same layered backing/face construction and shared slotted screw/washer fastening system as the original kit. Twenty additional screw/washer positions bring the flat-kit fastening total from 34 to 54 shared-position pairs.

### Small-text corrections

The second-round feedback correctly identified the small `AIRLOCK` label as fragile at iso distance. The refinement therefore uses enlargement and re-layout rather than adding more small print:

- `AIRLOCK`: `52 mm` → `66 mm` cap height; direction plate widened `680 → 760 mm` and shifted right to preserve separation from neighboring signs;
- `O2 LINE`: `46 mm` → `54 mm` cap height;
- data-plate `GF-731`: `50 mm` → `56 mm` cap height;
- data-plate `D-04`: `38 mm` → `46 mm` cap height;
- new `CRYO`/`B-12`: `68 mm` cap height;
- new `DANGER`: `64 mm` cap height;
- new `EXIT` direction variants: `52 mm` cap height with short four-letter wording and large solid arrows.

The built-in Sculta `text3d` typeface remains a segmented industrial stencil font. Its strokes are therefore not a custom continuous GF-731 typeface, but the larger cap heights, shorter words and increased plate area make the small labels substantially more readable in both front and iso inspection.

## Curved corridor-mounted variant

Created `assets/sculta/gf731_curved_wayfinding_variant.sculta` as a separate mechanism/mounting master so the flat sign kit remains easy to inspect.

The variant contains:

- a true curved corridor-wall sheet, approximately `754 mm` chord width × `810 mm` high × `176 mm` depth;
- curved dark backing and face sheets made with `sheet(...)` solids, not flat cards;
- curved top/bottom retaining rails following the same wall radius;
- two raised safety-yellow arrows positioned tangentially at ±16° around the curve;
- a flat central `EXIT` insert plaque, deliberately used where bending small text around the sheet would harm readability;
- eight slotted screw/washer pairs: four tangential curved-band fasteners and four flat insert fasteners;
- curved dark wall edge strips for context.

The curved construction uses a `700 mm` centerline radius. Backing/face/rail radii are progressively larger so the layers sit physically proud of the wall toward the viewer instead of z-floating at a constant offset.

## Visual inspection and correction passes

### Flat kit

The first expanded 900 px front render was inspected at full size, in an enlarged right-column crop and in an enlarged `AIRLOCK` crop. `CRYO`, `B-12`, `DANGER`, both `EXIT` directions and the enlarged `AIRLOCK` were readable. The crop also showed that several colored key stripes were directly underneath the corner screw/washer stacks, making the fasteners visually muddy and creating unnecessary stripe/hardware intersections.

A purposeful correction pass shifted the `A-07`, `O2 LINE`, `CRYO`, `B-12` and `DANGER` color/priority keys inward clear of the screw positions. This reduced the flat-kit lint count from 226 to 220 by removing six avoidable intersections while preserving intentional layered plate/contact overlaps. The corrected front render, right-column crop and final 900 px iso were inspected again; the key stripes now read as clean inset service-color bars and the screw heads remain distinct.

### Curved variant

The first curved iso render was inspected. The curved wall and nested sign sheets read correctly, but the decorative yellow end flow ticks overlapped the arrows so heavily that the arrows appeared as small grey fragments inside orange blocks. A purposeful correction pass removed those occluding ticks and changed the arrows themselves to safety yellow. The second iso was inspected again, after which the wall material was lightened slightly to improve separation of the dark sign band. Final iso and front renders were inspected: the curved sheet silhouette, left/right arrows, central `EXIT` insert and fastener stacks are all readable.

## Interpreting the lint warnings

### `gf731_wayfinding_kit` — 220 warnings

All 220 lint items are `PART_INTERSECTION`. There are no watertight failures, non-manifold edges, floating shells, thin-wall warnings, extreme-aspect warnings, grazing micro-gap warnings or compiler clamp warnings in the final log.

The warning count increased from review 011's 140 because the kit gained five layered sign assemblies and 20 additional screw/washer pairs. The intersections are deliberate manufactured-contact overlaps:

- face plates overlap backing plates and backing plates overlap the demo wall;
- raised text, arrows, chevrons, stripes and key bars penetrate their sign faces;
- each screw intersects its washer and the plate face as clamped hardware;
- backing/face/graphic stacks remain separate production layers rather than baked single solids.

The color-key correction intentionally removed avoidable screw/stripe contact where it was visually confusing. Remaining screw/plate and graphic/plate contact is expected for a hard-surface master and still requires Unity close-up z-fighting review.

### `gf731_curved_wayfinding_variant` — 23 warnings

All 23 lint items are `PART_INTERSECTION`; there are no floating-shell warnings. They are intentional nested sheet/contact relationships:

- curved backing overlaps the curved wall;
- curved rails overlap the curved face edges;
- wall edge strips overlap the curved wall;
- screw/washer pairs overlap each other and, at the center insert, overlap the insert face as clamped hardware;
- the flat insert backing/face/text layers overlap as manufactured sign construction.

No arrow/tick intersections remain after the visual correction pass.

## Current simplifications

- Sculta's built-in `text3d` font is segmented/stencil-like. It is suitable for industrial signage but is not a bespoke continuous-stroke GF-731 typeface.
- Wear, grime, chipped paint, edge abrasion and stencil overspray remain Unity material/decal work rather than modeled geometry.
- Flat sign backs still have no threaded studs or wall anchors; front screws/washers are the visible fastening system.
- The flat demo wall and curved wall segment are inspection contexts, not authoritative corridor architecture.
- The curved variant uses a flat center insert for readable text instead of deforming individual letters onto the curved sheet.
- Curved arrows are small flat extrusions rotated tangent to the wall rather than true bent solids; their small size makes the approximation mechanically plausible.
- No Unity close-up review has been performed yet.

## Next quality pass

1. Unity 6000.6.0f1 close-up review: small-text stroke readability, screw/washer z-fighting, segmented-font acceptance and curved-sheet normal/shading quality.
2. If the segmented font is rejected at hero distance, author a small continuous-stroke block-letter library as separate raised geometry rather than relying on `text3d` for small labels.
3. Add rear threaded studs/standoffs for detached or maintenance-state signage.
4. Test the curved mounting radius against the corridor/tunnel interior and adjust the radius or make additional radius variants if production placement requires it.

## Generated artifacts

Generated previews and GLB/log output are in ignored `build/sculta/`:

- `build/sculta/gf731_wayfinding_kit.glb`
- `build/sculta/gf731_wayfinding_kit.png` (standard validation render)
- `build/sculta/gf731_wayfinding_kit_front.png` (inspection render, disposable)
- `build/sculta/gf731_wayfinding_kit_iso.png` (inspection render, disposable)
- `build/sculta/gf731_wayfinding_right_column_crop.png` (inspection crop, disposable)
- `build/sculta/gf731_wayfinding_airlock_crop.png` (inspection crop, disposable)
- `build/sculta/gf731_wayfinding_kit.log`
- `build/sculta/gf731_curved_wayfinding_variant.glb`
- `build/sculta/gf731_curved_wayfinding_variant.png` (standard validation render)
- `build/sculta/gf731_curved_wayfinding_variant_iso.png` (inspection render, disposable)
- `build/sculta/gf731_curved_wayfinding_variant_front.png` (inspection render, disposable)
- `build/sculta/gf731_curved_wayfinding_variant.log`
