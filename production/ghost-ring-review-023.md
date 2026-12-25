# Ghost-ring review 023 — inhabited terrace continuity, architectural cage infill, spine equipment and validation grime channels

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This checkpoint continues the uncommitted post-review-022 iteration in four directions:

1. make the open ring cage read less like a bare rectangular scaffold;
2. make inhabited terraces longer, denser and more visibly lit without reverting to giant red LED slabs;
3. strengthen tank and spine equipment silhouettes at assembly scale;
4. repair the Unity/glTF validation material pipeline so albedo and metallic-roughness variation actually reach the imported shadergraph materials.

The authoritative exterior target remains `references/01-Ghost-Fleet.png`. This assembly is still a coarse validation proxy, not a production-final station master.

## Geometry changes

### Open-cage architectural infill

The open outer rim frame remains an open cage by design; it has not been reverted into a solid tire sidewall. This pass adds architectural content behind and within that cage:

- irregular secondary framing members;
- rear/backing panels and layered deck surfaces;
- cable-tray/service-run cues;
- sparse diagonal cage ties to break the security-grille regularity;
- denser inhabited facade fins and substrates.

The cage is therefore less empty in the reference-axis view, but it still reads too rectangular and too bright in closeups. The next pass should reduce beam dominance through asymmetry, darker material hierarchy and more occluding interior mass rather than simply adding more members.

### Terrace continuity and lighting

Terrace rows were changed from isolated short facade fragments into longer architectural runs:

- inner terrace substrate widened from approximately `4.75 m` to `7.50 m` tangentially;
- mid terrace substrate widened from approximately `5.65 m` to `9.20 m`;
- outer terrace substrate widened from approximately `4.95 m` to `8.00 m`;
- facade lattice rails, fins, small windows and strip-light lenses were spread across those wider substrates;
- strip-light lenses were thickened enough to remain watertight validation geometry while staying visually thin;
- staggered inner/mid/outer small warm windows remain separate prototype families, avoiding a single continuous emissive wall;
- warm point practicals were concentrated around inhabited ring stations rather than randomly distributed along the spine.

This improves the axis view: the upper-left and lower arcs now show more continuous inhabited shelves. However, at wide/hero scale the terraces still collapse into small yellow points and dark facade bands. They are not yet Reference-01's large, bright, layered city crescent.

### Tank and spine equipment

Ring-mounted tanks now have a more explicit support/manifold system:

- outer support frames around the primary vessels;
- separate thin contact cradle rails;
- cross beams and diagonal tube braces;
- hoop straps, rectangular service frames, manifolds and pipe bundles;
- auxiliary tanks, saddles and collars.

The manifold/support metal was shifted toward a bronze/oxidized equipment language. Spine tanks were enlarged slightly and their collars/domes adjusted so they read more like grouped pressure vessels in the lateral composition.

New larger proud service modules were added along the spine casing. They supplement the existing small access boxes, pipes, patch plates and tile field, giving the long casing a first layer of assembly-scale silhouette interruption. The spine still reads too smooth in the hero shot because most of this equipment remains shallow relative to the `5 m` casing radius.

## Unity/glTF material validation pipeline

### Correct shadergraph property names

The important pipeline bug fixed in this pass was property naming. glTFast/Unity shadergraph materials use glTF-style properties including:

- `baseColorFactor`;
- `baseColorTexture` / `baseColorTexture_ST`;
- `metallicRoughnessTexture` / `metallicRoughnessTexture_ST`;
- HDR `emissiveFactor`.

The validation tuner now writes those properties instead of relying only on Unity-style `_BaseColor`, `_Metallic`, `_Smoothness` and `_EmissionColor` names. This is why the current pass actually changes imported glTF materials rather than silently creating unused parameter variants.

### Procedural grime and paired MR masks

`ValidationProceduralAgingUtility.cs` now provides a more reusable validation-side aging path:

- dominant-axis planar UV fallback clones for meshes without authored UVs;
- authored UV preservation when `TEXCOORD_0` exists;
- 256×256 tileable grime textures built from warped tileable FBM noise;
- blotch/patch terms, multidirectional streaking, fine noise, sparse scratches and a slight warm/cool tint;
- paired channel-packed metallic-roughness grime masks assigned as `metallicRoughnessTexture` with matching `_ST` transforms.

The result is still preview aging, not production texturing. It lacks object-specific edge wear, rust flow direction, decals, ambient occlusion and consistent world-space texel density.

### Aging/material classes

Current validation profiles separate broad classes:

- heavy grime: armor/ivory/patch/plate/hull/cover;
- medium grime: spine/casing/tank/dome/collar;
- subtle grime: truss/frame/hoop/rib/facade substrate;
- subtle inhabited dust: habitat/terrace/deck/tower;
- excluded: windows, lights, status lenses, vegetation, park and green glass.

Tank equipment was moved toward lower metallic, lower smoothness, oxidized ochre/gold rather than polished copper. Small emissive details and terrace strip lights were boosted, while large architectural substrates/backings were deliberately restrained.

Latest Unity diagnostic count:

```text
tuned renderers=4989 slots=6042 material variants=590 aged meshes=1449 authored uv meshes=419
```

## Camera and lighting

The hero composition was reframed toward a more lateral three-ring view, then given additional axial obliquity so ring depth and inhabited inner faces remain visible. The reference-axis camera remains the closest current analogue to Reference-01.

Lighting changes in this pass were deliberately incremental:

- slightly raised dark ambient earthshine/fill;
- stronger interior practical illumination;
- stronger strip-light visibility;
- warm practicals concentrated at inhabited ring stations.

The resulting axis view is useful, but still too dark inside the inhabited layers compared with the reference. The hero view remains diagnostic rather than final cinematic lighting.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; every asset compiled under `--strict`; the script's watertight/non-manifold guard found no `WT` failure or nonzero `NM` count.

Current assembly compile:

```text
OK parts=10 insts=4979
```

Remaining assembly critique warnings:

```text
1  lint[WARN|CONTACT_CHECK_INCOMPLETE]
1141 lint[WARN|PART_INTERSECTION]
```

These remain documented/intentional hard-surface embedding at validation scale. They are not evidence of production-ready intersections; they mean this assembly cannot yet be treated as a clean final manufacturable/contact hierarchy.

Unity ghost-ring lookdev command completed with editor exit status `0` and wrote:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_tank_close.png`

## Visual assessment against Reference-01

Improvements visible in the current renders:

- the lateral hero view now clearly reads as three separated rings on a long spine;
- reference-axis armor is sunlit off-white/gray rather than blue plastic;
- open arcs contain more architectural mass and layered horizontal inhabited structure;
- terrace strips/windows are more continuous in the axis view;
- tank clusters now read as grouped ochre pressure vessels rather than isolated red beads;
- spine casing has visible banding, modules and tank clutter in closeup;
- armor/casing/tank surfaces show restrained procedural grime and roughness variation instead of perfectly clean flat color.

Candid remaining gaps:

1. The cage still dominates as thick rectangular scaffolding, especially in the tank closeup. Reference-01's exposed structure is denser, darker, more irregular and more occluded by interior mass.
2. The inhabited terraces remain too dim and fragmented in wide shots. They need broader continuous illuminated floor edges, more layered facade height variation and stronger warm interior spill.
3. The spine still reads as a large smooth pressure tube in the lateral hero view. Proud equipment exists but is too shallow and sparse; larger pump/power/radiator assemblies and pipe manifold clusters are needed.
4. Ring armor plates are still broad, regular tiles with procedurally square blotch artifacts. The grime pipeline is useful validation evidence but visually far from production wear.
5. Tank bodies are improved but still too pipe-like and segmented. The reference's gold/ochre vessels need more mass, rounded industrial end treatment, heavier support frames and less toy-like repetition.
6. End tapers/masts remain primitive-adjacent silhouettes despite plating and service details.
7. The assembly still lacks the reference's atmospheric scale cues: tiny maintenance lights, antennas, dangling cables, local damage, decals/markings and irregular silhouette breakage.
8. Intersections remain intentional validation embedding. They are acceptable for this proxy but must not be mistaken for final intersection-clean production modeling.

## Recommended next pass

Highest-value continuation order:

1. Break the cage grid with nonuniform bay spacing, missing/removed members and denser interior occlusion rather than adding more uniform beams.
2. Make terrace illumination read at wide scale: broader continuous warm floor-edge runs, more varied facade heights and controlled bloom/spill, while keeping segmented windows.
3. Add larger asymmetrical spine equipment clusters and pipe manifolds, especially near ring intersections.
4. Rework tank color/roughness and support silhouettes using the tank closeup as the main judge.
5. Introduce limited validation decals/markings or edge-wear masks only after the material pipeline is refactored into cleaner reusable classes.
