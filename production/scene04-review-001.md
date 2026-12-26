# Scene 04 checkpoint review 001 — Data Core Recovery

- Date: 2026-12-26
- Branch: `modeling/scene-04-data-core`
- Target reference: `references/04-Data-Core-Recovery.png` (`1672 × 941`)
- Strict Sculta validation: `tools/validate_sculta_assets.sh` — **36/36 assets pass with `WT=ok` and `NM=0`**
- Repeatable Unity validation command: `tools/unity-validation/run_reference04_same_angle.sh`
- Final Unity exit status: `0` (Unity `6000.6.0f1`, glTFast `6.22.0`, URP `17.6.0`)
- Final outputs (gitignored under `build/unity-validation/screenshots/`):
  - `reference04_same_angle.png` (`1600 × 900`)
  - `reference04_detail_cartridge.png` (`1600 × 900`)
  - `reference04_overview.png` (`1600 × 900`)

## Scope and repository boundaries

Per branch constraints:

- `production/continuation.md` was **not** edited.
- `tools/unity-validation/create_project.sh`, `tools/unity-validation/Editor/ValidationRunner.cs`, and `tools/unity-validation/Editor/ValidationScenes.cs` were **not** edited.
- Newly generated `build/sculta/*.glb` files are copied into `$PROJECT/Assets/ValidationContent/GLB/` directly inside `tools/unity-validation/run_reference04_same_angle.sh`.
- All hard-surface geometry was authored exclusively in Sculta (no Blender).
- No reference image projection was used.

## Existing asset audit

| Existing asset | Audit result | Action taken |
|---|---|---|
| `assets/sculta/data_core_rack.sculta` | Existing prototype had a sparse 30-fin block, top/bottom projecting rails that partially framed the cover, simplified handle bar, single status lamp, and small rack envelope unsuitable for hero close-up comparison against `references/04-Data-Core-Recovery.png`. | Refined in place while preserving all named nodes, groups, and pivots consumed by `ValidationScenes.cs` (`cartridge_body`, `cartridge_lock_plate`, `solenoid_plunger`, `rear_connector_*`, `rack_connector_*`, `socket_contact_springs`, `rack/lock`, `rail_carriage_block`, `carriage_roller`, `bearing_cage_retainer`, `rail_end_*`, `loose_bolt`). |
| `assets/sculta/data_core_lock_variants.sculta` | Compact engaged/retracted solenoid mechanism reference passes strict validation (`WT=ok`, `NM=0`, `0` duplicate materials, `29` intentional `PART_INTERSECTION` contact warnings). | Audited; unchanged. |
| `assets/sculta/recovery_drone.sculta` | Quad-limb hero drone passes strict validation (`WT=ok`, `NM=0`, `0` duplicate materials, `260` documented `PART_INTERSECTION` contact warnings). Top hatch/liner are pivoted for closing; limbs and split pincers are separately rigged nodes. | Audited; unchanged. Reused in the upper-left shaft opening with hatch closed, arms reaching, and cool-white headlamp cones added in Unity. |
| `assets/sculta/gf731_wayfinding_kit.sculta` | Passes strict validation (`WT=ok`, `NM=0`, `220` contact warnings). Provides raised hard-surface sign grammar reference (`GF-731`, warning triangle). | Audited as graphic-language reference; unchanged. Bulkhead stencil markings were rendered as weathered Unity-native decal quads to preserve flat paint-on-bulkhead appearance matching `04-Data-Core-Recovery.png`. |
| `assets/sculta/pilot_station_crew.sculta` | Passes strict validation (`WT=ok`, `NM=0`, `180` contact warnings). Static seated pilot arms/gloves are tuned for cockpit control-column grips, not reaching a horizontal pull handle at working distance. | Audited; unchanged. Replaced in Scene 04's close-up lookdev shot with an honestly documented Unity-native procedural EVA forearm/wrist/glove wrap. |
| `assets/sculta/drone_workbench_kit.sculta` | Passes strict validation (`WT=ok`, `NM=0`, `90` contact warnings). Bench hand-tool scale reference (`~15–18 cm` drivers/pliers/probes). | Audited for tool proportions; unchanged. Scene 04 pouch tools were authored separately in `scene04_floating_hardware.sculta` for independent zero-G/pouch instantiation. |

## Refined and newly created Sculta masters

All measurements from `python3 tools/inspect_sculta_glb.py` and `build/sculta/*.log` after the final `tools/validate_sculta_assets.sh` run:

| Asset | Status | Parts | Insts | GLB nodes | Mesh nodes | Meshes | Materials | glTF size X×Y×Z (m) | Strict `WT/NM` | `PART_INTERSECTION` | `FLOATING_SHELL` | Other lint |
|---|---|---:|---:|---:|---:|---:|---:|---|---|---:|---:|---:|
| `data_core_rack` | Refined | 49 | 337 | 404 | 386 | 76 | 54 | `0.920 × 1.550 × 1.256` | `ok / 0` | 448 | 2 | 0 |
| `data_core_lock_variants` | Audited | 25 | 11 | 56 | 36 | 28 | 15 | `0.728 × 0.166 × 0.240` | `ok / 0` | 29 | 0 | 0 |
| `recovery_drone` | Audited | 56 | 82 | 163 | 138 | 71 | 35 | `0.840 × 0.454 × 0.503` | `ok / 0` | 260 | 0 | 0 |
| `avionics_bay_bulkhead` | New | 31 | 124 | 165 | 155 | 34 | 25 | `2.560 × 2.500 × 2.899` | `ok / 0` | 566 | 0 | 4 |
| `machinery_shaft_spool_deck` | New | 18 | 74 | 98 | 92 | 26 | 18 | `13.700 × 4.244 × 9.459` | `ok / 0` | 139 | 5 | 2 |
| `scene04_floating_hardware` | New | 19 | 14 | 42 | 33 | 21 | 11 | `0.596 × 0.196 × 0.036` | `ok / 0` | 26 | 0 | 0 |

### Geometry highlights

- **`assets/sculta/data_core_rack.sculta`:** Compacted outer frame (`0.92 × 1.55 m`) with `0.44 × 0.24 × 0.80 m` extracted hero cartridge; **52 dual-bank copper cooling fins** (`30` front + `22` rear at `9.5 mm` pitch) divided by a machined-steel vertical clamp strap with hex bolts; **twin stacked front copper heat-pipe U-loops** plus third lower feed tube with steel compression collars; **slotted lower telescoping slide rails** (real cut lightening slots, 24 needle rollers, 8 bearing-cage retainers, hex end fasteners) keeping the top cover unobstructed; compact inner-bay upper guide rails; chamfered front plate with centered amber status lamp, corner hex screws, ochre cast yoke/latch guard, and bent bare-steel U-handle (`r=14.5 mm`); recessed PCB with orthogonal cyan traces, gold vias/fingers, black IC packages + solder legs, and **36 internal amber bus-bar LED cells**; **6 edge hold-down clamps** + front guard bridge over the beveled smoked cobalt cover; **16-cell bay-throat ceiling amber LED strip**; preserved rear blind-mate connector & right-side engaged solenoid service lock.
- **`assets/sculta/avionics_bay_bulkhead.sculta`:** Full `2.43 × 2.50 m` bulkhead with boolean bay recess (`0.60 × 0.40 m`) and dark cavity liners, separate beveled armor plates with dark seams and corner bolts, 90° shaft-facing corner return column with external ribs and amber corner work light, 3 dark louvered/barred vent grilles, tall vertical warm-amber light-bar housing + small indicator lamp, raised ochre `GF-731` identity band, vertical clamped conduits + 3 hanging black cable loops, and cantilevered foreground steel grating work deck with real intersecting slats, gussets, and ochre safety edge border.
- **`assets/sculta/machinery_shaft_spool_deck.sculta`:** Five independent top-level subgroups for modular Unity stacking: giant cable spool (`r=1.15 m`, `l=1.60 m`, 18 raised winding rings, flanged end cheeks, radial ribs, bolts, A-frame cradle), `3.80 m` grated catwalk bay with yellow rails and under-rail amber lamps, semi-circular `r=1.30 m` yellow-railed balcony, stackable `4.20 m` yellow lattice truss column, and dark shaft structural rib with paired vertical pipes and cyan floodlight housing.
- **`assets/sculta/scene04_floating_hardware.sculta`:** Eight independent subgroups: M16 and M12 socket-head cap screws (real boolean hex drive sockets + helical `thread(...)` screw threads), chamfered flat washer (`OD 34 mm`), chamfered bored hex nut, and 4 pouch tools (ribbed orange insulated driver, knurled steel ratchet/extension, dark folding multitool with jaws, slender steel probe).

### Lint warning interpretation

All 36 `.sculta` assets return `WT=ok` and `NM=0`. Non-manifold or watertight errors are **zero**. Remaining critique warnings are non-fatal:

- `PART_INTERSECTION`: Expected mechanical seating/overlap across fasteners, fin-to-manifold blocks, rail bearings/cages, grating cross-bars, conduit clamps, solenoid plunger/spring, and tool collars.
- `data_core_rack` `FLOATING_SHELL` (2): `cartridge_side_frame` (4 edge ribs grouped as one static part around the chassis) and `cover_retaining_frame` (7 discrete edge hold-down clamps grouped together for unified material/export). All pieces are physically seated against the cartridge/cover, not floating in space.
- `machinery_shaft_spool_deck` `FLOATING_SHELL` (5): `catwalk_rails` (2 rails), `rib_pipes` (2 pipes), `spool_cradle` (left/right A-frames), `truss_chords` (4 corner chords), `truss_ties` (5 horizontal tier rings). Each connects physically to adjacent sibling parts in the group.
- `EXTREME_ASPECT`: Long thin conduits (`conduit_left` `50:1`), deck grating bars (`110:1`, `54.4:1`), and catwalk slats (`91:1`) — physically realistic proportions for structural bars and slats.
- `avionics_bay_bulkhead` `GRAZING_GAP` (1): `1 mm` offset between `bulkhead_core` and `identity_band_plate` (visually flush at lookdev scale; seated on top of armor cladding).
- `machinery_shaft_spool_deck` `THIN_WALL` (1): `truss_diagonals` proxy (`0.0047 < 0.0050`), acceptable for distant background steel truss bracing.
- Duplicate glTF material names reported by `inspect_sculta_glb.py`: Sculta emits duplicate material records when the same named material is assigned across multiple separate parts/instances in `data_core_rack` (`control_strip_dark`, `front_plate_paint`), `avionics_bay_bulkhead` (`bulkhead_amber_lamp_lens`, `bulkhead_corner_dark_steel`, `vent_slat_steel`), `machinery_shaft_spool_deck` (`shaft_safety_yellow`, `shaft_spool_cable_steel`, `shaft_spool_flange_steel`, `shaft_steel_dark`), and `scene04_floating_hardware` (`hero_bolt_bright_steel`, `hero_bolt_machined_steel`, `tool_gunmetal_dark`). All import cleanly into Unity; consolidating them is future cleanup only.

## Unity same-angle lookdev harness and honest substitutions

- Launcher: `tools/unity-validation/run_reference04_same_angle.sh` (runs `tools/validate_sculta_assets.sh`, `tools/unity-validation/create_project.sh`, copies all `build/sculta/*.glb` into `Assets/ValidationContent/GLB/`, and executes `DeepOrbitValidation.ReferenceFourSameAngleShot.RenderReferenceFourSameAngle`).
- Editor script: `tools/unity-validation/Editor/ReferenceFourSameAngleShot.cs` (`1600 × 900`, `fov=59°`, `camPos=(-0.84, 1.24, 1.56)`, `camTarget=(0.14, 0.99, 0.10)`, `-2.0°` zero-G roll).
- Material pipeline: 8 reusable `URP/Lit` classes (`PaintedIvoryMetal`, `SafetyOchrePaint`, `BrushedCopper`, `MachinedBareMetal`, `DarkGunmetalFrame`, `SmokedCobaltPolycarbonate`, `WovenTechnicalFabric`, `EmissivePractical`) with box-projected UVs + generated tangents, procedural albedo/normal/roughness maps, explicit `GlslSmoothStep` helper (never `Mathf.SmoothStep`), and a custom HDR mipmapped reflection cubemap matching the warm-amber-bay / cold-blue-shaft split.

### Honest Unity-native substitutions

The following elements are synthesized inside `ReferenceFourSameAngleShot.cs` rather than authored in Sculta `.sculta` masters:

1. **EVA left forearm, wrist lock ring & gloved hand:** Procedural lofted fabric sleeve with a seamless baked oxidized-orange forearm band texture (replacing an earlier separate band mesh that clipped), 16-lug notched anodized cobalt wrist ring, accordion wrist ribs, padded palm + dorsal cushion + graphite knuckle domes, and 4 curled fingers + thumb wrapped onto the world-space `pull_handle` bar. Not a rigged/skinned production character hand.
2. **Canvas tool pouch body:** Lofted curved open-mouth Cordura shell with stitched hollow rim collar, dark recessed interior liner, and 3 webbing loops. The 4 hard-surface tools protruding inside (`pouch_orange_driver`, `pouch_steel_ratchet`, `pouch_dark_multitool`, `pouch_metal_probe`) **are** Sculta-authored GLBs from `scene04_floating_hardware.sculta`.
3. **Weathered stencil decals:** Procedural anti-aliased vector-stroke transparent quads with paint-chip alpha masking for `[!] GF-731`, `AVIONICS-A4`, `DATA CORE / BAY 02 ////`, and the cartridge front warning triangle + barcode.
4. **Smoked sapphire-cobalt cover & internal PCB texture:** Transparent `URP/Lit` shader override (`alpha=0.54`, `smoothness=0.97`, shadows off) over a procedural `512 × 896` midnight-navy PCB texture with cyan bus traces, gold IC sockets, and glowing amber/gold capacitor edge rows.
5. **Volumetric drone headlight cones:** Two subtle additive vertex-alpha cone meshes attached to `recovery_drone`'s headlamp lenses, paired with a real `SpotLight`.
6. **Shaft enclosure shell:** Three large dark steel-blue enclosing planes behind/beneath the stacked Sculta shaft modules so no background clear-color void leaks through the deep fogged abyss.

## Iteration log

1. **Pass 1:** First end-to-end compile & render succeeded (`exit 0`), but `CloneShaftSubgroup` left instantiated sibling groups parked at world `(0, 0, 0)`, putting cable spools and ribs on top of the cartridge; EVA sleeve weave normal caused zebra ribbing; copper fins clipped neon red under orange light; bulkhead whites blew out (`mean=0.3284`, `p90=0.8217`).
2. **Pass 2:** Fixed `CloneShaftSubgroup` parenting (`SetParent(wrapper, false)` + `localPosition = -b.center`), softened fabric normal/bump, toned copper to burnished bronze, lowered exposure (`mean=0.3281`, `p90=0.7709`). Revealed the cartridge detail shot sharply (52 fins, twin heat pipes, slotted lower rail, bearing cages), but spools and drone still sat behind the bulkhead corner ray and `pouch_rim_lip` capped the pouch mouth.
3. **Pass 3:** Repositioned drone and shaft modules clear of the perspective ray past the bulkhead corner (`x=+0.91, z=+0.105`), replaced solid pouch cap with hollow lofted rim collar, added cold-blue enclosing shaft walls + fog, dialed down amber bulkhead lights. Luminance immediately snapped close to reference (`mean=0.2552`, `p90=0.6106`), drone hovered cleanly at `viewport (0.182, 0.677)`. Discovered `CloneShaftSubgroup` used world `position/rotation` instead of `localPosition/localRotation`, misplacing the 4 pouch tools, and `shaft_rib_0` blocked the spools.
4. **Pass 4:** Fixed `CloneShaftSubgroup` to `localPosition/localRotation` — all 4 Sculta tools appeared cleanly inside the open pouch. Adjusted camera to eliminate the right-edge blue void, moved ribs clear of hero spools, lowered volumetric cone alpha (`0.072`). Spotted 3 polish items: `GF-731` slightly cropped at top-right, spools showed flat end-cheeks instead of ribbed drums, and separate `eva_orange_band` clipped into the forearm sleeve.
5. **Pass 5:** Removed separate `eva_orange_band` mesh and baked the stripe seamlessly into `CreateEvaSleeveTexture`; bulked EVA forearm/wrist/palm/fingers; rotated cable spools to `Euler(0, -42, 0)` to show gleaming ribbed steel drums behind the drone; pulled camera to `fov=59°`, `camTarget=(0.14, 0.99, 0.10)` and nudged `decal_gf731` to frame full `[!] GF-731`; deepened smoked sapphire-cobalt cover & dark navy PCB; dialed down amber bulkhead lights (`0.48`); tucked pouch tools naturally. Result: `mean=0.2536`, `p90=0.5435`, `std=0.2000`.
6. **Pass 6 (Final):** Shifted the baked oxidized-orange sleeve stripe UV band from `v=[0.32..0.50]` to `v=[0.66..0.79]` so the signature orange stripe sits clearly on the visible forearm inside `reference04_same_angle.png`. Full `tools/unity-validation/run_reference04_same_angle.sh` re-run passed (`exit 0`).

## Objective luminance comparison (Rec.709)

| Image | Resolution | Mean | p10 | p90 | Std dev |
|---|---:|---:|---:|---:|---:|
| `references/04-Data-Core-Recovery.png` | `1672 × 941` | `0.2466` | `0.0506` | `0.4669` | `0.1855` |
| Pass 1 (`reference04_same_angle.png`) | `1600 × 900` | `0.3284` | `0.0000` | `0.8217` | `0.3111` |
| Pass 4 (`reference04_same_angle.png`) | `1600 × 900` | `0.2698` | `0.0118` | `0.6093` | `0.2232` |
| **Pass 6 final (`reference04_same_angle.png`)** | `1600 × 900` | **`0.2521`** | **`0.0179`** | **`0.5435`** | **`0.1995`** |

## Visual verdict and honest remaining gaps

The final Pass 6 render clearly converges on `references/04-Data-Core-Recovery.png` in framing, silhouette hierarchy, warm-vs-cold contrast, hero mechanical readability, and average exposure (`mean 0.2521` vs `0.2466`). `[!] GF-731`, `AVIONICS-A4`, and `DATA CORE BAY 02 ////` all sit legibly inside the frame; the 52 copper fins, twin front heat-pipe loops, slotted lower rails, floating threaded bolts/washers, lower-right pouch tools, weathered EVA sleeve with orange band & cobalt wrist ring, angled gleaming cable spools, yellow truss/balcony, and hovering headlight-lit drone all read together cleanly.

Honest remaining gaps before final game-production quality:

1. **EVA hand anatomy:** The Unity-native procedural glove is bulkier and grip-aligned, but still reads as simplified lofted tubes + knuckle spheres compared with a sculpted/rigged photoreal cloth glove with finger webbing, stitching, and compression wrinkles.
2. **Smoked blue cover refraction/reflection:** `URP/Lit` transparent alpha blending lacks true thickness refraction (IOR 1.49), internal multi-layer Fresnel reflection, and dust/scratches on the acrylic surface; internal PCB read is still cleaner/more cyan-teal than the deep navy-cobalt glow in the reference.
3. **Copper fin realism & heat-pipe seating:** Individual fins read sharply, but grazing amber lighting pushes some fin faces slightly toward deep orange-red rather than burnished metallic bronze-copper; upper/lower heat-pipe front bends in `reference04_detail_cartridge.png` end cleanly on the front collar but could benefit from tighter shoulder flange caps.
4. **Background shaft density & atmosphere:** Spool drums, yellow truss, and curved balcony establish the vertical industrial motif, but the far abyss is sparser than the densely layered machinery shaft in the reference and uses simple exponential fog rather than volumetric light shafts/depth haze.
5. **Hard-surface weathering & micro-detail:** Box-projected procedural grime/normal maps lack baked edge-wear masks, seam AO, oil streaking at the slide rails, and true contact shadows between cartridge, rails, and fasteners.
6. **Bulkhead panel wall & hanging cables:** Hanging cables are rigid tubes; the bulkhead lacks recessed micro-rivets, chipped paint flakes, and the small upper-center circuit-breaker wire clusters visible in the reference.
7. **Duplicate GLB material names & runtime physics:** Consolidation of duplicate Sculta material definitions, collision/extraction kinematics, and Windows player verification remain downstream work.
