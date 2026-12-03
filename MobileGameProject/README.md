# MOD010307 Mobile Game Programming

## Microgame Programming Portfolio

**Student ID:** 2420768 

**Module:** MOD010307 Mobile Game Programming  

**Engine / Version:**  Unity 6.3

**Programming Language:**  C#

**Final Release / Tag:**  

**Final Commit:**  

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

---

## Creating the Unity Project

After cloning this repository:

1. Open Unity Hub.
2. Create a new Unity 6 project.
3. Set the project name to `MobileGameProject`.
4. Set the project location to the root folder of this repository.
5. Unity should create the folder:

   `MobileGameProject/`

6. Confirm that the Unity project contains:

- `MobileGameProject/Assets/`
- `MobileGameProject/Packages/`
- `MobileGameProject/ProjectSettings/`

7. Open the project in Unity and confirm that it runs correctly.
8. Commit the newly created Unity project files to the repository.
9. Delete this **Creating the Unity Project** section from the README once setup is complete.

> The Unity project may use a different suitable name if preferred. It should be created directly within the root of this repository rather than inside an additional manually-created project folder.

---

# Microgames

## 1. Movement and Control

**Game title:** Slalom

**Location:** [Microgame documentation](Microgames/01-Movement-Control/README.md)

**Main technical focus:**
Player navigation using touch input, vectors, delta time and game state management.

### Development History

The Slalom microgame was developed iteratively across pull requests:

#### Slalom Game

The initial implementation introduced:

- Countdown timer
- Gate generation
- Gate movement
- Gate destruction and replacement
- Trigger-based gate interaction
- Scene navigation integration

#### Movement Controls

The second iteration expanded the game by introducing:

- Touch-based player movement
- Score tracking
- Progress indicators
- Fast gate variants
- Difficulty progression
- Gameplay balancing

#### Progression Integration (`featureProgression`)

The progression iteration connected Slalom with the shared medal and progression framework by introducing:

- `MedalThresholdsData` (`ScriptableObject`) threshold configuration for Bronze, Silver, and Gold
- `GatePassed()`, `CalculateMedal()`, and `CheckForCompletion()` / `Win()` completion flow
- `OnPointerPressed()` forwarding from `PlayerController` via `MicrogameBehaviour`

#### Game Configuration (`featureGameConfiguration`)

The game configuration iteration introduced data-driven configuration assets and updated player movement/input handling:

- `GameConfigurationData`, `MovementProfileData`, and `InputProfileData` (`ScriptableObject` assets) plus the `[Flags]` `InputMode` enum
- `GameInformationDisplay` for displaying configured game name and description UI text
- Updated `PlayerController1` (`PlayerController1.cs`) reading `GameConfigurationData` / `MovementProfileData` (`Mathf.Lerp` smoothing toward pointer world X/Y clamped to `minX`/`maxX`/`minY`/`maxY` around `originalPosition`) and gating input modes via `InputMode` flags (`HasFlag`) and `OnPointerPressed()`

#### Unit Testing & Controller Refinement (`featureUnitTesting`)

The unit testing iteration added NUnit EditMode unit tests (`Assets/Tests/Editmode/Unit/`) covering `InputProfileTests`, `MedalTests`, and `MovementProfileTests`, and refactored `PlayerController` (`PlayerController.cs`) to use `GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `InputMode` flags, `Mathf.Lerp` smoothing/clamping around `originalPosition`, and null-safe `game?.OnPointerPressed()` forwarding.

#### Ice Skating & Gate Generation Updates (`featureIceSkatingGame`)

The ice skating iteration expanded `SlalomGame.cs` by re-enabling `CreateNewGate()` instantiation/index incrementing, expanding `Kitzbuhel_Gates` to 9 entries in `Awake()`, and expanding `InitialiseFirstNewGates()` to loop `i < 6`.

This iterative process demonstrates the progression from a playable prototype into a movement and control microgame integrated with progression tracking, configurable profiles, automated unit tests, and continuous gate spawning.

### Primary student-authored scripts

| Script | Purpose |
|----------|-----------|
| SlalomGame.cs | Controls gate generation, game flow, scoring, progress tracking, medal evaluation, and win completion |
| PlayerController.cs | Handles profile-driven pointer movement (`Mathf.Lerp` + clamped X/Y bounds from `MovementProfileData`), `InputMode` flag checks, and null-safe `game?.OnPointerPressed()` forwarding |
| PlayerController1.cs | Earlier controller variant from `featureGameConfiguration` with pointer movement, `InputMode` flag checks, and `OnPointerPressed()` forwarding |
| MoveGates.cs | Controls gate movement, speed bounds/scaling, and trigger-based gate feedback |
| RemoveGate.cs | Removes gates and triggers replacement generation |
| GateScript.cs | Handles gate feedback, interaction states, and speed reset on side triggers |

### Primary LO3 Evidence

The following gameplay systems are presented as student-authored programming evidence:

- Array-driven gate generation
- Continuous gate replacement system
- Pointer-controlled player movement with movement bounds and pointer press forwarding
- Gate speed progression and speed reset
- Score and completion tracking system
- Trigger-based gate interaction
- Dynamic difficulty scaling and medal evaluation

### Programming Concepts Demonstrated

| Concept | Evidence |
|----------|----------|
| Variables & Data Types | Gate speeds, score, `gatesCleared`, `originalPosition`, and gate positions |
| Methods & Parameters | `CreateNewGate()`, `UpdateProgress()`, `ShowFeedback()`, `GatePassed()`, `CalculateMedal()`, `CheckForCompletion()`, `Supports(InputMode)` |
| Conditions | Gate interaction, movement control, `InputMode` flag checks, medal thresholds, and completion checks |
| Classes & Encapsulation | `SlalomGame`, `PlayerController`, `PlayerController1`, `MoveGates`, `GateScript`, `RemoveGate`, `GameInformationDisplay` |
| Arrays | `Kitzbuhel` gate positions and `Kitzbuhel_Gates` prefab selection |
| Loops | Initial gate generation |
| Vectors | `Vector3.down` movement, `ScreenToWorldPoint`, `Mathf.Lerp` X/Y positioning, and `originalPosition` bounds |
| Delta Time | Frame-rate independent movement and smoothing |
| Events | `OnTriggerEnter2D()` and `OnPointerPressed()` |
| Collections & Flags | Gate arrays, prefab arrays, `MedalManager` dictionary, and `[Flags]` `InputMode` |
| Object Lifecycle | `Instantiate()`, `Destroy()`, and `DontDestroyOnLoad` |
| Input System | Pointer-based movement, bounds clamping, and press detection |
| Data-Driven Config | `GameConfigurationData`, `MovementProfileData`, `InputProfileData`, and `MedalThresholdsData` (`ScriptableObject` assets) |
| Unit Testing (NUnit) | `InputProfileTests`, `MedalTests`, and `MovementProfileTests` under `Assets/Tests/Editmode/Unit/` |

### Key Pull Requests

| Pull Request | Purpose |
|--------------|---------|
| Slalom Game | Initial Slalom implementation, countdown system and gate framework |
| Movement Controls | Added touch controls, scoring, gate progression, fast gates and gameplay balancing |
| Progression (`featureProgression`) | Added medal/progression framework, main menu medal display, `OnPointerPressed()` hook, scene routes (`Shooting`, `SkiJump`, `Curling`), `SlalomGame` completion/medals, and initial `ShootingGame` script |
| Game Configuration (`featureGameConfiguration`) | Added `GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `InputMode` flags, `GameInformationDisplay`, and `PlayerController1` profile-driven movement/input |
| Unit Testing (`featureUnitTesting`) | Added NUnit EditMode unit tests (`InputProfileTests`, `MedalTests`, `MovementProfileTests`) and updated `PlayerController` with profile-driven movement, `InputMode` flags, and `game?.OnPointerPressed()` |
| Ice Skating (`featureIceSkatingGame`) | Re-enabled `SlalomGame.CreateNewGate()` spawning, expanded `Kitzbuhel_Gates` (9 entries) and `InitialiseFirstNewGates()` (`i < 6`), and added Ice Skating (`IceSkatingGame`, `SkatingSkill`, `Difficulty`, `DifficultyColours`, `SkillManager`, `GradingFrameController`), `GameFeedbackData`, and `SceneNavigator.OpenIceSkatingGame()` |


### Key Commits

| Commit | Change |
|---------|---------|
| 1289641 | Added Slalom game and countdown |
| 39e8005 | Generated initial gates |
| 44c99d3 | Added gate destruction |
| 2966103 | Added gate replacement |
| b300ce4 | Added colour feedback |
| 5ce845e | Added array-based gate positions |




## 2. Physics and Interaction

**Game title:** _Pending selection (e.g., Ski Jump or Curling)_  
**Location:** [Microgame documentation](Microgames/02-Physics-Interaction/README.md)

**Main technical focus:**  
Physics-based gameplay using forces, velocity, gravity, collisions, triggers or related systems.

### Primary student-authored scripts

_Add links to the scripts presented as evidence for this microgame once implemented._

### Key pull requests

_Add links to pull requests showing the development and refinement of this microgame (`SkiJump` scene route added in `featureProgression`)._

---

## 3. Timing, State and Logic

**Game title:** _Shooting (initial prototype in `featureProgression`) and Ice Skating (`IceSkatingGame` & `SkillManager` prototype in `featureIceSkatingGame`)_  
**Location:** [Microgame documentation](Microgames/03-Timing-State-Logic/README.md)

**Main technical focus:**  
Timing, sequencing, changing game states, rules, success/failure conditions or reaction-based gameplay.

### Primary student-authored scripts

| Script | Purpose |
|----------|-----------|
| ShootingGame.cs | Initial microgame script integrating `MedalThresholdsData`, `MedalManager`, `OnPointerPressed()` / `ShotFired()`, and `Win()` |
| IceSkatingGame.cs | Initial Ice Skating microgame script wired to `OnPointerPressed()` / `ShotFired()`, `MedalThresholdsData`, `MedalManager`, and `Win()` |
| SkillManager.cs | Populates a `3x3` skill grid from `SkatingSkill[]` (`ScriptableObject` assets), maps `Difficulty` enum values via `DifficultyColours.Colours` (`Dictionary<Difficulty, Color32>`), and sizes jump/spin/twist/artistic bars |
| SkatingSkill.cs, Difficulty.cs, DifficultyColours.cs | Data definitions (`ScriptableObject`, `Difficulty` enum, and `Dictionary<Difficulty, Color32>` colour lookup) for skating skills |

### Key pull requests

| Pull Request | Purpose |
|--------------|---------|
| Progression (`featureProgression`) | Introduced initial `ShootingGame` script, `OnPointerPressed()` hook, and `SceneNavigator` route for `Shooting` |
| Ice Skating (`featureIceSkatingGame`) | Added `IceSkatingGame`, `SkatingSkill`, `Difficulty`, `DifficultyColours`, `SkillManager`, `GradingFrameController`, `GameFeedbackData`, and `SceneNavigator.OpenIceSkatingGame()` (`"IceSkating"`) |

---

## 4. Data, Collections and Algorithms

**Game title:** _Pending selection (e.g., Curling)_  
**Location:** [Microgame documentation](Microgames/04-Data-Collections-Algorithms/README.md)

**Main technical focus:**  
Arrays, lists or other collections together with searching, sorting or ordered data.

### Primary student-authored scripts

_Add links to the scripts presented as evidence for this microgame once implemented._

### Key pull requests

_Add links to pull requests showing the development and refinement of this microgame (`Curling` scene route added in `featureProgression`)._

---


## Programming Concept Mapping

| Concept | Evidence |
|----------|----------|
| Variables and Data Types | `SlalomGame.cs`, `ShootingGame.cs`, `IceSkatingGame.cs`, `SkatingSkill.cs`, `MedalThresholdsData.cs`, `MovementProfileData.cs`, `GameFeedbackData.cs` |
| Methods and Parameters | `CreateNewGate()`, `GatePassed()`, `CalculateMedal()`, `AwardMedal()`, `Supports(InputMode)`, `SuccessFeedback()`, `FailureFeedback()` |
| Conditions | Gate interaction logic, `Supports(InputMode)`, `CalculateMedal()`, `CheckForCompletion()` |
| Classes and Encapsulation | `SlalomGame`, `PlayerController`, `PlayerController1`, `IceSkatingGame`, `SkillManager`, `SkatingSkill`, `DifficultyColours`, `GameConfigurationData`, `GameFeedbackData`, `GameInformationDisplay`, `MedalManager`, `MainMenuController` |
| Arrays, Collections & Flags | `Kitzbuhel` / `Kitzbuhel_Gates` arrays, `SkatingSkill[]`, `MedalDisplay[]`, `Dictionary<string, MedalType>`, `Dictionary<Difficulty, Color32>`, `[Flags]` `InputMode` |
| Loops | Initial gate generation, `SkillManager.Start()` grid generation, and `MainMenuController.RefreshMedals()` |
| Vectors | `Vector3.down`, `ScreenToWorldPoint`, `Mathf.Lerp` X/Y positioning, and `RectTransform` grid positioning |
| Delta Time | Gate movement and `PlayerController` / `PlayerController1` smoothing |
| Events & Input | `OnTriggerEnter2D()`, `Pointer.current`, `OnPointerPressed()` |
| Object Lifecycle | `Instantiate()`, `Destroy()`, `DontDestroyOnLoad` |
| Data Assets & UI | `GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `MedalThresholdsData`, `GameFeedbackData`, `SkatingSkill`, `GameInformationDisplay`, `MainMenuController`, `MedalDisplay` |
| Scene Management | `SceneNavigator` (`Slalom`, `Shooting`, `SkiJump`, `Curling`, `IceSkating`, `MainMenu`, `PracticeTap`) |
| Unit Tests | `InputProfileTests.cs`, `MedalTests.cs`, `MovementProfileTests.cs` |

# Shared Framework

See [Framework documentation](Documentation/Framework.md) and [Progression and Framework documentation](Documentation/Progression-and-Framework.md).

The framework documentation explains how the microgames are connected (`MicrogameBehaviour`, `MicrogameSession`, `SceneNavigator`), how configuration, feedback, and progression/medal tracking work (`GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `InputMode`, `GameFeedbackData`, `GameInformationDisplay`, `MedalType`, `EventResult`, `MedalDisplay`, `MedalManager`, `MedalThresholdsData`, `MainMenuController`), and identifies permitted AI-supported development used to create, review, or integrate the framework.

---

# Testing and Debugging

See [Testing documentation](Documentation/Testing.md) and EditMode unit tests in `Assets/Tests/Editmode/Unit/` (`InputProfileTests.cs`, `MedalTests.cs`, `MovementProfileTests.cs`).

Supporting screenshots, logs, recordings or other evidence may be stored in:

`Evidence/Testing/`

---

# Performance and Optimisation

See [Performance investigation](Documentation/Performance.md).

Supporting profiler captures, measurements and related evidence may be stored in:

`Evidence/Performance/`

---

# References and Credits

See [References and Credits](Documentation/References-and-Credits.md).

---

# Learning Outcome Evidence

| Learning Outcome | Main Evidence |
|---|---|
| LO1 – Programming knowledge and syntax | Microgame source code, configuration/feedback/progression/framework code, unit tests, Microgame READMEs and relevant pull requests |
| LO2 – Game-engine features and mobile framework | Shared framework, configuration, feedback & medal systems, mobile/pointer input/UI and framework pull requests |
| LO3 – Student-authored mobile game components | Identified source files within the microgames |
| LO4 – Testing simple game components | NUnit EditMode unit tests, testing documentation, commits, pull requests and supporting evidence |
| LO5 – Performance evaluation and optimisation | Performance investigation and profiler evidence |

---

# Build and Run Instructions

## Emulator

1. Open MobileGameProject in Unity 6.3.
2. Open the Main Menu scene (ensuring scenes such as `MainMenu`, `Slalom`, `Shooting`, `SkiJump`, `Curling`, `IceSkating`, and `PracticeTap` are in the build scene list).
3. Enter Play Mode.
4. Select a microgame from the microgame menu (such as Slalom, Shooting, or Ice Skating).
5. Verify the countdown begins, gameplay starts, and medals / configured game info & feedback update as expected.

## Physical Device

_If physical-device testing was carried out, explain how the project can be built or run on the target device._

For example:

1. 
2. 
3. 

If physical-device testing was not possible, briefly state this here.

---

# AI Usage Declaration

Generative AI was used where permitted by the assessment brief for:

- Research and documentation assistance
- Unity API explanations
- Debugging suggestions
- Architecture discussion
- Configuration, feedback, progression framework, unit testing, and integration support

AI was not used to generate the student-authored gameplay systems presented as primary evidence for Learning Outcome 3.

Details of AI assistance are documented within the relevant pull requests.

# Submission State

**Git tag / release:**  
**Commit hash:**  

The version identified above is the version submitted for assessment.

Any commits made after this point are not part of the submitted assessment unless otherwise agreed with the Module Leader.
