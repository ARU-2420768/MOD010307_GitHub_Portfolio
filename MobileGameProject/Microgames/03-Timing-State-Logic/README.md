# Timing, State and Logic

## Game Title

Ice Skating, Curling, Shooting, Slalom & Practice Tap (with Shared `MicrogameSession`, `MicrogameBehaviour` & `MedalManager`)

## Overview

In `featureBugFixing` (building on `featureIceSkating_SkillSelection`, `featureIceSkatingGame`, `featureShootingGame`, `featureSlalomSprites`, and `featureProgression`), timing, state machines, and progression logic span Ice Skating routine building, countdown/action timeout coroutines, action evaluation, and judge scoring in `RoutineManager`, `JudgeManager`, and `IceSkatingGame`; Curling turn alternation, shot counts (`totalShots`), stop-driven progression (`OnStoneStopped`), and end-game medal/win flow in `CurlingGame` and `StoneManager`; session phase/countdown/timer management in `MicrogameSession` and `MicrogameBehaviour`; shooting shot limits and raycast hit/medal logic in `ShootingGame`; gate/completion state in `SlalomGame`; shrinking-target timing/scoring in `TargetTapGame`; and non-regressing medal storage in `MedalManager` and `MainMenuController`.

**Primary Technical Area:** Timing, State and Logic

**Key Concepts:**

- Multi-Phase Routine & Action State Machine (`SkatingState` states `BuildingRoutine`, `Countdown`, `WaitingForAction`, `EvaluatingAction`, `NextSkill`, `Results`, `RoutineManager` routine caps `<= 6` skills / `< 2` duplicates / `maxDuration = 15f`, `BeginRoutine` `3 -> 2 -> 1` countdown, `ActionTimeout` coroutine, `RegisterPlayerAction`, `ShowResults`, `CalculateJudgeScore`, `EndGame`)
- Turn-Based Shot & Stop State Flow (`CurlingGame` `playerTurn`, `totalShots`, `StartNewStone`, `HandleStoneStopped`, `UpdateScoresAndTurn`, `EndGame`, `StoneManager` `hasBeenLaunched`, `hasStartedMoving`, `OnStoneStopped`)
- Session Lifecycle, Timers & Completion (`MicrogameSession` `Phase` `Ready`, `Playing`, `Result`, `isTimerStarted`, `StartTimer`, `CountdownCoroutine`, `Update` timer expiry, `Finish`, `MicrogameBehaviour` `Begin`, `End`, `Win`, `Lose`, `ShootingGame` `shotsFired >= maxShotsAllowed`, `TargetTapGame` reaction/shrink timing & `scoreToWin`)
- Non-Regressing Medal Progression (`MedalManager` `DontDestroyOnLoad` `Dictionary<string, MedalType>`, `AwardMedal` rank check, `GetMedal`, `MainMenuController.RefreshMedals`)

---

## How It Works

In Ice Skating (`RoutineManager`, `JudgeManager`, `IceSkatingGame`):
- `RoutineManager` starts in `SkatingState.BuildingRoutine`, tracks `selectedSkills` (`List<SkatingSkill>`) and `CurrentDuration` against `maxDuration = 15f`, enforces at most `6` skills and fewer than `2` of the same `SkatingSkill` (`selectedSkills.Count(s => s == skill) >= 2`), updates duration and `skillsStartButton.interactable`, and instantiates `SkillDisplay` (`SkillDisplayMode.Remove`) items in `skillChoices`.
- `StartRoutine()` hides selection/start UI, sets `currentState = SkatingState.Countdown`, and runs `BeginRoutine()` (`"3"`, `"2"`, `"1"` stepped by `1` second each) before calling `StartNextSkill()` and `StartNextAction()`.
- `StartNextAction()` sets `currentAction = SkillAction.Tap`, clears existing targets in `skillMovesPlayArea`, spawns `tapPrefab` via `SpawnTapTarget()`, sets `currentState = SkatingState.WaitingForAction`, and starts `ActionTimeout()` (`GetActionWindow()`), which animates `actionTimerFill` (`fillAmount` and green/yellow/red colour thresholds) and increments `failedActions` (`"TOO SLOW"`) if time expires.
- `RegisterPlayerAction(SkillAction)` stops active timers, transitions to `SkatingState.EvaluatingAction`, compares `action == currentAction`, increments `successfulActions` or `failedActions`, updates `feedbackText`, and advances to the next action/skill.
- `ShowResults()` computes `accuracy`, calculates per-judge scores (`0f..10f` via `CalculateJudgesScores` -> `CalculateJudgeScore` using `JudgeManager` weightings `0.55f` for `Execution` and `0.45f` for `Difficulty`, `GetRoutineDuration(routine) / maxDuration`, judge bias, and `Mathf.Lerp(1.2f, 0.8f, judge.strictness)`), displays scores in `JudgesScore`, and starts `EndGame()` (`1s` countdown steps before calling `IceSkatingGame.Instance.CheckForCompletion()`).
- `IceSkatingGame` forwards `OnPointerPressed` to `RoutineManager.Instance.RegisterPlayerAction(SkillAction.Tap)`, calculates medals from `MedalThresholdsData`, and calls `MedalManager.Instance.AwardMedal(gameName, medal)` and `Win()` in `CheckForCompletion()`.

In Curling, Framework, Shooting, Slalom, Practice Tap & Medals:
- `CurlingGame` alternates `playerTurn` (`1` / `2`), increments `stones.Count` up to `totalShots` (`16`, kept even in `OnValidate()`), listens to `stone.OnStoneStopped` to call `HandleStoneStopped()`, updates score/turn text, and calls `EndGame()` (`MedalManager.Instance.AwardMedal(gameName, medal)` and `Win()`) when all shots complete.
- `MicrogameSession` manages `Phase.Ready`, `Phase.Playing`, and `Phase.Result`, runs `CountdownCoroutine()` (`"3"`, `"2"`, `"1"`, `"GO!!!"` stepped by `durationCountdownStep` of `0.1f`), decrements `remainingSeconds` in `Update()` once `Phase.Playing`, and calls `Finish(false)` at `0f` or `Finish(true)` via `MicrogameBehaviour.Win()`.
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
WaitingForAction (ActionTimeout coroutine) ──▶ RegisterPlayerAction / Timeout ──▶ EvaluatingAction / NextSkill
                                                                               │
       ┌───────────────────────────────────────────────────────────────────────┘
       ▼
Results (CalculateJudgesScores / DisplayResults) ──▶ EndGame (3..1) ──▶ IceSkatingGame.CheckForCompletion()

CurlingGame: StartNewStone() ──▶ stone.Launch() ──▶ OnStoneStopped ──▶ UpdateScoresAndTurn() ──▶ EndGame()
MicrogameSession: Ready ──▶ StartGame() + CountdownCoroutine() ──▶ Playing (remainingSeconds) ──▶ Result (Finish)
MedalManager (DontDestroyOnLoad Dictionary<string, MedalType>) ◀── AwardMedal / GetMedal ◀── MainMenuController