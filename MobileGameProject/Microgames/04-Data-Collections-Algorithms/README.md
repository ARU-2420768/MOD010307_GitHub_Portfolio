# Data, Collections and Algorithms

## Game Title

Ice Skating, Curling & Slalom (with Shared Progression, Configuration, Input Flags & Skill Grid Data Structures Across Microgames)

## Overview

In `featureBugFixing` (building on `featureIceSkating_SkillSelection`, `featureIceSkatingGame`, `featureShootingGame`, `featureSlalomSprites`, and `featureProgression`), data structures, collections, and algorithmic/scoring logic span `selectedSkills` (`List<SkatingSkill>`), `RoutineManager` (LINQ duplicate checks, duration/skill caps, `CalculateJudgeScore`, `CalculateDifficultyScore`, `CalculateJudgeBias`, `CalculateJudgesScores`), `JudgeManager` (`Dictionary<JudgeScoreCategory, float>`, `JudgeData[]`), `SkillManager` (`3x3` grid layout, `SetSizeWithCurrentAnchors`), `DifficultyColours` (`Dictionary<Difficulty, Color32>`), and `SkillDisplay` in Ice Skating; `stones` (`List<StoneManager>`), `CalculateScore` (`SortStones` by `sqrMagnitude`, `IsStoneInHouse`, `Calculate`), and `CurlingGame` in Curling; `MedalManager` (`Dictionary<string, MedalType>`), `MedalType`, `MedalThresholdsData`, `EventResult`, and `MedalDisplay` in progression; `[System.Flags]` `InputMode` and `InputProfileData` in input configuration; and `GatesPrefabManager`, `GateDefinition`, and `[System.Flags]` `GateConnection` in Slalom procedural course generation.

**Primary Technical Area:** Data, Collections and Algorithms

**Key Concepts:**

- Collections, LINQ & Dictionaries (`List<SkatingSkill>`, `IReadOnlyList<SkatingSkill>`, `selectedSkills.Count(s => s == skill)`, `Dictionary<JudgeData, float>`, `Dictionary<JudgeScoreCategory, float>`, `List<StoneManager>`, `Dictionary<string, MedalType>`, `Dictionary<Difficulty, Color32>`, `List<GateDefinition>`, `GateDefinition[]`, `SkatingSkill[]`, `MedalDisplay[]`, `JudgeData[]`)
- Scoring, Sorting & Threshold Algorithms (`RoutineManager` `CalculateJudgeScore`, `CalculateDifficultyScore` & `CalculateJudgeBias`, `CalculateScore.SortStones` `sqrMagnitude` sort + `IsStoneInHouse` circle/collider check, `GatesPrefabManager` bitmask filtering + spawn biasing + Y rotation, `WindManager` `Vector2.Distance <= 0.005f` calibration check)
- Bitwise `[System.Flags]` Enums (`GateConnection` bitmasks `1..4096`, `InputMode` flags `0..256` with `.HasFlag(...)`)
- Grid & Marker Layout Arithmetic (`SkillManager` `i / columns` and `i % columns` cell layout, `SkillDisplay` `SetSizeWithCurrentAnchors` bar sizing)

---

## How It Works

In Ice Skating (`RoutineManager`, `JudgeManager`, `SkillManager`, `SkillDisplay`, `DifficultyColours`, `JudgeData`, `SkatingSkill`):
- `RoutineManager` maintains `List<SkatingSkill> selectedSkills` (`SelectedSkillCount`), caps routine size at `6` skills (`selectedSkills.Count >= 6`), caps identical skills at fewer than `2` using LINQ (`selectedSkills.Count(s => s == skill) >= 2`), and enforces `currentDuration + skill.duration <= maxDuration` (`15f`).
- `CalculateJudgesScores` builds `Dictionary<JudgeData, float>` across `JudgeManager.Instance.judges` (`JudgeData[]`), while `JudgeManager` stores `Dictionary<JudgeScoreCategory, float> scoreWeightings` (`Execution = 0.55f`, `Difficulty = 0.45f`). `CalculateJudgeScore` adds `executionScore * GetWeighting(JudgeScoreCategory.Execution) * judgeBias` (where `executionScore = accuracy * coverageRatio * 10f` and `coverageRatio = Mathf.Clamp01(GetRoutineDuration(routine) / maxDuration)`) and `difficultyScore * GetWeighting(JudgeScoreCategory.Difficulty) * 10f`, scales by `Mathf.Lerp(1.2f, 0.8f, judge.strictness)`, and clamps to `[0f, 10f]`. `CalculateDifficultyScore` sums `skill.difficultyScore * skill.duration` across `routine` and divides by `maxSkillDifficulty * maxDuration` (`maxSkillDifficulty = 4f`, `maxDuration = 15f`), while `CalculateJudgeBias` averages matching `judge.favouriteCategory` `SkillCategoryValue` entries weighted by `skill.duration` and interpolates `Mathf.Lerp(1f, judge.favouriteCategoryMultiplier, averageAffinity)`.
- `DifficultyColours.Colours` maps `Difficulty` (`Easy = 1` through `Expert = 4`) to `Color32` values, used by `SkillChoice` and `SkillDisplay`, while `SkillDisplay.Initialise` sizes `jumpBar`, `spinBar`, `twistBar`, and `artisticBar` vertically via `SetSizeWithCurrentAnchors` relative to `barsBackground.rect.height`. `SkillManager.Start()` divides `skillsSelection.rect` into a `3x3` grid (`i / columns`, `i % columns`) and initialises `SkillDisplay` items with `SkillDisplayMode.Select`.

In Curling (`CalculateScore`, `CurlingGame`):
- `CalculateScore.SortStones(List<StoneManager> allStones)` sorts stones by `(a.transform.position - centrePosition).sqrMagnitude`.
- `CalculateScore.Calculate(List<StoneManager> allStones)` returns `0` if `outerCircle == null`, `allStones == null`, `allStones.Count == 0`, or `!IsStoneInHouse(sortedStones[0])` (checking 2D X/Y distance against `outerCircle.bounds.extents.x + stoneRadius`), then counts consecutive stones in the house whose `teamId == WinningTeam(sortedStones[0])`.

In shared progression, input configuration, and Slalom:
- `MedalManager` (`DontDestroyOnLoad`) stores `Dictionary<string, MedalType> medals`, `GetMedal` defaults to `MedalType.Unranked`, `AwardMedal` skips lower-rank awards (`if (GetMedal(eventName) > medal) return;`), and `MainMenuController.RefreshMedals()` updates `MedalDisplay[]` badges (`"1"`, `"2"`, `"3"`, `"U"`).
- `InputMode` (`[System.Flags]`) defines `0..256` flags checked via `InputProfileData.supportedInputs.HasFlag(inputMode)` inside `GameConfigurationData`.
- `GatesPrefabManager` converts `location` to `(GateConnection)(1 << (location - 1))`, filters `gatesPrefabs` (`GateDefinition[]`) into `List<GateDefinition> matchedConnections` via `HasFlag`, computes `biasStrength = Mathf.Lerp(0.6f, 0.95f, Mathf.Abs(location - 7f) / 6f)` with boundary reversals at `>= 12` and `<= 2`, and sets Y rotation (`0f` or `180f`).

---

## Architecture

```text
RoutineManager: List<SkatingSkill> (<=6 skills, <2 dupes, <=maxDuration)
    └──▶ CalculateJudgesScores ──▶ Dictionary<JudgeData, float> + JudgeManager (Dictionary<JudgeScoreCategory, float>)

CalculateScore: List<StoneManager> ──▶ SortStones (sqrMagnitude) ──▶ IsStoneInHouse ──▶ consecutive winning-team count

MedalManager (Dictionary<string, MedalType>, DontDestroyOnLoad) ◀── AwardMedal / GetMedal ◀── MainMenuController
InputMode ([Flags] 0..256) + InputProfileData ──▶ PlayerController.Supports(InputMode)
GatesPrefabManager: location ──▶ (GateConnection)(1 << (location - 1)) ──▶ List<GateDefinition> ──▶ biasStrength + direction
SkillManager: 3x3 grid (i / columns, i % columns) ──▶ SkillDisplay + DifficultyColours.Colours[Difficulty]
```

---

## Student-Authored Evidence (LO3)

| Script | Purpose |
|---|---|
| `RoutineManager.cs`, `JudgeManager.cs`, `JudgeData.cs`, `SkatingSkill.cs`, `SkillCategoryValue.cs` | Routine collection caps, LINQ duplicate filtering, weighted judge, difficulty & bias scoring (`Dictionary<JudgeData, float>`, `Dictionary<JudgeScoreCategory, float>`) |
| `CalculateScore.cs` & `CurlingGame.cs` | Stone distance sorting (`sqrMagnitude`), 2D house radius + collider extent check, and consecutive team scoring |
| `MedalManager.cs`, `MedalType.cs`, `MedalThresholdsData.cs`, `EventResult.cs`, `MedalDisplay.cs`, `MainMenuController.cs` | Dictionary-backed non-regressing medal storage, rank ordering (`0`–`3`), threshold assets, and main menu badge updates |
| `InputMode.cs`, `InputProfileData.cs`, `GameConfigurationData.cs`, `GameFeedbackData.cs`, `MovementProfileData.cs` | `[System.Flags]` input bitmasks and `ScriptableObject` configuration assets |
| `GatesPrefabManager.cs`, `GateDefinition.cs`, `GateConnection.cs` | Bitmask location filtering into `List<GateDefinition>`, spawn biasing, Y rotation, and trigger event wiring |
| `SkillManager.cs`, `SkillDisplay.cs`, `SkillChoice.cs`, `Difficulty.cs`, `DifficultyColours.cs` | `3x3` skill grid layout, `Dictionary<Difficulty, Color32>` lookup, and `SetSizeWithCurrentAnchors` bar sizing |

---

## Programming Concepts

| Concept | Use |
|---|---|
| Collections, Dictionaries & LINQ | `List<SkatingSkill>`, `selectedSkills.Count(s => s == skill)`, `Dictionary<JudgeData, float>`, `Dictionary<JudgeScoreCategory, float>`, `List<StoneManager>`, `Dictionary<string, MedalType>`, `Dictionary<Difficulty, Color32>`, `List<GateDefinition>` |
| Scoring, Sorting & Thresholds | `CalculateJudgeScore`, `CalculateDifficultyScore`, `CalculateJudgeBias`, `List<T>.Sort` with `sqrMagnitude`, `Mathf.Lerp`, `Mathf.Clamp`, `Mathf.Clamp01`, `Random.Range`, `Random.value`, `Vector2.Distance <= 0.005f` |
| `[System.Flags]` & Bitwise Shifts | `GateConnection` (`1 << (location - 1)`, `.HasFlag(...)`), `InputMode` (`0..256`, `.HasFlag(...)`) |
| Grid & Anchor Arithmetic | `i / columns`, `i % columns`, `RectTransform.anchoredPosition`, `SetSizeWithCurrentAnchors` |
| EditMode Unit Testing | `InputProfileTests`, `MedalTests`, `MovementProfileTests` |

---

## Design Decisions & Known Limitations

### Data-Driven Scoring, Filtering & Non-Regressing Medals

Separating skill/judge configuration assets (`SkatingSkill`, `JudgeData`, `MedalThresholdsData`, `GateDefinition`) from scoring, sorting, and filtering logic keeps tuning data-driven, while `MedalManager.AwardMedal` prevents accidental rank downgrades during a session.

### Known Limitations to Address

- In `RoutineManager.ShowResults()`, if `successfulActions + failedActions == 0`, `float accuracy = (float)successfulActions / (successfulActions + failedActions);` produces `NaN`; `RemoveSkill()` does not remove or destroy the instantiated `SkillDisplay` entry in `skillChoices`; and `JudgeManager.GetWeighting(...)` reads `scoreWeightings[category]` without a `TryGetValue` guard.
- In `CalculateScore.Calculate()` and `CurlingGame.CalculateScore()` / `UpdateScoresAndTurn()`, `sortedStones[0]` is indexed without verifying `sortedStones.Count > 0`.
- `MedalManager` stores medals in memory for the current session only, without disk save/load across restarts.
- `GatesPrefabManager.CreateNewGateFromPrefab()` casts `(GateConnection)(1 << (location - 1))` without clamping `location` to `1..13`, leaves `GateDefinition.offsetAmount` unused, and assigns `gatesPrefabsSSS`–`SFS` fields that are not used in `Start()`.
- `SkillManager.Start()` loops `columns * rows` (`9`) and indexes `skills[i]` without checking `skills.Length` or null entries, and `xPadding`, `yPadding`, `positions`, `mainCamera`, and `Awake()` are unused.
- `InputProfileTests`, `MedalTests`, and `MovementProfileTests` test enum flags, enum ordering/equality, and math expressions directly rather than instantiating `MedalManager`, `PlayerController`, or `ScriptableObject` profiles.

---

## Testing Summary

| Test / Check | Status |
|---|---|
| `RoutineManager` routine caps, LINQ duplicate check & `CalculateJudgesScores` / `DisplayResults` | IMPLEMENTED / VERIFY EDGE CASES |
| `CalculateScore` sorting (`sqrMagnitude`), house radius check & team scoring | IMPLEMENTED / VERIFY EMPTY-LIST GUARD |
| `MedalManager` dictionary storage & non-regressing `AwardMedal` / `MainMenuController` display | IMPLEMENTED |
| `GatesPrefabManager` bitmask filtering, `List<GateDefinition>` selection & spawn biasing | IMPLEMENTED |
| `SkillManager` `3x3` grid layout, `SkillDisplay` bar sizing & `DifficultyColours.Colours` | IMPLEMENTED |
| `InputProfileTests`, `MedalTests` & `MovementProfileTests` | ADDED |

---

## AI Assistance

AI was used for:

- Discussing data structures, LINQ/dictionary usage, scoring formulas, bitmask flags, procedural biasing, and grid/layout patterns
- Reviewing edge cases, null-guard opportunities, and documentation formatting

The gameplay systems presented as LO3 evidence were implemented and tested by the student.