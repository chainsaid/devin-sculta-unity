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

## Refined single-window composition

The initial view split the tunnel opening with the canopy's horizontal
mid-crossbeam, and placed the console too close to the eye. The optional
cinematic view now stages the cockpit farther ahead of the observer with
a slightly higher, less downward-directed eye. The front opening is treated
as a single window in this opaque inspection variant: only the named middle
crossbeam and the two split-pane rubber seals are excluded. Roof glazing is
also correctly excluded from the opaque pass (the roof framework remains).
The original cockpit asset and all exported parts are unmodified.

The unobstructed inner ring and rear corridor are now visible as one
continuous volume above the console; the display and control columns remain
readable. The side framing, exterior silhouette, black space where the
reference has Earth, and the lack of gloved hands remain visible differences.
This pass is about visual staging, not a claim of pixel-aligned reconstruction.

Validation of this refinement: all 50 native strict assets and all 44 tests
passed; the actual 720 × 405 / 4 spp / 2 AO trial rendered in 23.03 s.
The 1350 × 759 rerender was interrupted by the cloud connection reset; the
comparison uses the verified lower-sample native trial rather than claiming
a finished high-sample image.

## V3 — distant planet behind the window

The left exterior used to terminate in black empty space. The optional
cinematic preview now evaluates a procedural Earth-like sphere only when an
Embree primary ray misses every cockpit/tunnel triangle. Its fixed world
direction, spherical surface intersection, layered world-space terrain/cloud
noise, and blue atmospheric limb provide depth behind the foreground window.
No raster from the reference is used, and this is an artistic globe, not an
accurate geographic or orbital simulation. Other native inspection views use
the original renderer entry point unchanged. The optional view accepts
`--no-earth` to compare the same camera without the backdrop.

Actual native 720×405, 4 spp/2 AO comparison: the left viewport gains a
curved horizon and layered blue/white cloud structure. The docking tunnel and
cockpit still occlude the backdrop correctly. The right window is still
relatively empty, and the cloud texture is stylized. No master meshes changed.
A new native regression checks that single-sample HDR pixels hitting geometry
are identical, that at least 100 background pixels change, and that the result
is deterministic. The original ABI remains available for all other views.

## Exterior context composition

The optional cinematic view now places the existing native GF-731 service
wall beyond the right collar shoulder and a rotated native Ghost Ring sector
above the left window. Their scale, placement and bounded scenic fills are
local to the optional Embree preview, leaving source masters and the tunnel
inspection view intact. The wall extends the ivory armor and yellow identity
band; the left sector introduces a layered silhouette against the procedural
Earth. Neither uses an image plate. The first trial's overlapping center
hardware was moved clear of the passage; the final composition still needs
a more continuous station architecture and closer framing.

Build the existing two additional native GLBs with
`sculta eval --strict --scene --out build/sculta/gf731_hull_service_wall.glb assets/sculta/gf731_hull_service_wall.sculta`
and the analogous `ghost_ring_exterior_segment.sculta` command; the full
asset validator also generates both. The optional flags
`--wall-glb`, `--ring-glb` select alternate exports and `--no-exterior`
retains the earlier Earth-only comparison. The native comparison used
720 × 405, 4 spp / 2 AO; the noisy low-sample preview is not final quality.

## V5 — integrated exterior silhouette and closer approach composition

The cinematic-only pose moves the cockpit/camera together 0.65 m toward the
ring while lifting the target slightly. Their relative seating offset stays
the same; the mouth fills more of the window and the dashboard occupies less
vertical screen area. The right service wall is moved inward and the left
sector staged deeper and partially behind the collar's shoulder. This avoids
the prior isolated floating sector and forms a more continuous exterior
silhouette while retaining an Earth window. A closer eye-only trial obscured
the instruments; a supplemental console fill trial added little and was
discarded. No master mesh or fixed inspection camera changed.

Matched native 720 × 405, 4 spp / 2 AO comparison uses the final V5 pose and
existing V4 rendering. The ring is larger and the left arc reads as one
station silhouette, although the upper canopy still obscures some collar and
the right hull remains too segmented compared with the reference. The
instruments, no hands and low-sample noise remain significant differences.
The shot is a composition review rather than pixel-perfect reconstruction.

Validation: all 50 strict native exports passed (0 failed), and all 46
Python regression tests passed without skips. Native final pose render
completed in 4.56 s.
