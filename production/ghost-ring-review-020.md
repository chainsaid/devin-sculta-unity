# Ghost-ring review 020 — exposed tank clusters, oblique axis camera and segmented terrace windows

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass directly executes the first three recommendations from `ghost-ring-review-019.md`:

1. make the axial diagnostic camera closer to the oblique three-ring composition of `references/01-Ghost-Fleet.png`;
2. enlarge and regroup ring-mounted ochre tanks so they read as exterior pressure-vessel equipment;
3. replace the first crude terrace glowing rectangles with dark facade substrates, lattice ribs and smaller segmented warm windows.

## Geometry changes

### Ring-mounted tank clusters

The first review-019 tank pass was geometrically valid but visually wrong: the tank bodies were mostly swallowed by the ring shell, leaving only small pale cap tips on the armor. In this pass the primary tank centerline moved outward from approximately `r=57.38 m` to `r=61.00 m`, so the cylindrical bodies intersect the rim but visibly protrude beyond the `r=60 m` outer hull.

Primary tanks were enlarged to approximately:

- `10.4 m` axial length;
- `1.45 m` body radius;
- protruding flattened caps seated at `y=±5.5 m`;
- larger collars and outer-rim saddles.

Six of the nine positions now also carry a smaller adjacent auxiliary tank with its own caps, collar and copper pipe. These paired masses are intentionally uneven and do not occur at every tank position. They are still assembly-scale equipment witnesses, not the final detailed pressure-vessel master.

One millimetre-scale `GRAZING_GAP` appeared after moving the tanks outward. It was resolved by lengthening the primary body and seating the caps clear of the rear armor face while retaining body/cap overlap. Final strict output again has no grazing-gap warning.

### Terrace facades

The initial facade experiment used a continuous warm backing plate plus a dark lattice. That produced oversized red/magenta luminous rectangles in Unity rather than inhabited windows. Before acceptance the solid dark backing inside the lattice union was removed, because it would have completely occluded the warm plate; the crossing ribs are already connected without it.

The final accepted arrangement is different:

- the continuous plate is now a dark metallic facade substrate;
- dark lattice ribs divide it into architectural bays;
- three smaller warm window boxes per terrace row family are embedded into that substrate;
- inner/mid/outer row families use different window positions and sizes.

This is still coarse, but closeups now show smaller warm window points instead of large glowing red panels. It is a better assembly-scale representation of inhabited facade rhythm.

### Reference-axis camera

The axial diagnostic camera moved from a nearly head-on `(38,-24,235)` position to `(92,48,205)`. This gives a more oblique spine-axis view and separates the three rings better while preserving the radial spoke read.

The axis image still has a strong blue/cool cast because the armor faces are mostly in shadow and the validation rig uses a cool rim/ambient setup. That is a lighting/material diagnostic limitation, not a new authored armor color.

## Current visual comparison against `01-Ghost-Fleet.png`

Improvements visible in the inspected Unity stills:

- ochre tank cylinders are now legible around the ring perimeter rather than tiny cap dots;
- paired tank positions begin to suggest grouped pressure-vessel equipment;
- open arcs are fuller and less uniformly empty;
- oversized red window panels no longer dominate the closeup;
- small warm windows and dark facade substrates give better inhabited scale;
- the more oblique axis view separates front/mid/rear rings more clearly.

Candid remaining gaps:

1. The tanks now read as protruding cylindrical equipment, but still not as the reference's larger integrated gold pressure-vessel clusters. They need proper cradle frames, plumbing manifolds and more varied grouping.
2. Terrace windows are improved but still sparse and toy-like; facade depth, balconies, shading fins and varied window density remain missing.
3. The rectangular open lattice remains visually dominant and too black. It needs hierarchy/material separation, not simply more cubes.
4. Armor plating is still mechanically regular and clean; there is no convincing grime, edge wear, patch repair or paint variation.
5. The vegetation green is still too saturated/blocky in places.
6. The axis view confirms three rings and spokes, but also exposes how noisy the secondary black trusswork becomes from distance.
7. Spine ends remain cone-like despite plating.
8. The Unity treatment is still per-renderer color jitter plus lighting, not a real UV/triplanar/roughness/grime material pipeline.

## Validation evidence

Targeted assembly strict check before full validation:

```text
OK parts=10 insts=4297
WT=ok
NM=0
```

No final targeted hits for:

- `THIN_WALL`
- `EXTREME_ASPECT`
- `GRAZING_GAP`
- `FLOATING_SHELL`

Remaining deliberate/accepted warnings:

```text
1 CONTACT_CHECK_INCOMPLETE
1246 PART_INTERSECTION
```

The intersection count remains high because the assembly proxy intentionally embeds trusses, collars, facade windows, saddles, tank equipment, torn sheets and hard-surface debris into host shells. This is consistent with earlier ghost-ring reviews, but it is not evidence of final manifold cleanliness.

Full repository Sculta validation:

```bash
tools/validate_sculta_assets.sh
```

Result:

```text
batch_status=0
WT bad count: 0
NM nonzero count: 0
```

Assembly GLB inspection:

- 4427 nodes;
- 4307 mesh nodes;
- 203 mesh definitions;
- 5306 primitive nodes;
- 208 materials;
- no duplicate material names.

Unity command:

```bash
tools/unity-validation/run_ghost_ring_lookdev.sh
```

Result:

```text
runner_status=0
GhostRingLookdev tuned renderers=4307 slots=5306 material variants=536
```

Inspected outputs:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`

`production/continuation.md` was not edited in this branch because it is a shared production summary owned across parallel reference work; this independent ghost-ring review is the branch-local state record.

## Decision

Accepted as a local checkpoint. Recommended next pass:

1. establish a reusable validation-side procedural aging/UV utility instead of further ad-hoc color jitter;
2. apply restrained planar/procedural grime and roughness variation to armor, spine casing, dark trusses and tank equipment in the ghost-ring lookdev harness;
3. add cradle frames/manifolds around the tank clusters rather than enlarging cylinders further;
4. make the black lattice less dominant through hierarchy/material treatment while preserving primary structural depth;
5. continue facade articulation with small non-emissive shutters/fins/balcony masses rather than increasing glow.
