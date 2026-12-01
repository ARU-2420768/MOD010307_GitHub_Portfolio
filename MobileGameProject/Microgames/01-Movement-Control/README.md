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
- Pointer / Touch Input & Steering (`InverseLerp`, `MoveTowards`, `Clamp`)
- Parallel Arrays & Modulus Indexing
- Speed Progression & Feedback UI

---

## How It Works

The game generates a sequence of ski gates using predefined positions stored in an array.

Gates move down the screen using `Vector3.down` and `Time.deltaTime`.

When a gate reaches the end of the play area, it is destroyed and replaced with a new gate, creating a continuous gameplay loop until the timer expires.

In `featureMovementControls`, `PlayerController` reads pointer/touch X position, converts it via `ScreenToWorldPoint`, maps it with `Mathf.InverseLerp` into steering input, and accelerates horizontally with `Mathf.MoveTowards` and `Mathf.Clamp` within `minX` and `maxX` while `session.isTimerStarted` is active. `SlalomGame` populates `Kitzbuhel_Gates` (`gatesPrefab` and `fastGatesPrefab`) alongside the 20-entry `Kitzbuhel` position array, parents spawned gates under `playArea`, and provides `ShowFeedback` and `UpdateProgress`. `MoveGates` clamps `game.gateMoveSpeed` between `gateMinMoveSpeed` and `gateMaxMoveSpeed`, scales speed on passed/fast gates (`gateSpeedIncrease`, `fastGateSpeedIncrease`), and updates score/progress/feedback on trigger entry, while `GateScript` resets `game.gateMoveSpeed` to `gateMinMoveSpeed` and shows feedback on left/right gate triggers, and `MicrogameSession` guards `playArea3D` with null checks.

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

Pointer / Touch Input
    │
    ▼
PlayerController (Steering & Clamped X Movement)
    │
    ▼
SlalomGame (Spawn Initial & Replacement Gates + Score/Feedback UI)
    │
    ├──▶ MoveGates (Downward Movement, Speed Scaling & Gate Pass Logic)
    ├──▶ GateScript (Left/Right/Centre Trigger Feedback & Speed Reset)
    └──▶ RemoveGate (Destroy Gate & Call SlalomGame.CreateNewGate)

---

## Student-Authored Evidence (LO3)

| Script | Purpose |
|----------|-----------|
| SlalomGame.cs | Gate generation and game flow |
| MoveGates.cs | Gate movement |
| RemoveGate.cs | Gate destruction and replacement |
| GateScript.cs | Gate behaviour and visual feedback (plus speed reset on left/right trigger in featureMovementControls) |
| PlayerController.cs | Pointer/touch steering and clamped horizontal movement (added in featureMovementControls) |

---

## Programming Concepts

| Concept | Use | Link to code |
|----------|-----------|-----------|
| Vectors | Gate position | [SlalomGame.cs#L54](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/fd68946a8a8749c33415ebd9cfe45d9499ad6c71/MobileGameProject/Assets/Scripts/MicroGames/Slalom/SlalomGame.cs#L54) |
| Arrays | Gate position array | [SlalomGame.cs#L29](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/765530d6276324257a1388c3cf1bd998d5415a3d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/SlalomGame.cs#L29) |
| Methods | `CreateNewGate()` | [SlalomGame.cs#L63-L68](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/SlalomGame.cs#L63-L68) |
| Conditions | Trigger detection | [GateScript.cs#L28-L49](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/GateScript.cs#L28-L49) |
| Vectors | `Vector3.down` | [MoveGates.cs#L22-L26](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/MoveGates.cs#L22-L26) |
| Delta Time | Consistent movement speed | [MoveGates.cs#L22-L26](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/MoveGates.cs#L22-L26) |
| Events | `OnTriggerEnter2D()` | [MoveGates.cs#L29-L60](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/MoveGates.cs#L29-L60) |
| Object Lifecycle | `Instantiate()` | [SlalomGame.cs#L63-L68](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/SlalomGame.cs#L63-L68) |
| Object Lifecycle | `Destroy()` | [RemoveGate.cs#L26-L33](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/RemoveGate.cs#L26-L33) |
| Pointer / Touch Input | `Pointer.current` & `ScreenToWorldPoint` steering | [PlayerController.cs#L41-L50](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/69a3e1b58675be425dacfb95060db15614fdec9a/MobileGameProject/Assets/Scripts/MicroGames/Slalom/PlayerController.cs#L41-L50) |
| Steering | `Mathf.InverseLerp`, `Mathf.MoveTowards` | [PlayerController.cs#L30-L33](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/69a3e1b58675be425dacfb95060db15614fdec9a/MobileGameProject/Assets/Scripts/MicroGames/Slalom/PlayerController.cs#L30-L33) |
| Clamping | `Mathf.Clamp` | [PlayerController.cs#L52-L57](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/69a3e1b58675be425dacfb95060db15614fdec9a/MobileGameProject/Assets/Scripts/MicroGames/Slalom/PlayerController.cs#L52-L57) |
| Parallel Arrays | `Kitzbuhel_Gates` arrays | [SlalomGame.cs#L74-L79](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/69a3e1b58675be425dacfb95060db15614fdec9a/MobileGameProject/Assets/Scripts/MicroGames/Slalom/SlalomGame.cs#L74-L79) |
| Speed Bounds | `gateMinMoveSpeed`/`gateMaxMoveSpeed` | [MoveGates.cs#L51-L57](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/69a3e1b58675be425dacfb95060db15614fdec9a/MobileGameProject/Assets/Scripts/MicroGames/Slalom/MoveGates.cs#L51-L57) |



| Concept | Use | Link to code | 
|----------|-----------|-----------|
| Vectors | Gate position | (https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/fd68946a8a8749c33415ebd9cfe45d9499ad6c71/MobileGameProject/Assets/Scripts/MicroGames/Slalom/SlalomGame.cs#L54) |
| Arrays | Gate position array | (https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/765530d6276324257a1388c3cf1bd998d5415a3d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/SlalomGame.cs#L29) |
| Methods | `CreateNewGate()` | https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/SlalomGame.cs#L63-L68 |
| Conditions | Trigger detection | https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/GateScript.cs#L28-L49 |
| Vectors | `Vector3.down` | https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/MoveGates.cs#L22-L26 |
| Delta Time | Consistent movement speed | https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/MoveGates.cs#L22-L26 |
| Events | `OnTriggerEnter2D()` | https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/MoveGates.cs#L29-L60 |
| Object Lifecycle | `Instantiate()` | https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/SlalomGame.cs#L63-L68
| Object Lifecycle | `Destroy()` | https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/RemoveGate.cs#L26-L33|
| Pointer / Touch Input | Pointer.current & ScreenToWorldPoint steering | [https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/e40c2bc3cd7d58e99b39975040d6178320dc159d/MobileGameProject/Assets/Scripts/MicroGames/Slalom/RemoveGate.cs#L26-L33](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/69a3e1b58675be425dacfb95060db15614fdec9a/MobileGameProject/Assets/Scripts/MicroGames/Slalom/PlayerController.cs#L41-L50)|
| Steering | Mathf.InverseLerp, Mathf.MoveTowards| (https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/69a3e1b58675be425dacfb95060db15614fdec9a/MobileGameProject/Assets/Scripts/MicroGames/Slalom/PlayerController.cs#L30-L33)|
| Clamping | Mathf.Clamp  |(https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/69a3e1b58675be425dacfb95060db15614fdec9a/MobileGameProject/Assets/Scripts/MicroGames/Slalom/PlayerController.cs#L52-L57)|
| Parallel Arrays | Kitzbuhel_Gates arrays | https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/69a3e1b58675be425dacfb95060db15614fdec9a/MobileGameProject/Assets/Scripts/MicroGames/Slalom/SlalomGame.cs#L74-L79|
| Speed Bounds | gateMinMoveSpeed/gateMaxMoveSpeed | (https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/69a3e1b58675be425dacfb95060db15614fdec9a/MobileGameProject/Assets/Scripts/MicroGames/Slalom/MoveGates.cs#L51-L57)|


---

## Design Decisions

### Array-Based Positions

An array was used to store gate positions, the original idea was to have multiple 'locations' for the slalom, and the slalom gates would be the same for each location. The array would be a fixed amount. When finishing looping through the array I would then restart using a modulus selection (items[index % items.Length];)

In featureMovementControls, Kitzbuhel was expanded to 20 entries and paired with Kitzbuhel_Gates (gatesPrefab and fastGatesPrefab), still cycling via modulus (gateNumber % Kitzbuhel_Gates.Length).

### Runtime Gate Generation

Gates are created and destroyed during gameplay rather than placing all gates in the scene, making the game easier to expand and maintain as well as aiding garbage collection.

In featureMovementControls, gates are parented under playArea on spawn, and MoveGates scales game.gateMoveSpeed (clamped between gateMinMoveSpeed and gateMaxMoveSpeed) while GateScript resets speed to gateMinMoveSpeed on left/right gate triggers.

### Delta Time Movement

`Time.deltaTime` ensures gameplay speed remains consistent across different devices and frame rates.
In featureMovementControls, PlayerController also uses Time.deltaTime with Mathf.MoveTowards and horizontal clamping (minX to maxX) from pointer input.
---

### Pointer-Driven Steering & Known Limitations (featureMovementControls)
Mapping pointer X via ScreenToWorldPoint and Mathf.InverseLerp into SetSteering gives smooth, bounded mobile/pointer steering.

Limitations to address: OnTriggerEnter2D in MoveGates and GateScript does not yet filter by the player collider, MoveGates switches on gameObject.name (including (Clone)), score does not yet trigger Win() or reset cleanly on replay, and RemoveGate.Start() still has an unused BoxCollider2D local variable.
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
| Initial gates generated | PASS |
| Gates move correctly | PASS |
| Gates destroy correctly | PASS |
| Replacement gates spawn | PASS |
| Countdown starts correctly | PASS |
| Game ends when timer expires | PASS |
| Pointer steering & clamping | IN PROGRESS |
| Gate speed scaling, score & feedback | PASS |
| playArea3D null defensive code in MicrogameSession | ADDED |

---

## AI Assistance

AI was used for:

- Architecture discussions
- Debugging suggestions
- Unity API explanations
- Analysing differences and edge cases between the second codebase (featureSlalomGame) and third codebase (featureMovementControls)

The gameplay systems presented as LO3 evidence were implemented and validated by the student.
