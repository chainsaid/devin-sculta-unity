# Ghost-ring review 030 — axial habitat window fabric and diagnostic camera

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass follows `production/ghost-ring-review-029.md` and prioritizes the inhabited interior rather than further armor noise tuning:

1. determine why earlier window additions were not visible in the main reference-style views;
2. add a dedicated habitat-arc diagnostic camera;
3. correct validation material classification so inhabited interior masses do not read as outer armor;
4. establish the first visible dense warm/cool point-window fabric across the open habitat cages.

## Main findings

The earlier small-window attempt was geometrically present but visually ineffective for three reasons:

1. it targeted mostly radial faces, while the important Reference-01-like composition looks along the spine into axial/front-rear faces;
2. windows sat on very pale, brightly lit masses, so small low-power emissive panes had little contrast;
3. several of the largest blank masses were high-rise infill blocks rather than terrace rows, so terrace-only window grids missed the visible surfaces.

The solution was therefore not just “make emission brighter.” The pass adds axial-face window grids and dark recessed frames directly on the visible architectural masses.

## Geometry changes

### Terrace-row axial windows

The previous radial point-window experiment was replaced with alternating positive/negative axial-face grids across the inner, middle and outer terrace-row families. Each pane now has:

- a shallow dark recessed frame;
- a smaller warm or ivory emissive pane;
- deterministic checkerboard spacing across radial/tangential facade coordinates;
- alternating axial face direction so both sides of the ring carry inhabited detail without duplicating every grid.

Per module-triple prototype counts before ring instancing:

- inner terrace family: 17 axial window positions;
- middle terrace family: 24 axial window positions;
- outer terrace family: 19 axial window positions.

### High-rise axial windows

Added direct axial window grids on the larger high-rise infill blocks that previously read as blank ivory slabs in the open cages. These use two-by-two pane clusters per targeted box face, again with dark recessed backing plates.

Per module-triple prototype counts before ring instancing:

- inner high-rise family: 12 positions;
- middle high-rise family: 16 positions;
- outer high-rise family: 12 positions.

The high-rise rotation arrays were factored into reusable `_hab_*_high_rots` variables so the architectural masses and window grids use the same transforms without duplicating literal arrays.

## Unity validation changes

- Added a sixth diagnostic screenshot, `ghost_ring_unity_habitat_arc.png`, aimed into a lit open habitat arc rather than along the spine.
- Corrected material classification so tower roof/detail/keel/garden/habitat architecture is not accidentally treated as primary armor.
- Reduced habitat-mass brightness lift and strengthened point-window emission.
- Kept outer armor bright/off-white while allowing interior architecture to sit darker, closer to the shaded inhabited shell in Reference-01.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets; no strict `WT` failure or nonzero `NM` count was found.

Current assembly compile:

```text
OK parts=10 insts=9629
```

Current assembly critique warnings:

```text
1  lint[WARN|CONTACT_CHECK_INCOMPLETE]
1020 lint[WARN|PART_INTERSECTION]
```

The intersection count remains in the documented intentional embedded-proxy range. Major contributors are still vegetation clumps embedded in substrates, architectural/window details intersecting simplified building masses, and pressure-vessel cradle/manifold hardware intentionally penetrating tanks. The contact checker reaches its pair budget once; no floating-part failure was reported.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=9639 slots=10710 material variants=672 aged meshes=1962 authored uv source meshes=431 (planar aging override)
```

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_habitat_arc.png`
- `build/unity-validation/screenshots/ghost_ring_unity_tank_close.png`

## Visual assessment against Reference-01

Improvements:

- the open cages now contain visible warm/cool window points rather than almost blank blocks;
- the reference-axis view finally shows multiple illuminated inhabited strips around the inner ring edge;
- darker interior architecture separates inhabited volumes from the brighter outer armor shell;
- the diagnostic habitat-arc crop proves that the window geometry is real visible geometry, not merely a numerical material change;
- the high-rise blocks now carry actual facade detail instead of reading only as smooth pale cuboids.

Remaining major gaps:

1. The window fabric is still sparse and grid-like compared with Reference-01's dense irregular city fabric.
2. Large pale facade planes remain too blank in the close habitat diagnostic view; they need either more window coverage, green planted tiers, balcony depth or darker glazing.
3. Black cage/hoop members still dominate the foreground and slice across the architecture as heavy graphic lines.
4. Continuous orange/red service lines remain too uninterrupted and rail-like.
5. The interior still lacks the reference image's strong layered green ecological terraces; existing vegetation reads as isolated accents rather than a continuous inhabited landscape.
6. Armor still retains a repetitive cellular/panel-grid character.
7. Tank clusters remain improved but not yet sufficiently oxidized gold/ochre or visually integrated into dense manifold plumbing.

## Recommended next pass

1. Reduce black cage dominance through selective member thinning/value separation rather than deleting the open structure.
2. Break orange service lines into segmented pipe/cable runs with clamps, junctions and occasional missing sections.
3. Add layered green terrace ribbons and smaller planting masses directly into the open cage interiors, especially near illuminated windows.
4. Increase irregularity/density of axial windows selectively on the largest blank high-rise faces rather than uniformly everywhere.
5. Continue pressure-vessel ochre/oxidation and cradle/manifold integration.
6. Defer further armor noise tuning until panel size/offset/replacement-patch variation is designed as a system.
