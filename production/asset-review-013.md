# Asset review 013 — docking/airlock tiling validation assembly

Date: 2026-12-23
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/tiling_validation_assembly.glb`

## Validation result

The new `tiling_validation_assembly` passes strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. The GLB was parsed as a glTF binary file to confirm hierarchy, mesh reuse, material slots and unique material names.

| Asset | Parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | GLB primitives | Materials | Source-space overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| `tiling_validation_assembly` | 3 | 296 | 320 | 299 | 37 | 299 | 36 | 7.94 × 3.72 × 5.40 (X width × Y length × Z height) | 296 |

No duplicate glTF material names are present. The inspector reports glTF-axis size as `7.940 × 5.400 × 3.720 m`; the length/height axes are reordered by the normal Z-up/glTF export convention.

The low `parts=3` count is intentional rather than a lack of scene structure: almost every repeated module component is an instance of a shared prototype. The three non-instance parts are the pitch ruler and its two geometric text labels. GLB inspection confirms heavy mesh reuse: 299 mesh-bearing nodes collapse to only 37 mesh definitions.

## Interpreting the lint warnings

295 lint items are `PART_INTERSECTION`; the remaining item is one `THIN_WALL` heuristic on the repeated docking compression-gasket prototype. There are no watertightness failures, non-manifold edges, `FLOATING_SHELL` warnings, extreme-aspect warnings, grazing micro-gap warnings or compiler clamp warnings in the final log.

The intersection count is expected because this assembly reproduces the manufactured layering of the two production tiling standards:

- splice bolts sit in docking half-flanges;
- rubber compression gaskets press into docking splice frames;
- hoop ribs cross longitudinal stringers;
- exterior stiffeners mount into the faceted tunnel shell;
- walkway grids, cargo rails and inspection strips overlap their support frames;
- corridor end gaskets press into rounded-square end frames;
- side walls, floor/ceiling grates, lamps, pads, window frames and glazing tuck into or behind the structural frames;
- floor/ceiling service pipes pass behind end frames and center hoops;
- pitch ticks are embedded in the shared pitch-ruler bar.

The gasket thin-wall warning is inherited from the production docking module design: the compliant rubber annulus is intentionally much thinner than the metal pressure frame and remains a separate material slot. These intersections are appropriate for the validation scene, but they do not replace Unity close-up z-fighting review of the full production masters.

## Assembly contents

### Docking tunnel pitch lane

- Three dimensionally simplified docking-midsection repetitions centered at `Y=-0.98 m`, `0` and `+0.98 m`.
- Exact `0.98 m` pitch: adjacent half-flanges meet at `Y=±0.49 m` and `±1.47 m`.
- Faceted pressure shell and inner liner per module.
- Front/rear half-flanges, ochre identity collars and rubber compression gaskets.
- Paired internal hoop ribs and eight longitudinal stringers per module.
- Segmented walkway frame/grid, raised yellow cargo rails and warm inspection strips.
- Exterior axial stiffeners and 12 splice bolts per half-flange row.

### Airlock corridor pitch lane

- Three dimensionally simplified corridor repetitions centered at `Y=-1.20 m`, `0` and `+1.20 m`.
- Exact `1.20 m` pitch: adjacent half end-frames meet at `Y=±0.60 m` and `±1.80 m`.
- Rounded-square end frames with real holes, rubber compression lips and center hoop ribs.
- Structural side walls, including a real right-wall window cutout per module.
- Repeated padded wall tiles, ochre identification band, window frame and translucent glazing.
- Segmented floor/ceiling grates, visible service pipes, warm lamp housings/lenses, grab rails and frame bolts.

### Shared dimensional reference

- The two lanes sit side by side with walking datums aligned at approximately `Z=-2.25 m`.
- Docking lane center: `X=-1.95 m`; corridor lane center: `X=+2.45 m`.
- A dark pitch ruler runs between the lanes at `X=1.16 m`, `3.72 m` long.
- Cyan ticks mark docking interfaces at `Y=±0.49 m` and `±1.47 m`.
- Red ticks mark corridor interfaces at `Y=±0.60 m` and `±1.80 m`.
- Real geometric `text3d` labels read `D 0.98` and `A 1.20` on the ruler.

## Dimensions and validation logic

- Docking module centers: `-0.98`, `0`, `+0.98 m`; total repeated length `2.94 m`.
- Corridor module centers: `-1.20`, `0`, `+1.20 m`; total repeated length `3.60 m`.
- Docking structural splice diameter: `5.40 m`; shell outer radius `2.62 m`.
- Corridor outer frame: `1.68 × 2.46 m`; inner clear opening `1.24 × 2.10 m`.
- Corridor vertical offset: `-2.35 m`, aligning its floor datum with the docking walkway datum.
- Pitch ruler: `110 mm` wide × `25 mm` thick; tick markers `190 mm` wide × `40 mm` high.
- Pitch labels: `105 mm` letter height, `9 mm` raised depth, laid flat on the ruler.

The assembly verifies three practical repetition properties directly in geometry:

1. neighboring half-flanges/end-frames meet at the expected planes without protruding past the tile boundary;
2. segmented floor/grate/cargo/light elements remain inside each pitch and therefore repeat with visible but controlled cadence;
3. walking surfaces can share a datum even though the tunnel and corridor cross-sections and pitches differ.

## Visual inspection and correction pass

The first 900 px iso/front/top renders were inspected. The tunnel and corridor cadence was already readable, but the pitch labels were too small and one label intersected a tick marker, making the dimensional key unreliable at full-scene scale.

A targeted correction pass enlarged both labels to `105 mm` letter height, thickened them slightly and moved `D 0.98` / `A 1.20` into clear spans between tick rows. The corrected iso and top renders were inspected again. The docking lane now reads as a continuous but visibly spliced cylindrical tunnel; the corridor lane reads as three repeated rounded-frame modules with clear center hoops, window/pad cadence, grates and service lighting; the central ruler shows the offset interface rhythms without label/tick collisions. At full-scene scale the text remains necessarily small because the complete envelope is almost 8 m wide, but it is legible when the ruler is inspected closer and serves as real geometry rather than a UI overlay.

## Current simplifications

- This is a validation assembly, not a merged replacement for `docking_tunnel_midsection` or `airlock_corridor_module`. It reconstructs the dimensionally important repeated pieces rather than embedding the complete production scenes.
- Sculta cannot currently instance one multi-part scene as a single prototype inside another scene, so the assembly uses shared simplified prototypes instead of importing the full multipart masters.
- Docking junction boxes, exterior cable couplers, alignment keys, detailed insulation clips and full practical-light angular distribution are omitted.
- Corridor diagonal longerons, exterior rails, full pipe color set, emergency lamp, pad fasteners and complete bolt pattern are omitted or simplified.
- No pressure-door leaf or tunnel-to-corridor transition adapter is included; the lanes are parallel validation specimens.
- The pitch ruler is validation context and should not be treated as ship architecture.
- No Unity import/tiling test has been performed yet.

## Next quality pass

1. In Unity 6000.6.0f1, instance the actual production GLBs at the same pitches and compare seam continuity, lighting cadence, collision and z-fighting against this Sculta validation assembly.
2. Add a small transition/adapter mockup if the docking tunnel and crew-airlock corridor need a direct architectural connection.
3. Test a door-plus-corridor assembly using `airlock_pressure_door` and two corridor modules.
4. Create light-out/damaged tiling variants while preserving the exact interface dimensions.

## Generated artifacts

Generated previews and GLB/log output are in ignored `build/sculta/`:

- `build/sculta/tiling_validation_assembly.glb`
- `build/sculta/tiling_validation_assembly.log`
- `build/sculta/tiling_validation_assembly_iso.png` (inspection render, disposable)
- `build/sculta/tiling_validation_assembly_front.png` (inspection render, disposable)
- `build/sculta/tiling_validation_assembly_top.png` (inspection render, disposable)

## Current asset inventory after this batch

- `airlock_corridor_module`
- `airlock_pressure_door`
- `cryo_pod`
- `data_core_rack`
- `docking_tunnel_midsection`
- `docking_tunnel_ring`
- `eva_service_platform`
- `gf731_wayfinding_kit`
- `hull_breach_fragment_kit`
- `recovery_drone`
- `tiling_validation_assembly`
- `unity_calibration_assembly`

Next highest-value independent refinement: data-core connector keying/solenoid locked pose or recovery-drone armor/hose/tread detail.
