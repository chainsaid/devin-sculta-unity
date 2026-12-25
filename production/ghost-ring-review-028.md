# Ghost-ring review 028 — broader planted terraces, segmented window scale and shadow-floor lighting

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-027.md`. It is a targeted inhabited-scale correction rather than a final art pass:

1. planted terraces were still too thin to read as the broad green crescents in Reference-01;
2. tower floor windows still risked reading as continuous neon strips;
3. validation shadows were crushed too aggressively, leaving interior structure nearly black.

## Geometry changes

### Broader garden terraces

The three curved garden substrate strips were widened in both angular and axial directions:

- inner garden: approximately `10.5 degree` angular span and `3.55 m` axial depth;
- mid garden: approximately `11.1 degree` angular span and `3.50 m` axial depth;
- outer garden: approximately `10.0 degree` angular span and `3.35 m` axial depth.

These remain flat/curved substrate panels underneath the ellipsoid canopy clumps. They are deliberately oversized validation proxies, not final landscape geometry. The wider layered strips make vegetation visible in hero/axis views instead of relying on a few isolated canopy lumps.

### Window mullions

Added four internal non-emissive mullion positions on both inner and outer radial faces of the inner/mid/outer tower families. The mullions reuse the same tower rotation arrays and cross the continuous floor-window strips.

This does not create true individual pane geometry. It is a cheap assembly-scale segmentation device: continuous emission is visually interrupted into smaller inhabited bays, reducing the neon-tube read without multiplying window geometry even further.

## Unity validation lighting/post changes

- raised the blue ambient floor further;
- reduced color-adjustment contrast from `24` to `18` to reduce ACES shadow crushing.

The change is intentionally conservative. It helps some roof/facade masses and vegetation survive in shadow, but large cage/spoke regions remain nearly black because they are unlit, occluding geometry rather than merely suffering from post-processing.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets; no strict `WT` failure or nonzero `NM` count was found.

Current assembly compile:

```text
OK parts=10 insts=6035
```

Current assembly critique warnings:

```text
1  lint[WARN|CONTACT_CHECK_INCOMPLETE]
1355 lint[WARN|PART_INTERSECTION]
```

The intersection count remains in the same intentional embedded-proxy range as prior passes. Mullions intersect window strips/towers by design; widened garden substrates intersect proxy architecture/canopy in several locations.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=6045 slots=7116 material variants=642 aged meshes=1968 authored uv source meshes=419 (planar aging override)
```

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_tank_close.png`

## Visual assessment against Reference-01

Improvements:

- green terrace material is now clearly visible in the wide/axis views;
- vegetation coverage is much closer to a continuous planted-zone read rather than isolated specks;
- window strips have more subdivision logic in the geometry, even where the effect is subtle at wide scale;
- shadow detail is slightly less crushed without eliminating the hard space-light contrast.

Remaining major gaps:

1. Vegetation still reads as flat saturated green strips plus blobs; it needs height layering, edge variation and canopy density rather than wider uniform panels alone.
2. Interior architecture remains dark and box-like; the window mullions are not enough to create Reference-01's dense illuminated city fabric.
3. Black spokes/cage members still dominate too much of the composition.
4. Ring armor remains too regular, warm and masonry-like; panel size variation and cleaner off-white painted metal are still needed.
5. Spine/ring tanks remain too segmented and copper-pipe-like; Reference-01 uses larger smooth gold/ochre pressure vessels as major visual anchors.
6. The Earth backdrop remains visually simple and horizontal compared with the reference's detailed diagonal horizon.

## Recommended next pass

1. Redesign the spine tank clusters: larger smooth pressure vessels, fewer internal collars, cleaner spacing and stronger gold/ochre material response.
2. Reduce the regular masonry read of armor panels by varying panel sizes/offsets and reducing broad noisy mottling.
3. Add many smaller warm/cool window points to city clusters rather than relying on long strips.
4. Break continuous orange service lines into segmented cable/pipe runs.
5. Add a dedicated habitat-arc diagnostic camera so future interior changes can be evaluated without cropping the wide open-arc view.
