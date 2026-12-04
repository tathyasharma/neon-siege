# Neon Siege

A top-down twin-stick arena shooter built in **Unity 6 with C#**. You survive endless waves of enemies, and chaining kills builds a score multiplier.

The whole game is built in code: sprites are generated at runtime, and the scene is put together by a bootstrap script. Clone the repo, open it in Unity, press Play, and it runs. You don't need any art assets, prefabs or hand-edited scene files.

## Controls

| Action | Keyboard and mouse | Gamepad |
|---|---|---|
| Move | WASD or arrow keys | Left stick |
| Aim | Mouse | |
| Shoot | Hold left click | Right trigger |
| Dash (brief invulnerability) | Space | South button |
| Pause | Esc or P | |
| Start / restart | Enter or R | Start |

## Gameplay

- **4 enemy types, each with its own behaviour**
  - **Chaser:** swarms straight at you, with a wobble so a group doesn't move in one line.
  - **Dasher:** a small state machine (approach, wind up, lunge, recover). The wind-up is a visible telegraph, so you can learn to sidestep it.
  - **Shooter:** keeps a medium distance, strafes around you and fires a 3-bullet spread.
  - **Tank:** slow and tough. It splits into three Chasers when destroyed.
- **Wave director:** every wave gets a threat budget and spends it on the enemies unlocked so far. Difficulty scales with budget, spawn rate and enemy speed, and each of these is capped so late waves stay readable.
- **Combo system:** kills inside a 2.5 second window raise the multiplier (up to x8). Getting hit resets it.
- **Game feel:** trauma-based screen shake, a hit flash, particle bursts, spawn telegraphs and i-frames after a hit.
- High score is saved with PlayerPrefs.

## How to run

1. Install **Unity 6** (6000.0 LTS or newer) through Unity Hub.
2. In Unity Hub, click **Add, then Add project from disk**, and select this folder.
3. Open the project. If Unity asks whether to enable the new Input System backends, either answer works, because the input code supports both.
4. Press **Play** in any scene. `GameBootstrap` builds the game automatically.

**Running the tests:** go to **Window, then General, then Test Runner, then EditMode, then Run All**.

## Architecture

```
Assets/Scripts
  Logic/      Pure C# with no UnityEngine reference (own assembly, unit tested)
              ScoreSystem.cs   combo and multiplier rules
              WaveDirector.cs  budget-based wave composition, seeded RNG
  Core/       GameManager (state machine and services), GameBootstrap,
              ComponentPool<T>, SpriteFactory, InputReader, CameraShake, Arena
  Gameplay/   Player, Bullet, Health, Debris, SpawnMarker, WaveSpawner, HealthPickup
  Enemies/    Enemy (abstract base), Chaser, Dasher, Shooter, Tank, EnemyFactory
  UI/         Hud (IMGUI)
Assets/Tests/EditMode   16 NUnit tests for Logic
```

### Design decisions

- **Rules are separated from the engine.** Scoring and wave composition live in a plain C# assembly (`noEngineReferences: true`). They can be unit tested in milliseconds without entering Play mode, and the same seed always produces the same waves, which makes balancing reproducible.
- **Object pooling.** Bullets and particles are reused through a generic `ComponentPool<T>` instead of calling `Instantiate` and `Destroy` many times a second. This avoids garbage collection spikes during heavy fights.
- **One health component for everything.** Bullets and contact damage only interact with `Health` and a `Team` value. They never need to know which kind of entity they hit, so adding a new enemy type doesn't require changes to bullet code.
- **Inheritance for enemy behaviour.** `Enemy` handles health, hit flash, contact damage, separation steering and death. Each subclass only overrides `Think()` to decide how it moves and shoots.
- **Trigger-only physics.** Entities use dynamic `Rigidbody2D` bodies with zero gravity, trigger colliders and `MovePosition`. This gives full control over movement while still getting reliable overlap events.
- **Input abstraction.** `InputReader` compiles against either the new Input System package or the legacy Input Manager, depending on project settings.
- **Trauma-based camera shake.** Events add trauma between 0 and 1, and shake strength is trauma squared, smoothed with Perlin noise. Small hits feel subtle and big hits feel heavy.

## Ideas for next steps

- A spatial hash grid for separation steering. The current approach is O(n²), which is fine at this enemy count.
- A boss every 10 waves.
- Audio and post-processing bloom (URP).
- A WebGL build so the game can be played in the browser.

## Author

Tathya Sharma, B.Tech CSE, Mahindra University
