# Data, Collections and Algorithms

## Game Title

Slalom (and Shared Progression, Configuration, Input Flags & Skill Grid Data Structures Across Microgames)

## Overview

In `featureShootingGame`, data structures, collections, and algorithmic/selection logic span `MedalManager` (`Dictionary<string, MedalType>`), `MedalType`, `MedalThresholdsData`, `EventResult`, and `MedalDisplay` in progression; `[System.Flags]` `InputMode` and `InputProfileData` in input configuration; `GatesPrefabManager`, `GateDefinition`, and `[System.Flags]` `GateConnection` in Slalom procedural course generation; and `DifficultyColours` (`Dictionary<Difficulty, Color32>`), `Difficulty`, `SkatingSkill`, and `SkillManager` in Ice Skating UI layout.

**Primary Technical Area:** Data, Collections and Algorithms

**Key Concepts:**

- Bitwise `[System.Flags]` Enums (`GateConnection` bitmasks `1..4096`, `InputMode` flags `0..256` with `.HasFlag(...)`)
- Collections & Dictionaries (`Dictionary<string, MedalType>` in `MedalManager`, `Dictionary<Difficulty, Color32>` in `DifficultyColours.Colours`, `List<GateDefinition>` filtering, `GateDefinition[]`, `SkatingSkill[]`, `MedalDisplay[]`)
- Procedural Selection, Biasing & Distance Thresholds (`GatesPrefabManager` bitmask filtering + spawn biasing + Y rotation, `WindManager` `Vector2.Distance <= 0.005f` calibration check, `ShootingGame` calibration offset calculation)
- Grid Indexing & Proportional Sizing (`SkillManager` `i / columns` and `i % columns` cell layout, `RectTransform.SetSizeWithCurrentAnchors` scaling)

---

## How It Works

In the shared progression system (`MicrogameCourse.ProgressionFramework`):
- `MedalType` orders medal ranks (`Unranked = 0`, `Bronze = 1`, `Silver = 2`, `Gold = 3`), paired with `MedalThresholdsData` (`bronze`, `silver`, `gold`), `EventResult`, and `MedalDisplay` (`eventName`, `medalImage`, `medalText`).
- `MedalManager` (`DontDestroyOnLoad`) stores earned medals in `Dictionary<string, MedalType> medals`. `GetMedal(eventName)` returns `MedalType.Unranked` if absent, and `AwardMedal(eventName, medal)` ignores lower-rank awards (`if (GetMedal(eventName) > medal) return;`).
- `MainMenuController.RefreshMedals()` iterates `medalDisplays` (`MedalDisplay[]`), queries `MedalManager.Instance.GetMedal(medalDisplay.eventName)`, and sets badge colour and text (`"1"`, `"2"`, `"3"`, `"U"`).

In input and profile configuration:
- `InputMode` (`[System.Flags]`) defines `None = 0`, `Click = 1`, `DoubleClick = 2`, `Drag = 4`, `DragRelease = 8`, `TwoFingerDrag = 16`, `TwoFingerTap = 32`, `DirectionalButtons = 64`, `ButtonTap = 128`, and `PointerMovement = 256`, read via `InputProfileData.supportedInputs.HasFlag(inputMode)` in `PlayerController.Supports(...)`.
- `GameConfigurationData` aggregates `gameName`, `description`, `inputProfile`, `movementProfile`, `medalThresholds`, and `gameFeedbackData`.

In Slalom (`GatesPrefabManager`, `GateDefinition`, `GateConnection`):
- `GatesPrefabManager.Start()` spawns two initial `gatesPrefabsSSS` gates (`CreateSpecificGateFromPrefab`) and loops `30` times calling `CreateNewGateFromPrefab()`.
- `CreateNewGateFromPrefab()` converts `location` into `(GateConnection)(1 << (location - 1))`, filters `gatesPrefabs` (`GateDefinition[]`) into `List<GateDefinition> matchedConnections` where `allowedLocations.HasFlag(requiredConnection)`, picks a random candidate, computes `biasStrength = Mathf.Lerp(0.6f, 0.95f, Mathf.Abs(location - 7f) / 6f)` (reversing `biasDirection` at `location >= 12` or `location <= 2`), chooses `direction` (`biasDirection` or `-biasDirection`), sets Y rotation (`0f` or `180f`), wires `GateSuccess` and `SlowdownTriggerManager` listeners, and updates `location` and `game.lastGateSpawnLocation`.

In Ice Skating (`SkillManager`, `SkatingSkill`, `Difficulty`, `DifficultyColours`):
- `DifficultyColours.Colours` maps `Difficulty` (`Easy = 1` through `Expert = 4`) to `Color32` values.
- `SkillManager.Start()` divides `skillsSelection.rect` into a `3x3` grid (`columns = 3`, `rows = 3`), computes row/column positions (`i / columns`, `i % columns`), sets cell image colour from `DifficultyColours.Colours[skills[i].skillDifficulty]`, sizes `Jump`, `Spin`, `Twist`, and `Artistic` bars via `SetSizeWithCurrentAnchors`, and sets `SkillName` text.

---

## Architecture

```text
MedalManager (Dictionary<string, MedalType>, DontDestroyOnLoad)
    ├──▶ AwardMedal(eventName, medal) ──▶ skips if GetMedal(eventName) > medal
    └──▶ GetMedal(eventName) ──────────▶ MainMenuController.RefreshMedals() (MedalDisplay[])

InputMode ([Flags] 0..256) + InputProfileData ──▶ PlayerController.Supports(InputMode)

GatesPrefabManager: location ──▶ (GateConnection)(1 << (location - 1)) ──▶ List<GateDefinition> ──▶ biasStrength + direction ──▶ Instantiate + event wiring

SkillManager: 3x3 grid (i / columns, i % columns) ──▶ SkatingSkill[] + DifficultyColours.Colours[Difficulty] ──▶ SetSizeWithCurrentAnchors + SkillName
```

---

## Student-Authored Evidence (LO3)

| Script | Purpose |
|---|---|
| `MedalManager.cs`, `MedalType.cs`, `MedalThresholdsData.cs`, `EventResult.cs`, `MedalDisplay.cs` | Dictionary-backed non-regressing medal storage, rank ordering (`0`–`3`), threshold assets, and UI display structs |
| `MainMenuController.cs` | Iterates `MedalDisplay[]` to update main menu medal colours and labels (`"1"`, `"2"`, `"3"`, `"U"`) |
| `InputMode.cs`, `InputProfileData.cs`, `GameConfigurationData.cs`, `GameFeedbackData.cs`, `MovementProfileData.cs` | `[System.Flags]` input bitmasks and `ScriptableObject` configuration assets |
| `GatesPrefabManager.cs`, `GateDefinition.cs`, `GateConnection.cs` | Bitmask location filtering into `List<GateDefinition>`, spawn biasing, Y rotation, and trigger event wiring |
| `SkillManager.cs`, `SkatingSkill.cs`, `Difficulty.cs`, `DifficultyColours.cs` | `3x3` skill grid layout, `Dictionary<Difficulty, Color32>` lookup, and skill bar sizing |

---

## Programming Concepts

| Concept | Use |
|---|---|
| `[System.Flags]` & Bitwise Shifts | `GateConnection` (`1 << (location - 1)`, `.HasFlag(...)`), `InputMode` (`0..256`, `.HasFlag(...)`) |
| Dictionaries, Lists & Arrays | `Dictionary<string, MedalType>`, `Dictionary<Difficulty, Color32>`, `List<GateDefinition>`, `GateDefinition[]`, `SkatingSkill[]`, `MedalDisplay[]` |
| Procedural Biasing & Thresholds | `Mathf.Lerp`, `Mathf.Abs`, `Random.Range`, `Random.value`, boundary reversals (`>= 12`, `<= 2`), `Vector2.Distance <= 0.005f` |
| Grid & Anchor Arithmetic | `i / columns`, `i % columns`, `RectTransform.anchoredPosition`, `SetSizeWithCurrentAnchors` |
| EditMode Unit Testing | `InputProfileTests`, `MedalTests`, `MovementProfileTests` |

---

## Design Decisions & Known Limitations

### Data-Driven Selection & Non-Regressing Medals

Filtering `GateDefinition` candidates by `[System.Flags]` `GateConnection` and biasing `direction` toward mid-course (`7`) keeps course rules data-driven, while `MedalManager.AwardMedal` prevents accidental rank downgrades during a session.

### Known Limitations to Address

- `MedalManager` stores medals in memory for the current session only, without disk save/load across restarts.
- `GatesPrefabManager.CreateNewGateFromPrefab()` casts `(GateConnection)(1 << (location - 1))` without clamping `location` to `1..13`, leaves `GateDefinition.offsetAmount` unused, and assigns `gatesPrefabsSSS`–`SFS` fields that are not used in `Start()` (`gatesPrefabsSSS` is passed directly).
- `SkillManager.Start()` loops `columns * rows` (`9`) and indexes `skills[i]` without checking `skills.Length` or null entries, and `xPadding`, `yPadding`, `positions`, `mainCamera`, and `Awake()` are unused.
- `InputProfileTests`, `MedalTests`, and `MovementProfileTests` test enum flags, enum ordering/equality, and math expressions directly rather than instantiating `MedalManager`, `PlayerController`, or `ScriptableObject` profiles.

---

## Testing Summary

| Test / Check | Status |
|---|---|
| `MedalManager` dictionary storage & non-regressing `AwardMedal` / `MainMenuController` display | IMPLEMENTED |
| `GatesPrefabManager` bitmask filtering, `List<GateDefinition>` selection & spawn biasing | IMPLEMENTED |
| `SkillManager` `3x3` grid layout, `DifficultyColours.Colours` & `SetSizeWithCurrentAnchors` | IMPLEMENTED |
| `InputProfileTests`, `MedalTests` & `MovementProfileTests` | ADDED |

---

## AI Assistance

AI was used for:

- Discussing data structures, bitmask flags, procedural biasing, and dictionary/grid patterns
- Reviewing edge cases, null-guard opportunities, and documentation formatting

The gameplay systems presented as LO3 evidence were implemented and tested by the student.