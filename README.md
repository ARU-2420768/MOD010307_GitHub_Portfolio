# MOD010307 Mobile Game Programming

## Microgame Programming Portfolio

**Student ID: 2420768**  
**Module:** MOD010307 Mobile Game Programming  
**Engine / Version: Unity 6.3**  
**Programming Language: C#**  
**Final Release / Tag:**   v1.0
**Final Commit:**  e4f595b2c0f4183733643b89c5d0da747ceb8342

---

## About this repository

This repository contains my assessment work for MOD010307 Mobile Game Programming.

The project consists of four short mobile microgames developed within a shared framework. Each microgame focuses on a different area of game programming.

This repository also contains evidence of:

- programming knowledge and application;
- use of game-engine features;
- student-authored programming;
- testing and debugging;
- iterative development using Git and GitHub;
- performance profiling and optimisation;
- responsible use of generative AI where permitted.

The repository history, branches and pull requests form part of the assessment evidence.

## Programming Concepts Demonstrated

| Concept | Evidence |
|---|---|
| Variables & Data Types | Gate/slope speeds, score tracking, `isOffPiste` / `isTimerStarted` flags, and gate/player positions |
| Methods & Parameters | `CreateNewGateFromPrefab()`, `UpdateProgress()`, `ShowFeedback()`, `StartTimer()` |
| Conditions | Gate pass/miss checks, piste vs. off-piste state checks, boundary guards, and movement clamping |
| Classes & Encapsulation | `SlalomGame`, `PlayerController`, `MoveGates`, `PrefabManager`, `GatesPrefabManager` |
| Enums & `[System.Flags]` | `GateConnection` bitwise column flags, `InputMode` flags, and `MedalType` tiers |
| ScriptableObjects | `GateDefinition`, `GameConfigurationData`, `InputProfileData`, `MovementProfileData`, `MedalThresholdsData` |
| Arrays & Collections | Gate prefab arrays (`11` active slices seeded from `2` start + `9` procedural) and `List<GateDefinition>` filtering |
| Loops | Seeding initial gate slices and iterating through candidate gates during procedural generation |
| Vectors & Math | `Vector3.up` / `Vector3.down` slice movement, positional offsets, and clamping |
| Delta Time | Frame-rate independent movement and interpolation using `Time.deltaTime` |
| Physics Triggers & Events | 2D trigger callbacks (`OnTriggerEnter2D`), `UnityEvent` triggers (`GateSuccess`, `SlowdownTriggerManager`), and `OnGateExitedTop` exit events |
| Coroutines & Async Timing | Countdown sequencing (`CountdownCoroutine()`) and non-blocking off-piste `Handheld.Vibrate()` haptic feedback |
| Inheritance & Overrides | Extending shared framework classes/hooks (`MicrogameBehaviour`, `Begin()` override, virtual input overrides) |
| Object Lifecycle | Runtime `Instantiate()`, `Destroy()` on top exit, and cross-scene persistence (`MedalManager`) |
| Input System & Haptics | Pointer/drag/button/keyboard input routing (`PlayerController`, `InputButtonController`) and `Handheld.Vibrate()` |

---

# Microgames

## 1. Movement and Control

**Game title: Slalom**  

**Location:** [Microgame documentation](Documentation/Microgames/01-Movement-Control/README.md)

**Main technical focus:**  
Player movement, navigation using input, vectors, delta time and game state. Extended with data-driven procedural gate generation, configurable movement profiles and medal progression.

### Primary student-authored scripts

- [`SlalomGame.cs`](MobileGameProject/Assets/Scripts/MicroGames/Slalom/SlalomGame.cs) – Core microgame logic, Begin() override, score tracking, medal evaluation, framework integration
- [`GateDefinition.cs`](MobileGameProject/Assets/Scripts/MicroGames/Slalom/Framework/GateDefinition.cs) – ScriptableObject gate configuration (prefab, spawn behaviour, connection rules)
- [`GatesPrefabManager.cs`](MobileGameProject/Assets/Scripts/MicroGames/Slalom/GatesPrefabManager.cs) – Procedural gate selection, compatibility validation and spawning
- `GatePassed.cs` / `GateMissed.cs` – No longer in code base - Success / failure detection and scoring feedback
- `GateSuccess.cs` – No longer in code base - Success / failure detection and scoring feedback
- `PrefabManager.cs` – No longer in code base - prefab destruction and movement
- `SlalomPlayer.cs` – No longer in code base - onvalidate detection to match child sprites of player
- [`SlowdownTriggerManager.cs`](MobileGameProject/Assets/Scripts/MicroGames/Slalom/SlowdownTriggerManager.cs) – OnTriggerEvent driven event raised to slow / increase player speed
- [`MoveGates.cs`](MobileGameProject/Assets/Scripts/MicroGames/Slalom/MoveGates.cs) – Gate movement, speed control and lifetime management
- [`GateScript.cs`](MobileGameProject/Assets/Scripts/MicroGames/Slalom/GateScript.cs) – Trigger-based interaction, side identification via enums, visual feedback
- [`GateConnection.cs`](MobileGameProject/Assets/Scripts/MicroGames/Slalom/Framework/GateConnection.cs) – System Flags shwoing which locations (columns) the game slices can be deployed into
- Player movement / generic player controller – Input handling, vector-based movement, speed and rotation settings driven by `MovementProfile`
- Supporting framework scripts: countdown (`MicrogameSession`), scene navigation (`SceneNavigator`), medal integration


### Key pull requests

- [#3](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/pull/3) (`Feature/slalom game`) – Initial Slalom microgame (scene, player, gates, countdown timer, physics migration from UI Canvas to 3D play area, TextMeshPro UI)
- [#4](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/pull/4) (`Feature/movement controls`) – Player movement controller, progress/feedback text and Android build testing
- [#5](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/pull/5) (`Feature/progression`) – Progression / medal framework integration (`ScriptableObject` thresholds, `MedalManager`, main-menu display)
- [#7](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/pull/7) (`feature/GameConfiguration`) – Data-driven game configuration system (`GameConfiguration`, `InputProfile`, `MovementProfile`)
- [#8](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/pull/8) (`Feature/UnitTesting`) – Unit tests for framework data assets and assembly definition (`MicrogameCourse.asmdef`)
- [#39](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/pull/39) (`Feature/slalom game added sprites`) – Gate triggers, `UnityEvent` wiring, piste/off-piste speed & vibration, procedural gate generation, and scroll direction update
- [#42](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/pull/42) (`Feature/game feedback bug fixing`) – Input, session, and gameplay refinements
- [#43](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/pull/43) (`Feature/profiling optimisation`) – Slalom `62 -> 11` active gate slice streaming and profiler comparison

---

## 2. Physics and Interaction

**Game title: Shooting** (Shooting microgame)  
**Location:** [Microgame documentation](Documentation/Microgames/02-Physics-Interaction/README.md)

**Main technical focus:**  
Physics-based gameplay using raycasting, forces / offsets, camera systems, collisions / hit detection and related systems. Extended with mobile button controls and wind calibration.

### Primary student-authored scripts

- [`ShootingGame.cs`](MobileGameProject/Assets/Scripts/MicroGames/Shooting/ShootingGame.cs) – Core gameplay loop, overrides for directional / button input, scoring, medal evaluation, scope calibration state, raycast-based shooting and target hit detection
- [`Target.cs`](MobileGameProject/Assets/Scripts/MicroGames/Shooting/Target.cs) – State manager for target
- [`WindManager.cs`](MobileGameProject/Assets/Scripts/MicroGames/Shooting/WindManager.cs) – Wind / calibration manager – Wind adjustment, scope calibration detection and shot offset logic
- [`ZoomCameraManager.cs`](MobileGameProject/Assets/Scripts/MicroGames/Shooting/Camera/ZoomCameraManager.cs) – Scope zoom camera system, anchoring to game object, tracking movement, shake action and zoom FOV controls, dedicated camera + render texture
- [`TargetState.cs`](MobileGameProject/Assets/Scripts/MicroGames/Shooting/Enum/TargetState.cs) – Enum for target state
- [`InputButtonController.cs`](MobileGameProject/Assets/Scripts/Framework/Input/InputButtonController.cs) – Mobile button input handlers (`IPointerDownHandler` / `IPointerUpHandler`) – Continuous directional movement and action buttons
- Supporting framework extensions: virtual methods `OnDirectionalInput`, `OnButtonTap`, `OnStopMovement` in `MicrogameBehaviour`

### Key pull requests

- [#40](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/pull/40) (`Feature/shooting game`) – Shooting microgame implementation (mobile directional + action buttons, wind calibration, scope zoom, raycast shooting, score tracking, medal integration, visual hit feedback)
- [#42](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/pull/42) (`Feature/game feedback bug fixing`) – Gameplay refinements and bug fixes
---

## 3. Timing, State and Logic

**Game title: Ice Skating**  
**Location:** [Microgame documentation](Documentation/Microgames/03-Timing-State-Logic/README.md)


**Main technical focus:**  
Timing, sequencing, changing game states, rules, success/failure conditions, dynamic skill selection and reaction / performance-based gameplay.

### Primary student-authored scripts

- [`IceSkatingGame.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/IceSkatingGame.cs) – – Drives the ice skating microgame loop, routine flow, score progression, and framework session/medal integration.
- [`JudgeManager.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/JudgeManager.cs) – Coordinates judging evaluation and score reporting across routine performances.
- [`RoutineManager.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/RoutineManager.cs) – Sequences skating routines, active skills/moves, and performance progression.
- [`SkillCard.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/SkillCard.cs) – Represents skill card data or UI state for available skating skills.
- [`SkillChoice.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/SkillChoice.cs) – Handles player skill selection during a routine.
- [`SkillDisplay.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/SkillDisplay.cs) – Updates UI presentation for skating skills and active moves.
- [`SkatingState.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Enum/SkatingState.cs) – Defines state values for the ice skating gameplay loop.
- [`SkillAction.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Enum/SkillAction.cs) – Defines skill action types
- [`SkillCategory.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Enum/SkillCategory.cs) – Categorises skating skills
- [`SkillDisplayMode.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Enum/SkillDisplayMode.cs) – Controls how skills are displayed in the UI
- [`Difficulty.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Framework/Skills/Difficulty.cs) – Defines or models skill difficulty tiers.
- [`DifficultyColours.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Framework/Skills/DifficultyColours.cs) – Maps difficulty levels to visual/UI colours.
- [`JudgeData.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Framework/Skills/JudgeData.cs) – Stores judging data, weights, or scoring parameters for skills/routines.
- [`SkatingSkill.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Framework/Skills/SkatingSkill.cs) – Models an individual skating skill's properties, difficulty, and scoring/action details.
- [`SkillCategoryValue.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Framework/Skills/SkillCategoryValue.cs) – Pairs skill categories with numeric values or scores.
- [`SkillManager.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Framework/Skills/SkillManager.cs) – Manages available skating skills, selection, and skill state across routines.
- [`JudgeScoreCategory.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/Judge/JudgeScoreCategory.cs) – Defines judging score categories or breakdown rules.
- [`NewJudgeScript.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/PrefabScript/NewJudgeScript.cs) – Prefab-attached judging script handling judge instances, feedback, or score evaluation.
- [`SwipeAction.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/PrefabScript/SwipeAction.cs) – Prefab action script handling swipe gesture input for skating moves.
- [`TwoFingerDragAction.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/PrefabScript/TwoFingerDragAction.cs) – Prefab action script handling two-finger drag input for skating moves.
- [`TwoFingerTapAction.cs`](MobileGameProject/Assets/Scripts/MicroGames/IceSkating/PrefabScript/TwoFingerTapAction.cs) – Prefab action script handling two-finger tap input for skating moves.


### Key pull requests

- [#9](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/pull/9) (`Feature/Ice Skating Game`) – First implementation of Ice Skating microgame (scene, sprites/materials, judge prefabs, skill data system, difficulty colour coding, dynamic UI generation, feedback system, Android testing)
- [#41](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/pull/41) (`Feature/ice skating skill selection`) – Ice skating skill selection updates
- [#42](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/pull/42) (`Feature/game feedback bug fixing`) – Gameplay and feedback refinements

---

## 4. Data, Collections and Algorithms

**Game title: Curling** 
  
**Location:** [Microgame documentation](Documentation/Microgames/04-Data-Collections-Algorithms/README.md)

**Main technical focus:**  
Tracking active curling stones using collections, evaluating stone positions relative to the house/target using distance calculations and ordered scoring checks (`CalculateScore.cs`, `StoneManager.cs`), and enforcing rink boundaries (`BoundaryManager.cs`). Supported by data-driven framework structures including dictionaries for medal persistence (`MedalManager`) and `ScriptableObject` profiles for thresholds and game configuration.


### Primary student-authored scripts

- [`BoundaryManager.cs`](MobileGameProject/Assets/Scripts/MicroGames/Curling/BoundaryManager.cs) – Enforces lane/rink boundary limits and handles out-of-bounds or play-area constraints for curling stones.
- [`CalculateScore.cs`](MobileGameProject/Assets/Scripts/MicroGames/Curling/CalculateScore.cs) – Evaluates stone placement relative to the scoring target/house and calculates run points.
- [`CurlingGame.cs`](MobileGameProject/Assets/Scripts/MicroGames/Curling/CurlingGame.cs) – Drives the curling microgame loop, session state, input/launch flow, score submission, and medal evaluation.
- [`StoneManager.cs`](MobileGameProject/Assets/Scripts/MicroGames/Curling/StoneManager.cs) – Spawns, launches, and tracks curling stones during play.


- Framework data systems already in use:
  - `MedalManager` – `Dictionary<string, MedalLevel>`

### Key pull requests

- [#5](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/pull/5) (`Feature/progression`) – Progression / medal framework (dictionaries, `ScriptableObject` thresholds)
- [#7](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/pull/7) (`feature/GameConfiguration`) – Game configuration system (`ScriptableObject` profiles)
- [#8](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/pull/8) (`Feature/UnitTesting`) – Unit tests for data assets and assembly definition
- [#42](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/pull/42) (`Feature/game feedback bug fixing`) – Gameplay and feedback refinements

---

# Shared Framework

See [Framework documentation](Documentation/Framework.md).

The framework documentation should explain how the microgames are connected and identify any permitted AI-supported development used to create, review or integrate the framework.

### Key framework components
MobileGameProject/Assets/Scripts/MicroGames/MainMenu
| Component | Purpose | Key files |
|-----------|---------|-----------|
| Countdown timer | Reusable pre-game countdown | [`MicrogameSession.cs`](MobileGameProject/Assets/Scripts/Framework/Core/MicrogameSession.cs) |
| Scene navigation | Multi-microgame menu loading | [`SceneNavigator.cs`](MobileGameProject/Assets/Scripts/Framework/Core/SceneNavigator.cs) |
| Progression / medals | Bronze/Silver/Gold awards via ScriptableObject thresholds | [`MedalManager.cs`](MobileGameProject/Assets/Scripts/Framework/Progression/MedalManager.cs), [`MedalDisplay.cs`](MobileGameProject/Assets/Scripts/Framework/Progression/MedalDisplay.cs), [`MainMenuController.cs`](MobileGameProject/Assets/Scripts/MicroGames/MainMenu/MainMenuController.cs), [`EventResult.cs`](MobileGameProject/Assets/Scripts/Framework/Progression/EventResult.cs) |
| Input abstraction | Overridable pointer / directional / button handlers | [`MicrogameBehaviour.cs`](MobileGameProject/Assets/Scripts/Framework/Core/MicrogameBehaviour.cs) (`OnPointerPressed`, `OnDirectionalInput`, `OnButtonTap`, `OnStopMovement`) |
| Game configuration | Data-driven controls, movement and game info | [`GameConfigurationData.cs`](MobileGameProject/Assets/Scripts/Framework/Game%20Configuration/GameConfigurationData.cs), [`InputProfileData.cs`](MobileGameProject/Assets/Scripts/Framework/Input/InputProfileData.cs), [`MovementProfileData.cs`](MobileGameProject/Assets/Scripts/Framework/Movement/MovementProfileData.cs), [`MedalThresholdsData.cs`](MobileGameProject/Assets/Scripts/Framework/Progression/MedalThresholdsData.cs), [`GameFeedbackData.cs`](MobileGameProject/Assets/Scripts/Framework/UI/GameFeedbackData.cs)|
| Feedback system | Configurable success/failure messages | [`GameInformationDisplay.cs`](MobileGameProject/Assets/Scripts/Framework/UI/GameInformationDisplay.cs) |
| Assembly definition | Project organisation and faster compilation | [`MicrogameCourse.asmdef`](MobileGameProject/Assets/Scripts/MicrogameCourse.asmdef)`MicrogameCourse.asmdef` |
| Unit tests | Validation of configuration assets | [`CurlingGameTests.cs`](MobileGameProject/Assets/Tests/Editmode/Unit/CurlingGameTests.cs), [`IceSkatingGameTests.cs`](MobileGameProject/Assets/Tests/Editmode/Unit/IceSkatingGameTests.cs) ,[`InputProfileTests.cs`](MobileGameProject/Assets/Tests/Editmode/Unit/InputProfileTests.cs) ,[`MedalTests.cs`](MobileGameProject/Assets/Tests/Editmode/Unit/MedalTests.cs), [`MicroGameSessionTest.cs`](MobileGameProject/Assets/Tests/Editmode/Unit/MicroGameSessionTest.cs), [`MovementProfileTests.cs`](MobileGameProject/Assets/Tests/Editmode/Unit/MovementProfileTests.cs), [`ShootingGameTests.cs`](MobileGameProject/Assets/Tests/Editmode/Unit/ShootingGameTests.cs), [`SlalomGameTests.cs`](MobileGameProject/Assets/Tests/Editmode/Unit/SlalomGameTests.cs) |

AI assistance across framework work was limited to research, explanation of concepts, design suggestions and testing guidance. Core implementation remains student-authored.

---

# Testing and Debugging

See [Testing documentation](Evidence/Testing/README.md).

---

# Performance and Optimisation

See [Performance investigation](Evidence/Performance/README.md).

---

# References and Credits

See [References and Credits](Documentation/References-and-Credits.md).

---

# Media

See [Media](Evidence/Media/README.md).

---

# Learning Outcome Evidence

| Learning Outcome | Main Evidence |
|---|---|
| LO1 – Programming knowledge and syntax | Microgame source code, Microgame READMEs and relevant pull requests |
| LO2 – Game-engine features and mobile framework | Shared framework, mobile input/UI (pointer + button controls), cameras/render textures, physics/raycasting and framework pull requests |
| LO3 – Student-authored mobile game components | Identified source files within the microgames (see Primary student-authored scripts sections). Do **not** identify AI-generated code as LO3 evidence. |
| LO4 – Testing simple game components | Testing documentation, unit tests for data assets, commits, pull requests and supporting evidence |
| LO5 – Performance evaluation and optimisation | Performance investigation and profiler evidence |

**LO3 declaration (consistent across PRs):**  
Core gameplay logic, framework integration, scoring, medal evaluation, procedural generation, input handling and configuration systems were student-authored. AI assistance was limited to research/documentation, explanation of errors/concepts, design/refactoring suggestions, test/debugging guidance and documentation support.

---

# Build and Run Instructions

## Emulator

1. Open the Unity project.
2. Open scene MainMenu 
3. On the game tab - set resolution to 1080x1920
4. Play game.
5. For pc emulator input controls use number keys 1-4 to represent OnPointerPressed, OnDragRelease, OnTwoFingerTap, OnTwoFingerDrag

## Physical Device

Android build testing was carried out during development of the player movement system, Ice Skating microgame and Shooting microgame. Successful Android builds were generated and run on device.

For example:

1. Open the Unity project and switch build target to Android.
2. Configure Player Settings / package name as required.
3. Build and Run (or install the generated APK) on a connected Android device.



---

# Submission State

**Git tag / release:**  v1.0
**Commit hash:**  e4f595b2c0f4183733643b89c5d0da747ceb8342

The version identified above is the version submitted for assessment.

Any commits made after this point are not part of the submitted assessment unless otherwise agreed with the Module Leader.
