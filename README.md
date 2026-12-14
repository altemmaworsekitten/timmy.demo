# Timmy

2D demo made with Godot 4 + C#

**Version: 0.1.0** · Godot 4.8 (.NET) · C#

## Controls

| Action | Keys |
| --- | --- |
| Walk | `W` `A` `S` `D` |
| Run | `Shift` + `W` `A` `S` `D` |

Movement is eight-directional (`Input.GetVector` normalizes diagonals). The animation is picked by the dominant axis: left/right uses `walk` with `FlipH` for left, down uses `walk_forward`, up uses `walk_backward`, and standing uses `idle`. Running reuses `walk` sped up through `SpeedScale`.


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
