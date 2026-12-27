# E.T.R.U - Emergency Toilet Response Unit

A comedy 3D game about Gordan, a professional who removes "organic deposits" from the city's toilets with a high-precision stream.
Made solo by Goša (GoskezGames) for the Ultimate AI Game Hackathon by Starfield Labs.

**Play it in the browser:** https://goskez-games.itch.io/etru (press L for English)

**Status:** week 1 prototype. One grey room, one toilet, the core cleaning mechanic.

## Run it

1. Install **Unity 6.3 LTS (6000.3.31f1)** with Web Build Support.
2. Open this folder in Unity Hub.
3. Open `Assets/Scenes/CleaningPrototype.unity` and press Play. If the scene is missing, create it with the menu **E.T.R.U > 1. Create Cleaning Prototype Scene**.
4. For the browser version use **E.T.R.U > 2. Build and Run in Browser**.

| Control | Action |
|---|---|
| Hold left click | Start the stream: keep the cursor in the moving circle. Red shoots at the tiles, orange at the rim, green into the bowl |
| Release left click | The stream dies down slowly. |
| Mouse without left click | Push forward to step closer to the toilet, pull back to step away |
| Mouse | Aim |
| Left + right click | Squeeze (hold it in) |
| E | Lift the lid, then the seat |
| P | Pause |
| R | Restart |
| L | Serbian / English |

## How the code is organised

| Folder | What is in it |
|---|---|
| `Assets/Scripts/Runtime/Cleaning` | The cleaning job: session, bladder, flow, stream, stains, surfaces, score |
| `Assets/Scripts/Runtime/Localization` | Serbian and English text |
| `Assets/Scripts/Runtime/UI` | HUD (UI Toolkit). It only reads game state |
| `Assets/Scripts/Editor` | Scene builder and web build |
| `Assets/Data` | All tuning numbers and texts as ScriptableObjects |
| `Assets/Tests/EditMode` | Tests for the rules |

`CleaningSession` owns the only game loop. It reads input and drives the other parts in a fixed order. Rules such as `StreamFlow`, `StartHold`, `CoverStack`, `Countdown`, `Bladder`, `DirtGrid`, `CleaningScore` and `SqueezeTracker` are plain C# classes, so they are tested without a scene.

## AI tools

| Tool | Used for |
|---|---|
| Claude Code | All C# code, shader, scene builder, tests |
| Claude | Game plan, design help, model texture and mesh processing |
| GPT Image 2.5 (in Tripo) | Concept images of Gordan, the toilet and the van |
| Tripo | 3D models |

Planned features are in [Docs/BACKLOG.md](Docs/BACKLOG.md).

Details for every asset are in [Docs/ASSETS.md](Docs/ASSETS.md).
