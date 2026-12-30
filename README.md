# Arena Shooter with Dynamic Movement and Adaptive Scoring

A first-person arena shooter prototype built with Unity 6 and C#. It combines fast, skill-based movement with wave combat and a scoring system that rewards accuracy, movement variety, and sustained play.

## Project Overview

Players fight through a sequence of increasingly large enemy waves in a compact arena. Runs use randomized enemy spawns, health pickups, and a selectable difficulty. Combat is built around a pistol and shotgun, while movement options include sliding, dashing, double jumping, and bunny hopping.

Kills build a combo and contribute to a style rank from **D** to **SSS**. Score modifiers account for factors such as headshots, accuracy, kill streaks, movement state, weapon variety, and combo length. Taking damage can reduce the style meter; completing a wave or a full run without damage earns a bonus.

The game includes a main menu, pause and settings screens, wave HUD, run results, and a local top-ten leaderboard. Leaderboard entries are stored as JSON in Unity's persistent data path.

## Gameplay Systems

- **Movement:** Rigidbody-based first-person movement with air acceleration, air strafing, sliding, dashing, ground jumps, and a double jump.
- **Jump assistance:** Coyote time and jump buffering make jumps more forgiving and support consistent bunny hopping.
- **Slope handling:** Ground movement is projected onto walkable surfaces to keep movement predictable on slopes.
- **Weapons:** Pistol and shotgun use hitscan firing, magazine ammo, reload timers, and weapon switching.
- **Enemies:** Melee and ranged enemy types use navigation and difficulty-based behavior. Ranged enemies fire dodgeable projectiles and lead moving targets using a smoothed velocity estimate.
- **Waves and difficulty:** Enemy counts scale across waves, while difficulty also adjusts enemy behavior and scoring parameters.
- **Scoring and style:** Kill events feed combo scoring, performance tracking, a decaying style meter, and flawless-wave/run bonuses.
- **Data-driven setup:** Weapon and enemy tuning is stored in ScriptableObjects so values can be adjusted in the Unity Editor.
- **Local persistence:** The selected difficulty and game settings are saved locally; leaderboard scores are kept in a JSON file.

## Controls

| Action | Keyboard / mouse |
| --- | --- |
| Move | W, A, S, D |
| Look | Mouse |
| Fire | Left mouse button |
| Jump / double jump | Space |
| Dash | Left Shift |
| Slide | Left Control |
| Crouch | C |
| Reload | R |
| Switch weapon | Mouse wheel |
| Pause | Escape |

These are the default bindings in the Input System action asset. The project also defines gamepad bindings.

## Technical Notes

The movement controller separates ground, slope, air, slide, and dash behavior. In the air, acceleration is applied relative to the player's velocity in the requested direction, allowing well-timed strafing to build speed beyond the directional air-speed limit. Jump buffering and coyote time make that movement loop more reliable.

Ranged enemies estimate player velocity with exponential smoothing. When firing, they use projectile travel time to estimate where the player is likely to be, with difficulty settings affecting how quickly the estimate follows changes in movement.

Combat and scoring systems communicate through events. Weapon hits and kills update performance statistics, combos, score, and the style meter without requiring the HUD to own those systems' game logic.

## Key Code Areas

- `Assets/Scripts/PlayerMovement.cs` — ground and air movement, jump timing, sliding, dashing, and bunny-hop detection.
- `Assets/Scripts/WeaponController.cs` — hitscan firing, ammo, reloads, weapon switching, and kill events.
- `Assets/Scripts/WaveManager.cs` — wave countdowns, enemy and pickup spawning, and run completion.
- `Assets/Scripts/RangedEnemyController.cs` and `Assets/Scripts/TargetPredictor.cs` — ranged enemy navigation, strafing, projectile firing, and target leading.
- `Assets/Scripts/ComboTracker.cs`, `ScoreManager.cs`, and `StyleMeter.cs` — combo state, score calculation, bonuses, and rank changes.
- `Assets/Scripts/Leaderboard.cs` — local JSON leaderboard persistence.

## Project Structure

| Path | Contents |
| --- | --- |
| `Assets/Scripts/` | Player movement, weapons, enemies, waves, scoring, menus, HUD, and settings code |
| `Assets/Scenes/` | Main menu and arena scenes |
| `Assets/Scenes/Prefabs/` | Reusable player, enemy, weapon, pickup, projectile, and UI prefabs |
| `Assets/ScriptableObjects/` | Weapon and enemy configuration data |
| `Assets/Input/` | Unity Input System actions and generated C# wrapper |
| `Packages/` | Unity package manifest and lock file |
| `ProjectSettings/` | Unity project configuration and editor build scene list |

## Open in Unity

1. Open the project with Unity Editor **6000.3.9f1**.
2. Let Unity resolve the packages listed in `Packages/manifest.json`.
3. Open `Assets/Scenes/MainMenu.unity` and press **Play**.

The main menu and game scenes are included in the editor build settings. This repository does not include a packaged game build.

## Credits

The prototype sprites were generated with Google Gemini and are used as placeholders.
