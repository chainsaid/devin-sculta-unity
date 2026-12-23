# Asset review 028 — reference-02 soft-glove refinement, transfer path, and console/material readability

- Date: 2026-12-23/24 local validation round; machine-report timestamps remain UTC
- Authoritative sources:
  - `assets/sculta/pilot_station_crew.sculta`
  - `assets/sculta/cockpit_console_canopy.sculta`
  - `assets/sculta/docking_tunnel_midsection.sculta`
- Generated review artifacts: ignored `build/sculta/*.glb`, `build/sculta/*.png`, `build/sculta/*.log`
- Unity validation counterpart: `production/unity-validation-009.md`

## Scope

This is the third-phase reference-02 continuation. It does not add a new isolated master; instead it corrects the most visible weaknesses left by the second phase:

1. the foreground pressure gloves/forearms are rebuilt away from cylindrical robot-link hands toward padded pressure-suit construction;
2. the tunnel centerline gains an explicit elevated transfer deck/guide path rather than relying only on repeated circular hoops;
3. the cockpit console/control treatment is revised for denser symbology, amber control language, darker ribbed control boots and improved close-up readability;
4. the Unity composition receives validation-only material, lighting, planet-limb and hero-camera corrections so the geometry can actually be judged.

No Blender or other external modeler was used. The `.sculta` files remain the authoritative geometry. Unity material/lighting/camera treatment is still preview validation only and is not a substitute for the later final grime/decal/shader/cinematic phase.

## Strict validation status

After the final `.sculta` edit, `tools/validate_sculta_assets.sh` completed with exit status `0` for all **33** masters. Every part in the three reviewed assets remains `WT=ok` and `NM=0`.

| Asset | Sculta strict result | Parts | Instances | Generated GLB size | GLB nodes / mesh nodes | Unique meshes / primitives | GLB materials |
|---|---:|---:|---:|---:|---:|---:|---:|
| `pilot_station_crew` | pass | 43 | 124 | 285,416 bytes | 223 / 167 | 59 / 59 | 35 |
| `cockpit_console_canopy` | pass | 120 | 291 | 960,240 bytes | 512 / 411 | 164 / 176 | 77 |
| `docking_tunnel_midsection` | pass | 29 | 238 | 302,480 bytes | 296 / 267 | 72 / 72 | 56 |

Final measured Unity/glTF-axis sizes:

| Asset | X × Y × Z size | Interpretation |
|---|---|---|
| `pilot_station_crew` | `1.233445 × 1.009122 × 0.781326 m` | seat/harness plus raised pressure-suit arms and curled gloves |
| `cockpit_console_canopy` | `1.512000 × 1.750500 × 1.878000 m` | complete console/canopy volume |
| `docking_tunnel_midsection` | `5.454000 × 5.440000 × 0.980000 m` | one circular tunnel module and its transfer/service projection |

Unity import evidence is in `production/unity-validation-009.md`; the final report passes all 33 axis-size checks, with zero missing material slots, missing/error shaders, missing scripts, material-slot mismatches and mixed/inverted winding classifications.

## `pilot_station_crew` third-phase glove/forearm refinement

The previous gloves already touched the controls, but their fingers read as white cylindrical robot links. This phase reworks the construction language while staying inside the project's faceted hard-surface Sculta style.

### Revised glove construction

- continuous twelve-sided tapered finger sweeps instead of separated equal-radius cylinder segments;
- individual finger lengths, radii, droop, curl and distal scale:
  - index/middle/ring remain distinct rather than cloned equal tubes;
  - the little finger is smaller and less curled;
  - all fingertips narrow to roughly half of their base radius;
- small fabric-colored rounded fingertip caps matched to the tapered distal endpoints; the earlier dark cap treatment was rejected because it read as black robot ball ends in closeup;
- thin flexible crease rings at the finger bends, sized as fabric wrinkles rather than large spherical bearings;
- low padded reinforcement pads on the rear finger segments;
- overlapping lofted palm shells plus separate palm heels, giving the back/palm actual volume instead of a rectangular mitten plate;
- shallow irregular dorsal wrinkles and narrow panel seams across the back of the hand;
- diagonal tapered thumbs emerging from the inner/lower palm and rising toward the index finger rather than forming a second horizontal cylinder;
- swept tapered fabric gauntlet cuffs, cuff fasteners and subtler blue wrist pressure rings/clasps;
- smaller padded forearm armor patches, pressure-suit bands and additional fabric-fold geometry.

Useful deterministic evidence remains:

- `section(seat_pan_shell, z=0.345)`: one loop, area `0.2788`, XY extent `[-0.280,0.360]..[0.280,0.860]`;
- `clearance(left_middle_finger, right_middle_finger)`: `CLEAR min_dist=0.5942`, so the hands remain separated;
- `clearance(left_palm_shell, seat_pan_cushion)`: `CLEAR min_dist=0.3402`, so the raised gloves are not embedded in the seat.

The final hero closeup now shows four separate tapered curled fingers with rounded fabric-colored tips, crease rings, palm volume, dorsal seams and the blue wrist pressure ring. The black bead-like fingertip read is gone. In the seated same-angle view the gloves visibly wrap the raised control grips.

### Candid hand-quality limitation

The gloves are improved but remain stylized rigid hard-surface hands. Sculta can express padded segmentation, taper, creases and shell layering, but this pass does not produce true character anatomy, skin/cloth deformation, finger-webbing, soft compression around the grip or a rigged hand. The palm is still broader and flatter than the reference glove, the thumb is still somewhat rod-like in the wide composition, and the fingers retain a faceted tubular basis. This is a deliberate validation-grade approximation, not a claim of final cinematic character quality.

### Pilot-station lint disposition

Strict watertight/manifold validation passes. Final critique output contains:

- `PART_INTERSECTION`: **234** records. The main families are intentional manufactured layering:
  - pressure rings/clasps compressed around gauntlet cuffs;
  - fabric folds and padded armor patches seated into the forearm suit;
  - fingertips, crease rings, reinforcement pads and fingers penetrating one another at mechanical/cloth overlap points;
  - palm heel, palm shell, inner grip pad, thumb base and cuff overlap;
  - seat cushions, harness straps, buckles, rivets and frame members bedded into one another.
- `GRAZING_GAP`: **2** records, both very small dorsal/seam contact intervals. They are documented as manufacturing-crease scale artifacts and are not visible holes.
- Six nonfatal bevel-clamp evaluator notes remain on narrow cushions/prototypes including the seat cushions, headrest, forearm armor patch, inner palm pad and dorsal seam. The resulting meshes are still watertight and manifold-clean.

These intersections are not treated as hard failures because the asset intentionally models overlapping pressure-suit/cloth/armor construction as separate manufacturable shells. They are documented rather than silently ignored.

## `cockpit_console_canopy` third-phase revisions

The cockpit master remains the same asset but receives targeted readability corrections:

- console symbology aligned more closely with the reference docking composition: central reticle, range/rate/readout bars and fleet/dock labels remain physical validation-only emissive geometry;
- lower-row button language shifted toward amber/warm operationally important controls, with green reserved for selected status indications;
- additional micro-labels, fasteners, toggle/indicator layering and side-console density improve closeup readability;
- control-column boots are darker and more strongly ribbed;
- raised control grips retain separate ribs, hat switches and trigger hardware;
- canopy roof/frame scale and lamp placement were corrected so the upper frame no longer dominates the composition as a flat clean band;
- the physical HUD combiner/projector hardware remains present, while HUD symbology is explicitly not a final shader or UI system.

Useful deterministic evidence:

- `section(cockpit_floor_pan, z=0.105)`: one loop, area `2.2148`, XY extent `[-0.710,-0.950]..[0.710,0.610]`;
- `clearance(left_column_shaft, center_pedestal_skin)`: `CLEAR min_dist=0.1178`;
- `clearance(hud_combiner_glass, display_bezel)`: `CLEAR min_dist=0.0889`.

### Cockpit lint disposition

Strict validation passes with **386** `PART_INTERSECTION` records and **4** `GRAZING_GAP` records.

The intersections remain concentrated in intentional hard-surface construction: layered console panels and fasteners, switch pivots, screen/bezel/glass/symbol stacking, control-column boot/shaft/grip/rib interfaces, canopy frame/seal/glazing/corner-joint compression, and underside cables/pipes entering clamps and connectors. The four grazing gaps are small canopy seal/corner-contact artifacts documented from the previous phase; they do not read as missing canopy material in the inspected composition.

No bitmap texture, projected reference image, decal system, final glass shader or final HUD font/shader was added.

## `docking_tunnel_midsection` transfer-path refinement

The tunnel midsection now carries a much stronger manufactured centerline while retaining the open pressure-tube structure.

Major additions include:

- overlapping bolted reinforced floor plates and physical seams above the existing lower grating;
- a low center guide spine and intermittent ochre center markers;
- paired low rectangular cargo/guide rails with brackets and end caps;
- staggered low floor work lights;
- side lower service trays, clamps, step pads and fasteners;
- an elevated narrow transfer deck assembled from separate left/right plates, edge beams and center spine;
- dense physical cross-grating and longitudinal grating above the transfer-deck plates;
- ochre transfer-deck guide rails and center markers;
- hooded warm edge lamps;
- diagonal left/right support struts, bolted feet and underdeck service clamps/cabling.

The transfer deck remains below the central sightline. In the same-angle composition it creates converging runway/guide lines toward the far gate without filling the rectangular throat or hiding the downstream service bay. All pieces remain segmented inside the repeating module interface planes; the established module pitch remains exactly `0.98 m`.

### Tunnel-midsection lint disposition

Strict validation passes with:

- `PART_INTERSECTION`: **328** records. These are dominated by intended construction contacts: guide rails/brackets/end caps seated into floor plates, grating crossing frame members, fasteners penetrating plates, work-light lenses socketed into housings, service-tray clamps wrapping pipes/cables, transfer-deck support members meeting feet/deck beams, and underdeck clamps wrapping the service cable.
- `THIN_WALL`: **2** records. These are thin manufactured plates/strips rather than primary pressure structure.
- `EXTREME_ASPECT`: **3** records. These are continuous rails/cables/guide members whose long thin proportions are intentional.

No floating-shell or grazing-gap warnings remain in this asset.

## Production-integration consequences

The final seated composition now differs visibly from the second-phase result in the two required directions:

- foreground gloves/forearms are slimmer, more curved, more softly padded and no longer terminate in black robot beads;
- material/lighting treatment is less uniformly saturated/chrome, with per-part value variation and subdued luminous accents;
- the tunnel centerline reads as a guide/runway path rather than only concentric rings;
- the planet limb has a correct perspective silhouette, transparent geometric atmosphere bands and subtle irregular cirrus-strip geometry;
- hero validation coverage now includes a narrowed front/dorsal glove closeup and a dedicated transfer-deck closeup.

The final render remains a validation preview. It is materially cleaner, flatter and more modular than the photoreal reference, but the composition no longer fails primarily because of missing foreground hands, missing center path or a completely flat planet edge.

## Remaining gaps and next work

- Final glove quality still requires better hand anatomy, cloth deformation, finger-webbing, compression around the grip and possibly rigging; this is outside the current static Sculta hard-surface pass.
- Console/HUD/screen graphics are validation-only geometry. They are not final shaders, fonts, UI logic, emissive bloom, scanlines or glass reflections.
- Cockpit/canopy wear is only implied by geometric seams, fasteners and validation material variation; there is no final grime, scratches, dust, smudged glass, edge-wear or decal layering.
- The tunnel still repeats every `0.98 m`; one-off damage, missing panels, dirt accumulation, occluding cables and irregular lighting remain necessary for the reference's dense industrial depth.
- The downstream bay remains shallow and visibly validation-lit.
- The right GF-731 wall is still a flat service-wall slice rather than a curved fuselage shell.
- Earth remains a simple validation sphere with transparent geometric cirrus/atmosphere approximations, not a volumetric/cloud-textured planet. The cirrus strips deliberately avoid bitmap decals and therefore retain hard-edged simplified shapes.
- Exterior ring/debris density and scale layering remain much sparser than the reference.
- No collision, ergonomics, control kinematics, hand rig, cloth/cable dynamics, final material validation or gameplay validation is claimed.
