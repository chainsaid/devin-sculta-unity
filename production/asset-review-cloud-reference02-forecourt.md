# Reference-02 — connected forecourt deck

The approach platform appeared to float behind the circular mouth. The native
Sculta assembly now extends the existing transfer threshold towards the viewer
with tapered bedding, twelve independently divided plates, two lateral rails
and twelve structural seats. The earlier over-wide trial obscured too much of
the lower ring; the accepted version narrows the platform while retaining a
continuous depth cue. No changes to interior modules, cameras or lights.

Reproduce:

```sh
python tools/build_reference02_tunnel.py --no-previews
python tools/lookdev/render_reference02.py --out build/reference02_tunnel/lookdev-forecourt-final --views mouth --width 1350 --samples 16 --ao 5
python tools/lookdev/compare_reference02_forecourt.py --before build/reference02_tunnel/lookdev-header-final --after build/reference02_tunnel/lookdev-forecourt-final
```

The reference uses a different camera, with a foreground cockpit framing element,
and still differs in detail and surface aging. This deck is an artistic
construction interpretation rather than an exact reconstruction of that element.
No projected reference raster or Unity/Blender substitution.

Actual native mouth 1350 × 928, 16 samples / 5 AO inspected. The deck now connects the near edge to the corridor, but occupies more foreground than the original crop; camera and cockpit framing still differ. Strict native masters 38/38 and full regression 40/40 passed, no skips. Assembly 191900 triangles / 245798 vertices / 261 materials / 180 fixture lights.
