# Cloud Reference-02 asset review — recessed docking-tunnel maintenance bay

Date: 2026-12-24. Modeling-only checkpoint, independent of the PC
Reference-01 Ghost Fleet ring work and of the shared continuation tracker.

## Why this module

Reference 02 contains a long circular docking corridor whose successive rings
have uneven lighting, interrupted service runs and recesses. The existing plain
0.98 m midsection and sparse dressing tiles are useful but cannot produce
a recessed pocket without an actual shell opening. This independent master
replaces **two** plain tiles with one asymmetric bay. It is not a new game
level, functional pressure system, or finished cinematic material treatment.

- Authoritative source: `assets/sculta/docking_tunnel_side_bay.sculta`.
- 1.96 m axial length, Y in ±0.98 m; full 2.70 m outer splice radius and
  2.38 m inner splice radius at each interface. The previous 0.98 m pitch,
  24-facet cylinder, floor Z=-2.25 and guide-rail X=±0.325, top Z=-2.070
  are retained. Place at the midpoint of two adjacent tile centers. Omit
  the old two modules and their decorative overlays, rather than embedding
  the new bay in an intact shell. No existing asset was altered.
- Both the 0.14 m outer shell and the separate 0.08 m liner are actually
  cut in +X by a 1.18 m axial by 1.36 m high window. The recessed open
  bezel narrows the visual opening to 1.05 x 1.24 m. The pocket extends
  to X=3.25 m at the inside of its back plate, with solid return walls,
  floor and ceiling, not an infinitely thin façade.
- The separately named shelf grate, fitted cabinet with pivoted cover,
  louvres/fasteners, terminal blocks, accumulator pedestal and bands,
  and mounted cables/pipework provide depth and material breaks.
  The yellow return edge, incomplete practical-light cadence and
  asymmetric opposite-side service lines break the circular repetition.
  Exterior removable plates and fasteners identify the projection
  from outside the tunnel. All visible components are literal geometry.

The design serves a background/secondary scenery role and is deliberately
simpler than the reference's dense aged industrial construction. The cable
is a static hard-surface approximation, not simulated flexible cloth or
hose; Sculta colors are preview material identifiers. Unity PBR aging,
lighting, glass and assembled same-angle review are pending on the PC.
The physical dimensions are art-directed interface constraints, not
measurements extracted from the reference image.

## Verification

Native Sculta 0.4.7:

```bash
tools/validate_sculta_assets.sh
python3 -m unittest discover -s tests -v
python3 tools/inspect_sculta_glb.py build/sculta/docking_tunnel_side_bay.glb
```

All **35** Sculta masters passed the strict validation script (exit 0);
all 10 Python tests passed. The two new native tests export fresh GLB geometry
and check the precise interface planes, splice-ring radius, guide-rail height,
actual boolean cut boundary vertices, rear-pocket depth and independent
service parts.

The final native evaluation reports **44 parts, 98 instances**, all named
parts strict `WT=ok NM=0 B=0`. GLB has 168 nodes, 142 mesh nodes/primitives,
58 meshes and 26 material slots with no duplicate names. World bounds in
glTF X/Y/Z: **6.119 x 5.400 x 1.960 m**.

The 174 `PART_INTERSECTION` critique warnings are visually reviewed rigid-part
seating: splice fasteners and gasket/flange seating, shell/liner, aperture
frame and pocket return panels, rail/base/hoop connections, lamp housings
and their seated lenses/supports, shelf slats and rim, cabinet/cover/mount,
cable endpoints seated into terminals, accumulator bands/pedestal/brace
and exterior cladding fasteners. They are intentional visual assembly
overlaps, not assertions of welded pressure or manufacturing integrity.
The single `THIN_WALL` warning is for the original-style 45 mm axial
compression-gasket detail (wall proxy .0042 m); it passes strict and
matches the regular tunnel's gasket convention. First-pass grazing
clearance between a copper terminal and the shell was corrected by
moving the terminal 24 mm outward. Two unrelated visual overlaps
(data plate/louvre and cable mount/lamp) were also removed. No other
warning class remains.

## Reproducible preview

```bash
mkdir -p build/previews
sculta eval --strict --critique --scene \
  --out build/previews/docking_tunnel_side_bay.glb \
  --render build/previews/docking_tunnel_side_bay.png --size 1000 \
  assets/sculta/docking_tunnel_side_bay.sculta
cat > build/previews/side-bay-camera.json <<'JSON'
{"eye":[0.15,-0.76,0.26],"target":[2.8,0,0.12],"up":[0,0,1],"width":1400,"height":900,"fov_y_degrees":38}
JSON
sculta render --strict --scene --camera build/previews/side-bay-camera.json \
  --out build/previews/docking_tunnel_side_bay_inside.png \
  assets/sculta/docking_tunnel_side_bay.sculta
```

Final native four-view and interior-camera previews inspected. The opening
and recessed service components read distinctly in the interior view;
the silhouette and exact two-tile width are evident in the orthographic
and external isometric views. The interior preview was compared to the
reference's receding tunnel service construction; it is a geometry-only
inspection, not a matched seated-camera render.

No Unity code, reference images, generated GLBs, PNGs or logs were committed.
No remote push performed. PC-side integration may install this tile in a
single irregular location within a circular tunnel run; verify adjacent
normal tiles and the final scene lighting there.
