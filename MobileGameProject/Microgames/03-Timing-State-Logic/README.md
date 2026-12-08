# Timing, State and Logic

## Game Title

Shooting (initial prototype in `featureProgression` / `featureGameConfiguration`)

## Overview

This microgame area covers **Timing, State and Logic**: timing, sequencing, changing game states, rules, success/failure conditions, and reaction-based gameplay within the shared Unity framework.

**Primary Technical Area:** Timing, State and Logic

**Key Concepts:**

- Microgame Lifecycle & Session States (`MicrogameBehaviour`, `MicrogameSession` phases: `Ready`, `Playing`, `Result`, `IsRunning`, `Begin()`, `End()`, `Win()`, `Lose()`)
- Pointer Press Input Hook (`OnPointerPressed()`, `Pointer.current.press.wasPressedThisFrame`, `InputMode.Click`)
- Medal Threshold Evaluation & Progression (`MedalThresholdsData`, `MedalManager.Instance.AwardMedal`, `CalculateMedal()`, `CheckForCompletion()`)
- UI Feedback & Progress Updates (`ShowFeedback()`, `UpdateProgress()`, `progressText`, `feedbackText`)

---

## How It Works

### Initial `ShootingGame` Prototype (`ShootingGame.cs`)

- Inherits from `MicrogameBehaviour` (`MicrogameCourse.Microgames`) and holds references to `gameName` (`"Shooting"`), `thresholds` (`MedalThresholdsData`), UI elements (`playArea`, `target`, `targetImage`, `progressText`, `feedbackText`, `playArea3D`), and `score`.
- In `Awake()`, caches `Camera.main` and currently sets `score = 5`.
- Overrides `OnPointerPressed()` to invoke `ShotFired()`, which displays `"Shots Completed"` via `ShowFeedback(...)`, updates `progressText` via `UpdateProgress()` (`"Shots Success: {score} / Bronze 2 / Silver 4 / Gold 5"`), and runs `CheckForCompletion()`.
- `CheckForCompletion()` checks if `MedalManager.Instance` is null (logging a message directing the user to start from the main menu if missing), evaluates `score` against `thresholds.gold`, `thresholds.silver`, and `thresholds.bronze` in `CalculateMedal()`, awards the resulting `MedalType` via `MedalManager.Instance.AwardMedal(gameName, medal)`, and calls `Win()`.

### Framework Timing & State Context (`MicrogameSession.cs`, `MicrogameBehaviour.cs`, `SceneNavigator.cs`)

- `MicrogameSession` manages countdown sequencing (`"3"`, `"2"`, `"1"`, `"GO!!!"` over `durationCountdownStep`), `remainingSeconds` countdowns (`durationSeconds`), `isTimerStarted`, and phase transitions (`Ready` -> `Playing` -> `Result`) leading to `Finish(won)`.
- `SceneNavigator` exposes `OpenShootingGame()` loading the `"Shooting"` scene.

---

## Architecture

```text
Pointer Press / InputMode.Click (PlayerController / PlayerController1)
    │
    ▼
ShootingGame.OnPointerPressed() [MicrogameBehaviour override]
    │
    ▼
ShotFired()
    ├──▶ ShowFeedback("Shots Completed", Color.green)
    ├──▶ UpdateProgress()
    └──▶ CheckForCompletion()
            ├──▶ CalculateMedal() against MedalThresholdsData
            ├──▶ MedalManager.Instance.AwardMedal(gameName, medal)
            └──▶ Win() -> MicrogameSession.Finish(true)
