# Performance Evidence

Store profiler screenshots, benchmark captures and before/after performance evidence here.

## Summary of Benchmarks

| Optimisation / Microgame | Metric / Comparison | Before | After | Evidence Files |
|---|---|---|---|---|
| Slalom active slice streaming (`62 -> 11` slices) | Active gate clones & per-frame `PrefabManager.Update()` load | `62` clones | `11` slices (`2` start + `9` procedural) | `[62ClonesOnScreen](62ClonesOnScreen.jpg)`, `[11ClonesCreated](11ClonesCreated.jpg)`, `[DestroyingTheObject](DestroyingTheObject.jpg)` |
| Slalom active slice streaming (`62 -> 11` slices) | Sampled CPU frame time (Unity Profiler) | `7.91 ms` | `5.44 ms` | `[Before](Before.jpg)`, `[After](After.jpg)` |

## Captured Evidence Files

* **Before profiling capture:**  — baseline Unity Profiler capture prior to active slice streaming in Slalom.

![Before.jpg](/Images/Before.jpg)

* **After profiling capture:** — Unity Profiler capture following the `62 -> 11` active gate slice streaming optimisation (`7.91 ms` to `5.44 ms` sampled CPU).
  
[After.jpg](/Images/After.jpg)

* **Before clone count (`62`):** — evidence of all `62` gate clones existing simultaneously before streaming changes.

![62ClonesOnScreen.jpg](/Images/62ClonesOnScreen.jpg)

* **After clone count (`11`):** — evidence of seeding `11` active slices (`2` start + `9` procedural) instead of `62`.

![11ClonesCreated.jpg](/Images/11ClonesCreated.jpg)

* **Top-exit cleanup (`OnGateExitedTop` + `Destroy`):** — evidence of gate slices being destroyed once they pass the top boundary while replacement slices spawn.

Attach event:
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/ae53614e3125b11bc6061204a9000241d2fe1fbd/MobileGameProject/Assets/Scripts/MicroGames/Slalom/GatesPrefabManager.cs#L59
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/ae53614e3125b11bc6061204a9000241d2fe1fbd/MobileGameProject/Assets/Scripts/MicroGames/Slalom/GatesPrefabManager.cs#L73-L82

Invoke event
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/ae53614e3125b11bc6061204a9000241d2fe1fbd/MobileGameProject/Assets/Scripts/MicroGames/Slalom/PrefabManager.cs#L31-L43


## Methodology & Notes

* **Environment:** Unity 6.3 (MOD010307 Mobile Game Programming), captured across feature branch work (`Feature/profiling optimisation`, PR `#43`, commit `c8526e7dd15193f0e1d25fe10753db6c1596e0a2`).

