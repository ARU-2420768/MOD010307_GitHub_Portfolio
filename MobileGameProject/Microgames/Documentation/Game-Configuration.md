# Game Configuration and Data-Driven Profiles

## Overview

`MobileGameProject` uses `ScriptableObject` assets and enums to separate configuration data from microgame and controller code, alongside UI displays and procedural/skill data assets.

---

## Configuration ScriptableObjects & Enums

### `GameConfigurationData`
Menu: `Framework/Game Configuration`
- `gameName` (`string`)
- `description` (`string`)
- `inputProfile` (`InputProfileData`)
- `movementProfile` (`MovementProfileData`)
- `medalThresholds` (`MedalThresholdsData`)
- `gameFeedbackData` (`GameFeedbackData`)

### `InputProfileData` & `InputMode`
- `InputProfileData` (`Framework/Input Profile`): holds `supportedInputs` (`InputMode`)
- `InputMode` (`[System.Flags]`): `None = 0`, `Click = 1`, `DoubleClick = 2`, `Drag = 4`, `DragRelease = 8`, `TwoFingerDrag = 16`, `TwoFingerTap = 32`

### `MovementProfileData`
Menu: `Framework/Movement Profile`
- **Movement:** `maxSpeed` (`5f`), `acceleration` (`7f`), `deceleration` (`7f`), `useSmoothing` (`true`)
- **Bounds:** `minX`, `maxX`, `minY`, `maxY` (`float`)
- **Rotation:** `rotateWithMovement` (`bool`), `maxRotationAngle` (`float`), `rotationSpeed` (`float`)

### `GameFeedbackData`
Menu: `Framework/Game Feedback`
- `success` (`string`), `successColour` (`Color`), `failure` (`string`), `failureColour` (`Color`)

### `MedalThresholdsData` & `MedalType`
- `MedalThresholdsData` (`MicrogameCourse.ProgressionFramework`, `Framework/Medal Thresholds`): `bronze`, `silver`, `gold` (`int`)
- `MedalType` (`MicrogameCourse.ProgressionFramework`): `Unranked = 0`, `Bronze = 1`, `Silver = 2`, `Gold = 3`

### Slalom & Ice Skating Data Assets
- `GateDefinition` (`Framework/Slalom/GateDefinition`): `prefab` (`GameObject`), `allowedLocations` (`GateConnection`), `nextOffset` (`int`, `[Range(-4, 4)]`), `offsetAmount` (`float`)
- `GateConnection` (`[System.Flags]`): `None = 0`, `Position1 = 1` through `Position13 = 4096`
- `SkatingSkill` (`Framework/IceDancing/SkatingSkill`): `skillName` (`string`), `skillDifficulty` (`Difficulty`), `jumpSkill`, `spinSkill`, `twistSkill`, `artisticSkill` (`float`)
- `Difficulty` & `DifficultyColours`: `Easy = 1` (green), `Intermediate = 2` (blue), `Advanced = 3` (red), `Expert = 4` (black)

---

## Runtime Consumers

- **`PlayerController`:** Requires `session != null && session.isTimerStarted` and `Pointer.current != null` in `Update()`, lerps X and Y toward camera-plane world pointer coordinates using `movement.acceleration * Time.deltaTime`, clamps around `originalPosition` using `minX`/`maxX` and `minY`/`maxY`, checks `gameConfigData.inputProfile.supportedInputs.HasFlag(inputMode)` via `Supports(...)`, and calls `game?.OnPointerPressed()` on click (`Pointer.current.press.wasPressedThisFrame`).
- **`GameInformationDisplay`:** Sets `gameHeadingText.text = gameConfig.gameName` and `gameReadyText.text = gameConfig.description` on `Start()`, and exposes `SuccessFeedback()` (`feedbackText.text = gameConfig.gameFeedbackData.success`) and `FailureFeedback()` (`feedbackText.text = gameConfig.gameFeedbackData.failure`).
- **`GatesPrefabManager` & `SlalomGame`:** `GatesPrefabManager` spawns two initial `gatesPrefabsSSS` gates and 30 procedural gates using `GateDefinition` assets, `(GateConnection)(1 << (location - 1))` flag matching, dynamic directional bias (`Mathf.Lerp(0.6f, 0.95f, Mathf.Abs(location - 7f) / 6f)` and edge reversals at `location >= 12` or `location <= 2`), Y rotation (`0f` or `180f`), and `GateSuccess` / `SlowdownTriggerManager` event listener wiring. `SlalomGame` reads `gameConfig.medalThresholds`, handles `GateTriggered` (`GatePassed` / `GateMissed`) and `SlowdownTriggered` (`Piste` / `OffPiste` with `Handheld.Vibrate()` coroutine), checks `score > gameConfig.medalThresholds.gold` in `CheckForCompletion()`, and awards medals/outcomes in `End()`.
- **`SkillManager`:** Instantiates a 3x3 grid of `skillPrefab` items under `skillsSelection`, positions each cell using `skillsSelection.rect`, applies `DifficultyColours.Colours[skills[i].skillDifficulty]` to the `Image`, sizes `Jump`, `Spin`, `Twist`, and `Artistic` bars under `Background`, and sets `SkillName` text.

---

## Current Gaps & Caveats

- `PlayerController` does not null-check `gameConfigData`, `gameConfigData.movementProfile`, or `mainCamera` in `HandleMovement()`, and does not yet use `maxSpeed`, `deceleration`, `useSmoothing`, or rotation fields (`rotateWithMovement`, `maxRotationAngle`, `rotationSpeed`), while double-click, drag, drag-release, two-finger tap, and two-finger drag handlers are empty stubs.
- `GameInformationDisplay` does not null-check `gameConfig`, `gameConfig.gameFeedbackData`, or `feedbackText`, and `SuccessFeedback()` / `FailureFeedback()` do not apply `successColour` or `failureColour`.
- `SlalomGame.Awake()` assigns `thresholds = gameConfig.medalThresholds` without a null check on `gameConfig`, and `CheckForCompletion()` uses strict `>` (`score > gameConfig.medalThresholds.gold`) rather than `>=`.
- `GatesPrefabManager` does not null-check `game`, `playArea`, `selectedGate`, or `selectedGate.prefab`, and `(GateConnection)(1 << (location - 1))` can shift out of range when `location` is outside `1..13`.
- `SkillManager` assumes `skills` has at least 9 elements (`columns * rows`), `skillsSelection` is non-null, and child names (`Background`, `Background/Jump`, `SkillName`) exist on `skillPrefab`, while `Awake()` and `mainCamera` / `positions` / `xPadding` / `yPadding` are unused.
