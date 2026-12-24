# Ghost-ring review 019 — tapered-end plating, ring tanks and denser inhabited terrace rows

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues direct comparison against `references/01-Ghost-Fleet.png` using the repeatable Unity lookdev harness. It addresses three visible geometric mismatches:

1. the tapered spine ends still read as smooth primitive frusta;
2. the ochre tank masses visible in the reference were present only as small spine-rack witnesses;
3. large exposed lattice cages inside open ring arcs remained too empty.

It also adds a fourth axial diagnostic camera to the ghost-ring Unity renderer.

## Geometry changes

### Tapered spine-end plating

Added curved sheet-metal patch plates conforming to the actual radius loss of both spine-end frusta. Unlike the earlier cylindrical `rim_panel` approximations, these are custom `sheet()` grids sampled along the cone profile.

The frusta now have:

- broad light/worn armor patches;
- darker alternating patches;
- existing longitudinal dark/copper service lines;
- coarse and fine collar stations;
- cylindrical tip patches/pipes.

The underlying cone silhouette is still visible, but the surface no longer reads as a completely smooth loudspeaker cone in closeup.

### Ring-mounted ochre tanks

Added nine large ring-mounted service/propellant tank witnesses distributed irregularly across the three rings. Each includes:

- an 8.8 m long ochre cylindrical body parallel to the spine/ring-depth axis;
- protruding flattened end caps;
- dark center collar;
- saddle/support block embedded into the outer rim.

The cap positions were adjusted after strict critique exposed four millimetre-scale `GRAZING_GAP` contacts. Caps now protrude far enough through the ring faces to read as intentional intersecting hard-surface equipment rather than near-touching shells. An accidental centered duplicate dome family was removed before acceptance.

These are still assembly-scale witnesses, not replacements for the detailed reusable tank-cluster master.

### Contiguous terrace rows

Added three new multi-story terrace-row cluster families at inner/mid/outer deck radii. Unlike the previous isolated tower/cluster witnesses, each row overlaps several unequal blocks into a longer contiguous urban mass.

Purpose:

- fill more of the exposed rectangular lattice cages;
- make the open habitat arcs read as layered inhabited city structure;
- reduce the amount of empty black scaffold visible in wide shots;
- support the volumetric vegetation canopy clumps added in review 018.

### Unity reference-axis shot

`GhostRingLookdevShot.cs` now also writes:

```text
build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png
```

The camera looks much farther down the spine axis. This view is useful because it exposes the radial spoke hierarchy clearly, but the current camera is too nearly head-on: the three rings collapse visually into one ring. A future validation-camera pass should move farther off-axis or use a longer oblique composition closer to `01-Ghost-Fleet.png`.

## Current reference comparison

Visible improvements:

- spine-end cones now have manufactured plating rather than bare conical surfaces;
- exposed spine pressure-core gaps are darker/plated instead of smooth pale cylinders;
- ochre tanks now appear as recognizable ring equipment accents;
- open arcs contain more continuous urban mass, not only scattered cubes;
- vegetation reads as irregular green volume at several depths;
- cable loops and ring equipment create a closer damaged/inhabited silhouette.

Candid remaining gaps:

1. The assembly remains a coarse validation proxy, far below the final reference image.
2. Open lattice cages still dominate several arcs. The problem is no longer total emptiness, but the cage/infill relationship is not yet hierarchical or architecturally convincing.
3. Terrace rows are still boxy and their facade/window articulation is minimal.
4. The armor panel grid is too uniform/high-contrast and lacks weathered edge breaks.
5. The axis diagnostic shows that primary radial spokes read clearly, but secondary spine trusswork is still visually noisy.
6. Ring tanks are visible but still small/pill-like compared with the large clustered gold tanks in the reference.
7. Tapered ends are improved but remain fundamentally cone-like; a later pass should add stepped modules or replace portions of the frusta with truss/tank/antenna clusters.
8. Material color/lighting is diagnostic only. The blue-gray axial view in particular is not a final armor material verdict.

## Validation evidence

Sculta command:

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

- strict pass, `parts=10`, `insts=3997`;
- GLB: 4120 nodes, 4007 mesh nodes, 190 mesh definitions, 5006 primitive nodes, 196 materials;
- no duplicate materials;
- extent `129.888 × 143.120 × 231.500 m`;
- warnings: 1234 `PART_INTERSECTION`, 1 `CONTACT_CHECK_INCOMPLETE`;
- no `THIN_WALL`, `EXTREME_ASPECT`, `GRAZING_GAP` or `FLOATING_SHELL` hits.

Unity command:

```bash
tools/unity-validation/run_ghost_ring_lookdev.sh
```

Latest result:

```text
runner_status=0
GhostRingLookdev tuned renderers=4007 slots=5006 material variants=505
```

Rendered outputs inspected:

- `ghost_ring_unity_iso.png`
- `ghost_ring_unity_hero.png`
- `ghost_ring_unity_reference_axis.png`
- `ghost_ring_unity_openarc_close.png`

## Decision

Accepted as a local checkpoint. Recommended next pass:

1. adjust the reference-axis camera to a more oblique Reference-01 composition;
2. enlarge/recompose ring-mounted tank clusters so they read as grouped gold pressure vessels rather than isolated pills;
3. add facade ribs/window segmentation directly onto terrace rows;
4. reduce visual dominance of secondary black lattice by material/hierarchy treatment rather than deleting primary structure;
5. begin a Reference-01-specific validation material pipeline experiment using world-space/triplanar grime because the GLB has no UVs.
