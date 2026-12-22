# Agent notes

- The user temporarily does not want to install Unreal Engine. Continue UE-independent production work locally; treat UE 5.9/Windows import, PIE, rendering and packaging as a later acceptance phase.
- Use Sculta as the exclusive external modeling tool. Do not install or use Blender.
- After editing any `assets/sculta/*.sculta` source, run `tools/validate_sculta_assets.sh`; strict output must remain `WT=ok` and `NM=0`.
- Generated GLB/PNG/log artifacts belong in ignored `build/sculta/`; authoritative editable masters are the `.sculta` scripts.
- Commit coherent checkpoints locally when work is completed. Do not push unless the user explicitly says push/推送.
