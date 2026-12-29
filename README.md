# E.T.R.U - Emergency Toilet Response Unit

A comedy 3D game about Gordan, a professional who removes "organic deposits" from the city's toilets with a high-precision stream.
Made solo by Goša (GoskezGames) for the Ultimate AI Game Hackathon by Starfield Labs.

**Play it in the browser:** https://goskez-games.itch.io/etru (press L for English)

**Status:** the first mission, the post office, is playable from the phone call to the inspector's report and the pay, including the drive through the city. After it Gordan drives to the pub, buys beer with his pay to fill his bladder, and the boss calls to send him to the raft. The raft itself is coming soon. The rooms are furnished and the city has real houses, trees and street lamps. There is no sound yet.

## Run it

1. Install **Unity 6.3 LTS (6000.3.31f1)** with Web Build Support.
2. Open this folder in Unity Hub.
3. Open `Assets/Scenes/Office.unity` and press Play. The menu **E.T.R.U > 1. Create Mission Scenes** builds the scenes again from code, and **E.T.R.U > 4. Create City Scene Only** builds only the city. **E.T.R.U > 5. Play Morning Before Theatre** starts the boss's toilet in the office at once. **E.T.R.U > 6. Create Pub Scene Only** builds only the pub, and `Assets/Scenes/Pub.unity` can be played on its own, with some test money.
4. For the browser version use **E.T.R.U > 2. Build and Run in Browser**.

`Assets/Scenes/CleaningPrototype.unity` is a test room with only the cleaning. It is not part of the build.

**On foot**

| Control | Action |
|---|---|
| W A S D or arrows | Walk |
| Mouse | Look |
| E | Use what you look at |
| Left click | Next line of a dialogue |

**Driving**

| Control | Action |
|---|---|
| E next to the van | Get in |
| W or up | Accelerate |
| S or down | Brake, then reverse |
| A D or left and right | Steer |
| Mouse | Look around the van |
| E when the van stands | Get out |

**Cleaning**

| Control | Action |
|---|---|
| Hold left click | Start the stream: keep the cursor in the moving circle. Red shoots at the tiles, orange at the rim, green into the bowl |
| Release left click | The stream dies down slowly. |
| Mouse without left click | Push forward to step closer to the toilet, pull back to step away |
| Mouse | Aim |
| Left + right click | Squeeze (hold it in) |
| E | Lift the lid, then the seat |

**In the pub**

| Control | Action |
|---|---|
| E on a tap or the bottle cooler | Buy and drink that beer. The display shows its price and how much it fills the bladder |
| E on the bartender | Talk |
| E when the phone rings | Answer (his mobile or the phone of the pub) |

**Everywhere:** P pauses, R restarts the current part, L switches between Serbian and English.

## How the code is organised

| Folder | What is in it |
|---|---|
| `Assets/Scripts/Runtime/Cleaning` | The cleaning job: session, bladder, flow, stream, stains, surfaces, score |
| `Assets/Scripts/Runtime/Mission` | The story of each scene, the phone, getting in and out of the van (`Ride`), the inspector's report and pay (`Report`), and `Journey`, which carries money and bladder from scene to scene |
| `Assets/Scripts/Runtime/Pub` | The pub: beers, the rules of the bar, drinking, and the boss's call |
| `Assets/Scripts/Runtime/Money` | Gordan's wallet |
| `Assets/Scripts/Runtime/Driving` | How the van drives and looks, the camera behind it |
| `Assets/Scripts/Runtime/Route` | The next goal on the way, its marker and direction |
| `Assets/Scripts/Runtime/Walking` | Walking, looking, using things, doors |
| `Assets/Scripts/Runtime/Dialogues` | Lines of a dialogue and how long they stay |
| `Assets/Scripts/Runtime/Core` | Mouse lock, fades, scene names, shadow distance |
| `Assets/Scripts/Runtime/Localization` | Serbian and English text |
| `Assets/Scripts/Runtime/UI` | HUD (UI Toolkit). It only reads game state. `StatusHud` keeps Gordan's money and bladder on the screen in every scene |
| `Assets/Scripts/Editor` | Scene builders and web build |
| `Assets/Data` | All tuning numbers and texts as ScriptableObjects |
| `Assets/Tests/EditMode` | Tests for the rules |
| `Tools/Models` | Python scripts that model the rooms and furniture in Blender and export them as `.glb` |
| `Tools/Textures` | Python script that draws the signs of the offices |

Every scene has one mission (`OfficeMission`, `CityMission`, `PostOfficeMission`, `PubMission`, `BossToiletMission`) that runs its stages in order. `FirstPersonPlay` holds what all scenes on foot share. A toilet job inside a scene is a `CleaningJob`: when Gordan stands at the toilet it hands the controls to `CleaningSession`, turns the score into an `InspectionReport` with the pay and shows the card after it, so every mission with a toilet uses the same flow. `RestartPoint` lets the restart key of a scene begin at its toilet again.

`Journey` remembers between scenes how much money Gordan has, how full his bladder is and which leg of the story the city shows (`CityDestination`: office to post office, post office to pub, pub to raft). A restart (R) brings back what he had when he came through the door.

`VanRide` moves the player between walking and driving, and the camera between first and third person. `Van` asks `VanMotion` for its speed in every physics step and tells it the real one, so walls stop it. The next goal (`RouteRules`) follows only from where the van and the player are, so getting out halfway cannot break the mission. The city itself is built from `CityPlan`, the author's sketch in numbers.

`CleaningSession` owns the loop of the cleaning. It reads input and drives the other parts in a fixed order. Rules such as `StreamFlow`, `StartHold`, `CoverStack`, `Countdown`, `Bladder`, `DirtGrid`, `CleaningScore`, `SqueezeTracker`, `WalkMotion`, `VanMotion`, `ChaseOrbit`, `RouteRules`, `DialoguePlayer`, `InspectionReport`, `WageRules`, `Wallet`, `BarRules` and `Drinking` are plain C# classes, so they are tested without a scene.

## AI tools

| Tool | Used for |
|---|---|
| Claude Code | All C# code, shader, scene builder, tests, rooms and furniture modelled with Python scripts |
| Claude | Game plan, design help, model texture and mesh processing |
| GPT Image 2.5 (in Tripo) | Concept images of Gordan, the toilet and the van |
| Tripo | 3D models |

Planned features are in [Docs/BACKLOG.md](Docs/BACKLOG.md).

Details for every asset are in [Docs/ASSETS.md](Docs/ASSETS.md).
