# Material readiness audit 001 — exported GLB baseline

Date: 2026-12-24. Native Sculta CLI: 0.4.7.

## Repeatable inventory

Run from the repository root after the strict asset export:

```bash
tools/validate_sculta_assets.sh
python3 tools/audit_sculta_materials.py build/sculta --output build/sculta/material-audit.json
python3 -m unittest discover -s tests -v
```

The audit is read-only with respect to geometry and materials. It records
exported meshes and primitives, UV0 and tangent availability, core glTF
material texture bindings and their required UV channels (including
`KHR_texture_transform.texCoord` overrides). Each material slot is identified
by asset and index, not display name; same-name disagreements in normalized
core PBR factors are listed for review. The report covers exported metadata,
not UV island quality, texture content, material semantic truth, mesh-instance
draw cost, Unity import success or visual quality. Texture indices are local to
each GLB and must not be used as cross-asset texture identifiers. Extension
material texture types other than core glTF are not audited. Generated JSON
remains under ignored `build/`.

## Measured results

All 33 production masters passed the native strict export script (exit 0).
The audit read those actual GLB files, not declarations in source scripts.

| Measure | Result |
|---|---:|
| GLB assets | 33 |
| Unique mesh definitions across files | 1,734 |
| Mesh primitives | 1,805 |
| Primitives with `TEXCOORD_0` | 0 |
| Primitives with tangents | 0 |
| Primitives without a material | 0 |
| Material slots defined across files | 1,082 |
| Distinct nonempty material names | 950 |
| Textured material slots / texture definitions / image definitions | 0 / 0 / 0 |
| Same-name groups with differing core PBR factors | 12 |

The same-name conflicts include `hinge_steel`, `pipe_steel`,
`service_connector_dark` and `wrist_pressure_ring_blue`. A name-only
material replacement would conflate different authored values.

A zero count of missing required UVs does **not** mean the assets are ready
for image textures; it means no current material declares a core texture
requiring a UV channel.

## Native UV capability probe

`tests/fixtures/uv_probe.sculta` contains two otherwise similar boxes. The second
calls `unwrap(angle=45, margin=0.01)` after material assignment.

```bash
mkdir -p build/probes
sculta eval --strict --scene --out build/probes/uv-probe.glb tests/fixtures/uv_probe.sculta
python3 tools/audit_sculta_materials.py build/probes/uv-probe.glb
```

On Sculta 0.4.7 both parts were watertight with NM=0. The unwrapped box had
six UV charts, 83.3% atlas utilization, stretch 1.000 and zero inverted UV triangles
reported by Sculta; its GLB primitive contains `TEXCOORD_0` and `TANGENT`.
The unchanged box only contains positions and normals. The native toolchain
therefore supports authored UVs; current production exports simply do not
exercise that capability. This small probe is not acceptance of UV quality
on more complex production geometry.

## Next material/lookdev checkpoint

1. Use the inventory to map explicit per-asset material slots to a small,
   reusable semantic profile library: painted metal, bare metal, anodized
   metal, polymer/rubber, fabric, glass, foil, insulation, and emissive
   indicators. Keep unclassified slots visible instead of silently assigning
   the closest name. Preserve intentional source color and PBR differences.
2. Pick a pilot asset with both flat and curved surfaces, e.g. the GF-731 hull
   and adjacent fittings. Apply authored UVs selectively to hero trim/decal
   parts that need controlled placement; consider world-space/triplanar
   sampling for repeated grime on broad surfaces. Avoid blanket unwrapping
   every production asset without proving charts, tangents, render seams and
   import fidelity.
3. Place the Unity profile applicator and reusable shader/material logic
   outside `ReferenceTwoSameAngleShot.cs`. Test material-slot mapping, source
   material non-mutation, UV preservation, repeated modules, and actual
   render comparisons against the existing same-angle baseline before
   replacing the validation-only color treatment.
4. Expand to other assets only once the pilot's visual and import tests pass.

This checkpoint adds audit/test capability only; no Unity preview, geometry
or materials have been changed, and it does not claim a new render or
visual-quality improvement.
