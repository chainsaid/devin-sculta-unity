# Ghost-ring review 001 — full-size module standard, spine node and truss bay

Date: 2026-12-24
Branch: `modeling/ghost-ring`
Validation command: `tools/validate_sculta_assets.sh`
Scope: Reference-01 ghost-ring/station exterior only. This review intentionally does not modify GF-731 hull, docking-tunnel, airlock/corridor, shared validation harness or summary files.

## Phase goal

The first phase establishes the full-size construction standard needed to grow beyond the existing local `ghost_ring_exterior_segment.sculta` study. The existing segment remains useful as a detail-language reference, but its `5.2–6.2 m` radius is a close-up construction kit rather than a plausible habitat-ring radius. The new module family therefore uses a larger explicit station scale:

- annular ring inner radius: `48.0 m`;
- annular ring outer radius: `60.0 m`;
- ring radial thickness: `12.0 m`;
- ring axial depth: `9.6 m`;
- ring module angular width: `30°` (`±15°` about module center);
- spine truss bay length: `36.0 m`;
- spine/node flange interface radius: `2.88 m`;
- flange bolt-circle radius: `2.48 m`;
- spine pressure/utility core radius: about `1.05–2.05 m` depending on node/truss section.

The coordinate convention follows the existing ghost-ring master: the ring plane is source `XZ`, and the ring/spine axis is source `Y`.

## New authoritative masters

1. `assets/sculta/ghost_ring_outer_segment.sculta`
   - one reusable 30° annular ring module;
   - panelized front/rear skins, inner/outer rim thickness, end interface bulkheads, raised interface ribs and fasteners;
   - open service/habitat bays with backing, deck hints and practical lights;
   - spoke receiver sockets at the inner rim;
   - hoop structure, service pipes, windows and restrained identity banding.

2. `assets/sculta/ghost_ring_spine_node.sculta`
   - central pressure core and octagonal collar;
   - truss-bay end flanges and bolt circles;
   - three radial spoke directions at `0°/+120°/-120°`, repeated across three axial planes;
   - short spoke root stubs terminating at a reusable `r=9.5 m` interface datum;
   - diagonal truss webs, service rings/pipes, access panels and status lights.

3. `assets/sculta/ghost_ring_spine_truss.sculta`
   - 36 m open lattice spine bay matching the node flange standard;
   - central pressure/utility core;
   - segmented square-corner longerons, square hoop frames and split diagonal face webs;
   - segmented red/copper/black utility runs;
   - segmented yellow EVA guide rail, standoffs, access panels and markers.

## Strict validation and GLB inspection

The full strict batch completed with exit status `0`. Across all current `.sculta` logs:

- `WT=bad/fail` count: `0`;
- nonzero `NM` count: `0`.

New GLB inspection summary:

| Asset | GLB nodes | Mesh nodes | Unique meshes | Primitives | Materials | glTF size X × Y × Z | Duplicate materials |
|---|---:|---:|---:|---:|---:|---|---|
| `ghost_ring_outer_segment` | 139 | 109 | 32 | 127 | 31 | `23.473 × 31.348 × 10.480 m` | none |
| `ghost_ring_spine_node` | 107 | 87 | 16 | 87 | 15 | `15.098 × 17.404 × 7.520 m` | none |
| `ghost_ring_spine_truss` | 130 | 112 | 18 | 112 | 16 | `5.850 × 5.850 × 36.040 m` | none |

The glTF dimensions reflect the usual source-axis conversion rather than source `XZ/Y` axes. The important interface dimensions are the authored source dimensions above.

## Actual preview inspection

The generated quad previews were inspected directly:

- `build/sculta/ghost_ring_outer_segment.png`
- `build/sculta/ghost_ring_spine_node.png`
- `build/sculta/ghost_ring_spine_truss.png`

Current visual verdict:

- The outer segment reads as a thick manufactured annular slice rather than a flat decorative torus. In isolation it still resembles a curved wall section; this is expected until neighboring modules and exterior facilities are assembled.
- The spine node reads clearly as a hub with three spoke directions and trussed axial separation. The end flange/bolt-circle language is visible.
- The spine truss reads as an open engineered lattice rather than a smooth pipe. The segmented utility runs and EVA rail are visible without relying on accidental paper-thin geometry.

## Lint interpretation

Final lint classes by asset:

| Asset | `PART_INTERSECTION` | `GRAZING_GAP` | `THIN_WALL` | `EXTREME_ASPECT` |
|---|---:|---:|---:|---:|
| `ghost_ring_outer_segment` | 68 | 6 | 0 | 0 |
| `ghost_ring_spine_node` | 122 | 0 | 0 | 0 |
| `ghost_ring_spine_truss` | 248 | 0 | 0 | 0 |

The intersection counts are high because these masters intentionally preserve separate manufactured pieces rather than boolean-merging everything into one shell:

- lattice longerons, hoop frames and diagonal webs physically meet;
- end caps, raised ribs and fasteners intentionally seat into bulkheads;
- pipe clamps bear against service pipes;
- spoke sockets/caps/root stubs overlap at structural joints;
- segmented truss members overlap slightly at joints.

These are documented hard-surface embedding/welded-joint contacts, not watertight or non-manifold failures. The six outer-segment grazing gaps are microscopic panel/end-datum gaps caused by curved panel segmentation; they are not structural interface dimensions and will be corrected or deliberately overlapped in a later refinement if visible in assembly renders.

The first truss version had `THIN_WALL`/`EXTREME_ASPECT` warnings on continuous 35 m pipes, longerons, webs and EVA rail. Those were corrected by segmenting long members and thickening lattice webs. No `THIN_WALL` or `EXTREME_ASPECT` warning remains in the final truss master.

## Interface logic

The intended assembly logic is:

```text
spine truss bay -- flange/bolt circle -- spine node -- spoke root stubs -- ring spoke interfaces -- 30° annular module
```

Ring modules share the same end-bulkhead angular datum at `±15°`. Twelve modules complete a 360° ring if all are populated. Not every module must carry identical detail; the shared structural interface is the fixed part, while bays/windows/service dressing can vary by module.

## Remaining gaps

This is only phase 1. The station is not yet visually close to reference 01. Missing or incomplete items include:

- an actual multi-module ring assembly proving neighboring end-cap alignment;
- longer spoke trusses connecting the `r=9.5 m` node datum to the ring inner rim at `r=48 m`;
- exterior tank clusters, antenna masts, radiators and service pallets;
- variation between adjacent ring modules so the ring does not become mechanical repetition;
- multiple rings distributed along the spine;
- Unity-scale composition/appearance validation;
- final wear, roughness, decals, lighting and Earth-side composition.

## Next executable steps

1. Add `ghost_ring_external_facilities.sculta` with reusable tank/antenna/radiator/pallet clusters.
2. Add a simplified `ghost_ring_assembly_validation.sculta` using the fixed interface dimensions to test adjacent 30° module closure and spine/truss continuity without depending on generated GLBs.
3. Extend spoke trusses from the node datum to the ring inner rim.
4. Introduce module variation before duplicating the ring.
