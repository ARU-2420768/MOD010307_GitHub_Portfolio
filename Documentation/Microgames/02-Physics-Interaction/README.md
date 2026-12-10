# Microgame: Shooting

## Concept
Shooting is a fast-paced microgame in which the player aims and fires at targets within the session window to build score and reach medal thresholds.

## Player Action
The player should calibrate the rifle scope using the target turrets (WindManager - InputButtonController)
The player then aims and triggers shots (via pointer/click, drag, or supported controls) to hit targets before the session ends.

## Success / Failure
**Success condition:** Hitting targets accumulates score within the session window and reaches or exceeds medal score thresholds on completion.  
**Failure condition:** Missing targets or ending the session below the target/medal score threshold results in lower or failed completion feedback.

## Location in Project
- **Scene:** `MobileGameProject/Assets/Scenes/Shooting`
- **Scripts:** `MobileGameProject/Assets/Scripts/MicroGames/Shooting`
- **Shared Framework:** `MobileGameProject/Assets/Scripts/Framework`


## Main Programming Focus
This microgame primarily demonstrates:
- A universal button control system using pointer down / pointer up events and enum-driven button roles
- Aiming, pointer/click/drag input routing via `PlayerController` and `[System.Flags]` `InputMode` profiles
- Target state tracking (`Target`, `TargetState` enum) to prevent duplicate scoring on a single target
- Wind compensation and scope turret calibration (`WindManager`) paired with camera zoom mechanics (`ZoomCameraManager`)
- Raycasting / hit detection, score updates, and session/progression integration (`MicrogameSession`, `MicrogameBehaviour`, `MedalManager`, `MedalThresholdsData`, `MedalDisplay`, `MainMenuController`)


## Student-Authored Programming

| Script / File | Main Purpose |
|---|---|
| [ShootingGame.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/Shooting/ShootingGame.cs) | Manages shooting gameplay loop, calibration state, raycast aiming/shooting, scoring, and medal evaluation |
| [Target.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/Shooting/Target.cs) | Tracks target state to prevent duplicate scoring on the same target |
| [WindManager.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/Shooting/WindManager.cs) | Handles wind adjustment, scope turret calibration, and shot offset logic |
| [ZoomCameraManager.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/Shooting/Camera/ZoomCameraManager.cs) | Manages scope zoom camera anchoring, framing, wobble/shake coroutine, and secondary camera setup |
| [TargetState.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/Shooting/Enum/TargetState.cs) | Defines target state enum values |
| [PlayerController.cs](../../../MobileGameProject/Assets/Scripts/Framework/Player%20Controller/PlayerController.cs) & [InputButtonController.cs](../../../MobileGameProject/Assets/Scripts/Framework/Input/InputButtonController.cs) | Routes pointer, drag-release, two-finger, and touch button inputs with `MovementProfileData` bounds clamping and interpolation |
|[MedalManager.cs](../../../MobileGameProject/Assets/Scripts/Framework/Progression/MedalManager.cs) [MedalThresholdsData.cs](../../../MobileGameProject/Assets/Scripts/Framework/Progression/MedalThresholdsData.cs)[MedalType.cs](../../../MobileGameProject/Assets/Scripts/Framework/Progression/MedalType.cs) [EventResult.cs](../../../MobileGameProject/Assets/Scripts/Framework/Progression/EventResult.cs) & [MedalDisplay.cs](../../../MobileGameProject/Assets/Scripts/Framework/Progression/MedalDisplay.cs) | Persists best medals per microgame across gameplay, stores configurable medal thresholds (`ScriptableObject`), defines medal tiers, records event results, and updates medal UI displays |
| [MainMenuController.cs](../../../MobileGameProject/Assets/Scripts/MicroGames/MainMenu/MainMenuController.cs) | Queries `MedalManager` when the main menu loads and refreshes `MedalDisplay` badges across microgames |
| [MicrogameSession.cs](../../../MobileGameProject/Assets/Scripts/Framework/Core/MicrogameSession.cs) | Adds countdown/timer state (`isTimerStarted`) to the microgame session flow |



## How the Programming Works

- **Zoom camera anchoring & decoupling (`ZoomCameraManager.cs`):** A secondary camera anchors to the aim target transform so zoom framing stays decoupled from target logic
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/87efabdce8285d84992c9a02334aa892a0d6bc48/MobileGameProject/Assets/Scripts/MicroGames/Shooting/Camera/ZoomCameraManager.cs#L7
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/87efabdce8285d84992c9a02334aa892a0d6bc48/MobileGameProject/Assets/Scripts/MicroGames/Shooting/Camera/ZoomCameraManager.cs#L22-L46
- **Camera wobble & coroutine shake (`ZoomCameraManager.cs`):** Computes a wobble offset and applies it across frames via a coroutine/enumerator
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/87efabdce8285d84992c9a02334aa892a0d6bc48/MobileGameProject/Assets/Scripts/MicroGames/Shooting/Camera/ZoomCameraManager.cs#L35-L42
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/87efabdce8285d84992c9a02334aa892a0d6bc48/MobileGameProject/Assets/Scripts/MicroGames/Shooting/Camera/ZoomCameraManager.cs#L48-L71
- **Turret & arena separation (`WindManager.cs` & `ZoomCameraManager.cs`):** Keeps wind calibration and scope zoom logic separated from the main shooting loop in `ShootingGame.cs` while `ShootingGame.cs` coordinates aiming, hits, scoring, and session completion.
- **Enum-driven button configuration & press dispatch (`InputButtonController.cs`):** Uses an `enum` to assign each UI button a control role in the Inspector and dispatches matching actions to `PlayerController` on press
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/a759ddc0350cded73fca1bdd1022980fbe200505/MobileGameProject/Assets/Scripts/Framework/Input/InputButtonController.cs#L8-L16
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/a759ddc0350cded73fca1bdd1022980fbe200505/MobileGameProject/Assets/Scripts/Framework/Input/InputButtonController.cs#L22-L46
- **Movement stop on pointer release (`InputButtonController.cs`):** Stops active movement when the player releases a movement button so movement does not continue unintentionally
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/a759ddc0350cded73fca1bdd1022980fbe200505/MobileGameProject/Assets/Scripts/Framework/Input/InputButtonController.cs#L48-L59
- **Calibration target routing & marker checks (`PlayerController.cs` & `WindManager.cs`):** Checks input support and routes matching calibration actions/markers to move the calibration marker rather than standard player movement, checking calibration marker positions in `WindManager`
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/87efabdce8285d84992c9a02334aa892a0d6bc48/MobileGameProject/Assets/Scripts/Framework/Player%20Controller/PlayerController.cs#L363-L366
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/87efabdce8285d84992c9a02334aa892a0d6bc48/MobileGameProject/Assets/Scripts/MicroGames/Shooting/WindManager.cs#L101-L107
- **Target state & hit scoring (`Target.cs` & `TargetState.cs`):** An uncalibrated scope offsets the shot raycast so it misses; hitting an open target increments the score and transitions its `TargetState` to closed so it cannot be double-counted
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/59dfdc6f5ef2f8777c5fe99e2ddb64c05595cdee/MobileGameProject/Assets/Scripts/MicroGames/Shooting/Target.cs#L7-L14
- **Session & progression integration:** Hooks into `MicrogameSession` / `MicrogameBehaviour` for active play state and sends final scores to `MedalManager` using `MedalThresholdsData` so best medals persist without regression on lower replays.

## Development Decisions
- **Secondary zoom camera anchored to target transform:** Anchoring the secondary camera to the target transform decouples zoom camera framing from direct target coupling.
- **Culling mask & tagging for zoom display isolation:** Used a culling mask and layer/tag filtering on the zoom camera so unwanted screen-space or UI elements do not appear inside the zoomed view.
- **`LateUpdate()` for zoom camera updates:** Runs zoom camera updates in `LateUpdate()` after `Update()` and `FixedUpdate()` complete so movement and physics settle before camera positioning.
- **Camera shake retained as unused code:** Implemented a camera wobble/shake routine, but found the motion too harsh for gameplay; left the code in place as unused/out-of-scope for the demo.
- **Calibration prerequisite & hit indicator prefabs:** Uncalibrated shots offset the raycast and miss, requiring scope calibration first; prefabs represent targets and hit indicators, with `PlayerController` handling standard movement while routing tagged calibration actions to dedicated handlers
https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/blob/87efabdce8285d84992c9a02334aa892a0d6bc48/MobileGameProject/Assets/Scripts/Framework/Player%20Controller/PlayerController.cs#L363-L366
- **Enum-driven button identification & `[System.Flags]` input support:** Uses an `enum` for button roles and `[System.Flags]` for supported input modes to avoid duplicating button scripts or managing separate boolean flags per control scheme.
- **Separation and encapsulation of controls:** Keeping button press/release logic inside `InputButtonController` separates UI control handling from the core `PlayerController` and `ShootingGame` loops.
- **Data-driven medal thresholds (`MedalThresholdsData`):** Stores bronze, silver, and gold thresholds in a `ScriptableObject` for Inspector tuning without editing C# scripts, while `MedalManager` prevents lower replay scores from overwriting a higher medal.


## Testing
Tested Shooting across play sessions and NUnit EditMode unit tests (`ShootingGameTests`, `InputProfileTests` for `Shooting_Profile_Supports_Click_And_Drag` and combined flag behaviour, `MovementProfileTests`, `MedalTests`, and `MicroGameSessionTest`). Detailed evidence is recorded in testing documentation:

- [Testing Documentation](../../../Evidence/Testing/README.md)
- [Performance Documentation](../../../Evidence/Performance/README.md)

## Development History
**Relevant feature branch:** `feature/ShootingGame`

**Relevant pull requests:**

- [#40](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/pull/40) (`Feature/shooting game`) – Shooting microgame implementation (mobile directional + action buttons, wind calibration, scope zoom, raycast shooting, score tracking, medal integration, visual hit feedback)
- [#42](https://github.com/ARU-2420768/MOD010307_GitHub_Portfolio/pull/42) (`Feature/game feedback bug fixing`) – Gameplay refinements and bug fixes

**Important commits:**
- `[9bd2697b1fee3f8868f91d08c58a0bfb8f1dc5ea]` — Shooting implementation
- `[2dadcaea242eee6c9b525e7ac9dd13ab0b46cabf]` — Shooting fixes / refinements

## Current Limitations
- Camera shake in `ZoomCameraManager` is implemented but unused because the motion felt too harsh during playtesting.
- Calibration tuning, aspect-ratio behaviour, and PlayMode/device touch test coverage can be expanded further.

## Demonstration
[Watch Shooting Gameplay Video](../../../Evidence/Media/Shooting-Gameplay.mp4)


