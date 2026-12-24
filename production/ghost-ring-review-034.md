# Ghost-ring review 034 — broad oxidation, armor-grid softening and irregular service runs

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-033.md` and addresses three converging readability problems in the Reference-01 assembly proxy:

1. tank oxidation still read as fine dirty speckle rather than broad aged-metal patches;
2. closed armor fields still read as a black graph-paper masonry grid;
3. red/copper open-arc service lines still read as continuous circular wires with evenly spaced clamps.

The pass deliberately stays at assembly/validation scale. It does not claim final production texture, decal or normal-detail quality.

## Geometry changes

### Armor-panel staggering and seam scale

The front and rear dense armor tile fields previously reused the same angular positions in the inner, middle and outer radial bands. Even though individual tile positions already had module-level jitter, the three radial bands shared the same seam lines, reinforcing a regular masonry grid.

The middle and outer radial bands are now offset by small asymmetric amounts, approximately `0.76–1.10` degrees in either direction depending on band and tile row. The offsets are intentionally small enough to remain inside the closed armor modules rather than spilling into open habitat arcs.

Raised panel-seam witnesses were also reduced because they had become more visually dominant than the manufactured plates themselves:

- front/rear hoop seam pipes reduced from radius `0.075` or `0.070` to approximately `0.034–0.038`;
- radial seam boxes reduced from `3.25 × 0.16 × 0.15` to `3.25 × 0.09 × 0.075` in local prototype dimensions.

The armor still has visible manufactured subdivision, but the seams are now closer to recessed construction lines than surface-mounted black cables.

### Open-arc service runs

The inner red and outer copper service arcs were rebuilt with larger missing sections and less uniform segment lengths:

- inner red runs now use four unequal arcs with larger gaps instead of four nearly continuous equal-length arcs;
- outer copper runs now use three unequal arcs instead of three near-continuous arcs;
- clamp positions were respaced irregularly;
- two clamp positions in each family were enlarged slightly as improvised junction/collar accents.

Because open module rotations are already nonuniform, these larger gaps and irregular clamp positions break the previous uninterrupted circular-wire rhythm more clearly at wide and close angles.

## Unity validation material changes

### Low-frequency oxidized tank mottling

`ValidationProceduralAgingUtility.CreateOxidizedMetalTexture` now uses a lower-frequency two-octave noise field for the large and medium oxidation components. The large blotch component dominates the oxidation mask, while the previous fine speckle contribution is reduced. Sparse scratch modulation remains but is scarcer and weaker.

This is still a validation-only procedural texture. It is meant to test scale, value and color direction, not replace final authored tank foil, wrinkles, decals or roughness/normal detail.

### Armor patch and seam contrast compression

The lookdev-only material pass now compresses light/dark armor patch plates toward the surrounding armor value and lifts tile-edge/panel-seam response toward dirty metal. Copper/red service-line response was also darkened slightly and made less metallic so it reads less like bright orange wire.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets; no strict `WT` failure or nonzero `NM` count was found.

Current assembly compile:

```text
OK parts=10 insts=9585
```

Current assembly critique warnings:

```text
1  lint[WARN|CONTACT_CHECK_INCOMPLETE]
923 lint[WARN|PART_INTERSECTION]
```

The intersection count remains in the documented intentional embedded-proxy range. Tank cradle/band/manifold hardware, vegetation clumps and other assembly-scale construction still intentionally interpenetrate simplified host shells. The count is lower than the review-033 count of `1023`, plausibly because the oversized raised armor-seam witnesses were reduced, but the contact checker still reaches its pair budget once and therefore the exact pair total is not a stable quality metric.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=9595 slots=10864 material variants=688 aged meshes=1954 authored uv source meshes=427 (planar aging override)
```

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_habitat_arc.png`
- `build/unity-validation/screenshots/ghost_ring_unity_tank_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_spine_tanks_crop.png`

## Visual assessment against Reference-01

Improvements:

- tank oxidation now forms broader dark oxidized regions instead of depending mainly on fine pepper-like noise;
- the oxidized-brass tanks remain visibly aged at close range without returning to saturated orange copper;
- armor seams are thinner and less cable-like in the reference-axis and hero views;
- staggered radial bands reduce the previous perfectly continuous vertical seam alignment;
- dark/light patch plates are still visible but no longer dominate as strongly as repeated high-contrast decals;
- red/copper service arcs are now visibly interrupted and have less regular clamp spacing;
- the thinner seams make the closed armor mass feel slightly more like plated pressure shell and less like a wireframe overlay.

Remaining major gaps:

1. Armor is still far too regular. The tiles remain similar in size, rectangular/sector-shaped and evenly distributed; Reference-01 needs more missing plates, irregular repair patches, exposed understructure and larger-scale damage/erosion.
2. The patch plates still read as rectangular decals in some hero angles. Their color contrast is reduced, but their shapes and placement remain too clean.
3. Tank oxidation is broader but still partly speckled and too shallow; there is no wrinkle/normal detail, heat staining, hand-authored scratch logic or roughness-driven highlight breakup.
4. Service lines are improved but still follow exact circular arcs. Reference-01 service routing needs sagging, radial offsets, bundled branching, equipment junction boxes and occasional broken/missing lines.
5. High-rise infill facades still contain repeated window grids and blank architectural wall regions.
6. Cage/truss silhouettes, primitive spine ends, simplified Earth backdrop and overall scale richness remain unresolved.

## Recommended next pass

1. Add selective missing/offset armor tiles or exposed understructure patches rather than only tinting existing plates.
2. Introduce several tile width/height variants so the armor no longer shares one dominant cellular size.
3. Add sparse irregular access plates/valve blocks on tank bodies and further coarsen oxidation masks.
4. Break service lines away from perfect circular arcs with radial jogs, droops, branch pipes and larger equipment junctions.
5. Address high-rise blank faces with asymmetrical shutters, balconies, mechanical attachments and selective unlit/missing windows.
6. Continue preserving the distinction between validation-only material convergence and final production texture/decal work.
