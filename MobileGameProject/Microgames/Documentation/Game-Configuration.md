# Game Configuration and Profiles

## Overview

`MobileGameProject` (Unity 6.3, C#) uses `ScriptableObject` assets and `[System.Flags]` enums to separate microgame configuration, input capabilities, movement parameters, feedback strings/colours, and medal thresholds from scene logic and UI presentation across `SlalomGame`, `ShootingGame`, `IceSkatingGame`, `CurlingGame`, `WindManager`, `PlayerController`, and `GameInformationDisplay`.

---

## Configuration & Profile Types

### `GameConfigurationData` (`Framework/Game Configuration`)
- `gameName` (`string`): Display title of the microgame.
- `description` (`string`): Short instructions or summary shown on the ready/info UI.
- `inputProfile` (`InputProfileData`): Allowed input modes for the microgame.
- `movementProfile` (`MovementProfileData`): Movement speed, smoothing, bounds, and rotation settings.
- `medalThresholds` (`MedalThresholdsData`): Score thresholds (`bronze`, `silver`, `gold`) for medal evaluation.
- `gameFeedbackData` (`GameFeedbackData`): Configured success and failure text and colours.

### `InputMode` & `InputProfileData` (`Framework/Input Profile`)
- **`InputMode` (`[System.Flags]`):** `None = 0`, `Click = 1`, `DoubleClick = 2`, `Drag = 4`, `DragRelease = 8`, `TwoFingerDrag = 16`, `TwoFingerTap = 32`, `DirectionalButtons = 64`, `ButtonTap = 128`, `PointerMovement = 256`.
- **`InputProfileData`:** Stores `supportedInputs` (`InputMode`), checked via `Supports(InputMode)` (`gameConfigData != null && gameConfigData.inputProfile != null && gameConfigData.inputProfile.supportedInputs.HasFlag(inputMode)`) in `PlayerController`.

### `MovementProfileData` (`Framework/Movement Profile`)
- **Movement:** `maxSpeed` (`5f`), `acceleration` (`7f`), `deceleration` (`7f`), `useSmoothing` (`true`).
- **Bounds:** `minX`, `maxX`, `minY`, `maxY` (applied relative to `originalPosition` in `PlayerController` and used alongside `displayRenderer.bounds` in `WindManager`).
- **Rotation:** `rotateWithMovement` (`bool`), `maxRotationAngle` (`float`), `rotationSpeed` (`float`).

### `GameFeedbackData` (`Framework/Game Feedback`) & `GameInformationDisplay`
- **`GameFeedbackData`:** Stores `success` (`string`), `successColour` (`Color`), `failure` (`string`), and `failureColour` (`Color`).
- **`GameInformationDisplay` (`MicrogameCourse.Framework.UI`):** Assigns `gameHeadingText` (`gameConfig.gameName`) and `gameReadyText` (`gameConfig.description`) in `Start()`, and updates `feedbackText.text` in `SuccessFeedback()` and `FailureFeedback()` from `gameConfig.gameFeedbackData`.

### `MedalThresholdsData` (`Framework/Medal Thresholds`)
- Stores integer `bronze`, `silver`, and `gold` values used by `CalculateMedal()` in `SlalomGame`, `ShootingGame`, `IceSkatingGame`, and `CurlingGame`.

---

## Known Configuration & UI Limitations

- `GameInformationDisplay.Start()` accesses `gameConfig` and UI text fields without null checks, and `SuccessFeedback()` / `FailureFeedback()` update `feedbackText.text` from `gameConfig.gameFeedbackData` without applying `successColour` / `failureColour` or null-checking `feedbackText`, `gameConfig`, or `gameConfig.gameFeedbackData`.
- `PlayerController` accesses `gameConfigData.movementProfile` without null checks in `HandlePointerMovement()` and `HandleMovement()`, and does not yet apply `deceleration`, `useSmoothing`, `rotateWithMovement`, `maxRotationAngle`, or `rotationSpeed` from `MovementProfileData`.
- `WindManager.HandleMovement()` reads `gameConfigData.movementProfile` without null checks on `gameConfigData` or `movementProfile`.
- `SlalomGame.Awake()`, `ShootingGame.Awake()`, `IceSkatingGame.Awake()`, and `CurlingGame.Awake()` read `gameConfig.medalThresholds` without checking `gameConfig != null`.