# Ghost-ring review 003 — assembly/interface validation and first full station silhouette

Date: 2026-12-24
Branch: `modeling/ghost-ring`
Validation command: `tools/validate_sculta_assets.sh`
Scope: Reference-01 ghost-ring/station exterior only. This review intentionally does not modify GF-731 hull, docking-tunnel, airlock/corridor, shared validation harness or summary files.

## Phase goal

The first two phases established independent module and equipment masters. This phase tests whether their shared dimensions actually assemble into a credible multi-ring station instead of remaining isolated parts.

Two new validation assets were created:

1. `assets/sculta/ghost_ring_assembly_validation.sculta`
   - full-station dimensioned proxy;
   - three complete 12-module rings;
   - spine nodes, 36 m truss bays and radial spoke trusses;
   - simplified exterior tank/radiator/antenna witnesses.

2. `assets/sculta/ghost_ring_interface_closeup.sculta`
   - one neighboring-module seam isolated at inspectable scale;
   - front/rear skins, inner/outer rims, shared end bulkhead, ribs/bolts;
   - controlled hoop/service-pipe setbacks;
   - one spoke socket and short spoke-truss sample.

These are validation masters, not replacements for the detailed independent assets.

## Fixed assembly dimensions tested

### Ring/module closure

- ring inner radius: `48.0 m`;
- ring outer radius: `60.0 m`;
- ring axial depth: `9.6 m`;
- module angle: `30°`;
- modules per ring: `12`;
- ring stations: `Y = -43.2, 0, +43.2 m`;
- seam phase by ring station: `0°, +10°, +20°`.

The angular panel setback at the closeup seam is `0.14°` on each side, total `0.28°`. At radius `54 m` that is approximately `0.264 m` of arc length. The shared structural end bulkhead is `0.30 m` thick, so it intentionally occupies and slightly compresses/overlaps that manufactured gap. This is the desired hard-surface seam condition, not an accidental micro-gap.

Hoop arcs stop at `±0.65°` from the seam; red/copper service arcs stop at `±0.82°`. Those are deliberate manufactured end setbacks rather than pretending continuous pipes pass through a bulkhead.

### Spine/node/truss pitch

- detailed node pressure-core length: `7.2 m`;
- node end-flange outer face datum: approximately `±3.6 m` from node center;
- truss bay nominal length: `36.0 m`;
- resulting ring-center pitch: `3.6 + 36.0 + 3.6 = 43.2 m`;
- validated inter-ring bay centers: `Y = ±21.6 m`;
- extension bay centers: `Y = ±64.8 m`.

### Spoke interface

- node-side spoke datum: `r = 9.5 m`;
- ring-side inner-rim datum: `r = 48.0 m`;
- radial spoke span: `38.5 m`;
- three spoke directions: `0°, +120°, -120°`;
- three axial spoke planes: local `Y = -3.05, 0, +3.05 m`.

The first assembly version used an oversized `±0.78 m` square truss cross-section. The closeup exposed this as incompatible with the phase-1 node end plate (`1.05 × 1.38 m`) and socket geometry. The validation standard was corrected to:

- spoke leg centers: local `Y = ±0.36 m`, `Z = ±0.52 m`;
- spoke leg radius: `0.15 m`;
- resulting outer truss envelope about `1.02 × 1.34 m` before hoop/plate allowances.

This is now consistent with the node end-plate envelope and the larger ring-side socket.

## Variation strategy in the validation assembly

The assembly is still a proxy, but it no longer uses one identical ring stamp:

- front module family A: base ivory;
- front module family B: worn/darker ivory;
- front module family C: service-bay cut panel;
- module families rotate through the 12 module positions;
- the three ring stations use different seam phases.

This is a first anti-mechanical-repetition test. It is not yet enough for final Reference-01 quality, but it proves the module system can vary without changing interface dimensions.

## Strict validation and GLB inspection

The full strict batch completed with exit status `0`. Across all current `.sculta` logs:

- `WT=bad/fail` count: `0`;
- nonzero `NM` count: `0`.

New GLB inspection summary:

| Asset | GLB nodes | Mesh nodes | Unique meshes | Primitives | Materials | glTF size X × Y × Z | Duplicate materials |
|---|---:|---:|---:|---:|---:|---|---|
| `ghost_ring_assembly_validation` | 1481 | 1456 | 40 | 1528 | 34 | `124.286 × 143.120 × 165.400 m` | none |
| `ghost_ring_interface_closeup` | 70 | 43 | 24 | 45 | 25 | `29.480 × 59.869 × 10.460 m` | none |

The assembly dimension exceeds the bare `120 m` ring diameter because it includes radial antenna witnesses and the extended spine bays.

## Actual rendered-image inspection

The high-resolution `1024 px` quad previews were inspected directly before the batch script regenerated standard previews:

- `build/sculta/ghost_ring_assembly_validation.png`
- `build/sculta/ghost_ring_interface_closeup.png`

Visual verdict:

- The full assembly now reads unambiguously as **three large habitat rings mounted along a trussed spine**. The front view proves continuous ring closure; right/top views prove ring spacing along the spine; the isometric view shows spoke trusses, central nodes, tank masses, radiator/panel witnesses and radial antennae.
- The closeup clearly shows two curved neighboring modules meeting at a single seam plane. The shared bulkhead, seam ribs, bolt rows, hoop setbacks and inner spoke attachment are readable.
- The corrected spoke truss no longer visually or dimensionally overwhelms its socket/end plates.

However, the assembly is not yet close to final Reference-01 appearance:

- ring shells still read as large smooth tire-like slabs at far view;
- habitat/window layering inside the rings is only hinted at;
- exterior tanks/radiators/antennae are simplified witness geometry, not the detailed phase-2 masters;
- spoke density is high but visually noisy because all three axial planes overlap in projection;
- no Unity lighting, wear, roughness variation, Earth limb or cinematic composition has been validated.

These are expected proxy limitations, not validation failure.

## Lint interpretation

Final lint classes:

| Asset | `PART_INTERSECTION` | `GRAZING_GAP` | `THIN_WALL` | `EXTREME_ASPECT` | Other |
|---|---:|---:|---:|---:|---|
| `ghost_ring_assembly_validation` | 1961 | 0 | 0 | 0 | 1 `CONTACT_CHECK_INCOMPLETE` |
| `ghost_ring_interface_closeup` | 66 | 0 | 0 | 0 | none |

The very high assembly intersection count is expected because the scene contains `1456` instances of separate manufactured pieces: hoop frames touch legs, diagonals touch frames, end bulkheads intersect panel edges, flange rings meet nodes/bays, and equipment witnesses overlap mounting volumes. They are construction contacts, not watertight/non-manifold failures.

`CONTACT_CHECK_INCOMPLETE` means Sculta reached its pairwise contact budget (`4096` of `4117` candidates checked, `21` skipped). It is not a strict geometry failure. In future, large assembly lint should be interpreted by part family rather than raw pair count.

The earlier closeup grazing gaps were useful: they exposed the oversized spoke-cross-section mismatch. After correcting the truss interface, no `GRAZING_GAP`, `THIN_WALL` or `EXTREME_ASPECT` warning remains in either validation asset.

## Interface verdict

The assembly validates these relationships at current proxy accuracy:

1. twelve 30° ring modules close into a complete circular ring;
2. neighboring modules share a single seam bulkhead rather than duplicated/conflicting end geometry;
3. three rings can be spaced along the spine using the phase-1 node/flange/36 m bay pitch;
4. spoke trusses span the intended `r=9.5 m` to `r=48 m` structural gap;
5. spoke cross-sections fit the corrected node/ring interface envelope;
6. exterior facility families can be placed along the spine/ring without changing the primary structural dimensions.

## Remaining gaps and next executable steps

1. Author a reusable detailed `ghost_ring_spoke_truss.sculta` master using the corrected `±0.36/±0.52` interface standard; the current spokes are assembly proxies only.
2. Add ring-side socket integration to that detailed spoke master and validate it against the closeup.
3. Increase ring-shell interior layering: open bays, habitat windows, ribs and service decks rather than smooth annular slabs.
4. Replace assembly witness equipment with placement studies based on the detailed phase-2 tank/antenna/radiator/pallet masters.
5. Consider Unity for final multi-GLB assembly/lookdev validation; Sculta remains the geometry authority, but large-scale cinematic assembly is outside its strongest workflow.
