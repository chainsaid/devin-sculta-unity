# Ghost-ring review 007 — assembly-scale open habitat module alternation

Date: 2026-12-24
Branch: `modeling/ghost-ring`
Validation command: `tools/validate_sculta_assets.sh`
Scope: Reference-01 ghost-ring/station exterior only. This review intentionally does not modify GF-731 hull, docking-tunnel, airlock/corridor, shared validation harness or summary files.

## Phase goal

The detailed open module composite in review 006 proved the shell+insert concept at one-module scale. The full assembly proxy still showed three mostly smooth annular shells because every front module was closed armor or carried only a small service bay.

This phase extends `assets/sculta/ghost_ring_assembly_validation.sculta` so one of the three rotating 30° module families becomes an open-habitat family at assembly scale.

## Assembly changes

The former plain worn front-panel family was replaced by `assembly_front_panel_open`:

- same 30° interface geometry;
- same radial thickness and seam placement;
- large central aperture cut through the front annular skin;
- bright cut-edge material on the aperture rim;
- one open module every 90° in each ring station;
- station seam phase offsets remain `0/+10/+20°`, so open modules do not line up as a repeated axial stripe.

Behind those apertures the proxy now includes simplified witness structure rather than duplicating the detailed insert master:

1. dark middle hoop structure;
2. red and copper service lines;
3. five radial ribs per open module;
4. four warm window witnesses per open module;
5. one green habitat-glass witness per open module.

Pipe diameters were increased slightly during validation to avoid `THIN_WALL`/`EXTREME_ASPECT` style long-wire artifacts. Final proxy values are intentionally chunky because this is a silhouette/assembly proof, not the detailed pipe master.

## Strict validation

The full strict batch completed with exit status `0`. Across all current `.sculta` logs:

- `WT=bad/fail` count: `0`;
- nonzero `NM` count: `0`.

Assembly-specific validation:

- strict exit status `0`;
- 1612 instance placements;
- no `THIN_WALL` warnings after service/hoop diameter correction;
- no `EXTREME_ASPECT` warnings;
- no `GRAZING_GAP` warnings;
- approximately 1786 `PART_INTERSECTION` warnings;
- one `CONTACT_CHECK_INCOMPLETE` warning because the pairwise contact checker reaches its pair budget.

The contact budget warning remains a limitation of checking a very large proxy assembly, not a WT/NM failure. The intersection count remains dominated by intentional embedded truss, hoop, socket, clamp, equipment and hard-surface joints.

GLB inspection:

| Asset | GLB nodes | Mesh nodes | Unique meshes | Primitives | Materials | glTF size X × Y × Z | Duplicate materials |
|---|---:|---:|---:|---:|---:|---|---|
| `ghost_ring_assembly_validation` | 1642 | 1612 | 46 | 1684 | 40 | `124.286 × 143.120 × 165.400 m` | none |

The bounding size is unchanged because the new details remain inside the established ring envelope.

## Actual preview inspection

The inspected image was:

- `build/sculta/ghost_ring_assembly_validation.png`

Visual verdict:

- The full ring now reads less like three smooth tires.
- Open lattice/habitat patches are clearly visible at multiple angular positions.
- The patches are distributed one per quadrant per ring and phase-shifted between ring stations, avoiding a mechanically repeated axial stripe.
- The open areas reveal warm window dots, red/copper service lines and dense radial/hoop lattice rather than empty holes.
- The three-ring iso view now gives a much stronger giant-station read: rings, spokes, central spine, exposed deck zones, tanks and small exterior equipment are visible together.

Remaining visual limitations:

- The closed modules still dominate the ring surface and remain relatively smooth at this preview resolution.
- The open aperture grids are proxy-dense and somewhat uniform inside each open module.
- Exterior facilities are still sparse relative to Reference-01.
- The preview camera projection makes some antenna/service elements appear as isolated specks even when they are anchored at ring radius.

## Interpretation

This is an assembly-validation improvement, not a claim that the detailed module masters have been merged into the assembly. The proxy now communicates the intended alternation:

```text
closed armored module / small service-bay module / open habitat module
```

The detailed reusable masters remain:

- `ghost_ring_outer_segment.sculta` — closed armored module;
- `ghost_ring_open_habitat_segment.sculta` — open shell variant;
- `ghost_ring_habitat_insert.sculta` — detailed inhabited/services insert.

## Remaining gaps

1. Exterior facility distribution in the assembly proxy is still too sparse for Reference-01.
2. Open-module aperture interiors need less regular local variation if pushed further.
3. No committed master yet represents a full detailed multi-module ring; detailed combination remains a build-only validation technique.
4. Unity assembly and lighting are still required for final material, scale and composition judgment.

## Next executable steps

1. Increase exterior facility diversity/distribution in the assembly proxy using simplified witness geometry informed by the committed tank/antenna/radiator/service-pallet masters.
2. Add more local variation inside open modules: offset cover plates, broken panel strips, uneven lighting and occasional missing/darker cells.
3. Consider a dedicated closeup validation scene for one closed/open module seam.
4. Preserve the documented rule against non-uniform scaling of radially offset instances.
