# Timing, State and Logic

## Game Title

Shooting (initial prototype in `featureProgression`) and Ice Skating (`IceSkatingGame`, `SkillManager`, `SkatingSkill`, `Difficulty`, `DifficultyColours`, and `GradingFrameController` in `featureIceSkatingGame`)

## Overview

This microgame area covers reaction-based gameplay, game state/progression hooks, skill configuration/UI layout, and feedback display within the shared microgame framework.

**Primary Technical Area:** Timing, State and Logic

**Key Concepts:**

- Microgame Lifecycle (`MicrogameBehaviour`, `MicrogameSession`, `Begin()`, `OnPointerPressed()`, `Win()`)
- Progression & Medal Evaluation (`MedalThresholdsData`, `MedalType`, `MedalManager`, `CalculateMedal()`, `CheckForCompletion()`)
- Data-Driven Skill Assets & Enum/Dictionary Lookup (`SkatingSkill`, `Difficulty`, `DifficultyColours`)
- Dynamic UI Grid Generation & Sizing (`SkillManager`, `RectTransform`, `SetSizeWithCurrentAnchors`, `TextMeshProUGUI`)
- Configured Feedback & Scene Navigation (`GameFeedbackData`, `GameConfigurationData`, `GameInformationDisplay`, `SceneNavigator.OpenIceSkatingGame()`)

---

## How It Works

In `featureProgression`, `ShootingGame` (`MicrogameCourse.Microgames.ShootingGame`) extends `MicrogameBehaviour`, initializes `score = 5` in `Awake()`, listens to `OnPointerPressed()` to call `ShotFired()`, updates feedback and progress text, evaluates `score` against `MedalThresholdsData` (`gold`, `silver`, `bronze`) via `CalculateMedal()`, awards medals through `MedalManager.Instance.AwardMedal(gameName, medal)`, and calls `Win()` in `CheckForCompletion()`, while `SceneNavigator` exposes `OpenShootingGame()` for `"Shooting"`.

In `featureIceSkatingGame`, `IceSkatingGame` (`MicrogameCourse.Microgames.IceSkatingGame`) provides an initial Ice Skating microgame class inheriting from `MicrogameBehaviour` with `OnPointerPressed()` / `ShotFired()`, `CalculateMedal()`, `CheckForCompletion()`, `ShowFeedback()`, and `UpdateProgress()`, paired with `SceneNavigator.OpenIceSkatingGame()` loading `"IceSkating"` (`IceSkatingScene`) and a starter `GradingFrameController` skeleton.

Also in `featureIceSkatingGame`, `SkatingSkill` (`ScriptableObject`) stores `skillName`, `skillDifficulty` (`Difficulty` enum: `Easy = 1`, `Intermediate = 2`, `Advanced = 3`, `Expert = 4`), and `jumpSkill`, `spinSkill`, `twistSkill`, and `artisticSkill` values. `DifficultyColours.Colours` maps `Difficulty` entries to `Color32` values in a static `Dictionary<Difficulty, Color32>`, and `SkillManager.Start()` instantiates a `3x3` grid of `skillPrefab` items inside `skillsSelection`, applies `DifficultyColours.Colours[skills[i].skillDifficulty]`, sizes child bars (`Background/Jump`, `Background/Spin`, `Background/Twist`, `Background/Artistic`) via `SetSizeWithCurrentAnchors`, and sets `SkillName` text. `GameFeedbackData` (`ScriptableObject`) adds `success`, `successColour`, `failure`, and `failureColour` on `GameConfigurationData.gameFeedbackData`, and `GameInformationDisplay` exposes `SuccessFeedback()` and `FailureFeedback()`.

---

## Architecture

```text
SceneNavigator (OpenShootingGame / OpenIceSkatingGame)
    │
    ▼
MicrogameSession (Ready / Playing / Result Phases & Countdown)
    │
    ├──▶ ShootingGame / IceSkatingGame (OnPointerPressed -> ShotFired -> CalculateMedal -> AwardMedal -> Win)
    ├──▶ SkillManager + SkatingSkill + Difficulty + DifficultyColours (3x3 Grid & Skill Bar UI)
    └──▶ GameInformationDisplay + GameConfigurationData + GameFeedbackData (Heading, Description & Feedback UI)
