# Sculta production pipeline — local rules

These rules implement the Sculta-only asset pipeline required by `DeepOrbit-Prompt.md` while Unity/Windows validation is deferred.

## Directory layout

- `assets/sculta/` — editable Sculta-Pipe source scripts. These are the authoritative masters for original hard-surface geometry.
- `build/sculta/` — generated GLB/PNG/SVG/inspection output. This directory is disposable and ignored by git.
- `production/` — machine scans, reference breakdowns, continuation notes, asset review records.

## Authoring rules

1. Work in meters, Z-up.
2. Keep scripts parametric: dimensions, clearances, repeating counts, rail diameters and material names should be named scalars near the top.
3. Every functional moving part must be a separate named part: door leaves, handles, cartridges, drone hatch, limbs, clamps. Do not boolean-merge parts merely to preview them together.
4. Prefix cutters and temporary construction meshes with `_` so they do not enter exported scenes.
5. Use physically meaningful dimensions from `production/reference-breakdown.md`; avoid arbitrary mechanical clutter.
6. Sculta materials are for preview/identification only. Final appearance is Unity materials, decals, wear masks and lighting.
7. Before mass production for Unity, the calibration assembly and these prototypes must be imported into the target Unity 6000.6.0f1 project and checked for units, axes, winding, normals, material slots, hierarchy, collision and close-up shading.

## Export/verification rules

Use strict evaluation and scene export:

```bash
sculta eval --strict --critique --scene \
  --out build/sculta/<name>.glb \
  --render build/sculta/<name>.png \
  assets/sculta/<name>.sculta
```

Acceptance before handoff to Unity:

- `WT=ok`
- `NM=0`
- no lint/critique failure that indicates non-manifold or accidental geometry
- expected real-world dimensions visible in the bounding box
- multi-part GLB preserves independently movable nodes and material slots
- PNG preview inspected visually, not merely generated

## Naming

Use stable snake-case asset names:

- `airlock_pressure_door`
- `cryo_pod`
- `data_core_rack`
- `docking_tunnel_ring`
- `eva_service_platform`
- `recovery_drone`
- `unity_calibration_assembly`

Versions belong in git history, not file names. Variants should be controlled by parameters or clearly named separate scripts.
