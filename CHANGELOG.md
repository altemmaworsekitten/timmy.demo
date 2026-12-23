# Changelog

All notable changes to this project. The format is based on [Keep a Changelog](https://keepachangelog.com/en/), and this project adheres to [Semantic Versioning](https://semver.org/).

## [Unreleased]

### Added

- Acid traps: `Scenes/AcidTrap.tscn` + `Scripts/AcidTrap.cs`, an `Area2D` hazard that deals 5 damage on contact, triggers only once and then disappears; three traps are placed in the level.
- Player invulnerability: `TimmyPlayer.TakeDamage()` ignores damage during a short window after a hit (`InvulnerabilityDuration`, 1 s by default), tracked by `IsInvulnerable`.
- Speed-boost timer: `TimmyPlayer.SpeedBoostRemaining` counts down the active boost and the HUD (`UI.tscn` + `Hud.cs`) shows `Speed: X.Xs` only while a boost is active.
- Game Over score: the final coin score is stored in `GameStats.FinalScore` on death and displayed by `GameOver.tscn` / `GameOver.cs`.
- Pause: `Scripts/PauseHandler.cs` toggles `SceneTree.paused` with `Esc` and shows/hides the `PauseOverlay` pause UI in `UI.tscn`.

## [0.4.0] - 2026-12-23

### Added

- Multiplayer: `NetworkManager` autoload with `HostGame`/`JoinGame` (ENet, port 7777) and server-side spawning through `MultiplayerSpawner`; `NetworkLevel` wires the level's `Players` container.
- `Scenes/Player.tscn` — a replicated player scene with `MultiplayerSynchronizer` for position; the level no longer hard-codes `Timmy_player`.
- Per-client authority: each peer simulates only its own player (`IsLocal`), camera is enabled only for the local player, hazards/pickups affect the local player only.
- `NetworkAction` RPC (`any_peer`, reliable) with a server-side sender-id check and a `ServerBroadcast` reply.
- Main menu: Host / Join buttons and an IP field; Start game now starts a single-player session.
- `Tests/NetworkProbe.cs` — two-process headless test (spawn, position sync both ways, RPC, disconnect).
- Measurements and network probes are now C# (`Tests/MovementProbe.cs` replaces the GDScript probe).

## [0.3.0] - 2026-12-23

### Added

- Sight cone for cyclops guards: `EnemyStanding.CanSee()` only attacks when the player is inside the cone (`SightRange = 90`, `FovDeg = 90`), checked with `dot(forward, dir) >= cos(fov/2)`; the guard turns toward the player while the player is visible.
- Smoothed camera: `TimmyPlayer.CameraSmoothing` (default 8) follows with `1 - exp(-k*delta)`, so the follow speed does not depend on the frame rate.
- Measurements: `Tests/movement_probe.gd` (headless) prints diagonal/axis distance, cone checks and camera offset at 30/144 FPS; results are in the README.

## [0.2.0] - 2026-12-16

### Added

- Dungeon map: a `TileMapLayer` with a `TileSet` whose wall tiles have a Physics Layer (the hero no longer walks through walls).
- Named 2D physics layers in Project Settings: `walls` / `player` / `enemies` / `coins`.
- Solid objects: chests and barrels (`StaticBody2D`), a pushable crate (`RigidBody2D`, no gravity).
- Hero health: `MaxHealth`, `TakeDamage()`, `Die()`; spikes (`Area2D` + `BodyEntered`) deal 20 damage.
- A `player` group on the hero, used by traps and the HUD.
- Enemies: standing cyclops guards (`CharacterBody2D` + child `AttackZone`, 10 damage) and a patrolling cyclops on `Path2D/PathFollow2D` (back and forth, with its own attack zone).
- A universal `PickupItem` with an `[Export] ItemType`: coins (+10 score), health potions (+20 HP), shields (+10), speed boosts (5 s); floating and dissolve animations via `Tween`.
- HUD `UI.tscn`: `Control + CanvasLayer`, HP/shield `TextureProgressBar`, coin score; refreshed through the `StatsChanged` signal.
- Game loop: a `GameState` enum, a main menu `MainMenu.tscn` (Start game / Exit), a `GameOver.tscn` screen (Retry / Main Menu); the project's main scene is now the menu. The hero's death opens the defeat screen through the `Died` signal.

## [0.1.0] - 2026-12-14

### Added

- Four-directional walking with animation selection: `walk`, `walk_forward`, `walk_backward`, `idle`.
- Running with `Shift` (faster speed and animation via `RunMultiplier`, `SpeedScale`).
- Sprite mirroring (`FlipH`) when moving left.
- `Camera2D` with position smoothing and player collision.
- Input Map: `move_*` and `run_*` bound to `WASD` and `Shift + WASD`.
