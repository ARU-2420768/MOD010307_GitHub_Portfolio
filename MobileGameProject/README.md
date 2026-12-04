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

The project consists of short mobile microgames developed within a shared framework (`MicrogameBehaviour`, `MicrogameSession`, `SceneNavigator`, `PlayerController`, `InputButtonController`, `MedalManager`, `GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `GameFeedbackData`, `MedalThresholdsData`). Each microgame focuses on different areas of game programming.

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

**Game title:** Slalom (and Shared Mobile Input, Wind Calibration & Camera Control Across Microgames)

**Location:** [Microgame documentation](Microgames/01-Movement-Control/README.md)

**Main technical focus:**
Pointer and touch button input routing, smooth interpolation and bounds clamping, wind calibration, scope zoom camera control, and gate movement.

### Development History

The project and microgames were developed iteratively across branches and pull requests:

#### Slalom & Trigger / Procedural Systems

The Slalom implementation and refinement introduced:

- `MicrogameSession` countdown and timer state
- Gate movement (`MoveGates`, `PrefabManager`, `SlalomGame`) and trigger callbacks (`GateScript`, `GateSuccess`, `SlowdownTriggerManager`)
- Procedural gate generation (`GatesPrefabManager`, `GateDefinition`, `[System.Flags]` `GateConnection`) and off-piste speed/vibration handling (`Piste()`, `OffPiste()`, `VibrateWhileOffPiste()`)

#### Progression, Configuration & Testing (`featureProgression`, `featureGameConfiguration`, `featureUnitTesting`)

These iterations connected microgames with the shared framework and added automated tests:

- `MedalType`, `MedalThresholdsData`, `MedalManager`, `MedalDisplay`, and `MainMenuController`
- `GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `InputMode`, and `GameInformationDisplay`
- NUnit EditMode unit tests (`Assets/Tests/Editmode/Unit/`): `InputProfileTests`, `MedalTests`, and `MovementProfileTests`

#### Ice Skating & Shooting (`featureIceSkatingGame`, `featureShootingGame`)

These iterations added Ice Skating assets/grid UI and Shooting mobile button/calibration/raycast gameplay:

- `IceSkatingGame`, `SkatingSkill`, `Difficulty`, `DifficultyColours`, `SkillManager`, `GradingFrameController`, `GameFeedbackData`, and `SceneNavigator.OpenIceSkatingGame()`
- `ShootingGame`, `WindManager`, `ZoomCameraManager`, `InputButtonController`, and extended `InputMode` (`DirectionalButtons`, `ButtonTap`, `PointerMovement`) and `PlayerController` / `MicrogameBehaviour` input hooks

### Primary student-authored scripts

| Script | Purpose |
|----------|-----------|
| `PlayerController.cs` | Handles pointer movement (`Mathf.Lerp` + clamped X/Y bounds from `MovementProfileData`), click input, directional/action/select button routing, and `StopMovement()` |
| `InputButtonController.cs` | Implements `IPointerDownHandler` and `IPointerUpHandler` to route UI button presses and releases to `PlayerController` |
| `WindManager.cs` | Moves `windIndicatorAdjusted` within `displayRenderer.bounds` using `MovementProfileData` and evaluates scope calibration distance (`<= 0.005f`) |
| `ZoomCameraManager.cs` | Tracks `scopeAnchor` in `LateUpdate()`, applies `zoomFOV`, and runs `Shake` / `ShakeAction` coroutine |
| `MoveGates.cs` & `PrefabManager.cs` | Move gates along `Vector3.up` during active session timers and handle gate trigger/colour hooks |
| `SlalomGame.cs` & `GateScript.cs` | Manage Slalom scoring, piste/off-piste speed and vibration, gate triggers, progress, and medal/win/lose completion |

### Primary LO3 Evidence

The following gameplay systems are presented as student-authored programming evidence:

- Touch button and pointer movement/input routing (`InputButtonController`, `PlayerController`, `InputMode`)
- Wind indicator movement within bounds and scope calibration detection (`WindManager`)
- Scope zoom camera tracking and shake coroutine (`ZoomCameraManager`)
- Gate scrolling, piste/off-piste speed/vibration state, and medal/win/lose completion (`SlalomGame`, `MoveGates`, `PrefabManager`, `GateScript`)

### Programming Concepts Demonstrated

| Concept | Evidence |
|----------|----------|
| Variables & Data Types | `currentSpeed`, `originalPosition`, `currentDirection`, `isScopeCalibrated`, `shotsFired`, `score`, `gateMoveSpeed` |
| Methods & Parameters | `HandlePointerMovement()`, `HandleMovement()`, `HandleDirectionalButtonClick(...)`, `StopMovement()`, `StartMovement(...)`, `Shake(...)` |
| Conditions | `Supports(InputMode)`, `isScopeCalibrated` check, `shotsFired >= maxShotsAllowed`, and `session.isTimerStarted` / `IsRunning` guards |
| Classes & Encapsulation | `PlayerController`, `InputButtonController`, `WindManager`, `ZoomCameraManager`, `MovementProfileData`, `InputProfileData` |
| Arrays & Collections | `gatesPrefabs` (`GateDefinition[]`), `skills` (`SkatingSkill[]`), `medalDisplays` (`MedalDisplay[]`), `Dictionary<string, MedalType>`, `Dictionary<Difficulty, Color32>` |
| Loops & Coroutines | `CountdownCoroutine()`, `VibrateWhileOffPiste()`, `ShakeAction(...)`, `SkillManager.Start()` grid loop, `MainMenuController.RefreshMedals()` |
| Vectors | `Vector2`, `Vector3`, `Vector2.Distance`, `Vector3.up`, `ScreenToWorldPoint`, `Mathf.Lerp`, `Mathf.Clamp` |
| Delta Time | Frame-rate independent movement, speed acceleration, countdowns, and camera shake |
| Events & Input | `Pointer.current`, `IPointerDownHandler`, `IPointerUpHandler`, `UnityEvent`, `OnPointerPressed()`, `OnDirectionalInput()`, `OnButtonTap()`, `OnStopMovement()` |
| Object Lifecycle | `Instantiate()`, `Destroy()`, `DontDestroyOnLoad` |
| Data-Driven Config | `GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `MedalThresholdsData`, `GameFeedbackData`, `GateDefinition`, `SkatingSkill` |
| Unit Testing (NUnit) | `InputProfileTests`, `MedalTests`, and `MovementProfileTests` under `Assets/Tests/Editmode/Unit/` |

### Key Pull Requests

| Pull Request | Purpose |
|--------------|---------|
| Progression (`featureProgression`) | Added medal/progression framework, main menu medal display, `OnPointerPressed()` hook, scene routes, and initial microgame integration |
| Game Configuration (`featureGameConfiguration`) | Added `GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `InputMode` flags, `GameInformationDisplay`, and profile-driven movement/input |
| Unit Testing (`featureUnitTesting`) | Added NUnit EditMode unit tests (`InputProfileTests`, `MedalTests`, `MovementProfileTests`) and updated `PlayerController` |
| Ice Skating (`featureIceSkatingGame`) | Added Ice Skating (`IceSkatingGame`, `SkatingSkill`, `Difficulty`, `DifficultyColours`, `SkillManager`, `GradingFrameController`), `GameFeedbackData`, and `SceneNavigator.OpenIceSkatingGame()` |
| Shooting (`featureShootingGame`) | Added Shooting gameplay (`ShootingGame`, `WindManager`, `ZoomCameraManager`), `InputButtonController`, and extended `InputMode` / `PlayerController` / `MicrogameBehaviour` button & directional hooks |

### Key Commits

| Commit | Change |
|---------|---------|
| efb90d0 | Added new sprites folder to shooting game |
| 8117199 | Added zoom camera, target assets, render textures and completion updates |
| 1daf4dc | Mobile button controls and framework integration |
| 7bfc118 | Directional button movement support |
| 6933a22 | Shooting mechanics and hit detection |
| b63c625 | Wind calibration system |




## 2. Physics and Interaction

**Game title:** Slalom (and Physics/Interaction Triggers & Movement Across Microgames)  
**Location:** [Microgame documentation](Microgames/02-Physics-Interaction/README.md)

**Main technical focus:**  
2D physics trigger detection (`OnTriggerEnter2D`), `UnityEvent` trigger routing, off-piste speed/vibration coroutines, particle instantiation, and pointer/movement bounds clamping.

### Primary student-authored scripts

| Script | Purpose |
|----------|-----------|
| `GateSuccess.cs` | Filters `"Player"` collisions in `OnTriggerEnter2D` and invokes `onGateTriggered` (`UnityEvent<GameObject, string>`) |
| `SlowdownTriggerManager.cs` | Filters `"Player"` collisions in `OnTriggerEnter2D` and invokes `onSlowdownTriggerEntered` (`UnityEvent<string>`) |
| `SlalomGame.cs` | Routes `GateTriggered` and `SlowdownTriggered`, manages `Piste()` / `OffPiste()` speed and `Handheld.Vibrate()` coroutine, spawns `gatePassEffect`, and updates score/progress/completion |
| `GatesPrefabManager.cs` | Registers `GateSuccess.onGateTriggered` and `SlowdownTriggerManager.onSlowdownTriggerEntered` listeners on spawned gate children |
| `PlayerController.cs` & `MovementProfileData.cs` | Interpolates and clamps pointer world position within `MovementProfileData` bounds (`minX`–`maxY`) and checks `InputMode` flags |

### Key pull requests

| Pull Request | Purpose |
|--------------|---------|
| `featureSlalomSprites` | Implemented 2D trigger events (`GateSuccess`, `SlowdownTriggerManager`), `UnityEvent` wiring in `GatesPrefabManager`, `Piste()` / `OffPiste()` speed & `Handheld.Vibrate()` coroutine in `SlalomGame`, `gatePassEffect` spawning, and `PlayerController` bounds/input handling |
| `featureShootingGame` | Extended `PlayerController` pointer clamping/input handling and added `WindManager` bounds clamping and raycast shooting |

---

## 3. Timing, State and Logic

**Game title:** Slalom, Shooting, Ice Skating & Practice Tap (with Shared `MicrogameSession`, `MicrogameBehaviour` & `MedalManager`)  
**Location:** [Microgame documentation](Microgames/03-Timing-State-Logic/README.md)

**Main technical focus:**  
Session state machine (`Ready`, `Playing`, `Result`), countdown coroutine, microgame lifecycle (`Begin`, `End`, `Win`, `Lose`, `OnPointerPressed`), medal progression, and 3x3 skill grid UI.

### Primary student-authored scripts

| Script | Purpose |
|----------|-----------|
| `MicrogameSession.cs` & `MicrogameBehaviour.cs` | Manage session phases, countdown/timer state, `Begin`/`End` lifecycle, and `Win()`/`Lose()` completion |
| `ShootingGame.cs` | Implements raycast shooting, wind-calibration offset, shot counting (`maxShotsAllowed = 5`), medal calculation, and completion |
| `IceSkatingGame.cs` & `SkillManager.cs` | Handle Ice Skating lifecycle/medals and lay out a 3x3 grid of `SkatingSkill` items using `DifficultyColours.Colours` |
| `TargetTapGame.cs` | Implements shrinking-target timing, reaction scoring, decoy penalties, and `scoreToWin` completion |
| `MedalManager.cs` & `MainMenuController.cs` | Store non-regressing medals in `Dictionary<string, MedalType>` (`DontDestroyOnLoad`) and refresh main menu medal displays |

### Key pull requests

| Pull Request | Purpose |
|--------------|---------|
| Progression (`featureProgression`) | Introduced `MedalType`, `MedalThresholdsData`, `MedalManager`, `MainMenuController`, `MicrogameBehaviour` hooks, and initial microgame integration |
| Ice Skating (`featureIceSkatingGame`) | Added `IceSkatingGame`, `SkillManager`, `SkatingSkill`, `Difficulty`, `DifficultyColours`, `GameFeedbackData`, and `SceneNavigator.OpenIceSkatingGame()` |
| Shooting (`featureShootingGame`) | Completed `ShootingGame` shot/calibration/raycast/medal/completion flow and extended `MicrogameBehaviour` virtual hooks |

---

## 4. Data, Collections and Algorithms

**Game title:** Slalom (and Shared Progression, Configuration, Procedural Generation & Skill UI Data Structures)  
**Location:** [Microgame documentation](Microgames/04-Data-Collections-Algorithms/README.md)

**Main technical focus:**  
Bitwise `[System.Flags]` enums (`GateConnection`, `InputMode`), `List<GateDefinition>` procedural selection and directional biasing, `Dictionary<string, MedalType>` medal progression, and 3x3 grid/colour mapping (`SkillManager`, `DifficultyColours`).

### Primary student-authored scripts

| Script | Purpose |
|----------|-----------|
| `GatesPrefabManager.cs`, `GateDefinition.cs` & `GateConnection.cs` | Filter `GateDefinition[]` by `(GateConnection)(1 << (location - 1))` bitmask into `List<GateDefinition>`, apply spawn biasing and Y rotation, and wire trigger events |
| `InputMode.cs` & `InputProfileData.cs` | Provide `[System.Flags]` input capabilities and `ScriptableObject` profile configuration |
| `MedalManager.cs`, `MedalType.cs`, `MedalThresholdsData.cs` & `MainMenuController.cs` | Manage dictionary-backed non-regressing medal progression and main menu badge rendering |
| `SkillManager.cs`, `SkatingSkill.cs`, `Difficulty.cs` & `DifficultyColours.cs` | Map skill difficulty to `Color32` via `Dictionary<Difficulty, Color32>` and position/size a 3x3 skill grid |

### Key pull requests

| Pull Request | Purpose |
|--------------|---------|
| `featureSlalomSprites` | Implemented `GatesPrefabManager` procedural generation, `GateDefinition`, `[System.Flags]` `GateConnection`, and directional spawn biasing |
| `featureUnitTesting` | Added NUnit EditMode unit tests (`InputProfileTests`, `MedalTests`, `MovementProfileTests`) for flags, medal ordering, and bounds clamping |
| `featureIceSkatingGame` | Added `SkillManager` 3x3 grid layout, `SkatingSkill`, `Difficulty`, and `DifficultyColours` |

---


## Programming Concept Mapping

| Concept | Evidence |
|----------|----------|
| Variables and Data Types | `SlalomGame.cs`, `ShootingGame.cs`, `IceSkatingGame.cs`, `TargetTapGame.cs`, `WindManager.cs`, `ZoomCameraManager.cs`, `SkatingSkill.cs`, `MedalThresholdsData.cs`, `MovementProfileData.cs`, `GameFeedbackData.cs` |
| Methods and Parameters | `CreateNewGateFromPrefab()`, `GatePassed()`, `CalculateMedal()`, `AwardMedal()`, `Supports(InputMode)`, `ShotFiredInitiated(...)`, `CheckForCalibration()`, `Shake(...)` |
| Conditions | `OnTriggerEnter2D` tag checks, `Supports(InputMode)`, `!windManager.IsScopeCalibrated`, `shotsFired >= maxShotsAllowed`, `CalculateMedal()`, `CheckForCompletion()` |
| Classes and Encapsulation | `SlalomGame`, `ShootingGame`, `IceSkatingGame`, `TargetTapGame`, `PlayerController`, `InputButtonController`, `WindManager`, `ZoomCameraManager`, `SkillManager`, `MedalManager`, `MainMenuController` |
| Arrays, Collections & Flags | `gatesPrefabs` (`GateDefinition[]`), `matchedConnections` (`List<GateDefinition>`), `skills` (`SkatingSkill[]`), `medalDisplays` (`MedalDisplay[]`), `Dictionary<string, MedalType>`, `Dictionary<Difficulty, Color32>`, `[System.Flags]` `GateConnection` & `InputMode` |
| Loops & Coroutines | `CountdownCoroutine()`, `VibrateWhileOffPiste()`, `ShakeAction(...)`, `GatesPrefabManager.Start()` / `CreateNewGateFromPrefab()`, `SkillManager.Start()`, `MainMenuController.RefreshMedals()` |
| Vectors | `Vector2`, `Vector3`, `Vector2.Distance`, `Vector3.up`, `ScreenToWorldPoint`, `Mathf.Lerp`, `Mathf.Clamp`, `RectTransform` grid positioning |
| Delta Time | Gate movement, `PlayerController` & `WindManager` movement, `MicrogameSession` timer, `TargetTapGame` shrinking, `ZoomCameraManager` shake |
| Events & Input | `OnTriggerEnter2D()`, `Pointer.current`, `IPointerDownHandler`, `IPointerUpHandler`, `UnityEvent`, `OnPointerPressed()`, `OnDirectionalInput()`, `OnButtonTap()`, `OnStopMovement()` |
| Object Lifecycle | `Instantiate()`, `Destroy()`, `DontDestroyOnLoad` |
| Data Assets & UI | `GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `MedalThresholdsData`, `GameFeedbackData`, `GateDefinition`, `SkatingSkill`, `GameInformationDisplay`, `MainMenuController`, `MedalDisplay` |
| Scene Management | `SceneNavigator` (`Slalom`, `Shooting`, `SkiJump`, `Curling`, `IceSkating`, `MainMenu`, `PracticeTap`) |
| Unit Tests | `InputProfileTests.cs`, `MedalTests.cs`, `MovementProfileTests.cs` |

# Shared Framework

See [Progression and Framework documentation](Microgames/Progression/Progression-and-Framework.md) and [Game Configuration documentation](Microgames/Documentation/Game-Configuration.md).

The framework and configuration documentation explains how individual microgames integrate with `MicrogameBehaviour`, `MicrogameSession`, and `SceneNavigator`, how `GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `InputMode`, `GameFeedbackData`, and `GameInformationDisplay` work, how `MedalManager`, `MedalType`, `MedalThresholdsData`, `EventResult`, `MedalDisplay`, and `MainMenuController` track and display medals, and identifies permitted AI assistance.

---

# Testing and Debugging

See [Testing documentation](Microgames/Documentation/Testing.md) and EditMode unit tests in `Assets/Tests/Editmode/Unit/` (`InputProfileTests.cs`, `MedalTests.cs`, `MovementProfileTests.cs`).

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
| LO2 – Game-engine features and mobile framework | Shared framework, configuration, feedback & medal systems, mobile/pointer/button input, camera/raycast/trigger/UI systems and framework pull requests |
| LO3 – Student-authored mobile game components | Identified source files within the microgames and framework |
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