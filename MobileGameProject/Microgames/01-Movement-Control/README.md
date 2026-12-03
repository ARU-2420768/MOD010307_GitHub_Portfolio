# Movement and Control

## Game Title

Slalom

## Overview

Slalom is a skiing microgame where the player must navigate through a continuous sequence of gates before the timer expires.

**Primary Technical Area:** Movement and Control

**Key Concepts:**

- Vectors
- Delta Time
- Arrays
- Methods
- Trigger Events
- Runtime Object Management
- Pointer / Touch Input & Steering (`Lerp`, `InverseLerp`, `MoveTowards`, `Clamp`)
- Parallel Arrays & Modulus Indexing
- Speed Progression & Feedback UI
- Medal Thresholds & Completion (`MedalThresholdsData`, `MedalManager`, `CalculateMedal()`, `CheckForCompletion()`)
- Profile-Driven Movement & Input Flags (`GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `InputMode`, `GameInformationDisplay`)

---

## How It Works

The game generates a sequence of ski gates using predefined positions stored in an array.

Gates move down the screen using `Vector3.down` and `Time.deltaTime`.

When a gate reaches the end of the play area, it is destroyed and replaced with a new gate, creating a continuous gameplay loop until the timer expires.

In `featureMovementControls`, `PlayerController` reads pointer/touch X position, converts it via `ScreenToWorldPoint`, maps it with `Mathf.InverseLerp` into steering input, and accelerates horizontally with `Mathf.MoveTowards` and `Mathf.Clamp` within `minX` and `maxX` while `session.isTimerStarted` is active. `SlalomGame` populates `Kitzbuhel_Gates` (`gatesPrefab` and `fastGatesPrefab`) alongside the 20-entry `Kitzbuhel` position array, parents spawned gates under `playArea`, and provides `ShowFeedback` and `UpdateProgress`. `MoveGates` clamps `game.gateMoveSpeed` between `gateMinMoveSpeed` and `gateMaxMoveSpeed`, scales speed on passed/fast gates (`gateSpeedIncrease`, `fastGateSpeedIncrease`), and updates score/progress/feedback on trigger entry, while `GateScript` resets `game.gateMoveSpeed` to `gateMinMoveSpeed` and shows feedback on left/right gate triggers, and `MicrogameSession` guards `playArea3D` with null checks.

In `featureProgression`, `PlayerController` also checks `Pointer.current.press.wasPressedThisFrame` and forwards the press to `game.OnPointerPressed()` (via the virtual method added to `MicrogameBehaviour`), while `SlalomGame` tracks `gatesCleared`, evaluates score against `MedalThresholdsData` (`bronze`, `silver`, `gold`) via `CalculateMedal()`, records medals with `MedalManager.Instance.AwardMedal(gameName, medal)`, and calls `Win()` in `CheckForCompletion()` once `gatesCleared >= Kitzbuhel_Gates.Length`.

In `featureGameConfiguration`, `PlayerController1` (`MicrogameCourse.Framework.PlayerController1`) introduces profile-driven configuration via `GameConfigurationData` (`inputProfile`, `movementProfile`, `medalThresholds`, `gameName`, `description`), `MovementProfileData` (`maxSpeed`, `acceleration`, `deceleration`, `useSmoothing`, `minX`, `maxX`, `minY`, `maxY`), `InputProfileData` (`supportedInputs`), and `[Flags]` `InputMode` (`None`, `Click`, `DoubleClick`, `Drag`, `DragRelease`, `TwoFingerDrag`, `TwoFingerTap`), interpolating X and Y smoothly with `Mathf.Lerp` toward pointer world coordinates clamped around `originalPosition` (`minX`/`maxX`/`minY`/`maxY`) while checking `Supports(InputMode)` (`HasFlag`) and `Pointer.current.press.wasPressedThisFrame` before calling `game?.OnPointerPressed()`; `GameInformationDisplay` also displays `gameConfig.gameName` and `gameConfig.description` on `Start()`.

---

## Architecture

```text
SlalomGame
    │
    ├── Create Gates
    │
    ▼
MoveGates
    │
    ▼
Gate Movement
    │
    ▼
RemoveGate
    │
    ▼
Destroy & Replace Gate

```text

Pointer / Touch Input + GameConfigurationData / InputProfileData / MovementProfileData
    │
    ├──▶ game?.OnPointerPressed() [MicrogameBehaviour virtual hook]
    ▼
PlayerController / PlayerController1 (Lerp / Steering & Clamped Bounds Movement)
    │
    ▼
SlalomGame + GameInformationDisplay (Spawn Initial & Replacement Gates + Score/Medals/Feedback/Info UI)
    │
    ├──▶ MoveGates (Downward Movement, Speed Scaling & Gate Pass Logic)
    ├──▶ GateScript (Left/Right/Centre Trigger Feedback & Speed Reset)
    └──▶ RemoveGate (Destroy Gate & Call SlalomGame.CreateNewGate)

---

## Student-Authored Evidence (LO3)

| Script | Purpose |
|----------|-----------|
| SlalomGame.cs | Gate generation and game flow (plus medal evaluation and win completion in featureProgression) |
| MoveGates.cs | Gate movement (plus speed scaling/clamping and trigger feedback) |
| RemoveGate.cs | Gate destruction and replacement |
| GateScript.cs | Gate behaviour and visual feedback (plus speed reset on left/right trigger in featureMovementControls) |
| PlayerController.cs | Pointer/touch steering and clamped horizontal movement (added in featureMovementControls), and OnPointerPressed() forwarding (added in featureProgression) |
| PlayerController1.cs | Profile-driven pointer movement with `Mathf.Lerp` and clamped X/Y bounds (`MovementProfileData`), `InputMode` flag checks (`Supports`), and `OnPointerPressed()` forwarding (added in featureGameConfiguration) |
| SlalomPlayer.cs | Player visual colour setup (OnValidate) |

---

## Programming Concepts

| Concept | Use | Link to code | 
|----------|-----------|-----------|
| Vectors | Gate position | (
