# Shared Framework Architecture

## Overview

`MobileGameProject` (Unity 6.3, C#) organises microgames around a shared runtime framework so individual mini-games share session timing, scene routing, touch/pointer/button input handling, configuration assets, and medal progression without duplicating core plumbing.

For detailed progression rules, configuration fields, and testing procedures, see:

- `Microgames/Progression/Progression-and-Framework.md`
- `Microgames/Documentation/Game-Configuration.md`
- `Microgames/Documentation/Testing.md`

---

## Core Runtime Components

### `MicrogameBehaviour` (`MicrogameCourse.Framework`)

Base class inherited by microgame controllers and gameplay helper scripts (`SlalomGame`, `ShootingGame`, `IceSkatingGame`, `TargetTapGame`, `GateScript`, `GateSuccess`, `MoveGates`, `PrefabManager`, `SlalomPlayer`).

- **State & Session Access:** Exposes `IsRunning` (`protected bool IsRunning { get; set; }`) and `Session` (`protected MicrogameSession Session { get; private set; }`).
- **Virtual Lifecycle & Input Hooks:** Provides overridable methods including `Begin(MicrogameSession session)`, `End()`, `OnPointerPressed()`, `OnDrag(Vector2 delta)`, `OnDirectionalInput(Vector2 direction, GameObject button)`, `OnButtonTap(GameObject button)`, and `OnStopMovement()`.
- **Completion Helpers:** `Win()` and `Lose()` delegate to `Session.Finish(true)` and `Session.Finish(false)` when `IsRunning` is active.

### `MicrogameSession` (`MicrogameCourse.Framework`)

Coordinates microgame state transitions, countdown sequencing, timer updates, and panel visibility:

- **Phases (`Phase` enum):** `Ready`, `Playing`, and `Result`.
- **Timer State:** Exposes `isTimerStarted` (`public bool isTimerStarted = false`), `durationSeconds` (default `10f`), `durationCountdownStep` (default `0.1f`), and `remainingSeconds`.
- **Lifecycle Flow:**
  1. `Awake()` initializes `Phase.Ready`, activates `readyPanel`, and deactivates `playArea`, `playArea3D` (when non-null), and `resultPanel`.
  2. `StartGame()` resets `remainingSeconds`, switches to active gameplay panels/areas, starts `CountdownCoroutine()` (`"3"`, `"2"`, `"1"`, `"GO!!!"`, setting `Phase.Playing` and `isTimerStarted = true`), and invokes `game.Begin(this)`.
  3. `Update()` decrements `remainingSeconds` via `Time.deltaTime` during `Phase.Playing`, refreshes `timerText`, and calls `Finish(false)` if time expires.
  4. `Finish(bool won)` enters `Phase.Result`, invokes `game.End()`, hides active play areas, and shows `resultPanel` with outcome text (`"You Win!"` or `"Your time is up!"`).

### `SceneNavigator`

Manages transitions between the main menu and microgame scenes:

- **Tracked Scenes:** `MainMenu`, `PracticeTap`, `Slalom`, `Shooting`, `SkiJump`, `Curling`, and `IceSkating`.
- **Navigation Entry Points:** Provides `OpenMenu()`, `Replay()`, `OpenSlalomGame()`, `OpenShootingGame()`, `OpenSkiJumpGame()`, `OpenCurlingGame()`, `OpenPracticeGame()`, and `OpenIceSkatingGame()`.

---

## Input, Configuration, Feedback & Progression

### Input Routing (`PlayerController` & `InputButtonController`)

- **`InputMode` (`[System.Flags]`):** Supports combining input capabilities (`None = 0`, `Click = 1`, `DoubleClick = 2`, `Drag = 4`, `DragRelease = 8`, `TwoFingerDrag = 16`, `TwoFingerTap = 32`, `DirectionalButtons = 64`, `ButtonTap = 128`, `PointerMovement = 256`), checked with `Supports(InputMode)`.
- **`InputButtonController`:** Implements `IPointerDownHandler` and `IPointerUpHandler` for `ButtonType` (`Up`, `Down`, `Left`, `Right`, `Action`, `Select`), routing presses and directional releases to `PlayerController`.
- **`PlayerController`:** Runs movement and pointer/button routing while `session != null && session.isTimerStarted`, handling `HandleMovement()`, `HandlePointerMovement()` (`Mathf.Lerp` + clamped bounds around `originalPosition`), `HandleDirectionalButtonClick`, `HandleActionButtonClick`, `HandleSelectButtonClick`, `StopMovement()`, and `OnPointerPressed()`.

### ScriptableObject Configuration & UI (`GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `GameFeedbackData`, `MedalThresholdsData`, `GameInformationDisplay`)

- Centralizes game metadata (`gameName`, `description`), input/movement profiles, feedback text/colours, and medal score thresholds (`bronze`, `silver`, `gold`) in reusable assets.
- `GameInformationDisplay` binds configured title/description text on `Start()` and updates feedback text via `SuccessFeedback()` and `FailureFeedback()`.

### Medal Persistence (`MedalManager`, `MedalType`, `MedalDisplay`, `MainMenuController`)

- `MedalManager` persists across scene loads (`DontDestroyOnLoad`) and stores highest earned `MedalType` (`Unranked = 0`, `Bronze = 1`, `Silver = 2`, `Gold = 3`) per event in `Dictionary<string, MedalType>`, preventing rank regression on lower scores.
- `MainMenuController` reads `MedalManager.Instance` during `RefreshMedals()` to update `MedalDisplay` badges and rank labels.

---

## AI Assistance

Generative AI was used during framework development and documentation for architecture discussion, Unity 6.3 API clarification, edge-case review, and Markdown formatting. Core microgame gameplay systems presented as LO3 evidence were implemented and verified by the student.
