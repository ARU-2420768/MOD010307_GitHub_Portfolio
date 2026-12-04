# Physics and Interaction

## Game Title

Curling, Slalom & Shooting (with Physics Simulation, Raycasting, Collision Triggers & Bounds Clamping Across Microgames)

## Overview

In `featureBugFixing` (building on `featureSlalomSprites`, `featureShootingGame`, and `featureIceSkating_SkillSelection`), physics and interaction span 3D physics trajectory simulation and stone collision/boundary handling in `CurlingGame`, `StoneManager`, `CalculateScore`, and `BoundaryManager`; 3D raycasting and calibration offsets in `ShootingGame` and `WindManager`; and 2D trigger events and piste/off-piste handling in `GateSuccess`, `SlowdownTriggerManager`, `GateScript`, `MoveGates`, `PrefabManager`, and `SlalomGame`.

**Primary Technical Area:** Physics and Interaction

**Key Concepts:**

- Controlled Physics Simulation & Trajectory Prediction (`CurlingGame.PredictEndPosition` using `Physics.simulationMode = SimulationMode.Script`, `Physics.SyncTransforms`, `Physics.Simulate`, `stone.rb.isKinematic`)
- 3D Physics, House Proximity & Boundary Triggers (`StoneManager` `Rigidbody` impulse/stop detection, `CalculateScore` `SortStones` / `IsStoneInHouse` / `Calculate`, `BoundaryManager` `OnTriggerEnter` velocity zeroing & `FlashThenDisable` coroutine)
- Raycasting & Scope Calibration Offset (`ShootingGame.ShotFiredInitiated` `Physics.Raycast(ray, out hit, 1000f)`, `WindManager` `displayRenderer.bounds` clamping & `<= 0.005f` calibration threshold)
- 2D Trigger Events & Piste/Off-Piste State (`GateSuccess`, `SlowdownTriggerManager`, `UnityEvent`, `SlalomGame` `Piste()` / `OffPiste()` / `VibrateWhileOffPiste()`, `MoveGates`, `PrefabManager`)

---

## How It Works

In Curling (`CurlingGame`, `StoneManager`, `CalculateScore`, `BoundaryManager`):
- `StoneManager.Launch(Vector2 force)` applies an impulse via `rb.AddForce(force, ForceMode.Impulse)`, and `FixedUpdate()` tracks movement (`IsMoving => rb.linearVelocity.magnitude > stopThreshold`, where `stopThreshold` defaults to `1f`) until the stone comes to rest and triggers `OnStoneStopped?.Invoke()` via `StopStone()`.
- `CurlingGame.PredictEndPosition(Vector3 impulse)` switches `Physics.simulationMode` to `SimulationMode.Script`, makes `stone.rb` kinematic, positions `ghostStone` at `stoneStartPosition`, calls `Physics.SyncTransforms()`, applies `impulse`, steps with `Physics.Simulate(Time.fixedDeltaTime)` until `predictionMaxTime` (`20f`), `predictionMaxSteps` (`2000`), or velocity drops below `stopThreshold = 0.3f`, and restores `Physics.simulationMode` and `rb.isKinematic` state.
- `CalculateScore.Calculate(List<StoneManager> allStones)` sorts stones by squared distance (`sqrMagnitude`) from `centrePosition`, checks `IsStoneInHouse(sortedStones[0])` using `outerCircle.bounds.extents.x` plus the stone collider's `bounds.extents.x` against 2D X/Y distance, and counts consecutive stones in the house matching `WinningTeam(sortedStones[0])`.
- `BoundaryManager.OnTriggerEnter(Collider collision)` checks `collision.CompareTag("Stone")`, zeroes `rb.linearVelocity` and `rb.angularVelocity`, and runs `FlashThenDisable` (`Renderer.enabled` toggled twice over `0.15f` intervals) before disabling the stone `GameObject`.

In Shooting and Slalom:
- `ShootingGame.ShotFiredInitiated` calculates any uncalibrated wind indicator offset (`!windManager.IsScopeCalibrated`), builds a `Ray` from `TargetZoomCamera`, runs `Physics.Raycast(ray, out hit, 1000f)` for `"Target"` colliders, scales the hit transform by `1.1f`, assigns `greenMaterial`, and updates `TargetState` (`Open` -> `Closed`) and `score`.
- `WindManager.HandleMovement()` clamps `windIndicatorAdjusted.transform.position` within `displayRenderer.bounds` (`min.x..max.x`, `min.y..max.y`) and sets `isScopeCalibrated = true` in `CheckForCalibration()` when `Vector2.Distance` between adjusted and actual indicators is `<= 0.005f`.
- In Slalom, `GateSuccess` and `SlowdownTriggerManager` check `collision.tag != "Player"` in `OnTriggerEnter2D` and invoke `onGateTriggered` or `onSlowdownTriggerEntered` wired by `GatesPrefabManager`, while `MoveGates` and `PrefabManager` move along `Vector3.up` when `session.isTimerStarted` is true, and `SlalomGame.Piste()` / `OffPiste()` adjust `gateMoveSpeed` and start/stop `VibrateWhileOffPiste()`.

---

## Architecture

```text
CurlingGame (PredictEndPosition via Physics.Simulate / Launch via Impulse)
    ├──▶ StoneManager (FixedUpdate stop check ──▶ event Action OnStoneStopped)
    ├──▶ CalculateScore (SortStones by sqrMagnitude ──▶ IsStoneInHouse ──▶ consecutive team score)
    └──▶ BoundaryManager (OnTriggerEnter "Stone" ──▶ zero velocity ──▶ FlashThenDisable ──▶ SetActive(false))

ShootingGame (Physics.Raycast 1000f + calibration offset) & WindManager (displayRenderer.bounds + <= 0.005f)
GateSuccess / SlowdownTriggerManager (OnTriggerEnter2D ──▶ UnityEvent ──▶ SlalomGame Piste/OffPiste + MoveGates/PrefabManager)
```

---

## Student-Authored Evidence (LO3)

| Script | Purpose |
|---|---|
| `CurlingGame.cs` & `StoneManager.cs` | Stone drag aiming, impulse launching (`Launch`), stop detection (`FixedUpdate`), `OnStoneStopped` events, and `Physics.Simulate` trajectory prediction (`PredictEndPosition`) |
| `CalculateScore.cs` & `BoundaryManager.cs` | Stone distance sorting, 2D house radius + collider extent checks, consecutive team scoring, and boundary velocity reset / flash-and-disable coroutine |
| `ShootingGame.cs` & `WindManager.cs` | Raycast target hit detection (`1000f`), uncalibrated wind offset, target scaling/material swap, `displayRenderer.bounds` indicator clamping, and `<= 0.005f` calibration check |
| `GateSuccess.cs`, `SlowdownTriggerManager.cs`, `GateScript.cs`, `MoveGates.cs`, `PrefabManager.cs` & `SlalomGame.cs` | 2D trigger event emission, `UnityEvent` listener wiring in `GatesPrefabManager`, `Vector3.up` movement during active timers, piste/off-piste speed & `Handheld.Vibrate()` coroutine, and `gatePassEffect` spawning |

---

## Programming Concepts

| Concept | Use |
|---|---|
| Physics Simulation & Rigidbodies | `Physics.simulationMode`, `Physics.Simulate`, `Physics.SyncTransforms`, `Rigidbody.AddForce`, `isKinematic`, `linearVelocity`, `angularVelocity` |
| Triggers, Colliders & Raycasts | `OnTriggerEnter2D`, `OnTriggerEnter`, `Collider.CompareTag`, `Bounds.extents`, `Physics.Raycast`, `RaycastHit` |
| Spatial & Distance Calculations | `Vector2.Distance`, `sqrMagnitude`, `Mathf.Clamp`, `Vector3.up` |
| Events & Coroutines | `event Action OnStoneStopped`, `UnityEvent<GameObject, string>`, `UnityEvent<string>`, `FlashThenDisable`, `VibrateWhileOffPiste` |

---

## Design Decisions & Known Limitations

### Manual Physics Stepping for Trajectory Prediction

Using `Physics.simulationMode = SimulationMode.Script` and stepping `ghostStone` with `Physics.Simulate(Time.fixedDeltaTime)` in `CurlingGame.PredictEndPosition` allows simulating physics steps on a separate ghost stone while preserving `Physics.simulationMode` and `stone.rb.isKinematic` state.

### Known Limitations to Address

- `CurlingGame.StartSimulation()` passes `Vector3 vectorForce = new Vector3(0f, 4f, 0f)` into `PredictEndPosition` while leaving `stone.Launch` / `ghostStone.Launch` commented out, `CalculateScore()` / `CurlingGame` index `sortedStones[0]` without checking `sortedStones.Count > 0`, and `BoundaryManager.OnTriggerEnter()` does not null-check `Rigidbody` or `Renderer` components in all paths.
- `ShootingGame.ShotFiredInitiated()` reads `CrossHair.transform.position` and `playArea3D.transform` without null checks, and `HitIndicatorPlate` is serialized without being used.
- `GateSuccess.OnTriggerEnter2D()` and `SlowdownTriggerManager.OnTriggerEnter2D()` check `collision.tag != "Player"` rather than `collision.CompareTag("Player")`, `GateScript.SetGateColour()` has a commented-out body, and `MoveGates.Update()` logs `Debug.Log` every frame when `session.isTimerStarted` is true.

---

## Testing Summary

| Test / Check | Status |
|---|---|
| `StoneManager` impulse launch, stop detection & `OnStoneStopped` turn/end flow | IMPLEMENTED / VERIFY EDGE CASES |
| `CalculateScore` sorting, house radius + collider extent check & `BoundaryManager` flash/disable | IMPLEMENTED / VERIFY EMPTY-LIST & NULL GUARDS |
| `ShootingGame` raycast hit detection & `WindManager` bounds clamping / calibration | IMPLEMENTED |
| Slalom 2D trigger events (`GateSuccess`, `SlowdownTriggerManager`), movement & `Piste()` / `OffPiste()` | IMPLEMENTED / CLEAN UP DEBUG LOGS |

---

## AI Assistance

AI was used for:

- Discussing physics simulation control, raycasting, trigger event wiring, and spatial scoring logic
- Reviewing edge cases, null-guard opportunities, and documentation formatting

The gameplay systems presented as LO3 evidence were implemented and tested by the student.
```