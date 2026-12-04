# Physics and Interaction

## Game Title

Shooting (and Physics / Raycast Hit Detection, Bounds Clamping & Trigger Interactions Across Microgames)

## Overview

In `featureShootingGame`, physics and interaction centre on 3D raycast shooting and calibration-based shot offset in `ShootingGame.ShotFiredInitiated` (`Physics.Raycast(ray, out hit, 1000f)` and `"Target"` collider tag checking), renderer-bounds clamping and calibration checks in `WindManager`, pointer and movement bounds clamping in `PlayerController` (`MovementProfileData`), and 2D trigger / collision callbacks in Slalom (`GateSuccess`, `SlowdownTriggerManager`, `GateScript`, `MoveGates`).

**Primary Technical Area:** Physics and Interaction

**Key Concepts:**

- 3D Raycasting & Target Hit Response (`Physics.Raycast(ray, out hit, 1000f)`, `hit.collider.CompareTag("Target")`, `localScale` scaling, `greenMaterial` assignment, `bulletHole` instantiation)
- Calibration Offset & Bounds Clamping (`!windManager.IsScopeCalibrated` offset calculation, `displayRenderer.bounds` min/max clamping, `Mathf.Clamp` around `originalPosition`)
- 2D Trigger Detection & Event Routing (`OnTriggerEnter2D(Collider2D collision)`, `"Player"` tag filtering, `UnityEvent` invocation)
- Speed & Vibration State Hooks (`Piste()`, `OffPiste()`, `VibrateWhileOffPiste()`, `Handheld.Vibrate()`)

---

## How It Works

In `ShootingGame.ShotFiredInitiated(GameObject button)`:
- Instantiates `bulletHole` under `playArea3D.transform` at `CrossHair.transform.position` (preserving `shot.transform.position.z`).
- When `!windManager.IsScopeCalibrated`, computes `offset = (Vector2)windManager.WindIndicatorActual.transform.localPosition - (Vector2)windManager.WindIndicatorAdjusted.transform.localPosition` and shifts both `shot.transform.position` and `rayDirection` (`TargetZoomCamera.transform.forward + TargetZoomCamera.transform.right * offset.x + TargetZoomCamera.transform.up * offset.y`).
- Casts `new Ray(TargetZoomCamera.transform.position, rayDirection.normalized)` via `Physics.Raycast(ray, out hit, 1000f)`; if `hit.collider.CompareTag("Target")`, scales `hit.collider.transform.localScale` by `1.1f`, sets `hit.collider.GetComponent<Renderer>().material = greenMaterial`, and increments `score`.
- Increments `shotsFired` and calls `ShotFired()` to update UI feedback/progress and run `CheckForCompletion()`.

In `WindManager.HandleMovement()`:
- Accelerates `currentSpeed` up to `gameConfigData.movementProfile.maxSpeed` using `movement.acceleration * Time.deltaTime` when `currentDirection != Vector3.zero`.
- Advances `windIndicatorAdjusted.transform.position` along `currentDirection * currentSpeed * Time.deltaTime` and clamps `x` and `y` within `displayRenderer.bounds.min` and `displayRenderer.bounds.max`.
- Calls `CheckForCalibration()`, setting `isScopeCalibrated = true` when `Vector2.Distance(windIndicatorAdjusted.transform.localPosition, windIndicatorActual.transform.localPosition) <= 0.005f`.

In `PlayerController`, `HandlePointerMovement()` and `HandleMovement()` clamp X and Y positions using `Mathf.Clamp` against `originalPosition.x/y` plus `MovementProfileData` (`minX`, `maxX`, `minY`, `maxY`). In Slalom, `GateSuccess` and `SlowdownTriggerManager` check `collision.tag != "Player"` in `OnTriggerEnter2D` before invoking their `UnityEvent`s (`onGateTriggered`, `onSlowdownTriggerEntered`), while `GateScript` and `MoveGates` handle 2D trigger events and gate colour/speed/score updates.

---

## Architecture

```text
ShootingGame.ShotFiredInitiated
    ├──▶ windManager.IsScopeCalibrated? ──▶ [false] offset from WindIndicatorActual vs WindIndicatorAdjusted
    ├──▶ Instantiate(bulletHole, playArea3D.transform)
    └──▶ Physics.Raycast(ray, out hit, 1000f) ──▶ CompareTag("Target") -> scale * 1.1f + greenMaterial + score++

WindManager.HandleMovement
    └──▶ displayRenderer.bounds (min/max X, Y clamp) ──▶ CheckForCalibration() (distance <= 0.005f)

PlayerController + Slalom 2D Triggers
    ├──▶ PlayerController: Mathf.Clamp around originalPosition using MovementProfileData (minX..maxY)
    └──▶ GateSuccess / SlowdownTriggerManager / GateScript / MoveGates: OnTriggerEnter2D & UnityEvents
```

---

## Student-Authored Evidence (LO3)

| Script | Purpose |
|---|---|
| `ShootingGame.cs` | Computes uncalibrated shot offset, casts `Physics.Raycast` up to `1000f`, scales hit `"Target"` colliders (`1.1f`), swaps to `greenMaterial`, and increments `score` |
| `WindManager.cs` | Clamps `windIndicatorAdjusted` movement within `displayRenderer.bounds` and checks scope calibration distance (`<= 0.005f`) |
| `PlayerController.cs` & `MovementProfileData.cs` | Clamps pointer and directional movement within `MovementProfileData` bounds (`minX`–`maxY`) around `originalPosition` |
| `GateSuccess.cs` & `SlowdownTriggerManager.cs` | Filter `"Player"` collisions in `OnTriggerEnter2D` and invoke `onGateTriggered` (`UnityEvent<GameObject, string>`) and `onSlowdownTriggerEntered` (`UnityEvent<string>`) |
| `SlalomGame.cs`, `GateScript.cs` & `MoveGates.cs` | Route gate/slowdown triggers, manage piste/off-piste speed and `Handheld.Vibrate()` coroutine, spawn `gatePassEffect`, and update gate colours/scores |

---

## Programming Concepts

| Concept | Use |
|---|---|
| 3D Raycasting & Colliders | `Physics.Raycast(ray, out hit, 1000f)`, `Ray`, `RaycastHit`, `hit.collider.CompareTag("Target")` |
| Bounds & Clamping Math | `Renderer.bounds` (`min.x`, `max.x`, `min.y`, `max.y`), `Mathf.Clamp`, `Vector2.Distance` |
| 2D Physics Triggers & Events | `OnTriggerEnter2D(Collider2D collision)`, `UnityEvent<GameObject, string>`, `UnityEvent<string>`, `?.Invoke(...)` |
| Instantiation & Material Updates | `Instantiate(bulletHole, ...)`, `Instantiate(gatePassEffect, ...)`, `Renderer.material = greenMaterial`, `localScale * 1.1f` |
| Coroutines & Haptics | `VibrateWhileOffPiste()`, `Handheld.Vibrate()`, `ShakeAction(...)` |

---

## Design Decisions & Known Limitations

### Calibration-Influenced Raycasting & Bounds Safety

Applying the positional delta between `windIndicatorActual` and `windIndicatorAdjusted` as an offset when `!windManager.IsScopeCalibrated` ties wind calibration directly to 3D ray direction and bullet hole placement, while clamping to `displayRenderer.bounds` and `MovementProfileData` keeps indicators and actors inside intended limits.

### Known Limitations to Address

- `ShootingGame.ShotFiredInitiated` does not null-check `bulletHole`, `playArea3D`, `CrossHair`, `TargetZoomCamera`, `windManager`, or `hit.collider.GetComponent<Renderer>()`, and `HitIndicatorPlate` is unused in code.
- `WindManager.HandleMovement()` does not null-check `gameConfigData`, `gameConfigData.movementProfile`, `displayRenderer`, `windIndicatorAdjusted`, or `windIndicatorActual`.
- `PlayerController.HandlePointerMovement()` and `HandleMovement()` do not null-check `gameConfigData.movementProfile` or `mainCamera`.
- `GateSuccess` and `SlowdownTriggerManager` check `collision.tag != "Player"` rather than `CompareTag("Player")`, `GateScript` and `MoveGates` `OnTriggerEnter2D` do not filter for `"Player"`, `GateScript.SetGateColour()` and `GateSuccess.SetGateColour()` have commented-out bodies, and `MoveGates.Update()` logs `Debug.Log` every frame when `session.isTimerStarted` is true.

---

## Testing Summary

| Test / Check | Status |
|---|---|
| `ShootingGame.ShotFiredInitiated` calibration offset, `Physics.Raycast` & `"Target"` hit response | IMPLEMENTED |
| `WindManager` `displayRenderer.bounds` clamping & `<= 0.005f` calibration check | IMPLEMENTED |
| `PlayerController` `Mathf.Clamp` movement bounds & `MovementProfileTests` | IMPLEMENTED / ADD NULL GUARDS |
| Slalom 2D triggers (`GateSuccess`, `SlowdownTriggerManager`, `GateScript`, `MoveGates`) | IMPLEMENTED / VERIFY TAG & NULL GUARDS |

---

## AI Assistance

AI was used for:

- Discussing raycast accuracy offsets, bounds clamping, and physics/trigger structure
- Reviewing edge cases, null-guard opportunities, and documentation formatting

The gameplay systems presented as LO3 evidence were implemented and tested by the student.