# Movement and Control

## Slalom

Slalom is a simple game showing movement using 


Slalom, Curling, Ice Skating & Shooting (with Shared Mobile Input, Wind Calibration & Camera Control Across Microgames)

## Overview

The game 

In `featureProfilingOptimisation` and `featureBugFixing` (building on `featureSlalomSprites`, `featureShootingGame`, and `featureIceSkating_SkillSelection`), movement and control span pointer, drag/swipe, two-finger, and touch button input routing in `PlayerController` and `InputButtonController`, stone aiming and impulse launching in `CurlingGame` and `StoneManager`, scope zoom camera tracking and shake in `ZoomCameraManager`, wind indicator movement and scope calibration in `WindManager`, and gate streaming, movement, and piste/off-piste speed control in `SlalomGame`, `GatesPrefabManager`, `PrefabManager`, `MoveGates`, and `GateScript`.

**Primary Technical Area:** Movement and Control

**Key Concepts:**

- Mobile Button, Pointer, Drag & Multi-Touch Routing (`InputButtonController` `OnPointerDown` / `OnPointerUp`, `PlayerController` `HandleDirectionalButtonClick`, `HandleActionButtonClick`, `HandleSelectButtonClick`, `StopMovement`, `HandlePointerMovement`, `HandleClick`, `HandleDrag`, `HandleDragAndRelease`, `HandleTwoFingerTap`, `HandleTwoFingerDrag`, `HandleEditorInput`)
- Curling Aiming, Force Scaling & Stone Launching (`CurlingGame.OnPointerPressed`, `OnDrag`, `OnDragRelease`, `LineRenderer`, `arrowHead`, `StoneManager.Launch`, `FixedUpdate`, `StopStone`, `OnStoneStopped`)
- Wind Indicator Bounds Clamping, Scope Calibration & Camera Control (`WindManager` `displayRenderer.bounds` clamping and `<= 0.005f` calibration check; `ZoomCameraManager` `scopeAnchor`, `zoomFOV`, `LateUpdate`, `Shake`, `ShakeAction`)
- Gate Streaming, Scrolling & Piste/Off-Piste Speed (`SlalomGame` `Piste`, `OffPiste`, `VibrateWhileOffPiste`, `gateMoveSpeed`, `GatesPrefabManager` `HandleGateExitedTop`, `PrefabManager` `OnGateExitedTop` + `Destroy`, `MoveGates`, `GateScript`)

---

## How It Works

In `InputButtonController` and `PlayerController`:
- `InputButtonController` implements `IPointerDownHandler` and `IPointerUpHandler` for `ButtonType` (`Up`, `Down`, `Left`, `Right`, `Action`, `Select`), calling `HandleDirectionalButtonClick`, `HandleActionButtonClick`, `HandleSelectButtonClick`, and `StopMovement()` on `PlayerController`.
- `PlayerController.HandleDirectionalButtonClick(Vector2 direction, GameObject button)` checks `Supports(InputMode.DirectionalButtons)` and branches on `button.tag`: `"TargetDirection"` sets `currentDirection`, while `"Turret"` sets `currentWindDirection` and calls `game?.OnDirectionalInput(direction, button)`.
- `PlayerController.Update()` runs when `session != null && session.isTimerStarted`, calling `HandleEditorInput()` in the editor (`1`–`4` keys), `HandleMovement()` (accelerating `currentSpeed` up to `movement.maxSpeed` and clamping X/Y around `originalPosition` using `MovementProfileData`), and pointer/touch handlers when `Pointer.current != null` (`HandleClick` with tap vs. `swipeThreshold` (`100f`) candidate tracking when `DragRelease` is supported, `HandleDoubleClick`, `HandleDrag`, `HandleDragAndRelease`, `HandleTwoFingerTap`, `HandleTwoFingerDrag`, and `HandlePointerMovement` with `ScreenToWorldPoint`, `Mathf.Lerp`, and clamped X/Y bounds).

In Curling (`CurlingGame` and `StoneManager`):
- `OnPointerPressed()` starts dragging on `stone` when `hasGameStarted && stone != null && !stone.IsMoving && stone.IsAbleToPlay`.
- `OnDrag(Vector2 position)` computes `dragVector = dragStartPosition - dragCurrentPosition` (`dragVector.y = Mathf.Max(0f, dragVector.y)`), colours `aimLine` green (`<= 160f`) or red (`> 160f`), updates two-point world positions on `aimLine` (`launchForce2D = dragVector * 0.05f`), and aligns `arrowHead` with the aim direction.
- `OnDragRelease(Vector2 position)` disables `directionArrow` and launches the stone via `stone.Launch(launchForce2D)` (`rb.AddForce(force, ForceMode.Impulse)`), while `StoneManager.FixedUpdate()` monitors `IsMoving` (`rb.linearVelocity.magnitude > stopThreshold`) and invokes `OnStoneStopped` when stopped.

In `ZoomCameraManager`, `WindManager`, and Slalom:
- `ZoomCameraManager.LateUpdate()` matches `scopeAnchor.position` and `scopeAnchor.rotation`, applies a `0.1f` random wobble while `shakeTimeLeft > 0f`, and sets `cam.fieldOfView = zoomFOV` (`20f`), alongside `Shake(duration, multiplier)` and `ShakeAction(duration)`.
- `WindManager.HandleMovement()` accelerates `currentSpeed` up to `gameConfigData.movementProfile.maxSpeed`, moves `windIndicatorAdjusted.transform.position`, clamps within `displayRenderer.bounds`, and checks calibration (`<= 0.005f` in `CheckForCalibration()`).
- In Slalom, `GatesPrefabManager.Start()` spawns `11` initial slices (`2` `gatesPrefabsSSS` plus `9` procedural gates) and `PrefabManager.Update()` advances each slice upward (`Mathf.Clamp(game.gateMoveSpeed, game.gateMinMoveSpeed, game.gateMaxMoveSpeed) * Time.deltaTime * Vector3.up`) when `session.isTimerStarted` is true, firing `OnGateExitedTop?.Invoke(this)` and calling `Destroy(gameObject)` once `transform.position.y >= playAreaTopBoundary + 0.25` so `GatesPrefabManager.HandleGateExitedTop` spawns a replacement slice and keeps `11` active slices on screen; `MoveGates.Update()` also moves along `Vector3.up` when `session.isTimerStarted` is true, while `SlalomGame` updates `lastGateSpawnLocation` during `IsRunning` and `Piste()` / `OffPiste()` toggle `isOffPiste`, adjust `gateMoveSpeed` (`gateDefaultMoveSpeed` vs. `gateMinMoveSpeed`), and start/stop `VibrateWhileOffPiste()` (`Handheld.Vibrate()` every `0.1f` seconds).

---

## Architecture

```text
InputButtonController (OnPointerDown / OnPointerUp) ──▶ PlayerController
                                                           ├──▶ Directional ("TargetDirection" / "Turret") ──▶ HandleMovement / OnDirectionalInput
                                                           ├──▶ Action / Select ──────────────────────────────▶ OnButtonTap / HandleSelectButtonClick
                                                           └──▶ Pointer / Drag / TwoFinger ───────────────────▶ OnPointerPressed / OnDrag / OnDragRelease / OnTwoFinger*

CurlingGame (OnPointerPressed / OnDrag / OnDragRelease) ──▶ aimLine + arrowHead ──▶ StoneManager.Launch() ──▶ FixedUpdate() ──▶ OnStoneStopped

ZoomCameraManager (scopeAnchor, zoomFOV, LateUpdate, ShakeAction) & WindManager (displayRenderer.bounds + <= 0.005f)
SlalomGame (Piste / OffPiste / VibrateWhileOffPiste) & GatesPrefabManager / PrefabManager / MoveGates (11 active slices + OnGateExitedTop + Vector3.up)
```

---

## Student-Authored Evidence (LO3)

| Script | Purpose |
|---|---|
| `PlayerController.cs` & `InputButtonController.cs` | Route touch buttons, directional/action inputs, pointer movement (`Mathf.Lerp` + clamped bounds), click vs. drag-release candidates, and two-finger inputs |
| `CurlingGame.cs` & `StoneManager.cs` | Handle stone drag aiming (`aimLine`, `arrowHead`), impulse launching (`Launch`), stop detection (`FixedUpdate`), and `OnStoneStopped` events |
| `ZoomCameraManager.cs` & `WindManager.cs` | Drive scope camera tracking/FOV/shake (`LateUpdate`, `ShakeAction`) and bounded wind indicator movement/calibration (`<= 0.005f`) |
| `SlalomGame.cs`, `GatesPrefabManager.cs`, `PrefabManager.cs`, `MoveGates.cs` & `GateScript.cs` | Stream and scroll gates (`11` active slices, `OnGateExitedTop` + `Destroy`, `Vector3.up` while `isTimerStarted`), manage piste/off-piste speeds and `Handheld.Vibrate()` coroutine, handle gate triggers, and update progress/completion |

---

## Programming Concepts

| Concept | Use |
|---|---|
| Input System & UI Events | `IPointerDownHandler`, `IPointerUpHandler`, `Pointer.current`, `Touchscreen.current`, `Keyboard.current`, `OnPointerPressed`, `OnDrag`, `OnDragRelease`, `OnTwoFingerTap`, `OnTwoFingerDrag` |
| Vector Math, Interpolation & Clamping | `Mathf.Lerp`, `Mathf.Clamp`, `Mathf.Max`, `Vector2.Distance`, `ScreenToWorldPoint`, `Vector3.up` |
| Rigidbodies & Forces | `Rigidbody.AddForce(..., ForceMode.Impulse)`, `rb.linearVelocity`, `rb.angularVelocity`, `rb.Sleep()` |
| Coroutines & Lifecycle Hooks | `ShakeAction`, `VibrateWhileOffPiste`, `Handheld.Vibrate()`, `Awake`, `Start`, `Update`, `FixedUpdate`, `LateUpdate` |
| Configuration Profiles | `MovementProfileData` (`maxSpeed`, `acceleration`, `deceleration`, `useSmoothing`, `minX`–`maxY`, rotation fields), `InputProfileData` |

---

## Design Decisions & Known Limitations

### Unified Input Routing & Active Gate Streaming

Routing touch buttons, pointer movement, drag/swipe gestures, and two-finger inputs through `PlayerController` and virtual `MicrogameBehaviour` methods lets microgames like Shooting, Curling, and Ice Skating share one input controller while implementing distinct movement and action responses. In Slalom (`featureProfilingOptimisation`), capping initial generation to `11` slices (`2` `gatesPrefabsSSS` + `9` procedural) and spawning a replacement slice on `OnGateExitedTop` while destroying the exited slice reduced active clones and per-frame `PrefabManager.Update()` calls from `62` to `11` without changing the visible slope lane.

### Known Limitations to Address

- `PlayerController` does not null-check `gameConfigData.movementProfile` or `mainCamera` in movement handlers, leaves `deceleration`, `useSmoothing`, and `MovementProfileData` rotation fields unused in movement code, checks `Touchscreen.current.touches[0]` and `[1]` in `HandleTwoFingerTap()` / `HandleTwoFingerDrag()` without checking `touches.Count >= 2`, leaves `HandleDoubleClick()` and `HandleSelectButtonClick()` as stubs, and retains unused/legacy helpers (`HandleClick1`, `HandleDrag1`, `OnDrag12`).
- `CurlingGame.OnPointerPressed()` reads `Pointer.current` without null-checking `Pointer.current`, and `OnDragRelease()` computes `effectiveMagnitude` without assigning it back to `dragVector`.
- `WindManager.HandleMovement()` accesses `gameConfigData.movementProfile` without a null check, and `MoveWindIndicator1` / `MoveWindIndicator` are unused helpers.
- `ZoomCameraManager.LateUpdate()` sets a `0.1f` wobble offset while `shakeTimeLeft > 0f` alongside `ShakeAction`, and `shakeStrength` is unused.
- `PrefabManager` calls `Destroy(gameObject)` on top exit and `GatesPrefabManager.CreateNewGateFromPrefab()` allocates a `new List<GateDefinition>()` and calls `Instantiate(...)` each time rather than reusing pooled objects or lists; `PrefabManager.Awake()` and `GatesPrefabManager.Awake()` also lack null checks on `playArea`, `session`, and `game`, and `MoveGates.Update()` logs `Debug.Log` every frame when `session.isTimerStarted` is true, `GateScript.SetGateColour()` has a commented-out body, and `SlalomGame.CheckForCompletion()` checks `score > gameConfig.medalThresholds.gold`.

---

## Testing Summary

| Test / Check | Status |
|---|---|
| `InputButtonController` & `PlayerController` directional/action/pointer/drag/two-finger routing | IMPLEMENTED / VERIFY TOUCH & NULL GUARDS |
| `CurlingGame` drag aiming (`aimLine` / `arrowHead`) & `StoneManager` launch/stop flow | IMPLEMENTED / VERIFY RUNTIME EDGE CASES |
| `ZoomCameraManager` tracking/shake & `WindManager` bounds clamping / calibration | IMPLEMENTED |
| Slalom gate streaming (`11` clones, `OnGateExitedTop` + `Destroy`), movement & `Piste()` / `OffPiste()` vibration coroutine | IMPLEMENTED / CLEAN UP DEBUG LOGS |

---

## AI Assistance

AI was used for:

- Discussing mobile input routing, drag/aiming feedback, camera shake, wind calibration, movement bounds, and Slalom gate streaming/profiling
- Reviewing edge cases, null-guard opportunities, and documentation formatting

The gameplay systems presented as LO3 evidence were implemented and tested by the student.