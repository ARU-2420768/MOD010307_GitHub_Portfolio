# Game Configuration Framework

## Overview

This document describes the data-driven configuration, input profiles, movement profiles, UI information display, and player controller updates introduced in `featureGameConfiguration` within `MobileGameProject`.

---

## Configuration Data Assets (`ScriptableObject`)

### `GameConfigurationData`

- **Path:** `Assets/Scripts/Framework/Game Configuration/GameConfigurationData.cs`
- **Menu:** `Framework/Game Configuration`
- **Fields:**
  - `gameName` (`string`): Display title for the microgame.
  - `description` (`string`): Summary or ready-screen instructions for the microgame.
  - `inputProfile` (`InputProfileData`): Reference to an input profile asset.
  - `movementProfile` (`MovementProfileData`): Reference to a movement profile asset.
  - `medalThresholds` (`MedalThresholdsData`): Reference to a medal threshold asset (`MicrogameCourse.ProgressionFramework`).

### `MovementProfileData`

- **Path:** `Assets/Scripts/Framework/Movement/MovementProfileData.cs`
- **Menu:** `Framework/Movement Profile`
- **Fields:**
  - `maxSpeed` (`float`, default `5f`)
  - `acceleration` (`float`, default `7f`)
  - `deceleration` (`float`, default `7f`)
  - `useSmoothing` (`bool`, default `true`)
  - `minX`, `maxX`, `minY`, `maxY` (`float`): Clamped movement bounds relative to `originalPosition`.

### `InputProfileData` & `InputMode`

- **Paths:**
  - `Assets/Scripts/Framework/Input/InputProfileData.cs` (`[CreateAssetMenu(menuName = "Framework/Input Profile")]`)
  - `Assets/Scripts/Framework/Input/InputMode.cs` (`[System.Flags]`)
- **Fields & Flags:**
  - `InputProfileData.supportedInputs` (`InputMode`): Bitmask supporting `None = 0`, `Click = 1`, `DoubleClick = 2`, `Drag = 4`, `DragRelease = 8`, `TwoFingerDrag = 16`, and `TwoFingerTap = 32`.

---

## UI & Player Controller Integration

### `GameInformationDisplay`

- **Path:** `Assets/Scripts/Framework/UI/GameInformationDisplay.cs` (`MicrogameCourse.Framework.UI`)
- **Behaviour:** In `Start()`, reads `gameConfig` (`GameConfigurationData`) and assigns `gameConfig.gameName` to `gameHeadingText.text` and `gameConfig.description` to `gameReadyText.text`.

### `PlayerController1`

- **Path:** `Assets/Scripts/Framework/Player Controller/PlayerController1.cs` (`MicrogameCourse.Framework`)
- **Behaviour:**
  - Caches `MicrogameSession`, `Camera.main`, and `originalPosition` in `Awake()`.
  - In `Update()`, returns early if `session == null || !session.isTimerStarted` or `Pointer.current == null`, then runs `HandleMovement()` and input mode handlers gated by `Supports(InputMode)` (`HasFlag`).
  - `HandleMovement()` converts pointer screen coordinates to world space via `mainCamera.ScreenToWorldPoint(...)`, interpolates X and Y using `Mathf.Lerp(..., movement.acceleration * Time.deltaTime)`, and clamps X/Y within `[originalPosition + min/max]`.
  - `HandleClick()` checks `Supports(InputMode.Click)` and, when `Pointer.current.press.wasPressedThisFrame` is true, invokes `game?.OnPointerPressed()`.

---

## Stubbed / Early Prototype Scripts in Branch

- `PlayerAnalytics.cs` (`Assets/Scripts/Analytics/PlayerAnalytics.cs`): Initial async `UnityServices.InitializeAsync()` setup and `SendPlayerStartEvent(int level)` recording a `"pong_start"` custom event.
- `ConsentManager.cs` (`Assets/Scripts/ConsentManager/ConsentManager.cs`), `GameManager.cs` (`Assets/Scripts/GameManager.cs`), and `Utility.cs` (`Assets/Scripts/Utility/Utility.cs`): Empty `MonoBehaviour` skeletons (`Start()` and `Update()`).

---

## Known Limitations & Follow-Up

- `PlayerController1.HandleMovement()` accesses `gameConfigData.movementProfile` and `mainCamera` without null checks, and `HandleClick()` logs `"Click"` every frame while `InputMode.Click` is enabled rather than only on press.
- `deceleration` and `useSmoothing` on `MovementProfileData`, as well as `HandleDoubleClick()`, `HandleDrag()`, `HandleDragAndRelease()`, `HandleTwoFingerTap()`, and `HandleTwoFingerDrag()`, are not yet implemented.
- `GameInformationDisplay.Start()` does not null-check `gameConfig`, `gameHeadingText`, or `gameReadyText`.
