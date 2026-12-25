# Reference-02 — surrounding mouth mount

The mouth previously floated alone in the exterior view. The reference
shows a larger fabricated gray/ivory mounting surround outside the ochre
armor. This pass adds a recessed annular mounting back, inner metal seat,
12 divided gray/ivory outer panels, 24 ribs, outer rail and eight spaced
buttresses. The unequal left recessed louvred pocket and right housing
and line provide asymmetric service detail. All native geometry lies
outside the existing armor, and the native masters, aperture, previous
lighting and camera recipe remain unchanged.

The mouth's same-camera ray-traced preview now shows another readable
structural layer outside the yellow armor rather than a bare isolated
collar. The source still has much more complex continuous exterior
architecture; dark protruding buttresses do not yet reproduce the
reference's framing. A second experimental set of side columns was not
retained because its final rendering was interrupted by the cloud
disconnect. No camera or light changes compensate for the exterior.

## Reproduction

```bash
python tools/build_reference02_tunnel.py --no-previews
python tools/lookdev/render_reference02.py --out build/reference02_tunnel/lookdev-context-final --views mouth approach --width 1350 --samples 16 --ao 5
python tools/lookdev/compare_reference02_context.py --before build/reference02_tunnel/lookdev-strips-final --after build/reference02_tunnel/lookdev-context-final
```

38/38 native masters and the strict merged assembly pass; the full
36-test suite passes, including exterior aperture clearance checked
on exported mesh vertices. Assembly: 188,952 triangles, 240,734 vertices,
259 material rows and 178 lights. The exterior extends beyond the mouth
camera's top and bottom; reference and preview cameras differ. No
Unity/Blender, public push or projected reference raster.
