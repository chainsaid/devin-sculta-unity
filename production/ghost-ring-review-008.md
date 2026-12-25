# Ghost-ring review 008 — exterior facility distribution pass

Date: 2026-12-24
Branch: `modeling/ghost-ring`
Validation command: `tools/validate_sculta_assets.sh`
Scope: Reference-01 ghost-ring/station exterior only. This review intentionally does not modify GF-731 hull, docking-tunnel, airlock/corridor, shared validation harness or summary files.

## Phase goal

Reference-01 does not read as bare rings on a clean spine. The central truss/hull zone carries dense ochre tankage, dark rectangular radiator/panel arrays, antennae, service equipment and small attached cargo/hardware masses. The assembly proxy previously had only a sparse handful of these elements.

This phase increases exterior-facility distribution in `assets/sculta/ghost_ring_assembly_validation.sculta` while keeping the detailed reusable facility masters unchanged.

## Assembly additions

### Spine facilities

- Added a second simplified ochre tank bank on the opposite side of the spine.
- Increased tank-body instances from 6 to 10.
- Increased positive/negative dome instances from 6 to 10 each.
- Expanded dark radiator/panel wings from 2 to 4 placements.
- Expanded matching radiator frames from 2 to 4 placements.
- The radiator placements now appear on alternating sides of outer spine bays rather than only the two middle bays.

### Ring-mounted facilities

Added simplified witness geometry at the outer rim:

- 9 olive service-pallet masses;
- 6 smaller ochre cargo canisters;
- 6 shorter antenna masts in addition to the existing 6 long antenna masts/tips.

Angular placement is deliberately irregular across the three ring stations. These are proxy silhouettes only; the detailed reusable masters remain:

- `ghost_ring_tank_cluster.sculta`
- `ghost_ring_antenna_array.sculta`
- `ghost_ring_radiator_wing.sculta`
- `ghost_ring_service_pallet.sculta`

## Strict validation

The full strict batch completed with exit status `0`. Across all current `.sculta` logs:

- `WT=bad/fail` count: `0`;
- nonzero `NM` count: `0`.

Assembly-specific results:

- strict exit status `0`;
- 1649 instance placements;
- no `THIN_WALL` warnings;
- no `EXTREME_ASPECT` warnings;
- no `GRAZING_GAP` warnings;
- approximately 1789 `PART_INTERSECTION` warnings;
- one `CONTACT_CHECK_INCOMPLETE` warning because the pairwise contact checker reaches its pair budget.

The intersection warnings remain dominated by intentional embedded hard-surface joins across the large proxy assembly. The contact budget warning is a checker coverage limitation, not a watertightness or non-manifold failure.

GLB inspection:

| Asset | GLB nodes | Mesh nodes | Unique meshes | Primitives | Materials | glTF size X × Y × Z | Duplicate materials |
|---|---:|---:|---:|---:|---:|---|---|
| `ghost_ring_assembly_validation` | 1680 | 1649 | 49 | 1721 | 43 | `129.888 × 143.120 × 165.400 m` | none |

The small radial bounding-size increase versus the previous assembly is expected because more equipment now projects beyond the nominal `60 m` ring outer radius.

## Actual preview inspection

The inspected image was:

- `build/sculta/ghost_ring_assembly_validation.png`

Visual verdict:

- The ring silhouette is busier and closer to Reference-01: small rim-mounted pallets/canisters and short antennae now break the formerly clean circular outline.
- The spine reads as a more occupied industrial core, with denser ochre tankage and black rectangular radiator/panel arrays.
- Open habitat lattice patches remain visible and are not overwhelmed by the new equipment.
- The additional radiator arrays help convey the black rectangular infrastructure visible along Reference-01's spine/hull zone.

Remaining visual limitations:

- Rim-mounted service pallets still read as small blocky ticks at assembly scale; they need detailed closeup validation rather than more proxy complexity.
- The black radiator/panel arrays are very dark and graphically strong in the schematic preview. Final judgment requires Unity lighting/materials.
- Some antenna/equipment elements still visually detach in orthographic projection even when they are geometrically anchored at the ring radius.
- The module type sequence remains mathematically regular: closed/open/bay families still alternate in a repeating 30° cadence, with station phase offsets providing most of the variation.

## Remaining gaps

1. Ring module type arrangement should become less regular, ideally with contiguous open-habitat arcs rather than perfectly alternating module types.
2. Exterior equipment still needs more varied orientation/support trusses, not only more objects.
3. No detailed closeup exists for equipment mounted on the outer ring rim.
4. Final Reference-01 quality still depends on Unity assembly, lighting, material roughness/wear and Earth-side composition.

## Next executable steps

1. Rebalance ring module type assignment so open-habitat modules form irregular contiguous arcs while closed and service-bay modules fill the remaining seam datums.
2. Add support frames/cable trays connecting service pallets and cargo canisters to the rim.
3. Validate a closeup of one rim-mounted equipment cluster.
4. Preserve strict WT/NM health and avoid non-uniform scaling of radially offset instances.
