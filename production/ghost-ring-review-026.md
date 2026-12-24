# Ghost-ring review 026 — inhabited tower windows, organic vegetation clumps and balanced aging

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-025.md`. It targets the inhabited ring read rather than the spine:

1. larger habitat towers still read as blank boxes at close/assembly distance;
2. vegetation existed but was too dark, sparse and visibly cubic;
3. the first directional-grime experiment was too uniform and noisy instead of producing Reference-01-like stained off-white armor;
4. shadowed inhabited structure remained too close to pure black against the new Earth backdrop.

## Geometry changes

### Habitat tower windows

Added thin warm floor-window strips to the larger inner/mid/outer habitat tower families:

- inner radial faces, intended to be visible across the ring void;
- matching outer radial faces, because exterior validation cameras often see the opposite side;
- strip spacing follows approximate floor heights rather than the older broad continuous backing-light read.

The rotation arrays used by the tower families and all window strip instances were then refactored into reusable `_hab_inner_tower_rots`, `_hab_mid_tower_rots` and `_hab_outer_tower_rots` variables. This avoids carrying six to eight hand-duplicated copies of the same large arrays.

These windows are still very simple continuous dashes, not individual pane geometry. They improve scale only when the camera is close enough; at wide assembly distance they merge into the existing warm strip/window noise.

### Vegetation canopy form

Replaced the previous vegetation canopy boxes with overlapping low-poly scaled spheres/ellipsoids and enlarged the clumps by roughly 25%.

The result is still deliberately chunky assembly-scale proxy vegetation, not plant modeling. It removes the worst perfect-cube silhouette and gives the garden beds more organic canopy mass. Coverage remains too sparse and intermittent for Reference-01's lush green terrace crescents.

## Unity validation material/lighting changes

### Habitation and vegetation response

Added a distinct validation material branch for `assembly_hab_` architectural materials:

- raises value response instead of letting `darkivory` habitat masses fall into the generic dark-metal path;
- lowers metallic response and keeps a rough architectural surface;
- preserves per-renderer value variation.

Vegetation matching now includes the `_veg_` material names and uses a stronger green lift. Validation vegetation is still not emissive; it is simply less close to black.

### Armor aging balance

The prior grime experiment showed a cork/sandstone-like uniform speckle when inspected closely. The texture generation was therefore rebalanced:

- more elongated anisotropic streak noise;
- sparser blotch/patch thresholds;
- reduced high-frequency fine-noise contribution;
- warm rust tinting concentrated in streaked regions;
- heavy armor amplitude increased only after coverage became sparse, then settled at a moderate level;
- per-renderer armor value jitter narrowed so replacement panels remain off-white instead of many panels becoming dark tan.

A second important pipeline correction is that authored Sculta UVs are still counted, but the assembly-scale aging preview now consistently uses world-scale planar UV clones. The authored UV export path remains proven; however, its island texel density is not yet controlled enough for a uniform aging texture. The log now reports `authored uv source meshes` with a planar-aging override.

This is an improvement in maintainability and restraint, but it is still not the desired final rust/runoff system. At normal screenshot scale the armor reads mostly as warm off-white noise and panel mottling. It does not yet produce long directional rust tracks originating at seams, fasteners or damaged panel edges.

### Environmental fill

Added a weak blue directional earthshine uplight, raised the blue ambient floor slightly and reduced film grain. The goal was to keep shadowed cage/interior masses legible against the bright Earth without flattening the hard space contrast.

The fill helps, but the interior remains extremely dark in several closeups. The warm practicals still create localized orange pools rather than a convincing multi-source inhabited lighting environment.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; every asset compiled under `--strict`; the script's watertight/non-manifold guard found no `WT` failure or nonzero `NM` count.

Current assembly compile:

```text
OK parts=10 insts=5387
```

Current assembly critique warnings:

```text
1  lint[WARN|CONTACT_CHECK_INCOMPLETE]
1357 lint[WARN|PART_INTERSECTION]
```

The intersection count is lower than the previous documented `1405`, partly because ellipsoid canopy unions replaced some interpenetrating box clumps. These warnings remain intentional assembly-scale embedded hard-surface/proxy intersections, not contact-clean production geometry.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=5397 slots=6468 material variants=616 aged meshes=1968 authored uv source meshes=419 (planar aging override)
```

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_tank_close.png`

## Visual assessment against Reference-01

Improvements:

- habitat towers are no longer completely blank architectural boxes in closeups;
- tower-window scale is more plausible than the earlier broad glowing backing plates;
- vegetation now has uneven canopy-like silhouettes rather than perfect cubes;
- small green masses are visible in hero/axis views, though still sparse;
- armor is closer to off-white again instead of the intermediate over-dark sandstone experiment;
- blue environmental fill makes some shadowed structure easier to read against Earth.

Remaining major gaps:

1. Interior architecture is still very primitive: flat-sided blocks, little facade depth, sparse small windows and almost no balconies/rooftop machinery.
2. Vegetation coverage is still far too low; Reference-01 reads as layered green terraces, not isolated clumps.
3. The open cage remains visually dominant and often black/rectilinear. Interior city mass needs to occlude more of it.
4. Directional armor aging remains procedural mottling rather than credible rust tracks anchored to seams and damage.
5. Armor panels are still too smooth and continuous; chips, irregular replacements and edge wear are missing.
6. Earthshine helps but does not solve interior illumination. The warm practicals remain broad orange pools rather than dense window/city light.
7. Earth clouds remain broad procedural blobs with obvious scale/repetition issues.
8. Spine tanks/manifolds are improved but still far simpler than the reference's asymmetric clustered machinery.

## Recommended next pass

1. Add non-emissive facade fins, rooftop boxes, side-window strips and small balcony/awning masses to the tower/cluster families so they read architecturally even when unlit.
2. Increase vegetation coverage with secondary offset canopy clumps and denser garden-bed continuity; keep the organic ellipsoid language rather than returning to boxes.
3. Thin or visually darken selected internal lattice members while increasing city mass occlusion behind them.
4. Build a seam-aware runoff decal/mask system instead of relying only on tileable noise.
5. Refine Earth cloud coverage and consider a slight camera-roll/composition correction for the hero view.
