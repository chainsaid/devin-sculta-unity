# Ghost-ring review 032 — visible ecological terrace strips

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-031.md` and targets the largest remaining inhabited-interior difference from Reference-01: the open cages contained architecture and windows, but still did not read as layered ecological habitats.

The existing curved garden substrates and canopy ellipsoids were geometrically present, yet often hidden behind architecture or cage members. The visible axial faces therefore needed their own planter/vegetation layer rather than another invisible increase in deep-interior geometry.

## Geometry changes

### Broader garden substrates

The three curved garden substrate families were widened angularly and made slightly thicker:

- inner garden: approximately `±5.25°` to `±6.65°`;
- middle garden: approximately `±5.55°` to `±7.05°`;
- outer garden: approximately `±5.00°` to `±6.35°`.

These remain embedded assembly-scale substrates, not final planting geometry.

### Front axial planter strips

Added three radial lanes of front axial planter strips inside the open habitat cages:

- inner, middle and outer radial lanes;
- one irregularly offset strip per open module per lane;
- dark manufactured tray geometry;
- dark soil/substrate inset;
- four overlapping low canopy clumps per strip rather than one continuous rectangular green slab.

The first experimental version used a single solid green rectangular mass per tray. It was visible but read as a neon sign or circuit-board insert at close range. It was replaced before delivery with the current clustered-canopy version.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets; no strict `WT` failure or nonzero `NM` count was found.

Current assembly compile:

```text
OK parts=10 insts=9593
```

Current assembly critique warnings:

```text
1  lint[WARN|CONTACT_CHECK_INCOMPLETE]
1023 lint[WARN|PART_INTERSECTION]
```

The intersection count remains in the documented intentional embedded-proxy range. The new planters intentionally intersect/attach to simplified terrace and tray geometry; the contact checker still reaches its pair budget once.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=9603 slots=10872 material variants=692 aged meshes=1962 authored uv source meshes=431 (planar aging override)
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

- the reference-axis view now shows repeated green inhabited bands inside the open rings rather than only isolated green specks;
- the hero view has visible ecological layering around multiple open arcs;
- the habitat-arc diagnostic proves the vegetation is actual geometry attached to tray/soil strips;
- clustered canopy clumps are more plant-like than the rejected solid neon rectangles;
- combining broader curved substrates with front-edge planters gives a better depth separation between deep garden mass and visible terrace edges.

Remaining major gaps:

1. The clumps still read as evenly spaced green beads in the close diagnostic view. They need species/scale variation, leaf-card or alpha-detail treatment downstream; Sculta assembly geometry cannot solve final foliage quality.
2. Planting is still concentrated on the front axial edge. Reference-01 has taller multi-level garden walls, hanging vegetation and dense planted terraces wrapping farther into depth.
3. Green color is still too uniformly saturated in shadow; final foliage needs varied olive/yellow-green materials and lighting response.
4. The interior still contains large blank pale masses and regular black facade/cage lines.
5. Tank clusters remain visually closer to orange pipe sections than aged gold/ochre pressure vessels.
6. Armor panel repetition, service-line regularity and Earth backdrop simplicity remain unresolved.

## Recommended next pass

1. Improve spine and ring pressure-vessel color, oxidation, shape grouping and manifold integration.
2. Reduce the serial-pipe read of the spine tanks through clearer parallel-row spacing, cradle structure and end/manifold hardware.
3. Add a second planter-strip variant per lane if vegetation repetition becomes the next dominant artifact.
4. Add irregular service junctions/missing sections after the tank pass.
5. Defer final foliage quality to Unity leaf/alpha/procedural materials rather than adding more dense Sculta spheres.
