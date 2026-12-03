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

This iterative process demonstrates the progression from a playable prototype into a movement and control microgame integrated with progression tracking.

### Primary student-authored scripts

| Script | Purpose |
|----------|-----------|
| SlalomGame.cs | Controls gate generation, game flow, scoring, progress tracking, medal evaluation, and win completion |
| PlayerController.cs | Handles player steering using touch/pointer input and forwards pointer press events via `OnPointerPressed()` |
| MoveGates.cs | Controls gate movement, speed bounds/scaling, and trigger-based gate feedback |
| RemoveGate.cs | Removes gates and triggers replacement generation |
| GateScript.cs | Handles gate feedback, interaction states, and speed reset on side triggers |

### Primary LO3 Evidence

The following gameplay systems are presented as student-authored programming evidence:

- Array-driven gate generation
- Continuous gate replacement system
- Touch-controlled player movement and pointer press forwarding
- Gate speed progression and speed reset
- Score and completion tracking system
- Trigger-based gate interaction
- Dynamic difficulty scaling and medal evaluation

### Programming Concepts Demonstrated

| Concept | Evidence |
|----------|----------|
| Variables & Data Types | Gate speeds, score, `gatesCleared`, and gate positions |
| Methods & Parameters | `CreateNewGate()`, `UpdateProgress()`, `ShowFeedback()`, `GatePassed()`, `CalculateMedal()`, `CheckForCompletion()` |
| Conditions | Gate interaction, movement control, medal thresholds, and completion checks |
| Classes & Encapsulation | `SlalomGame`, `PlayerController`, `MoveGates`, `GateScript`, `RemoveGate` |
| Arrays | `Kitzbuhel` gate positions and `Kitzbuhel_Gates` prefab selection |
| Loops | Initial gate generation |
| Vectors | `Vector3.down` movement, `ScreenToWorldPoint`, and player positioning |
| Delta Time | Frame-rate independent movement and steering |
| Events | `OnTriggerEnter2D()` and `OnPointerPressed()` |
| Collections | Gate arrays, prefab arrays, and `MedalManager` dictionary |
| Object Lifecycle | `Instantiate()`, `Destroy()`, and `DontDestroyOnLoad` |
| Input System | Pointer-based steering and press detection |
| Data-Driven Config | `MedalThresholdsData` (`ScriptableObject`) |

### Key Pull Requests

| Pull Request | Purpose |
|--------------|---------|
| Slalom Game | Initial Slalom implementation, countdown system and gate framework |
| Movement Controls | Added touch controls, scoring, gate progression, fast gates and gameplay balancing |
| Progression (`featureProgression`) | Added medal/progression framework, main menu medal display, `OnPointerPressed()` hook, scene routes (`Shooting`, `SkiJump`, `Curling`), `SlalomGame` completion/medals, and initial `ShootingGame` script |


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

**Game title:** _Shooting (initial prototype in `featureProgression`)_  
**Location:** [Microgame documentation](Microgames/03-Timing-State-Logic/README.md)

**Main technical focus:**  
Timing, sequencing, changing game states, rules, success/failure conditions or reaction-based gameplay.

### Primary student-authored scripts

| Script | Purpose |
|----------|-----------|
| ShootingGame.cs | Initial microgame script integrating `MedalThresholdsData`, `MedalManager`, `OnPointerPressed()` / `ShotFired()`, and `Win()` |

### Key pull requests

| Pull Request | Purpose |
|--------------|---------|
| Progression (`featureProgression`) | Introduced initial `ShootingGame` script, `OnPointerPressed()` hook, and `SceneNavigator` route for `Shooting` |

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
| Variables and Data Types | `SlalomGame.cs`, `ShootingGame.cs`, `MedalThresholdsData.cs` |
| Methods and Parameters | `CreateNewGate()`, `GatePassed()`, `CalculateMedal()`, `AwardMedal()` |
| Conditions | Gate interaction logic, `CalculateMedal()`, `CheckForCompletion()` |
| Classes and Encapsulation | `SlalomGame`, `PlayerController`, `MedalManager`, `MainMenuController` |
| Arrays & Collections | `Kitzbuhel` / `Kitzbuhel_Gates` arrays, `MedalDisplay[]`, `Dictionary<string, MedalType>` |
| Loops | Initial gate generation and `MainMenuController.RefreshMedals()` |
| Vectors | `Vector3.down` and `ScreenToWorldPoint` |
| Delta Time | Gate movement and steering |
| Events & Input | `OnTriggerEnter2D()`, `Pointer.current`, `OnPointerPressed()` |
| Object Lifecycle | `Instantiate()`, `Destroy()`, `DontDestroyOnLoad` |
| Data Assets & UI | `MedalThresholdsData` (`ScriptableObject`), `MainMenuController`, `MedalDisplay` |
| Scene Management | `SceneNavigator` (`Slalom`, `Shooting`, `SkiJump`, `Curling`, `MainMenu`, `PracticeTap`) |

# Shared Framework

See [Framework documentation](Documentation/Framework.md) and [Progression and Framework documentation](Documentation/Progression-and-Framework.md).

The framework documentation explains how the microgames are connected (`MicrogameBehaviour`, `MicrogameSession`, `SceneNavigator`), how progression and medal tracking work (`MedalType`, `EventResult`, `MedalDisplay`, `MedalManager`, `MedalThresholdsData`, `MainMenuController`), and identifies permitted AI-supported development used to create, review, or integrate the framework.

---

# Testing and Debugging

See [Testing documentation](Documentation/Testing.md).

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
| LO1 – Programming knowledge and syntax | Microgame source code, progression/framework code, Microgame READMEs and relevant pull requests |
| LO2 – Game-engine features and mobile framework | Shared framework, progression/medal system, mobile/pointer input/UI and framework pull requests |
| LO3 – Student-authored mobile game components | Identified source files within the microgames |
| LO4 – Testing simple game components | Testing documentation, commits, pull requests and supporting evidence |
| LO5 – Performance evaluation and optimisation | Performance investigation and profiler evidence |

---

# Build and Run Instructions

## Emulator

1. Open MobileGameProject in Unity 6.3.
2. Open the Main Menu scene (ensuring scenes such as `MainMenu`, `Slalom`, `Shooting`, `SkiJump`, `Curling`, and `PracticeTap` are in the build scene list).
3. Enter Play Mode.
4. Select a microgame from the microgame menu (such as Slalom or Shooting).
5. Verify the countdown begins, gameplay starts, and medals update on return to the main menu where applicable.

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
- Progression framework and integration support

AI was not used to generate the student-authored gameplay systems presented as primary evidence for Learning Outcome 3.

Details of AI assistance are documented within the relevant pull requests.

# Submission State

**Git tag / release:**  
**Commit hash:**  

The version identified above is the version submitted for assessment.

Any commits made after this point are not part of the submitted assessment unless otherwise agreed with the Module Leader.
