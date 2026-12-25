# Cloud Reference-02 asset review — deeper downstream service chamber

Date: 2026-12-25. Static environment scenery alternate.

## Visual intent and placement

The far end of Reference 02 contains illuminated geometry past the rectangular
docking gate. The older downstream bay narrows into a solid hatch at Y=3.2 m.
This independently authored replacement creates a genuine nested interior
behind the gate, increasing the depth and introducing asymmetric larger
machinery shapes that read even at distant camera angles. It is not a claim
about construction dimensions inferred from the reference.

Authoritative source: `assets/sculta/docking_gate_deep_service_chamber.sculta`.
Keep the existing gate unchanged and place this alternate at its origin,
replacing (not combining with) `docking_gate_downstream_bay.sculta`.

- The narrow entry starts at Y=0.84 m, exactly the gate throat rear plane.
  It transitions to a 2.94 m-wide chamber from Y=2.28 to 5.46 m.
- Segmented cladding, rib frames, corner braces and independent fasteners
  create a structural hierarchy. The six gold guide-rail sections leave
  deliberate gaps; the rail tops use the earlier bay's Z=-0.925 m datum.
- Left: two recessed louvred ventilation cabinets, removable panel.
  Right: lower equipment with recessed vent panel, control interface,
  contrasting blue duct, copper pipe and banded cylinder. These are
  art-directed visual masses, not functional engineering mechanisms.
- Offset 1.06 × 1.90 m opening is cut through the rear bulkhead; its
  1.05 m-plus recess has matching side walls, floor, ceiling and segmented
  rear cladding. It provides a second depth reveal instead of a flat
  glowing rectangle.
- Cool entry and warm downstream fixture lenses are separate emissive
  geometry. One unlit housing interrupts repetition; the rear opening
  has two warm edge strips. Material names, roughness and metallic values
  distinguish painted panels, rubber, bare steel and light lenses.

The approach/interior native previews were inspected; the room has clear
structural parallax and asymmetric visual anchors. Native Sculta preview
lighting is inspection-grade, not physically lit PBR. An additional VTK
GLB lighting-only rendering attempt was blocked by the absent X server;
no alternate mesh tool/model conversion was used. Final grime, decals,
shadows, volumetrics and same-angle scene lighting remain downstream.

## Verification

- Native strict Sculta: 30 named parts + 181 instances, all named geometry
  WT=ok, NM=0, B=0. GLB: 228 nodes, 211 mesh nodes/primitives, 60 meshes,
  22 materials, zero duplicate materials; 3.015 × 2.455 × 5.910 m bounds.
- Full `tools/validate_sculta_assets.sh`: all 37 masters pass.
- `python -m unittest discover -s tests -v`: 16 tests pass.
  Three added regression checks verify the host gate mating plane and
  dimensions, actual offset bulkhead cut and recessed depth, independent
  machinery, segmented rail and light counts.
- Final native critique: 360 PART_INTERSECTION warnings and no other
  warning categories. They include assembled floor/brace/liner contacts,
  cabinet framing and fitted handles, strip/fastener intersections,
  and service attachment overlaps. Individual collisions have not been
  accepted for interactive use; static inspection only.

Ignored output: `build/sculta/docking_gate_deep_service_chamber.glb` and
the native views `build/previews/docking_gate_deep_service_chamber.png`,
`build/previews/docking_gate_deep_service_chamber_approach.png`,
`build/previews/docking_gate_deep_service_chamber_interior.png`.
