# Framework Documentation

## Overview

This document describes the shared gameplay, session, navigation, input, configuration, UI feedback, and progression systems in `MobileGameProject` (Unity 6.3, C#), reflecting the `featureBugFixing` updates alongside the Ice Skating routine/judging and Curling work.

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
- `StartGame()` checks `currentPhase == Phase.Ready && game != null`, resets `remainingSeconds = durationSeconds` (`10f` default), deactivates `readyPanel`, activates `playArea` (when non-null) and `playArea3D` (when non-null), deactivates `resultPanel`, calls `StartTimer()` (`CountdownCoroutine()` stepping `"3"`, `"2"`, `"1"`, `"GO!!!"` by `durationCountdownStep` of `0.1f` before setting `currentPhase = Phase.Playing` and `isTimerStarted = true`, or immediately setting `currentPhase = Phase.Playing` if `countdownText == null`), and calls `game.Begin(this)`
- `Update()` decrements `remainingSeconds` via `Time.deltaTime` during `Phase.Playing`, calls `ShowTime()` (`$"Time : {remainingSeconds: 0.0}"`), and calls `Finish(false)` when `remainingSeconds <= 0f`
- `Finish(bool won)` checks `currentPhase == Phase.Playing`, transitions to `Phase.Result`, calls `game.End()`, deactivates `playArea` and `playArea3D`, and activates `resultPanel` (with `resultText` assignment currently commented out)

### `SceneNavigator`
Handles scene loading between `MainMenu` and the microgames:
- Scene constants: `"MainMenu"`, `"PracticeTap"`, `"Slalom"`, `"Shooting"`, `"SkiJump"`, `"Curling"`, and `"IceSkating"` (`IceSkatingScene`)
- Public navigation methods: `OpenIceSkatingGame()`, `OpenSlalomGame()`, `OpenShootingGame()`, `OpenSkiJumpGame()`, `OpenCurlingGame()`, `OpenPracticeGame()`, `OpenMenu()`, and `Replay()`
- Includes `Load(string sceneName)` guarding re-entry with `isLoading` and checking `Application.CanStreamedLevelBeLoaded(sceneName)`

---

## Input, Movement & UI Configuration

### `InputMode` & `InputProfileData`
- `InputMode` (`[System.Flags]`): `None = 0`, `Click = 1`, `DoubleClick = 2`, `Drag = 4`, `DragRelease = 8`, `TwoFingerDrag = 16`, `TwoFingerTap = 32`, `DirectionalButtons = 64`, `ButtonTap = 128`, `PointerMovement = 256`
- `InputProfileData` (`ScriptableObject`, `[CreateAssetMenu(menuName = "Framework/Input Profile")]`): stores `supportedInputs` (`InputMode`)

### `MovementProfileData` & `GameConfigurationData`
- `MovementProfileData` (`ScriptableObject`, `[CreateAssetMenu(menuName = "Framework/Movement Profile")]`): stores `maxSpeed` (`5f`), `acceleration` (`7f`), `deceleration` (`7f`), `useSmoothing` (`true`), bounds (`minX`, `maxX`, `minY`, `maxY`), and rotation fields (`rotateWithMovement`, `maxRotationAngle`, `rotationSpeed`)
- `GameConfigurationData` (`ScriptableObject`, `[CreateAssetMenu(menuName = "Framework/Game Configuration")]`): holds `gameName`, `description`, `inputProfile` (`InputProfileData`), `movementProfile` (`MovementProfileData`), `medalThresholds` (`MedalThresholdsData`), and `gameFeedbackData` (`GameFeedbackData`)

### `GameFeedbackData` & `GameInformationDisplay`
- `GameFeedbackData` (`ScriptableObject`, `[CreateAssetMenu(menuName = "Framework/Game Feedback")]`): stores `success`, `successColour`, `failure`, and `failureColour`
- `GameInformationDisplay` (`MicrogameCourse.Framework.UI`): sets `gameHeadingText` (`gameConfig.gameName`) and `gameReadyText` (`gameConfig.description`) in `Start()`, and exposes `SuccessFeedback()` and `FailureFeedback()` to update `feedbackText.text` from `gameConfig.gameFeedbackData`

### `InputButtonController` & `PlayerController`
- `InputButtonController` implements `IPointerDownHandler` and `IPointerUpHandler` for `ButtonType` (`Up`, `Down`, `Left`, `Right`, `Action`, `Select`), calling `HandleDirectionalButtonClick`, `HandleActionButtonClick`, `HandleSelectButtonClick`, and `StopMovement()` on `PlayerController`
- `PlayerController` checks `Supports(InputMode)` (`gameConfigData != null && gameConfigData.inputProfile != null && gameConfigData.inputProfile.supportedInputs.HasFlag(inputMode)`), runs only when `session != null && session.isTimerStarted`, supports editor test keys (`1`–`4` in `HandleEditorInput()`), advances `HandleMovement()` using `movement.acceleration` and `movement.maxSpeed` clamped to `originalPosition` + `minX..maxY`, handles `HandlePointerMovement()` (`ScreenToWorldPoint`, `Mathf.Lerp`, clamped bounds), tracks tap vs. `swipeThreshold` (`100f`) drag candidates in `HandleClick()`, `HandleDrag()`, and `HandleDragAndRelease()`, handles `HandleTwoFingerTap()` and `HandleTwoFingerDrag()` via `Touchscreen.current`, and routes `"TargetDirection"` vs. `"Turret"` tags in `HandleDirectionalButtonClick`

---

## Progression System (`MicrogameCourse.ProgressionFramework`)

- `MedalType`: `Unranked = 0`, `Bronze = 1`, `Silver = 2`, `Gold = 3`
- `MedalThresholdsData`: `ScriptableObject` storing `bronze`, `silver`, and `gold` integer thresholds
- `EventResult`: `[System.Serializable]` class with `EventName` and `Medal`
- `MedalDisplay` (`MicrogameCourse.Framework.Progression`): `[System.Serializable]` UI binding with `eventName`, `medalImage`, and `medalText`
- `MedalManager`: persistent singleton (`DontDestroyOnLoad`) using `Dictionary<string, MedalType> medals`; `GetMedal(eventName)` returns `MedalType.Unranked` if absent, and `AwardMedal(eventName, medal)` ignores lower-rank medals (`if (GetMedal(eventName) > medal) return;`)
- `MainMenuController`: refreshes `MedalDisplay[]` badges on `Start()` (`Gold` -> `"1"`, `Silver` -> `"2"`, `Bronze` -> `"3"`, `Unranked` -> `"U"`)

---

## Known Framework Limitations

- `SceneNavigator.Load(string sceneName)` calls `SceneManager.LoadSceneAsync(...)` twice (inside `if (Application.CanStreamedLevelBeLoaded(sceneName))` and again unconditionally after the `if/else` block).
- `MicrogameSession.Finish(bool won)` calls `playArea3D.SetActive(false)` without checking `playArea3D != null`, and `resultText` assignment is commented out.
- `PlayerController` does not null-check `gameConfigData.movementProfile` or `mainCamera`, leaves `deceleration`, `useSmoothing`, and rotation fields on `MovementProfileData` unused, indexes `Touchscreen.current.touches[0]` and `[1]` without checking `touches.Count >= 2`, and leaves `HandleDoubleClick()` and `HandleSelectButtonClick()` unimplemented.
- `GameInformationDisplay` does not null-check `gameConfig`, `gameConfig.gameFeedbackData`, or text fields, and does not apply `successColour` or `failureColour`.