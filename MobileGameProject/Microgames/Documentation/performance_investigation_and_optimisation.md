# Performance Investigation and Optimisation

## Overview

This document records performance profiling notes, optimisation areas, and evidence collection plans for `MobileGameProject` (Unity 6.3, C#), supporting **LO5 – Performance Evaluation and Optimisation**.

Raw profiler captures, screenshots, and frame-time logs are stored under `Evidence/Performance/`.

---

## Key Performance & Allocation Areas in Codebase

### 1. Per-Frame Work (`Update` / `LateUpdate`)
- **Slalom Gate Scrolling & Debug Logging:** `MoveGates.Update()` and `PrefabManager.Update()` advance active gates along `Vector3.up` when `session.isTimerStarted` is true, and `MoveGates.Update()` emits `Debug.Log` calls per frame while active—excessive console logging in Play Mode/builds adds CPU overhead and should be gated or removed.
- **Pointer & Movement Updates:** `PlayerController.Update()` polls `Pointer.current` and runs movement/clamping every frame during active sessions; `ZoomCameraManager.LateUpdate()` synchronizes camera transform with `scopeAnchor` and updates `fieldOfView`.
- **Target Shrinking & Timers:** `TargetTapGame.Update()` updates scale and timers via `Time.deltaTime`, and `MicrogameSession.Update()` updates countdown text when `currentPhase == Phase.Playing`.

### 2. Object Instantiation, Raycasting & UI Updates
- **Prefab Spawning & Cleanup:** `GatesPrefabManager` instantiates initial and procedural gates and wires `UnityEvent` listeners; `ShootingGame.ShotFiredInitiated()` instantiates bullet holes, performs `Physics.Raycast(ray, out hit, 1000f)`, and updates renderer materials/scale on `"Target"` hits.
- **UI & Grid Generation:** `SkillManager.Start()` positions and sizes a `3x3` skill grid (`RectTransform.SetSizeWithCurrentAnchors`), and `MainMenuController.RefreshMedals()` updates medal UI elements.

---

## Profiling & Verification Checklist

1. **Unity Profiler Capture (Play Mode / Target Profile):**
   - Record **CPU Usage**, **Rendering**, and **GC.Alloc** across `MainMenu`, `Slalom`, `Shooting`, and `IceSkating` gameplay loops.
   - Check for per-frame allocations (`GC.Alloc`) inside `Update()`, `LateUpdate()`, and pointer/raycast handlers.
2. **Physics & Raycast Cost:**
   - Measure `Physics.Raycast` and `OnTriggerEnter2D` frequency during active gameplay and verify collision layer/tag filtering.
3. **Logging & Build Hygiene:**
   - Audit `Debug.Log` statements across `ShootingGame`, `WindManager`, `MoveGates`, `SceneNavigator`, and `MicrogameSession` prior to final build/submission.
4. **Archive Evidence:**
   - Save Profiler snapshots (`.raw` / `.data`), screenshots, and summary notes in `Evidence/Performance/`.

---

## AI Assistance

Generative AI was used to help structure this performance investigation template, identify profiling checkpoints, and format documentation. Profiling measurements and runtime verification are conducted by the student in the Unity Editor.
