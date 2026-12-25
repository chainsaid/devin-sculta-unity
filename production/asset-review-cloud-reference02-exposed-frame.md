# Cloud Reference-02 — exposed frame and entrance silhouette pass

Date: 2026-12-25. Native Sculta geometry/assembly quality pass, following
the lighting review in `9122069`.

## Direct reference comparison

The original `references/02-Docking-Approach.png` was examined at full
tunnel-crop and left-side detail scale. Two largest structural differences
from the previous fixed-camera render were:

1. The reference inner pressure tube is a dark, open skeleton, with
   inset rectangular skin remnants, exposed axial webs and luminous
   circumferential strips. Our previous plain modules read as broad
   continuous pale rings with a few pipes and short lights.
2. The entrance has thick segmented ochre armor and asymmetric service
   cables draped across multiple ribs, with a peeled panel visible
   to the right. Previously the interior scene lacked the existing
   entrance armor collar and long asymmetric left-hand cable.

## Native geometry solution

New editable master: `assets/sculta/docking_tunnel_lattice_midsection.sculta`.

- The external 0.98 m-pitch interface, 2.70 m splice radius and lower guide
  datum remain unchanged. The intact pressure backing now has a dark
  interior bore and independent cosmetic liner sheets; dark recesses are
  genuine geometry, not a texture.
- Twenty-four longitudinal structural webs, paired deep circumferential
  hoops, middle rib, ten reinforced web caps and selective gussets,
  nine crossed stays, twenty-seven individual curved skin patches and
  recessed grille bars create a skeletal panel hierarchy. Panels occupy
  different angular sectors in each axial row so there are actual gaps.
- Nine spaced tangential arc-light housings and eight emissive lenses
  replace the former radial-looking light rhythm; one housing is unlit.
  The curved strips are native solid sheets with real width/thickness.
- Only three earlier plain positions (01, 04, 07) use the alternate
  module. Their raised decks reuse the original native transfer-deck
  source, and all other original placements are retained. This keeps the
  nine-pitch tunnel and old gate/chamber join datums intact.
- Existing native mouth armor collar is placed at source Y=-0.40;
  its rear flange meets the first tunnel splice at Y=0. Two overly
  intrusive existing hanging cable shapes are excluded from this assembly
  only (their original master remains unchanged).
- New `assets/assembly/reference02_service_harness.sculta` adds asymmetric
  long drapes along the left wall and right lower loop. The five tapered
  scale-separated cable trajectories use native NURBS paths, with nine
  discrete mount/tie blocks. They do not obstruct the center deck.

The assembly has a new entrance-context camera, while the primary
approach camera is unchanged. Real ray-traced comparison preserves the
prior approach lighting settings and exposure; only the newly added
actual fixture lights follow the changed geometry. The context camera
has two additional exterior fill lights, explicitly separate from the
fixed comparison. No prior Sculta master, original image, Unity project,
or Blender geometry was altered.

## Reproduce and inspect

```bash
python tools/build_reference02_tunnel.py
OMP_NUM_THREADS=6 python tools/lookdev/render_reference02.py \
    --views approach mouth peeled --width 1350 --samples 24 --ao 5 \
    --out build/reference02_tunnel/lookdev-lattice
python tools/lookdev/compare_reference02.py \
    --before <preserved 9122069 approach_lit.png> \
    --after build/reference02_tunnel/lookdev-lattice/approach_lit.png \
    --mouth build/reference02_tunnel/lookdev-lattice/mouth_lit.png
```

The comparison utility writes full and detailed labeled comparisons.
The old and new approach have exactly the same camera and resolution;
the reference image is an explicitly different-camera crop. The entrance
context comparison crops the additional new exterior view to reveal
similar framing, and does not claim matching projection.

All three 1350 px, 24-spp light-validated renders and the before/after
detail were visually inspected. The primary improvement is visible at
the near left/right tube wall: exposed dark square cavities, open frame
depth, arc practicals and a thinner gently curved hanging cable. The
mouth context adds the broad segmented ochre entrance, an element missing
from the earlier isolated interior render. The model does not yet
replicate the reference's much finer corroded cage texture, almost continuous
ochre paint band, larger broad solid-plate walking deck, torn-panel shape,
complex rear machinery, exterior fuselage, pilot cockpit or atmospheric
light. This is a targeted geometric advance, not pixel-level convergence.

## Validation

- New native lattice asset: strict 7 named parts + 168 instances,
  175 mesh nodes, no topology failures. Critique: 325 PART_INTERSECTION
  warnings (overlaps from frame webs, bolted joins, fixtures, grilles,
  gussets and cladding seats), and two THIN_WALL warnings for gasket and
  middle hoop. Individual collision/contact acceptance remains pending.
- Full original/updated native masters: 38/38 strict pass. All 23 tests
  pass, including new lattice interface/panel/grid/emitter tests.
- Current assembled native strict: 260 named parts + 1,945 instances;
  every reported named mesh WT=ok, NM=0, B=0. GLB: 2,493 nodes,
  2,205 mesh nodes, 564 meshes, 2,271 primitives, 236 materials, no
  duplicate materials; bounds 6.657 × 6.414 × 16.722 m (including entrance
  collar). The test compares name, vertex count and translated bounds
  of all 2,176 included source mesh nodes against fresh master exports;
  29 remaining nodes are the named bridge and harness adapters. Both
  excluded collar cable nodes are confirmed absent.
- CPU lookdev loads 115,624 native triangles, 164,955 vertices, 236
  materials and 141 base fixture/fill lights. The updated fixed approach,
  entrance context and peeled closeup took 32.23, 13.17 and 32.92 seconds
  respectively at 1350 px width, 24 spp and five AO rays/hit.
- Geometry and lighting verification covers static scenic inspection
  only; no full game, rig, collision or final PBR acceptance is claimed.
