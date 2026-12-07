# Media Evidence

Store short gameplay recordings and screenshots here where they are useful as assessment evidence.

## Recorded Gameplay & Media Index

| Microgame / Area | Evidence File | What It Demonstrates | Related Documentation |
|---|---|---|---|
| Slalom | `[Slalom-Gameplay.mp4](Slalom-Gameplay.mp4)` | Countdown gating (`"3"`, `"2"`, `"1"`, `"GO!!!"`), procedural gate streaming (`11` active slices), touch/pointer steering, gate scoring, off-piste slowdown/haptic feedback, and medal completion | `Slalom` README (`Demonstration` & `Testing`), `Testing.md` |
| Shooting | `[Shooting-Gameplay.mp4](Shooting-Gameplay.mp4)` *(update filename if needed)* | Pointer/click/drag aiming and target hit detection, score accumulation, and session completion | `Shooting` README (`Demonstration`), `Testing.md` |
| Curling | `[Curling-Gameplay.mp4](Curling-Gameplay.mp4)` *(update filename if needed)* | `Drag \| DragRelease` stone launch mechanics, lane movement, and target-zone scoring | `Curling` README (`Demonstration`), `Testing.md` |
| Ice Skating | `[IceSkating-Gameplay.mp4](IceSkating-Gameplay.mp4)` *(update filename if needed)* | Skater movement/gliding within rink bounds, checkpoint/trick scoring, and session progression | `Ice Skating` README (`Demonstration`), `Testing.md` |
| Shared Framework & Main Menu | `[MainMenu-Progression.mp4](MainMenu-Progression.mp4)` *(optional)* | Microgame selection via `MainMenuController` and non-regressing best-medal badges (`MedalDisplay` / `MedalManager`) across scenes | `Shared_Framework.md` |

## Guidelines for Media Files
- **Keep recordings focused (10–30 seconds):** Capture the full microgame loop clearly—countdown/start, core player action, success/failure or scoring feedback, and return to the menu/medal state.
- **Use consistent, space-free filenames:** Match filenames exactly (including capitalisation and `.mp4`/`.png`/`.jpg` extensions) across all `README.md` `Demonstration` sections so links resolve cleanly on GitHub.
- **Cross-reference related folders:** Store Unity Profiler captures in `Evidence/Performance/` and Unity Test Runner / debugging screenshots (such as `Slalom.jpg`) in `Evidence/Testing/`.
