# Performance Investigation and Optimisation

## Overview

This document records performance instrumentation, profiling scripts, optimisation opportunities, and current runtime considerations across `MobileGameProject` (Unity 6.3, C#) following the `featureBugFixing` updates alongside the Ice Skating routine/judging and Curling additions.

---

## Profiling & Pooling Scripts Present in the Codebase

- `PerfReadout.cs` (`Assets/Practice/Week10/Scripts/`): Uses `ProfilerRecorder` (`ProfilerCategory.Internal` `"Main Thread"` and `"PlayerLoop"`, `ProfilerCategory.Scripts` `"BehaviourUpdate"`, `ProfilerCategory.Memory` `"GC Allocated In Frame"`, `ProfilerCategory.Render` `"Draw Calls Count"` and `"SetPass Calls Count"`) averaged over 60 frames and refreshes a UI `Text` readout on `Time.unscaledTime` intervals (`refreshSeconds = 0.5f`).
- `ProfilerStats.cs` (`Assets/Practice/Week10/Scripts/`): Uses `ProfilerRecorder` for `"System Used Memory"`, `"GC Reserved Memory"`, and `"Main Thread"` (capacity `15`), formats memory in MB and frame time in ms via `StringBuilder`, and displays a `GUI.TextArea` in `OnGUI()`.
- `ShoalSpawner.cs`, `ShoalFish.cs`, and `ShoalBubble.cs` (`Assets/Practice/Week10/Scripts/`): Demonstrate `UnityEngine.Pool.ObjectPool<T>` for fish and bubbles, `ProfilerMarker` scopes (`"ShoalFish.AvoidNeighbours"` and `"ShoalFish.Swim"`), squared distance checks (`sqrMagnitude`), and staggered neighbour check intervals (`checkEvery = 0.25f`).

---

## Performance & Allocation Notes in Active Systems

- **Physics Simulation & Prediction (`CurlingGame.cs` & `StoneManager.cs`):** `PredictEndPosition()` steps `Physics.Simulate(Time.fixedDeltaTime)` in a loop up to `predictionMaxTime = 20f` and `predictionMaxSteps = 2000` until `ghostStone.rb.linearVelocity.magnitude <= 0.3f`, while `StoneManager.FixedUpdate()` checks `IsMoving` (`rb.linearVelocity.magnitude > stopThreshold`) each fixed step for active launched stones.
- **LINQ & Collection Operations (`RoutineManager.cs` & `CalculateScore.cs`):** `AddSkill()` calls `selectedSkills.Count(s => s == skill) >= 2` (LINQ over `List<SkatingSkill>`), and `CalculateScore.SortStones()` calls `List<T>.Sort(...)` using `sqrMagnitude` rather than `Vector3.Distance`.
- **Object Instantiation & Destruction (`RoutineManager.cs`, `CurlingGame.cs`, `SlalomGame.cs`, `GatesPrefabManager.cs`):** Routine actions, skill choices, stones, and gate pass particle effects use `Instantiate()` and `Destroy()` (including `ClearExistingTargets()` destroying child objects in `skillMovesPlayArea` on each action transition).
- **Per-Frame & Coroutine Work (`PlayerController.cs`, `WindManager.cs`, `ZoomCameraManager.cs`, `MoveGates.cs`, `MicrogameSession.cs`):** Active gameplay updates run `Update()` / `FixedUpdate()` / `LateUpdate()` checks and coroutines (`CountdownCoroutine`, `BeginRoutine`, `ActionTimeout`, `EndGame`, `FlashThenDisable`, `VibrateWhileOffPiste`, `ShakeAction`).

---

## Profiler Capture Log (`Evidence/Performance/`)

| Capture / Scenario | Target Metric / Focus | Notes / Status |
|---|---|---|
| Main Menu & Microgame Transitions (`MainMenu`, `Slalom`, `Shooting`, `IceSkating`, `Curling`) | Frame time (`ms`), `PlayerLoop`, `GC Allocated In Frame` | Record baseline and post-optimisation captures in `Evidence/Performance/` |
| Curling Trajectory Prediction & Active Stones | `Physics.Simulate` step count, frame time, `GC Allocated In Frame` | Verify step budget (`predictionMaxSteps = 2000`) and stone resting behaviour |
| Ice Skating Routine & Judging | `GC Allocated In Frame` during action spawn/clear and results calculation | Verify allocations across action transitions and judge score computation |
| Mobile / Device or Profiler Snapshot | Frame time, draw calls / SetPass calls, system & GC memory | Attach screenshots or profiler data exports under `Evidence/Performance/` |

---

## Known Performance & Stability Caveats

- `ShoalSpawner.Update()` calls `FindObjectsByType<ShoalFish>(FindObjectsSortMode.None).Length` every frame even though `ShoalFish` already tracks active instances in `ShoalFish.All`.
- `MoveGates.Update()` logs `Debug.Log` every frame when `session.isTimerStarted` is true, and `RoutineManager`, `CurlingGame`, `ShootingGame`, `SlalomGame`, `PlayerController`, and `MicrogameSession` contain active `Debug.Log` calls that should be gated or removed for release/profiling runs.
- `RoutineManager.ShowResults()` divides `(float)successfulActions / (successfulActions + failedActions)`, which produces `NaN` if both counters are `0`.