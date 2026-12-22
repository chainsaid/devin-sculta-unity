# Reference breakdown — Deep Orbit: Ghost Fleet

Purpose: convert the eight generated target images into production constraints for camera, scale, lighting, materials, interaction, and asset priority. These are art-direction targets, not images to project into gameplay.

Global visual constants across the set:

- First-person embodied camera; gloved hands or suit sleeve often occupy the lower foreground.
- Industrial near-future generation ship: painted off-white metal, ochre/yellow safety paint, bare worn metal, rubber seals, exposed fasteners, mesh/grating, cables, fiber/foil insulation.
- Lighting is motivated and physical: hard sun in vacuum, warm practical strips, small status LEDs, cold blue emergency/archive light, localized shafts through windows.
- The realism comes from dense but organized mechanical layering, visible construction logic, wear placed at contact points, and strong depth separation.
- Graphic language: `GF-731`, triangular warning marks, compartment codes, stenciled labels, yellow/black chevrons, small plaques and maintenance tags.

## 01 — Ghost Fleet

**Scene function:** exterior reveal of the generation ship and the scale of the ghost fleet.

- **Camera:** hand-held/first-person exterior camera at roughly chest/eye height relative to the work platform; slight downward pitch toward Earth, almost no roll. Wide but not fisheye; estimated 55–65° horizontal FOV.
- **Dominant silhouettes:** repeated circular habitat rings receding down the ship spine; foreground yellow rail curving through the lower frame; blue Earth limb. Rings must read as layered toroidal structures with open interiors, not flat circles.
- **Scale cues:** astronaut glove/rail in foreground, antenna/light mast at left, tiny distant ships, repeated ring spacing, windows/interior decks visible inside ring openings.
- **Depth layers:** immediate glove/rail/tether; platform hardware; nearest ring and hull; middle rings; far spine and distant ships; Earth/atmosphere; black star field.
- **Light/exposure:** hard key sunlight from upper left/front, black shadowed space, bright Earth bounce filling some lower surfaces. Exposure retains cloud detail while allowing hull shadow areas to go deep.
- **Surface condition:** off-white hull panels with brown oxidation, streaking, patched plating, exposed pipework, small lit windows. Wear is directionally consistent with age and micrometeorite exposure.
- **Interaction:** player gripping a yellow rail; tether line leading toward the ship; platform hardware and safety hook imply EVA traversal.
- **Three details most responsible for realism:**
  1. Correct enormous scale relationship among rail, rings, spine, and Earth.
  2. Dense secondary structure inside the ring openings: decks, braces, cables, windows.
  3. Worn painted metal with crisp panel seams and small functional lights.
- **Production warning:** do not make rings smooth CGI toruses. They need panel segmentation, thickness, cutouts, braces, interior decks, pipes, and damage variation.

## 02 — Docking Approach

**Scene function:** cockpit/remote approach into the docking tunnel; establishes docking HUD and massive circular corridor.

- **Camera:** seated cockpit eye point, level horizon, slight forward pitch; wide cockpit glass frames create a strong vignette. Estimated 60–70° FOV.
- **Dominant silhouettes:** hexagonal/angular cockpit canopy frame; circular tunnel rings receding to center; large `GF-731` hull plane at right.
- **Scale cues:** control yokes and gloves, cockpit console, repeated tunnel ring spacing, small maintenance lights, floating cargo canisters.
- **Depth layers:** gloves/controls/console; canopy frame; immediate exterior hull; near tunnel mouth; receding illuminated rings; distant dark docking throat; Earth at left.
- **Light/exposure:** exterior sunlit hull and Earth contrast with dim cockpit. Amber console indicators and green HUD are bright but not bloom-heavy. Tunnel has alternating warm/cool strip lights.
- **Surface condition:** cockpit metal is scratched, oily, dusty, with worn buttons and peeling labels; exterior yellow paint is chipped; tunnel cloth/insulation strips are torn.
- **Interaction:** both hands on flight controls; docking HUD supplies range and relative velocity; floating cargo creates collision/avoidance pressure.
- **Three details most responsible for realism:**
  1. Dense readable cockpit console with individually modeled switches, labels, screws, wear.
  2. Receding tunnel construction: repeated structural rings, rails, lights, torn insulation.
  3. Layered transparency/reflections in canopy glass without obscuring the exterior.
- **Production warning:** HUD must remain secondary to the physical view. The cockpit cannot be a flat screen texture; every visible control needs depth and material separation.

## 03 — Crew Airlock

**Scene function:** first interior zero-G traversal and emotional story beat.

- **Camera:** floating first-person camera inside a small cylindrical/airlock volume, tilted enough to make floor/wall orientation ambiguous but still readable; moderate roll, approximately 55–65° FOV.
- **Dominant silhouettes:** nested rounded-square airlock frames receding into the corridor; floating photograph; gloved reaching hand.
- **Scale cues:** hand/photo/pencil/cup, duffel bag, door frames, lockers, floor grates, wall handholds.
- **Depth layers:** foreground hand/photo/paper/pencil; floating cup and bag; first open pressure-door leaf; repeated corridor frames; distant lit passage.
- **Light/exposure:** strong hard sunlight through right-side windows creates rectangular patches and visible shafts; interior is otherwise dim warm grey, with a small red emergency light. Exposure preserves bright window edges and lit floor patches.
- **Surface condition:** padded insulation, stained fabric, scratched metal floor, rust streaks, old tape/paper, oxidized fasteners, worn rubber seals.
- **Interaction:** player reaches for a floating family photograph; other floating objects establish zero-G object recovery. Door frames and handles guide forward movement.
- **Three details most responsible for realism:**
  1. Sunlight shafts and hard-edged window shadows across irregular surfaces.
  2. Layered pressure-door construction: thick leaf, seals, latches, yellow handholds, nested frames.
  3. Believable zero-G object placement and material response rather than objects glued to surfaces.
- **Production warning:** photograph/paper must be physically present meshes/decals in the world, not a projected cheat. The door module is a priority Sculta hard-surface asset.

## 04 — Data Core Recovery

**Scene function:** hero close-up interaction; establishes material quality bar for hands, machine detail, transparent cover, copper fins, and drone companion.

- **Camera:** close first-person working distance, slightly downward toward object; narrow-to-normal feeling, approximately 45–55° FOV because the subject fills frame without extreme distortion.
- **Dominant silhouettes:** rectangular data-core cartridge sliding horizontally from rack; glowing blue transparent top; copper fin blocks; glove gripping front handle.
- **Scale cues:** fingers around small handle, screws/bolts, rack rails, cartridge thickness, drone arms, cable spools in background.
- **Depth layers:** glove/handle/core; front rack face; floating fasteners; background spools/catwalks; deep vertical shaft fading blue.
- **Light/exposure:** warm amber practicals on rack and core, cold blue background shaft, emissive cyan/blue core cover. High contrast but controlled bloom; copper fins catch warm highlights.
- **Surface condition:** chipped off-white paint, darkened edges, oily metal rails, brushed/worn copper fins, translucent smoked blue cover, dust in recessed areas.
- **Interaction:** pulling a physical cartridge from a rail-mounted bay; loose bolts drift in zero-G; drone manipulator nearby.
- **Three details most responsible for realism:**
  1. Fine repetitive copper fin geometry with correct metallic reflection and spacing.
  2. Layered cartridge construction: rails, frame, fasteners, transparent cover, internal circuit-like detail.
  3. Contact-rich hand/handle relationship with plausible finger wrap and resistance.
- **Production warning:** this is the close-up asset quality benchmark. The data core cannot rely on normal maps alone; fin spacing, rails, clamps, handle pivots, fasteners, and cover thickness need geometry.

## 05 — Habitat Ring (stretch goal)

**Scene function:** impossible-in-a-good-way interior habitat scale reveal; overgrown utopian ring city.

- **Camera:** pedestrian eye level on a wet path, nearly level, very wide environmental view but not heavy fisheye; estimated 60–70° FOV.
- **Dominant silhouettes:** enormous curved glazed ring vault overhead; elevated train curving away; residential block at left; hand-held tablet at lower right.
- **Scale cues:** bicycle, doors/windows, bench, train cars, trees, birds, path drains, distant repeated residences.
- **Depth layers:** foreground plants/bicycle/tablet; wet walkway and water; residential fronts; train/track; trees and curved structural ribs; distant luminous ring continuation.
- **Light/exposure:** bright diffused daylight through glazed ring shell, soft atmospheric haze, warm sun patches and reflections on wet stone. Exposure is much brighter and softer than industrial scenes.
- **Surface condition:** aged concrete, moss, vine growth, wet stone, dirt at seams, rusted metal railings, weathered train paint, clean but aged glass.
- **Interaction:** tablet scan/navigation; implied walking/traversal through a lived-in abandoned habitat.
- **Three details most responsible for realism:**
  1. Correct mega-scale curvature with repeated structural ribs and transparent glazing.
  2. Dense vegetation layered over believable architecture rather than random greenery.
  3. Wet ground reflection, puddles, and flowing water tying the scene together.
- **Production warning:** this is explicitly a stretch goal. Do not consume core schedule before the seven industrial scenes hit target quality.

## 06 — Cryogenic Archive

**Scene function:** dark interior exploration, mystery, and audio-driven tension.

- **Camera:** standing/floating first-person eye height, level with slight forward/down pitch toward footprints and corridor; estimated 55–65° FOV.
- **Dominant silhouettes:** open cryo pod at left foreground; repeated coffin-like pods receding along both sides; bright warm doorway at end.
- **Scale cues:** glove/flashlight, footprints, pod mattress, floor grates, pipe sizes, door height.
- **Depth layers:** flashlight/hand; open pod and frost; wet floor/footprints/fog; rows of closed pods; distant orange-lit hatch; black ceiling pipes.
- **Light/exposure:** very low-key. Flashlight creates a hard local pool; cold blue pod LEDs and green emergency lights punctuate darkness; warm orange doorway acts as the vanishing-point target. Fog catches the beam.
- **Surface condition:** frost and ice crystal growth on pod lid, cracked/dusted transparent canopy, quilted frozen padding, wet reflective floor, corroded pipe bundles.
- **Interaction:** flashlight scanning, following barefoot prints toward the archive hatch; open pod suggests a missing occupant.
- **Three details most responsible for realism:**
  1. Frost thickness/opacity variation and its relationship to curved pod surfaces.
  2. Layered low-frequency fog near floor plus localized flashlight scattering.
  3. Repeated pods with individual state variation rather than identical copies.
- **Production warning:** the scene depends on lighting and volumetrics as much as geometry. Cryo pods can be Sculta hard shells, but padding/frost/ice will need Unity materials and possibly licensed organic/detail assets.

## 07 — Hull Breach

**Scene function:** exterior/interior boundary catastrophe; combines traversal, damage, Earth view, drone assist, and cargo recovery.

- **Camera:** first-person at deck edge, moderate downward/outward pitch, slight roll; wide environment view, approximately 60–70° FOV.
- **Dominant silhouettes:** torn circular hull opening; exposed honeycomb/foil insulation; drone floating outside; Earth horizon and aurora behind.
- **Scale cues:** foreground winch/handle and glove, grating floor, cargo crate hanging from drone tether, small floating debris, repeated corridor rings.
- **Depth layers:** glove/winch/deck; torn rim and insulation; drone/cargo/debris; Earth horizon/city lights/aurora; star field.
- **Light/exposure:** hard warm sun edge at breach rim, cold darkness outside, aurora green accents, small amber deck lights. Extremely high dynamic range, but key objects remain readable.
- **Surface condition:** peeled metallic skin, shredded gold foil insulation, blackened/torn structural edges, honeycomb core, scuffed deck grating, worn yellow safety rails.
- **Interaction:** operating a tether/winch while drone stabilizes cargo; dangerous open boundary and floating debris create movement pressure.
- **Three details most responsible for realism:**
  1. Torn-edge construction thickness: outer skin, honeycomb, insulation, cables, frame all separate.
  2. Physical drone pose and taut cable/cargo relationship.
  3. Earth/aurora depth treatment that feels distant rather than like a skybox sticker.
- **Production warning:** Sculta can produce structural fragments, rails, drone shell, winch, and crate, but torn foil/organic damage needs Unity-native cloth/foil materials or licensed damaged-edge assets.

## 08 — Drone Upgrade

**Scene function:** intimate workbench interaction and upgrade-choice payoff.

- **Camera:** close first-person workbench view, slightly downward, normal lens feel, approximately 45–55° FOV.
- **Dominant silhouettes:** compact quadruped/box drone centered on workbench; open top hatch; blue circuit module held by glove; round viewport at rear.
- **Scale cues:** fingers/module, screws, hand tools, mug, multimeter, parts tray, drone legs/claws, bolts.
- **Depth layers:** glove/module/drone; workbench clutter/tools; rear bulkhead/viewport; exterior station/Earth through glass.
- **Light/exposure:** warm practical work lights and drone headlights, amber cabin ambience, cooler exterior Earth light through viewport. Many small emissive points, but contact shadows keep objects grounded.
- **Surface condition:** chipped ivory drone shell, rubber treads/joints, oily metal tools, scratched green cutting mat, stained mug, dusty wires, scuffed labels.
- **Interaction:** inserting/removing a blue circuit board/module in the drone; physical upgrade choice made visible.
- **Three details most responsible for realism:**
  1. Dense, correctly scaled small parts: screws, springs, bearings, connectors, hand tools.
  2. Contact-rich hand/module pose and open drone interior with layered electronics.
  3. Material contrast among ceramic/painted shell, rubber, copper, glass, cloth, oily steel, emissive lamps.
- **Production warning:** the drone is a reusable hero asset. Build it as modular Sculta hard-surface geometry with separable shell, hatch, lamps, limbs, claws, and upgrade bay; cloth wires/organic hand pose remain Unity-side problems.

## Cross-scene production priorities

1. **Hero close-up benchmark:** data-core cartridge/rack and drone workbench.
2. **Traversal benchmark:** airlock pressure-door module and EVA rail/platform.
3. **Large-scale benchmark:** ring/spine exterior and docking tunnel.
4. **Lighting/volume benchmark:** cryogenic archive.
5. **Damage benchmark:** hull breach edge construction.
6. **Stretch benchmark:** habitat ring.

## Scale and construction constants to enforce

- Human eye/camera working height: approximately 1.55–1.70 m when gravity/floor orientation exists.
- Gloved hand width: approximately 0.11–0.13 m across palm.
- Pressure-door clear opening target: 0.9–1.2 m wide, 1.9–2.2 m high.
- Yellow handrail tube diameter: 0.035–0.05 m.
- Deck grating panel module: 0.5 m or 1.0 m repeatable units.
- Data-core cartridge: approximately 0.55–0.70 m wide, 0.30–0.40 m high, 0.45–0.60 m deep.
- Small fasteners: 8–20 mm heads; visible because camera can inspect at close range.
- Structural paint base: off-white/ivory, never pure white; safety paint: oxidized ochre yellow.
