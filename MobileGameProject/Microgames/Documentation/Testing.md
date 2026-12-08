# Testing and Debugging

## Overview

This document outlines the automated unit tests, manual play/editor verification, debugging practices, and known issues across `MobileGameProject` (Unity 6.3, C#), supporting **LO4 – Testing, Debugging and Iterative Development**.

---

## Automated Unit Tests (`Assets/Tests/Editmode/Unit/`)

NUnit EditMode test suites verify core framework types, flag combinations, and movement/clamping maths without requiring a full play-mode scene run.

| Test Suite | File | What It Verifies |
|---|---|---|
| `InputProfileTests` | `Assets/Tests/Editmode/Unit/InputProfileTests.cs` | Bitwise `[Flags]` behaviour on `InputMode` (`None`, `Click`, `DoubleClick`, `Drag`, `DragRelease`, `TwoFingerDrag`, `TwoFingerTap`), single vs. combined flags (`HasFlag`), flag isolation, and game profile combinations (such as Slalom `Drag`, Shooting `Click \| Drag`, Curling `Drag \| DragRelease`, and two-finger mobile inputs) |
| `MedalTests` | `Assets/Tests/Editmode/Unit/MedalTests.cs` | `MedalType` enum values and ordering (`Gold = 3 > Silver = 2 > Bronze = 1 > Unranked = 0`), enum count (`4`), equality/inequality checks, and presence of all four medal values |
| `MovementProfileTests` | `Assets/Tests/Editmode/Unit/MovementProfileTests.cs` | `Mathf.Clamp` behaviour at min, max, and in-range values for X and Y, relative min/max bound calculation (`originalPosition.x + minX/maxX`, `originalPosition.y + minY/maxY`), horizontal/vertical axis locking (`min`/`max` equal to `0f`), and positive acceleration / ordered bound checks |

---

## Manual & Play-Mode Verification

### Framework & Navigation
- **`MicrogameSession`:** Verify `Ready` -> `Playing` -> `Result` phase transitions, countdown text sequence (`"3"`, `"2"`, `"1"`, `"GO!!!"`), timer expiry (`Finish(false)`), win completion (`Finish(true)`), and `playArea` / `playArea3D` activation and null guards
- **`SceneNavigator` & `GameInformationDisplay`:** Verify scene loading from `MainMenu` (`Slalom`, `Shooting`, `SkiJump`, `Curling`, `IceSkating`, `PracticeTap`), `gameHeadingText` / `gameReadyText` binding from `GameConfigurationData`, and `SuccessFeedback()` / `FailureFeedback()` updating `feedbackText` from `GameConfigurationData.gameFeedbackData`
- **`MedalManager` & `MainMenuController`:** Verify `DontDestroyOnLoad` singleton persistence, `AwardMedal` preventing medal downgrades (`GetMedal(eventName) <= medal` / rank checks), and `MainMenuController` updating medal images and labels (`1`, `2`, `3`, `U`)

### Microgames
- **Slalom (`Microgames/01-Movement-Control/README.md`):** Verify procedural course generation via `GatesPrefabManager` (spawning two initial `gatesPrefabsSSS` gates and 30 procedural gates using `GateDefinition` assets, `(GateConnection)(1 << (location - 1))` bitmask filtering, spawn biasing, Y rotation `0f` / `180f`, and `GateSuccess` / `SlowdownTriggerManager` listener wiring), `"Player"` trigger handling in `GateSuccess` and `SlowdownTriggerManager`, `SlalomGame` routing (`GatePassed` / `GateMissed` and `Piste` / `OffPiste` speed + `Handheld.Vibrate()` coroutine), `PlayerController` profile-driven movement (`Mathf.Lerp` + clamped X/Y bounds + `InputMode` checks + `OnPointerPressed()`), `CheckForCompletion()`, and `SlalomGame.End()` medal evaluation, `MedalManager.Instance.AwardMedal(...)`, and `Win()` / `Lose()`
- **Shooting (`Microgames/03-Timing-State-Logic/README.md`):** Verify directional wind adjustment (`Turret` tag) via `InputButtonController` and `PlayerController` -> `OnDirectionalInput` / `OnStopMovement`, `WindManager` clamping within `displayRenderer.bounds` and scope calibration (`<= 0.005f`), `ShotFiredInitiated` calibration offset and `Physics.Raycast(ray, out hit, 1000f)` hit detection on `"Target"`, shot counting (`maxShotsAllowed = 5`), progress/feedback UI updates, `CalculateMedal()`, `MedalManager.Instance.AwardMedal(...)`, and `Win()` in `CheckForCompletion()`
- **Ice Skating & Skill Grid (`Microgames/03-Timing-State-Logic/README.md`):** Verify `SceneNavigator.OpenIceSkatingGame()` (`"IceSkating"`), `IceSkatingGame` (`OnPointerPressed()` -> `ShotFired()`, `CalculateMedal()`, `CheckForCompletion()`, `Win()`), and `SkillManager` generating a `3x3` skill grid from `SkatingSkill` assets, applying `DifficultyColours.Colours` (`Dictionary<Difficulty, Color32>`), sizing `Jump`/`Spin`/`Twist`/`Artistic` bars via `SetSizeWithCurrentAnchors`, and setting `SkillName` text

---

## Known Issues & Follow-Up Actions

- **`GatesPrefabManager`, `SlalomGame` & Gate Triggers:** `GatesPrefabManager` does not null-check `game`, `playArea`, `selectedGate`, or `selectedGate.prefab`, `(GateConnection)(1 << (location - 1))` can shift out of range if `location` is outside `1..13`, and `GateDefinition.offsetAmount` is unused; in `SlalomGame`, `Awake()` assigns `thresholds = gameConfig.medalThresholds` without a null check on `gameConfig`, `Begin(MicrogameSession)` and `ShowFeedback()` are commented out, `CreateNewGate()` is a stub (`if (!IsRunning) return;`), and `CheckForCompletion()` checks `score > gameConfig.medalThresholds.gold` (strictly greater than `gold`); `GateSuccess` and `SlowdownTriggerManager` use `collision.tag != "Player"` rather than `CompareTag("Player")`, `GateScript.SetGateColour()` and `GateSuccess.SetGateColour()` have commented-out bodies, and `MoveGates.Update()` logs every frame when active
- **`PlayerController`, `InputButtonController`, `WindManager`, `ZoomCameraManager` & `ShootingGame`:** `PlayerController` accesses `gameConfigData.movementProfile` and `mainCamera` without null checks, does not apply `deceleration`, `useSmoothing`, or rotation settings (`rotateWithMovement`, `maxRotationAngle`, `rotationSpeed`) from `MovementProfileData`, and leaves `HandleDoubleClick`, `HandleDrag`, `HandleDragAndRelease`, `HandleTwoFingerTap`, `HandleTwoFingerDrag`, and `HandleSelectButtonClick` as stubs; `WindManager.HandleMovement()` does not null-check `gameConfigData` or `gameConfigData.movementProfile`, and `MoveWindIndicator1` / `MoveWindIndicator` are unused; `ZoomCameraManager.LateUpdate()` applies a `0.1f` position offset when `shakeTimeLeft > 0f` alongside `ShakeAction`, while `ShootingGame.Update()` leaves camera shake lines commented out and `ShootingGame.MoveTarget()` is a debug placeholder; `ShootingGame.Awake()` does not null-check `gameConfig`, `CalculateMedal()` does not null-check `thresholds`, `HitIndicatorPlate` and `CrossHair` are serialized but unused in `ShootingGame`, and `Debug.Log` statements remain across several scripts
- **`GameInformationDisplay`, `SkillManager`, `GradingFrameController` & `IceSkatingGame.CalculateMedal()`:** `GameInformationDisplay` does not null-check `gameConfig`, `gameConfig.gameFeedbackData`, or `feedbackText`, and `SuccessFeedback()` / `FailureFeedback()` do not apply `successColour` / `failureColour`; `SkillManager.Start()` loops `columns * rows` (`9`) and indexes `skills[i]` without null/length guards; `GradingFrameController` is an empty skeleton; and `IceSkatingGame.CalculateMedal()` does not null-check `thresholds`, `Awake()` sets `score = 5`, and `CheckForCompletion()` does not guard `MedalManager.Instance == null` before calling `MedalManager.Instance.AwardMedal(...)`
- **Progression Persistence & Replay Reset:** `MedalManager` stores medals in memory for the current session only, and microgame score/progress/state resets across replays need further implementation and verification

---

## Supporting Evidence

Store test screenshots, EditMode/PlayMode test runner logs, and screen recordings in `Evidence/Testing/` and link relevant PRs and commits in the microgame READMEs.