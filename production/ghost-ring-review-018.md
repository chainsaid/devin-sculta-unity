# Ghost-ring review 018 — plated spine, vegetation masses and repeatable Unity lookdev harness

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass corrects an important reference-reading error before further iteration: the exterior ghost-fleet station target is **`references/01-Ghost-Fleet.png`**, not `05-Habitat-Ring.png`. The latter is the interior greenhouse/habitat shot. The current assembly remains an exterior Reference-01 task even though its open ring arcs contain inhabited green terraces.

The pass also converts the temporary Unity ghost-ring renderer into a repeatable authoritative validation tool and uses it to drive several high-impact geometry corrections.

## Repeatable Unity validation harness

New authoritative files:

- `tools/unity-validation/Editor/GhostRingLookdevShot.cs`
- `tools/unity-validation/run_ghost_ring_lookdev.sh`

`run_ghost_ring_lookdev.sh` refreshes the generated disposable Unity project through the existing `create_project.sh`, copies only `ghost_ring_assembly_validation.glb` as an additional reference-01 diagnostic input, and renders:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`

The script does not alter the repository-wide asset manifest or the other agent's reference-02 shot logic. It is still a diagnostic lookdev harness, not final material production: the GLB contains only `POSITION`/`NORMAL`, so material variation is validation-side and per-renderer rather than UV/texture based.

Latest runner result:

```text
runner_status=0
Unity exit status=0
```

## Geometry changes

### Spine plating and exposed core gaps

The first Unity closeups showed that the spine still read as a sequence of primitive plastic tubes despite earlier pipes and sparse patch plates. This pass adds:

- dense overlapping cylindrical plate fields on the four main casing segments;
- dense plate fields on the shorter variant casing segments;
- bay-core service plating across the exposed gaps between casing segments;
- additional fine collars along both tapered end frusta;
- cylindrical tip patches and pipe runs;
- darker red service lines, reducing the toy-like bright-red read.

The bay-core plates continue underneath larger casing segments. Those overlaps are intentional hard-surface embedding: they guarantee continuous manufactured coverage even where outer plates or casing shells intersect.

### Habitat vegetation masses

Existing curved garden strips were too flat and read as green rectangular decals. This pass adds six families of irregular overlapping vegetation canopy clumps at inner/mid/outer deck radii:

- dark and light inner clumps;
- dark and light mid clumps;
- dark and light outer clumps.

They remain chunky assembly-scale hard-surface witnesses, not final foliage. Their purpose is to break the flat shelf silhouette and give the correct Reference-01 impression of inhabited green terraces occupying volume. Final leaf translucency, species variation and fine branches are explicitly downstream material/lookdev or appropriately licensed vegetation-asset work.

### Damage cable loops

The damage pass now includes closed U-shaped cable loops in addition to the older free-ended cable runs:

- heavy black loops;
- copper loops;
- thinner steel loops.

Both ends remain attached to rim structure while the middle sags inward through the open arc. This better matches the hanging damaged cables visible across the foreground ring in `01-Ghost-Fleet.png`.

## Current reference comparison

Visible improvement against `references/01-Ghost-Fleet.png`:

- closed armor now reads as layered manufactured plating rather than continuous tire skin;
- spine casing and exposed bay-core sections are mostly plated/segmented rather than smooth primitive cylinders;
- tapered ends have more station-like collar/pipe segmentation;
- open arcs have more volumetric green inhabited terraces;
- hanging cable loops now exist at the correct architectural scale;
- the Unity dark-space preview exposes real silhouette/depth problems much better than the neutral Sculta preview.

Candid remaining gaps:

1. The station is still far below reference fidelity. It is a geometry/lookdev validation proxy, not a near-final cinematic asset.
2. Armor tiling is still too regular and high-contrast; Reference-01 has more irregular plate sizes, grime breaks, edge wear and patch repairs.
3. The tapered end frustum still has a loudspeaker/primitive-cone silhouette despite collars and pipes. It likely needs to be replaced or visually broken up with stepped modules, tanks, antennas and exposed trusswork.
4. Habitat greenery is volumetric but still blocky. It needs curved terrace fronts, more varied heights, overhanging masses and better integration with architecture.
5. Window rows remain sparse/red-linear. Reference-01 uses dense warm small lights embedded in complex inhabited structures.
6. Spoke and spine lattice are visually noisy and overly black. The next structural pass should establish clearer primary/secondary hierarchy rather than simply adding more members.
7. Ring armor still lacks strong bevel/chamfer variation and large local repair plates.
8. No Earth backdrop, GF-731 context, fleet elements, final grime/roughness/decals, or cinematic composition are included in this validation.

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

- strict pass, `parts=10`, `insts=3886`;
- GLB: 4001 nodes, 3896 mesh nodes, 179 mesh definitions, 4883 primitive nodes, 186 materials;
- no duplicate materials;
- extent `129.888 × 143.120 × 231.500 m`;
- warnings: 1293 `PART_INTERSECTION`, 1 `CONTACT_CHECK_INCOMPLETE`;
- no `THIN_WALL`, `EXTREME_ASPECT`, `GRAZING_GAP` or `FLOATING_SHELL` hits.

The intersection warnings remain intentional hard-surface embedding at assembly-proxy scale: curved armor tiles overlap pressure shells, pipes/cables penetrate parent hulls, lattice members enter collars, vegetation/planter masses intersect deck strips and damage debris is trapped in surrounding structure. The contact budget warning is expected at this instance count.

## Decision

Accepted as a local checkpoint. Recommended next geometric priorities:

1. redesign or densely dress the tapered spine-end frusta so they no longer read as smooth cones;
2. create a clearer spoke/truss hierarchy with fewer visually dominant secondary diagonals and stronger primary beams/interfaces;
3. add curved terrace-front ribs and larger overhanging green masses rather than more isolated cubes;
4. increase irregularity of armor plate size/tone while reducing seam contrast;
5. only after those geometry passes, invest in a maintainable triplanar/procedural grime validation material pipeline for Reference-01.
