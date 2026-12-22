# Deep Orbit: Ghost Fleet

The exact prompt and eight visual reference targets used for the *Deep Orbit: Ghost Fleet* vertical slice in Unity 6000.6.0f1 with a Sculta-based asset pipeline and no Blender dependency.

[Read the raw DeepOrbit-Prompt.md](https://raw.githubusercontent.com/Freesoul1982/deep-orbit-ghost-fleet-prompt/main/DeepOrbit-Prompt.md)

## Visual reference targets

### `01-Ghost-Fleet.png`

![Ghost Fleet](references/01-Ghost-Fleet.png)

### `02-Docking-Approach.png`

![Docking Approach](references/02-Docking-Approach.png)

### `03-Crew-Airlock.png`

![Crew Airlock](references/03-Crew-Airlock.png)

### `04-Data-Core-Recovery.png`

![Data Core Recovery](references/04-Data-Core-Recovery.png)

### `05-Habitat-Ring.png`

![Habitat Ring](references/05-Habitat-Ring.png)

### `06-Cryogenic-Archive.png`

![Cryogenic Archive](references/06-Cryogenic-Archive.png)

### `07-Hull-Breach.png`

![Hull Breach](references/07-Hull-Breach.png)

### `08-Drone-Upgrade.png`

![Drone Upgrade](references/08-Drone-Upgrade.png)

---

## Original prompt

# DEEP ORBIT — GHOST FLEET
## GPT-6.3 Astra | Unity 6000.6.0f1 | Playable Windows vertical slice

You are the lead developer and creative director. Build, run, inspect, improve and deliver this game on the Windows computer where I launch you. I am attaching eight visual targets as individual images or in DeepOrbit.zip. Detect the local GPU yourself. It may be an RTX 3080 or a GTX 1080. You have one development machine. Do not depend on access to the other one.

**Photorealism during ordinary, freely controlled gameplay is the primary objective.** I want to establish how close Astra can get to the attached images during real-time play in Unity Editor. I will judge what I see while moving, turning around, touching objects and approaching surfaces. A spectacular vista followed by a visibly artificial corridor fails this experiment.

Build one polished 15–20 minute mission, “The Return of GF-731.” Keep working through visual review, diagnosis, correction and in-editor playtesting until the visual targets below are met. A successful compile, a working mission, a fixed number of iterations, a good trailer or a self-assigned score is never a completion condition. Start implementation in this session. Do not return a plan and wait for me.

**Work inside Unity Editor.** Use Play Mode with the actual pawn, camera, lighting and controls for visual decisions. Use Game view for player-accurate inspection and Scene view for fast art adjustments; use a local development player for a second look when useful. Save packaging for the final Windows handoff. There is no FPS threshold or recurring benchmark requirement. When two playable options differ, choose the one that looks more real in motion.
## 1. The experience I want

In 2186 twelve generation ships left Earth. Eighty years later they reappeared in orbit. Their engines are cold. Their navigation records say they arrived at their destination. Their internal clocks show fourteen thousand years of elapsed time.

I play an independent salvage operator aboard a small tug. My contract is to recover the navigation record of GF-731. I begin with the ark visible through the canopy. I have to match its movement, dock, cross a silent crew passage, recover the data core, investigate an empty cryogenic pod, bring cargo across a hull breach and install a recovered module in my drone. The ship feels inhabited by the consequences of an event I just missed.

Build the experience around three questions that the player answers through action.

- Can I move confidently around something this enormous when there is no ground?
- Which piece of the ship is worth bringing back, and how will I get it across the breach?
- If the crew left their pods, where did they go?

The final discovery is a recent departure entry in the archive. The tug receives a docking request carrying its own transponder ID, dated fourteen thousand years earlier. Let the player hear it, compare the IDs and look back out at the ship. Keep control in their hands. Use restrained original audio, instrumentation and physical evidence. Leave the larger mystery unresolved.

## 2. Start here

1. Identify the actual CPU, RAM, storage, Windows build, GPUs, dedicated VRAM, driver, display, toolchain, Sculta MCP/CLI operation and available Unity installations. Check the GPU actually used by Unity Editor in its editor log. Record editor build, render pipeline, graphics backend and active device.
2. Use Unity 6000.6.0f1. Verify installed editor metadata and the running editor version. If missing, investigate legitimate available installation paths and authorized dependencies. Never silently substitute an older version or claim untested compatibility. If blocked, continue reference analysis, original asset production, sound and other independent work while documenting the specific dependency.
3. Create an isolated local project named DeepOrbit on a suitable drive. Follow applicable workspace instructions. Preserve other projects, processes and user settings. No previous repository is required. Initialize local version control, preserve source assets and checkpoint known-good builds. Keep generated caches out of source control. No purchases, public posting, remote publishing or destructive machine changes without permission.
4. Find all eight attachments, extract safely if archived, inspect each at full resolution and retain the originals unchanged. If names differ, identify scenes visually. Record the reference-to-scene mapping. If any attachment is genuinely missing, identify it precisely and keep working on the rest.
5. Create a short shot breakdown for every image. Mark camera height and roll, field of view, dominant silhouettes, scale cues, depth layers, light direction, exposure, surface condition, interaction and the three details most responsible for realism. Compare with real orbital, spacecraft interior, industrial and optical photography where accessible. Use the generated references for art direction and real photographs to resolve implausible details.
6. Set up fast in-editor playtests with named player start positions for the airlock, exterior and data core. Save camera transforms, initial light state and object positions for repeatable comparisons. Keep the editor open across art passes when practical. Compile code or restart only when a change requires it. Use C# for reusable systems and editor-authored scenes, prefabs, ScriptableObjects, visual scripting, animation and audio tools wherever they improve the result.

Use available GPT-6.3 Astra Ultra specialists in parallel when supported. Give separate ownership to Sculta/procedural spacecraft and environment art, rendering/materials, zero-G and docking, hands/drone/interaction, audio and mission integration, close-up asset quality and independent review. Adapt to available capacity. Verify actual models and report them accurately. Prevent simultaneous writes to the same binary assets. Serialize conflicting editor, baking, building and GPU-intensive jobs. The lead owns integration and must personally play and inspect the integrated mission in Unity Play Mode. Rotate completed specialists onto the largest unresolved visual defects. If delegation is unavailable, carry out the same work directly.

## 3. Art direction and reference contract

First-person, near-photographic, grounded industrial spaceflight. The tug should feel used this morning. The ark should feel maintained for generations, then abruptly abandoned. Preserve the difference between the two.

Keep a consistent off-white woven EVA suit, graphite fingertip surfaces, cobalt wrist locks and narrow orange stripes. GF-731 has bone-white ceramic sections, dark radiator recesses, ochre identification bands, three habitat rings, a long structural spine and one major breach. Build one recognizable vessel. From the exterior the player should be able to identify where they docked and which torn sector they crossed. Use the same two-lamp boxy recovery drone, attachment points and cargo throughout.

These are the target files and their playable translations. Seven are required. Image 05 is a deliberate stretch goal after the industrial route meets the quality bar. Do not let a second environment consume the time needed to finish the first.

| Reference | Required playable result | What to inspect in motion |
|---|---|---|
| 01-Ghost-Fleet.png | Step out onto the tug's EVA platform, grasp a yellow rail and see the full ring ship against Earth. Distant sister ships establish the fleet. | Move along the platform. Rail, tug, ark and Earth must separate through parallax. Walk the camera around the rail and inspect the glove grip. |
| 02-Docking-Approach.png | Pilot from a tactile seat with two control grips, angular glazing, restrained instrument reflections and a working alignment display. Approach the damaged docking collar. | Verify that alignment responds to input, the docking geometry holds up at contact distance and the canopy never conceals the target. |
| 03-Crew-Airlock.png | Enter a worn, gently rolled passage through receding pressure doors. A family photograph, a soft bag and small loose belongings drift through shafts of sunlight. | Push off a wall, coast, catch the photograph, rotate it and let go. Check inertia, finger contact, fabric seams, penumbra and floating-object shadows. Keep liquid droplets inside pressurized spaces. |
| 04-Data-Core-Recovery.png | Explore an avionics rack overlooking an immense machinery shaft. Remove a copper-finned navigation core with a cobalt cover and mechanical pull handle while the drone lights the work. | Inspect the socket before and after removal. Latches move, the hand stays attached, the core clears its rails, and its mass changes how it moves. |
| 05-Habitat-Ring.png | Optional gravity-restored garden district curving overhead, abandoned bicycle, worn apartments, leaking water and daylight filtered through a vast canopy. | If built, provide a short walkable section with a convincing change of gravity. Otherwise label it deferred. A flat image through a window cannot qualify. |
| 06-Cryogenic-Archive.png | Search frost-rimmed pods in a partly restored gravity zone. One pod stands open. A flashlight reveals wet footprints leading through an amber-lit doorway. | Let the player follow the prints from either direction. Check glass thickness, gasket contact, frost breakup, reflected light, puddles and correct gravity cues. |
| 07-Hull-Breach.png | Cross the ruptured ring with a recovery drone towing a crate. Exposed honeycomb, torn blankets, cabling and fractured layers frame night-side Earth, aurora and sunrise. | Look down into the opening, roll, cross and turn back. Verify convincing thickness, restrained debris, drone clearance, tether behavior and continuity of sunlight. |
| 08-Drone-Upgrade.png | Return to the warm tug workshop. Secure the drone in a cradle, open its cover and fit the recovered module. A porthole frames the same ark. | Inspect the contacts and hands closely. Close the cover, release the drone and demonstrate a visible new capability under player control. |

Make all seven required moments physically reachable in the normal mission. Adapt the order of images 01 and 02 to the route. Use an initial EVA inspection beside the tug before final approach or put the full vista on the return. Keep the view of Earth and the light direction consistent over the mission. Explain major changes through orbital motion and elapsed time.

## 4. Prove the hardest visual problems first

Build three connected, representative gameplay tests before expanding the mission. Keep nonessential mission work, menus, secondary mechanics and promotional capture off the critical path. Until these three tests look convincing in motion, prioritize the visible defects in the rooms, hull, equipment and hands. Other specialists may work in parallel where they do not compete for the same assets or GPU.

**A. The airlock.** Produce one finished pressure-door bay, the next two bays, a functional viewport, a gloved hand and the floating photograph. Establish scale, camera feel, believable hand contact and indirect light. Inspect it with the flashlight off, then on, then facing back toward the entrance.

**B. The exterior.** Build the EVA platform, a fully dimensional section of the ark, the complete distant silhouette and Earth. Move between the rail and a nearby service panel. Resolve the difference between a miniature model and kilometre-scale engineering. Test near-field precision, shadow stability and the way the ship passes across the bright limb of Earth.

**C. The core.** Build a finished rack and one physical extraction interaction. Inspect the painted edges, machined copper, translucent cover, dark contact gaps, fasteners, glove compression and reflected drone lamps from arm's length.

Capture the first playable version of each as soon as available. Compare against 03, 01 and 04. Use these tests to select the rendering path and production methods. Correct obvious defects before duplicating a weak module throughout the ship. Temporary collision proxies are fine for isolated engineering. The first visual review must already contain representative assets, lighting and motion.

## 5. Physical construction and lighting

- Author in consistent real dimensions. Use a human hand, door, seat, tool, handhold and pressure hatch as recurring scale references. Establish one modular connection standard for panels, frames and corners. Give modules identifiable front, back and edge construction.
- Use Sculta as the exclusive external modeling tool for original hard-surface geometry, dimensioned mechanical parts, ship structures, rails, racks, drone parts, fixtures and reusable modules. Export watertight verified meshes (WT=ok, NM=0) through the best Unity import path, normally multi-part .glb imported with Unity glTFast. Do not install or use Blender, .blend files or Blender-only conversion dependencies. If a format conversion is unavoidable, use a documented non-Blender converter and record it. For cloth, rigged hands, organic forms or complex damage that Sculta cannot credibly author, use appropriately licensed Unity-ready FBX/glTF assets, Unity-native modeling or ProBuilder, animation and Animation Rigging tools, procedural materials, decals or a deliberate simplification that preserves the reference contract; document the substitution. Combine high-quality original modeling, appropriate existing assets, baked high-detail normals, trim sheets, decals, layered surface masks and authored detail. Model silhouettes, panel thickness, compression seals, cable routing, fixtures and openings that the player can inspect. Avoid arbitrary mechanical clutter.
- Keep Sculta-Pipe sources parametric, dimensioned and modular. Preserve the scripts beside exported meshes so panel standards, ring segments, docking collars, handles, fasteners and drone parts can be regenerated or varied without manual remodeling. Use Sculta materials for preview and identification, but treat Unity materials, decals, wear masks and lighting as the final appearance.
- Before mass production, run a Sculta-to-Unity calibration import with a dimensioned cube, cylinder and multi-part assembly. Confirm meters, axis conversion, winding, normals, material slots, hierarchy, collision and close-up shading in the actual Unity version and render pipeline; preserve the corrected export/import settings and glTFast package version in the project.
- Produce distinct metals, painted ceramics, anodized fittings, rubber, glass, woven insulation, foil, webbing, adhesive tape and polymer. Vary roughness and color at multiple scales. Put abrasion at grips, dirt at seams, frost near leaks, faded adhesive around old labels and damage where impact would occur. Exterior vacuum surfaces should show plausible space exposure.
- Replace generated gibberish with a small original wayfinding system. Keep GF-731, compartment codes, switches and warnings legible and consistent. Let stencils and directional arrows help the player find the route.
- Build Earth with accurate-looking curvature, limb, cloud depth, oceans, coastlines, night lights and subtle atmospheric scattering. A sphere, suitable licensed maps and distant rendering techniques are acceptable. Keep the horizon stable when the player translates and rolls. Manage scale with local reference frames or separate distant rendering if needed. Do not build a solar system simulator.
- In vacuum use directional sunlight, reflected Earth light, believable local bounce, deep shadow, restrained thruster effects and consistent exposure. No smoky outdoor shafts, airborne dust clouds or audible exterior explosions in vacuum. In pressurized spaces give every light a source. Separate warm practical pools, cold reflected light and emergency accents.
- Tune exposure while moving between bright exterior and dark interiors. Retain material detail in white gloves, highlight roll-off on glass and separation in shadows. Avoid artificial bloom, heavy vignette, excessive lens dirt, clipped highlights, crushed blacks, fake film grain and blur used to conceal flaws.
- Author editable source assets and reusable variation. Inspect repeated panels down long sightlines, thin geometry shimmer, screen-edge reflection failures, texture residency, contact shadows and temporal trails on moving debris.
- Reference art must never function as the playable environment. No projected screenshots, pre-rendered flythroughs, image warping, offline replacements, post-generated gameplay or screenshot-only detail. Use the same assets, camera, rendering settings and interactions for evaluation and play.

## 6. Make the mission fun to control

Build one continuous, replayable job. Keep the player in control for the reveal, approach, crossing, recovery and final discovery. Use airlock cycling or short physical transitions to hide streaming where appropriate. Avoid unskippable cinematics, empty corridors added for duration and long mandatory waits.

**Flight and docking.** Provide six-axis translation and rotation with adjustable sensitivity, decoupled look where useful, relative velocity matching, hold-to-brake and optional stabilization. Give players an assist mode immediately. Explain controls with short contextual hints. Show closing speed, lateral offset and orientation on the tug's instruments. Make final alignment a skill the player performs. A soft capture completes only a credible approach. A bad approach should bounce or require realignment with clear feedback and a quick retry.

**EVA.** Use WASD to translate, mouse to look, Space and Ctrl for vertical translation, Q/E to roll, Shift for boost, a dedicated brake, a separate interact key and an accessible roll-reset control. Allow rebinding or display a complete accurate mapping. Make push-off, coasting, braking and grabbing rails feel different. Preserve momentum when releasing an object. Limit acceleration and collision response to keep movement comfortable. Provide horizon assistance relative to nearby structures. No involuntary spinning, disorienting shake or sudden camera snapping. Keep nearby surfaces stable and readable.

**Hands and objects.** Use detailed rigged hands from appropriately licensed Unity-ready assets or a Unity Animation Rigging solution, authored interaction poses and IK where appropriate. Reach from the current camera position, align with real handles, maintain contact and release smoothly. Support cancellation and recovery. Simulate selected objects with bounded interactions, sensible mass differences and reliable collision. Avoid clipping, runaway impulses, tether tangles and objects permanently drifting beyond recovery. No floating disembodied tool when a hand should hold it.

**The salvage decision.** At the rack the navigation record is mandatory. The drone can carry one extra module. Choose a survey processor or stronger cargo stabilizer. The processor reveals a concealed secondary log, while stabilization makes the return cargo easier to control. Let the player preview the trade-off. Show the selected item physically secured. At the bench install it and test the benefit in a brief player-controlled task, such as finding a hidden cache or maneuvering a heavy crate. Provide a checkpoint to try the other choice. Keep the scope small enough to polish both outcomes.

**The breach.** Give the player two readable ways across. A sheltered route follows handrails through the wreckage. A shorter exposed route requires matching drift and guiding the drone. Avoid random instant failure. Let players retrieve a lost crate, recall the drone and reorient toward the tug. Include a generous suit reserve and clear diegetic warnings only if they improve the experience.

**Presentation.** Use physical instruments for information whenever possible. Provide legible contextual prompts, optional navigation help, subtitles, pause, controls, separate audio levels, graphics options, checkpoint retry, mission restart and quit. Support common 16:9 and ultrawide aspect ratios. HUD-off must leave the working cockpit and wrist readouts intact. Keep the smallest essential interactions readable at 1080p.

**Sound.** In vacuum emphasize suit breathing, interior fans, radio traffic, vibration conducted through a gripping hand, tool motors and contact transmitted through the suit. Let the change to pressurized air become audible during airlock cycling. Give each compartment a distinct room tone. Add localized machinery, relays, soft servo layers, convincing transient contacts, spatial occlusion and restrained original music. Let silence carry the fleet reveal. Keep the mystery intelligible without narration. Use licensed or original recordings and avoid weak synthetic placeholder voices.

## 7. Use the local GPU to maximize photographic realism

The purpose of this slice is to establish the best visual quality Astra can achieve. Performance tuning belongs to a later production decision. Neither GPU has a frame-rate acceptance threshold. A higher frame rate cannot compensate for a less convincing image. Use the same visual targets on both machines.

- **RTX 3080** — Begin at 2560 × 1440 if practical. Compare supported lighting, reflections and shadow options in the actual airlock, exterior and core scenes. Select the combination with the most believable indirect light, metal response, glass and stable fine detail in motion.
- **GTX 1080** — Begin at 1920 × 1080 if practical. Preserve the same art direction, source assets, geometry and material detail. Use supported lighting methods such as carefully authored light bakes for static surfaces, local dynamic lights for moving objects, reflection captures and contact shadows. Do not depend on RTX-only capabilities. Inspect the moving glove and drone against static surfaces for mismatched lighting.

These resolutions are starting points. Check the actual image at full size. Watch thin rails, wires, panel seams, moving tools, glints and labels while turning the camera. Choose settings by image quality. Avoid automatic drops in quality during review. Record the active adapter, resolution, screen percentage and rendering settings once per review configuration so comparisons can be reproduced.

Spend engineering time on performance only when a concrete issue prevents interactive inspection or damages the picture. Examples include crashes, exhausted graphics memory, missing texture detail, severe stalls that mask motion or input too delayed for a controlled approach. Diagnose the affected scene, fix the specific cause and check the same viewpoint again. Preserve foreground quality. Reduce out-of-view costs before changing anything the player sees.

Skip routine profiling, frame-time reports, preset matrices, hardware comparisons and optimization milestones. Do not build a second hardware path for an unavailable machine. Return to the largest visual shortfall as soon as playtesting is usable.

### In-editor workflow for every visual pass

1. Pick one visual defect visible in normal play. Save a baseline frame and a short player-controlled movement clip in Unity Play Mode.
2. Use Scene view, Game view, Inspector and frame-debugging tools to isolate the cause. Check geometry and normals, material channels, lighting, reflections, exposure and animation as appropriate. Change the source asset or scene, then inspect the result in the normal lit player view.
3. Replay from the same starting transform in Unity Play Mode with the same camera and lighting. Compare the original reference, previous pass and new pass at matching scale. Move close, turn around and inspect the neighboring area. Keep the stronger result.
4. Save the assets and checkpoint the project. Go straight to the next visual correction. No player build, packaging, installer creation or executable rebuild is needed for routine visual review.
## 8. Visual acceptance and mandatory iteration

Run the following reviews in Unity Play Mode or a local development player. A review can pass entirely in-engine before packaging. Use the normal player camera with editor overlays hidden. Free-camera viewport views, offline renders and high-resolution stills are useful diagnostics only.

1. Capture clean native game output from a regular player camera. Record the project revision, play mode, graphics settings, resolution, location, orientation and interaction state. Keep a repeatable route for direct comparison. Preserve the unedited originals.
2. For each required scene capture the closest attainable reference match, a 90-degree or reverse view, a hand-distance detail and an unplanned player viewpoint. Record continuous movement into and away from the scene. Include one ordinary transition and the weakest accessible location. Never exclude awkward turns, stops or the view behind the player.
3. Place the matching reference and actual game frame side by side at comparable scale. Review silhouette, focal length, depth, relative object sizes, exposure, roughness, wear, lighting, reflections, physical contact, texture density and storytelling. Examine representative crops at full resolution. Review motion for shimmer, ghosting, streaming, IK slips, object jitter and exposure pumping. A screenshot cannot establish motion quality.
4. Obtain two independent reviews when supported. Give reviewers the eight references, scoring definitions, anonymized gameplay evidence and permission to select arbitrary viewpoints. Keep the implementation team's scores, desired result and the other reviewer's answers hidden until their verdicts are recorded. Require specific scene names, timestamps, visible evidence and the most valuable correction. If independent review is unavailable, conduct separate documented self-audits and explicitly mark independent qualification pending.
5. Identify the three most visible remaining defects. Trace each to its source. Check asset routing, mesh scale, texture inputs, color space, lighting and camera before adding new effects. Test a controlled change against the same scene. If repeated tuning produces little improvement, replace the failing asset, animation or rendering approach. Rebuild a weak compartment rather than spending another round grading its color.
6. Integrate the strongest correction, capture the same shots again and rerun adjacent scenes to check for regressions. Retain the best version. Repeat until the required quality is demonstrated. Continue other meaningful improvements while expensive jobs run.

### Scoring rules

Use a five-point scale with half points. A 1 is visibly unfinished. A 2 looks like a rough game prototype. A 3 is competent real-time game art with obvious synthetic cues. A 4 is convincing high-end production quality with noticeable limitations on inspection. A 4.5 holds a photographic impression in ordinary motion and close inspection with only minor identifiable flaws. A 5 is exceptionally difficult to distinguish from credible photographed footage under the same conditions.

Both independent reviewers should reach these targets on the same saved project revision, play mode and visual settings. Reviewers must see uninterrupted player movement as well as still frames.

| Category | Minimum |
|---|---:|
| Ordinary unscripted traversal | 4.5/5 |
| Reference-matched showcase views | 4.5/5 |
| Close-up construction and material realism | 4.5/5 |
| Lighting, reflections and exposure | 4.5/5 |
| Overall photorealism | 4.5/5 |
| EVA motion, hand interaction and physical credibility | 4/5 |
| Audio immersion | 4/5 |
| Visible placeholders, missing materials or broken interactions | Zero |

Each required scene must individually reach at least 4/5 for visual realism. Do not average away a failed area, combine results from different revisions or select different graphics settings for each shot. Preserve raw scores, dissent and concrete defects. Recheck any category affected by a subsequent change. Reviewer qualification is evidence. I retain final acceptance.

**Do not end development merely because the first mission works, a fixed number of rounds have passed, the last improvement was small, or the latest showcase looks impressive.** If the targets are missed and further authorized work is possible, identify the next highest-impact correction and implement it immediately. Do not lower the thresholds to finish. If a real execution limit or external dependency prevents further progress, preserve a runnable checkpoint, identify the exact blocker, show the remaining gaps and write the next executable steps. Never claim work is continuing after the session ends.

## 9. Verification, progress and delivery

Send meaningful progress updates roughly every 60 minutes during active long-running work when the interface permits, plus actual images at first playable, first integrated mission and major visual improvements. Include the local GPU, number of active agents, actual assignments, latest editor revision, a matched before-and-after view where possible, current visual scores or pending reviews, biggest remaining visual defect and what you are doing next. Distinguish generated references, DCC renders, editor captures and packaged gameplay. Do not make me ask you to continue after updates.

Complete at least three uninterrupted playthroughs inside Unity Play Mode or a local development player, covering both upgrade choices and both breach routes. Test failed docking, losing cargo, drifting away, releasing the photograph, canceling extraction, approaching interactions backward, save/load and checkpoint restoration. Fix issues in the editor. Capture the mission footage and review evidence directly from the live player camera with editor UI hidden. Identify the capture mode accurately.

### Final Windows handoff only

Once the visual targets and integrated mission checks are satisfied, save the accepted project revision and package it once for Windows. Close the editor and run a single end-to-end smoke test. Check launch, inputs, checkpoints, audio, missing assets, materials and visual parity with the approved editor views. If a delivery-specific defect appears, fix it in the editor and repackage only as needed to deliver the correction. If the package visibly differs, address the discrepancy before claiming parity. Do not repeat the full visual review or run performance benchmarks for unchanged content.

Prepare the following locally in clearly named folders.

- A standalone Windows build that starts without the editor, plus a launch guide, controls and save locations.
- The editable Unity 6000.6.0f1 project, Sculta-Pipe source scripts, exported meshes, textures, Unity-native rig and animation assets, licensed third-party source files in Unity-importable formats where distributable, sound sources where distributable, import settings and reproducible build instructions. Preserve source and runtime separation.
- A reference comparison gallery covering all seven core shots and the status of 05, ordinary traversal, close-ups, reverse views, the weakest area and matched before-and-after frames.
- A continuous unedited mission capture with audio, a 60–90 second gameplay showcase and a 20–30 second clip suitable for X. Use genuine real-time footage. Keep recordings local. Do not post them.
- A concise review report containing actual hardware, reviewed project revision, visual settings, reference comparisons, both independent reviews, open defects, and a recommendation on whether to fund a full game. Assess whether the industrial asset workflow scales and whether salvage remains enjoyable on a second run.
- A commercial-use asset register covering source, creator, license, receipt or evidence, attribution, modifications, redistribution limits and in-game use. Track third-party models, scans, fonts, audio, plugins and AI-generated content separately. Use original, already-owned or appropriately licensed free resources. Do not redistribute restricted source files. Document how an authorized owner restores dependencies.
- A short continuation document with the last verified editor revision and playtest start positions, exact commands, next priorities and evidence paths. Maintain it throughout work so an interruption cannot erase production context.

**Begin now.** Inspect the eight images and the machine, establish the isolated Unity project and start the airlock, exterior and core tests. Show me the game from the player's eyes. Keep improving the in-editor experience until the visual evidence supports the target.
