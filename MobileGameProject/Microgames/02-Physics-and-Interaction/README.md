
# Physics and Interaction

## Game Title

_Add your Physics and Interaction microgame title (e.g., Ski Jump or Curling)_

## Overview

This microgame area covers **Physics and Interaction**: physics-driven mechanics using forces, velocity, gravity, collisions, triggers, and game state integration within the shared Unity framework (`MicrogameBehaviour`, `MicrogameSession`, `SceneNavigator`, `GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `MedalThresholdsData`, and `MedalManager`).

**Primary Technical Area:** Physics and Interaction

**Key Concepts:**

- Forces, Impulse & Velocity (`Rigidbody` / `Rigidbody2D`, `AddForce`, `linearVelocity`, `Time.fixedDeltaTime`, `FixedUpdate`)
- Gravity, Collisions & Triggers (`OnCollisionEnter` / `OnCollisionEnter2D`, `OnTriggerEnter` / `OnTriggerEnter2D`, `playArea` / `playArea3D`)
- Configuration & Progression Integration (`GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `InputMode`, `MedalThresholdsData`, `MedalManager`, `Win()` / `Lose()`)

---

## How It Works

_Describe how your physics microgame operates across setup, active play, scoring/medals, and win/lose states._

- **Session & Scene Setup:** Connects with `SceneNavigator` (such as `OpenSkiJumpGame()` for `"SkiJump"` or `OpenCurlingGame()` for `"Curling"`), `MicrogameSession` countdown/phase flow (`Ready` -> `Playing` -> `Result`), optional `playArea` / `playArea3D` activation, and `GameConfigurationData` / `MedalThresholdsData`.
- **Physics & Input:** Applies forces, impulses, or velocity changes in response to player/pointer input and physics constraints (`FixedUpdate` / `Update`, `Time.fixedDeltaTime` / `Time.deltaTime`).
- **Interactions, Medals & Outcomes:** Uses collision or trigger callbacks to detect impacts, targets, or boundaries, updates progress/feedback UI, evaluates score against `MedalThresholdsData` via `MedalManager`, and calls `Win()` or `Lose()`.

---

## Architecture

```text
Player / Pointer Input + GameConfigurationData / MovementProfileData
    │
    ▼
Physics Controller (Forces / Velocity / Gravity / FixedUpdate)
    │
    ▼
Collisions & Triggers (2D / 3D Physics & Session Bounds)
    │
    ▼
Microgame Logic & Progression (Score / MedalThresholdsData / MedalManager -> Win / Lose)
