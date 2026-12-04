# Timing, State and Logic

## Game Title

Ice Skating, Curling, Shooting, Slalom & Practice Tap (with Shared `MicrogameSession`, `MicrogameBehaviour` & `MedalManager`)

## Overview

In `featureIceSkating_SkillSelection` (building on `featureIceSkatingGame`, `featureShootingGame`, `featureSlalomSprites`, and `featureProgression`), timing, state machines, and progression logic span Ice Skating routine building, countdown/action timeout coroutines, action evaluation, and judge scoring in `RoutineManager`, `JudgeManager`, and `IceSkatingGame`; Curling turn alternation, shot counts (`totalShots`), stop-driven progression (`OnStoneStopped`), and end-game medal/win flow in `CurlingGame` and `StoneManager`; session phase/countdown/timer management in `MicrogameSession` and `MicrogameBehaviour`; shooting shot limits and raycast hit/medal logic in `ShootingGame`; gate/completion state in `SlalomGame`; shrinking-target timing/scoring in `TargetTapGame`; and non-regressing medal storage in `MedalManager` and `MainMenuController`.

**Primary Technical Area:** Timing, State and Logic

**Key Concepts:**

- Multi-Phase Routine & Action State Machine (`SkatingState` states `BuildingRoutine`, `Countdown`, `WaitingForAction`, `EvaluatingAction`, `NextSkill`, `Results`, `RoutineManager` routine caps `<= 6` skills / `< 2` duplicates / `maxDuration = 15f`, `BeginRoutine` `3 -> 2 -> 1` countdown, `ActionTimeout` coroutine, `RegisterAction`, `ShowResults`, `CalculateJudgeScore`, `EndGame`)
- Turn-Based Shot & Stop State Flow (`CurlingGame` `playerTurn`, `totalShots`, `StartNewStone`, `HandleStoneStopped`, `UpdateScoresAndTurn`, `EndGame`, `StoneManager` `hasBeenLaunched`, `hasStartedMoving`, `OnStoneStopped`)
- Session Lifecycle, Timers & Completion (`MicrogameSession` `Phase` `Ready`, `Playing`, `Result`, `isTimerStarted`, `StartTimer`, `CountdownCoroutine`, `Update` timer expiry, `Finish`, `MicrogameBehaviour` `Begin`, `End`, `Win`, `Lose`, `ShootingGame` `shotsFired >= maxShotsAllowed`, `TargetTapGame` reaction/shrink timing & `scoreToWin`)
- Non-Regressing Medal Progression (`MedalManager` `DontDestroyOnLoad` `Dictionary<string, MedalType>`, `AwardMedal` rank check, `GetMedal`, `MainMenuController.RefreshMedals`)

---

## How It Works

In Ice Skating (`RoutineManager`, `JudgeManager`, `IceSkatingGame`):
- `RoutineManager` starts in `SkatingState.BuildingRoutine`, tracks `selectedSkills` (`List<SkatingSkill>`) and `CurrentDuration` against `maxDuration = 15f`, enforces at most `6` skills and fewer than `2` of the same `SkatingSkill` (`selectedSkills.Count(s => s == skill) >= 2`), updates duration and `skillsStartButton.interactable`, and instantiates `SkillDisplay` (`SkillDisplayMode.Remove`) items in `skillChoices`.
- `StartRoutine()` hides selection/start UI, sets `currentState = SkatingState.Countdown`, and runs `BeginRoutine()` (`"3"`, `"2"`, `"1"` stepped by `1` second each) before calling `StartNextSkill()` and `StartNextAction()`.
- `StartNextAction()` spawns `Tap`, `Swipe`, or `TwoFingerTap` prefabs inside `skillMovesPlayArea`, sets `currentState = SkatingState.WaitingForAction`, and starts `ActionTimeout()` (`GetActionWindow()`), which animates `actionTimerFill` (`fillAmount` and green/yellow/red colour thresholds) and increments `failedActions` (`"TOO SLOW"`) if time expires.
- `RegisterAction(SkillAction)` stops active timers, transitions to `SkatingState.EvaluatingAction`, compares `action == currentAction`, increments `successfulActions` or `failedActions`, updates `feedbackText`, and advances to the next action/skill.
- `ShowResults()` computes `accuracy`, calculates per-judge scores (`0f..10f` via `CalculateJudgesScores` -> `CalculateJudgeScore` using `executionScore * 0.625f + difficultyScore * 0.375f`, `CurrentDuration / maxDuration`, and `Mathf.Lerp(1.2f, 0.8f, judge.strictness)`), displays scores in `JudgesScore`, and starts `EndGame()` (`1s` countdown steps before calling `IceSkatingGame.Instance.CheckForCompletion()`).
- `IceSkatingGame` forwards `OnPointerPressed`, `OnDrag`, `OnDragRelease`, `OnTwoFingerTap`, and `OnTwoFingerDrag` to `RoutineManager.Instance.RegisterAction(...)`, calculates medals from `MedalThresholdsData`, and calls `MedalManager.Instance.AwardMedal(gameName, medal)` and `Win()` in `CheckForCompletion()`.

In Curling, Framework, Shooting, Slalom, Practice Tap & Medals:
- `CurlingGame` alternates `playerTurn` (`1` / `2`), increments `stones.Count` up to `totalShots` (`16`, kept even in `OnValidate()`), listens to `stone.OnStoneStopped` to call `HandleStoneStopped()`, updates score/turn text, and calls `EndGame()` (`MedalManager.Instance.AwardMedal(gameName, medal)` and `Win()`) when all shots complete.
- `MicrogameSession` manages `Phase.Ready`, `Phase.Playing`, and `Phase.Result`, runs `CountdownCoroutine()` (`"3"`, `"2"`, `"1"`, `"GO!!!"` stepped by `durationCountdownStep`), decrements `remainingSeconds` in `Update()` once `Phase.Playing`, and calls `Finish(false)` at `0f` or `Finish(true)` via `MicrogameBehaviour.Win()`.
- `ShootingGame` increments `shotsFired` and `score` on hit `"Target"` colliders, and `CheckForCompletion()` awards a medal and calls `Win()` once `shotsFired >= maxShotsAllowed` (`5`).
- `TargetTapGame` tracks `reactionTimer`, shrinks `target` by `shrinkPerSecond * Time.deltaTime`, awards `3`/`2`/`1` points by reaction time or `decoyPenalty` (`-2`), and calls `Win()` when `score >= scoreToWin` (`10`).
- `MedalManager` (`DontDestroyOnLoad`) stores `Dictionary<string, MedalType> medals` and only overwrites an entry in `AwardMedal(eventName, medal)` if `GetMedal(eventName) <= medal` (`if (GetMedal(eventName) > medal) return;`).

---

## Architecture

```text
RoutineManager: BuildingRoutine ──▶ Countdown (BeginRoutine 3..1) ──▶ StartNextSkill / StartNextAction
                                                                               │
       ┌───────────────────────────────────────────────────────────────────────┘
       ▼
WaitingForAction (ActionTimeout coroutine) ──▶ RegisterAction / Timeout ──▶ EvaluatingAction / NextSkill
                                                                               │
       ┌───────────────────────────────────────────────────────────────────────┘
       ▼
Results (CalculateJudgesScores / DisplayResults) ──▶ EndGame (3..1) ──▶ IceSkatingGame.CheckForCompletion()

CurlingGame: StartNewStone() ──▶ stone.Launch() ──▶ OnStoneStopped ──▶ UpdateScoresAndTurn() ──▶ EndGame()
MicrogameSession: Ready ──▶ StartGame() + CountdownCoroutine() ──▶ Playing (remainingSeconds) ──▶ Result (Finish)
MedalManager (DontDestroyOnLoad Dictionary<string, MedalType>) ◀── AwardMedal / GetMedal ◀── MainMenuController
```

---

## Student-Authored Evidence (LO3)

| Script | Purpose |
|---|---|
| `RoutineManager.cs`, `JudgeManager.cs` & `IceSkatingGame.cs` | Ice Skating routine builder (`<= 6` skills, `< 2` duplicates, `maxDuration`), countdown/action-timeout coroutines, action validation, weighted judge scoring, and completion flow |
| `CurlingGame.cs` & `StoneManager.cs` | Curling turn alternation, shot counting, `OnStoneStopped` progression, and end-game medal/win completion |
| `MicrogameSession.cs` & `MicrogameBehaviour.cs` | Shared session phases (`Ready`, `Playing`, `Result`), countdown/timer loop, `Begin`/`End` lifecycle, and `Win()`/`Lose()` guards |
| `ShootingGame.cs`, `TargetTapGame.cs` & `SlalomGame.cs` | Shot-limit completion (`ShootingGame`), reaction/shrink/decoy scoring & `scoreToWin` (`TargetTapGame`), and piste/off-piste & medal/completion logic (`SlalomGame`) |
| `MedalManager.cs` & `MainMenuController.cs` | Persistent `Dictionary<string, MedalType>` medal tracking (`DontDestroyOnLoad`), non-regressing `AwardMedal`, and main menu badge display |

---

## Programming Concepts

| Concept | Use |
|---|---|
| State Machines & Enums | `SkatingState`, `MicrogameSession.Phase`, `SkillAction`, `SkillCategory`, `SkillDisplayMode`, `JudgeScoreCategory`, `TargetState`, `MedalType` |
| Coroutines & Timers | `BeginRoutine`, `ActionTimeout`, `EndGame`, `CountdownCoroutine`, `VibrateWhileOffPiste`, `Time.deltaTime`, `WaitForSeconds` |
| Scoring, Thresholds & LINQ | `CalculateJudgeScore`, `CalculateDifficultyScore`, `MedalThresholdsData` (`bronze`, `silver`, `gold`), `selectedSkills.Count(s => s == skill)` |
| Events & Progression | `event Action OnStoneStopped`, `MedalManager.AwardMedal`, `MedalManager.GetMedal`, `MainMenuController.RefreshMedals` |

---

## Design Decisions & Known Limitations

### Routine Validation, Action Timeouts & Weighted Judging

Separating routine selection (`BuildingRoutine`) from timed action execution (`WaitingForAction`) and judge evaluation (`Results`) in `RoutineManager` lets players assemble a routine within a duration/skill cap and be scored on both execution accuracy and skill difficulty weighted by each judge's `strictness` and `favouriteCategory`.

### Known Limitations to Address

- In `RoutineManager.ShowResults()`, if `successfulActions + failedActions == 0`, `float accuracy = (float)successfulActions / (successfulActions + failedActions);` produces `NaN`; `GetActionWindow()` returns `3f` before its `switch` statement; `RemoveSkill()` does not destroy or remove the instantiated `SkillDisplay` choice item from `skillChoices`; and `BeginRoutine()` gets `TextMeshProUGUI` on `skillsStartButton` (a `Button`).
- In `IceSkatingGame.CheckForCompletion()`, `MedalManager.Instance.AwardMedal(gameName, medal)` is still called when `MedalManager.Instance == null` (only logging a message), `CalculateMedal()` does not null-check `thresholds`, `OnDrag` leaves `RoutineManager.Instance.RegisterAction(SkillAction.Swipe)` commented out, and `OnPointerPressed` / `OnTwoFingerTap` do not null-check `RoutineManager.Instance`.
- In `CurlingGame.EndGame()`, `MedalManager.Instance.AwardMedal(gameName, medal)` and `Win()` execute when `stones.Count >= totalShots` without null-checking `MedalManager.Instance` or `thresholds`, and `CalculateScore()` indexes `sortedStones[0]` without checking `sortedStones.Count > 0`.
- In `MicrogameSession.Finish(bool won)`, `playArea3D.SetActive(false)` is called without a `playArea3D != null` check, and `SlalomGame.CheckForCompletion()` checks `score > gameConfig.medalThresholds.gold`.

---

## Testing Summary

| Test / Check | Status |
|---|---|
| `RoutineManager` skill limits, countdown/timeout coroutines, action registration & judge score display | IMPLEMENTED / VERIFY EDGE CASES |
| `IceSkatingGame` input forwarding & `CheckForCompletion()` | IMPLEMENTED / VERIFY NULL & MEDAL GUARDS |
| `CurlingGame` turn/shot progression & `EndGame()` medal/win flow | IMPLEMENTED / VERIFY NULL GUARDS |
| `MicrogameSession`, `ShootingGame`, `TargetTapGame` & `MedalManager` / `MainMenuController` | IMPLEMENTED / VERIFY REPLAY RESETS |

---

## AI Assistance

AI was used for:

- Discussing state machines, coroutine timing, scoring formulas, and session/medal integration
- Reviewing edge cases, null-guard opportunities, and documentation formatting

The gameplay systems presented as LO3 evidence were implemented and tested by the student.