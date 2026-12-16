# Changelog

All notable changes to this project. The format is based on [Keep a Changelog](https://keepachangelog.com/en/), and this project adheres to [Semantic Versioning](https://semver.org/).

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
