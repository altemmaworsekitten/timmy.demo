# Changelog

Все заметные изменения проекта. Формат основан на [Keep a Changelog](https://keepachangelog.com/ru/), версии — по [SemVer](https://semver.org/lang/ru/).

## [0.1.0] - 2026-12-14

### Добавлено

- Ходьба в четырёх направлениях с выбором анимации: `walk`, `walk_forward`, `walk_backward`, `idle`.
- Бег по `Shift` с ускорением скорости и анимации (`RunMultiplier`, `SpeedScale`).
- Отражение спрайта (`FlipH`) при движении влево.
- `Camera2D` с Position Smoothing и коллизия игрока.
- Input Map: `move_*` и `run_*` на `WASD` и `Shift + WASD`.
