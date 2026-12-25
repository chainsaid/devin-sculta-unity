# Reference-02 — continuous exterior bulkhead cheeks

The previous exterior collar mount was still isolated against black,
with short radial protrusions and no surrounding structural walls. This
pass builds continuous asymmetric outer cheeks using native Sculta:
two full-height backing plates, raked dark boundary beams and distinct
steel trim, recessed-side access covers and divider seams, and a left
copper conduit routed across panels. Connections remain outside the
existing ochre aperture. Prior interior geometry, material definitions,
camera and light recipe are unchanged.

The same-camera native mouth view shows the layered frame at both
edges instead of a floating circular mount. The difference in camera
from the reference remains: our image is a wider view and the
reference's surrounding plates and detail more complete. The right
cheek remains quite dark and some outer gaps remain; these are not
claimed as final cinematic acceptance.

## Reproduction

```bash
python tools/build_reference02_tunnel.py --no-previews
python tools/lookdev/render_reference02.py --out build/reference02_tunnel/lookdev-bulkhead-final --views mouth --width 1350 --samples 16 --ao 5
python tools/lookdev/compare_reference02_bulkhead.py --before build/reference02_tunnel/lookdev-context-final --after build/reference02_tunnel/lookdev-bulkhead-final
```

38/38 native masters strict and 37/37 full regression passed;
strict merged assembly passed, including bulkhead clearance and continuity.
Assembly: 189,892 triangles / 242,294 vertices / 259 materials / 178 lights.
No Unity/Blender execution, public push, or projected reference raster.
