# Movement and Control

## Game Title

Slalom

## Overview

Slalom is a skiing microgame where the player must navigate through a continuous sequence of gates before the timer expires.

**Primary Technical Area:** Movement and Control

**Key Concepts:**

- Vectors
- Delta Time
- Arrays
- Methods
- Trigger Events
- Runtime Object Management
- Pointer / Touch Input & Steering (`Lerp`, `InverseLerp`, `MoveTowards`, `Clamp`)
- Parallel Arrays & Modulus Indexing
- Speed Progression & Feedback UI
- Medal Thresholds & Completion (`MedalThresholdsData`, `MedalManager`, `CalculateMedal()`, `CheckForCompletion()`)
- Profile-Driven Movement & Input Flags (`GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `InputMode`, `GameInformationDisplay`, `GameFeedbackData`)
- Unit Testing (`InputProfileTests`, `MedalTests`, `MovementProfileTests`)

---

## How It Works

The game generates a sequence of ski gates using predefined positions stored in an array.

Gates move down the screen using `Vector3.down` and `Time.deltaTime`.

When a gate reaches the end of the play area, it is destroyed and replaced with a new gate, creating a continuous gameplay loop until the timer expires.

In `featureMovementControls`, `PlayerController` reads pointer/touch X position, converts it via `ScreenToWorldPoint`, maps it with `Mathf.InverseLerp` into steering input, and accelerates horizontally with `Mathf.MoveTowards` and `Mathf.Clamp` within `minX` and `maxX` while `session.isTimerStarted` is active. `SlalomGame` populates `Kitzbuhel_Gates` (`gatesPrefab` and `fastGatesPrefab`) alongside the 20-entry `Kitzbuhel` position array, parents spawned gates under `playArea`, and provides `ShowFeedback` and `UpdateProgress`. `MoveGates` clamps `game.gateMoveSpeed` between `gateMinMoveSpeed` and `gateMaxMoveSpeed`, scales speed on passed/fast gates (`gateSpeedIncrease`, `fastGateSpeedIncrease`), and updates score/progress/feedback on trigger entry, while `GateScript` resets `game.gateMoveSpeed` to `gateMinMoveSpeed` and shows feedback on left/right gate triggers, and `MicrogameSession` guards `playArea3D` with null checks.

In `featureProgression`, `PlayerController` also checks `Pointer.current.press.wasPressedThisFrame` and forwards the press to `game.OnPointerPressed()` (via the virtual method added to `MicrogameBehaviour`), while `SlalomGame` tracks `gatesCleared`, evaluates score against `MedalThresholdsData` (`bronze`, `silver`, `gold`) via `CalculateMedal()`, records medals with `MedalManager.Instance.AwardMedal(gameName, medal)`, and calls `Win()` in `CheckForCompletion()` once `gatesCleared >= Kitzbuhel_Gates.Length`.

In `featureGameConfiguration`, `PlayerController1` (`MicrogameCourse.Framework.PlayerController1`) introduces profile-driven configuration via `GameConfigurationData` (`inputProfile`, `movementProfile`, `medalThresholds`, `gameName`, `description`), `MovementProfileData` (`maxSpeed`, `acceleration`, `deceleration`, `useSmoothing`, `minX`, `maxX`, `minY`, `maxY`), `InputProfileData` (`supportedInputs`), and `[Flags]` `InputMode` (`None`, `Click`, `DoubleClick`, `Drag`, `DragRelease`, `TwoFingerDrag`, `TwoFingerTap`), interpolating X and Y smoothly with `Mathf.Lerp` toward pointer world coordinates clamped around `originalPosition` (`minX`/`maxX`/`minY`/`maxY`) while checking `Supports(InputMode)` (`HasFlag`) and `Pointer.current.press.wasPressedThisFrame` before calling `game?.OnPointerPressed()`; `GameInformationDisplay` also displays `gameConfig.gameName` and `gameConfig.description` on `Start()`.

In `featureUnitTesting`, `PlayerController` (`MicrogameCourse.Framework.PlayerController`) adopts the profile-driven configuration pattern (`gameConfigData` with `GameConfigurationData` / `MovementProfileData` / `InputProfileData`, `Mathf.Lerp` X/Y movement clamped around `originalPosition`, `Supports(InputMode)` flag checks, and `game?.OnPointerPressed()`), alongside NUnit EditMode tests in `Assets/Tests/Editmode/Unit/` (`InputProfileTests.cs`, `MedalTests.cs`, and `MovementProfileTests.cs`).

In `featureIceSkatingGame`, `SlalomGame` re-enables `CreateNewGate()` instantiation and index incrementing (`Instantiate(Kitzbuhel_Gates[gateNumber % Kitzbuhel_Gates.Length], new Vector3(Kitzbuhel[gateNumber % Kitzbuhel.Length], 3.5f, 0), Quaternion.identity, playArea); gateNumber++;`), expands `Kitzbuhel_Gates` in `Awake()` to 9 entries (`gatesPrefab`, `fastGatesPrefab`), and expands `InitialiseFirstNewGates()` to loop `for (int i = 1; i < 6; i++)`[cite: 2].

---

## Architecture

```text
SlalomGame
    │
    ├── Create Gates
    │
    ▼
MoveGates
    │
    ▼
Gate Movement
    │
    ▼
RemoveGate
    │
    ▼
Destroy & Replace Gate

```text

Pointer / Touch Input + GameConfigurationData / InputProfileData / MovementProfileData
    │
    ├──▶ game?.OnPointerPressed() [MicrogameBehaviour virtual hook]
    ▼
PlayerController / PlayerController1 (Lerp / Steering & Clamped Bounds Movement)
    │
    ▼
SlalomGame + GameInformationDisplay (Spawn Initial & Replacement Gates + Score/Medals/Feedback/Info UI)
    │
    ├──▶ MoveGates (Downward Movement, Speed Scaling & Gate Pass Logic)
    ├──▶ GateScript (Left/Right/Centre Trigger Feedback & Speed Reset)
    └──▶ RemoveGate (Destroy Gate & Call SlalomGame.CreateNewGate)

---

## Student-Authored Evidence (LO3)

| Script | Purpose |
|----------|-----------|
| SlalomGame.cs | Gate generation and game flow (plus medal evaluation and win completion in featureProgression, and active `CreateNewGate()` spawning / 9-entry `Kitzbuhel_Gates` / `i < 6` initial loop in featureIceSkatingGame) |
| MoveGates.cs | Gate movement (plus speed scaling/clamping and trigger feedback) |
| RemoveGate.cs | Gate destruction and replacement |
| GateScript.cs | Gate behaviour and visual feedback (plus speed reset on left/right trigger in featureMovementControls) |
| PlayerController.cs | Pointer/touch steering and clamped horizontal movement (added in featureMovementControls), OnPointerPressed() forwarding (added in featureProgression), and profile-driven movement/InputMode handling (updated in featureUnitTesting) |
| PlayerController1.cs | Profile-driven pointer movement with `Mathf.Lerp` and clamped X/Y bounds (`MovementProfileData`), `InputMode` flag checks (`Supports`), and `OnPointerPressed()` forwarding (added in featureGameConfiguration) |
| SlalomPlayer.cs | Player visual colour setup (OnValidate) |

---

## Programming Concepts

| Concept | Use | Link to code | 
|----------|-----------|-----------|
| Vectors | Gate position | (https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/fd68946a8a8749c33415ebd9cfe45d9499ad6c71/MobileGameProject/Assets/Scripts/MicroGames/Slalom/SlalomGame.cs#L54) |
| Arrays | Gate position array | (https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/765530d6276324257a1388c3cf1bd998d5415a3d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/SlalomGame.cs#L29) |
| Methods | `CreateNewGate()` | (https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/SlalomGame.cs#L63-L68) |
| Methods | `GatePassed()` | () |
| Methods | `CalculateMedal()` | () |
| Methods | `CheckForCompletion()` | () |
| Methods | `Supports(InputMode)` & `HandleMovement()` | () |
| Conditions | Trigger detection | (https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/GateScript.cs#L28-L49) |
| Conditions | Medal / Completion checks | () |
| Conditions | `InputMode.HasFlag(...)` & null/timer guards | () |
| Vectors | `Vector3.down` | (https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/MoveGates.cs#L22-L26) |
| Delta Time | Consistent movement speed | (https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/MoveGates.cs#L22-L26) |
| Events | `OnTriggerEnter2D()` | (https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/MoveGates.cs#L29-L60) |
| Events | `OnPointerPressed()` | () |
| Object Lifecycle | `Instantiate()` | (https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/SlalomGame.cs#L63-L68) |
| Object Lifecycle | `Destroy()` | (https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/RemoveGate.cs#L26-L33) |
| Pointer / Touch Input | Pointer.current & ScreenToWorldPoint steering | (https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/69a3e1b58675be425dacfb95060db15614fdec9a/MobileGameProject/Assets/Scripts/MicroGames/Slalom/PlayerController.cs#L41-L50)|
| Steering | Mathf.InverseLerp, Mathf.MoveTowards, Mathf.Lerp| (https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/69a3e1b58675be425dacfb95060db15614fdec9a/MobileGameProject/Assets/Scripts/MicroGames/Slalom/PlayerController.cs#L30-L33)|
| Clamping | Mathf.Clamp (X/Y bounds around `originalPosition`) |(https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/69a3e1b58675be425dacfb95060db15614fdec9a/MobileGameProject/Assets/Scripts/MicroGames/Slalom/PlayerController.cs#L52-L57)|
| Parallel Arrays | Kitzbuhel_Gates arrays | (https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/69a3e1b58675be425dacfb95060db15614fdec9a/MobileGameProject/Assets/Scripts/MicroGames/Slalom/SlalomGame.cs#L74-L79) |
| Speed Bounds | gateMinMoveSpeed/gateMaxMoveSpeed | (https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/69a3e1b58675be425dacfb95060db15614fdec9a/MobileGameProject/Assets/Scripts/MicroGames/Slalom/MoveGates.cs#L51-L57)|
| Medal Thresholds | MedalThresholdsData | ()|
| Configuration Profiles | `GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `InputMode`, `GameFeedbackData` | ()|
| Unit Tests | `InputProfileTests.cs`, `MedalTests.cs`, `MovementProfileTests.cs` | ()|

---



## Design Decisions

### Array-Based Positions

An array was used to store gate positions, the original idea was to have multiple 'locations' for the slalom, and the slalom gates would be the same for each location. The array would be a fixed amount. When finishing looping through the array I would then restart using a modulus selection (items[index % items.Length];)

In featureMovementControls, Kitzbuhel was expanded to 20 entries and paired with Kitzbuhel_Gates (gatesPrefab and fastGatesPrefab), still cycling via modulus (gateNumber % Kitzbuhel_Gates.Length).

In featureProgression, SlalomGame also added MedalThresholdsData (ScriptableObject), CalculateMedal(), GatePassed(), and CheckForCompletion() to award medals through MedalManager and call Win() when gatesCleared >= Kitzbuhel_Gates.Length.

In featureIceSkatingGame, `Kitzbuhel_Gates` was expanded to 9 elements (`gatesPrefab` and `fastGatesPrefab`), `InitialiseFirstNewGates()` was updated to loop `i < 6`, and `CreateNewGate()` instantiation/index incrementing was re-enabled[cite: 2].

### Runtime Gate Generation

Gates are created and destroyed during gameplay rather than placing all gates in the scene, making the game easier to expand and maintain as well as aiding garbage collection.

In featureMovementControls, gates are parented under playArea on spawn, and MoveGates scales game.gateMoveSpeed (clamped between gateMinMoveSpeed and gateMaxMoveSpeed) while GateScript resets speed to gateMinMoveSpeed on left/right gate triggers.



### Delta Time Movement

`Time.deltaTime` ensures gameplay speed remains consistent across different devices and frame rates.
In featureMovementControls, PlayerController also uses Time.deltaTime with Mathf.MoveTowards and horizontal clamping (minX to maxX) from pointer input.
---

### Pointer-Driven Steering, Configuration Profiles & Known Limitations (featureMovementControls, featureProgression, featureGameConfiguration, featureUnitTesting & featureIceSkatingGame)
Mapping pointer X via ScreenToWorldPoint and Mathf.InverseLerp into SetSteering gives smooth, bounded mobile/pointer steering, PlayerController / PlayerController1 forwards pointer press events to game?.OnPointerPressed(), and profile-driven movement (`Mathf.Lerp` toward pointer world X/Y clamped to `minX`/`maxX`/`minY`/`maxY` around `originalPosition`) and `InputMode` flag checks (`Supports(InputMode)`) are in `PlayerController` (`featureUnitTesting`) as well as `PlayerController1` (`featureGameConfiguration`), supported by EditMode unit tests (`InputProfileTests`, `MedalTests`, `MovementProfileTests`) and active gate replacement in `SlalomGame.CreateNewGate()` (`featureIceSkatingGame`)[cite: 2].

Limitations to address: OnTriggerEnter2D in MoveGates and GateScript does not yet filter by the player collider; MoveGates switches on gameObject.name (including (Clone)) and increments game.score directly on SGate_Fast(Clone) without calling GatePassed() or CheckForCompletion(); `Kitzbuhel_Gates` has 9 elements while `InitialiseFirstNewGates()` loops `i < 6` (`gateNumber` reaches `6` before `CreateNewGate()` wraps with `% Kitzbuhel_Gates.Length`); `HandleMovement()` uses `gameConfigData.movementProfile` and `mainCamera` without null checks, `deceleration` and `useSmoothing` on `MovementProfileData` and `HandleDoubleClick`/`HandleDrag`/`HandleDragAndRelease`/`HandleTwoFingerTap`/`HandleTwoFingerDrag` are not yet implemented, and `HandleClick()` in `PlayerController1` logs `"Click"` every frame while `InputMode.Click` is true; CalculateMedal() does not null-check thresholds; score/gatesCleared do not reset cleanly on replay; and RemoveGate.Start() still has an unused BoxCollider2D local variable[cite: 2].

## Key Commits

| Commit | Change |
|-----------|-----------|
| 1289641 | Added Slalom game and countdown |
| 39e8005 | Generated initial gates |
| 44c99d3 | Added gate destruction |
| 2966103 | Added gate replacement |
| b300ce4 | Added colour feedback |
| 5ce845e | Added array-based gate positions |

---

## Testing Summary

| Test | Result |
|--------|--------|
| Initial gates generated | PASS (`InitialiseFirstNewGates()` spawns start gate + 5 gates for `i < 6`)[cite: 2] |
| Gates move correctly | PASS |
| Gates destroy correctly | PASS |
| Replacement gates spawn | PASS (`CreateNewGate()` spawning and `gateNumber++` re-enabled in `featureIceSkatingGame`)[cite: 2] |
| Countdown starts correctly | PASS |
| Game ends when timer expires | PASS |
| Pointer steering & clamping | IN PROGRESS (`PlayerController` and `PlayerController1` use `Mathf.Lerp` X/Y & `MovementProfileData` bounds + `InputMode` flag checks) |
| Gate speed scaling, score & feedback | PASS |
| playArea3D null defensive code in MicrogameSession | ADDED |
| Medal evaluation & Win() on completion | PASS |
| EditMode unit tests (`InputProfileTests`, `MedalTests`, `MovementProfileTests`) | ADDED (`featureUnitTesting`) |



---

## AI Assistance

AI was used for:

- Architecture discussions
- Debugging suggestions
- Unity API explanations
- Unit test structure and edge-case review
- Analysing differences and edge cases across `featureSlalomGame`, `featureMovementControls`, `featureProgression`, `featureGameConfiguration`, `featureUnitTesting`, and `featureIceSkatingGame`[cite: 2]

The gameplay systems presented as LO3 evidence were implemented and validated by the student.
