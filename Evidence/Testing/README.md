# Testing and Debugging

This document records representative evidence of testing and debugging across the microgame collection.

Testing should focus on meaningful risks, behaviours and edge cases rather than producing a large generic checklist.

## Play Testing Feedback

24 Issues raised in git hub based on user play testing feedback

[Download play testing feedback data](./Game_Feedback.xlsx)


## Testing Overview

| Microgame / System | Test Focus | Technique Used | Result |
|---|---|---|---|
| Slalom (`MoveGates`, `StartTimer` / `CountdownCoroutine`) | Countdown sequence (`"3"`, `"2"`, `"1"`, `"GO!!!"`), `countdownText` null guard, and `isTimerStarted` gating before gate scrolling | Structured playtesting & Unity Console / state inspection | Passed — gates stay stationary until countdown completes and `isTimerStarted` becomes `true`; missing text falls back cleanly to `Phase.Playing` |
| Slalom (`GatesPrefabManager`, `PrefabManager`, `GateConnection`) | Procedural gate compatibility (`[System.Flags]`), outer-column bias, boundary clamping, and `11`-slice streaming (`OnGateExitedTop` + `Destroy`) vs. `62` upfront clones | Unity Profiler, Hierarchy/clone inspection & playtesting | Passed after iteration — reduced active slices from `62` to `11` (`7.91 ms` to `5.44 ms` sampled CPU) and prevented off-screen/centre-clustered spawns |
| Slalom (`SlalomGame`, `GateSuccess`, `SlowdownTriggerManager`) | `"Player"` trigger tag filtering, score/completion progression, and off-piste speed reduction + non-blocking `Handheld.Vibrate()` coroutine without duplicate coroutines | Structured playtesting & coroutine/state checks | Passed — entering off-piste slows slope speed and starts vibration once; returning to piste stops the coroutine and resets `isOffPiste` |
| Shared Framework & Progression (`PlayerController`, `MedalManager`, `MainMenuController`) | `[System.Flags]` input routing, editor keyboard fallback, score-to-medal thresholds, and non-regressing best-medal persistence across scenes | Structured playtesting & scene-transition checks | Passed after tuning — extended session duration and medal thresholds after playtesting found runs too short; lower replays no longer overwrite higher medals |

## Automated Unit Testing (NUnit)

Automated NUnit EditMode test suites verify pure logic and data contracts quickly without requiring a full scene playthrough:

- **`SlalomGameTests` (5 tests):** Verifies valid `GateConnection` (`Position1`–`Position13`) bitmask matches, rejection of incompatible column masks, non-matching `GateConnection.None` behaviour, column boundary clamping (`1..13`), and score threshold evaluation against `MedalThresholdsData` (`Unranked`, `Bronze`, `Silver`, `Gold`).[cite: 13]
- **`ShootingGameTests` (4 tests):** Verifies `Shooting` `InputMode` flags (`Click | Drag` without other modes), score accumulation on target hits (`10 * 3 = 30`), `Vector2` play-area clamping (`X` in `-4..4`, `Y` in `-2.5..2.5`), and `MedalThresholdsData` tier evaluation (`Unranked`, `Bronze`, `Silver`, `Gold`).[cite: 12]
- **`IceSkatingGameTests` (5 tests):** Verifies `InputMode` flag combinations (`Drag | Click` excluding `DoubleClick` and `TwoFingerTap`), rink position clamping (`X` in `-5..5`, `Y` in `-3.5..3.5`), glide speed clamping (`Mathf.Min(9f, 6f + 5f)`), checkpoint and trick score accumulation, and `MedalThresholdsData` tier evaluation (`Unranked`, `Bronze`, `Silver`, `Gold`).[cite: 7]
- **`CurlingGameTests` (5 tests):** Verifies `Curling` `InputMode` flags (`Drag | DragRelease` without other modes), launch speed clamping (`1f..12f`), lane position clamping (`-3f..3f`), target distance scoring tiers (`50`, `25`, `10`, `0`), and `MedalThresholdsData` tier evaluation (`Unranked`, `Bronze`, `Silver`, `Gold`).[cite: 6]
- **`InputProfileTests` (20 tests):** Tests individual `InputMode` flag detection (`None`, `Click`, `DoubleClick`, `Drag`, `DragRelease`, `TwoFingerDrag`, `TwoFingerTap`), flag combinations (`Click | Drag`, `Click | DragRelease`, all flags), non-containment/inequality assertions, and profile flag sets (`Slalom`, `Shooting`, `Curling`, and `Mobile` two-finger inputs).[cite: 8]
- **`MovementProfileTests` (15 tests):** Tests `Mathf.Clamp` boundary limits (`X` in `-2.3..2.3`, `Y` in `-3..3`), relative min/max bound calculations from a starting `Vector3`, horizontal/vertical axis locking (`min`/`max` offset `0f`), positive acceleration (`> 0f`), and `min < max` bound ordering.[cite: 11]
- **`MedalTests` (20 tests):** Verifies `MedalType` tier ordering (`Gold > Silver > Bronze > Unranked`), enum equality/inequality checks, enum value count (`4`), and membership of `Gold`, `Silver`, `Bronze`, and `Unranked`.[cite: 9]
- **`MicroGameSessionTest` (4 tests — 1 `[Test]` and 3 `[TestCase]` runs):** Tests `MicrogameSession.TickDown(remaining, deltaTime)` subtracting frame time and returning `>= 0f` across positive, zero-boundary, and negative remaining time cases.[cite: 10]

**Supporting evidence:** 

### Slalom

![Slalom unit test results](Slalom.jpg)

### Shooting

![Shooting unit test results](Shooting.jpg)

### Curling

![Curling unit test results](Curling.jpg)

### Ice Skating

![Ice Skating unit test results](IceSkating.jpg)


## Debugging Example 1

### Problem
Spawning all `62` gate slices up front created unnecessary off-screen clones and per-frame `PrefabManager.Update()` overhead during active gameplay.

![60 Clones](Before.jpg)


### Reproduction
Load the Slalom scene and profile a full play session with all pre-generated gate slices present versus streaming active slices as they pass the top boundary.

### Diagnosis
Inspected active clone counts in the Hierarchy and sampled CPU time in the Unity Profiler before and after introducing top-exit detection and replacement spawning.

![60 Clones](62ClonesOnScreen.jpg)

### Cause
Gate slices remained alive/loaded rather than raising an exit event and being destroyed once they crossed the top boundary while spawning a single replacement slice to maintain `11` active slices (`2` start + `9` procedural).

### Fix
Added top-exit detection and `Destroy(gameObject)` in `PrefabManager`, subscribed `GatesPrefabManager` to `OnGateExitedTop` to spawn a replacement slice, and updated active slice seeding to `11`.


![11 Clones Created](11ClonesCreated.jpg)

### Validation
Re-ran Profiler captures and playtests confirming active slices stay at `11` (`62ClonesOnScreen` -> `11ClonesCreated` / `DestroyingTheObject`), replacement gates spawn continuously on exit, and sampled CPU time improved from `7.91 ms` to `5.44 ms`.

![After](After.jpg)

### Repository Evidence
**Commit:** `c8526e7dd15193f0e1d25fe10753db6c1596e0a2`  
**Pull request:** #43

**Supporting evidence:** 
`Evidence/Performance/` (`Before.jpg`, `After.jpg`, `62ClonesOnScreen.jpg`, `11ClonesCreated.jpg`, `DestroyingTheObject.jpg`)   

## Debugging Example 2

### Problem
Procedural gate selection clustered gates toward the centre column or risked spawning outside valid play-area bounds, while upward/downward touch play risked finger occlusion near the player sprite.

### Reproduction
Run repeated Slalom sessions observing gate column distribution, edge spawns near screen boundaries, and touch steering near the bottom of the viewport.

### Diagnosis
Reviewed `GatesPrefabManager` column (`location`) updates, `[System.Flags]` candidate filtering (`List<GateDefinition>`), boundary limits, and touch-input ergonomics during playtesting.

### Cause
Unbiased random selection favoured central columns, boundary protection was needed after bias adjustments, and bottom-to-top or finger-obscured layout reduced readability during active steering.

### Fix
Added outer-column bias, enforced play-area boundary protection after candidate filtering, adjusted vertical scroll/orientation behaviour for clear sprite visibility, and tuned session duration and medal thresholds based on playtest pacing feedback.

### Validation
Verified across repeated play sessions that gates vary across columns without off-screen spawns, player steering remains unobstructed, and medal thresholds match the longer session window.

### Repository Evidence
**Commit:** `236f79894700306c74214b2ba132a77afea200b9`  
**Pull request:** `#39` (`Feature/slalom game added sprites`) and `#42` (`Feature/game feedback bug fixing`)  
**Supporting evidence:** `Evidence/Testing/`  

## Regression Testing
After changes in `Feature/game feedback bug fixing` and `Feature/profiling optimisation`, re-ran NUnit unit tests (`SlalomGameTests`, `InputProfileTests`, `MovementProfileTests`, `MedalTests`, `MicroGameSessionTest`) and playtests covering countdown gating (`isTimerStarted`), `"Player"` trigger scoring and off-piste slowdown/haptic toggle, `PlayerController` input mode checks and keyboard fallback, and returning to the main menu to confirm `MedalManager` retains highest earned medals via `MedalDisplay`.

## Evaluation
Combining automated NUnit unit tests with structured playtesting and Unity Profiler snapshots gave strong coverage across deterministic rules and live scene behaviour: unit tests quickly validated bitwise flag masks (`GateConnection` and `InputMode`), movement clamping, timer tick clamping, and medal thresholds, while playtesting and Profiler captures caught gameplay pacing, sprite visibility, and active clone overhead (`62 -> 11`). Remaining gaps to address in future work include PlayMode physics/coroutine tests, physical mobile device verification of `Handheld.Vibrate()`, and null/range guards flagged in Current Limitations.

## Debugging Example 3

### Problem
Win / Lose completion text not showing in result panel when game is completed.

### Reproduction
Run repeated curling game sessions, no text showing.

### Diagnosis
No variable serialize field for resultText
Added:
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/b2cf9be74989d2a3fa0d2e6e4d863b6e1b632eb8/MobileGameProject/Assets/Scripts/MicroGames/Curling/CurlingGame.cs#L25

When the game is initially loaded the game runs fine until the end of the game session, then this error:

![Error](Error_MissingComponent.jpg)

### Cause
When the serialize field was created it wasn't populated with an object

### Further Diagnosis

Now the game doesn't error when completed but the medal awarded display isn't correct:

![ResultNotDisplayed](ResultNotDisplayed.jpg)

Use IED debugging tools to diagnose.

As I know that medal is the value that needs populating, I added medal to the watchlist and added a breakpoint to the code before running the debugger

![Breakpoint](Breakpoint.jpg)


And added a debug message:

![Added Debug Message](AddDebug.jpg)

When the code segment is run the output log is:

![Debug Log Value Outputted](DebugLogvalueoutputted.jpg)

The breakpoint is hit and the medal is being awarded correctly:

![Medal Awarded Correctly: Bronze](MedalAwrdedCorrectly-Bronze.jpg)MedalAwrdedCorrectly-Bronze.jpg

For proof testing purposes I know the medal type within the game is bronze I only want to check if the medal has changed:

![Conditional Breakpoint](ConditionalBreakpoint.jpg)

### Cause
Unbiased random selection favoured central columns, boundary protection was needed after bias adjustments, and bottom-to-top or finger-obscured layout reduced readability during active steering.

### Fix
So the logic is correct - the output is incorrect, I need to check the object population code, as we can see there is no $ sign before the string, so the variable isn't being interpreted:

![Values Correct Review Code](ValuesCorrectReviewCode.jpg)

### Validation
For proof testing purposes I know the medal type within the game is bronze I only want to check if the medal has changed:

![Conditional Breakpoint](ConditionalBreakpoint.jpg)

## Regression Testing
After changes in `Feature/game feedback bug fixing` and `Feature/profiling optimisation`, re-ran NUnit unit tests (`SlalomGameTests`, `InputProfileTests`, `MovementProfileTests`, `MedalTests`, `MicroGameSessionTest`) and playtests covering countdown gating (`isTimerStarted`), `"Player"` trigger scoring and off-piste slowdown/haptic toggle, `PlayerController` input mode checks and keyboard fallback, and returning to the main menu to confirm `MedalManager` retains highest earned medals via `MedalDisplay`.

## Evaluation
Combining automated NUnit unit tests with structured playtesting and Unity Profiler snapshots gave strong coverage across deterministic rules and live scene behaviour: unit tests quickly validated bitwise flag masks (`GateConnection` and `InputMode`), movement clamping, timer tick clamping, and medal thresholds, while playtesting and Profiler captures caught gameplay pacing, sprite visibility, and active clone overhead (`62 -> 11`). Remaining gaps to address in future work include PlayMode physics/coroutine tests, physical mobile device verification of `Handheld.Vibrate()`, and null/range guards flagged in Current Limitations.


## AI-Assisted Testing or Debugging
Use this section to note any specific prompts, test ideas, or diagnostic checks explored with AI assistance, and verify all code behaviour and Profiler/playtest outcomes directly in Unity.

**Relevant evidence:**

- `Evidence/Performance/`
