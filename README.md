# Timmy

2D demo made with Godot 4 + C#

**Version: 0.2.0** · Godot 4.8 (.NET) · C#

## Controls

| Action | Keys |
| --- | --- |
| Walk | `W` `A` `S` `D` |
| Run | `Shift` + `W` `A` `S` `D` |
| Pause / resume | `Esc` |

Movement is eight-directional (`Input.GetVector` normalizes diagonals). The animation is picked by the dominant axis: left/right uses `walk` with `FlipH` for left, down uses `walk_forward`, up uses `walk_backward`, and standing uses `idle`. Running reuses `walk` sped up through `SpeedScale`.

## World

The level is a dungeon built from a `TileMapLayer` with a `TileSet` physics layer on wall tiles. Chests and barrels (`StaticBody2D`) block movement, a crate (`RigidBody2D`) can be pushed around. Spikes (`Area2D`) deal 20 damage on touch, acid traps (`Scenes/AcidTrap.tscn`) deal 5 damage once and then disappear, cyclops guards (`CharacterBody2D` + `AttackZone`) deal 10 when you come close, and a patrolling cyclops walks its `Path2D` route back and forth. After a hit the hero is briefly invulnerable (`TimmyPlayer.InvulnerabilityDuration`, 1 s by default), so the same hazard cannot land again during that window.

Pickups share one `PickupItem` script with an `ItemType` export: coins (+10 score), health potions (+20 HP), shields (+10), speed boosts (5 s). They float with a `Tween` and dissolve on pickup. A speed boost adds 50 to `TimmyPlayer.Speed` for 5 s and is cleared when it expires; the HUD shows `Speed: X.Xs` only while a boost is active.

The HUD (`UI.tscn`, `Control + CanvasLayer`) tracks health, shield and score through the player's `StatsChanged` signal; the bars are scaled to 100. The game starts in `MainMenu.tscn`; dying stores the final coin score in `GameStats.FinalScore`, opens `GameOver.tscn`, which shows it and offers Retry / Main Menu, driven by a `GameState` enum. `Esc` pauses and resumes the game through `PauseHandler`, which toggles `SceneTree.paused`; while paused a full-screen `PauseOverlay` is shown (it keeps processing input so `Esc` resumes).


## Running

Prebuilt Windows and Linux builds can be downloaded from the [Releases](../../releases) section.

## Versions

Format: `MAJOR.MINOR.PATCH` ([SemVer](https://semver.org/)), `0.x.y` while the project is in development.

- **Source of truth** is `application/config/version` in `project.godot`.
- Every release is tagged `vX.Y.Z` in git and recorded in `CHANGELOG.md`.
- `MINOR` +1: a new mechanic or feature (running, camera, map).
- `PATCH` +1: fixes and small changes.
- `MAJOR` +1: a finished, playable build of the game

## License
- Code (`Scripts/`, `*.csproj`, `project.godot`): MIT (`LICENSE`), copyright 2026 altemmaworsekitten
- Art and scenes (`Assets/`, `Scenes/`): CC BY 4.0 (`LICENSE-ART.md`)
- Engine: Godot 4.8 — MIT (https://godotengine.org/license)
