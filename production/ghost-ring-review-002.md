# Ghost-ring review 002 — exterior tank, antenna, radiator and service-pallet facilities

Date: 2026-12-24
Branch: `modeling/ghost-ring`
Validation command: `tools/validate_sculta_assets.sh`
Scope: Reference-01 ghost-ring/station exterior only. This review intentionally does not modify GF-731 hull, docking-tunnel, airlock/corridor, shared validation harness or summary files.

## Phase goal

Reference `01-Ghost-Fleet.png` is not only a set of smooth habitat rings. Its large-scale readability comes from contrasting exterior system families:

- exposed ochre/gold pressure vessels clustered along the spine;
- slender lattice antenna/sensor masts;
- dark rectangular radiator/panel wings;
- foreground EVA service structure, yellow rails and work hardware.

This phase adds those missing reusable exterior-facility families as independent Sculta masters. They are deliberately separate assets rather than baked into the ring module so later ring instances can receive varied equipment placement instead of mechanical repetition.

## New authoritative masters

1. `assets/sculta/ghost_ring_tank_cluster.sculta`
   - three parallel pressure vessels in a triangular arrangement;
   - shallow ellipsoidal end domes, reinforcing hoops and insulation bands;
   - low longitudinal/transverse cradle beams, saddle blocks and end stops;
   - positive-end copper/red manifold, valve necks/bodies/wheels;
   - hazard plates, inspection panels and status lights.

2. `assets/sculta/ghost_ring_antenna_array.sculta`
   - bolted root plate, hinge and equipment boxes;
   - segmented square-lattice mast along radial `+X`;
   - shallow solid dish reflector, thickened rim, feed horn and triangular feed supports;
   - segmented copper/red conduits, short whip antennas, warning plate and navigation/status lights.

3. `assets/sculta/ghost_ring_radiator_wing.sculta`
   - bolted mounting plate, oversized rotary hinge, drive motor and deployment booms;
   - six thick removable radiator cassettes rather than paper-thin panels;
   - dark graphite radiator faces matching the black rectangular panel language in Reference-01;
   - perimeter frame, cassette separators, serpentine copper coolant runs and warning/nav details.

4. `assets/sculta/ghost_ring_service_pallet.sculta`
   - bolted exterior work deck with mounting pads and segmented anti-slip strips;
   - yellow EVA handrail with posts and a deliberate equipment-transfer opening;
   - tool cabinet, supply crates, control pedestal, cable reel and articulated crane;
   - tiedowns, warning plates and work/status lights.

## Coordinate and reuse convention

All four masters preserve the ghost-ring coordinate convention already established in phase 1:

- ring plane: source `XZ`;
- spine axis: source `Y`;
- antenna radial pointing direction: local `+X`;
- radiator/service-pallet outward normal: local `Y`.

These are local construction conventions, not final assembly placements. The assets remain independent so the assembly phase can mirror, rotate and vary them around ring modules and spine bays.

## Strict validation and GLB inspection

The full strict batch completed with exit status `0`. Across all current `.sculta` logs:

- `WT=bad/fail` count: `0`;
- nonzero `NM` count: `0`.

New GLB inspection summary:

| Asset | GLB nodes | Mesh nodes | Unique meshes | Primitives | Materials | glTF size X × Y × Z | Duplicate materials |
|---|---:|---:|---:|---:|---:|---|---|
| `ghost_ring_tank_cluster` | 82 | 64 | 16 | 64 | 16 | `5.600 × 4.655 × 11.091 m` | none |
| `ghost_ring_antenna_array` | 91 | 66 | 22 | 66 | 22 | `11.450 × 4.300 × 3.270 m` | none |
| `ghost_ring_radiator_wing` | 67 | 46 | 18 | 46 | 16 | `8.755 × 5.260 × 1.935 m` | none |
| `ghost_ring_service_pallet` | 96 | 70 | 25 | 70 | 25 | `6.360 × 4.374 × 2.975 m` | none |

## Actual preview inspection

The generated quad previews were inspected directly:

- `build/sculta/ghost_ring_tank_cluster.png`
- `build/sculta/ghost_ring_antenna_array.png`
- `build/sculta/ghost_ring_radiator_wing.png`
- `build/sculta/ghost_ring_service_pallet.png`

Visual verdict against Reference-01:

- **Tank cluster:** now reads as exposed ochre pressure vessels on a low mechanical cradle. This is much closer to the reference than the first internal version, whose cage-like frame dominated the silhouette. The triangular arrangement is not identical to the reference's inline pairs, but is a useful module variation and still reads as believable tankage.
- **Antenna array:** reads clearly as a long engineered lattice mast with a solid dish and feed supports. It captures the thin-but-constructed vertical antenna language visible around the reference spine. The dish is relatively large; later assembly should mix it with smaller mast-only variants.
- **Radiator wing:** the final graphite cassette faces are much closer to the black rectangular exterior panels in Reference-01 than the initial pale version. Thick cassettes, hinge hardware and copper coolant runs keep it physically constructed rather than a flat texture card.
- **Service pallet:** the yellow handrail, crane, reel and equipment are legible in front/top views. The fixed quad isometric view looks partly at the underside/backing side, so the deck reads as a dark slab there even though the equipment exists above it. This is a preview-orientation limitation plus a real visual-weight issue; later assembly should expose the rail/equipment side and may need a lighter/grated deck treatment.

## Lint interpretation

Final lint classes by asset:

| Asset | `PART_INTERSECTION` | `GRAZING_GAP` | `THIN_WALL` | `EXTREME_ASPECT` |
|---|---:|---:|---:|---:|
| `ghost_ring_tank_cluster` | 99 | 0 | 0 | 0 |
| `ghost_ring_antenna_array` | 181 | 0 | 0 | 0 |
| `ghost_ring_radiator_wing` | 53 | 0 | 0 | 0 |
| `ghost_ring_service_pallet` | 84 | 0 | 0 | 0 |

The intersections are intentional manufactured contact/embedding rather than accidental mesh corruption:

- tank hoops and saddles bear into cylindrical shells;
- valve necks, bodies and wheels overlap at mechanical joints;
- antenna mast segments, lattice hoops, diagonal webs, hinge parts and conduits meet at welded/clamped stations;
- radiator hinge/drive parts and panel/frame/coolant attachments overlap at mounting points;
- pallet rails, posts, deck strips, reel supports and equipment supports intentionally seat into the deck/frame.

No `THIN_WALL`, `EXTREME_ASPECT` or `GRAZING_GAP` warning remains in these four final masters. The service-pallet deck strips were segmented after the first version produced an extreme-aspect warning; the cable reel was lifted and given supports after grazing-gap warnings.

## Remaining gaps

These assets are still unassembled equipment families, not yet a complete ring-station silhouette. Missing work includes:

- a joining/assembly validation master proving adjacent 30° ring module closure;
- longer spoke trusses connecting the spine-node `r=9.5 m` datum to the ring inner rim at `r=48 m`;
- placement of tanks, antennae, radiators and pallets on the ring/spine in non-repeating arrangements;
- multiple habitat rings distributed along the spine;
- smaller antenna/mast-only variants and additional tank length variants;
- final Unity scale/lighting/material validation.

## Next executable steps

1. Build `ghost_ring_assembly_validation.sculta` with simplified but dimensionally accurate ring-sector, spoke and spine interface geometry.
2. Validate neighboring ring-module end closure and flange continuity using actual preview renders.
3. Extend the spoke system across the `38.5 m` gap between node interface radius `9.5 m` and ring inner radius `48 m`.
4. Use the four facilities from this phase as varied exterior dressing rather than identical repeated stamps.
