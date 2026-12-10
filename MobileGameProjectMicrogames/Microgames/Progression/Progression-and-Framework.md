# Progression Framework & Shooting Prototype

## Overview

This document covers the progression and medal system introduced in `featureProgression`, how it connects with `MicrogameBehaviour`, `MicrogameSession`, and `SceneNavigator`, the data-driven game configuration and UI/input framework added in `featureGameConfiguration`, and the initial `ShootingGame` microgame script.

---

## Progression & Medal System

### Key Components

- **`MedalType`** (`Assets/Scripts/Framework/Progression/MedalType.cs`): Enum defining `Unranked = 0`, `Bronze = 1`, `Silver = 2`, and `Gold = 3`.
- **`EventResult`** (`Assets/Scripts/Framework/Progression/EventResult.cs`): Serializable class storing `EventName` and `Medal`.
- **`MedalDisplay`** (`Assets/Scripts/Framework/Progression/MedalDisplay.cs`): Serializable class pairing `eventName`, `medalImage` (`Image`), and `medalText` (`TextMeshProUGUI`).
- **`MedalThresholdsData`** (`Assets/Scripts/Framework/Progression/MedalThresholdsData.cs`): `ScriptableObject` (`[CreateAssetMenu(menuName = "Framework/Medal Thresholds")]`) storing `bronze`, `silver`, and `gold` integer thresholds so thresholds can be adjusted in Unity assets without changing code.
- **`MedalManager`** (`Assets/Scripts/Framework/Progression/MedalManager.cs`): Persistent singleton (`DontDestroyOnLoad`) using a `Dictionary<string, MedalType>` keyed by event name. `AwardMedal` prevents downgrading an existing medal (`if (GetMedal(eventName) > medal) return;`), and `GetMedal` uses `TryGetValue`, returning `MedalType.Unranked` if no entry exists.
- **`MainMenuController`** (`Assets/Scripts/MicroGames/MainMenu/MainMenuController.cs`): Loops over `MedalDisplay[]` in `Start()` and updates `medalImage` colours and `medalText` labels (`1`, `2`, `3`, or `U`) based on `MedalManager.Instance.GetMedal(...)`.

### Current Limitations & Future Work

- **Session-only state:** Medals are stored in memory (`Dictionary`) for the current run rather than persisted across app restarts.
- **Scene initialisation order:** `MainMenuController`, `SlalomGame`, and `ShootingGame` assume `MedalManager.Instance` exists when accessed, and `CalculateMedal()` does not null-check `thresholds`.

---

## Game Configuration & UI (`featureGameConfiguration`)

- **`GameConfigurationData`** (`Assets/Scripts/Framework/Game Configuration/GameConfigurationData.cs`): `ScriptableObject` (`[CreateAssetMenu(menuName = "Framework/Game Configuration")]`) grouping `gameName`, `description`, `inputProfile` (`InputProfileData`), `movementProfile` (`MovementProfileData`), and `medalThresholds` (`MedalThresholdsData`).
- **`MovementProfileData`** (`Assets/Scripts/Framework/Movement/MovementProfileData.cs`): `ScriptableObject` (`[CreateAssetMenu(menuName = "Framework/Movement Profile")]`) defining `maxSpeed`, `acceleration`, `deceleration`, `useSmoothing`, `minX`, `maxX`, `minY`, and `maxY`.
- **`InputProfileData` & `InputMode`** (`Assets/Scripts/Framework/Input/InputProfileData.cs`, `Assets/Scripts/Framework/Input/InputMode.cs`): `ScriptableObject` holding `[System.Flags]` `InputMode` (`None`, `Click`, `DoubleClick`, `Drag`, `DragRelease`, `TwoFingerDrag`, `TwoFingerTap`).
- **`GameInformationDisplay`** (`Assets/Scripts/Framework/UI/GameInformationDisplay.cs`): Reads `gameConfig` (`GameConfigurationData`) in `Start()` to populate `gameHeadingText` (`gameName`) and `gameReadyText` (`description`).

---

## Framework Input Hook (`OnPointerPressed`)

- `MicrogameBehaviour` defines `public virtual void OnPointerPressed() { }`.
- In `featureProgression`, `PlayerController` checks `Pointer.current.press.wasPressedThisFrame` during active play and calls `game.OnPointerPressed()`.
- In `featureGameConfiguration`, `PlayerController1` (`MicrogameCourse.Framework.PlayerController1`) checks `session == null || !session.isTimerStarted` and `Pointer.current == null` in `Update()`, moves smoothly with `Mathf.Lerp` toward pointer world X/Y clamped to `minX`/`maxX`/`minY`/`maxY` around `originalPosition` from `gameConfigData.movementProfile`, and gates `HandleClick()` via `Supports(InputMode.Click)` (`HasFlag`) before calling `game?.OnPointerPressed()`.
- **Caveat:** Ensure `game` and `gameConfigData` / `movementProfile` are assigned in the Inspector (or null-checked) before running in play mode, and note that `deceleration`, `useSmoothing`, and non-click `InputMode` handlers (`HandleDoubleClick`, `HandleDrag`, `HandleDragAndRelease`, `HandleTwoFingerTap`, `HandleTwoFingerDrag`) are currently stubbed or unused.

---

## Initial `ShootingGame` Script

`ShootingGame.cs` (`Assets/Scripts/MicroGames/Shooting/ShootingGame.cs`) extends `MicrogameBehaviour` and integrates `MedalThresholdsData` and `MedalManager`.

### Current State & Next Steps

- Currently sets `score = 5` in `Awake()`, updates progress/feedback text in `ShotFired()`, and awards a medal + calls `Win()` inside `CheckForCompletion()` (logging a warning if `MedalManager.Instance` is null).
- Next steps are to implement core gameplay mechanics, reset state on start/replay, and add null checks for `thresholds`.
