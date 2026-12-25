# Ghost-ring review 016 — tank rack segmentation, inhabited rows and open-master consistency

Date: 2026-03-08
Branch: `modeling/ghost-ring`

## Scope

This pass continues the direct Reference-01 convergence work after review 015. It focuses on scale cues that were still too smooth or abstract:

- segmented radial tank-battery racks instead of long smooth rods;
- sparse large hero-damage sheets and long cable runs;
- curved inhabited window rows on all three deck radii;
- larger end-bulkhead apertures and larger armor tonal patches;
- transfer of the open outer cylindrical frame back into the detailed open-module master.

## Geometry changes

### `assets/sculta/ghost_ring_assembly_validation.sculta`

1. Radial tank batteries were rebuilt as repetitive cylindrical bottle/vessel units with mounting saddles and collars. They are still proxy geometry, but no longer read as featureless orange pipes.
2. Added three large torn-sheet/cable hero-damage sites, one per ring, with irregular radial reach and mixed dark/copper cable color. These supplement the smaller repair/damage strips from review 015.
3. Added six curved inhabited-window row families distributed irregularly across the 18 open modules. These rows sit at inner/mid/outer deck radii and provide a second fine scale behind the larger habitat architecture.
4. Enlarged the central openings in the shared end bulkheads from `8.35 × 6.35` to `9.40 × 7.20 m`, reducing the blank wall/fin impression while preserving the mating frame.
5. Enlarged the three outer armor tonal-patch bands so repair/material variation is visible at whole-station distance rather than only in close crops.

### `assets/sculta/ghost_ring_open_habitat_segment.sculta`

The authoritative open module master now matches the assembly-level structural decision more closely:

- the formerly continuous outer cylindrical rim is replaced by front/rear outer frame strips, one center hoop and three axial mullions;
- end-bulkhead apertures use the enlarged `9.40 × 7.20 m` opening.

The build-only composite with `ghost_ring_habitat_insert.sculta` was regenerated. The composite now shows the detailed habitat insert through a genuinely open outer frame instead of a closed tire-like cylindrical wall.

## Reference comparison

Reference-01 gains from this pass:

- tank batteries now have the expected repeated pressure-vessel rhythm;
- open arcs carry inhabited-light cues at more than one scale;
- damage is no longer only small surface noise;
- the open master and assembly proxy no longer disagree about whether the outer cylindrical shell is solid;
- armor patch size is closer to the large plated construction visible in the reference.

Remaining gaps are still large:

- armor material remains clean, uniform and geometrically shallow compared with the reference's worn plated surface;
- closed arcs still read too smooth and tire-like in unlit preview shading;
- internal habitat architecture is still proxy-scale and lacks true rooms, floors and dense layered occupation detail;
- hero damage remains sparse and controlled rather than physically torn debris;
- no Unity material/lookdev validation has yet been established for this Reference-01 assembly.

## Validation evidence

Commands run during iteration:

```bash
sculta eval --strict --critique --scene --render build/sculta/ghost_ring_assembly_herodamage_test.png --view iso --size 1400 assets/sculta/ghost_ring_assembly_validation.sculta
sculta eval --strict --critique --scene --render build/sculta/ghost_ring_assembly_windowrows_test.png --view iso --size 1400 assets/sculta/ghost_ring_assembly_validation.sculta
sculta eval --strict --critique --scene --render build/sculta/ghost_ring_assembly_endframe_test.png --view iso --size 1400 assets/sculta/ghost_ring_assembly_validation.sculta
sculta eval --strict --critique --scene --render build/sculta/ghost_ring_assembly_patchlarge_test.png --view iso --size 1400 assets/sculta/ghost_ring_assembly_validation.sculta
sculta eval --strict --critique --scene --out build/sculta/ghost_ring_open_habitat_segment.glb --render build/sculta/ghost_ring_open_master_outeropen.png assets/sculta/ghost_ring_open_habitat_segment.sculta
sculta eval --strict --critique --scene --out build/sculta/ghost_ring_open_module_composite.glb --render build/sculta/ghost_ring_open_module_composite.png build/sculta/ghost_ring_open_module_composite.sculta
tools/validate_sculta_assets.sh
```

Latest batch results:

```text
batch_status=0
WT bad count: 0
NM nonzero count: 0
```

Assembly proxy:

- strict pass, `parts=10`, `insts=2630`;
- GLB: 2707 nodes, 2640 mesh nodes, 132 mesh definitions, 122 materials;
- no duplicate materials;
- extent `129.888 × 143.120 × 231.500 m`;
- warnings: 1042 `PART_INTERSECTION`, 1 `CONTACT_CHECK_INCOMPLETE`;
- no `THIN_WALL`, `EXTREME_ASPECT`, `GRAZING_GAP` or `FLOATING_SHELL` hits.

Detailed open master:

- strict pass, `parts=19`, `insts=52`;
- GLB: 100 nodes, 71 mesh nodes, 31 mesh definitions, 30 materials;
- no duplicate materials;
- extent `13.854 × 31.348 × 10.470 m`;
- warnings: 69 `PART_INTERSECTION`, all consistent with deliberate structural embedding/fastener/lattice contact.

Build-only composite:

- strict pass, `parts=19`, `insts=260`;
- GLB: 337 nodes, 279 mesh nodes, 58 mesh definitions, 52 materials;
- no duplicate materials;
- extent `13.854 × 31.348 × 10.470 m`;
- warnings are dominated by intentional intersections between shell lattice, insert bulkheads, rails, equipment and fasteners.

## Visual artifacts inspected

- `build/sculta/ghost_ring_assembly_patchlarge_test.png`
- `build/sculta/ghost_ring_windowrows_crop.png`
- `build/sculta/ghost_ring_open_master_outeropen.png`
- `build/sculta/ghost_ring_open_module_composite.png`

## Decision

Accepted as a local checkpoint. This is a meaningful convergence step, but not final Reference-01 quality. The next highest-value choice is either:

1. establish a small Unity lookdev validation path for the Reference-01 ring assembly so armor wear, grime, lighting and dark-space contrast can be judged honestly; or
2. first deepen reusable habitat/closed-armor masters so the assembly proxy is backed by equally detailed source modules.

Because the reference gap is now increasingly material/lookdev rather than pure topology, option 1 is recommended before further blind geometric noise.
