# Timing, State, and Logic

## Game Title

Slalom (and Shared Microgame Session, Progression & Microgame State Logic)

## Overview

Timing, state, and logic across `MobileGameProject` are coordinated through `MicrogameSession`, `MicrogameBehaviour`, `SlalomGame`, `ShootingGame`, `IceSkatingGame`, `TargetTapGame`, `MedalManager`, `MainMenuController`, and `SceneNavigator`. In `featureSlalomSprites`, `MicrogameSession` manages session phases (`Ready`, `Playing`, `Result`) and countdown/timer state, `SlalomGame` handles end-of-session medal awarding and `Win()` / `Lose()` transitions, and `IceSkatingGame` is added alongside `SceneNavigator.OpenIceSkatingGame()` and `SkatingSkill` / `SkillManager` assets.

**Primary Technical Area:** Timing, State, and Logic

**Key Concepts:**

- Session State Machine & Countdown Coroutine (`MicrogameSession`, `Phase.Ready`, `Phase.Playing`, `Phase.Result`, `CountdownCoroutine`, `isTimerStarted`, `remainingSeconds`)
- Microgame Lifecycle & Outcomes (`MicrogameBehaviour`, `Begin`, `End`, `Win`, `Lose`, `OnPointerPressed`, `SlalomGame.End`, `CalculateMedal`, `CheckForCompletion`)
- Medal Progression & Menu State (`MedalType`, `MedalThresholdsData`, `MedalManager`, `AwardMedal`, `GetMedal`, `MainMenuController.RefreshMedals`)
- Scene Navigation (`SceneNavigator`, `"IceSkating"`, `OpenIceSkatingGame`, `Replay`, `OpenMenu`)
- Microgame Logic (`SlalomGame`, `ShootingGame`, `IceSkatingGame`, `TargetTapGame`, `SkillManager`)

---

## How It Works

`MicrogameSession` tracks `Phase { Ready, Playing, Result }`, `remainingSeconds` (initialised from `durationSeconds`, default `10f`), and `isTimerStarted` (`false` until countdown completes):
- `Awake()` sets `currentPhase = Phase.Ready`, shows `readyPanel`, hides `playArea`, hides `playArea3D` if non-null, hides `resultPanel`, and clears `timerText`.
- `StartGame()` checks `currentPhase == Phase.Ready && game != null`, sets `remainingSeconds = durationSeconds`, hides `readyPanel`, activates `playArea` and `playArea3D` (if non-null), hides `resultPanel`, starts `CountdownCoroutine()` (`"3"`, `"2"`, `"1"`, `"GO!!!"` stepped by `durationCountdownStep`, then clearing `countdownText`, setting `currentPhase = Phase.Playing`, and setting `isTimerStarted = true`), and calls `game.Begin(this)`.
- `Update()` runs only during `Phase.Playing`, decrements `remainingSeconds` via `Mathf.Max(0f, remainingSeconds - Time.deltaTime)`, updates `timerText`, and calls `Finish(false)` when `remainingSeconds <= 0f`.
- `Finish(bool won)` transitions to `Phase.Result`, calls `game.End()`, deactivates `playArea` and `playArea3D`, shows `resultPanel`, and sets `resultText` to `"You Win!"` or `"Your time is up!"`.

`MicrogameBehaviour` provides `IsRunning` (`protected set`), `Session` (`protected set`), virtual `OnPointerPressed()`, `Begin(MicrogameSession)`, `End()`, and protected `Win()` / `Lose()` (`Session.Finish(true/false)` when `IsRunning`).
- `SlalomGame` overrides `End()` to calculate the medal from `thresholds` (`gameConfig.medalThresholds`), call `MedalManager.Instance.AwardMedal(gameName, medal)`, call `Win()` when `medal != MedalType.Unranked` or `Lose()` when `Unranked`, and set `base.IsRunning = false`. It also updates `lastGateSpawnLocation` in `Update()` when `IsRunning`, evaluates `score > gameConfig.medalThresholds.gold` in `CheckForCompletion()`, and updates next-medal target text in `UpdateProgress()`.
- `ShootingGame` and `IceSkatingGame` extend `MicrogameBehaviour`, map `OnPointerPressed()` to `ShotFired()`, calculate medals against `thresholds`, award medals via `MedalManager.Instance.AwardMedal(gameName, medal)`, update progress/feedback, and call `Win()` in `CheckForCompletion()`. `IceSkatingGame` sets `score = 5` in `Awake()`, and `SkillManager` lays out a 3x3 grid of `SkatingSkill` assets coloured by `DifficultyColours.Colours[skillDifficulty]`.
- `TargetTapGame` manages `score`, `reactionTimer`, `currentSize` shrinking at `shrinkPerSecond`, decoy toggling (`decoyPenalty = -2`), point/rating calculation (`3`/`2`/`1` based on `reactionTimer <= 0.5f` / `<= 1f`), and `Win()` when `score >= scoreToWin`.

`MedalManager` (`DontDestroyOnLoad` singleton) stores `Dictionary<string, MedalType>` and only upgrades `medals[eventName]` when `GetMedal(eventName) <= medal`. `MainMenuController` reads `MedalManager.Instance.GetMedal(medalDisplay.eventName)` in `Start()` to set badge colours and labels (`"1"`, `"2"`, `"3"`, `"U"`). `SceneNavigator` loads microgame and menu scenes including `"IceSkating"` via `OpenIceSkatingGame()`.

---

## Architecture

```text
SceneNavigator (OpenIceSkatingGame / OpenSlalomGame / OpenMenu / Replay)
    │
    ▼
MicrogameSession (Ready -> CountdownCoroutine -> Playing -> Result)
    ├──▶ game.Begin(this) ──▶ MicrogameBehaviour (IsRunning, Win(), Lose(), OnPointerPressed())
    │                             ├──▶ SlalomGame (End() -> CalculateMedal -> AwardMedal -> Win/Lose)
    │                             ├──▶ ShootingGame / IceSkatingGame (ShotFired -> AwardMedal -> Win)
    │                             └──▶ TargetTapGame (TapTarget -> scoreToWin -> Win)
    └──▶ game.End() & resultPanel ──▶ MedalManager (DontDestroyOnLoad) ◀── MainMenuController.RefreshMedals()


## Student-Authored Evidence (LO3)

| Script | Purpose |
|---|---|
| `SlalomGame.cs` | Manages `Slalom` scoring, piste/off-piste state, `CheckForCompletion()`, `UpdateProgress()`, and `End()` medal/win/lose handling |
| `IceSkatingGame.cs` | Implements `IceSkatingGame` lifecycle (`Begin`, `OnPointerPressed`, `ShotFired`, `CalculateMedal`, `CheckForCompletion`, `ShowFeedback`, `UpdateProgress`) |
| `SkillManager.cs` | Instantiates and positions a 3x3 grid of `SkatingSkill` UI items and applies `DifficultyColours` and skill bar heights |
| `SkatingSkill.cs` / `Difficulty.cs` / `DifficultyColours.cs` | Data definitions and difficulty-to-colour mapping for Ice Skating skills |
| `ShootingGame.cs` | Implements `ShootingGame` scoring, feedback, progress, medal calculation, and completion |
| `TargetTapGame.cs` | Implements shrinking-target timing, reaction scoring, decoy penalties, and win condition |
| `MedalManager.cs` / `MedalType.cs` / `MedalThresholdsData.cs` / `EventResult.cs` / `MedalDisplay.cs` | Tracks and awards non-regressing medals across events |
| `MainMenuController.cs` | Refreshes main menu medal badges and labels from `MedalManager` |
| `MicrogameBehaviour.cs` / `MicrogameSession.cs` / `SceneNavigator.cs` | Shared microgame lifecycle, phase/timer/countdown state, and scene navigation |

---

## Programming Concepts

| Concept | Use |
|---|---|
| State Machines & Enums | `MicrogameSession.Phase` (`Ready`, `Playing`, `Result`), `MedalType` (`Unranked`–`Gold`), `Difficulty` (`Easy`–`Expert`) |
| Coroutines & Timers | `CountdownCoroutine()`, `VibrateWhileOffPiste()`, `remainingSeconds`, `Time.deltaTime`, `isTimerStarted` |
| Inheritance & Polymorphism | `MicrogameBehaviour` base class with `Begin`, `End`, `OnPointerPressed`, `Win`, `Lose` |
| Dictionaries & Singletons | `MedalManager.Instance` (`DontDestroyOnLoad`) with `Dictionary<string, MedalType>` rank-guard logic |
| UI & Grid Layout Calculation | `MicrogameSession` panels/TMP text, `MainMenuController`, `SkillManager` 3x3 cell positioning and `RectTransform` sizing |

---

## Design Decisions & Known Limitations

### Session Phases, Medal Progression & Ice Skating Integration

`MicrogameSession` centralises countdown and timer state before exposing `isTimerStarted` and invoking `game.Begin(this)` / `game.End()`, while `SlalomGame.End()` ties session completion to `MedalManager.Instance.AwardMedal(...)` and `Win()` / `Lose()`. `IceSkatingGame` and `SceneNavigator.OpenIceSkatingGame()` add the Ice Skating microgame entry point and skill UI components.

### Known Limitations to Address

- `MicrogameSession.Finish(bool won)` calls `playArea3D.SetActive(false)` without a null check on `playArea3D`, and `Awake()` / `StartGame()` do not null-check `readyPanel`, `playArea`, `resultPanel`, or `timerText`.
- `MedalManager` only stores medals in memory for the current run (no persistence across restarts) and `MainMenuController.RefreshMedals()` assumes `MedalManager.Instance` and `medalDisplay.medalImage` / `medalText` are non-null.
- `SlalomGame.CheckForCompletion()` checks `score > gameConfig.medalThresholds.gold` (strictly greater than `gold`), `SlalomGame.Awake()` does not null-check `gameConfig`, and `CalculateMedal()` in `SlalomGame`, `ShootingGame`, and `IceSkatingGame` does not null-check `thresholds`.
- `ShootingGame.Awake()` and `IceSkatingGame.Awake()` set `score = 5` and immediately call `Win()` on the first `ShotFired()` regardless of `score`.
- `SceneNavigator.Load(string sceneName)` is unused by `Open*` methods and calls `SceneManager.LoadSceneAsync` twice if invoked.

---

## Testing Summary

| Test / Check | Status |
|---|---|
| `MicrogameSession` countdown, `isTimerStarted`, timer expiry & `Finish` state flow | IMPLEMENTED / VERIFY SCENE REFS |
| `SlalomGame.End()` medal awarding & `Win()` / `Lose()` transitions | IMPLEMENTED |
| `MedalManager` rank comparison & `MainMenuController` medal display | IMPLEMENTED |
| `SceneNavigator.OpenIceSkatingGame()` & `IceSkatingGame` / `SkillManager` setup | ADDED |
| EditMode unit tests (`MedalTests`, `InputProfileTests`, `MovementProfileTests`) | ADDED |

---

## AI Assistance

AI was used for:

- Discussing session state flow, medal progression structure, and microgame architecture
- Reviewing edge cases and formatting portfolio documentation

The gameplay systems presented as LO3 evidence were implemented and tested by the student.


