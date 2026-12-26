# E.T.R.U

Comedy 3D game, Unity 6.3 LTS (6000.3.31f1), URP, C#. Targets: Windows and Web (itch.io).

## Rules

- Changes go to `main`.
- Gameplay numbers live in ScriptableObjects under `Assets/Data`, never in code.
- Player-facing text goes through `Localizer`, always in Serbian and English.
- Rules are plain C# classes with EditMode tests. MonoBehaviours connect them to the scene.
- Only `CleaningInput` talks to the Input System.
- Commit `.meta` files together with their assets.
- Every new asset gets an entry in `Docs/ASSETS.md` (tool, date).
- The stream is a stylised yellow line. Never show body parts.
- Must run in a browser on a weak laptop: no per-frame allocations in gameplay code where avoidable.

## Browser rules

- Pointer lock only starts after a click and Esc always ends it. `PointerLock` handles both.
- Pause is on P, because Esc belongs to the browser.
- Web runs the `Mobile` quality level, Windows runs `PC`. Never exclude `Mobile` from a platform: a web build started while the editor is set to Windows would strip its shader variants and lit objects would disappear in the browser.
