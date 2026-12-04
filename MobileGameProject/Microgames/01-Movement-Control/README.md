# Movement and Control

## Game Title

Slalom

## Overview

Slalom is a skiing microgame where the player navigates through a procedurally generated skiing course, avoids off-piste slowdowns, and triggers gate and piste events before the session ends.

**Primary Technical Area:** Movement and Control

**Key Concepts:**

- Procedural Course Generation (`GatesPrefabManager`, `GateDefinition`, `[Flags]` `GateConnection`)
- Spawn Biasing & Transform Positioning/Rotation (`Mathf.Lerp`, `Mathf.Abs`, `Random.value`, `Quaternion.Euler`, `laneWidth`, `nextOffset`)
- 2D Physics Triggers & `UnityEvent` Routing (`OnTriggerEnter2D`, `GateSuccess`, `SlowdownTriggerManager`, `SlalomGame.GateTriggered`, `SlalomGame.SlowdownTriggered`)
- Speed & Haptic Feedback (`Piste()`, `OffPiste()`, `gateDefaultMoveSpeed`, `gateMinMoveSpeed`, `Handheld.Vibrate()` coroutine)
- Medal Evaluation & End-of-Session Outcomes (`MedalThresholdsData`, `MedalManager`, `CalculateMedal()`, `CheckForCompletion()`, `End()`, `Win()`, `Lose()`)
- Profile-Driven Movement & Input Flags (`GameConfigurationData`, `MovementProfileData`, `InputProfileData`, `InputMode`, `GameInformationDisplay`, `GameFeedbackData`, `PlayerController`)
- Unit Testing (`InputProfileTests`, `MedalTests`, `MovementProfileTests`)

---

## How It Works

In `featureSlalomSprites`, `GatesPrefabManager` generates the Slalom course in `Start()` by spawning two initial gates via `CreateSpecificGateFromPrefab(gatesPrefabsSSS)` followed by 30 procedural gates via `CreateNewGateFromPrefab()`. Each gate uses a `GateDefinition` (`ScriptableObject` with `prefab`, `allowedLocations` as `[Flags]` `GateConnection` from `Position1` to `Position13`, `nextOffset` in `[-4, 4]`, and `offsetAmount`), filters candidates matching `(GateConnection)(1 << (location - 1))`, applies dynamic directional bias (`biasStrength = Mathf.Lerp(0.6f, 0.95f, Mathf.Abs(location - 7f) / 6f)` and edge flips at `location >= 12` or `location <= 2`), sets `localPosition` along `game.lastGateSpawnLocation` and Y-axis `localRotation` (`0f` or `180f`), wires `GateSuccess.onGateTriggered` and `SlowdownTriggerManager.onSlowdownTriggerEntered` listeners, and advances `location` and `game.lastGateSpawnLocation`.

`GateSuccess` and `SlowdownTriggerManager` check `collision.tag != "Player"` in `OnTriggerEnter2D` before invoking their `UnityEvent`s. `SlalomGame` routes `GateTriggered` to `GatePassed(gate)` (incrementing `gatesCleared` and `score`, spawning and timed-destroying `gatePassEffect`, updating progress, and calling `CheckForCompletion()`) or `GateMissed()`, and routes `SlowdownTriggered` to `Piste()` (restoring `gateMoveSpeed = gateDefaultMoveSpeed` and stopping any active vibration coroutine) or `OffPiste()` (setting `gateMoveSpeed = gateMinMoveSpeed` and starting `VibrateWhileOffPiste()` calling `Handheld.Vibrate()`). `SlalomGame` also updates `lastGateSpawnLocation` in `Update()` when `IsRunning` is true, checks `score > gameConfig.medalThresholds.gold` in `CheckForCompletion()`, and in `End()` evaluates `CalculateMedal()`, awards the medal through `MedalManager.Instance.AwardMedal(gameName, medal)`, and calls `Win()` if `medal != MedalType.Unranked` or `Lose()` otherwise.

Alongside this, `MovementProfileData` includes `[Header("Rotation")]` fields (`rotateWithMovement`, `maxRotationAngle`, `rotationSpeed`), `PlayerController` uses `GameConfigurationData` (`Mathf.Lerp` X/Y movement clamped around `originalPosition` by `MovementProfileData` bounds, `Supports(InputMode)` flag checks, and `game?.OnPointerPressed()`), `GameInformationDisplay` binds `gameConfig` text and `SuccessFeedback()` / `FailureFeedback()`, `MicrogameSession.Finish(bool won)` deactivates `playArea3D`, and EditMode unit tests cover `InputProfileTests`, `MedalTests`, and `MovementProfileTests`.

---

## Architecture

```text
GatesPrefabManager + GateDefinition + GateConnection
    │
    ├──▶ Instantiate Gate Prefabs (playArea) + Set localPosition & Y Rotation (0f / 180f)
    ├──▶ Subscribe to GateSuccess.onGateTriggered ──────────────────▶ SlalomGame.GateTriggered (GatePassed / GateMissed)
    └──▶ Subscribe to SlowdownTriggerManager.onSlowdownTriggerEntered ─▶ SlalomGame.SlowdownTriggered (Piste / OffPiste + Vibrate)

PlayerController + GameConfigurationData + MovementProfileData + InputProfileData
    │
    ├──▶ Lerp & Clamp Position Around originalPosition + Rotation Settings
    └──▶ Supports(InputMode) + OnPointerPressed() ──▶ MicrogameBehaviour / MicrogameSession (Begin / Update / End -> Win / Lose + MedalManager)

---



## Student-Authored Evidence (LO3)

| Script | Purpose |
|---|---|
| `GateDefinition.cs` | `ScriptableObject` (`Framework/Slalom/GateDefinition`) defining `prefab`, `allowedLocations` (`GateConnection`), `nextOffset` (`[Range(-4, 4)]`), and `offsetAmount` |
| `GateConnection.cs` | `[System.Flags]` enum (`None = 0` through `Position13 = 4096`) for course location compatibility |
| `GatesPrefabManager.cs` | Spawns two initial `gatesPrefabsSSS` gates and 30 procedural gates using `GateConnection` bitmask filtering, spawn biasing, Y rotation (`0f` / `180f`), and `GateSuccess` / `SlowdownTriggerManager` `UnityEvent` listener wiring |
| `GateSuccess.cs` | Filters `"Player"` trigger entries in `OnTriggerEnter2D` and raises `onGateTriggered` (`UnityEvent<GameObject, string>`) |
| `SlowdownTriggerManager.cs` | Filters `"Player"` trigger entries in `OnTriggerEnter2D` and raises `onSlowdownTriggerEntered` (`UnityEvent<string>`) |
| `SlalomGame.cs` | Handles `GateTriggered`, `SlowdownTriggered`, `Piste()` / `OffPiste()` speed & `Handheld.Vibrate()` coroutine, `GatePassed()` / `GateMissed()`, `CheckForCompletion()`, `UpdateProgress()`, and `End()` (`Win()` / `Lose()` + `MedalManager`) |
| `MovementProfileData.cs` | Defines movement, bounds, and rotation (`rotateWithMovement`, `maxRotationAngle`, `rotationSpeed`) profile settings |
| `PlayerController.cs` | Profile-driven pointer movement (`Mathf.Lerp` + clamped X/Y bounds), `InputMode` flag checks (`Supports`), and `OnPointerPressed()` forwarding |
| `GateScript.cs` | Gate side trigger handling and `SetGateColour` hook |
| `MoveGates.cs` | Gate movement and `OnTriggerEnter2D` gate name/colour/score handling |
| `PrefabManager.cs` | Clamped movement update for gate prefabs |
| `SlalomPlayer.cs` | Player visual colour setup (`OnValidate`) |

---

## Programming Concepts

| Concept | Use |
|---|---|
| `ScriptableObject` & `[Range]` | `GateDefinition`, `MovementProfileData`, `GameConfigurationData`, `GameFeedbackData`, `InputProfileData`, `MedalThresholdsData` |
| `[System.Flags]` & Bitwise Shifts | `GateConnection` (`1 << (location - 1)` and `.HasFlag(...)`), `InputMode` (`.HasFlag(...)`) |
| Procedural Generation & Biasing | `GatesPrefabManager.Start()`, `CreateSpecificGateFromPrefab()`, `CreateNewGateFromPrefab()`, `Mathf.Lerp`, `Mathf.Abs`, `Random.value` |
| 2D Triggers & `UnityEvent`s | `OnTriggerEnter2D`, `GateSuccess.onGateTriggered`, `SlowdownTriggerManager.onSlowdownTriggerEntered`, `AddListener` |
| Coroutines & Device Haptics | `VibrateWhileOffPiste()` (`IEnumerator`, `Handheld.Vibrate()`, `WaitForSeconds`), `MicrogameSession.CountdownCoroutine()` |
| Vectors, Quaternions & Clamping | `Vector3`, `Quaternion.Euler`, `Mathf.Clamp`, `Mathf.Lerp`, `Time.deltaTime` |
| Progression & State Lifecycle | `MicrogameBehaviour` (`Begin`, `End`, `Win`, `Lose`, `OnPointerPressed`), `MicrogameSession`, `MedalManager`, `CalculateMedal()` |
| Unit Testing | `InputProfileTests.cs`, `MedalTests.cs`, `MovementProfileTests.cs` |

---

## Design Decisions & Known Limitations

### Procedural Gates, Spawn Biasing & Trigger Events

Course generation was moved into `GatesPrefabManager` driven by `GateDefinition` assets and `[Flags]` `GateConnection` masks so candidate gates are filtered by course position (`location`), biased away from extreme edges (`location >= 12` / `location <= 2` and `Mathf.Lerp(0.6f, 0.95f, Mathf.Abs(location - 7f) / 6f)`), and wired to `SlalomGame` via `GateSuccess` and `SlowdownTriggerManager` events alongside `Piste()` / `OffPiste()` speed and vibration control and `End()` medal/outcome handling.

### Known Limitations to Address

- `SlalomGame.Awake()` assigns `thresholds = gameConfig.medalThresholds` without a null check on `gameConfig`, `Begin(MicrogameSession)` is commented out, `CheckForCompletion()` checks `score > gameConfig.medalThresholds.gold` (strictly greater than `gold`), `ShowFeedback()` is commented out, and `CreateNewGate()` is a stub (`if (!IsRunning) return;`).
- `GatesPrefabManager` does not null-check `game`, `playArea`, `selectedGate`, or `selectedGate.prefab`, and `(GateConnection)(1 << (location - 1))` can shift out of range if `location` falls below `1` or above `13`.
- `PlayerController.HandleMovement()` does not null-check `gameConfigData.movementProfile` or `mainCamera`, and `deceleration`, `useSmoothing`, and rotation fields (`rotateWithMovement`, `maxRotationAngle`, `rotationSpeed`) are not yet applied in `HandleMovement()`.
- `MicrogameSession.Finish(bool won)` calls `playArea3D.SetActive(false)` without a null check on `playArea3D`, `GateScript.SetGateColour()` and `GateSuccess.SetGateColour()` have commented-out bodies, and `MoveGates.Update()` logs every frame when active.

---

## Testing Summary

| Test / Check | Status |
|---|---|
| Initial & 30 procedural gates spawned via `GatesPrefabManager` | IMPLEMENTED / VERIFY SCENE WIRING |
| `[Flags]` `GateConnection` filtering & spawn bias / Y rotation | IMPLEMENTED |
| `GateSuccess` & `SlowdownTriggerManager` `"Player"` triggers & `Piste()`/`OffPiste()` vibration | IMPLEMENTED |
| `SlalomGame.End()` medal evaluation, `MedalManager.AwardMedal()`, and `Win()`/`Lose()` | IMPLEMENTED |
| `PlayerController` profile movement, clamping & `InputMode` checks | IMPLEMENTED / ADD NULL & ROTATION GUARDS |
| EditMode unit tests (`InputProfileTests`, `MedalTests`, `MovementProfileTests`) | ADDED |

---

## AI Assistance

AI was used for:

- Architecture and `ScriptableObject` / `[Flags]` enum design discussions
- Procedural generation, spawn biasing, and `UnityEvent` / coroutine explanations
- Edge-case review and documentation formatting

The gameplay systems presented as LO3 evidence were implemented and tested by the student.


