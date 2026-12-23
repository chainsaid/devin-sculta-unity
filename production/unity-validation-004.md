# Unity validation 004 — static breadth variants and cryo service-detail evidence pass

- Date: 2026-12-23
- Validation command: `tools/unity-validation/run_validation.sh`
- Final machine-report timestamp: `2026-12-23T05:09:27Z`
- Machine report: `build/unity-validation/reports/validation-report.json`
- Screenshot directory: `build/unity-validation/screenshots/`

## Scope and current result

This fourth rendered Unity validation pass integrates the asset-breadth/static-variant round documented in `production/asset-review-023.md`:

1. imports and frames the new plain/no-window corridor variant;
2. imports and frames the new damaged/light-out corridor variant;
3. numerically checks mixed normal/plain/damaged tiling and sparse connection-trim joints;
4. imports and frames the new small/medium/large hull-breach tear preset kit;
5. adds close-up evidence for the cryo latch linkage, manifold gauge, valve packing and quick-disconnect service connectors.

The final run imported **21 GLBs**, built **30 validation scenes**, rendered **118 PNG screenshots**, wrote **57 numerical measurements** and recorded **15 articulation/pivot results**. All scenes completed with status `ok` and Unity exited with status `0`.

Compared with validation 003, the screenshot count rose from 95 to 118 because this pass adds corridor-variant tiling/context shots, plain/damaged hero detail shots, hull preset shots and four new cryo service-detail close-ups.

Validated asset set:

- `unity_calibration_assembly`
- `tiling_validation_assembly`
- `airlock_corridor_module`
- `airlock_corridor_connection_trim`
- `airlock_corridor_plain_variant`
- `airlock_corridor_damaged_variant`
- `airlock_door_corridor_adapter`
- `tunnel_corridor_transition_adapter`
- `airlock_pressure_door`
- `eva_service_platform`
- `docking_tunnel_midsection`
- `docking_tunnel_ring`
- `hull_breach_fragment_kit`
- `hull_breach_noncircular_variant`
- `hull_breach_tear_presets`
- `gf731_wayfinding_kit`
- `gf731_curved_wayfinding_variant`
- `cryo_pod`
- `data_core_rack`
- `data_core_lock_variants`
- `recovery_drone`

Environment reported by the final run:

| Item | Value |
|---|---|
| Unity editor | `6000.6.0f1` |
| glTFast | `6.22.0` |
| Universal Render Pipeline | `17.6.0` |
| Render pipeline asset | `PC_RPAsset` |
| Color space | Linear |
| Quality level | `PC` |
| Unity project | `build/unity-validation/DeepOrbitValidation` |

All 21 assets report successful copy, SHA-256 match and editor import. There are zero missing material slots, zero missing/error shaders, zero missing scripts, zero material-slot-count mismatches and zero axis-size warnings.

## Exact vertex-bound import check refinement

During this pass the cryo valve handwheel was moved outward so the packing stack would be readable. The pre-existing renderer-bounds import check then reported a small cryo X/Y warning. Investigation showed this was a measurement conservatism, not an import-scale error: Unity `Renderer.bounds` transforms a local mesh axis-aligned box into world space and can overestimate sparse rotated meshes such as a torus handwheel or rotated canopy hoop.

The import-summary path now uses exact world-space mesh vertex positions for the glTF-size comparison. Scene interface measurements still intentionally use renderer bounds because they measure conservative assembly clearances. With exact vertices, `cryo_pod` matches the glTF dimensions exactly in X/Z and within floating-point precision in Y. No asset dimensions were changed to hide the warning.

## Import health for new or changed assets

| Asset | Unity/glTF-axis measured size X × Y × Z | Unity transforms | Mesh renderers | Unique meshes | Unique materials | Winding diagnostic consistent/mixed/inverted | Import health |
|---|---|---:|---:|---:|---:|---|---|
| `airlock_corridor_plain_variant` | `1.680 × 2.460 × 1.200 m` | 134 | 109 | 48 | 36 | `48/0/0` | pass |
| `airlock_corridor_damaged_variant` | `1.680 × 2.460 × 1.200 m` | 170 | 137 | 75 | 43 | `75/0/0` | pass |
| `hull_breach_tear_presets` | `4.227 × 1.535 × 0.565 m` | 188 | 147 | 78 | 21 | `78/0/0` | pass |
| `cryo_pod` | `2.145 × 1.811 × 1.999 m` | 265 | 219 | 91 | 50 | `91/0/0` | pass |

For all four assets: copied byte counts match, SHA-256 hashes match, editor import succeeds, material slots exist, shaders resolve, no scripts are missing and no duplicate material names were found in source GLB inspection.

## Mixed corridor tiling closure

`CorridorVariantTiling` places five modules in the order:

`normal / plain / normal / damaged / plain`

Their centers are exactly `1.20 m` apart. Sparse connection collars straddle the plain/normal and damaged/plain interfaces. Practical lights are intentionally omitted inside the damaged module; adjacent modules remain lit and the damaged bay receives only a dim cool inspection spill.

Final measured closure values:

| Measurement | Final value | Interpretation |
|---|---:|---|
| variant sequence authored center pitch | `1.20 m` | exact corridor cadence retained |
| damaged corridor measured Unity axial size | `1.20 m` | damaged damage detailing does not change tiling length |
| plain corridor measured Unity axial size | `1.20 m` | plain service detailing does not change tiling length |
| damaged corridor measured clear opening | `1.24 × 2.10 m` | stock corridor aperture retained |
| plain corridor measured clear opening | `1.24 × 2.10 m` | stock corridor aperture retained |

Final tiling screenshots personally inspected:

- `build/unity-validation/screenshots/corridor_variant_exterior_iso.png`
- `build/unity-validation/screenshots/corridor_variant_axis_tiling.png`
- `build/unity-validation/screenshots/corridor_variant_damaged_plain_trim_joint.png`
- `build/unity-validation/screenshots/corridor_variant_plain_service_in_tiling.png`
- `build/unity-validation/screenshots/corridor_variant_damaged_bay_in_tiling.png`
- `build/unity-validation/screenshots/corridor_variant_broken_window_in_tiling.png`

Final visual verdict: the sequence is production-useful rather than merely three files. The plain modules visibly break repetition through the service plate/conduit/junction/grille wall while retaining normal corridor cadence. The damaged module reads as a darker localized event with exposed services and a broken window, but its end frames, trim joints and walking envelope remain aligned. The axis view shows continuous floor/ceiling language through all five modules.

## Plain corridor hero evidence

Final screenshots personally inspected:

- `build/unity-validation/screenshots/airlock_corridor_plain_variant_overview.png`
- `build/unity-validation/screenshots/airlock_corridor_plain_variant_service_access_closeup.png`
- `build/unity-validation/screenshots/airlock_corridor_plain_variant_junction_conduit_closeup.png`

Final visual verdict: the variant is not a windowless incomplete version. The overview shows the bolted service plate, low vent slots, split ochre bands and normal end-frame shell. The close-ups show the panel inset/pull handle/bolts and the junction cover plus copper horizontal conduit/red vertical drop. The final junction camera stays inside the corridor rather than outside the end hoop.

## Damaged corridor hero evidence

Final screenshots personally inspected:

- `build/unity-validation/screenshots/airlock_corridor_damaged_variant_overview.png`
- `build/unity-validation/screenshots/airlock_corridor_damaged_variant_broken_window_closeup.png`
- `build/unity-validation/screenshots/airlock_corridor_damaged_variant_exposed_service_bay_closeup.png`
- `build/unity-validation/screenshots/airlock_corridor_damaged_variant_dead_lighting_closeup.png`
- `build/unity-validation/screenshots/airlock_corridor_damaged_variant_severed_ceiling_services_closeup.png`
- `build/unity-validation/screenshots/airlock_corridor_damaged_variant_displaced_grate_closeup.png`

Final visual verdict: the damaged pass reads as hard-surface failure evidence rather than a black material override. The overview shows the exposed service bay, hanging cover, fractured window and darkened lighting while preserving the structural frame. The close-ups separately resolve the glass shards/retainer stubs, exposed conduits/clamps/red cable tail, dead socket/reflector/contacts, severed red pipe collars through the ceiling grate, and displaced floor grate/scored floor edge.

The dead-light and severed-service shots are deliberately dimmer than normal hero shots because the fixture is non-emissive and the camera looks upward into an unlit ceiling cavity. They are still readable after the final fill/camera correction; no additional practical light was hidden inside the damaged fixture because that would contradict the light-out premise.

## Hull tear preset evidence

Final screenshots personally inspected:

- `build/unity-validation/screenshots/hull_breach_tear_presets_overview.png`
- `build/unity-validation/screenshots/hull_breach_tear_presets_small_puncture_preset.png`
- `build/unity-validation/screenshots/hull_breach_tear_presets_medium_core_preset.png`
- `build/unity-validation/screenshots/hull_breach_tear_presets_large_services_preset.png`

Final visual verdict: the three presets are visibly distinct rather than copies. The small coupon reads as a compact puncture with a loose cover plate; the medium coupon has the densest exposed honeycomb/rib/doubler field; the large horizontal rip carries the most severe broken-service evidence, including the severed rigid pipe and cable-end field. The overview makes the intended size progression unambiguous.

## Cryo service-detail evidence

Final screenshots personally inspected:

- `build/unity-validation/screenshots/cryo_pod_overview.png`
- `build/unity-validation/screenshots/cryo_pod_manifold_gauge_closeup.png`
- `build/unity-validation/screenshots/cryo_pod_valve_packing_closeup.png`
- `build/unity-validation/screenshots/cryo_pod_service_connector_closeup.png`
- `build/unity-validation/screenshots/cryo_pod_latch_linkage_closeup.png`
- `build/unity-validation/screenshots/cryo_pod_canopy_hinge_closeup.png`
- `build/unity-validation/screenshots/cryo_pod_tray_seal_closeup.png`

Final visual verdict: the static detail pass is visible and does not regress the existing two-pod master. The overview still reads as one closed pod and one partial-open pod with intact canopy/tray/hinge language. The manifold close-up resolves the pale gauge face, red needle, hub, bezel and stem. The valve close-up resolves the handwheel plus packing washer/nut/locknut/stem stack on the externally accessible hero-pod valve. The connector close-up resolves hex collar/lockring/red insert/tang construction. The latch close-up resolves cross-shaft, linkage arms, bellcranks and clevises.

The first valve detail shot selected the closed-pod valve in the center gap between the two pods and was occluded by the neighboring shell. The final shot targets the hero-pod valve on the exterior side. This was a camera/target correction, not a mesh relocation cheat: both pod valve assemblies remain in the exported master.

## Articulation status

No new kinematic behavior is claimed in this pass. The 15 existing articulation records remain the drone/docking pivot-chain results from validation 003. Cryo linkage/gauge/valve/connector work is static geometry only; canopy lift struts, latch synchronization and any valve motion remain later rig work.

## Composition and lighting iteration record

Several final screenshots required scaffold/camera iteration after personal inspection:

- the first damaged service-bay camera was outside the wall because automatic keyword bounds were too wide; it was replaced by a targeted interior axial camera;
- the first dead-light camera included both the localized socket and a distant fracture strip, pushing it below the corridor; the final target is localized socket/reflector/contact geometry;
- the first severed-pipe camera framed distributed full-length ceiling services; the final target is the red end collars;
- the first junction-conduit camera framed the whole horizontal run and looked through an end hoop; the final target is the junction/drop group;
- close-up fill intensity was raised modestly for dark ceiling/detail shots without adding practical lights inside dead fixtures;
- the cryo valve close-up was retargeted from the occluded center-gap valve to the externally accessible hero-pod valve.

These are validation-evidence composition corrections. The underlying tiling measurements and mesh geometry remain independently validated.

## Remaining validation gaps

- This is still editor-rendered visual/import/interface/pivot validation, not gameplay collision, traversability, load-bearing or physics validation.
- Corridor damage is a static modular variant; no dynamic destruction, spreading damage or decals are implied.
- Hull presets are reusable coupon inserts, not yet booleaned into a final ship hull shell.
- Sculta preview materials remain simple identification materials. Glass transmission, soot, edge wear, dust and final cinematic lighting remain downstream material/lighting work.
- Cryo canopy lift-strut synchronization, latch kinematics, valve operation and gauge needle behavior remain unencoded.
- Interactive/video grazing-angle behavior is not proven by still frames.
