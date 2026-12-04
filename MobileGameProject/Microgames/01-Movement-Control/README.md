# Movement and Control

## Game Title

Slalom (and Shared Mobile Input, Wind Calibration & Camera Control Across Microgames)

## Overview

In `featureShootingGame`, movement and control span `PlayerController` and `InputButtonController` in the shared framework (`MicrogameCourse.Framework`), `WindManager` and `ZoomCameraManager` in the Shooting microgame, and gate movement / pointer triggers in Slalom (`MoveGates`, `PrefabManager`, `SlalomGame`).

**Primary Technical Area:** Movement and Control

**Key Concepts:**

- Pointer & Touch Button Input Routing (`Pointer.current`, `IPointerDownHandler`, `IPointerUpHandler`, `InputMode` `[System.Flags]`)
- Smooth Interpolation & Bounds Clamping (`Mathf.Lerp`, `Mathf.Clamp`, `Renderer.bounds`, `originalPosition` offsets)
- Directional Acceleration & Stop Events (`HandleDirectionalButtonClick`, `StopMovement`, `OnDirectionalInput`, `OnStopMovement`)
- Wind Calibration & Scope Camera Control (`WindManager`, `IsScopeCalibrated`, `ZoomCameraManager`, `LateUpdate`, `Shake`)
- Gate Scrolling & Trigger Movement (`MoveGates`, `PrefabManager`, `SlalomGame.Update`)

---

## How It Works

`PlayerController` (`MicrogameCourse.Framework`) caches `MicrogameSession`, `Camera.main`, and `originalPosition` in `Awake()`. In `Update()`, once `session != null && session.isTimerStarted`, it runs `HandleMovement()`, then checks `Pointer.current != null` before running `HandleClick()`, `HandleDoubleClick()`, `HandleDrag()`, `HandleDragAndRelease()`, `HandleTwoFingerTap()`, `HandleTwoFingerDrag()`, and `HandlePointerMovement()`:
- `HandlePointerMovement()` checks `Supports(InputMode.PointerMovement)`, converts `Pointer.current.position.ReadValue()` via `mainCamera.ScreenToWorldPoint(...)`, interpolates X and Y with `Mathf.Lerp` using `movement.acceleration * Time.deltaTime`, and clamps within `originalPosition.x/y` + `minX..maxY`.
- `HandleMovement()` accelerates `currentSpeed` up to `movement.maxSpeed` using `movement.acceleration * Time.deltaTime` when `currentDirection != Vector3.zero` (resetting `currentSpeed = 0` when zero), advances position along `currentDirection`, and clamps to `MovementProfileData` X/Y bounds.
- `HandleDirectionalButtonClick(Vector2 direction, GameObject button)` checks `Supports(InputMode.DirectionalButtons)` and branches by `button.tag`: `"TargetDirection"` sets `currentDirection`, while `"Turret"` sets `currentWindDirection` and calls `game?.OnDirectionalInput(direction, button)`.
- `HandleActionButtonClick(GameObject button)` checks `Supports(InputMode.ButtonTap)` and invokes `game?.OnButtonTap(button)`; `StopMovement()` clears `currentDirection` and calls `game?.OnStopMovement()`.

`InputButtonController` implements `IPointerDownHandler` and `IPointerUpHandler` for `ButtonType` (`Up`, `Down`, `Left`, `Right`, `Action`, `Select`), dispatching directional, action, or select calls to `PlayerController` on press and `StopMovement()` on directional release.

In Shooting (`ShootingGame`, `WindManager`, `ZoomCameraManager`):
- `ShootingGame` overrides `OnDirectionalInput` (`"Turret"` -> `MoveWindDirectionTargetAdjustment` -> `windManager.StartMovement(direction)`; `"TargetDirection"` -> `MoveTarget`), `OnStopMovement` (`windManager.StopMovement()`), and `OnButtonTap` (`"Shoot"` -> `ShotFiredInitiated`; `"Action"` -> `ActionButtonInitiated`).
- `WindManager` randomises `windIndicatorActual.localPosition` (`[-0.5f, 0.5f]` on X and Y) in `Start()`, accelerates `windIndicatorAdjusted` along `currentDirection` up to `gameConfigData.movementProfile.maxSpeed` clamped within `displayRenderer.bounds` in `HandleMovement()`, and sets `isScopeCalibrated = true` when `Vector2.Distance` between `windIndicatorAdjusted.localPosition` and `windIndicatorActual.localPosition` is `<= 0.005f`.
- `ZoomCameraManager` matches `scopeAnchor` position and rotation in `LateUpdate()`, sets `cam.fieldOfView = zoomFOV`, and runs `Shake(duration, multiplier)` via `ShakeAction`.

In Slalom, `MoveGates` and `PrefabManager` advance gate transforms along `Vector3.up` while `session.isTimerStarted` is true (`MoveGates` uses `game.gateMoveSpeed`; `PrefabManager` clamps `game.gateMoveSpeed` between `gateMinMoveSpeed` and `gateMaxMoveSpeed`), and `SlalomGame.Update()` advances `lastGateSpawnLocation` along `Vector3.up` while `IsRunning` is true.

---

## Architecture

```text
InputButtonController (IPointerDownHandler / IPointerUpHandler)
    ├──▶ Up/Down/Left/Right ──▶ PlayerController.HandleDirectionalButtonClick ──▶ TargetDirection / Turret -> MicrogameBehaviour.OnDirectionalInput
    ├──▶ Action / Select ────▶ PlayerController.HandleActionButtonClick / HandleSelectButtonClick ──▶ MicrogameBehaviour.OnButtonTap
    └──▶ PointerUp ──────────▶ PlayerController.StopMovement ──▶ currentDirection = zero + MicrogameBehaviour.OnStopMovement

Pointer.current (New Input System)
    └──▶ PlayerController.Update() ──▶ HandlePointerMovement (Mathf.Lerp + Clamp) / HandleClick (OnPointerPressed)

ShootingGame ──▶ WindManager (displayRenderer.bounds clamp + CheckForCalibration <= 0.005f) & ZoomCameraManager (zoomFOV + Shake)
SlalomGame / MoveGates / PrefabManager ──▶ session.isTimerStarted & IsRunning ──▶ Vector3.up / lastGateSpawnLocation movement
```

---

## Student-Authored Evidence (LO3)

| Script | Purpose |
|---|---|
| `PlayerController.cs` | Handles pointer movement (`Mathf.Lerp` + bounds clamping), click input, directional/action/select button routing, and `StopMovement()` |
| `InputButtonController.cs` | Implements `IPointerDownHandler` and `IPointerUpHandler` to route UI button presses and releases to `PlayerController` |
| `InputMode.cs` & `InputProfileData.cs` | Defines `[System.Flags]` input modes (`None` through `PointerMovement = 256`) and profile configuration asset |
| `MovementProfileData.cs` | Configures movement (`maxSpeed`, `acceleration`, `deceleration`, `useSmoothing`), bounds (`minX`–`maxY`), and rotation fields |
| `WindManager.cs` | Moves `windIndicatorAdjusted` within `displayRenderer.bounds` using `MovementProfileData` and evaluates scope calibration distance (`<= 0.005f`) |
| `ZoomCameraManager.cs` | Tracks `scopeAnchor` in `LateUpdate()`, applies `zoomFOV`, and runs `Shake` / `ShakeAction` coroutine |
| `ShootingGame.cs` | Overrides `OnDirectionalInput`, `OnStopMovement`, and `OnButtonTap` to drive wind calibration, target movement, and raycast shooting |
| `MoveGates.cs`, `PrefabManager.cs`, `SlalomGame.cs`, `GateScript.cs` | Handle gate vertical movement during active timers, `lastGateSpawnLocation` updates, and trigger/colour hooks |

---

## Programming Concepts

| Concept | Use |
|---|---|
| Input System & UI Pointer Events | `Pointer.current`, `IPointerDownHandler`, `IPointerUpHandler`, `InputMode` (`[System.Flags]`, `.HasFlag(...)`) |
| Interpolation & Clamping | `Mathf.Lerp`, `Mathf.Clamp`, `Vector2.Distance`, `Renderer.bounds` clamping |
| Directional & Lifecycle Hooks | `HandleDirectionalButtonClick`, `StopMovement`, `MicrogameBehaviour` virtual/override methods (`OnDirectionalInput`, `OnButtonTap`, `OnStopMovement`, `OnDrag`) |
| Camera & Coroutines | `ZoomCameraManager.LateUpdate()`, `cam.fieldOfView`, `IEnumerator ShakeAction(...)`, `StartCoroutine(...)` |
| Time-Stepped Movement | `Time.deltaTime`, `Vector3.up`, `currentSpeed`, `lastGateSpawnLocation` |

---

## Design Decisions & Known Limitations

### Unified Input Routing & Calibration-Linked Aiming

Routing UI button events through `InputButtonController` and `PlayerController` into `MicrogameBehaviour` virtual hooks lets `ShootingGame` control wind calibration (`WindManager`) and firing without coupling UI buttons directly to microgame internals.

### Known Limitations to Address

- `PlayerController.HandlePointerMovement()` and `HandleMovement()` access `gameConfigData.movementProfile` and `mainCamera` without null checks, do not apply `deceleration`, `useSmoothing`, or rotation settings (`rotateWithMovement`, `maxRotationAngle`, `rotationSpeed`), and leave `HandleDoubleClick`, `HandleDrag`, `HandleDragAndRelease`, `HandleTwoFingerTap`, `HandleTwoFingerDrag`, and `HandleSelectButtonClick` as empty stubs.
- `WindManager.HandleMovement()` does not null-check `gameConfigData` or `gameConfigData.movementProfile`, and `MoveWindIndicator1` / `MoveWindIndicator` are unused legacy/helper methods.
- `ZoomCameraManager.LateUpdate()` applies a `0.1f` position offset when `shakeTimeLeft > 0f` alongside `ShakeAction`, while `ShootingGame.Update()` keeps camera shake calls commented out and `ShootingGame.MoveTarget()` is a debug placeholder.
- `MoveGates.Update()` logs `Debug.Log` every frame when `session.isTimerStarted` is true, and `MoveGates` / `GateScript` `OnTriggerEnter2D` lack `"Player"` / collider filtering.

---

## Testing Summary

| Test / Check | Status |
|---|---|
| `InputButtonController` directional & action press/release routing to `PlayerController` | IMPLEMENTED |
| `WindManager` bounds movement & `<= 0.005f` calibration check | IMPLEMENTED |
| `ZoomCameraManager` scope tracking, `zoomFOV` & `Shake` coroutine | IMPLEMENTED / VERIFY SHAKE OVERLAP |
| `PlayerController` pointer lerp/clamp & `MovementProfileData` guards | IMPLEMENTED / ADD NULL & SMOOTHING GUARDS |
| EditMode unit tests (`InputProfileTests`, `MedalTests`, `MovementProfileTests`) | ADDED |

---

## AI Assistance

AI was used for:

- Discussing mobile button/pointer input routing, wind calibration logic, and camera control design
- Reviewing edge cases, null-guard opportunities, and documentation formatting

The gameplay systems presented as LO3 evidence were implemented and tested by the student.