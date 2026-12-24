# Ghost-ring review 014 — spine mass, tapered ends, park terraces and localized damage

Date: 2026-12-24
Branch: `modeling/ghost-ring`
Validation command: `tools/validate_sculta_assets.sh`
Scope: Reference-01 ghost-ring/station exterior only. This review intentionally does not modify GF-731 hull, docking-tunnel, airlock/corridor, shared validation harness or summary files.

## Phase goal

Review 013 identified the central spine as the largest remaining scale error and the open habitat arcs as still too dark/cage-like. This phase executes that correction at assembly-proxy scale:

1. make the axial hull read as a massive manufactured superstructure rather than a pipe;
2. extend the spine into tapered end structures instead of cutting it flat;
3. turn the open arcs toward Reference-01's curved green park terraces;
4. break smooth black inner-rim surfaces with manufactured panel seams;
5. introduce localized torn-edge/cable damage without covering the whole station in uniform noise.

## Assembly-level changes

### Enlarged spine and hub mass

The central assembly spine has been rescaled as a coherent mass pass rather than by adding unrelated surface noise.

- Node pressure cores increased from radius `2.05 m` to `5.20 m`.
- Node collars increased to radius `6.05 m` and now use twelve sides instead of the earlier small octagonal collars.
- Node flange inner/outer radii increased to `5.20/6.25 m`.
- Truss-bay pressure cores increased from radius `1.70 m` to `4.20 m` and changed from dark tube material to worn ivory pressure hull.
- Main casing segments increased from radius `3.35 m` to `5.15 m` and from twelve to twenty-four sides.
- Variant casing segments increased from radius `2.92 m` to `4.75 m`.
- Casing collars, midbands, longitudinal pipes, copper services and access housings were moved outward to match the new hull radius.
- Spoke longerons, hoops and web members were thickened.
- Explicit ivory spoke-root connector beams were added at all 27 spoke roots, so the trusses now visually grow out of the enlarged axial hull rather than beginning as isolated wires.

The resulting ring/spine proportion is much closer to Reference-01 in right/top orthographic projections. The spine is now a major cylindrical superstructure rather than a pencil-thin centerline.

### Tapered spine-end extensions

The spine no longer stops immediately beyond the outermost truss bays.

Added per end:

- a 12 m conical/frustum pressure-hull taper;
- a short cylindrical tip section;
- a smaller terminal end cone;
- a dark transition collar at the truss-bay boundary;
- three graduated collar bands following the taper radius.

The assembly glTF axis length is now `207.300 m` in the long axial dimension, compared with `165.400 m` before this pass. The end silhouette is still simpler than the reference superstructure, but it is no longer a flat truncated tube.

### Curved park/vegetation terraces

The open habitat arcs now use brighter deck material separation and curved vegetation beds instead of relying only on dark shelving.

- Inner deck material brightened while retaining a structural dark base.
- Middle deck changed to a clearer green park surface.
- Outer deck changed from dark ivory to worn light ivory.
- Habitat green panels brightened.
- Three irregular curved planter/vegetation families added at inner, middle and outer deck radii.
- Planter positions use per-module angular offsets rather than one repeated centered stamp.
- The beds are curved `rim_panel` geometry conforming to the cylindrical decks, not floating rectangular blocks.

These remain assembly-scale proxy vegetation masses. Final leaves, planting density and small garden detail belong in Unity lookdev/vegetation work, but the large green curved-terrace silhouette is now represented in the geometry.

### Outer hull patchwork variation

The cylindrical outer armor patches are no longer all locked to the same module-local position.

- Light, mid-tone and dark curved maintenance plate families now have independent per-module angular offsets.
- Patch axial bands and angular widths differ by family.
- Patch edge materials were added to make the plates read as manufactured sheet metal.
- The dark patch edge material name was corrected to avoid duplicate glTF material definitions.

The outer rim still has regular pressure-hull seams, but the patch layer is noticeably less mechanical than the previous uniform placement.

### Inner-rim panel seams

Closed/base and service-bay inner rims were previously large smooth black cylindrical areas. They now have:

- three circumferential seam/conduit families per closed/bay module;
- two offset axial seam families per closed/bay module;
- slightly brightened seam materials visible from the ring-center side.

The first pass used `0.095 m` seam tubes and produced three `THIN_WALL` warnings. They were thickened to `0.135 m`; the final validation has zero `THIN_WALL`, zero `EXTREME_ASPECT` and zero `GRAZING_GAP` warnings.

### Localized torn edges and loose cables

Added localized damage at twelve open/closed transition zones across the three rings:

- two warped torn-sheet metal flap families, one biased toward the front face and one toward the rear face;
- three loose cable families using black rubber, copper and dark steel materials;
- cable paths revised after visual inspection so they read as a loose bundle rather than a radial starburst;
- placement remains concentrated near module transitions instead of uniformly covering the whole ring.

The damage is still conservative. It establishes the correct type of silhouette interruption, but Reference-01 will need larger torn sheets, more tangled cable bundles and material-level grime before it reads as truly derelict.

## Validation

Full strict batch after all edits:

- command exit status: `0`;
- strict batch `WT` failure count: `0`;
- strict batch nonzero `NM` count: `0`;
- `ghost_ring_assembly_validation`: strict `OK`, 6 direct parts + 2708 instances.

Assembly warning state:

| Warning class | Count | Assessment |
|---|---:|---|
| `PART_INTERSECTION` | 1140 | Still dominated by intentional hard-surface embedding/contact overlaps, panel seams intersecting rim sheets and dense truss crossings. Count decreased despite added geometry. |
| `CONTACT_CHECK_INCOMPLETE` | 1 | Assembly pair budget still exceeded; contact critique remains incomplete. |
| `THIN_WALL` | 0 | none |
| `EXTREME_ASPECT` | 0 | none |
| `GRAZING_GAP` | 0 | none |

Assembly GLB inspection:

| Metric | Value |
|---|---:|
| glTF nodes | 2771 |
| mesh nodes | 2714 |
| unique mesh definitions | 103 |
| primitive nodes | 2900 |
| materials | 99 |
| duplicate materials | none |
| glTF size X × Y × Z | `129.888 × 143.120 × 207.300 m` |

## Actual preview inspection

Inspected images:

- `build/sculta/ghost_ring_assembly_validation.png`
- `build/sculta/ghost_ring_assembly_review014_quad.png`
- `build/sculta/ghost_ring_assembly_detailpass_test.png`
- `build/sculta/ghost_ring_detailpass_crop.png`
- `build/sculta/reference01_habitat_crop.png`
- `references/01-Ghost-Fleet.png`

Visual verdict:

- The spine/ring thickness ratio is substantially improved in right and top orthographic views.
- The long tapered spine silhouette is directionally correct, although the terminal cones still read too smooth and simple.
- Open arcs now clearly show green terraces in both iso and front projections.
- The vegetation beds follow the ring curvature better than the previous blocky patches, but they remain flat green ribbons rather than layered gardens.
- Inner black cylindrical areas now have panel seams and no longer read as completely blank surfaces.
- The loose cables no longer form the earlier obvious starburst, but the damaged areas are still too small and sparse compared with Reference-01.
- Outer armor patchwork is improved, yet long regular hoop seams still dominate the surface. Real reference armor has more irregular plate sizes, grime streaking, paint wear and patch repairs.
- Spokes are thicker than before, but in front orthographic projection they still read as fine wire bundles rather than large messy structural connections.
- The Sculta preview remains a geometry proof, not the final white-painted, dirty, sunlit Reference-01 material treatment.

## Remaining gaps

1. Spoke truss width and root complexity still need a further structural pass; individual wires are thicker but the overall truss envelope remains narrow.
2. Spine-end tapers need panel seams, recessed bays, antennae and asymmetric superstructure detail.
3. Habitat terraces need white guardrails, transverse deck beams, path strips, vertical supports and denser secondary vegetation/equipment variation.
4. Torn sheet metal pieces need to be larger and more irregular; cable bundles should sometimes span from ring structure toward spine/truss members.
5. Outer armor still needs more non-uniform plate subdivision and repair patches before material weathering can work effectively.
6. Detailed independent masters have not yet received all assembly-proxy improvements; the assembly remains a validation proxy rather than a final reusable-module export.
7. Unity lighting/material/grime validation remains outstanding and is essential for the Reference-01 white painted-metal look.

## Recommended next steps

1. Increase the spoke truss envelope selectively: thicker primary chords and larger ring-side/root junctions without multiplying wire count.
2. Add taper-end panel bands, small recessed service bays and asymmetric antenna/spike clusters.
3. Add bright curved guardrail/path strips over the green terraces and vary vegetation coverage per deck.
4. Enlarge two or three damage sites instead of adding many small identical ones.
5. Commit this checkpoint, then perform the next front/right/iso comparison against Reference-01 before deciding whether Unity lookdev validation should begin.
