# Ghost-ring review 017 — rear armor plating, denser habitat masses and spine service relief

Date: 2026-03-08
Branch: `modeling/ghost-ring`

## Scope

This pass uses the first exploratory Unity lookdev render as a visual critic rather than relying only on Sculta preview shading. The Unity render exposed three large geometric failures that were previously understated:

1. rear annular armor faces were still nearly blank;
2. open habitat arcs were too flat and sparsely inhabited;
3. spine/node pressure cylinders dominated closeups as smooth plastic-like tubes.

The pass corrects those issues in `assets/sculta/ghost_ring_assembly_validation.sculta` while preserving strict watertight geometry.

## Geometry changes

### Rear annular armor

Added a complete rear-face manufacturing layer for closed/bay modules:

- inner/mid/outer hoop seams;
- curved rear armor patch plates conforming to the annular shell;
- three radial seam bands per seam position;
- one additional irregular radial seam position per module;
- seam strips seated into the rear shell to avoid grazing micro-gaps.

This matters because external cameras see both sides of the ring. Front-only paneling left the most visible large surfaces blank in the first Unity view.

### Habitat density and depth

- Reclassified the mid deck from continuous green vegetation to neutral olive deck material. Green is now reserved for localized planters/vegetation instead of painting the whole inhabited surface.
- Added three secondary high-rise infill cluster families at inner/mid/outer deck radii.
- These clusters project farther inward from deck cylinders, overlap primary blocks and create multi-story urban relief instead of flat shelving.
- Existing curved inhabited window rows remain the fine scale cue; final room/facade detail is still future work.

### Spine and node service relief

- Existing longitudinal spine pipes were moved outward and thickened so they remain visible above the casing shell.
- Spine access boxes were enlarged.
- Added curved cylindrical armor/service patch plates to spine casing.
- Added rectangular cable trays around each casing bay.
- Added patch plates, service pipes and cable trays to the three large ring-node pressure cores.

The spine is still too clean compared with Reference-01, but it no longer reads as one uninterrupted smooth cylinder in closeup.

## Exploratory Unity validation

A generated-only editor script was placed inside the disposable validation project at:

```text
build/unity-validation/DeepOrbitValidation/Assets/Editor/GhostRingLookdevShot.cs
```

It is intentionally **not authoritative and not committed**. It loads `ghost_ring_assembly_validation.glb`, applies temporary per-renderer material variation, neutral sunlight/rim light, dark-space background, ACES/bloom/vignette/grain post-processing and renders three exploratory shots:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`

Final logged Unity run:

```text
unity_status=0
GhostRingLookdev tuned renderers=3041 slots=3322 material variants=317
GhostRingLookdev bounds center=(0,0,0) size=(129.888,143.12,231.5)
```

Important interpretation:

- The images are lookdev diagnostics, not final materials or final composition.
- They do not use UV textures; the GLB currently has only `POSITION` and `NORMAL` attributes.
- Material variation is per renderer/material clone, not a production wear/decal system.
- The temporary Unity script should not be generalized until the repository-wide material pipeline decision is made.

## Current reference comparison

Improvements visible in the Unity check:

- armor now reads as manufactured plated construction rather than featureless tire rubber;
- rear faces no longer collapse into blank curved slabs;
- green vegetation no longer covers entire deck surfaces;
- open arcs have denser urban masses and stronger depth;
- spine/node cylinders have visible service runs, trays, patches and collars;
- dark-space lighting reveals the intended open/closed ring contrast much more honestly than Sculta's gray studio preview.

Remaining major gaps:

1. Closed armor still relies on overlay seams/patches over continuous base shells. Reference-01 armor is more irregularly tiled, weathered and edge-broken.
2. Habitat architecture is improved but still blocky/proxy-scale, with too few meaningful window rows attached to individual building masses.
3. Spine end tapers and some long pressure-core stretches remain smooth.
4. Truss/spoke networks are dense but visually noisy; they need hierarchy and selective thickness variation, not simply more members.
5. Damage is present but still controlled/sparse compared with the reference's torn debris and hanging cables.
6. No planet backdrop, fleet elements, GF-731 hull context, final material wear, decals, roughness variation or cinematic composition are part of this validation.

## Strict validation evidence

Command:

```bash
tools/validate_sculta_assets.sh
```

Latest result:

```text
batch_status=0
WT bad count: 0
NM nonzero count: 0
```

Assembly proxy:

- strict pass, `parts=10`, `insts=3031`;
- GLB: 3116 nodes, 3041 mesh nodes, 145 mesh definitions, 3322 primitive nodes, 142 materials;
- no duplicate materials;
- extent `129.888 × 143.120 × 231.500 m`;
- warnings: 1089 `PART_INTERSECTION`, 1 `CONTACT_CHECK_INCOMPLETE`;
- no `THIN_WALL`, `EXTREME_ASPECT`, `GRAZING_GAP` or `FLOATING_SHELL` hits.

The intersection count remains consistent with deliberate hard-surface embedding: seams seated into shells, lattice members penetrating collars, cables/pipes attached to pressure hulls, equipment overlapping decks and fasteners intersecting parent structure. No new grazing-warning class remains after seating the rear radial seams.

## Decision

Accepted as a local checkpoint. The correct next step is not generic noise. The next geometric priorities should be:

1. break closed armor base shells into more genuinely tiled curved plate fields rather than relying mostly on overlay lines;
2. attach additional window/facade strips directly to high-rise cluster faces;
3. detail the smooth spine end tapers and remaining exposed core stretches;
4. selectively reduce/reorganize truss members so primary load paths read more clearly;
5. only then invest in a maintainable Unity triplanar/grime validation pipeline for Reference-01.
