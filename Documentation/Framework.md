# Shared Microgame Framework

## Purpose
The shared framework provides lightweight, reusable infrastructure across the four microgames so each game focuses on its own core mechanics—such as Slalom's gate generation, scrolling, off-piste haptics, and medal scoring—without duplicating session timing, input routing, or progression persistence code.

It stays intentionally lean so individual microgames remain the centre of the project rather than being buried under heavy abstraction.

## Framework Features
- **Microgame selection & menu refresh:** `MainMenuController` loads the main menu and refreshes `MedalDisplay` badges across microgames using saved progression data.
- **Session lifecycle & countdown gating:** `MicrogameSession` and `MicrogameBehaviour` manage session phases (`Begin()`, `End()`) and countdown pacing (`StartTimer()`, `CountdownCoroutine()`, `durationCountdownStep`), gating active play via `isTimerStarted`.
- **Shared input routing:** `PlayerController` and `InputButtonController` route pointer, drag/drag-release, two-finger, and touch button inputs according to `[System.Flags]` `InputMode` capabilities, clamped by `MovementProfileData` bounds.
- **Progression & medal persistence:** `MedalManager`, `MedalThresholdsData`, `MedalType`, `EventResult`, and `MedalDisplay` evaluate run scores against per-microgame thresholds and retain each microgame's best medal across scenes.

## Architecture

| Component | Responsibility |
|---|---|
| `MicrogameSession` & `MicrogameBehaviour` | Manages microgame lifecycle hooks (`Begin()`, `End()`), countdown coroutine (`"3"`, `"2"`, `"1"`, `"GO!!!"`), and `isTimerStarted` gating |
| `PlayerController` & `InputButtonController` | Dispatches pointer, touch, button, and Editor fallback inputs using `[System.Flags]` `InputMode` checks and `MovementProfileData` clamping |
| `MedalManager`, `MedalThresholdsData` & `EventResult` | Stores per-microgame medal thresholds (`ScriptableObject`), records completion results, and persists non-regressing best medals across scenes |
| `MedalDisplay` & `MainMenuController` | Updates medal UI badges and refreshes microgame status when returning to the main menu |

```text
MainMenuController / MedalDisplay <---> MedalManager <---> MedalThresholdsData / EventResult
                                              ^
MicrogameSession / MicrogameBehaviour --------+---> Microgames (e.g., SlalomGame)
                                              ^
PlayerController / InputButtonController -----+
```

## Integration with Microgames
Individual microgames implement their own gameplay scripts (such as `SlalomGame`, `GatesPrefabManager`, `PrefabManager`, `GateSuccess`, and `SlowdownTriggerManager`) while hooking into shared framework services:
- **Configuration & flags:** Microgames declare supported `InputMode` flags and reference `ScriptableObject` assets (such as `MedalThresholdsData` and `MovementProfileData`) rather than hardcoding controls or score thresholds.
- **Countdown & movement gating:** Microgames and gate controllers check `isTimerStarted` and session phase state so movement and active scoring align with the start of play.
- **End-of-run progression:** At the end of a run, a microgame evaluates its score against its `MedalThresholdsData` thresholds and reports the result to `MedalManager` so best medals persist across scenes.

## AI-Supported Development

### Activity 1

**Tool used:** Generative AI assistant (Unity / C# development and documentation support)  
**Purpose:** Structuring Slalom/framework documentation, reviewing `[System.Flags]` alternatives, and planning NUnit EditMode unit tests (`InputProfileTests`, `MedalTests`, `MicroGameSessionTest`, `MovementProfileTests`, `SlalomGameTests`).  
**Prompt or instruction:**  
> Discussed alternatives to `[System.Flags]` for input/gate selection, countdown coroutine gating (`isTimerStarted`), unit test coverage for flags/clamping/medals, and formatting project documentation (`README.md`, `Testing.md`, performance, and framework docs).

**AI response used:**  
Used structural suggestions for comparing `[System.Flags]` against single enums, collections, and dictionaries, organizing NUnit test cases, and separating framework responsibilities from microgame-specific logic.

**What I changed:**  
Authored and adapted the C# scripts and NUnit tests directly in Unity 6.3 for my project structure (`GateConnection` `Position1`–`Position13`, `SlalomGame`, `MedalManager`, `MicrogameSession`), removed or scoped claims so supplied framework classes and student additions (`isTimerStarted`, countdown logic, and Slalom gameplay scripts) are represented accurately, and kept only verified claims grounded in code, tests, and Profiler captures.

**How I validated it:**  
Ran NUnit EditMode tests in the Unity Test Runner (confirming passing tests including all 5 tests in `SlalomGameTests`), playtested Slalom in the Unity Editor, and checked Profiler captures (`62 -> 11` active gate slices, `7.91 ms` to `5.44 ms` sampled CPU).

**Relevant pull request / commit:**
- `#3`, `#39`, `#42`, `#43` (`c8526e7dd15193f0e1d25fe10753db6c1596e0a2`, `236f79894700306c74214b2ba132a77afea200b9`)

## Evaluation of AI Assistance
AI assistance was helpful for exploring design trade-offs, drafting clean documentation structure, and brainstorming NUnit test cases around bitmasks, bounds clamping, and medal tiers. Its main limitation is that generated snippets or suggestions can assume different class names, edge-case guards, or scene setups than the actual codebase, so every script, test, and performance claim still required manual adaptation, Unity compilation/test runner verification, and playtesting to confirm real behaviour.
