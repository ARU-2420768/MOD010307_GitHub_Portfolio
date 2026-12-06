# Performance Evidence

Store profiler screenshots, benchmark captures and before/after performance evidence here.

## Summary of Benchmarks

| Optimisation / Microgame | Metric / Comparison | Before | After | Evidence Files |
|---|---|---|---|---|
| Slalom active slice streaming (`62 -> 11` slices) | Active gate clones & per-frame `PrefabManager.Update()` load | `62` clones | `11` slices (`2` start + `9` procedural) | `[62ClonesOnScreen](62ClonesOnScreen.jpg)`, `[11ClonesCreated](11ClonesCreated.jpg)`, `[DestroyingTheObject](DestroyingTheObject.jpg)` |
| Slalom active slice streaming (`62 -> 11` slices) | Sampled CPU frame time (Unity Profiler) | `7.91 ms` | `5.44 ms` | `[Before](Before.jpg)`, `[After](After.jpg)` |

## Captured Evidence Files

* **Before profiling capture:** `[Before.jpg](../../MobileGameProject/Microgames/Profiling/Images/Before.jpg)` — baseline Unity Profiler capture prior to active slice streaming in Slalom.
* **After profiling capture:** `[After.jpg](After.jpg)` — Unity Profiler capture following the `62 -> 11` active gate slice streaming optimisation (`7.91 ms` to `5.44 ms` sampled CPU).
* **Before clone count (`62`):** `[62ClonesOnScreen.jpg](62ClonesOnScreen.jpg)` — evidence of all `62` gate clones existing simultaneously before streaming changes.
* **After clone count (`11`):** `[11ClonesCreated.jpg](11ClonesCreated.jpg)` — evidence of seeding `11` active slices (`2` start + `9` procedural) instead of `62`.
* **Top-exit cleanup (`OnGateExitedTop` + `Destroy`):** `[DestroyingTheObject.jpg](DestroyingTheObject.jpg)` — evidence of gate slices being destroyed once they pass the top boundary while replacement slices spawn.

## Methodology & Notes

* **Environment:** Unity 6.3 (MOD010307 Mobile Game Programming), captured across feature branch work (`Feature/profiling optimisation`, PR `#43`, commit `c8526e7dd15193f0e1d25fe10753db6c1596e0a2`).
* **How to add new captures:** Save screenshots or benchmark logs in this folder using descriptive filenames without spaces, update the summary table above, and verify relative links (`[Label](filename.ext)`) before freezing the submission commit.
