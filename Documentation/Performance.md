# Performance Investigation and Optimisation

## Target
**Microgame or framework component investigated:** Slalom active gate slice streaming and procedural generation (`GatesPrefabManager`, `PrefabManager`, `GateConnection`)  
**Target platform / emulator / device:** Mobile game target in Unity 6.3 (Editor play-mode profiling / mobile target context)  
**Engine profiling or measurement tool used:** Unity Profiler and Hierarchy / object count inspection  

## Initial Observation
During Slalom playtesting and scene inspection, all `62` gate slices were instantiated up front, keeping slices active simultaneously and running per-frame `PrefabManager.Update()` checks across all `62` clones even though only ~`11` slices fit the visible slope at once.

## Baseline Measurement

| Measure | Before |
|---|---:|
| Frame time | — |
| CPU | `7.91 ms` (sampled CPU) |
| GPU | — |
| Memory | — |
| Allocations | Upfront instantiation of `62` gate slices |
| Draw calls | — |
| Other | `62` active gate clones (`62ClonesOnScreen`) |

Supporting evidence: `Evidence/Performance/Before.jpg`, `Evidence/Performance/62ClonesOnScreen.jpg`

## Analysis
Profiling and Hierarchy inspection showed that pre-spawning all `62` slices created unnecessary off-screen clones and repeated per-frame work across slices outside the visible slope.

Filtering compatible `GateDefinition` candidates into a temporary `List<GateDefinition>` and instantiating/destroying slices dynamically shifts work onto runtime slice exits, while still allocating a `List` and calling `Instantiate`/`Destroy` per exited gate rather than pooling.

## Change Implemented
- Updated initial seeding in `GatesPrefabManager` from `62` upfront slices to `11` active slices (`2` start slices + `9` procedural slices).
- Added top-exit detection and `Destroy(gameObject)` in `PrefabManager` when a slice leaves the top boundary, firing `OnGateExitedTop`.
- Subscribed `GatesPrefabManager` to `OnGateExitedTop` to spawn a single replacement slice using `[System.Flags]` (`GateConnection`) candidate filtering, outer-column bias, and boundary protection.

**Relevant commit / pull request:**
- Commit `c8526e7dd15193f0e1d25fe10753db6c1596e0a2` (`Feature/profiling optimisation`, PR `#43`)

## Results

| Measure | Before | After | Difference |
|---|---:|---:|---:|
| Sampled CPU | `7.91 ms` | `5.44 ms` | `-2.47 ms` (`~31.2%` reduction) |
| Active gate clones | `62` | `11` (`2` start + `9` procedural) | `-51` active clones |

Supporting evidence: `Evidence/Performance/After.jpg`, `Evidence/Performance/11ClonesCreated.jpg`, `Evidence/Performance/DestroyingTheObject.jpg`

## Evaluation
The optimisation was worthwhile: reducing active clones from `62` to `11` cut sampled CPU time from `7.91 ms` to `5.44 ms` (`-2.47 ms`), avoided off-screen clones at startup, and lowered ongoing per-frame work on mobile hardware where CPU headroom and battery efficiency matter. Code maintainability remains clear through `OnGateExitedTop` event decoupling and `GateConnection` rules, though each exited gate still triggers `Destroy` / `Instantiate` and a `new List<GateDefinition>()` allocation. Measurements were captured in the Unity Editor profiler rather than on a physical mobile device, so full frame-time, GPU, and battery draw on target hardware remain to be verified.

## Further Work
- Replace per-exit `Destroy(gameObject)` and `Instantiate(...)` calls with an object pool for gate slices and reuse a cached `List<GateDefinition>` in `GatesPrefabManager.CreateNewGateFromPrefab()` to reduce runtime GC allocations.
- Remove or guard the per-frame `Debug.Log` in `MoveGates.Update()` during active gameplay.
- Run a physical mobile device profile capture (recording frame time, GPU, memory, and GC allocations) to validate Editor results on target hardware.
