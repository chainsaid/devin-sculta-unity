# Machine scan — Deep Orbit production start

Date: 2026-12-22
Repository revision when scanned: `38a0cf2` (`Adapt prompt for a Sculta-only asset pipeline`)

## Actual local machine

| Item | Observed value |
|---|---|
| Host machine | macOS system, model identifier `Mac16,10` |
| OS | macOS 27.3, build `26C62` |
| CPU architecture | `arm64` |
| CPU cores | 10 logical / 10 physical |
| RAM | 17,179,869,184 bytes (16 GiB) |
| GPU | Apple M4 integrated GPU, 10 cores, Metal 4 |
| Main display | Mi Monitor, 3440×1440 physical, 100 Hz, UI scaling 1720×720 |
| Project volume | `/Volumes/SSD`, 829 GiB total, 326 GiB available at scan time |
| Node | v26.15.1 at `/opt/homebrew/bin/node` |
| Rust/Cargo | cargo 1.100.1 at `/opt/homebrew/bin/cargo` |
| Sculta CLI | `sculta 0.4.7` at `/Volumes/SSD/zhaozhenlong/.local/bin/sculta` |

## Unreal/Windows target status

The Deep Orbit prompt targets **Windows + Unreal Engine 5.9**. This machine is macOS and currently has no detectable local Epic/UE installation at:

- `/Users/Shared/Epic Games`
- `/Applications/Epic Games Launcher.app`
- `~/Library/Application Support/Epic`

Consequences:

1. UE editor verification, PIE visual review, hardware ray tracing checks, Windows packaging, and final gameplay acceptance cannot truthfully be performed on this machine.
2. The correct execution route is to use a real Windows machine with UE 5.9 installed, or a controlled remote Windows workstation, when UE work begins.
3. In the meantime, the prompt explicitly allows independent work to continue: reference analysis, original asset production, sound planning, modular construction standards, and pipeline calibration preparation.

## Non-blocking work now in progress locally

- Sculta-only hard-surface asset prototyping.
- Parametric modular construction standards.
- Reference-image shot breakdowns.
- Export/import calibration assets and measured-dimension records.
- Production continuation documentation.

## Important calibration note

The current Sculta CLI reports version `0.4.7`, while the earlier installation smoke test also reported `sculta 0.7`; treat `0.7` as the release series and `0.4.7` as the CLI-reported semantic version unless upstream documentation says otherwise. All generated meshes must still satisfy the strict contract: `WT=ok`, `NM=0`, no unexpected boundary edges.
