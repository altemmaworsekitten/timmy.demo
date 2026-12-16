# Changelog

Все заметные изменения проекта. Формат основан на [Keep a Changelog](https://keepachangelog.com/ru/), версии — по [SemVer](https://semver.org/lang/ru/).

## [0.2.0] - 2026-12-16

### Добавлено

- Карта подземелья: TileMapLayer с TileSet, у тайлов стен настроен Physics Layer (герой не проходит сквозь стены).
- Имена 2D-физических слоёв в Project Settings: `walls` / `player` / `enemies` / `coins`.
- Твёрдые объекты: сундуки и бочки (`StaticBody2D`), толкаемый ящик (`RigidBody2D`, без гравитации).
- Здоровье героя: `MaxHealth`, `TakeDamage()`, `Die()`; шипы (`Area2D` + `BodyEntered`) наносят 20 урона.
- Группа `player` у героя для проверки в ловушках и HUD.
- Враги: неподвижные стражи (`CharacterBody2D` + дочерняя `AttackZone`, 10 урона) и патрульный на `Path2D/PathFollow2D` (туда-обратно, со своей зоной атаки).
- Универсальный `PickupItem` с `[Export] ItemType`: монеты (+10 счёт), зелья лечения (+20 HP), щиты (+10), ускорение (на 5 с); Tween-парение и растворение при подборе.
- HUD `UI.tscn`: `Control + CanvasLayer`, `TextureProgressBar` HP/щит, счёт монет; обновление по сигналу `StatsChanged`.
- Сенсорные стрелки `TouchScreenButton` (`ui_*`, `Passby Press`).
- Игровой цикл: `enum GameState`, главное меню `MainMenu.tscn` (Start game / Exit), экран `GameOver.tscn` (Retry / Main Menu); главная сцена проекта — меню. Смерть героя ведёт на экран поражения по сигналу `Died`.

## [0.1.0] - 2026-12-14

### Добавлено

- Ходьба в четырёх направлениях с выбором анимации: `walk`, `walk_forward`, `walk_backward`, `idle`.
- Бег по `Shift` с ускорением скорости и анимации (`RunMultiplier`, `SpeedScale`).
- Отражение спрайта (`FlipH`) при движении влево.
- `Camera2D` с Position Smoothing и коллизия игрока.
- Input Map: `move_*` и `run_*` на `WASD` и `Shift + WASD`.
