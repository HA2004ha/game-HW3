# Chicken Storm — Game Design HW3 (multi-stage Chicken Invaders clone)

IUST, Game Design, term 1404-1405. Hossein Askari — 401521426.

A vertical top-down 2D shooter built in Unity 6000.6.3f1 with three stages
(Farm Fields, Asteroid Belt, Deep Void), 22 rounds, stage bosses driven by a
3-phase finite state machine, ScriptableObject data tables, JSON save/load in
`Application.persistentDataPath`, object pooling for every spawned entity and
the New Input System.

## Run

Open the project in Unity **6000.6.3f1** and play `Assets/Scenes/MainMenu.unity`,
or run the Linux player from `Build/Linux/ChickenStorm`.

Everything in the game (sprites, sounds, prefabs, scenes, data assets) is
generated from code: menu **ChickenStorm → Setup Project (everything)**
rebuilds the full content set from scratch.

## Controls

| Action | Keys |
| --- | --- |
| Move ship | WASD / arrows |
| Primary fire (hold) | Space / left mouse |
| Super missile bomb | X / right mouse |
| Pause | Esc / P |

## Structure

- `Assets/Scripts/Runtime` — game code (`Core`, `Data`, `Player`, `Enemies`, `World`, `Fx`, `Audio`, `UI`, `Input`)
- `Assets/Scripts/.../Data` — `LevelDataSO`, `WaveDataSO`, `WeaponDataSO`
- `Assets/Data` — the generated content tables (3 levels, 22 waves, 3 weapons)
- `Assets/Editor` — the procedural asset/scene generators and the build pipeline
- `Assets/Tests` — EditMode + PlayMode end-to-end tests

`Library`, `Temp`, `Logs`, `UserSettings` and `Build` are git-ignored;
clone, open in the matching Unity version and it plays.

## Repository

<https://github.com/HA2004ha/game-HW3>
