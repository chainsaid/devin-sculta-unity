# Asset review 032 — GF-731 curved hull shoulder

Date: 2026-12-24. Modeling-only Sculta checkpoint.

## Scope and rationale

Reference 02 shows a large nearby ship hull, wrapping beyond the visible
GF-731 service panel. The previous production wall is a useful, validated
flat physical section but ends abruptly. This checkpoint adds
`assets/sculta/gf731_hull_shoulder_module.sculta` as an adjacent module,
without modifying the existing service-wall geometry, its recess, pivots,
fleet text, or any Unity preview/validation code.

The shoulder is made from **closed curved annular-sector solids** using
native Sculta-Pipe. A 20-degree, 8.0 m centerline radius arc starts tangent
to the existing flat wall. Its backing has 0.16 m radial thickness and
4.40 m height. The old wall's right end-rib outer face is X=3.68 m, so
translate the new master by X=+3.68 m in the original wall's source
coordinate frame. The master itself starts at X=0, with visible face
toward -Y. At the far end the arc turns away 20 degrees. This is an
art-directed geometry choice, not a radius measured from the reference.

The curved cladding has separate staggered panels, recessed physical seams, a
yellow band at Z=-0.06..0.62 m, upper/lower pressure-rail context,
and an open-bezel service grille with a continuous backing and six separately
instanced louvres. The grille is a cladding recess, **not a penetration of the
pressure backing**. There are separate radial-coordinate fasteners for the
armor, band, and grille. The old and new identity bands align in height;
a structural module seam remains visible. No second GF-731 text is added.

## Validation

Native Sculta 0.4.7; official Linux release archive verified against its
published SHA-256.

```bash
tools/validate_sculta_assets.sh
python3 -m unittest discover -s tests -v
python3 tools/inspect_sculta_glb.py build/sculta/gf731_hull_shoulder_module.glb
```

All 34 production masters passed the strict native validation script (exit
0), including the original service wall. All eight Python regression tests
passed. The two new native tests read actual exported GLB vertex positions:
the new backing's X=0 mating datum and Z=±2.20 m height match the prior
wall's right end rib at X=3.68 m; radii 7.92 and 8.08 m, angular span 20
degrees, band height, grille components, and radial fasteners are present.

New module strict result: 24 named parts, 40 instances; all named parts
WT=ok, NM=0, B=0. The curved backing has V=132 / F=68 and native bounds
[0.00,-0.08,-2.20]..[2.76,0.56,2.20]; the vent bezel has genus 1,
demonstrating its modeled through-opening. The complete exported glTF has
75 nodes, 64 mesh nodes, 24 mesh definitions, 64 primitives and 11 material
slots, with no duplicate material names. GLB world size is
2.784 × 4.560 × 0.751 m in glTF X/Y/Z.

The 44 critique PART_INTERSECTION warnings are reviewed intended rigid
assembly seating: 30 plate/band fastener heads embedded at their own
attachment surfaces, 4 grille fastener heads embedded in the bezel, 6
slat ends seated in their frame, one grille backing/frame overlap, and
3 rail/rib-to-shell seating intersections. No accidental spanning of
adjacent plate gaps remains; the upper/crown fasteners use their own
staggered placement lists. This is a visual rigid-part kit, not a
welded single mesh or pressure-vessel engineering claim.

## Reproducible joined preview

Create a disposable composed source under ignored `build/previews/`;
the production masters remain unchanged.

```bash
mkdir -p build/previews
python3 - <<'PYTHON'
from pathlib import Path
old = Path('assets/sculta/gf731_hull_service_wall.sculta').read_text()
new = Path('assets/sculta/gf731_hull_shoulder_module.sculta').read_text()
new = new.replace('shoulder_mount_x = 0.0', 'shoulder_mount_x = 3.68', 1)
Path('build/previews/gf731_hull_assembly_preview.sculta').write_text(old + '\n\n' + new)
PYTHON
sculta eval --strict --scene --out build/previews/gf731_hull_assembly_preview.glb \
  --render build/previews/gf731_hull_assembly_preview.png --size 1024 \
  build/previews/gf731_hull_assembly_preview.sculta
sculta render --strict --scene --view iso --size 1200 \
  --out build/previews/gf731_hull_assembly_iso.png \
  build/previews/gf731_hull_assembly_preview.sculta
```

The actual joined native export passed strict evaluation with 80 parts and
166 instances. Independent GLB inspection measured 10.144 × 4.560 × 1.229
m (X/Y/Z), 246 mesh nodes, 102 mesh definitions, 246 primitives, and 60
material slots without duplicate material names. The previous flat wall
remains intact. The standalone four-view and joined four-view/isometric
PNGs were inspected: the curve is apparent in the top view and the far
shoulder rotates away in the joined isometric view, extending the yellow
band and cladding without a hard flat-panel termination. The joined view
retains a legible structural seam and grille depth.

Compared with reference 02, this adds the needed surrounding hull mass
and a physical panel/vent continuation; it is not a matched cockpit-camera
render and remains a simple Sculta material-color preview. The source
retains the physically meaningful module scale and no reference pixels
are projected into the scene.

## Next handoff

The next modeling step can extend or mirror a suitably authored companion
from documented angular end datums and add a more irregular service bay.
Unity scene integration, lookdev, material/shader imports and same-angle
validation belong on the user's PC; none are claimed here.
