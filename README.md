# Timmy

2D demo made with Godot 4 + C#

**Version: 0.4.0** · Godot 4.8 (.NET) · C#

## Питч

**Питч (30 сек):** «Timmy — 2D-аркада в подземелье на Godot 4.8 (.NET): ведите героя
через ловушки, собирайте монеты и зелья, уклоняйтесь от шипов, кислоты и циклопов.
Уникальность: у стражей есть конус обзора — они бьют только спереди, а клавиша `E`
включает мультиплеер на двоих с репликацией позиции. Статус: играбельный билд 0.4.0,
Windows и Linux.»

**Core loop:** «двигайся → уклоняйся от ловушек и циклопов → собирай монеты и зелья →
доживи до конца уровня».

**USP:** конус обзора у стражей (`SightRange` / `FovDeg`) и двухигроковый мультиплеер
(`NetworkManager`, `MultiplayerSynchronizer`).

## Controls

| Action | Keys |
| --- | --- |
| Walk | `W` `A` `S` `D` |
| Run | `Shift` + `W` `A` `S` `D` |
| Pause / resume | `Esc` |
| Network action | `E` |

Movement is eight-directional (`Input.GetVector` normalizes diagonals). The animation is picked by the dominant axis: left/right uses `walk` with `FlipH` for left, down uses `walk_forward`, up uses `walk_backward`, and standing uses `idle`. Running reuses `walk` sped up through `SpeedScale`.

The camera follows the hero with exponential smoothing (`1 - exp(-k*delta)`, `CameraSmoothing = 8`), so the follow speed does not depend on the frame rate.

## World

The level is a dungeon built from a `TileMapLayer` with a `TileSet` physics layer on wall tiles. Chests and barrels (`StaticBody2D`) block movement, a crate (`RigidBody2D`) can be pushed around. Spikes (`Area2D`) deal 20 damage on touch, acid traps (`Scenes/AcidTrap.tscn`) deal 5 damage once and then disappear, cyclops guards (`CharacterBody2D` + `AttackZone`) deal 10 when you come close, and a patrolling cyclops walks its `Path2D` route back and forth. A cyclops guard only attacks inside a sight cone (`SightRange = 90`, `FovDeg = 90`): the hit lands when the player is in front of it, not behind its back. The guard turns toward the player while the player stays visible. After a hit the hero is briefly invulnerable (`TimmyPlayer.InvulnerabilityDuration`, 1 s by default), so the same hazard cannot land again during that window.

Pickups share one `PickupItem` script with an `ItemType` export: coins (+10 score), health potions (+20 HP), shields (+10), speed boosts (5 s). They float with a `Tween` and dissolve on pickup. A speed boost adds 50 to `TimmyPlayer.Speed` for 5 s and is cleared when it expires; the HUD shows `Speed: X.Xs` only while a boost is active.

The HUD (`UI.tscn`, `Control + CanvasLayer`) tracks health, shield and score through the player's `StatsChanged` signal; the bars are scaled to 100. The game starts in `MainMenu.tscn`; dying stores the final coin score in `GameStats.FinalScore`, opens `GameOver.tscn`, which shows it and offers Retry / Main Menu, driven by a `GameState` enum. `Esc` pauses and resumes the game through `PauseHandler`, which toggles `SceneTree.paused`; while paused a full-screen `PauseOverlay` is shown (it keeps processing input so `Esc` resumes).


## Multiplayer
Main menu has **Host** (port 7777) and **Join** (IP field, `127.0.0.1` by default). The server spawns a player for every peer through `MultiplayerSpawner`; each client owns its own player (`MultiplayerAuthority` = peer id) and only simulates it locally. Position, animation, frame and sprite flip are replicated with `MultiplayerSynchronizer`; `E` sends an `any_peer` RPC that the server validates against the sender id and answers with a broadcast. Level items (coins, pickups, traps) are per-peer and are not replicated — only players are.


Run two copies:

```bash
# copy 1
godot --path . res://MainScene.tscn   # then Host
# copy 2
godot --path . res://MainScene.tscn   # then Join -> 127.0.0.1
```

Headless check (two processes, prints `PROBE ...`):

```bash
godot --headless res://Tests/NetworkProbe.tscn -- --host
godot --headless res://Tests/NetworkProbe.tscn -- --join
```

## Measurements

`Tests/MovementProbe.cs` (run with `godot --headless res://Tests/MovementProbe.tscn`) checks the 2D maths:

| Check | Result |
| --- | --- |
| Speed, axis `move_right` | 160.0 px/s |
| Speed, diagonal `move_right` + `move_down` | 160.0 px/s |
| Distance over 1 s, axis / diagonal | 160.0 px / 160.0 px |
| Sight cone: behind the cyclops | `CanSee = false` |
| Sight cone: in front (50 px) | `CanSee = true` |
| Sight cone: in front, 140 px (out of range) | `CanSee = false` |
| Camera offset after 1 s, 30 FPS / 144 FPS | 0.102 px / 0.080 px |

## Requirements

- Godot **4.8** Mono/.NET build to open the project.
- Git LFS: textures are tracked through LFS (`.gitattributes`). After cloning,
  install Git LFS and run `git lfs pull`; otherwise the files come back as
  pointer stubs.

## Web export

`export_presets.cfg` has a **Web** preset (`build/web/index.html`), but exporting it is
blocked by the engine:

```
ERROR: Cannot export project with preset "Web" due to configuration errors:
Exporting to Web is currently not supported in Godot 4 when using C#/.NET.
```

Godot 4 .NET has no Web target — the Mono export templates ship no `web_release.zip`.
A Web build would require porting the game to GDScript (or Godot 3). The Windows and
Linux presets export normally.

## Running

Prebuilt Windows and Linux builds can be downloaded from the [Releases](../../releases) section.

## Versions

**0.4.0** — two-player multiplayer: host/join menu, server-side spawn, position synchronization, validated RPC.

**0.3.0** — sight cone for cyclops guards, smoothed camera, movement measurements.

**0.2.0** — solid world, enemies, pickups, HUD and game loop.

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
