# Ghost-ring review 006 — open habitat module variant and recessed interior validation

Date: 2026-12-24
Branch: `modeling/ghost-ring`
Validation command: `tools/validate_sculta_assets.sh`
Scope: Reference-01 ghost-ring/station exterior only. This review intentionally does not modify GF-731 hull, docking-tunnel, airlock/corridor, shared validation harness or summary files.

## Phase goal

Review 005 added a reusable habitat insert, but the first shell+insert composite exposed two related visibility problems:

1. the insert's lit windows were initially mounted slightly outside the front shell plane, making them read as armor-surface decals rather than recessed habitat lights;
2. once they were correctly recessed, the closed armored module hid almost all of the insert, so the large ring still read as a smooth closed shell.

This phase corrects the insert depth and adds a second module family:

- `assets/sculta/ghost_ring_open_habitat_segment.sculta`

The open variant keeps the same 30° structural/interface envelope as the closed module while exposing the inhabited/services layer through the front annular face.

## Habitat-insert depth correction

The warm windows, dark windows and green habitat-glass panels in `ghost_ring_habitat_insert.sculta` are now recessed behind the front shell datum:

- lit rows use `front_y + 0.42`;
- dark windows use `front_y + 0.52`;
- green glass uses `front_y + 0.48`.

They are therefore interior lights visible through apertures and edges, not surface decoration pasted onto armor.

## New open habitat shell variant

`ghost_ring_open_habitat_segment.sculta` is a separate reusable module type, not a replacement for the closed armored segment.

Shared interface dimensions remain unchanged:

- inner radius `48.0 m`;
- outer radius `60.0 m`;
- axial depth `9.6 m`;
- 30° module width;
- shared ±15° end datums;
- three spoke receiver positions at axial `y=-3.05/0/+3.05`.

Main construction:

1. continuous segmented inner/outer cylindrical rims;
2. end bulkheads and interface ribs compatible with neighboring closed modules;
3. mostly closed rear armor;
4. front inner/outer armor strips;
5. alternating inner and outer removable cover plates in different radial bands;
6. seven radial front lattice ribs;
7. inner/mid/outer front hoop beams;
8. rear hoop structure;
9. spoke receiver sockets and caps;
10. exterior red/copper service pipes, clamps, aperture lights and warning marks.

The cover plates intentionally do not form continuous full-width shutters. Inner and outer plates occupy different radial bands and angular positions, leaving a recessed central services/habitat band visible.

## Build-only composite validation

Because direct import of complex multi-part GLBs remains unsuitable for Sculta assembly validation, a build-only composite script was generated locally by concatenating the open shell master and habitat-insert body while reusing shared helper definitions:

- `build/sculta/ghost_ring_open_module_composite.sculta`
- `build/sculta/ghost_ring_open_module_composite.glb`
- `build/sculta/ghost_ring_open_module_composite.png`

This file is generated validation evidence only and is not committed. The committed `.sculta` masters remain authoritative.

Composite strict evaluation passed:

- `WT=ok` for parts;
- `NM=0`;
- strict exit status `0`;
- 18 direct parts and 178 instance placements;
- composite lint warning count: 92 `PART_INTERSECTION` warnings, consistent with intentional structural embedding across shell ribs, rims, sockets, pipes, decks and habitat equipment.

## Actual preview inspection

The inspected image was:

- `build/sculta/ghost_ring_open_module_composite.png`

Visual verdict:

- The open module no longer reads as a smooth tire-like shell.
- Warm interior lights, red service lines, radial lattice ribs, offset cover plates and dark pressure-cell structure are visible through the open annular face.
- The removable cover plates now read as patchy manufactured armor rather than continuous shutters.
- The iso view still has large dark edge-on deck masses because the habitat insert uses real floor slabs. This is physically plausible, but future refinement should add more deck-edge grates, handrails and local material variation.
- The standard four-view renderer is not ideal for this ring coordinate convention; front/right/top labels do not map intuitively to the station's radial/axial semantics. The isometric view is therefore the most useful quick check.

## Strict validation and GLB inspection

The full strict batch completed with exit status `0`. Across all current `.sculta` logs:

- `WT=bad/fail` count: `0`;
- nonzero `NM` count: `0`.

Relevant GLB inspection:

| Asset | GLB nodes | Mesh nodes | Unique meshes | Primitives | Materials | glTF size X × Y × Z | Duplicate materials |
|---|---:|---:|---:|---:|---:|---|---|
| `ghost_ring_open_habitat_segment` | 77 | 51 | 23 | 53 | 21 | `13.888 × 31.348 × 10.470 m` | none |
| `ghost_ring_habitat_insert` | 169 | 145 | 18 | 145 | 16 | `8.811 × 26.506 × 8.173 m` | none |

Lint classes:

| Asset | `PART_INTERSECTION` | `GRAZING_GAP` | `THIN_WALL` | `EXTREME_ASPECT` |
|---|---:|---:|---:|---:|
| `ghost_ring_open_habitat_segment` | 63 | 0 | 0 | 0 |
| `ghost_ring_habitat_insert` | 19 | 0 | 0 | 0 |

The intersections are deliberate hard-surface joins: lattice beams pass into rims and hoops, socket caps embed in sockets, clamps capture pipes, ribs penetrate deck plates, and equipment seats against bulkheads.

## Remaining gaps

1. The detailed open module and insert are validated as a build-only composite, not yet as a committed combined assembly master.
2. Deck edges need additional grates, handrails, trays and small equipment silhouettes.
3. Habitat windows are correctly recessed but still mostly planar rectangular boxes; future work can add frames, shutters and varied room-depth hints.
4. The station assembly proxy still uses simplified ring panel families; it does not yet represent alternating closed/open module types explicitly.
5. Unity assembly/lighting/lookdev remains necessary for final Reference-01 judgment.

## Next executable steps

1. Extend the assembly validation proxy so some 30° modules read as open habitat modules and others as closed armored modules while preserving seam phases.
2. Add deck-edge grates, handrails, cable trays and localized color variation to the habitat insert.
3. Validate how the open/closed module alternation affects the three-ring silhouette at full assembly scale.
4. Continue avoiding non-uniform scale on radially offset instances unless a dedicated local-pivot hierarchy is deliberately designed.
