# Performance Investigation and Optimisation

## Overview

This document records the performance profiling findings, Slalom gate streaming optimisation, supplied Week 10 profiling/reference scripts, and runtime optimisation opportunities across `MobileGameProject` (Unity 6.3, C#) on `featureProfilingOptimisation`, supporting **LO5 – Performance Evaluation and Optimisation**.

---

## Slalom Gate Streaming Optimisation (`GatesPrefabManager` & `PrefabManager`)

### Before Optimisation
- `GatesPrefabManager.Start()` initially spawned 2 start gates (`CreateSpecificGateFromPrefab(gatesPrefabsSSS)`) and ran a `for (int i = 0; i < 60; i++)` loop calling `CreateNewGateFromPrefab()`, creating **62 gate clones** up front in the Hierarchy (`62ClonesOnScreen.jpg`).
- Each gate clone ran `PrefabManager.Update()` every frame (`62` calls to `PrefabManager.Update() [Invoke]` in `Before.jpg`, where total CPU was `7.91 ms`, batches `85`, SetPass calls `38`, and GC Alloc `0 B` on that sampled frame).
- Because only **11** gate slices fit within the visible slope area at once, instantiating all 62 slices upfront created off-screen clones and per-frame `Update()` overhead beyond what was visible.

### After Optimisation
- `GatesPrefabManager.Start()` spawns 2 initial `gatesPrefabsSSS` slices plus a `for (int i = 0; i < 9; i++)` loop (`2 + 9 = 11` initial slices in `11ClonesCreated.jpg`, with `game.lastGateSpawnLocation += new Vector3(0f, -offsetSpawnY, 0f)`).
- In `PrefabManager.Update()`, once `session.isTimerStarted` is true, each slice translates upward via `Mathf.Clamp(game.gateMoveSpeed, game.gateMinMoveSpeed, game.gateMaxMoveSpeed) * Time.deltaTime * Vector3.up`; when `transform.position.y >= playAreaTopBoundary + 0.25`, it invokes `OnGateExitedTop?.Invoke(this)` and calls `Destroy(gameObject)` (`DestroyingTheObject.jpg`).
- `GatesPrefabManager.HandleGateExitedTop(PrefabManager exitedGate)` sets `offsetSpawnY = 0f` and calls `CreateNewGateFromPrefab()`, keeping **11** active clones in the scene (`After.jpg` shows `PrefabManager.Update() [Invoke]` at `11` calls, `0.01 ms` self/total time, `0 B` GC Alloc, total CPU `5.44 ms`, batches `78`, SetPass calls `38`).

---

## Supplied Profiling & Reference Scripts in the Repository

- **`PerfReadout.cs` (`Assets/Practice/Week10/Scripts/`):** Supplied Week 10 script using `ProfilerRecorder` (`ProfilerCategory.Internal` `"Main Thread"` and `"PlayerLoop"`, `ProfilerCategory.Scripts` `"BehaviourUpdate"`, `ProfilerCategory.Memory` `"GC Allocated In Frame"`, and `ProfilerCategory.Render` `"Draw Calls Count"` and `"SetPass Calls Count"` over 60 samples) to refresh a UI `Text` readout every `refreshSeconds` (`0.5f`) using `Time.unscaledTime`.
- **`ProfilerStats.cs` (`Assets/Practice/Week10/Scripts/`):** Supplied Week 10 script using `ProfilerRecorder` for `"System Used Memory"`, `"GC Reserved Memory"`, and `"Main Thread"` (capacity `15`), formatting frame time in `ms` and memory in `MB` via `StringBuilder`, and rendering a `GUI.TextArea` in `OnGUI()`.
- **`ShoalSpawner.cs`, `ShoalFish.cs` & `ShoalBubble.cs` (`Assets/Practice/Week10/Scripts/`):** Supplied Week 10 reference scripts demonstrating `ProfilerMarker` scopes (`"ShoalFish.AvoidNeighbours"` and `"ShoalFish.Swim"`), squared distance comparisons (`sqrMagnitude`), and staggered neighbour checks (`checkEvery = 0.25f`).

---

## Additional Optimisation Opportunities & Caveats

- **Object Instantiation & Destruction vs. Reuse:** `PrefabManager` currently calls `Destroy(gameObject)` and `GatesPrefabManager.CreateNewGateFromPrefab()` allocates a `new List<GateDefinition>()` and calls `Instantiate(...)` each time a gate exits the top; `RoutineManager`, `CurlingGame` (`StartNewStone` / `PredictEndPosition`), and `SlalomGame` (`gatePassEffect`) also instantiate and destroy objects at runtime, where reusing objects or lists is a potential avenue to reduce allocation/destruction churn.
- **Cached References & `FindFirstObjectByType`:** `PrefabManager.Awake()`, `GatesPrefabManager.Awake()`, `GateScript.Awake()`, `GateSuccess.Awake()`, `MoveGates.Awake()`, and `PlayerController.Awake()` call `FindFirstObjectByType<T>()` (and `PrefabManager.Awake()` calls `GameObject.Find("PlayAreaSlope")` and `GetComponent<SpriteRenderer>()`), while `ShoalSpawner.Update()` (supplied code) calls `FindObjectsByType<ShoalFish>(FindObjectsSortMode.None).Length` every frame instead of reading `ShoalFish.All.Count`.
- **LINQ & `Debug.Log` Overhead:** `RoutineManager.AddSkill()` calls `selectedSkills.Count(s => s == skill) >= 2` (LINQ enumeration), `MoveGates.Update()` logs `Debug.Log` every frame while `session.isTimerStarted` is true, and `Debug.Log` calls remain across several active scripts.
- **Edge Cases in Streaming & Physics:** `PrefabManager.Awake()` does not null-check `playArea`, `session`, or `game`, and `GatesPrefabManager.CreateNewGateFromPrefab()` does not clamp `location` to `1..13` before `(GateConnection)(1 << (location - 1))`.

---

## Profiler Capture Log (`Evidence/Performance/`)

| Capture / Scenario | Target Metric / Focus | Notes / Status |
|---|---|---|
| Slalom Before Optimisation (`Images\Before.jpg`, `Images\62ClonesOnScreen.jpg`) | `62` clones, `PrefabManager.Update()` call count (`62`), CPU (`7.91 ms`), batches (`85`), SetPass (`38`) | Recorded in `Before.jpg` and `62ClonesOnScreen.jpg`; archive captures under `Evidence/Performance/` |
| Slalom After Optimisation (`After.jpg`, `11ClonesCreated.jpg`, `DestroyingTheObject.jpg`) | `11` clones, `PrefabManager.Update()` call count (`11`), CPU (`5.44 ms`), batches (`78`), SetPass (`38`) | Recorded in `After.jpg`; archive captures under `Evidence/Performance/` |
| Main Menu & Microgame Transitions (`MainMenu`, `Slalom`, `Shooting`, `IceSkating`, `Curling`) | Frame time (`ms`), `PlayerLoop`, `GC Allocated In Frame` | Record baseline and post-optimisation captures in `Evidence/Performance/` |
| Curling Trajectory Prediction & Active Stones | `Physics.Simulate` step count, frame time, `GC Allocated In Frame` | Verify step budget (`predictionMaxSteps = 2000`) and stone resting behaviour |
| Ice Skating Routine & Judging | `GC Allocated In Frame` during action spawn/clear and results calculation | Verify allocations across action transitions and judge score computation |
| Mobile / Device or Profiler Snapshot | Frame time, draw calls / SetPass calls, system & GC memory | Attach screenshots or profiler data exports under `Evidence/Performance/` |

---

## AI Assistance

AI was used for:

- Discussing Slalom gate streaming, `ProfilerRecorder` / `ProfilerMarker` usage, and optimisation trade-offs
- Reviewing profiler observations, edge cases, and documentation formatting

The optimisation changes and profiler captures were carried out and verified by the student.