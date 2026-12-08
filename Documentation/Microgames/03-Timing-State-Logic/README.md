# Microgame: Ice Skating

## Concept
Ice Skating is a timing, state, and rhythm-reaction mobile microgame in which the player selects and performs a sequence of skating skills within a routine while being scored by a panel of judges.

## Player Action
- Select skating skills from available skill cards/choices (`SkillChoice`, `SkillCard`) during the routine flow.
- Once selected the player begins their routine and follow the instructions on screen.
- Perform the required mobile touch gestures—such as swipes (`SwipeAction`), two-finger taps (`TwoFingerTapAction`), and two-finger drags (`TwoFingerDragAction`)—at the right timing and state window to execute each move cleanly. Currently only a tap with a timed window is in scope.

## Success / Failure
**Success condition:** Selecting and accurately executing routine skills within the timing/state windows accumulates judge scores across categories and meets or exceeds medal score thresholds on completion.  
**Failure condition:** Missing gesture inputs, acting in an invalid state, or ending the routine below the target/medal score threshold results in lower or failed completion feedback.

## Location in Project
- **Scene:** `MobileGameProject/Assets/Scenes/IceSkating`
- **Scripts:** `MobileGameProject/Assets/Scripts/MicroGames/IceSkating`
- **Shared Framework:** `MobileGameProject/Assets/Scripts/Framework`

## Main Programming Focus
This microgame primarily demonstrates:
- Finite state and routine sequencing (`SkatingState`, `RoutineManager`, `IceSkatingGame`)
- Timing windows, gesture recognition, and reaction-based input handling (`SwipeAction`, `TwoFingerTapAction`, `TwoFingerDragAction`, `PlayerController`)
- Data-driven skill modelling, difficulty tiers, and colour mapping (`SkatingSkill`, `Difficulty`, `DifficultyColours`, `SkillManager`, `SkillCategory`, `SkillCategoryValue`)
- Multi-category judge evaluation and dynamic UI presentation (`JudgeManager`, `JudgeData`, `JudgeScoreCategory`, `NewJudgeScript`, `SkillCard`, `SkillChoice`, `SkillDisplay`, `SkillDisplayMode`)
- Session lifecycle and persistent medal progression (`MicrogameSession`, `MicrogameBehaviour`, `MedalManager`, `MedalThresholdsData`, `MedalDisplay`, `MainMenuController`)

## Student-Authored Programming

| Script / File | Main Purpose |
|---|---|
| [IceSkatingGame.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/IceSkating/IceSkatingGame.cs) | Drives the ice skating microgame loop, routine flow, score progression, and framework session/medal integration |
| [RoutineManager.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/IceSkating/RoutineManager.cs) | Sequences skating routines, active skills/moves, and performance progression |
| [JudgeManager.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/IceSkating/JudgeManager.cs) & [NewJudgeScript.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/IceSkating/PrefabScript/NewJudgeScript.cs) | Coordinates judging evaluation, judge prefab instances, feedback, and score reporting across routine performances |
| [SkatingState.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Enum/SkatingState.cs), [SkillAction.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Enum/SkillAction.cs), [SkillCategory.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Enum/SkillCategory.cs) & [SkillDisplayMode.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Enum/SkillDisplayMode.cs) | Defines enum states for the gameplay loop, skill gesture actions, skill categories, and UI display modes |
| [SkillManager.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Framework/Skills/SkillManager.cs), [SkatingSkill.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Framework/Skills/SkatingSkill.cs), [Difficulty.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Framework/Skills/Difficulty.cs), [DifficultyColours.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Framework/Skills/DifficultyColours.cs), [JudgeData.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Framework/Skills/JudgeData.cs) & [SkillCategoryValue.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Framework/Skills/SkillCategoryValue.cs) | Models skating skill properties, difficulty tiers, UI difficulty colour mappings, judge scoring weights, and active skill availability |
| [SkillCard.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/IceSkating/SkillCard.cs), [SkillChoice.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/IceSkating/SkillChoice.cs) & [SkillDisplay.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/IceSkating/SkillDisplay.cs) | Handles player skill selection during a routine and updates dynamic skill UI presentation |
| [JudgeScoreCategory.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Judge/JudgeScoreCategory.cs) | Defines judging score categories and breakdown rules |
| [PlayerController.cs](../../../MobileGameProject/Assets/Scripts/Framework/Player%20Controller/PlayerController.cs) | Routes multi-touch and gesture inputs (`OnPointerPressed`, `OnDragRelease`, `OnTwoFingerTap`, `OnTwoFingerDrag`) based on `[System.Flags]` `InputMode` support |
|[MedalManager.cs](../../../MobileGameProject/Assets/Scripts/Framework/Progression/MedalManager.cs) [MedalThresholdsData.cs](../../../MobileGameProject/Assets/Scripts/Framework/Progression/MedalThresholdsData.cs)[MedalType.cs](../../../MobileGameProject/Assets/Scripts/Framework/Progression/MedalType.cs) [EventResult.cs](../../../MobileGameProject/Assets/Scripts/Framework/Progression/EventResult.cs) & [MedalDisplay.cs](../../../MobileGameProject/Assets/Scripts/Framework/Progression/MedalDisplay.cs) | Evaluates run scores against per-microgame thresholds, stores event results, and persists best medals across scenes |
| [MainMenuController.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/MainMenu/MainMenuController.cs)  |Refreshes `MedalDisplay` badges when returning to the main menu |

This code was authored by me and was not generated by generative AI.


## How the Programming Works

### 1. Routine Sequencing & State Management (`IceSkatingGame.cs`, `RoutineManager.cs`, `SkatingState.cs`)
- **State enum:** `SkatingState` models the discrete phases of the skating loop
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Enum/SkatingState.cs#L1-L9
- **Routine progression:** `RoutineManager` steps through `SkatingState` phases—such as skill selection, active move execution, judging/feedback, and routine completion
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/RoutineManager.cs#L66
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/RoutineManager.cs#L78-L83
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/RoutineManager.cs#L193
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/RoutineManager.cs#L278
- **State gating & reaction window:** State transitions gate when player gestures are accepted, when UI prompts update, and when results are calculated—preventing premature or duplicate move evaluation. A coroutine waits for player input and checks whether the right action is entered within the time limit ([`RoutineManager.cs` lines 323–324](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/RoutineManager.cs#L323-L324)).

### 2. Data-Driven Skill System & Dynamic UI (`SkillManager.cs`, `SkatingSkill.cs`, `SkillCard.cs`, `SkillChoice.cs`, `SkillDisplay.cs`)
- **Skill data model:** `SkatingSkill` pairs required `SkillAction` gestures, `Difficulty` tiers, and `SkillCategoryValue` scoring data ([`SkatingSkill.cs` lines 1–26](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Framework/Skills/SkatingSkill.cs#L1-L26)).
- **Selection grid:** Skills are presented in a grid for player selection based on their corresponding data ([`SkillManager.cs` line 50](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Framework/Skills/SkillManager.cs#L50)).
- **Dynamic skill complexity feedback:** Skill values are generated dynamically so players can see which skills are more complex ([`SkillDisplay.cs` lines 21–43](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/SkillDisplay.cs#L21-L43)).
- **Selection & removal via event and enum:** Combining an event with an enum supports straightforward selection and destruction/removal of skill objects ([`SkillDisplay.cs` lines 45–60](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/SkillDisplay.cs#L45-L60)).
- **LINQ skill selection constraints:** An event uses LINQ to restrict which skills can be selected ([`RoutineManager.cs` lines 115–120](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/RoutineManager.cs#L115-L120)).

### 3. Evaluating Skills & Actions Within a Routine
- **Scope note on gestures vs. click:** Gesture action prefabs and input hooks (`OnDragRelease` / swipe, `OnTwoFingerTap`, and `OnTwoFingerDrag`, mapped to emulator keys `1–4` during PC testing) were set up as scaffolding/placeholder code, but due to time constraints the playable implementation uses click actions.
- **Selected skills list:** Skills are added to or removed from the selected skills `List` ([`RoutineManager.cs` lines 57–59](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/RoutineManager.cs#L57-L59), [line 126](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/RoutineManager.cs#L126)).
- **Routine start after countdown:** After an initial countdown, a routine containing one or more skills begins ([`RoutineManager.cs` line 194](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/RoutineManager.cs#L194)).
- **Skill & action iteration:** The routine fetches the next current skill and steps through each action in that skill, moving on to the next skill once all actions finish ([`RoutineManager.cs` line 226](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/RoutineManager.cs#L226), [lines 234–241](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/RoutineManager.cs#L234-L241)).
- **Reaction timer & progress bar feedback:** A reaction timer starts for the player while updating the progress bar colour to reflect remaining time; if time expires, the routine advances to the next action ([`RoutineManager.cs` lines 288–334](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/RoutineManager.cs#L288-L334)).
- **Action validation:** If the player responds in time, the input is compared against the expected action, updating action counts (correct or incorrect) before advancing to the next action ([`RoutineManager.cs` lines 356–387](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/RoutineManager.cs#L356-L387)).

### 4. Judging Evaluation & Score Calculation (`JudgeManager.cs`, `JudgeData.cs`, `JudgeScoreCategory.cs`, `NewJudgeScript.cs`)
- **Routine accuracy calculation:** Once the routine ends, accuracy is calculated from `successfulActions` and `failedActions` and passed to each judge for comparison ([`RoutineManager.cs` lines 419–440](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/RoutineManager.cs#L419-L440)).
- **Unfilled routine time adjustment:** Scoring accounts for incomplete routine timers—for example, when a routine finishes under the full 15-second window ([`RoutineManager.cs` lines 444–459](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/RoutineManager.cs#L444-L459)).
- **Category weightings, skill difficulty & judge bias:** Each judge applies category weightings, bias weightings adjusted against skill difficulty, and individual judge bias ([`RoutineManager.cs` lines 462–487](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/RoutineManager.cs#L462-L487)).
- **Sorting, averaging & final score UI:** Results are sorted highest-first and averaged to compute the final score and update the UI ([`RoutineManager.cs` lines 489–510](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/347ec0c90eb51646a91de6f5a572e1c8b770431e/MobileGameProject/Assets/Scripts/MicroGames/IceSkating/RoutineManager.cs#L489-L510)).

### 5. Session & Medal Progression Integration (`MedalManager.cs`, `MedalThresholdsData.cs`, `MainMenuController.cs`)
- At the end of the routine, `IceSkatingGame` submits the final score against its `MedalThresholdsData` asset (`Bronze`, `Silver`, `Gold`) via `MedalManager`, ensuring higher earned medals persist across scenes without being overwritten by lower replay scores.

## Development Decisions
- **Explicit State Enum (`SkatingState`) & Coroutine Reaction Gating (`RoutineManager`):** Using `SkatingState` alongside a reaction-window coroutine in `RoutineManager` controls when inputs are accepted, when progress bar colours and UI prompts update, and when judging runs—preventing premature or duplicate move evaluation and enforcing per-action time limits.
- **Data-Driven Skills, Events & LINQ Selection Constraints (`SkatingSkill`, `SkillManager`, `RoutineManager`):** Modelling skills with actions, difficulty tiers, and category values while using events and LINQ to restrict skill selection keeps routine rules flexible without hardcoding separate move branches.
- **Dynamic UI Generation & Complexity Feedback (`SkillDisplay`, `SkillCard`, `SkillChoice`):** Populating skill grids and dynamic skill-complexity feedback from skill data avoids duplicating static UI elements across routine steps.
- **Scoping Down Multi-Touch Gesture Prefabs to Click Actions:** Gesture action prefabs and input hooks (`OnDragRelease`, `OnTwoFingerTap`, `OnTwoFingerDrag`) were set up during development, but time constraints led to scoping the playable build to click actions with difficulty-scaled timing while retaining the gesture scaffolding for future expansion.
- **Accuracy, Timer-Fill Adjustment & Judge Bias Scoring (`RoutineManager`, `JudgeData`, `JudgeManager`):** Combining action accuracy (`successfulActions` vs. `failedActions`), incomplete routine time (such as routines under 15 seconds), difficulty adjustments, and individual judge category/bias weights—then sorting highest-first and averaging—rewards both precision and routine pacing.
- **Data-Driven Medal Thresholds (`MedalThresholdsData`):** Using per-microgame threshold `ScriptableObject` assets with `MedalManager` allows difficulty tuning without modifying gameplay scripts while preserving best earned medals.

## Testing
Tested Ice Skating across PC emulator sessions (using keys `1–4` for pointer, drag/swipe, two-finger tap, and two-finger drag inputs), physical Android device builds, and NUnit EditMode unit tests (`IceSkatingGameTests`, `InputProfileTests`, `MedalTests`, and `MicroGameSessionTest`). Detailed test tables, fault logs, and supporting evidence are recorded in:

- [Testing Documentation](../../../Evidence/Testing/README.md)
- [Performance Documentation](../../../Evidence/Performance/README.md)


## Development History
**Relevant feature branch:** `feature/IceSkatingGame` 
**Relevant feature branch:** `feature/IceSkating_SkillSelection` 

**Relevant pull requests:**

- `#9` (`Feature/Ice Skating Game`) – First implementation of Ice Skating microgame (scene, sprites/materials, judge prefabs, skill data system, difficulty colour coding, dynamic UI generation, feedback system, Android testing)
- `#41` (`Feature/ice skating skill selection`) – Ice skating skill selection updates
- `#42` (`Feature/game feedback bug fixing`) – Gameplay and feedback refinements


**Important commits:**
- `[527be73c3e7a884d9a12c014c793c6d6727b6bf0]` — Initial Ice Skating microgame implementation (scene, judge prefabs, skill data & dynamic UI, gesture actions, Android testing)
- `[465d1701fa8f51d048572daa84a5a16ad80b5106]` — Ice Skating integration and gameplay refinements

## Current Limitations
- Multi-touch gesture timing sensitivity (`TwoFingerTapAction`, `TwoFingerDragAction`) differs between PC keyboard emulation (`1–4`) and physical touchscreens, requiring careful threshold tuning.
- SwipeAction, TwoFingerTapAction & TwoFingerDragAction are considered out of scope for this implementation - current playable demo only uses click with timing changing depending on skill difficulty
- Automated test coverage focuses on EditMode configuration/data validation (`IceSkatingGameTests`); PlayMode tests for end-to-end routine timing and multi-touch gesture sequences can be expanded further.

## Demonstration

[Watch Ice Skating Gameplay Video](../../../Evidence/Media/IceSkating-Gameplay.mp4)

