
# Data, Collections and Algorithms

## Game Title

_Add your Data, Collections and Algorithms microgame title (e.g., Curling or a data/collection-driven microgame)_

## Overview

This microgame area covers **Data, Collections and Algorithms**: using arrays, lists, dictionaries, or other collections together with searching, sorting, indexing, or ordered data within the shared Unity framework (`MicrogameBehaviour`, `MicrogameSession`, `SceneNavigator`, `GameConfigurationData`, `InputProfileData`, `MovementProfileData`, `MedalThresholdsData`, and `MedalManager`).

**Primary Technical Area:** Data, Collections and Algorithms

**Key Concepts:**

- Collections & Data Structures (`Array`, `List<T>`, `Dictionary<TKey, TValue>`, `[Flags]` enums, `ScriptableObject` assets)
- Algorithms & Indexing (searching, sorting, filtering, modulus wrap-around, threshold comparison, ordered sequences)
- Framework & Progression Integration (`MicrogameBehaviour`, `MicrogameSession`, `SceneNavigator`, `MedalThresholdsData`, `MedalManager`, `Win()` / `Lose()`)

---

## How It Works

_Describe how your microgame stores, processes, and queries data across setup, active play, scoring/medals, and win/lose states._

- **Session & Data Setup:** Connects with `SceneNavigator` (such as `OpenCurlingGame()` for `"Curling"`), `MicrogameSession` phase flow (`Ready` -> `Playing` -> `Result`), and configuration/threshold assets (`GameConfigurationData`, `InputProfileData`, `MovementProfileData`, `MedalThresholdsData`).
- **Collections & Algorithms:** Explains what collections (arrays, lists, dictionaries, or ordered data structures) hold game items, targets, stones/entities, or scores, and what algorithms operate on them (such as sorting, searching, ranking, distance/order evaluation, or index cycling).
- **Feedback, Medals & Outcomes:** Updates progress/feedback UI, evaluates performance against `MedalThresholdsData` via `MedalManager`, and triggers `Win()` or `Lose()`.

---

## Architecture

```text
Player / Pointer Input + GameConfigurationData / InputProfileData
    │
    ▼
Data & Collection Logic (Arrays / Lists / Dictionaries + Search / Sort / Ordering)
    │
    ▼
Game State & Progression (Score / MedalThresholdsData / MedalManager -> Win / Lose)
