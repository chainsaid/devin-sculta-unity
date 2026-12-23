# Asset review 029 — reference-02 padded pressure-glove redesign and cockpit sidewall subdivision

- Date: 2026-12-24 local validation round; machine-report timestamps remain UTC
- Authoritative sources:
  - `assets/sculta/pilot_station_crew.sculta`
  - `assets/sculta/cockpit_console_canopy.sculta`
- Generated review artifacts: ignored `build/sculta/*.glb`, `build/sculta/*.png`, `build/sculta/*.log`
- Unity validation counterpart: `production/unity-validation-010.md`

## Scope

This is the fourth-phase reference-02 continuation. It was driven by the full-frame failure left after phase 3: at `1600 × 900` the two foreground hands still read too much like mechanical claws/calipers. The phase therefore prioritizes silhouette and contact readability in the complete `reference02_same_angle.png`, not isolated macro detail.

The phase makes two authoritative geometry changes:

1. rebuild the pilot gloves again as padded pressure-glove/mitten-like masses with a diagonal palm pose, broad knuckle volume, closely wrapped finger padding and shallow segmentation;
2. subdivide the broad inner cockpit tub sidewalls with shallow removable service panels, perimeter seams and fasteners.

It also uses validation-only lighting/material treatment in the disposable Unity composition to reduce the plastic/toy-like read. No Blender or other external modeler was used. The `.sculta` files remain authoritative. Unity lighting/material mutation remains preview-only and is not final grime, decal, shader or cinematic treatment.

## Strict validation status

After the final `.sculta` edit, `tools/validate_sculta_assets.sh` completed with exit status `0` for all **33** masters. A scan of all generated strict logs found **zero** parts with `WT` other than `ok` or `NM` other than zero.

| Asset | Sculta strict result | Parts | Instances | Generated GLB size | GLB nodes / mesh nodes | Unique meshes / primitives | GLB materials |
|---|---:|---:|---:|---:|---:|---:|---:|
| `pilot_station_crew` | pass | 51 | 84 | 258,616 bytes | 190 / 135 | 58 / 135 | 33 |
| `cockpit_console_canopy` | pass | 128 | 307 | 994,776 bytes | 538 / 435 | 173 / 447 | 78 |
| `docking_tunnel_midsection` | pass, unchanged this phase | 29 | 238 | 302,480 bytes | 296 / 267 | 72 / 267 | 56 |

Final measured Unity/glTF-axis sizes:

| Asset | X × Y × Z size | Interpretation |
|---|---|---|
| `pilot_station_crew` | `1.233445 × 1.009122 × 0.789913 m` | seat/harness plus raised pressure-suit arms and padded gripping gloves |
| `cockpit_console_canopy` | `1.512000 × 1.750500 × 1.878000 m` | complete console/canopy volume with inner sidewall service panels |
| `docking_tunnel_midsection` | `5.454000 × 5.440000 × 0.980000 m` | unchanged circular tunnel module and transfer/service projection |

Unity import evidence is in `production/unity-validation-010.md`; the final report passes all 33 axis-size checks, with zero missing material slots, missing/error shaders, missing scripts, material-slot mismatches and mixed/inverted winding classifications.

## Full-frame glove iteration record

The glove redesign was not accepted from a closeup or from the first padded-block pass. The complete same-angle render was inspected after each significant revision and compared against `references/02-Docking-Approach.png` with bottom-region crops used only as diagnostic aids.

1. **Initial padded-block replacement:** the separated third-phase finger rods were replaced with closely spaced padded lobes and a larger palm. This reduced the robot-claw read but still produced evenly spaced rib-like outer edges, a boxy palm silhouette and unclear stick occlusion.
2. **Finger-spacing/radius refinement:** irregular spacing, radii and shallow seam positions softened the equal rib rhythm. The improvement was real but insufficient; the hand still read as a padded mechanical fixture because the palm remained a vertical plate/oval and continued the forearm as a column.
3. **Crew-placement experiment:** moving the crew vertically/depth-wise to force alignment was rendered and rejected. It exposed more side structure and did not solve the actual grip-wrap problem, so the established `(0,0.190,-0.060)` crew placement was restored.
4. **Rounded vertical palm experiment:** a compact ellipsoid-like palm removed hard corners but read as a smooth vertical oval or bowling-pin form. This was also rejected because it did not create the reference's diagonal wrist-to-knuckle hand pose.
5. **Final swept diagonal palm:** the palm was rebuilt as a flattened twelve-sided swept padded volume running diagonally from wrist/gauntlet toward the control grip. A separate rounded knuckle pad makes the fist thicker than the forearm. This is the first version that reads in the full frame as a soft hand mass rather than a mechanical claw.

The final full-frame judgment is deliberately narrow and honest: **the hands now read at first glance as thick padded pressure gloves wrapped around the control sticks, not as robot claws or calipers.** They do not yet read as character-quality hands. The finger lobes remain visibly simplified in closeup, the glove/forearm transition is still too continuous, and there is no true cloth compression or anatomical finger webbing.

## `pilot_station_crew` fourth-phase glove reconstruction

Final construction language:

- flattened twelve-sided `padded_palm_profile` used in a swept diagonal palm shell;
- palm path runs from the gauntlet/wrist region forward/up/inward toward the grip rather than forming a vertical plate;
- overlapping padded palm heel bridges the cuff and lower palm;
- broad rounded knuckle pad overlaps the upper palm, making the fist visibly thicker than the forearm;
- four padded finger lobes remain separate watertight parts for hierarchy/validation, but their centerlines closely follow the control barrel and overlap visually as one mitten-like gripping mass;
- finger spacing, radius, wrap length and side offset are intentionally irregular rather than evenly cloned;
- very shallow curved seam lines mark only the finger boundaries; they are muted fabric shadows rather than black mechanical joints;
- the thumb remains embedded along the side of the grip/palm rather than floating as a separate diagonal rod;
- tapered fabric gauntlet cuff, blue pressure ring and small fasteners remain as pressure-suit construction cues;
- validation-only fabric material variation is deliberately narrow so adjacent glove pieces do not read as separately painted mechanical segments.

Deterministic evidence remains:

- `section(seat_pan_shell, z=0.345)`: one loop, area `0.2788`, XY extent `[-0.280,0.360]..[0.280,0.860]`;
- `clearance(left_middle_finger, right_middle_finger)`: `CLEAR min_dist=0.5942`, so the hands remain separated;
- `clearance(left_palm_shell, seat_pan_cushion)`: `CLEAR min_dist=0.3402`, so the raised gloves are not embedded in the seat.

Final same-angle projection evidence, using the established glTFast X-inverted names:

- control-grip world vertical interval `0.9367..1.0633 m`, viewport-Y `[0.2066,0.3837]`;
- left-diagnostic glove group world vertical interval `0.9306..1.0646 m`, viewport-Y `[0.1236,0.3756]`;
- right-diagnostic glove group has the mirrored equivalent interval;
- nearest glove-part depth `0.4828` remains in front of the glareshield.

The important evidence is the final full-frame render itself: the grip barrel is visibly occluded by the padded finger mass, the top trigger remains visible, and the back of the hand now angles naturally from the forearm into the grip.

### Pilot-station lint disposition

Strict watertight/manifold validation passes. Final critique output contains **180** `PART_INTERSECTION` records and zero `GRAZING_GAP`, `THIN_WALL` or `EXTREME_ASPECT` records in this asset.

The intersections are intentional manufactured/cloth layering rather than accidental shell holes: glove palm/knuckle/heel/finger/thumb overlap, cuff/pressure-ring compression, fabric folds and armor patches seated into the pressure suit, and harness/seat fasteners bedding into adjacent structure. The intersection count is lower than the third-phase independent-finger construction because the glove now uses fewer separated small parts.

### Remaining hand-quality limitation

This is still a static hard-surface validation approximation. It does not include anatomical hand topology, finger webbing, soft-tissue deformation, cloth compression around the grip, a hand rig, or realistic textile microstructure. The full-frame readability target is met at validation grade; final character quality remains future work.

## `cockpit_console_canopy` inner sidewall subdivision

The cockpit tub already had exterior seams and structural stiffeners, but the visible inner sidewalls still read as broad flat color regions in the seated view. This phase adds:

- four shallow removable inner service panels, two per side;
- raised dark perimeter seam frames;
- sixteen small inward-facing panel screws;
- slightly staggered left/right positions and sizes so the walls do not read as mirrored decals.

The first two placements were tested and corrected after rendering/project-bound reasoning showed they were hidden by the console shell or existing stiffeners. The final panels sit in open sidewall gaps, with the camera-side rear panels raised into the actually visible lower sidewall band. In the final full-frame image they modestly break the otherwise continuous brown side planes without competing with the hands or console.

### Cockpit lint disposition

Strict validation passes with **395** `PART_INTERSECTION` records and **4** `GRAZING_GAP` records.

The intersections remain concentrated in intentional hard-surface construction: layered console panels and fasteners, switch pivots, screen/bezel/glass/symbol stacking, control-column boot/shaft/grip/rib interfaces, canopy frame/seal/glazing/corner-joint compression, underside cables/pipes entering clamps/connectors, and the new shallow service plates/frames/screws bedding into the sidewall sheet. The four grazing gaps are the previously documented small canopy seal/corner-contact artifacts; they do not read as missing canopy material in the inspected composition.

No bitmap texture, projected reference image, decal system, final glass shader or final HUD font/shader was added.

## Validation-only material/lighting treatment

The disposable same-angle composition now uses a slightly stronger non-authoritative readability treatment:

- soft-shadowed warm pilot cloth key from a more lateral angle;
- narrow per-piece value/saturation variation for pressure-suit/glove fabrics so the hand remains one coherent soft object;
- broader but still subtle per-piece variation for hard panels;
- soft shadows on the hull and tunnel validation keys;
- slightly lower ambient floor;
- darker/desaturated cockpit sidewall treatment;
- subdued tunnel warm accents and hull panel values.

Final same-angle log summary: **377 shared materials scanned, 322 tuned, 55 luminous skipped/categorized, 4,590 piecewise variants created**. These are validation scene material copies only, not production texture counts.

The treatment reduces the flat plastic/toy read, especially on the gloves, sidewalls, hull panels and tunnel rings. It does not eliminate it: large clean color regions, hard-edged geometry, repeated tunnel modules and simplified emissive controls remain visibly validation-grade.

## Production-integration consequences

Compared with the third-phase final image, the fourth-phase same-angle render now has:

- padded gloves that no longer read primarily as mechanical claws/calipers in the full frame;
- a more natural diagonal forearm-to-fist pose and clearer control-stick occlusion;
- slightly stronger fabric/panel separation without relying on bitmap wear;
- inner cockpit sidewall panels that reduce the largest empty foreground planes.

The tunnel, exterior ring fragments, downstream bay, planet and GF-731 wall were not structurally redesigned in this phase. Those remain later refinements rather than hidden completed work.

## Remaining gaps and next work

- Final hand quality still needs anatomical topology, finger webbing, cloth compression, natural thumb/finger deformation and possibly rigging.
- The glove closeup remains much more simplified than the reference even though the full-frame silhouette now passes the validation readability target.
- Console/HUD/screen graphics remain validation-only geometry, not final shaders, fonts, UI logic, scanlines, bloom or glass reflections.
- Cockpit/canopy wear is only implied by geometric panels/seams/fasteners and validation material variation; no final grime, scratches, dust, smudged glass, edge wear or decal layering exists.
- The new sidewall panels are clean raised validation geometry; their frames are still simpler and sharper than the reference's worn manufactured surfaces.
- The tunnel still repeats every `0.98 m`; one-off damage, dirt accumulation, dense occluding cables/pipes and irregular lighting remain necessary.
- The downstream bay remains shallow and validation-lit.
- The right GF-731 wall is still a flat service-wall slice rather than a curved fuselage shell.
- Exterior ring/station/debris layering remains much sparser than the reference.
- Earth remains a geometric validation approximation, not volumetric atmosphere or final clouds.
- No collision, ergonomics, control kinematics, hand rig, cloth/cable dynamics, final material validation or gameplay validation is claimed.
