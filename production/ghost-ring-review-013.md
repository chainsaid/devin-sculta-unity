# Ghost-ring review 013 — inner-rim opening and manufactured outer hull paneling

Date: 2026-12-24
Branch: `modeling/ghost-ring`
Validation command: `tools/validate_sculta_assets.sh`
Scope: Reference-01 ghost-ring/station exterior only. This review intentionally does not modify GF-731 hull, docking-tunnel, airlock/corridor, shared validation harness or summary files.

## Phase goal

Review 012 made half of each ring structurally open on the annular front/rear faces, but direct re-reading of `references/01-Ghost-Fleet.png` exposed a more important viewing-direction problem: the camera normally sees the rings close to edge-on. In that projection, the decisive surface is not only the annular front skin; it is the **inner cylindrical rim facing the ring center**. Keeping that inner rim solid still preserved a tire-like torus and hid the inhabited deck cylinders.

This phase therefore opens the inner rim at the open-habitat arcs, brings the detailed open module master back into agreement with the assembly proxy, and panels the previously smooth cylindrical outer hull.

## Assembly-level changes

### Open inner rim

`assembly_inner_rim` is no longer instantiated at all 36 module positions.

- Closed/base and service-bay modules still receive solid inner rim skins: 18 positions.
- Open-habitat modules now receive a structural inner-rim frame: 18 positions.
- Each open frame consists of:
  - front and rear axial edge bands;
  - three deep curved mullions across the ring depth;
  - dark structural material plus brighter manufactured edge faces.

This is the largest visual correction of the phase. In front/edge-biased views, the open arcs now expose real depth and deck structure instead of remaining hidden behind a continuous inner tube wall.

### Outer cylindrical hull paneling

The outer rim remains continuous for pressure-hull silhouette, but it is no longer a smooth extruded sidewall. Added geometric witness paneling includes:

- three raised/recessed circumferential seam/conduit lines per module;
- segmented axial seam strips in front/mid/rear depth positions;
- light curved maintenance-cover patches;
- darker curved maintenance-cover patches;
- patch placement reused from the irregular closed/bay module distribution rather than a perfectly even grid.

The first thin seam version produced `THIN_WALL` and `EXTREME_ASPECT` warnings. The seam tubes were thickened to robust hard-surface conduit/seam geometry; the final output again has zero of those warning classes.

### End-frame cutter correction

The shared end-frame aperture cutter is now rotated into the actual ±15° radial end-plane orientation. The previous axis-aligned cutter only approximated the correct cut plane. This correction slightly reduced the assembly intersection count and makes the open module-boundary frames structurally clearer.

## Detailed open-habitat master consistency

`assets/sculta/ghost_ring_open_habitat_segment.sculta` has been reworked so the committed master no longer contradicts the assembly-level open-arc decision.

Major changes:

- solid rear annular skin removed;
- rear inner/outer armor reduced to edge strips;
- staggered rear removable cover plates added;
- end interface bulkheads cut into central open frames using correctly oriented cutters;
- front radial cage reduced and redistributed through depth;
- mid-depth and rear radial ribs added;
- sloped depth braces added;
- solid inner cylindrical rim replaced by the same kind of structural frame used in the assembly;
- misplaced floating interface bolts moved onto both actual ±15° end-frame planes.

The build-only composite `build/sculta/ghost_ring_open_module_composite.sculta` was regenerated from the authoritative shell and habitat-insert masters. It now evaluates with 260 instances and shows visible lit internal decks behind the opened shell.

## Validation

Full strict batch:

- command exit status: `0`;
- `ghost_ring_assembly_validation`: strict `OK`, 2451 instances;
- `ghost_ring_open_habitat_segment`: strict `OK`, 19 direct parts + 52 instances;
- strict batch `WT` failure count: `0`;
- strict batch nonzero `NM` count: `0`.

Assembly warning state:

| Warning class | Count | Assessment |
|---|---:|---|
| `PART_INTERSECTION` | 1388 | Still dominated by intentional hard-surface embedding/contact overlaps and dense truss crossings. Count decreased from review 012 despite added paneling. |
| `CONTACT_CHECK_INCOMPLETE` | 1 | Assembly pair budget still exceeded; contact critique remains incomplete. |
| `THIN_WALL` | 0 | none |
| `EXTREME_ASPECT` | 0 | none |
| `GRAZING_GAP` | 0 | none |

GLB inspection:

| Asset | GLB nodes | Mesh nodes | Unique meshes | Primitives | Materials | glTF size X × Y × Z | Duplicate materials |
|---|---:|---:|---:|---:|---:|---|---|
| `ghost_ring_assembly_validation` | 2500 | 2451 | 84 | 2559 | 79 | `129.888 × 143.120 × 165.400 m` | none |
| `ghost_ring_open_habitat_segment` | 100 | 71 | 31 | 76 | 30 | `13.854 × 31.348 × 10.470 m` | none |
| build-only open module composite | 337 | 279 | 58 | 284 | 52 | `13.854 × 31.348 × 10.470 m` | none |

## Actual preview inspection

Inspected images:

- `build/sculta/ghost_ring_assembly_inneropen_test.png`
- `build/sculta/ghost_ring_assembly_inneropen_quad.png`
- `build/sculta/ghost_ring_assembly_current_close.png`
- `build/sculta/ghost_ring_assembly_open_close.png`
- `build/sculta/ghost_ring_open_habitat_rework.png`
- `build/sculta/ghost_ring_open_module_composite.png`
- `references/01-Ghost-Fleet.png`

Visual verdict:

- The inner-rim opening is a major silhouette correction. In the quad/front projection, open arcs now read as lattice/inhabited sections instead of armored tire segments.
- The outer rim finally reads as a manufactured paneled hull rather than a smooth extruded torus.
- Open arcs still read too dark and cage-like compared with Reference-01's bright layered white/green habitat terraces.
- The open detailed module composite is much better structurally, but removable cover plates still form large flat rectangular patches and the outer rim remains visually dominant from outside views.
- The central spine is now the most obvious remaining scale error. In edge-on orthographic views it is still pencil-thin compared with Reference-01's massive cylindrical axial hull.
- Spoke trusses remain too wire-like in assembly projection: numerous fine lines are visible, but clear thick primary load paths are weak.
- There is still no Unity lighting/material/grime validation, so the Reference-01 white painted metal and dirty edge wear cannot yet be judged properly.

## Remaining gaps

1. Spine/hub mass is substantially undersized relative to Reference-01.
2. Spoke root interfaces do not yet visually grow out of a massive hub; they still read as thin trusses starting near the center.
3. Habitat decks need brighter material separation, guardrails, cutouts/grates, vertical columns and denser equipment footprints.
4. Outer armor patches are geometric witness plates, not yet true flush manufactured panel segmentation.
5. Detailed closed/service-bay masters have not yet received the same level of outer cylindrical seam/patch treatment as the assembly proxy.
6. Spine ends remain simple and untapered.
7. Unity material/lookdev validation remains outstanding.

## Next executable steps

1. Enlarge the assembly spine pressure hull, node collars, bay structure and external tank/radiator mounting radius as one coherent scale pass.
2. Add explicit thick spoke-root connector beams or hub drums so spokes grow out of the enlarged axial hull.
3. Brighten and stratify open habitat deck materials; add secondary posts/guardrails and more asymmetric equipment placement.
4. Re-render front/right/iso projections and compare the ring/spine thickness ratio directly with Reference-01.
5. Only after the spine/ring silhouette ratio is acceptable, consider a limited Unity lookdev validation for white painted metal, grime and lighting.
