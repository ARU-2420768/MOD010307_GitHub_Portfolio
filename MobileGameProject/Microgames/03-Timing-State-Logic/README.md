# Timing, State and Logic

## Game Title

Shooting, Ice Skating & Practice Tap (with Shared `MicrogameSession`, `MicrogameBehaviour` & `MedalManager` State Logic)

## Overview

In `featureShootingGame`, timing, state, and game logic span the shared session and microgame lifecycle (`MicrogameSession`, `MicrogameBehaviour`, `MedalManager`), shot-count and calibration-driven state in `ShootingGame` (`maxShotsAllowed = 5`, `IsScopeCalibrated`, `CalculateMedal()`, `CheckForCompletion()`), `IceSkatingGame` and `SkillManager` (`3x3` skill grid layout and `DifficultyColours.Colours`), `TargetTapGame` (reaction timer, shrinking target, decoy penalties, `scoreToWin`), and Slalom session/gate state (`SlalomGame`, `GateSuccess`, `SlowdownTriggerManager`).

**Primary Technical Area:** Timing, State and Logic

**Key Concepts:**

- Session State Machine & Timer Countdown (`MicrogameSession` `Phase`: `Ready`, `Playing`, `Result`; `"3"`, `"2"`, `"1"`, `"GO!!!"` coroutine; `durationSeconds = 10f`; `remainingSeconds` countdown)
- Microgame Lifecycle & Completion Flow (`MicrogameBehaviour` `IsRunning`, `Begin`, `End`, `Win`, `Lose`; `shotsFired >= maxShotsAllowed`; `CalculateMedal()`; `MedalManager.Instance.AwardMedal(...)`)
- Calibration State & Shot Counting (`WindManager.IsScopeCalibrated`, `shotsFired`, `maxShotsAllowed`, `score`)
- Reaction Timing, Shrinking & Decoy Logic (`TargetTapGame` `reactionTimer`, `startSize` to `minimumSize`, `shrinkPerSecond`, `decoy`, `decoyPenalty`, `scoreToWin`)
- UI & Grid State Setup (`SkillManager` `3x3` grid and stat bars, `MainMenuController.RefreshMedals()`)

---

## How It Works

`MicrogameSession` (`MicrogameCourse.Framework`) drives session phases (`Ready`, `Playing`, `Result`):
- `Awake()` sets `currentPhase = Phase.Ready`, activates `readyPanel`, deactivates `playArea`, `playArea3D` (when non-null), and `resultPanel`, and clears `timerText`.
- `StartGame()` checks `currentPhase == Phase.Ready && game != null`, resets `remainingSeconds = durationSeconds` (`10f`), toggles panels/play areas, starts `CountdownCoroutine()` (`"3"`, `"2"`, `"1"`, `"GO!!!"` stepped by `durationCountdownStep`, setting `currentPhase = Phase.Playing` and `isTimerStarted = true`), and calls `game.Begin(this)`.
- `Update()` decrements `remainingSeconds` during `Phase.Playing` via `Time.deltaTime`, updates `timerText`, and calls `Finish(false)` when `remainingSeconds <= 0f`.
- `Finish(bool won)` transitions to `Phase.Result`, calls `game.End()`, deactivates `playArea` and `playArea3D`, shows `resultPanel`, and sets `resultText` (`"You Win!"` or `"Your time is up!"`).

`MicrogameBehaviour` provides `IsRunning`, `Session`, virtual input/lifecycle hooks (`OnPointerPressed`, `OnDrag`, `OnDirectionalInput`, `OnButtonTap`, `OnStopMovement`, `Begin`, `End`), and guarded `Win()` / `Lose()` calls (`Session.Finish(true)` / `Session.Finish(false)` when `IsRunning`).

In `ShootingGame`:
- `Awake()` caches `Camera.main` and `thresholds = gameConfig.medalThresholds`; `Start()` records `TargetZoomCameraOriginalPosition`.
- `OnButtonTap` routes `"Shoot"` to `ShotFiredInitiated` (applying calibration offset when `!windManager.IsScopeCalibrated`, raycasting up to `1000f`, updating `"Target"` scale/material/`score`, and incrementing `shotsFired`) and `"Action"` to `ActionButtonInitiated`.
- `ShotFired()` updates feedback and progress UI (`ShowFeedback`, `UpdateProgress`) and calls `CheckForCompletion()`, which evaluates `CalculateMedal()` against `thresholds` (`gold`, `silver`, `bronze`), calls `MedalManager.Instance.AwardMedal(gameName, medal)`, and calls `Win()` once `shotsFired >= maxShotsAllowed` (`5`).

`IceSkatingGame` inherits from `MicrogameBehaviour`, maps `OnPointerPressed()` to `ShotFired()`, calculates medals against `thresholds`, awards medals via `MedalManager.Instance`, and calls `Win()` in `CheckForCompletion()`, while `SkillManager` builds a `3x3` grid of `SkatingSkill` items with `DifficultyColours.Colours` and `SetSizeWithCurrentAnchors` bars. `TargetTapGame` advances `reactionTimer` and shrinks `currentSize` in `Update()`, resets on `IsTargetTooSmall()`, and scores safe hits vs. `decoyPenalty` in `TapTarget()`, calling `Win()` when `score >= scoreToWin`.

---

## Architecture

```text
MicrogameSession (Ready ──▶ Playing [Countdown + Timer] ──▶ Result)
    ├──▶ game.Begin(this) ──▶ ShootingGame (OnDirectionalInput / OnStopMovement / OnButtonTap)
    │                             ├──▶ WindManager.IsScopeCalibrated & ShotFiredInitiated (shotsFired >= maxShotsAllowed)
    │                             └──▶ CalculateMedal() ──▶ MedalManager.Instance.AwardMedal() + Win()
    ├──▶ IceSkatingGame & SkillManager (3x3 SkatingSkill grid + DifficultyColours)
    └──▶ TargetTapGame (reactionTimer, shrinkPerSecond, decoyPenalty, score >= scoreToWin -> Win())
```

---

## Student-Authored Evidence (LO3)

| Script | Purpose |
|---|---|
| `MicrogameSession.cs` & `MicrogameBehaviour.cs` | Implement session state transitions (`Ready`, `Playing`, `Result`), countdown/timer logic, `Begin`/`End` lifecycle, and `Win()`/`Lose()` helpers |
| `ShootingGame.cs` | Overrides `OnDirectionalInput`, `OnStopMovement`, and `OnButtonTap`, tracks `shotsFired` / `maxShotsAllowed` / `score`, evaluates `CalculateMedal()`, awards medals, and calls `Win()` in `CheckForCompletion()` |
| `IceSkatingGame.cs` & `SkillManager.cs` | Handle Ice Skating lifecycle/medal completion and lay out a `3x3` grid of `SkatingSkill` items styled via `DifficultyColours.Colours` |
| `TargetTapGame.cs` | Manages reaction timing, target shrinking, decoy state/penalties, score progression, and `scoreToWin` completion |
| `MedalManager.cs` & `MainMenuController.cs` | Store non-regressing medals in `Dictionary<string, MedalType>` (`DontDestroyOnLoad`) and display rank badges (`"1"`, `"2"`, `"3"`, `"U"`) |

---

## Programming Concepts

| Concept | Use |
|---|---|
| State Machines & Enums | `MicrogameSession.Phase` (`Ready`, `Playing`, `Result`), `InputButtonController.ButtonType`, `MedalType`, `Difficulty` |
| Timers & Coroutines | `CountdownCoroutine()`, `durationSeconds`, `durationCountdownStep`, `remainingSeconds`, `Time.deltaTime`, `TargetTapGame.reactionTimer` |
| Lifecycle & Completion Guards | `IsRunning`, `Begin(MicrogameSession)`, `End()`, `Win()`, `Lose()`, `shotsFired >= maxShotsAllowed`, `score >= scoreToWin` |
| Medal Threshold Evaluation | `CalculateMedal()` comparing `score` against `MedalThresholdsData` (`gold`, `silver`, `bronze`) and `MedalManager.AwardMedal(...)` |
| UI & Grid State Updates | `ShowFeedback(...)`, `UpdateProgress(...)`, `SkillManager.Start()` 3x3 layout, `MainMenuController.RefreshMedals()` |

---

## Design Decisions & Known Limitations

### Shot-Count Completion in `ShootingGame`

Checking `if (shotsFired >= maxShotsAllowed)` in `ShootingGame.CheckForCompletion()` completes the microgame once all five shots are taken, calculating the medal from `score` and awarding it before calling `Win()`.

### Known Limitations to Address

- `MicrogameSession.Awake()` and `StartGame()` do not null-check `readyPanel`, `playArea`, `resultPanel`, or `timerText`, and `Finish(bool won)` calls `playArea3D.SetActive(false)` without a null check on `playArea3D` (whereas `Awake()` and `StartGame()` check `playArea3D != null`).
- `ShootingGame.Awake()` does not null-check `gameConfig`, `CalculateMedal()` in `ShootingGame` and `IceSkatingGame` does not null-check `thresholds`, `IceSkatingGame.Awake()` sets `score = 5`, and `IceSkatingGame.CheckForCompletion()` calls `Win()` unconditionally and does not guard `MedalManager.Instance == null` before dereferencing it.
- `MedalManager` holds medals in memory for the current session without disk persistence across application restarts.
- `GradingFrameController` is an empty skeleton, and `TargetTapGame.ShowNextFirstTarget()` is a private wrapper around `ShowNextTarget()`.

---

## Testing Summary

| Test / Check | Status |
|---|---|
| `MicrogameSession` countdown, timer, `Finish(won)` & `MicrogameBehaviour` lifecycle | IMPLEMENTED / ADD NULL GUARDS |
| `ShootingGame` shot count (`maxShotsAllowed = 5`), `CalculateMedal()`, `AwardMedal()` & `Win()` | IMPLEMENTED |
| `IceSkatingGame`, `SkillManager` 3x3 grid & `TargetTapGame` timing/completion flow | IMPLEMENTED / HARDEN NULL & COMPLETION GUARDS |
| `MedalTests` & `MedalManager` rank progression | ADDED / VERIFY |

---

## AI Assistance

AI was used for:

- Discussing session state machines, shot/medal completion flow, and microgame logic structure
- Reviewing edge cases, null-guard opportunities, and documentation formatting

The gameplay systems presented as LO3 evidence were implemented and tested by the student.