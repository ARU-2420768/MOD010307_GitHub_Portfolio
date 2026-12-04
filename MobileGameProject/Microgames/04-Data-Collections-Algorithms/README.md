# Data, Collections, and Algorithms

## Game Title

Slalom (and Shared Progression, Configuration, Procedural Generation & Skill UI Data Structures)

## Overview

Data structures, collections, and algorithms in `MobileGameProject` support procedural Slalom course generation (`GatesPrefabManager`, `GateDefinition`, `[Flags]` `GateConnection`), `[Flags]` input capability checks (`InputMode`, `InputProfileData`, `PlayerController`), ranked medal storage and progression (`MedalType`, `MedalManager`, `MainMenuController`), and 3x3 UI grid layout and difficulty-colour mapping (`SkillManager`, `SkatingSkill`, `Difficulty`, `DifficultyColours`).

**Primary Technical Area:** Data, Collections, and Algorithms

**Key Concepts:**

- Bitwise `[System.Flags]` Enums & Bit Shifting (`GateConnection` `1 << (location - 1)`, `.HasFlag(...)`, `InputMode`)
- Procedural Selection & Directional Biasing (`List<GateDefinition>`, `Mathf.Lerp`, `Mathf.Abs`, `Random.value`, edge reversal at `location >= 12` and `location <= 2`)
- Dictionaries, Arrays & Singletons (`Dictionary<string, MedalType>`, `MedalManager.Instance`, `SkatingSkill[]`, `MedalDisplay[]`, `DifficultyColours.Colours`)
- Grid & Interpolation/Clamping Math (`columns * rows` cell positioning, `RectTransform` anchor sizing, `Mathf.Lerp`, `Mathf.Clamp`, `Mathf.Max`)
- Unit Testing (`InputProfileTests`, `MedalTests`, `MovementProfileTests`)

---

## How It Works

In `GatesPrefabManager`, `CreateNewGateFromPrefab()` maps the current course `location` to a bitmask flag using `(GateConnection)(1 << (location - 1))` and iterates `gatesPrefabs` (`GateDefinition[]`), collecting matching entries into `matchedConnections` (`List<GateDefinition>`) whenever `gatePrefab.allowedLocations.HasFlag(requiredConnection)` is true. When matches exist, it picks a random `GateDefinition`, computes `biasStrength = Mathf.Lerp(0.6f, 0.95f, Mathf.Abs(location - 7f) / 6f)`, flips `biasDirection` to `-1` if `location >= 12` or `1` if `location <= 2`, chooses `direction = Random.value < biasStrength ? biasDirection : -biasDirection`, sets Y-axis rotation (`0f` or `180f`), wires `GateSuccess` and `SlowdownTriggerManager` listeners on spawned children, and updates `location` and `game.lastGateSpawnLocation`.

`InputMode` uses `[System.Flags]` powers-of-two values (`None = 0`, `Click = 1`, `DoubleClick = 2`, `Drag = 4`, `DragRelease = 8`, `TwoFingerDrag = 16`, `TwoFingerTap = 32`) so `PlayerController.Supports(InputMode)` and `InputProfileTests` can combine and query flags with `.HasFlag(...)`.

`MedalManager` maintains a `Dictionary<string, MedalType>` on a `DontDestroyOnLoad` singleton, defaulting missing keys to `MedalType.Unranked` in `GetMedal(string)` and only writing a new medal in `AwardMedal(string, MedalType)` when `GetMedal(eventName) <= medal`. `MainMenuController.RefreshMedals()` iterates `medalDisplays` (`MedalDisplay[]`) and maps `MedalType` (`Gold`, `Silver`, `Bronze`, default/unranked) to badge colours and labels (`"1"`, `"2"`, `"3"`, `"U"`).

`SkillManager.Start()` loops over a `3` by `3` grid (`columns * rows`) using `skills` (`SkatingSkill[]`), computes each cell's `anchoredPosition` from `skillsSelection.rect` width/height and row/column index, colours the `Image` via `DifficultyColours.Colours[skills[i].skillDifficulty]`, sizes `Jump`, `Spin`, `Twist`, and `Artistic` bars under `Background`, and sets `SkillName` text.

---

## Architecture

```text
GatesPrefabManager
  ├──▶ gatesPrefabs (GateDefinition[]) ──▶ (GateConnection)(1 << (location - 1)) + .HasFlag()
  └──▶ matchedConnections (List<GateDefinition>) ──▶ Bias (Mathf.Lerp / location bounds) + Random.Range -> Instantiate & Wire Events

MedalManager (Dictionary<string, MedalType>, DontDestroyOnLoad)
  ├──▶ AwardMedal(eventName, medal) [if GetMedal(eventName) <= medal]
  └──▶ GetMedal(eventName) ◀── MainMenuController.RefreshMedals() (MedalDisplay[])

SkillManager (3x3 grid over skillsSelection)
  └──▶ skills (SkatingSkill[]) ──▶ DifficultyColours.Colours[skillDifficulty] + Jump/Spin/Twist/Artistic bar sizing


## Student-Authored Evidence (LO3)

| Script / Test | Purpose |
|---|---|
| `GateConnection.cs` | `[System.Flags]` enum (`None = 0` through `Position13 = 4096`) representing course location bitmasks |
| `GateDefinition.cs` | `ScriptableObject` storing `prefab`, `allowedLocations` (`GateConnection`), `nextOffset` (`[-4, 4]`), and `offsetAmount` |
| `GatesPrefabManager.cs` | Filters `GateDefinition[]` into `List<GateDefinition>`, applies directional/position spawn biasing, sets Y rotation, and wires trigger events |
| `InputMode.cs` & `InputProfileData.cs` | `[System.Flags]` input capability enum and `ScriptableObject` profile asset |
| `MedalManager.cs`, `MedalType.cs`, `MedalThresholdsData.cs`, `EventResult.cs`, `MedalDisplay.cs` | Dictionary-backed medal tracking, rank ordering (`0`–`3`), threshold configuration, and UI display bindings |
| `MainMenuController.cs` | Iterates `MedalDisplay[]` to update menu medal badge colours and text |
| `SkillManager.cs`, `SkatingSkill.cs`, `Difficulty.cs`, `DifficultyColours.cs` | Skill data assets, difficulty enum/colour dictionary, and 3x3 grid layout/bar scaling |
| `InputProfileTests.cs`, `MedalTests.cs`, `MovementProfileTests.cs` | EditMode unit tests verifying flag combinations, medal rank comparisons, and clamping/bound calculations |

---

## Programming Concepts

| Concept | Use |
|---|---|
| `[System.Flags]` & Bitwise Operators | `GateConnection` (`1 << (location - 1)`, `.HasFlag(...)`), `InputMode` (`\|` flag combinations, `.HasFlag(...)`) |
| Collections (`List<T>`, `Dictionary<K, V>`, Arrays) | `List<GateDefinition>` filtering, `Dictionary<string, MedalType>` medal storage, `DifficultyColours.Colours`, `SkatingSkill[]`, `MedalDisplay[]` |
| Procedural Selection & Biasing | `Random.Range`, `Random.value`, `Mathf.Lerp`, `Mathf.Abs`, boundary direction reversals (`location >= 12` / `location <= 2`) |
| Grid & Clamping Arithmetic | Row/column cell offsets (`i / columns`, `i % columns`), `RectTransform` anchor sizing, `Mathf.Clamp`, `Mathf.Lerp`, `Mathf.Max` |
| Unit Testing (NUnit EditMode) | `InputProfileTests`, `MedalTests`, `MovementProfileTests` |

---

## Design Decisions & Known Limitations

### Bitmask Location Filtering & Biasing

Using `[System.Flags]` on `GateConnection` and filtering into a `List<GateDefinition>` keeps candidate selection data-driven in `GateDefinition` assets while biasing `direction` back toward mid-course (`location = 7`) when `location` nears the outer range (`<= 2` or `>= 12`).

### Known Limitations to Address

- `(GateConnection)(1 << (location - 1))` in `GatesPrefabManager.CreateNewGateFromPrefab()` does not clamp `location` to `1..13` before shifting, and `offsetAmount` on `GateDefinition` is not used in `CreateSpecificGateFromPrefab()` or `CreateNewGateFromPrefab()`.
- `SkillManager.Start()` loops `columns * rows` (`9` iterations) directly over `skills` without checking `skills.Length`, and `Awake()` plus `mainCamera`, `positions`, `xPadding`, and `yPadding` are unused.
- `MedalManager` holds `medals` in memory only for the active session without persistent save/load across restarts.
- `InputProfileTests`, `MedalTests`, and `MovementProfileTests` test enum flags, enum ordering/equality, and math expressions directly rather than instantiating `PlayerController`, `MedalManager`, or `MovementProfileData` assets.

---

## Testing Summary

| Test / Check | Status |
|---|---|
| `GateConnection` flag filtering, `List<GateDefinition>` selection & spawn biasing | IMPLEMENTED |
| `MedalManager` non-regressing `AwardMedal` / `GetMedal` & `MainMenuController` refresh | IMPLEMENTED |
| `SkillManager` 3x3 layout, `DifficultyColours` lookup & skill bar sizing | IMPLEMENTED |
| `InputProfileTests`, `MedalTests` & `MovementProfileTests` | ADDED |

---

## AI Assistance

AI was used for:

- Discussing data structures, bitmask/flag patterns, procedural selection biasing, and unit test structure
- Reviewing edge cases and formatting portfolio documentation

The gameplay systems presented as LO3 evidence were implemented and tested by the student.
