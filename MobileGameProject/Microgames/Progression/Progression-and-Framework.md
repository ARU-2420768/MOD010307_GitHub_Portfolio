# Progression and Shared Framework

## Overview

This document explains how individual microgames integrate with the shared session, navigation, configuration, feedback, input, and medal progression systems across `MobileGameProject` (Unity 6.3, C#), reflecting the Ice Skating routine/judging and Curling additions.

---

## Core Framework (`MicrogameCourse.Framework`)

### `MicrogameBehaviour`
Abstract base class for microgame controllers (`SlalomGame`, `ShootingGame`, `IceSkatingGame`, `CurlingGame`, `TargetTapGame`, `GateScript`, `GateSuccess`, `MoveGates`, `PrefabManager`, `SlalomPlayer`):
- Tracks `IsRunning` (`protected bool IsRunning { get; set; }`) and `Session` (`protected MicrogameSession Session { get; private set; }`)
- Exposes virtual `OnPointerPressed()`, `OnTwoFingerTap()`, `OnTwoFingerDrag(Vector2 position)`, `OnTwoFingerDragRelease(Vector2 position)`, `OnDrag(Vector2 position)`, `OnDragRelease(Vector2 position)`, `OnDirectionalInput(Vector2 direction, GameObject button)`, `OnButtonTap(GameObject button)`, `OnStopMovement()`, `Begin(MicrogameSession session)`, and `End()`
- Provides `Win()` (`Session.Finish(true)`) and `Lose()` (`Session.Finish(false)`) guarded by `if (IsRunning)`

### `MicrogameSession`
Manages the microgame lifecycle across three phases (`Ready`, `Playing`, `Result`) and exposes `public bool isTimerStarted = false`:
- `Awake()` sets `currentPhase = Phase.Ready`, activates `readyPanel`, deactivates `playArea`, `playArea3D` (when non-null), and `resultPanel`, and clears `timerText`
- `StartGame()` checks `currentPhase == Phase.Ready && game != null`, resets `remainingSeconds = durationSeconds` (default `10f`), deactivates `readyPanel`, activates `playArea` (when non-null) and `playArea3D` (when non-null), deactivates `resultPanel`, starts `StartTimer()` (`CountdownCoroutine()` stepping `"3"`, `"2"`, `"1"`, `"GO!!!"` by `durationCountdownStep` of `0.1f`, setting `currentPhase = Phase.Playing` and `isTimerStarted = true`, or immediately setting `currentPhase = Phase.Playing` when `countdownText == null`), and calls `game.Begin(this)`
- `Update()` decrements `remainingSeconds` via `Time.deltaTime` during `Phase.Playing`, updates `timerText` (`Time : {remainingSeconds: 0.0}`), and calls `Finish(false)` when `remainingSeconds <= 0f`
- `Finish(bool won)` checks `currentPhase == Phase.Playing`, transitions to `Phase.Result`, calls `game.End()`, deactivates `playArea` and `playArea3D`, activates `resultPanel`, and sets `resultText` (`"You Win!"` or `"Your time is up!"`)

### `SceneNavigator`
Handles scene loading between `MainMenu` and the microgames:
- Scene constants: `"MainMenu"`, `"PracticeTap"`, `"Slalom"`, `"Shooting"`, `"SkiJump"`, `"Curling"`, and `"IceSkating"` (`IceSkatingScene`)
- Public navigation methods: `OpenIceSkatingGame()`, `OpenSlalomGame()`, `OpenShootingGame()`, `OpenSkiJumpGame()`, `OpenCurlingGame()`, `OpenPracticeGame()`, `OpenMenu()`, and `Replay()`
- Includes `Load(string sceneName)` guarding re-entry with `isLoading` and checking `Application.CanStreamedLevelBeLoaded(sceneName)`

### Configuration, Feedback & Input (`GameConfigurationData`, `GameFeedbackData`, `GameInformationDisplay`, `InputMode`, `InputProfileData`, `MovementProfileData`, `PlayerController`, `InputButtonController`)
- `GameConfigurationData` (`ScriptableObject`, `[CreateAssetMenu(menuName = "Framework/Game Configuration")]`) holds `gameName`, `description`, `inputProfile` (`InputProfileData`), `movementProfile` (`MovementProfileData`), `medalThresholds` (`MedalThresholdsData`), and `gameFeedbackData` (`GameFeedbackData`)
- `GameFeedbackData` (`ScriptableObject`, `[CreateAssetMenu(menuName = "Framework/Game Feedback")]`) stores `success`, `successColour`, `failure`, and `failureColour`
- `GameInformationDisplay` (`MicrogameCourse.Framework.UI`) sets `gameHeadingText` (`gameConfig.gameName`) and `gameReadyText` (`gameConfig.description`) on `Start()` and exposes `SuccessFeedback()` and `FailureFeedback()` to set `feedbackText.text` from `gameConfig.gameFeedbackData`
- `InputMode` (`[System.Flags]`) defines `None = 0`, `Click = 1`, `DoubleClick = 2`, `Drag = 4`, `DragRelease = 8`, `TwoFingerDrag = 16`, `TwoFingerTap = 32`, `DirectionalButtons = 64`, `ButtonTap = 128`, and `PointerMovement = 256`; `InputProfileData` (`ScriptableObject`) stores `supportedInputs` (`InputMode`)
- `MovementProfileData` (`ScriptableObject`) defines `maxSpeed`, `acceleration`, `deceleration`, `useSmoothing`, `minX`, `maxX`, `minY`, `maxY`, `rotateWithMovement`, `maxRotationAngle`, and `rotationSpeed`
- `InputButtonController` implements `IPointerDownHandler` and `IPointerUpHandler` for `ButtonType` (`Up`, `Down`, `Left`, `Right`, `Action`, `Select`), calling `PlayerController.HandleDirectionalButtonClick`, `HandleActionButtonClick`, `HandleSelectButtonClick`, and `StopMovement()`
- `PlayerController` checks `Supports(InputMode)` (`gameConfigData.inputProfile.supportedInputs.HasFlag(inputMode)`), runs only when `session != null && session.isTimerStarted`, supports editor test keys (`1`–`4` in `HandleEditorInput()`), runs `HandleMovement()` (accelerating `currentSpeed` up to `movement.maxSpeed`, advancing `currentDirection`, and clamping within `originalPosition.x/y` + `minX..maxY`), runs `HandlePointerMovement()` (`ScreenToWorldPoint`, `Mathf.Lerp` with `movement.acceleration * Time.deltaTime`, and clamped X/Y bounds), routes directional/action/select buttons (`"TargetDirection"` vs. `"Turret"` tags in `HandleDirectionalButtonClick`), and tracks tap vs. `swipeThreshold` (`100f`) drag candidates across `HandleClick()`, `HandleDrag()`, `HandleDragAndRelease()`, `HandleTwoFingerTap()`, and `HandleTwoFingerDrag()`

---

## Medal & Progression System (`MicrogameCourse.ProgressionFramework`)

### Data Types & Assets
- **`MedalType`:** Enum defining `Unranked = 0`, `Bronze = 1`, `Silver = 2`, `Gold = 3`
- **`MedalThresholdsData`:** `ScriptableObject` (`[CreateAssetMenu(menuName = "Framework/Medal Thresholds")]`) storing `bronze`, `silver`, and `gold` integer thresholds
- **`EventResult`:** `[System.Serializable]` class pairing `EventName` (`string`) and `Medal` (`MedalType`)
- **`MedalDisplay`:** `[System.Serializable]` UI binding class (`MicrogameCourse.Framework.Progression`) pairing `eventName` with `medalImage` (`Image`) and `medalText` (`TextMeshProUGUI`)

### `MedalManager`
Persistent singleton (`DontDestroyOnLoad`) storing earned medals in `Dictionary<string, MedalType> medals`:
- `GetMedal(string eventName)` returns the stored `MedalType` or `MedalType.Unranked` if no entry exists
- `AwardMedal(string eventName, MedalType medal)` updates `medals[eventName]` only when the existing rank is not higher (`if (GetMedal(eventName) > medal) return;`)

### `MainMenuController`
Reads `MedalManager.Instance.GetMedal(medalDisplay.eventName)` on `Start()` for each `MedalDisplay` entry in `RefreshMedals()` and updates badge colour and rank text (`Gold` -> `"1"`, `Silver` -> `"2"`, `Bronze` -> `"3"`, `Unranked` -> `"U"`).

---

## Microgame Integration Flow

```text
MainMenuController.RefreshMedals() ◀── MedalManager.Instance (DontDestroyOnLoad)
        │                                       ▲
        ▼                                       │
SceneNavigator.Open<Microgame>Game()            │ AwardMedal(gameName, medal)
        │                                       │
        ▼                                       │
MicrogameSession.StartGame() ──▶ MicrogameBehaviour.Begin()
        │                                       │
        ├──▶ PlayerController / InputButtonController ──▶ OnDirectionalInput / OnButtonTap / OnStopMovement / OnPointerPressed / OnDrag* / OnTwoFinger*
        ├──▶ RoutineManager / JudgeManager / CurlingGame / ShootingGame / SlalomGame / TargetTapGame
        └──▶ CalculateMedal(MedalThresholdsData) ─────────┴──▶ Win() / Lose() / End() ──▶ MicrogameSession.Finish(...)
```