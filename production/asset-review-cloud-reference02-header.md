# Reference-02 — connected exterior lintel and threshold

The previously restored side cheeks left the entrance open at the top and
bottom. Native Sculta now closes the outer architectural frame with a
beveled dark upper lintel, lower threshold, narrow steel trim, eight
asymmetrically spaced fasteners and a recessed two-part amber status marker.
All new parts lie beyond the ochre rim radius; the new regression checks
the exported span and aperture clearance. Previous native masters,
inner structure, camera, material profiles and existing fixtures remain
unchanged.

Reproduce:

```sh
python tools/build_reference02_tunnel.py --no-previews
python tools/lookdev/render_reference02.py --out build/reference02_tunnel/lookdev-header-final --views mouth --width 1350 --samples 16 --ao 5
python tools/lookdev/compare_reference02_header.py --before build/reference02_tunnel/lookdev-exterior-final --after build/reference02_tunnel/lookdev-header-final
```

The render is a native lighting inspection, not final cinematic
acceptance. The original camera is tighter and the surrounding
architecture and framing still differ. No reference raster was used as
a material; no Unity/Blender or public push.

Actual native mouth 1350 × 928, 16 samples / 5 AO rendered and inspected.
The top status bar is readable and the upper/lower frame joins the
existing side architecture, with the aperture unobstructed. Lower brace
is dark and some corner gaps are still visible; no claim of final match.
Strict native masters 38/38, full regression 39/39 passed (no skips).
Merged strict assembly: 191,080 triangles / 244,214 vertices / 260 materials /
180 fixture lights.
