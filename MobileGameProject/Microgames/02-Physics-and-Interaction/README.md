# Physics and Interaction

## Game Title

Slalom (and Physics/Interaction Triggers & Movement Across Microgames)

## Overview

In `featureSlalomSprites`, physics and interaction in the Slalom microgame centre on 2D trigger events (`GateSuccess`, `SlowdownTriggerManager`, `GateScript`, `MoveGates`), `UnityEvent` callbacks wired into `SlalomGame` (`GateTriggered`, `SlowdownTriggered`, `Piste()`, `OffPiste()`, `GatePassed()`, `GateMissed()`), coroutine-driven haptic feedback (`VibrateWhileOffPiste()` via `Handheld.Vibrate()`), particle instantiation on gate pass (`gatePassEffect`), and pointer/movement profile handling (`PlayerController`, `MovementProfileData`, `InputProfileData`).

**Primary Technical Area:** Physics and Interaction

**Key Concepts:**

- 2D Trigger Detection (`OnTriggerEnter2D(Collider2D collision)` and `"Player"` tag filtering)
- Event-Driven Trigger Routing (`UnityEvent<GameObject, string>`, `UnityEvent<string>`, `AddListener`, `Invoke`)
- Piste vs. Off-Piste Speed & Haptic Coroutines (`Piste()`, `OffPiste()`, `VibrateWhileOffPiste()`, `Handheld.Vibrate()`, `WaitForSeconds`)
- Visual & Particle Feedback (`gatePassEffect` instantiation and timed destruction, sprite colour updates)
- Input & Movement Bounds (`PlayerController`, `MovementProfileData`, `InputMode`, `Mathf.Lerp`, `Mathf.Clamp`)

---

## How It Works

`GateSuccess` and `SlowdownTriggerManager` attach to trigger colliders and implement `OnTriggerEnter2D(Collider2D collision)`. Both check `if (collision.tag != "Player") return;` before invoking their respective `UnityEvent` (`onGateTriggered?.Invoke(this.gameObject, this.tag)` and `onSlowdownTriggerEntered?.Invoke(this.tag)`).

`GatesPrefabManager` subscribes listeners during `CreateNewGateFromPrefab()` when instantiating procedural gates under `playArea`, attaching `game.GateTriggered` to `GateSuccess.onGateTriggered` and `game.SlowdownTriggered` to `SlowdownTriggerManager.onSlowdownTriggerEntered` across child components.

In `SlalomGame`:
- `GateTriggered(GameObject gate, string gateState)` dispatches `"GateSuccess"` to `GatePassed(gate)` and `"GateFailure"` to `GateMissed()`.
- `GatePassed(GameObject gate)` increments `gatesCleared` and `score`, instantiates `gatePassEffect` at `gate.transform.position` and destroys it after `effect.main.duration + effect.main.startLifetime.constantMax`, updates progress, and calls `CheckForCompletion()`.
- `SlowdownTriggered(string areaState)` dispatches `"Piste"` to `Piste()` and `"OffPiste"` to `OffPiste()`.
- `Piste()` sets `isOffPiste = false`, restores `gateMoveSpeed = gateDefaultMoveSpeed`, and stops `vibrationCoroutine` if active.
- `OffPiste()` guards against re-entry with `if (isOffPiste) return;`, sets `isOffPiste = true` and `gateMoveSpeed = gateMinMoveSpeed`, and starts `VibrateWhileOffPiste()`, which loops while `isOffPiste` is true and calls `Handheld.Vibrate()` every `0.1f` seconds.

Legacy/supporting gate scripts (`GateScript`, `MoveGates`, `PrefabManager`, `SlalomPlayer`) also handle 2D trigger callbacks, gate movement (`Vector3.up` with `gateMoveSpeed` or clamped `gateMoveSpeed`), sprite colour tinting, and editor validation (`OnValidate`). `PlayerController` reads `Pointer.current` when `session != null && session.isTimerStarted`, interpolates X and Y via `Mathf.Lerp` toward `mainCamera.ScreenToWorldPoint(...)`, clamps around `originalPosition` using `MovementProfileData` (`minX`, `maxX`, `minY`, `maxY`), checks `InputMode` flags via `Supports(...)`, and forwards `game?.OnPointerPressed()` on click.

---

## Architecture

```text
2D Physics Colliders ("Player" tag)
    ├──▶ GateSuccess.OnTriggerEnter2D ──────────────▶ onGateTriggered ────────▶ SlalomGame.GateTriggered
    │                                                                               ├──▶ GatePassed (score, gatesCleared, gatePassEffect)
    │                                                                               └──▶ GateMissed (UpdateProgress, CheckForCompletion)
    ├──▶ SlowdownTriggerManager.OnTriggerEnter2D ──▶ onSlowdownTriggerEntered ─▶ SlalomGame.SlowdownTriggered
    │                                                                               ├──▶ Piste (gateMoveSpeed = gateDefaultMoveSpeed, stop vibrate)
    │                                                                               └──▶ OffPiste (gateMoveSpeed = gateMinMoveSpeed, VibrateWhileOffPiste)
    └──▶ GateScript / MoveGates ──────────────────▶ Trigger / Gate Colour / Speed / Score hooks

PlayerController + MovementProfileData + InputProfileData
    └──▶ ScreenToWorldPoint -> Mathf.Lerp -> Mathf.Clamp (originalPosition + min/max) -> Supports(InputMode) -> game?.OnPointerPressed()


## Student-Authored Evidence (LO3)

| Script | Purpose |
|---|---|
| `GateSuccess.cs` | Filters `"Player"` collisions in `OnTriggerEnter2D` and invokes `onGateTriggered` (`UnityEvent<GameObject, string>`) |
| `SlowdownTriggerManager.cs` | Filters `"Player"` collisions in `OnTriggerEnter2D` and invokes `onSlowdownTriggerEntered` (`UnityEvent<string>`) |
| `SlalomGame.cs` | Routes `GateTriggered` and `SlowdownTriggered`, manages `Piste()` / `OffPiste()` speed and `Handheld.Vibrate()` coroutine, spawns `gatePassEffect`, and updates score/progress/completion |
| `GatesPrefabManager.cs` | Registers `GateSuccess.onGateTriggered` and `SlowdownTriggerManager.onSlowdownTriggerEntered` listeners on spawned gate children |
| `GateScript.cs` | Handles `OnTriggerEnter2D` by `GateSide` (`Left`, `Right`, `Centre`) and provides `SetGateColour` |
| `MoveGates.cs` | Moves gates along `Vector3.up` during active session timer and handles `OnTriggerEnter2D` gate name cases |
| `PrefabManager.cs` | Moves gate prefabs along `Vector3.up` using clamped `gateMoveSpeed` |
| `SlalomPlayer.cs` | Updates `left` and `right` `Image` colours in `OnValidate` |
| `PlayerController.cs` | Interpolates and clamps pointer world position within `MovementProfileData` bounds and checks `InputMode` flags |
| `MovementProfileData.cs` | Stores movement (`maxSpeed`, `acceleration`, `deceleration`, `useSmoothing`), bounds (`minX`–`maxY`), and rotation (`rotateWithMovement`, `maxRotationAngle`, `rotationSpeed`) fields |

---

## Programming Concepts

| Concept | Use |
|---|---|
| 2D Physics Triggers | `OnTriggerEnter2D(Collider2D collision)` with tag filtering (`collision.tag != "Player"`) |
| `UnityEvent` & Listeners | `UnityEvent<GameObject, string>`, `UnityEvent<string>`, `AddListener`, null-conditional `?.Invoke(...)` |
| Coroutines & Haptics | `IEnumerator VibrateWhileOffPiste()`, `StartCoroutine(...)`, `StopCoroutine(...)`, `WaitForSeconds(0.1f)`, `Handheld.Vibrate()` |
| Instantiation & Cleanup | `Instantiate(gatePassEffect, ...)` and `Destroy(..., effect.main.duration + effect.main.startLifetime.constantMax)` |
| Math & Bounds Clamping | `Mathf.Lerp`, `Mathf.Clamp`, `Mathf.Abs`, `Vector3`, `Quaternion.Euler` |
| `[System.Flags]` & Enums | `InputMode.HasFlag(...)`, `GateConnection.HasFlag(...)`, `GateSide` |

---

## Design Decisions & Known Limitations

### Event-Driven Triggers & Off-Piste Haptics

Using `UnityEvent`s on `GateSuccess` and `SlowdownTriggerManager` decouples trigger colliders from direct `SlalomGame` method calls, while `SlalomGame` centralises speed adjustments (`gateDefaultMoveSpeed` vs. `gateMinMoveSpeed`) and the `Handheld.Vibrate()` coroutine.

### Known Limitations to Address

- `GateSuccess` and `SlowdownTriggerManager` rely on `collision.tag == "Player"` rather than `CompareTag("Player")` or collider/layer filtering, and `GateScript` / `MoveGates` `OnTriggerEnter2D` do not filter for `"Player"` or a specific collider.
- `GateSuccess.SetGateColour()` and `GateScript.SetGateColour()` have commented-out bodies (`spriteRenderer` is also unassigned in `GateSuccess`).
- `MoveGates` switches on `gameObject.name` (expecting `"(Clone)"` suffixes such as `"SGate_Fast(Clone)"`) and directly increments `game.score` and calls `game.UpdateProgress()` without calling `GatePassed()` or `CheckForCompletion()`.
- `MoveGates.Update()` logs `Debug.Log($"MoveGates speed = {game.gateMoveSpeed}")` every frame when `session.isTimerStarted` is true, and `PlayerController.HandleMovement()` does not null-check `gameConfigData.movementProfile` or `mainCamera`, nor apply `deceleration`, `useSmoothing`, or rotation settings.

---

## Testing Summary

| Test / Check | Status |
|---|---|
| `GateSuccess` & `SlowdownTriggerManager` `"Player"` tag filtering & event invocation | IMPLEMENTED |
| `GatesPrefabManager` `UnityEvent` listener wiring on spawned gates | IMPLEMENTED |
| `Piste()` speed reset & `OffPiste()` speed drop + `Handheld.Vibrate()` coroutine | IMPLEMENTED |
| `gatePassEffect` instantiation and timed destruction in `GatePassed()` | IMPLEMENTED |
| `PlayerController` `Mathf.Lerp` + `Mathf.Clamp` bounds & `InputMode` flag checks | IMPLEMENTED / ADD NULL & ROTATION GUARDS |
| EditMode unit tests (`InputProfileTests`, `MedalTests`, `MovementProfileTests`) | ADDED |

---

## AI Assistance

AI was used for:

- Reviewing `UnityEvent` trigger routing, coroutine structure, and movement/bounds design
- Identifying edge cases, null-guard opportunities, and documentation formatting

The gameplay systems presented as LO3 evidence were implemented and tested by the student.


