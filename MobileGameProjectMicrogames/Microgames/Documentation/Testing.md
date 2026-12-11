# Testing and Debugging

## Overview

This document outlines the automated unit tests, manual play/editor verification, debugging practices, and known issues across `MobileGameProject` (Unity 6.3, C#), supporting **LO4 – Testing, Debugging and Iterative Development**.

---

## Automated Unit Tests (`Assets/Tests/Editmode/Unit/`)

NUnit EditMode test suites were added in `featureUnitTesting` to verify core framework types, flag combinations, and movement/clamping maths without requiring a full play-mode scene run.

| Test Suite | File | What It Verifies |
|---|---|---|
| `InputProfileTests` | `Assets/Tests/Editmode/Unit/InputProfileTests.cs` | Bitwise `[Flags]` behaviour on `InputMode` (`None`, `Click`, `DoubleClick`, `Drag`, `DragRelease`, `TwoFingerDrag`, `TwoFingerTap`), single vs. combined flags (`HasFlag`), flag isolation, and game profile combinations (such as Slalom `Drag`, Shooting `Click \| Drag`, Curling `Drag \| DragRelease`, and two-finger mobile inputs). |
| `MedalTests` | `Assets/Tests/Editmode/Unit/MedalTests.cs` | `MedalType` enum values and ordering (`Gold = 3 > Silver = 2 > Bronze = 1 > Unranked = 0`), enum count (`4`), equality/inequality checks, and presence of all four medal values. |
| `MovementProfileTests` | `Assets/Tests/Editmode/Unit/MovementProfileTests.cs` | `Mathf.Clamp` behaviour at min, max, and in-range values for X and Y, relative min/max bound calculation (`originalPosition.x + minX/maxX`, `originalPosition.y + minY/maxY`), horizontal/vertical axis locking (`min`/`max` equal to `0f`), and positive acceleration / ordered bound checks. |

---

## Manual & Play-Mode Verification

### Framework & Navigation
- **`MicrogameSession`:** Verify `Ready` -> `Playing` -> `Result` phase transitions, countdown text sequence (`"3"`, `"2"`, `"1"`, `"GO!!!"`), timer expiry (`Finish(false)`), win completion (`Finish(true)`), and `playArea` / `playArea3D` activation and null guards.
- **`SceneNavigator` & `GameInformationDisplay`:** Verify scene loading from `MainMenu` (`Slalom`, `Shooting`, `SkiJump`, `Curling`, `PracticeTap`) and `gameHeadingText` / `gameReadyText` binding from `GameConfigurationData`.
- **`MedalManager` & `MainMenuController`:** Verify `DontDestroyOnLoad` singleton persistence, `AwardMedal` preventing medal downgrades (`GetMedal(eventName) > medal`), and `MainMenuController` updating medal images and labels (`1`, `2`, `3`, `U`).

### Microgames
- **Slalom (`Microgames/01-Movement-Control/README.md`):** Verify initial gate spawning, downward movement via `Vector3.down` and `Time.deltaTime`, gate destruction/replacement, `PlayerController` profile-driven movement (`Mathf.Lerp` + clamped X/Y bounds + `InputMode` checks + `OnPointerPressed()`), gate speed scaling/reset, score/progress/feedback UI, and medal/win completion.
- **Shooting (`Microgames/03-Timing-State-Logic/README.md`):** Verify `OnPointerPressed()` -> `ShotFired()`, progress/feedback UI updates, `CalculateMedal()`, `MedalManager.Instance.AwardMedal(...)`, and `Win()`.

---

## Known Issues & Follow-Up Actions

- **`SlalomGame.CreateNewGate()`:** Spawning lines inside `CreateNewGate()` are currently commented out, `Kitzbuhel_Gates` is hardcoded to 3 elements in `Awake()`, and `InitialiseFirstNewGates()` loops `i < 2`.
- **`MoveGates` & `GateScript`:** `OnTriggerEnter2D` does not yet filter by player collider, `MoveGates` switches on `gameObject.name` (including `(Clone)`) and increments `game.score` directly on `SGate_Fast(Clone)` without calling `GatePassed()` or `CheckForCompletion()`, and `RemoveGate.Start()` contains an unused `BoxCollider2D` local variable.
- **`PlayerController` & `MovementProfileData`:** `HandleMovement()` accesses `gameConfigData.movementProfile` and `mainCamera` without null checks, `deceleration` and `useSmoothing` on `MovementProfileData` are not yet applied, and non-click `InputMode` handlers (`HandleDoubleClick`, `HandleDrag`, `HandleDragAndRelease`, `HandleTwoFingerTap`, `HandleTwoFingerDrag`) are currently stubbed.
- **`GameInformationDisplay` & `CalculateMedal()`:** `GameInformationDisplay.Start()` does not null-check `gameConfig` or TMP references, and `CalculateMedal()` in `SlalomGame` and `ShootingGame` does not null-check `thresholds`.
- **Progression Persistence & Replay Reset:** `MedalManager` stores medals in memory for the current session only, and microgame score/progress state should be verified/reset cleanly across replays.

---

## Supporting Evidence

Store test screenshots, EditMode/PlayMode test runner logs, and screen recordings in `Evidence/Testing/` and link relevant PRs and commits in the microgame READMEs.
