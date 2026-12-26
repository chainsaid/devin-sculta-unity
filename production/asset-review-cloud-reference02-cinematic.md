# Reference 02 — optional combined cinematic composition

The existing tunnel-only mouth camera stays an unchanged spatial inspection
baseline. It fills the image with the docking ring and has no seated cockpit,
whereas the reference devotes approximately its lower two-fifths to the
cockpit and shows the ring through the window. This pass connects those
previously separate native Sculta assets in an optional Embree inspection
composition instead of adding more small details to the mouth.

Build and render from repository root (Sculta 0.4.7 and Embree 4):
```sh
python tools/build_reference02_tunnel.py --no-previews
mkdir -p build/sculta
sculta eval --strict --scene --out build/sculta/cockpit_console_canopy.glb assets/sculta/cockpit_console_canopy.sculta
python tools/lookdev/render_reference02.py --views docking_cinematic --width 1350 --samples 16 --ao 5 --out build/reference02_tunnel/lookdev-cinematic
```

The optional view combines the exported meshes at render time; the cockpit is
turned 180 degrees about source Z and placed relative to the camera; normals,
material indices and fixture positions are transformed consistently. Glazing
and the raised HUD are omitted only in this opaque inspection composition;
the underlying cockpit master and GLB retain both. Panel display is retained.
The view is intentionally not part of the tunnel-only Sculta preview list.

The result establishes the dashboard/window/tunnel depth hierarchy and retains
the existing authored tunnel and console. It is not a camera-matched pixel
comparison or a complete Unity scene. The horizontal canopy bar, brighter
console, unoccupied controls, dark exterior gap and missing Earth backdrop
remain distinct from the reference. Next composition work should address the
canopy framing and cockpit pose, rather than increasing doorway fastener count.

Validation: 50/50 native strict assets; all 44 regression tests passed,
including a new test proving that the original complete geometry, material
and light arrays remain byte-identical prefixes of the optional composition.
The final Embree view rendered at 1350 × 759, 16 spp / 5 AO, in 107.32 s.
The comparison is compositional rather than same-camera and no source image
is projected into the model.
