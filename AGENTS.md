# Agent notes

- The user does not plan to make a game and only wants modeling work. Unreal Engine is not needed for the current goal; treat UE 5.9/Windows import as optional downstream validation only, not a requirement or reason to pause modeling.
- Use Sculta as the exclusive external modeling tool. Do not install or use Blender.
- After editing any `assets/sculta/*.sculta` source, run `tools/validate_sculta_assets.sh`; strict output must remain `WT=ok` and `NM=0`.
- Generated GLB/PNG/log artifacts belong in ignored `build/sculta/`; authoritative editable masters are the `.sculta` scripts.
- Commit coherent checkpoints locally when work is completed. Do not push unless the user explicitly says push/推送.
