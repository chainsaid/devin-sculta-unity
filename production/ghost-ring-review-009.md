# Ghost-ring review 009 — irregular contiguous open-habitat arcs

Date: 2026-12-24
Branch: `modeling/ghost-ring`
Validation command: `tools/validate_sculta_assets.sh`
Scope: Reference-01 ghost-ring/station exterior only. This review intentionally does not modify GF-731 hull, docking-tunnel, airlock/corridor, shared validation harness or summary files.

## Phase goal

Review 008 identified the remaining regularity problem: although the ring had closed, open and service-bay module types, they still alternated in a mathematically perfect 30° cadence. Reference-01 instead shows larger contiguous exposed habitat/truss arcs mixed with closed armor.

This phase reassigns module types in `assets/sculta/ghost_ring_assembly_validation.sculta` without changing the shared interface geometry.

## Module assignment

Each ring still has twelve 30° module positions and the same ±15° seam datums. The assignment is now irregular and differs per ring:

| Ring station | Closed armor positions `k` | Open habitat positions `k` | Service-bay positions `k` |
|---|---|---|---|
| ring 0, phase `0°` | `4,6,7,10,11` | `1,2,3` contiguous + `8` isolated | `0,5,9` |
| ring 1, phase `+10°` | `0,2,3,8,9` | `4,5,6` contiguous + `10` isolated | `1,7,11` |
| ring 2, phase `+20°` | `1,3,5,6,11` | `7,8,9` contiguous + `2` isolated | `0,4,10` |

Totals across the three-ring assembly:

- 15 closed armor modules;
- 12 open habitat modules;
- 9 service-bay modules;
- 36 total front modules.

The angle sets were checked programmatically after editing: every ring has exactly 12 unique module centers and they exactly match the expected `-30*k + phase` positions. During the edit, one accidental extra closed-module angle (`-340°` in ring 2) was caught by this check and removed before validation.

## Open-habitat witness alignment

The recessed witness structure now uses the same open-module angle assignments:

- hoop/service arcs follow all 12 open modules;
- contiguous open triplets produce longer nearly continuous service/hoop runs;
- radial ribs are grouped per ring into contiguous-triplet and isolated-module families;
- lit windows use the same grouping;
- green habitat-glass witnesses use explicit matched rotations.

This keeps the aperture dressing aligned with the new irregular module layout instead of leaving it in the old regular quadrant positions.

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
- approximately 1772 `PART_INTERSECTION` warnings;
- one `CONTACT_CHECK_INCOMPLETE` warning because the pairwise checker reaches its pair budget.

The intersection warnings remain dominated by intentional embedded hard-surface joins. The contact budget warning remains a checker coverage limitation in the very large assembly proxy.

GLB inspection:

| Asset | GLB nodes | Mesh nodes | Unique meshes | Primitives | Materials | glTF size X × Y × Z | Duplicate materials |
|---|---:|---:|---:|---:|---:|---|---|
| `ghost_ring_assembly_validation` | 1680 | 1649 | 49 | 1721 | 43 | `129.888 × 143.120 × 165.400 m` | none |

## Actual preview inspection

The inspected image was:

- `build/sculta/ghost_ring_assembly_validation.png`

Visual verdict:

- The open habitat detail now forms larger contiguous arcs instead of evenly spaced single-module patches.
- The iso view is visibly closer to Reference-01: extended exposed lattice/habitat sectors appear on multiple rings, while other sectors remain closed armor.
- The ring stations no longer share the same open/closed angular rhythm.
- The irregular open arcs also make the red/copper service lines and warm window clusters read as coherent inhabited sectors rather than isolated decoration.

Remaining visual limitations:

- Closed armor regions still dominate large portions of the ring surface.
- The proxy interiors remain regular within each open module even though the module-level distribution is now irregular.
- Orthographic four-view rendering flattens the three rings and makes some equipment hard to interpret; the iso view is the meaningful check.
- This remains an assembly proxy, not a detailed multi-module master.

## Remaining gaps

1. Open-module interiors still need uneven lighting, missing/darker cells, cover strips and local damage-like variation.
2. Rim-mounted equipment needs support frames/cable trays and closeup validation.
3. Detailed closed/open/insert masters are still not combined into a committed multi-module ring assembly.
4. Unity lighting/material/lookdev validation is still required for final Reference-01 fidelity.

## Next executable steps

1. Add intra-module variation to open arcs: partial cover strips, dark missing cells, uneven window density and occasional broken/interrupted service lines.
2. Build a closeup validation scene for one contiguous 90° open arc.
3. Add rim-equipment support frames and cable trays.
4. Continue preserving strict WT/NM health and exact 12-module-per-ring coverage.
