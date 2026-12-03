# Progression and Shared Framework

## Overview

This document explains how individual microgames integrate with the shared session, navigation, configuration, feedback, and medal progression systems across `MobileGameProject` (Unity 6.3, C#).

---

## Core Framework (`MicrogameCourse.Framework`)

### `MicrogameBehaviour`
Abstract base class for microgame controllers (`SlalomGame`, `ShootingGame`, `IceSkatingGame`, `TargetTapGame`):
- Tracks `IsRunning` and `Session` (`MicrogameSession`).
- Exposes virtual `OnPointerPressed()`, `Begin(MicrogameSession session)`, and `End()`.
- Provides `Win()` (`Session.Finish(true)`) and `Lose()` (`Session.Finish(false)`) when `IsRunning` is true[cite: 1, 2].

### `MicrogameSession`
Manages the microgame lifecycle across three phases (`Ready`, `Playing`, `Result`)[cite: 1, 2]:
- `StartGame()` resets `remainingSeconds = durationSeconds`, hides `readyPanel`, activates `playArea` (and `playArea3D` if non-null), starts the countdown coroutine (`"3"`, `"2"`, `"1"`, `"GO!!!"`), and calls `game.Begin(this)`.
- `Update()` counts down `remainingSeconds` during `Playing` and calls `Finish(false)` when time expires.
- `Finish(bool won)` transitions to `Result`, calls `game.End()`, hides `playArea`, shows `resultPanel`, and updates `resultText` (`"You Win!"` or `"Your time is up!"`)[cite: 1, 2].

### `SceneNavigator`
Handles scene loading between `MainMenu` and the microgames[cite: 1, 2]:
- Scene constants: `"MainMenu"`, `"PracticeTap"`, `"Slalom"`, `"Shooting"`, `"SkiJump"`, `"Curling"`, and `"IceSkating"` (`IceSkatingScene` added in `featureIceSkatingGame`).
- Public navigation methods: `OpenMenu()`, `OpenPracticeGame()`, `OpenSlalomGame()`, `OpenShootingGame()`, `OpenSkiJumpGame()`, `OpenCurlingGame()`, `OpenIceSkatingGame()`, and `Replay()`.

### Configuration, Feedback & Input (`GameConfigurationData`, `GameFeedbackData`, `GameInformationDisplay`, `PlayerController`)
- `GameConfigurationData` (`ScriptableObject`) holds `gameName`, `description`, `inputProfile` (`InputProfileData`), `movementProfile` (`MovementProfileData`), `medalThresholds` (`MedalThresholdsData`), and `gameFeedbackData` (`GameFeedbackData`).
- `GameFeedbackData` (`ScriptableObject`) stores `success`, `successColour`, `failure`, and `failureColour`.
- `GameInformationDisplay` populates `gameHeadingText` and `gameReadyText` on `Start()` and exposes `SuccessFeedback()` and `FailureFeedback()` to display configured feedback strings in `feedbackText`.
- `PlayerController` reads `GameConfigurationData` to interpolate movement via `Mathf.Lerp` within `MovementProfileData` bounds (`minX`/`maxX`/`minY`/`maxY` around `originalPosition`), checks `[Flags]` `InputMode` capabilities via `Supports(InputMode)`, and forwards `Pointer.current.press.wasPressedThisFrame` via `game?.OnPointerPressed()`[cite: 1, 2].

---

## Medal & Progression System (`MicrogameCourse.ProgressionFramework`)

### Data Types & Assets
- **`MedalType`:** Enum defining `Unranked = 0`, `Bronze = 1`, `Silver = 2`, `Gold = 3`[cite: 1, 2].
- **`MedalThresholdsData`:** `ScriptableObject` (`[CreateAssetMenu(menuName = "Framework/Medal Thresholds")]`) storing `bronze`, `silver`, and `gold` integer thresholds[cite: 1, 2].
- **`EventResult`:** `[System.Serializable]` class pairing `EventName` (`string`) and `Medal` (`MedalType`)[cite: 1, 2].
- **`MedalDisplay`:** `[System.Serializable]` UI binding class (`MicrogameCourse.Framework.Progression`) pairing `eventName` with `medalImage` (`Image`) and `medalText` (`TextMeshProUGUI`)[cite: 1, 2].

### `MedalManager`
Persistent singleton (`DontDestroyOnLoad`) storing earned medals in `Dictionary<string, MedalType> medals`[cite: 1, 2]:
- `GetMedal(string eventName)` returns the stored `MedalType` or `MedalType.Unranked` if no entry exists.
- `AwardMedal(string eventName, MedalType medal)` updates `medals[eventName]` only when the newly earned medal is equal to or higher than the existing rank (`if (GetMedal(eventName) > medal) return;`)[cite: 1, 2].

### `MainMenuController`
Reads `MedalManager.Instance.GetMedal(medalDisplay.eventName)` on `Start()` for each `MedalDisplay` entry and updates badge colour and rank text (`Gold` -> `"1"`, `Silver` -> `"2"`, `Bronze` -> `"3"`, `Unranked` -> `"U"`)[cite: 1, 2].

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
        ├──▶ PlayerController / UI Input ───────┤
        └──▶ CalculateMedal(MedalThresholdsData) ┴──▶ Win() ──▶ MicrogameSession.Finish(true)
