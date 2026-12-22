# Asset review 005 — docking tunnel midsection

Date: 2026-12-22
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/docking_tunnel_midsection.glb`

## Validation result

`docking_tunnel_midsection` passes strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. The GLB was parsed as a glTF binary file to confirm hierarchy, mesh reuse, material slots and unique material names.

| Asset | Parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | GLB primitives | Materials | Source-space overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| `docking_tunnel_midsection` | 20 | 154 | 184 | 174 | 37 | 174 | 28 | 5.45 × 0.98 × 5.44 (X width × Y tunnel-axis × Z height) | 210 |

No duplicate glTF material names are present. The inspector reports glTF-axis size as `5.454 × 5.440 × 0.980 m`; the tunnel-axis length is exactly `0.980 m`, matching the required repeatable pitch.

## Interpreting the lint warnings

208 of the 210 lint items are `PART_INTERSECTION`; the remaining two are `THIN_WALL` heuristics on the front/rear compression gaskets. There are no watertightness failures, non-manifold edges, floating-shell warnings, extreme-aspect warnings or grazing micro-gap warnings.

The high intersection count is expected for a bolted modular ring made from many separate manufactured pieces:

- 16 front and 16 rear splice bolts seat into the half-flanges;
- alignment keys, cable couplers and flange hardware mount into the splice frames;
- internal hoop ribs cross longitudinal stringers and service conduits;
- light lenses seat inside solid housing blocks;
- grab-rail standoffs penetrate the liner and rail tubes as welded joints;
- exterior stiffeners, panel seams, cable runs, collars and the junction box overlap the shell as mounted construction;
- compression gaskets press into the splice frames.

The gasket thin-wall warnings are intentional rather than accidental geometry: the parts are compliant rubber annuli, much thinner than the metal pressure frames even though their modeled radial/axial sections are physically readable. They should be kept as separate material slots for Unity compression/wear shading.

These intersections are suitable for a real-time modular assembly but still require close-up Unity import review for visible unintended intersections or z-fighting. Fixed weldments can be boolean-unioned later if a simplified export is needed; splice bolts, junction-box cover, guide hardware and other serviceable pieces should remain separate.

## `docking_tunnel_midsection`

Included:

- 24-sided faceted pressure shell and separate worn inner liner.
- Exact `0.98 m` tiling pitch with no geometry protruding beyond the `Y=±0.49 m` interface planes.
- Low-profile front/rear half-flanges; two adjacent modules combine into a full splice.
- Ochre GF-731 identification collars and rubber compression gaskets at both ends.
- Two internal hoop ribs positioned to leave a clear central lighting/service bay.
- 12 instanced longitudinal stringers and 8 instanced internal service conduits.
- Open cargo/crew guide-track grating split into frame/grid nodes, raised yellow guide rails and segment-end crossbars.
- 16 segmented practical-light housings and separate cold emissive lenses, arranged as short axial pairs inside the central bay rather than continuous tubes crossing ribs.
- Warm low-level inspection strips beside the guide track.
- 20 hard insulation attachment clips for future Unity-side foil/cloth strips.
- Two segmented yellow crew grab rails with four independent welded standoffs.
- 12 offset exterior panel-break strips and 8 broader raised axial stiffeners.
- Four shortened external cable runs with eight end couplers, all stopping inside the tile pitch.
- Compact exterior junction box with separate pivoted cover, amber status lens and two cable glands.
- 16 front and 16 rear splice bolts, 8 alignment keys and a blank module data plate for later Unity decals.

## Dimensions and tiling standard

- Module pitch: exactly `0.98 m` along Y; front/rear interface planes at `Y=-0.49 m` and `Y=+0.49 m`.
- Outer envelope: approximately `5.45 m × 5.44 m` across the tunnel cross-section including exterior stiffeners/junction box; structural splice-frame diameter is `5.40 m`.
- Pressure shell: `2.62 m` outer radius, `2.48 m` inner radius, `0.76 m` long.
- Inner liner: `2.46 m` outer radius, `2.38 m` inner radius, `0.80 m` long.
- Half-flanges: `0.11 m` axial length each, inset from the interface plane so neighboring modules form a `0.22 m` combined splice.
- Internal guide track: approximately `0.90 m` long per module, stopping just inside the interface to avoid z-fighting when tiled.
- Practical lights are short service-bay segments, not continuous strip geometry across structural ribs.

## Visual inspection and correction pass

The first generated preview was inspected before acceptance. It already read as a ring, but the exterior was too smooth, the practical-light segments were arranged across hoop ribs and produced grazing micro-gaps, and external seams/cables ran into the splice frames without a convincing termination. A targeted correction pass then:

1. changed the internal structure to two hoop ribs with a clear central lighting bay;
2. shortened and repositioned the practical-light housings/lenses so they sit between ribs without grazing;
3. shortened external cable runs and moved their couplers inside the module boundary;
4. offset exterior panel seams away from the junction box and added broader raised axial stiffeners;
5. thickened the identity collars/gaskets and added independent standoffs to the otherwise floating crew grab rails.

The final 4-view preview and a 900 px iso render were inspected. The exterior now reads as panelled industrial construction rather than a smooth torus; the ochre splice bands, stiffeners, seams, cable couplers and junction box are visible. Inside, the guide track, cargo rails, inspection strips, hoop ribs, stringers, service conduits, grab rails and segmented cold lights are readable despite the necessarily small 512 px quad preview.

## Current simplifications

- No torn foil/cloth insulation strips; the hard attachment clips are present, but organic damage remains Unity-side work.
- No GF-731 stencil geometry or final label text on the blank module plate.
- Materials are identification/preview materials only; oxidation, chipped paint, dust and edge wear belong in Unity.
- The junction-box cover is closed; no open maintenance pose or internal wiring yet.
- The module is intentionally uniform for tiling. Hero variation should come from alternating damaged/lit variants, not from breaking the base connection standard.
- No Unity tiling test has been performed yet; axis conversion, lighting readability and repeated-detail variety remain validation tasks.

## Next quality pass

1. Build a two- or three-module tiling test assembly in Sculta or Unity and check seam continuity, bolt doubling, lighting cadence and guide-track alignment.
2. Add optional damaged/light-out variant controls while preserving the same interface dimensions.
3. Add interior access panels, cable clamps and more varied practical-light states.
4. Attach sample hard insulation strips/foil anchors in a separate non-tiling hero module.
5. Review all deliberate intersections in Unity close-up before deciding which fixed weldments should be boolean-unioned.

## Generated artifacts

Generated previews and GLB/log output are in ignored `build/sculta/`:

- `build/sculta/docking_tunnel_midsection.glb`
- `build/sculta/docking_tunnel_midsection.png`
- `build/sculta/docking_tunnel_midsection.log`
- `build/sculta/docking_tunnel_midsection_iso.png` (additional inspection render, disposable)

## Current asset inventory after this batch

- `airlock_pressure_door`
- `cryo_pod`
- `data_core_rack`
- `docking_tunnel_midsection`
- `docking_tunnel_ring`
- `eva_service_platform`
- `hull_breach_fragment_kit`
- `recovery_drone`
- `unity_calibration_assembly`

Next highest-value independent asset: airlock corridor continuation module.
