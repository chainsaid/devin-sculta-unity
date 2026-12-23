# Asset review 023 — static corridor variants, hull-tear presets and cryo service detail

Date: 2026-12-23
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/airlock_corridor_plain_variant.glb build/sculta/airlock_corridor_damaged_variant.glb build/sculta/hull_breach_tear_presets.glb build/sculta/cryo_pod.glb`

## Scope and validation result

This pass is the requested asset-breadth/static-variant round. It adds three new reusable masters and refines one existing master:

- `assets/sculta/airlock_corridor_plain_variant.sculta` — production no-window corridor replacement module;
- `assets/sculta/airlock_corridor_damaged_variant.sculta` — damaged/light-out corridor module that still tiles with normal modules and connection trim;
- `assets/sculta/hull_breach_tear_presets.sculta` — small/medium/large non-circular tear preset kit;
- `assets/sculta/cryo_pod.sculta` — static latch-linkage, manifold-gauge, valve-packing and quick-disconnect service-detail pass.

All 21 current Sculta sources pass the complete strict batch. Every part in the new/changed assets reports `WT=ok` and `NM=0`; no `FLOATING_SHELL` or other lint class remains. The only lint class is the already expected `PART_INTERSECTION` class discussed below. All four GLBs parse cleanly and have no duplicate material names.

| Asset | Sculta parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | Primitives | Materials | GLB size X × Y × Z | GLB bytes | Final lint |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|---:|
| `airlock_corridor_plain_variant` | 31 | 78 | 133 | 109 | 48 | 109 | 36 | `1.680 × 2.460 × 1.200 m` | 213,368 | `132 PART_INTERSECTION` |
| `airlock_corridor_damaged_variant` | 53 | 84 | 170 | 137 | 75 | 139 | 43 | `1.680 × 2.460 × 1.200 m` | 263,172 | `170 PART_INTERSECTION` |
| `hull_breach_tear_presets` | 62 | 85 | 187 | 147 | 78 | 167 | 21 | `4.227 × 1.535 × 0.565 m` | 301,436 | `129 PART_INTERSECTION` |
| `cryo_pod` | 21 | 198 | 265 | 219 | 91 | 221 | 50 | `2.145 × 1.811 × 1.999 m` | 412,144 | `285 PART_INTERSECTION` |

The corridor GLB dimensions are the glTF-axis dimensions reported by the dependency-free inspector. Most importantly, the corridor longitudinal dimension remains exactly `1.200 m`; both variants are drop-in module replacements rather than display-only sculptures.

## Corridor interface invariant

Both corridor variants deliberately preserve the standard established by `airlock_corridor_module`:

- meters, source Z-up;
- corridor axis source `Y`, width `X`, vertical `Z`;
- exact tiling pitch `1.20 m`;
- interface planes at source `Y=±0.60 m`;
- rounded-square rigid end frames and separate rubber gaskets remain stock;
- outer envelope `1.68 × 2.46 m`;
- intended clear aperture `1.24 × 2.10 m`;
- center hoop, floor/ceiling service zones, grab rails, thresholds, fasteners and exterior stiffeners remain compatible with the base module visual language.

Damage and plain-wall variation are interior/local surface changes only. No damage petal, cover, shard, pipe stub, grate fragment or service accessory crosses the module end planes.

## `airlock_corridor_plain_variant`

### Production purpose

The plain variant is a repetition-breaking replacement for selected corridor segments. It is not a copy with the window deleted. The right-side upper wall bay is rebuilt as a service wall with:

- a bolted `0.46 × 0.305 m` access plate and darker inset;
- separate pull handle and panel bolts;
- four low ventilation slats in the bare intermediate wall band;
- a raised junction box and hinged cover;
- a copper horizontal conduit, two clamp saddles and a red vertical service drop;
- continuation of the normal floor/ceiling services, padded lower wall tiles, end frames and trim interfaces.

The upper padded tiles are intentionally omitted only where the manufactured service plate occupies the bay. Lower pads and split ochre identification bands remain, so the module still belongs to the same corridor family.

### Visual correction loop

The regenerated Sculta previews were personally inspected, including `build/sculta/airlock_corridor_plain_variant.png` and the additional disposable `build/sculta/airlock_corridor_plain_iso_inspection.png`. The first ventilation placement shared space with an existing pad fastener; an intermediate move then conflicted with the ochre pad band. The final grille was moved into the bare `z≈1.20..1.35 m` wall band below the service panel. After that correction the only new plain-variant intersections are purposeful conduit/clamp/junction engagements.

Unity close-ups were then inspected. The first automatically framed junction shot looked through an end hoop because the long horizontal conduit made the keyword bounds span the whole module. The final camera uses a localized junction/drop target and an interior oblique view; the final screenshot reads as a production service detail rather than a blank frame.

## `airlock_corridor_damaged_variant`

### Production purpose and damage logic

The damaged variant is a full light-out/damaged module for use as a sparse event beat inside otherwise continuous corridor tiling. It preserves the structural corridor shell and stock end interfaces while adding hard-surface failure evidence:

- left-wall lower pad missing, exposing a dark backing bay;
- rigid black/copper conduit runs, clamps, a short red cable tail, end collar and empty fastener bosses;
- bright torn edges around the missing panel, with blackened scorch strips;
- a small sheet-metal service cover still attached by two hinge barrels and hanging open;
- distorted/misaligned upper wall pad with only two remaining fasteners;
- displaced floor-grate segment and scored exposed edge;
- red ceiling pipe severed into front/rear stubs with separate end collars, while black/copper services remain continuous;
- one missing/dead ceiling lens exposing socket backing, reflector and copper contacts;
- remaining lenses use dead non-emissive material, and one carries a bright fracture strip;
- fractured right-side window with separated front/rear glass shards, upper/lower retainer stubs, loose retainer segment, bright fracture caps and scorch marks;
- emergency lens is physically present but non-emissive.

No soft cloth, cable sag simulation or organic deformation was introduced. Bent sheet/petals are rigid hard-surface meshes; wiring remains short rigid conduit/cable-end evidence.

### Visual correction loop

The regenerated Sculta preview at `build/sculta/airlock_corridor_damaged_variant.png` was personally inspected. The first preview led to a purposeful correction of the hanging service cover so it reads as a hinged connected plate rather than a floating dark rectangle. During validation the displaced grate was also found to volumetrically intrude into the center hoop/right wall. It was moved inward and farther along the floor pan; those avoidable collisions are now absent while the grate still reads as displaced.

Unity inspection exposed two composition problems rather than mesh failures: the first dead-light close-up targeted both the localized socket and the distant fracture strip, putting the camera below the corridor; the first severed-pipe shot also framed too much distributed ceiling geometry. The final shots target only the socket/reflector/contacts and only the red end collars respectively, with the camera inside the corridor.

## Corridor tiling and Unity closure evidence

The Unity validation scene `CorridorVariantTiling` places five modules in this order:

`normal / plain / normal / damaged / plain`

Their centers are exactly `1.20 m` apart. Sparse connection collars straddle the plain/normal and damaged/plain joints. Practical lights are intentionally omitted inside the damaged module; neighboring modules remain lit and the damaged bay receives only a dim cool inspection spill.

Final measured values:

| Measurement | Final value |
|---|---:|
| authored module center pitch | `1.20 m` |
| damaged module Unity axial renderer size | `1.20 m` |
| plain module Unity axial renderer size | `1.20 m` |
| damaged module measured clear opening | `1.24 × 2.10 m` |
| plain module measured clear opening | `1.24 × 2.10 m` |

Final personally inspected corridor screenshots:

- `build/unity-validation/screenshots/corridor_variant_exterior_iso.png`
- `build/unity-validation/screenshots/corridor_variant_axis_tiling.png`
- `build/unity-validation/screenshots/corridor_variant_damaged_plain_trim_joint.png`
- `build/unity-validation/screenshots/corridor_variant_plain_service_in_tiling.png`
- `build/unity-validation/screenshots/corridor_variant_damaged_bay_in_tiling.png`
- `build/unity-validation/screenshots/corridor_variant_broken_window_in_tiling.png`
- `build/unity-validation/screenshots/airlock_corridor_plain_variant_overview.png`
- `build/unity-validation/screenshots/airlock_corridor_plain_variant_service_access_closeup.png`
- `build/unity-validation/screenshots/airlock_corridor_plain_variant_junction_conduit_closeup.png`
- `build/unity-validation/screenshots/airlock_corridor_damaged_variant_overview.png`
- `build/unity-validation/screenshots/airlock_corridor_damaged_variant_broken_window_closeup.png`
- `build/unity-validation/screenshots/airlock_corridor_damaged_variant_exposed_service_bay_closeup.png`
- `build/unity-validation/screenshots/airlock_corridor_damaged_variant_dead_lighting_closeup.png`
- `build/unity-validation/screenshots/airlock_corridor_damaged_variant_severed_ceiling_services_closeup.png`
- `build/unity-validation/screenshots/airlock_corridor_damaged_variant_displaced_grate_closeup.png`

The final axis shot is the clearest reuse evidence: the normal window modules, plain service-wall modules and darker damaged module break repetition without changing frame cadence. The damaged service bay, dead ceiling hardware, severed red pipe collars, broken window/retainer and displaced grate are all separately readable in close-up.

## `hull_breach_tear_presets`

### Preset dimensions and reuse intent

The kit reuses the doubler/honeycomb/copper/collar language from `hull_breach_noncircular_variant`, but the three presets are not rescaled copies. They use different opening proportions, petal counts, reinforcement density, service damage and loose-fragment evidence.

| Preset | Context coupon | Tear construction | Distinct production use |
|---|---|---|---|
| small | `0.82 × 0.92 m` wall coupon | three skin petals, `rin=0.12`, `rout≈0.25`, compact vertical puncture | local meteoroid/service-panel punctures, locker inserts, small wall damage |
| medium | `1.10 × 1.28 m` wall coupon | five skin petals, `rin=0.21`, `rout≈0.43`, vertical bulkhead tear | corridor/compartment bulkhead damage insert |
| large | `1.66 × 1.42 m` wall coupon | six skin petals, `rin=0.30`, `rout≈0.64`, horizontal structural rip | large hull/bay-wall structural breach insert |

Shared construction language includes irregular elliptical annular sheets, outer/inner liner separation, exposed dark core backing, hexagonal honeycomb cells, broken reinforcement ribs, bolted doubler plates, insulation-foil tabs, severed cable collars/crimps/copper strands and loose deck fragments. The large preset additionally has a severed rigid pipe run with hex collar and dark bore; the small preset stays comparatively sparse; the medium preset has the densest vertical rib/doubler field and a loose honeycomb cassette.

The three coupon groups are independently grouped under `tear_presets_small`, `tear_presets_medium` and `tear_presets_large`. They can be used together as a comparison/validation kit or separated downstream as composable damage inserts.

### Visual correction loop

The regenerated preview `build/sculta/hull_breach_tear_presets.png` was personally inspected. The first version accidentally rotated several loose deck fragments about the world origin after positioning them, scattering them away from the coupon decks. Those pieces were rebuilt as rotate-then-move constructions. A second lint-driven pass raised the loose pieces by a few millimeters so they rest visibly on the deck without volumetric deck interpenetration. The final render shows three clearly different scales and silhouettes rather than three copies.

Final personally inspected Unity screenshots:

- `build/unity-validation/screenshots/hull_breach_tear_presets_overview.png`
- `build/unity-validation/screenshots/hull_breach_tear_presets_small_puncture_preset.png`
- `build/unity-validation/screenshots/hull_breach_tear_presets_medium_core_preset.png`
- `build/unity-validation/screenshots/hull_breach_tear_presets_large_services_preset.png`

The overview proves the size progression at a glance. The detail shots show the small puncture/loose cover, medium honeycomb/doubler/rib density and large severed-pipe/cable-end service damage.

## Cryo static service-detail pass

### Added mechanical detail

`cryo_pod` remains the same two-pod variant master: CA-735 closed and CA-734 partial-open. The canopy sheets, tray seals, hinge-local structure and open/closed staging were not reset or simplified. The new pass adds static service hardware only:

- foot latch cross-shafts, bellcranks, left/right linkage arms and end clevises;
- engaged linkage on the closed pod and lower released/parked linkage on the open pod;
- foot-end manifold pressure gauges with rigid stems, dark bodies, bright bezels, pale faces, red needles and hubs;
- valve stems, graphite packing washers, hex packing nuts and outer locknuts around the existing valve handwheels;
- quick-disconnect hex collars, dark lockrings, red/copper insert rings and retaining tangs at the lower ends of both rigid side pipe runs.

No kinematic constraint, spring compression, IK, animation curve or Unity rig behavior is encoded. The engaged/released contrast is static staging only.

### Visual correction loop

The first back-view inspection showed that the gauge was hidden inside the shell because the foot manifold itself sits behind the foot face. The gauge stems were extended through the foot shell and the gauge bodies/bezels moved outside as sealed service penetrations. `build/sculta/cryo_pod_back_inspection.png` then showed both gauges clearly.

The first Unity valve close-up showed that the original valve body and handwheel swallowed the new packing hardware. The valve body, packing gland and handwheel were spaced axially so the washer/nut/locknut/stem stack is visible. The inspection camera was also corrected to use the externally accessible hero-pod valve rather than the closed-pod valve buried in the center gap. `build/sculta/cryo_pod_iso_inspection.png` and the final Unity screenshot confirm that the open/closed pods remain coherent.

Final personally inspected cryo screenshots:

- `build/unity-validation/screenshots/cryo_pod_overview.png`
- `build/unity-validation/screenshots/cryo_pod_manifold_gauge_closeup.png`
- `build/unity-validation/screenshots/cryo_pod_valve_packing_closeup.png`
- `build/unity-validation/screenshots/cryo_pod_service_connector_closeup.png`
- `build/unity-validation/screenshots/cryo_pod_latch_linkage_closeup.png`
- `build/unity-validation/screenshots/cryo_pod_canopy_hinge_closeup.png`
- `build/unity-validation/screenshots/cryo_pod_tray_seal_closeup.png`

The final close-ups separately show the gauge needle/bezel, valve packing stack and handwheel, quick-disconnect insert/lockring/tang, and latch cross-shaft/linkage/clevises. The partial-open canopy, closed canopy, hinge hardware and tray seals remain visually intact.

## Interpreting lint warnings

The remaining warnings are intentional manufactured-contact intersections, not watertight/non-manifold failures.

- **Inherited corridor construction:** most plain/damaged warnings are the same panel/hoop/frame/gasket/fastener/pipe-clamp overlaps already documented for the base corridor. Hidden panel edges are captured beneath frames/gaskets rather than booleaned into one shell.
- **Plain additions:** the seven remaining unique plain-variant pairs are conduit clamps gripping conduit and rigid conduit entering junction boxes/covers. The avoidable pad-fastener and pad-band collisions were removed.
- **Damaged additions:** red pipe collars/stubs pass through clamps/frames as service penetrations; dead-lamp contacts sit in the reflector/socket; cover hinge barrels engage the hanging cover; torn bright edges overlap scorch strips; window shards/retainers are lodged in the frame; the distorted pad/backing is captured beneath frame edges. The visible displaced-grate collisions with wall/hoop were structurally removed.
- **Hull presets:** petal/liner/backing/honeycomb layers, doubler bolts, cable crimps/collars/wires, pipe collars and reinforcement ribs intentionally overlap as manufactured sandwich construction. Loose fragments no longer volumetrically intersect the deck strips.
- **Cryo:** latch hardware intersecting the rubber tray seal represents static seal compression at the latch interface. Gauge stems and service connectors penetrate the shell as sealed pass-throughs. Valve stem/washer/nut/locknut/wheel intersections are threaded assembly overlaps. The baseline cryo asset already had 204 warnings of this kind; the final total is 285 after adding service hardware.

These warnings are acceptable for the current modeling-only hard-surface masters. They are not evidence of accidental floating shells, inverted normals or broken exports. Where a visible accidental collision was identified — displaced grate/wall/hoop, vent/fastener/band, loose fragments/deck — it was corrected rather than explained away.

## Current simplifications and remaining queue

- Sculta materials remain identification/preview materials only. Glass translucency, scorching, dirt, wear masks and final light-out mood are Unity material/lighting work.
- The hull presets are coupon-scale reusable inserts, not final booleaned holes in a specific ship hull.
- Doubler plates are planar hard-surface reinforcement plates; they do not conform perfectly to every curled petal surface.
- Cryo latch linkage is static staged geometry, not a validated mechanism. Lift-strut synchronization and canopy kinematics remain later rig work.
- The cryo gauge is a static analog dial; needle position is not data-driven.
- Wayfinding continuous-stroke letters/radius variants remain lower-priority aesthetic work because segmented text is already validated as readable.

## Generated artifacts

- `build/sculta/airlock_corridor_plain_variant.glb`
- `build/sculta/airlock_corridor_plain_variant.png`
- `build/sculta/airlock_corridor_plain_variant.log`
- `build/sculta/airlock_corridor_damaged_variant.glb`
- `build/sculta/airlock_corridor_damaged_variant.png`
- `build/sculta/airlock_corridor_damaged_variant.log`
- `build/sculta/hull_breach_tear_presets.glb`
- `build/sculta/hull_breach_tear_presets.png`
- `build/sculta/hull_breach_tear_presets.log`
- `build/sculta/cryo_pod.glb`
- `build/sculta/cryo_pod.png`
- `build/sculta/cryo_pod.log`
- disposable additional inspection renders: `build/sculta/airlock_corridor_plain_iso_inspection.png`, `build/sculta/cryo_pod_back_inspection.png`, `build/sculta/cryo_pod_iso_inspection.png`

Unity integration and final rendered evidence are documented in `production/unity-validation-004.md`.
