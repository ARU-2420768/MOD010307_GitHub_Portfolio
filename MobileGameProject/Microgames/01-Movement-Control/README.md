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

---

## How It Works

The game generates a sequence of ski gates using predefined positions stored in an array.

Gates move down the screen using `Vector3.down` and `Time.deltaTime`.

When a gate reaches the end of the play area, it is destroyed and replaced with a new gate, creating a continuous gameplay loop until the timer expires.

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
```

---

## Student-Authored Evidence (LO3)

| Script | Purpose |
|----------|-----------|
| SlalomGame.cs | Gate generation and game flow |
| MoveGates.cs | Gate movement |
| RemoveGate.cs | Gate destruction and replacement |
| GateScript.cs | Gate behaviour and visual feedback |

---

## Programming Concepts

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

---

## Design Decisions

### Array-Based Positions

An array was used to store gate positions, the original idea was to have multiple 'locations' for the slalom, and the slalom gates would be the same for each location. The array would be a fixed amount. When finishing looping through the array I would then restart using a modulus selection (items[index % items.Length];)

### Runtime Gate Generation

Gates are created and destroyed during gameplay rather than placing all gates in the scene, making the game easier to expand and maintain as well as aiding garbage collection.

### Delta Time Movement

`Time.deltaTime` ensures gameplay speed remains consistent across different devices and frame rates.

---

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

---

## AI Assistance

AI was used for:

- Architecture discussions
- Debugging suggestions
- Unity API explanations

The gameplay systems presented as LO3 evidence were implemented and validated by the student.
