# References and Credits

Record external material used within the project.

This may include documentation, books, articles, tutorials, code examples, packages, plugins, visual assets, audio assets, fonts and generative AI tools.

Use the referencing approach specified by ARU (ARU Harvard style).

## Academic and Technical Sources
1. Microsoft (2026) *C# language reference — Enumerations and bitwise operations*. [online] Available at: https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/enum [Accessed 6 Nov. 2026].
2. Unity Technologies (2026) *Unity 6.3 User Manual & Scripting API*. [online] Available at: https://docs.unity3d.com/Manual/index.html [Accessed 1 Dec. 2026].
3. NUnit (2026) *NUnit documentation*. [online] Available at: https://docs.nunit.org/ [Accessed 25 Oct. 2026].

## Engine Documentation
1. Unity Technologies (2026) *ScriptableObject*, *Unity Scripting API*. [online] Available at: https://docs.unity3d.com/ScriptReference/ScriptableObject.html [Accessed 24 Oct. 2026].
2. Unity Technologies (2026) *Coroutines*, *Unity Manual*. [online] Available at: https://docs.unity3d.com/Manual/Coroutines.html [Accessed 12 Nov. 2026].
3. Unity Technologies (2026) *Unity Test Framework (EditMode & PlayMode)*, *Unity Manual*. [online] Available at: https://docs.unity3d.com/Packages/com.unity.test-framework@1.9/api/UnityEngine.TestTools.UnityTestAttribute.html?q=unit [Accessed 25 Nov. 2026].

## Third-Party Assets

| Asset | Creator / Source | Licence | Where Used |
|---|---|---|---|
| Tiny Ski Asset Pack | Kenney (`https://kenney.nl/assets/tiny-ski`) | Creative Commons CC0 1.0 Universal (`https://creativecommons.org/publicdomain/zero/1.0/`); Modified: None | Slalom microgame visuals/sprites (`MobileGameProject/Assets/Scenes/Slalom` & Slalom prefabs) |
| Crosshair Pack | Kenney (`https://kenney.nl/assets/crosshair-pack`) | Creative Commons CC0 1.0 Universal (`https://creativecommons.org/publicdomain/zero/1.0/`); Modified: None | Project visual assets (`MobileGameProject`) |
| Mobile Controls | Kenney (`https://kenney.nl/assets/mobile-controls`) | Creative Commons CC0 1.0 Universal (`https://creativecommons.org/publicdomain/zero/1.0/`); Modified: None | Touch/button control visuals & input UI (`MobileGameProject`) |

## Packages and Plugins

| Package | Version / System | Purpose |
|---|---|---|
| Unity Engine & C# | Unity 6.3 | Core engine (`ScriptableObject`, `OnTriggerEnter2D`, `Physics.Raycast`, coroutines, `TextMeshPro`, `UnityEvent`, scene management) |
| Unity Input System | Unity 6.3 package | Pointer input (`Pointer.current`) and UI pointer event interfaces (`IPointerDownHandler`, `IPointerUpHandler`) |
| Unity Test Framework / NUnit | EditMode runner | Automated unit tests in `Assets/Tests/Editmode/Unit/` (`InputProfileTests.cs`, `MedalTests.cs`, `MovementProfileTests.cs`, `SlalomGameTests.cs`, `MicroGameSessionTest.cs`,`CurlingGameTests.cs`,`IceSkatingGameTests.cs`,`ShootingGameTests.cs`) |
| Git & GitHub | Version control | Feature branches, commits, and pull requests documenting iterative development |

## Other Credits

### Course & Project Context
- **Module:** MOD010307 Mobile Game Programming (Anglia Ruskin University)
- **Student ID:** 2420768
- **Project:** `MobileGameProject`

### AI Assistance Declaration
Generative AI (such as ChatGPT) was used where permitted by the module assessment brief for:
- Architecture and design discussion
- Unity API explanations and debugging suggestions
- Unit testing and documentation structure support
- Pull request and README formatting

All core microgame gameplay systems presented as primary evidence for Learning Outcome 3 were implemented and tested by the student. Specific AI assistance details are recorded in the corresponding pull requests.
