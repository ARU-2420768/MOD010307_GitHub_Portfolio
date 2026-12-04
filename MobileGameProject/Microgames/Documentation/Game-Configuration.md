# Game Configuration and Input Profiles

## Overview

This document describes the data-driven configuration assets, bitwise input mode flags, and UI/controller components used across `MobileGameProject` (Unity 6.3, C#)[cite: 1, 2].

---

## Configuration Assets (`ScriptableObject`)

### `GameConfigurationData`

Created via `[CreateAssetMenu(menuName = "Framework/Game Configuration")]` in `GameConfigurationData.cs` to group per-game metadata and profile/feedback references[cite: 1, 2].

| Field | Type | Purpose |
|---|---|---|
| `gameName` | `string` | Configured display name for the game[cite: 1, 2] |
| `description` | `string` | Configured instructions/description text for the game[cite: 1, 2] |
| `inputProfile` | `InputProfileData` | Reference to supported input modes[cite: 1, 2] |
| `movementProfile` | `MovementProfileData` | Reference to movement speed, smoothing, and bounds settings[cite: 1, 2] |
| `medalThresholds` | `MedalThresholdsData` | Reference to Bronze, Silver, and Gold score thresholds[cite: 1, 2] |
| `gameFeedbackData` | `GameFeedbackData` | Reference to configured success and failure feedback text and colours (added in `featureIceSkatingGame`)[cite: 2] |

### `GameFeedbackData`

Created via `[CreateAssetMenu(menuName = "Framework/Game Feedback")]` in `GameFeedbackData.cs` (`featureIceSkatingGame`) to store configurable outcome feedback messages and colours[cite: 2].

| Field | Type | Purpose |
|---|---|---|
| `success` | `string` | Success feedback message[cite: 2] |
| `successColour` | `Color` | Colour associated with success feedback[cite: 2] |
| `failure` | `string` | Failure feedback message[cite: 2] |
| `failureColour` | `Color` | Colour associated with failure feedback[cite: 2] |

### `InputProfileData` & `InputMode`

`InputProfileData` (`[CreateAssetMenu(menuName = "Framework/Input Profile")]`) wraps `public InputMode supportedInputs`[cite: 1, 2].

`InputMode` is a `[System.Flags]` enum defining selectable input capabilities:

* `None = 0`
* `Click = 1`
* `DoubleClick = 2`
* `Drag = 4`
* `DragRelease = 8`
* `TwoFingerDrag = 16`
* `TwoFingerTap = 32`[cite: 1, 2]

### `MovementProfileData`

Created via `[CreateAssetMenu(menuName = "Framework/Movement Profile")]` in `MovementProfileData.cs` to define movement parameters and bounds[cite: 1, 2].

| Field | Type | Default / Purpose |
|---|---|---|
| `maxSpeed` | `float` | `5f` maximum speed setting[cite: 1, 2] |
| `acceleration` | `float` | `7f` acceleration / lerp rate[cite: 1, 2] |
| `deceleration` | `float` | `7f` deceleration setting[cite: 1, 2] |
| `useSmoothing` | `bool` | `true` smoothing flag[cite: 1, 2] |
| `minX` | `float` | Minimum X offset relative to `originalPosition.x`[cite: 1, 2] |
| `maxX` | `float` | Maximum X offset relative to `originalPosition.x`[cite: 1, 2] |
| `minY` | `float` | Minimum Y offset relative to `originalPosition.y`[cite: 1, 2] |
| `maxY` | `float` | Maximum Y offset relative to `originalPosition.y`[cite: 1, 2] |

---

## UI and Controller Integration

### `GameInformationDisplay` (`MicrogameCourse.Framework.UI`)

* On `Start()`, sets `gameHeadingText.text` from `gameConfig.gameName` and `gameReadyText.text` from `gameConfig.description`[cite: 1, 2].
* In `featureIceSkatingGame`, adds `[SerializeField] private TextMeshProUGUI feedbackText` along with `SuccessFeedback()` (setting `feedbackText.text = gameConfig.gameFeedbackData.success`) and `FailureFeedback()` (setting `feedbackText.text = gameConfig.gameFeedbackData.failure`)[cite: 2].

### `PlayerController` (`MicrogameCourse.Framework`)

* Reads `gameConfigData` (`GameConfigurationData`), caches `MicrogameSession`, `Camera.main`, and `originalPosition` in `Awake()`, and runs during `Update()` when `session != null && session.isTimerStarted` and `Pointer.current != null`[cite: 1, 2].
* `HandleMovement()` converts `Pointer.current.position.ReadValue()` via `mainCamera.ScreenToWorldPoint(...)`, interpolates X and Y using `Mathf.Lerp` with `movement.acceleration * Time.deltaTime`, and clamps X and Y around `originalPosition` (`originalPosition.x + movement.minX..maxX`, `originalPosition.y + movement.minY..maxY`)[cite: 1, 2].
* `Supports(InputMode inputMode)` checks `gameConfigData != null && gameConfigData.inputProfile != null && gameConfigData.inputProfile.supportedInputs.HasFlag(inputMode)`[cite: 1, 2].
* `HandleClick()` forwards `Pointer.current.press.wasPressedThisFrame` via `game?.OnPointerPressed()` when `InputMode.Click` is supported; additional mode handlers (`HandleDoubleClick`, `HandleDrag`, `HandleDragAndRelease`, `HandleTwoFingerTap`, `HandleTwoFingerDrag`) currently check `Supports(...)` and return[cite: 1, 2].

---

## Known Limitations & Follow-Up Items

* `GameInformationDisplay.Start()` does not null-check `gameConfig`, `gameHeadingText`, or `gameReadyText`, and `SuccessFeedback()` / `FailureFeedback()` do not null-check `feedbackText`, `gameConfig`, or `gameConfig.gameFeedbackData`, nor apply `successColour` / `failureColour`[cite: 1, 2].
* `PlayerController.HandleMovement()` accesses `gameConfigData.movementProfile` and `mainCamera` without null checks, and `MovementProfileData.deceleration` and `useSmoothing` are not yet applied in `HandleMovement()`[cite: 1, 2].
* Non-click input mode methods in `PlayerController` (`HandleDoubleClick`, `HandleDrag`, `HandleDragAndRelease`, `HandleTwoFingerTap`, `HandleTwoFingerDrag`) are currently stubbed[cite: 1, 2].
