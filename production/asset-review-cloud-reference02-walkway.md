# Cloud Reference 02 — layered service walkway

Baseline: `875ce32`. The original's lower walkway is a worn service
surface with dense, readable edge infrastructure, intermittent work
lights, and open recesses. The previous version's uninterrupted large
flat plates and visually heavy yellow raised lines weakened that layer.

## Changes

- Retain the original 18-pitch lateral plates and walking surface datum.
  Native boolean recesses give the main and dark replacement plates
  different shallow inset layouts; the plain repair plate variant and
  existing central seam, bolt pattern, threshold and gate transition
  survive. The visual guide stripes are narrower and muted to dark
  ochre, including the transition, rather than dominant bright yellow.
- Add two actual outboard service galleries, attached to the existing
  floor borders and kept outside the central walkway. The 36 thin cap
  sections, 36 transverse seats, 36 outer rail sections, 18 alternating
  cover plates and 54 exposed short ribs span the repeated service edge
  as an organized, partly open structure rather than a second floor.
  Eight low warm-white beacons sit in the slots on real cover or rib
  geometry, with separate housings and emissive lenses. Other room
  fixtures remain intact. This is stylized static scenery, not a
  structural, electrical or traversability design.
- The existing Embree steel wear profile now includes clustered
  longitudinal burnishing, localized scraped metal and finer dark
  deposits. These are deterministic procedural preview material
  effects, not reference raster projection; no original imagery enters
  the rendered scene. The initial scrape trial was reduced to avoid
  uniformly bright repeated marks in the finished pass.
- Regression tests inspect real exported GLB recessed vertices,
  contact of side gallery layers, actual beacon contact and central
  clearance. Master assets, camera and environmental profiles are
  unchanged.

## Visual verification

Native Sculta export and Embree rendering with actual three-dimensional
mesh geometry. Same-camera and exposure approach and mouth comparisons
with the prior scene, plus a lower detail comparison. The original is
at a different camera and has more irregular debris, smaller details,
and more worn texture; this is a visual quality pass, not a claim of
pixel-level or final cinematic match.

- `build/reference02_tunnel/lookdev-walkway-final/approach_walkway_comparison.jpg`
- `build/reference02_tunnel/lookdev-walkway-final/mouth_walkway_comparison.jpg`
- `build/reference02_tunnel/lookdev-walkway-final/walkway_lower_detail_comparison.jpg`

```bash
python tools/build_reference02_tunnel.py --no-previews
python tools/lookdev/render_reference02.py \
  --out build/reference02_tunnel/lookdev-walkway-final \
  --views approach mouth --width 1350 --samples 24 --ao 5
python tools/lookdev/compare_reference02_walkway.py \
  --before build/reference02_tunnel/lookdev-cage-final \
  --after build/reference02_tunnel/lookdev-walkway-final
```

## Validation

- Strict Sculta master assets: 38/38 passed. Composed assembly strict:
  361 declared parts, 2,406 mesh instances; 1,806 retained master
  meshes and 961 assembly-local adaptations. Native GLB: 180,560
  triangles, 231,480 vertices, 254 materials and 157 base lights.
- All 32 regression tests passed without skip, including new native
  geometry contact/recess tests and existing camera-independent
  assembly/light/geometry checks.
- Actual 1350x928, 24 samples/5 AO rays: approach 47.29s and mouth
  19.01s after cloud reconnect. Reviewed both renders and lower
  comparison. The additional low lights and exposed floor edges
  read clearly; weathered metal now has more variation but still
  shows stylized repetitive scuff highlights. Further irregular
  damage and surrounding scene detail remain to be improved.
- No Blender, Unity, published remote changes, or collision/gameplay
  acceptance.
