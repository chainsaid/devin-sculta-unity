# Ghost-ring review 005 — habitat insert and radial-instance transform correction

Date: 2026-12-24
Branch: `modeling/ghost-ring`
Validation command: `tools/validate_sculta_assets.sh`
Scope: Reference-01 ghost-ring/station exterior only. This review intentionally does not modify GF-731 hull, docking-tunnel, airlock/corridor, shared validation harness or summary files.

## Phase goal

The full assembly and isolated outer module both showed the same visual weakness: the large ring shell still risked reading as a smooth tire/wall rather than a layered inhabited station structure. This phase adds a reusable interior layer master:

- `assets/sculta/ghost_ring_habitat_insert.sculta`

It is designed to sit inside the 30° annular module envelope established by `ghost_ring_outer_segment.sculta`, not to replace that shell.

During visual inspection it also exposed an important radial-instance transform bug in earlier ring assets. That bug was corrected in:

- `assets/sculta/ghost_ring_habitat_insert.sculta`
- `assets/sculta/ghost_ring_outer_segment.sculta`
- `assets/sculta/ghost_ring_exterior_segment.sculta`

## New habitat-insert construction

The insert uses the same coordinate/interface standard as the ring module:

- ring inner radius: `48.0 m`;
- ring outer radius: `60.0 m`;
- module angular width: `30°`;
- ring axial depth: `9.6 m`;
- ring plane: source `XZ`;
- spine/ring axis: source `Y`.

Major construction families:

1. **Three concentric cylindrical deck layers**
   - radii `50.15`, `53.00` and `55.85 m`;
   - each split into ten curved manufactured plates;
   - small angular gaps instead of one smooth continuous shell.

2. **Pressure-cell bulkheads**
   - plain radial/axial partitions;
   - open bulkheads with large central passages;
   - intentional intersections with deck plates as structural joints.

3. **Axial ribs**
   - inner/mid/outer radial rows;
   - length limited to the ring depth;
   - no long paper-thin continuous rods.

4. **Dense organized windows**
   - three warm lit radial rows;
   - dark unlit panels;
   - greenish habitat-glass panels;
   - varied angular positions without mechanical exact repetition.

5. **Services and EVA details**
   - segmented dark ducts;
   - segmented red/copper service pipes;
   - segmented yellow EVA guide rails;
   - cabinets and status lights.

## Important transform correction

The first habitat-insert preview showed lit windows floating away from the curved structure. The cause was not a dimensioning error in the windows themselves. It was misuse of `scale=` on instances whose prototype vertices are already offset at radius `50–58 m` from the ring center.

In this Sculta scene representation, instance scaling is applied in the mesh/scene coordinate frame. Scaling `x` or `z` therefore scales the radial offset itself, pulling the part inward or pushing it outward instead of merely changing the window's local width. This also explained the small detached dots visible in earlier `ghost_ring_outer_segment` previews.

Correction applied:

- removed non-uniform `scale=` arrays from offset radial window instances;
- kept angular position variation instead of fake scale variation;
- applied the same correction to the original small `ghost_ring_exterior_segment` study because it had the same defect.

A useful confirmation is the corrected GLB bounding size of `ghost_ring_outer_segment`: it changed from the previously misleading `23.473 × 31.348 × 10.480 m` to `13.872 × 31.348 × 10.480 m`. The smaller radial dimension is consistent with the actual `12 m` annular thickness plus local details; the earlier inflated width was partly produced by incorrectly scaled offset instances.

## Strict validation and GLB inspection

The full strict batch completed with exit status `0`. Across all current `.sculta` logs:

- `WT=bad/fail` count: `0`;
- nonzero `NM` count: `0`.

Relevant GLB inspection:

| Asset | GLB nodes | Mesh nodes | Unique meshes | Primitives | Materials | glTF size X × Y × Z | Duplicate materials |
|---|---:|---:|---:|---:|---:|---|---|
| `ghost_ring_habitat_insert` | 169 | 145 | 18 | 145 | 16 | `8.811 × 26.506 × 8.812 m` | none |
| `ghost_ring_outer_segment` | 139 | 109 | 32 | 127 | 31 | `13.872 × 31.348 × 10.480 m` | none |
| `ghost_ring_exterior_segment` | 170 | 140 | 36 | 164 | 32 | `6.715 × 6.622 × 1.300 m` | none |

## Actual preview inspection

The generated previews were inspected directly:

- `build/sculta/ghost_ring_habitat_insert.png`
- `build/sculta/ghost_ring_outer_segment.png`

Visual verdict:

- The habitat insert now reads as a multi-layer inhabited/mechanical insert: stacked curved decks, pressure-cell partitions, ribs, lit windows and service lines are all visible.
- The previously floating window/fastener-like fragments are now attached to the curved structure.
- The corrected outer segment no longer shows the detached off-ring dots in the front/isometric previews.
- The insert alone still reads somewhat like a dark shelving/block assembly because the protective outer ring shell is absent from its standalone preview. That is acceptable for an insert asset, but final judgment requires a combined shell+insert assembly.
- The outer shell by itself remains smoother than the Reference-01 ring interior. The insert is therefore necessary rather than optional.

## Lint interpretation

Final lint classes:

| Asset | `PART_INTERSECTION` | `GRAZING_GAP` | `THIN_WALL` | `EXTREME_ASPECT` |
|---|---:|---:|---:|---:|
| `ghost_ring_habitat_insert` | 19 | 0 | 0 | 0 |
| `ghost_ring_outer_segment` | 70 | 6 | 0 | 0 |
| `ghost_ring_exterior_segment` | 68 | 0 | 0 | 0 |

Habitat-insert intersections are intentional structural contacts: ribs pass into deck plates, ducts cross/attach at ribs, cabinets sit against bulkheads, and similar hard-surface joints.

The six outer-segment grazing gaps are the same seam-edge micro-gap class documented in review 001. They are localized panel/end-datum artifacts, not the floating-instance problem corrected here. They remain candidates for a future seam refinement but do not affect strict WT/NM health.

## Remaining gaps

1. The habitat insert and outer shell have not yet been visually combined in one detailed assembly; they are compatible by shared dimensions but remain separate GLBs.
2. Deck panels are still large dark slabs in edge-on views and need more local grate/panel breakup in a future refinement.
3. Window size variation is currently achieved by different prototype families and angular placement, not per-instance scaling; additional size variants can be added explicitly.
4. Final Reference-01 quality still requires Unity composition, lighting, roughness/wear materials and Earth-side framing.

## Next executable steps

1. Create a detailed shell+insert combined validation asset or Unity test scene using the shared 30° interface dimensions.
2. Add more deck-edge grates, handrails, cable trays and local color/material variation to the insert.
3. Continue exterior equipment placement variation so the ring does not read as repeated identical modules.
