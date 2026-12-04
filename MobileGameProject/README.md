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

**Game title:** Slalom, Curling & Ice Skating (with Shared Mobile Input, Wind Calibration & Camera Control Across Microgames)

**Location:** [Microgame documentation](Microgames/01-Movement-Control/README.md)

**Main technical focus:**
Pointer, drag/swipe, two-finger, and touch button input routing, smooth interpolation and bounds clamping, wind calibration, scope zoom camera control, and gate movement.

### Development History

The project and microgames were developed iteratively across branches and pull requests:

#### Slalom & Trigger / Procedural Systems

The Slalom implementation and refinement introduced:

- `MicrogameSession` countdown and timer state (`playArea3D` support, `StartTimer()`, `CountdownCoroutine()`)
- Gate movement (`MoveGates`, `PrefabManager`, `SlalomGame`) and trigger callbacks (`GateScript`, `GateSuccess`, `SlowdownTriggerManager`)
- Procedural gate generation (`GatesPrefabManager`, `GateDefinition`, `[System.Flags]` `GateConnection`) and off-piste speed/vibration handling (`Piste()`, `OffPiste()`, `VibrateWhileOffPiste()`)

#### Progression, Configuration & Testing (`featureProgression`, `featureGameConfiguration`, `featureUnitTesting`)

These iterations connected microgames with the shared framework and added automated tests:

- `MedalType`, `MedalThresholdsData`, `MedalManager`, `MedalDisplay`, and `MainMenuController`
- `GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `InputMode`, and `GameInformationDisplay`
- NUnit EditMode unit tests (`Assets/Tests/Editmode/Unit/`): `InputProfileTests`, `MedalTests`, and `MovementProfileTests`

#### Ice Skating, Curling, Shooting & Bug Fixing (`featureIceSkatingGame`, `featureShootingGame`, `featureIceSkating_SkillSelection`, `featureBugFixing`)

These iterations added Ice Skating routine building/judging, Curling stone physics/scoring/prediction, Shooting mobile button/calibration/raycast gameplay, and input/session/gameplay refinements:

- `RoutineManager`, `IceSkatingGame`, `JudgeManager`, `SkillManager`, `SkillDisplay`, `SkillChoice`, `SkillCard`, `JudgeData`, `SkatingSkill`, `Difficulty`, `DifficultyColours`, `GradingFrameController`, `GameFeedbackData`, and `SceneNavigator`
- `CurlingGame`, `StoneManager`, `CalculateScore`, and `BoundaryManager` (including `PredictEndPosition()` physics simulation and `FlashThenDisable` coroutine)
- `ShootingGame`, `WindManager`, `ZoomCameraManager`, `InputButtonController`, and extended `InputMode`, `PlayerController`, and `MicrogameBehaviour` input hooks

### Primary student-authored scripts

| Script | Purpose |
|----------|-----------|
| `PlayerController.cs` | Handles pointer movement (`Mathf.Lerp` + clamped X/Y bounds from `MovementProfileData`), click/drag-release/two-finger input routing, directional/action/select button handling, and `StopMovement()` |
| `InputButtonController.cs` | Implements `IPointerDownHandler` and `IPointerUpHandler` to route UI button presses and releases to `PlayerController` |
| `WindManager.cs` | Moves `windIndicatorAdjusted` within `displayRenderer.bounds` using `MovementProfileData` and evaluates scope calibration distance (`<= 0.005f`) |
| `ZoomCameraManager.cs` | Tracks `scopeAnchor` in `LateUpdate()`, applies `zoomFOV`, and runs `Shake` / `ShakeAction` coroutine |
| `MoveGates.cs` & `PrefabManager.cs` | Move gates along `Vector3.up` during active session timers and handle gate trigger/colour hooks |
| `SlalomGame.cs` & `GateScript.cs` | Manage Slalom scoring, piste/off-piste speed and vibration, gate triggers, progress, and medal/win/lose completion |

### Primary LO3 Evidence

The following gameplay systems are presented as student-authored programming evidence:

- Touch button, pointer, drag-release, and two-finger movement/input routing (`InputButtonController`, `PlayerController`, `InputMode`)
- Wind indicator movement within bounds and scope calibration detection (`WindManager`)
- Scope zoom camera tracking and shake coroutine (`ZoomCameraManager`)
- Gate scrolling, piste/off-piste speed/vibration state, and medal/win/lose completion (`SlalomGame`, `MoveGates`, `PrefabManager`, `GateScript`)

### Programming Concepts Demonstrated

| Concept | Evidence |
|----------|----------|
| Variables & Data Types | `currentSpeed`, `originalPosition`, `currentDirection`, `isScopeCalibrated`, `shotsFired`, `score`, `gateMoveSpeed`, `currentDuration` |
| Methods & Parameters | `HandlePointerMovement()`, `HandleMovement()`, `HandleDirectionalButtonClick(...)`, `StopMovement()`, `StartMovement(...)`, `Shake(...)`, `PredictEndPosition(...)` |
| Conditions | `Supports(InputMode)`, `isScopeCalibrated` check, `shotsFired >= maxShotsAllowed`, `CanAddSkill(...)`, and `session.isTimerStarted` / `IsRunning` guards |
| Classes & Encapsulation | `PlayerController`, `InputButtonController`, `WindManager`, `ZoomCameraManager`, `RoutineManager`, `JudgeManager`, `CurlingGame`, `StoneManager`, `MovementProfileData`, `InputProfileData` |
| Arrays & Collections | `gatesPrefabs` (`GateDefinition[]`), `skills` (`SkatingSkill[]`), `selectedSkills` (`List<SkatingSkill>`), `stones` (`List<StoneManager>`), `medalDisplays` (`MedalDisplay[]`), `Dictionary<string, MedalType>`, `Dictionary<Difficulty, Color32>`, `Dictionary<JudgeData, float>` |
| Loops & Coroutines | `CountdownCoroutine()`, `BeginRoutine()`, `ActionTimeout()`, `EndGame()`, `FlashThenDisable(...)`, `VibrateWhileOffPiste()`, `ShakeAction(...)`, `SkillManager.Start()` grid loop, `MainMenuController.RefreshMedals()` |
| Vectors | `Vector2`, `Vector3`, `Vector2.Distance`, `Vector3.up`, `ScreenToWorldPoint`, `Mathf.Lerp`, `Mathf.Clamp` |
| Delta Time | Frame-rate independent movement, speed acceleration, countdowns, action timers, and camera shake |
| Events & Input | `Pointer.current`, `Touchscreen.current`, `Keyboard.current`, `IPointerDownHandler`, `IPointerUpHandler`, `UnityEvent`, `event Action OnStoneStopped`, `OnPointerPressed()`, `OnDirectionalInput()`, `OnButtonTap()`, `OnStopMovement()` |
| Object Lifecycle | `Instantiate()`, `Destroy()`, `DontDestroyOnLoad`, `ObjectPool<T>` |
| Data-Driven Config | `GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `MedalThresholdsData`, `GameFeedbackData`, `GateDefinition`, `SkatingSkill`, `JudgeData` |
| Unit Testing (NUnit) | `InputProfileTests`, `MedalTests`, and `MovementProfileTests` under `Assets/Tests/Editmode/Unit/` |

### Key Pull Requests

| Pull Request | Purpose |
|--------------|---------|
| Progression (`featureProgression`) | Added medal/progression framework, main menu medal display, `OnPointerPressed()` hook, scene routes, and initial microgame integration |
| Game Configuration (`featureGameConfiguration`) | Added `GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `InputMode` flags, `GameInformationDisplay`, and profile-driven movement/input |
| Unit Testing (`featureUnitTesting`) | Added NUnit EditMode unit tests (`InputProfileTests`, `MedalTests`, `MovementProfileTests`) and updated `PlayerController` |
| Ice Skating (`featureIceSkatingGame`) | Added Ice Skating (`IceSkatingGame`, `SkatingSkill`, `Difficulty`, `DifficultyColours`, `SkillManager`, `GradingFrameController`), `GameFeedbackData`, and `SceneNavigator.OpenIceSkatingGame()` |
| Shooting (`featureShootingGame`) | Added Shooting gameplay (`ShootingGame`, `WindManager`, `ZoomCameraManager`), `InputButtonController`, and extended `InputMode` / `PlayerController` / `MicrogameBehaviour` button & directional hooks |
| Ice Skating Routine & Curling (`featureIceSkating_SkillSelection`) | Added `RoutineManager`, `JudgeManager`, and Ice Skating action/judging flow, Curling gameplay/scoring/prediction (`CurlingGame`, `StoneManager`, `CalculateScore`, `BoundaryManager`), and extended framework input/session/navigation |
| Bug Fixing (`featureBugFixing`) | Refined tap vs. swipe (`swipeThreshold = 100f`) and two-finger input routing in `PlayerController`, session phase/play-area handling in `MicrogameSession`, Curling turn/stop/scoring/boundary flow, Ice Skating routine/judge scoring, and Shooting/Slalom gameplay |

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

**Game title:** Slalom, Shooting & Curling (and Physics/Interaction Triggers, Raycasts, Simulation & Movement Across Microgames)  
**Location:** [Microgame documentation](Microgames/02-Physics-Interaction/README.md)

**Main technical focus:**  
2D and 3D physics trigger/collision handling (`OnTriggerEnter2D`, `OnTriggerEnter`), `UnityEvent` trigger routing, off-piste speed/vibration coroutines, raycast shooting, `Rigidbody` impulse/prediction, and pointer/movement bounds clamping.

### Primary student-authored scripts

| Script | Purpose |
|----------|-----------|
| `GateSuccess.cs` | Filters `"Player"` collisions in `OnTriggerEnter2D` and invokes `onGateTriggered` (`UnityEvent<GameObject, string>`) |
| `SlowdownTriggerManager.cs` | Filters `"Player"` collisions in `OnTriggerEnter2D` and invokes `onSlowdownTriggerEntered` (`UnityEvent<string>`) |
| `SlalomGame.cs` | Routes `GateTriggered` and `SlowdownTriggered`, manages `Piste()` / `OffPiste()` speed and `Handheld.Vibrate()` coroutine, spawns `gatePassEffect`, and updates score/progress/completion |
| `GatesPrefabManager.cs` | Registers `GateSuccess.onGateTriggered` and `SlowdownTriggerManager.onSlowdownTriggerEntered` listeners on spawned gate children |
| `CurlingGame.cs`, `StoneManager.cs`, `CalculateScore.cs` & `BoundaryManager.cs` | Handle stone launching/stopping, `Physics.simulationMode` trajectory prediction, house proximity scoring, and boundary velocity zeroing / flashing |
| `PlayerController.cs` & `MovementProfileData.cs` | Interpolates and clamps pointer/directional movement within `MovementProfileData` bounds (`minX`–`maxY`) and checks `InputMode` flags |

### Key pull requests

| Pull Request | Purpose |
|--------------|---------|
| `featureSlalomSprites` | Implemented 2D trigger events (`GateSuccess`, `SlowdownTriggerManager`), `UnityEvent` wiring in `GatesPrefabManager`, `Piste()` / `OffPiste()` speed & `Handheld.Vibrate()` coroutine in `SlalomGame`, `gatePassEffect` spawning, and `PlayerController` bounds/input handling |
| `featureShootingGame` | Extended `PlayerController` pointer clamping/input handling and added `WindManager` bounds clamping and raycast shooting |
| `featureIceSkating_SkillSelection` | Added Curling physics launch/stop/prediction/scoring/boundary scripts (`CurlingGame`, `StoneManager`, `CalculateScore`, `BoundaryManager`) and multi-touch/drag-release input routing |
| `featureBugFixing` | Refined Curling drag aiming/launching/stop/scoring/boundary behaviour, Shooting raycast/calibration/shot flow, Slalom gate/trigger/piste handling, and `PlayerController` bounds/input routing |

---

## 3. Timing, State and Logic

**Game title:** Slalom, Shooting, Ice Skating, Curling & Practice Tap (with Shared `MicrogameSession`, `MicrogameBehaviour` & `MedalManager`)  
**Location:** [Microgame documentation](Microgames/03-Timing-State-Logic/README.md)

**Main technical focus:**  
Session state machine (`Ready`, `Playing`, `Result`), countdown coroutine, microgame lifecycle (`Begin`, `End`, `Win`, `Lose`, `OnPointerPressed`), Ice Skating routine/action/judge state machine (`SkatingState`), Curling turn/shot completion, medal progression, and 3x3 skill grid UI.

### Primary student-authored scripts

| Script | Purpose |
|----------|-----------|
| `MicrogameSession.cs` & `MicrogameBehaviour.cs` | Manage session phases, countdown/timer state, `Begin`/`End` lifecycle, and `Win()`/`Lose()` completion |
| `RoutineManager.cs`, `JudgeManager.cs` & `IceSkatingGame.cs` | Drive Ice Skating routine building, countdown/timeout coroutines, action validation, weighted judge scoring, and medal/win completion |
| `CurlingGame.cs` & `StoneManager.cs` | Manage Curling player turns, shot counts (`totalShots`), `OnStoneStopped` turn/completion progression, and end-game medal/win flow |
| `ShootingGame.cs` | Implements raycast shooting, wind-calibration offset, shot counting (`maxShotsAllowed = 5`), medal calculation, and completion |
| `TargetTapGame.cs` | Implements shrinking-target timing, reaction scoring, decoy penalties, and `scoreToWin` completion |
| `MedalManager.cs` & `MainMenuController.cs` | Store non-regressing medals in `Dictionary<string, MedalType>` (`DontDestroyOnLoad`) and refresh main menu medal displays |

### Key pull requests

| Pull Request | Purpose |
|--------------|---------|
| Progression (`featureProgression`) | Introduced `MedalType`, `MedalThresholdsData`, `MedalManager`, `MainMenuController`, `MicrogameBehaviour` hooks, and initial microgame integration |
| Ice Skating (`featureIceSkatingGame`) | Added `IceSkatingGame`, `SkillManager`, `SkatingSkill`, `Difficulty`, `DifficultyColours`, `GameFeedbackData`, and `SceneNavigator.OpenIceSkatingGame()` |
| Shooting (`featureShootingGame`) | Completed `ShootingGame` shot/calibration/raycast/medal/completion flow and extended `MicrogameBehaviour` virtual hooks |
| Ice Skating Routine & Curling (`featureIceSkating_SkillSelection`) | Added `RoutineManager` state/action/timeout/scoring loop, `JudgeManager`, `CurlingGame` turn/completion flow, and `MicrogameSession` / `SceneNavigator` updates |
| Bug Fixing (`featureBugFixing`) | Refined `RoutineManager` routine/action/judge scoring flow, `CurlingGame` turn/shot completion, `MicrogameSession` phase & play-area lifecycle, and medal/completion calls |

---

## 4. Data, Collections and Algorithms

**Game title:** Slalom, Ice Skating & Curling (and Shared Progression, Configuration, Procedural Generation, Scoring & Skill UI Data Structures)  
**Location:** [Microgame documentation](Microgames/04-Data-Collections-Algorithms/README.md)

**Main technical focus:**  
Bitwise `[System.Flags]` enums (`GateConnection`, `InputMode`), `List<GateDefinition>` procedural selection and directional biasing, LINQ and dictionary-backed routine/judge/house-scoring logic, `Dictionary<string, MedalType>` medal progression, and 3x3 grid/colour mapping (`SkillManager`, `DifficultyColours`).

### Primary student-authored scripts

| Script | Purpose |
|----------|-----------|
| `GatesPrefabManager.cs`, `GateDefinition.cs` & `GateConnection.cs` | Filter `GateDefinition[]` by `(GateConnection)(1 << (location - 1))` bitmask into `List<GateDefinition>`, apply spawn biasing and Y rotation, and wire trigger events |
| `RoutineManager.cs`, `JudgeManager.cs`, `JudgeData.cs` & `SkatingSkill.cs` | Filter/cap routine skills (`List<SkatingSkill>`, LINQ duplicate count), compute weighted judge scores (`Dictionary<JudgeData, float>`, `Dictionary<JudgeScoreCategory, float>`), and size skill bars |
| `CalculateScore.cs` & `CurlingGame.cs` | Sort stones by squared distance to house centre, test circular house containment, and score consecutive winning-team stones |
| `InputMode.cs` & `InputProfileData.cs` | Provide `[System.Flags]` input capabilities and `ScriptableObject` profile configuration |
| `MedalManager.cs`, `MedalType.cs`, `MedalThresholdsData.cs` & `MainMenuController.cs` | Manage dictionary-backed non-regressing medal progression and main menu badge rendering |
| `SkillManager.cs`, `Difficulty.cs` & `DifficultyColours.cs` | Map skill difficulty to `Color32` via `Dictionary<Difficulty, Color32>` and position/size a 3x3 skill grid |

### Key pull requests

| Pull Request | Purpose |
|--------------|---------|
| `featureSlalomSprites` | Implemented `GatesPrefabManager` procedural generation, `GateDefinition`, `[System.Flags]` `GateConnection`, and directional spawn biasing |
| `featureUnitTesting` | Added NUnit EditMode unit tests (`InputProfileTests`, `MedalTests`, `MovementProfileTests`) for flags, medal ordering, and bounds clamping |
| `featureIceSkatingGame` | Added `SkillManager` 3x3 grid layout, `SkatingSkill`, `Difficulty`, and `DifficultyColours` |
| `featureIceSkating_SkillSelection` | Added `RoutineManager` routine/scoring collections, `JudgeManager` weightings, and `CalculateScore` stone sorting/house scoring |
| `featureBugFixing` | Refined `RoutineManager` skill filtering/scoring dictionaries, `CalculateScore` stone sorting/house scoring, `MedalManager` progression, and EditMode unit tests |

---


## Programming Concept Mapping

| Concept | Evidence |
|----------|----------|
| Variables and Data Types | `SlalomGame.cs`, `ShootingGame.cs`, `IceSkatingGame.cs`, `CurlingGame.cs`, `StoneManager.cs`, `RoutineManager.cs`, `TargetTapGame.cs`, `WindManager.cs`, `ZoomCameraManager.cs`, `SkatingSkill.cs`, `JudgeData.cs`, `MedalThresholdsData.cs`, `MovementProfileData.cs`, `GameFeedbackData.cs` |
| Methods and Parameters | `CreateNewGateFromPrefab()`, `GatePassed()`, `CalculateMedal()`, `AwardMedal()`, `Supports(InputMode)`, `ShotFiredInitiated(...)`, `CheckForCalibration()`, `Shake(...)`, `PredictEndPosition(...)`, `CalculateJudgeScore(...)` |
| Conditions | `OnTriggerEnter2D` tag checks, `Supports(InputMode)`, `!windManager.IsScopeCalibrated`, `shotsFired >= maxShotsAllowed`, `CanAddSkill(...)`, `CalculateMedal()`, `CheckForCompletion()` |
| Classes and Encapsulation | `SlalomGame`, `ShootingGame`, `IceSkatingGame`, `CurlingGame`, `StoneManager`, `RoutineManager`, `JudgeManager`, `TargetTapGame`, `PlayerController`, `InputButtonController`, `WindManager`, `ZoomCameraManager`, `SkillManager`, `MedalManager`, `MainMenuController` |
| Arrays, Collections & Flags | `gatesPrefabs` (`GateDefinition[]`), `matchedConnections` (`List<GateDefinition>`), `skills` (`SkatingSkill[]`), `selectedSkills` (`List<SkatingSkill>`), `stones` (`List<StoneManager>`), `medalDisplays` (`MedalDisplay[]`), `Dictionary<string, MedalType>`, `Dictionary<Difficulty, Color32>`, `Dictionary<JudgeData, float>`, `[System.Flags]` `GateConnection` & `InputMode` |
| Loops & Coroutines | `CountdownCoroutine()`, `BeginRoutine()`, `ActionTimeout()`, `EndGame()`, `FlashThenDisable(...)`, `VibrateWhileOffPiste()`, `ShakeAction(...)`, `GatesPrefabManager.Start()` / `CreateNewGateFromPrefab()`, `SkillManager.Start()`, `MainMenuController.RefreshMedals()` |
| Vectors | `Vector2`, `Vector3`, `Vector2.Distance`, `Vector3.up`, `ScreenToWorldPoint`, `Mathf.Lerp`, `Mathf.Clamp`, `RectTransform` grid & marker positioning |
| Delta Time | Gate movement, `PlayerController` & `WindManager` movement, `MicrogameSession` timer, `RoutineManager` action timeout, `TargetTapGame` shrinking, `ZoomCameraManager` shake |
| Events & Input | `OnTriggerEnter2D()`, `OnTriggerEnter()`, `Pointer.current`, `Touchscreen.current`, `Keyboard.current`, `IPointerDownHandler`, `IPointerUpHandler`, `UnityEvent`, `event Action OnStoneStopped`, `OnPointerPressed()`, `OnDirectionalInput()`, `OnButtonTap()`, `OnStopMovement()` |
| Object Lifecycle | `Instantiate()`, `Destroy()`, `DontDestroyOnLoad`, `ObjectPool<T>` |
| Data Assets & UI | `GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `MedalThresholdsData`, `GameFeedbackData`, `GateDefinition`, `SkatingSkill`, `JudgeData`, `GameInformationDisplay`, `MainMenuController`, `MedalDisplay`, `SkillDisplay` |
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
| LO2 – Game-engine features and mobile framework | Shared framework, configuration, feedback & medal systems, mobile/pointer/button input, camera/raycast/trigger/physics/UI systems and framework pull requests |
| LO3 – Student-authored mobile game components | Identified source files within the microgames and framework |
| LO4 – Testing simple game components | NUnit EditMode unit tests, testing documentation, commits, pull requests and supporting evidence |
| LO5 – Performance evaluation and optimisation | Performance investigation and profiler evidence |

---

# Build and Run Instructions

## Emulator

1. Open MobileGameProject in Unity 6.3.
2. Open the Main Menu scene (ensuring scenes such as `MainMenu`, `Slalom`, `Shooting`, `SkiJump`, `Curling`, `IceSkating`, and `PracticeTap` are in the build scene list).
3. Enter Play Mode.
4. Select a microgame from the microgame menu (such as Slalom, Shooting, Ice Skating, or Curling).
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