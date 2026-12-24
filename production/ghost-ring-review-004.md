# Ghost-ring review 004 — reusable detailed radial spoke truss

Date: 2026-12-24
Branch: `modeling/ghost-ring`
Validation command: `tools/validate_sculta_assets.sh`
Scope: Reference-01 ghost-ring/station exterior only. This review intentionally does not modify GF-731 hull, docking-tunnel, airlock/corridor, shared validation harness or summary files.

## Phase goal

The assembly validation in review 003 proved that radial spokes must span the structural gap from the spine-node datum to the ring inner rim. It also exposed an interface error in the first proxy: the initial square spoke cross-section was too large for the phase-1 node end plate. This phase turns the corrected interface into a reusable detailed master:

- `assets/sculta/ghost_ring_spoke_truss.sculta`

This is now the authoritative single-plane radial spoke truss. It is not a simplified assembly witness.

## Fixed interface dimensions

- radial axis: source `+X`;
- ring plane: source `XZ`;
- spine/ring axis: source `Y`;
- node-side radial datum: `r = 9.5 m`;
- ring-side radial datum: `r = 48.0 m`;
- total structural span: `38.5 m`;
- spoke leg centers: `Y = ±0.36 m`, `Z = ±0.52 m`;
- spoke leg radius: `0.15 m`;
- node end plate: `0.34 × 1.05 × 1.38 m`;
- ring end plate: `0.36 × 1.25 × 2.25 m`.

The truss envelope therefore fits the corrected interface logic established in `ghost_ring_interface_closeup.sculta` and the phase-1 node/ring socket dimensions.

## Construction detail

The master includes:

- node/ring end plates and backing collars;
- orientation-independent spherical interface fasteners;
- four segmented longitudinal truss legs;
- six rectangular hoop stations;
- alternating diagonal webs on all four truss faces;
- segmented copper/red utility pipes;
- pipe clamps at hoop stations;
- segmented yellow EVA guide rail and standoffs;
- access panels, warning plate, status lights and warm marker.

Long members are segmented into five overlapping structural bays. Utility pipes use `0.10 m` radius so they remain credible station-scale service lines and avoid accidental extreme-aspect lint.

## Strict validation and GLB inspection

The full strict batch completed with exit status `0`. Across all current `.sculta` logs:

- `WT=bad/fail` count: `0`;
- nonzero `NM` count: `0`.

`ghost_ring_spoke_truss` strict summary:

```text
OK [8.37ms] parts=71 insts=21
```

GLB inspection:

| Asset | GLB nodes | Mesh nodes | Unique meshes | Primitives | Materials | glTF size X × Y × Z | Duplicate materials |
|---|---:|---:|---:|---:|---:|---|---|
| `ghost_ring_spoke_truss` | 110 | 92 | 26 | 92 | 17 | `39.150 × 2.250 × 1.300 m` | none |

## Actual preview inspection

The generated `1024 px` preview was inspected directly:

- `build/sculta/ghost_ring_spoke_truss.png`

Visual verdict:

- The asset reads as a long, slender engineered lattice rather than a solid beam.
- End plates, alternating web directions, red/copper service lines and yellow EVA rail are visible even at whole-asset scale.
- The very thin silhouette is dimensionally intentional: a `38.5 m` radial span with an approximately `1.0–1.3 m` truss cross-section will inevitably read as a stick in a whole-object preview. This matches the reference's thin spoke/cable language better than a heavy solid beam.
- Because the whole-object camera frames the full span, fine fasteners and access details are small. That is a preview-scale limitation, not missing geometry; GLB statistics confirm the separate parts exist.

## Lint interpretation

Final lint classes:

| Asset | `PART_INTERSECTION` | `GRAZING_GAP` | `THIN_WALL` | `EXTREME_ASPECT` |
|---|---:|---:|---:|---:|
| `ghost_ring_spoke_truss` | 366 | 0 | 0 | 0 |

The intersections are intentional construction contact:

- legs, hoops and diagonal webs meet at welded lattice nodes;
- pipe segments overlap slightly at segment joints;
- clamps bear around service pipes;
- end collars/plates overlap lattice ends;
- interface fasteners are half-embedded;
- EVA standoffs intersect the rail and truss.

The first version produced ten `EXTREME_ASPECT` warnings on copper/red pipe segments. Pipe radius was increased from `0.085 m` to `0.100 m`, eliminating all thin/extreme warnings while improving station-scale plausibility.

## Remaining gaps

1. The detailed spoke is not yet instantiated inside a detailed ring/node assembly; current full assembly still uses simplified proxy spokes.
2. Ring-side socket integration needs a detailed receiving part rather than only an end plate.
3. The spoke has no curvature, tension cable secondary bracing or variation between radial positions.
4. Unity-scale lighting/material validation remains pending.

## Next executable steps

1. Add detailed ring-side socket reinforcement to the spoke or to a small companion interface asset.
2. Increase habitat-ring interior layering so the large rings stop reading as smooth tires.
3. Use the detailed spoke dimensions in subsequent assembly proxies or Unity composition validation.
