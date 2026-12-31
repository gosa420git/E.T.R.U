# Backlog

Ideas the author asked for that are not built yet.

## Hint for the last stains

- A button that highlights the dirt that is still left. Offered to the author, not decided yet.

## Seat and lid, next step

- Lifting works (key E). `ToiletSettings` says how a level starts. The levels still have to use different starts.

## Post office mission, next step

- Toilet paper wipes up misses after the cleaning, goes into the toilet and has to be flushed.
- Voices, phone ringing and other sounds from ElevenLabs. The lines are already in `Assets/Data/Dialogues`.

## City and driving, next step

- Traffic, pedestrians, traffic lights and the police patrol.
- The boardwalk. Its lot is still empty (`CityPlan.FreeLots`). The pub, the raft, the theatre and Gordan's house (from outside, `HomeStreetBuilder`) are built.
- At a red light Gordan squirms and hints that the player could run it (needs traffic lights first).
- Engine, brakes and crash sounds.

## Pub, next step

- The pub is a moto pub since 29 December 2026, with the biker bartender behind the bar. Its name "Kod pune bešike" stayed (sign, `pub.start.title`, `pubArrival.1`); it is a placeholder the author can change.

- Name of the raft: the boss's line `pubCall.3` holds the placeholder `[IME SPLAVA]` / `[RAFT NAME]`. The boards on the raft only say "SPLAV ~ RAFT" (`sign_raft.png`) until it has a name.
- Gordan's line to the bartender after the call: `pubCall.4` is a temporary text marked `[PRIVREMENO]` / `[TEMPORARY]`. The scene shows that he is disappointed in his boss but loves the job.
- A beer glass in Gordan's hand while he drinks. Now only the display shows the drinking.
- Sounds: phone and mobile ringing, the tap, gulping, the pub crowd.

## Story for the full game (after the hackathon)

The author's idea, still to be worked out:

- After 3 to 5 missions Gordan gets the chance to start his own toilet cleaning company, because he is unhappy with his job.
- His boss shits a lot in the office and never cleans the toilet, so Gordan has to clean up after him.
- The next day, before level 3 (the theatre), Gordan finds the boss's dirty toilet when he comes to the office.
- When Gordan quits, he finds the boss shitting on the toilet. The toilet stands in the office itself, it is not separated from it.
- Built so far: the toilet in the office and the morning before the theatre (see the next part).

## Raft, next step

- The house (gajba) between the raft and the next morning: now the card after the raft says that Gordan goes home to sleep, and the morning before the theatre follows (`RaftMission`). The house stands at the roundabout (`HomeStreetBuilder`, `kuca_gordan.glb`), but only from outside: no drive home, no door that opens, no room with a bed yet.
- Voices and sounds: the woman's scream, the door, the music and the guests on the raft.
- The woman could be animated (a wave of the arms) when she screams. Now she stands still in the door.
- Numbers to try out: the time on the way (`Data/Mission/RaftHold.asset`, 50 s, then 5 ml/s down to 150 ml) and the time in the toilet (`Data/Cleaning/RaftToiletRules.asset`, 90 s, the woman costs 20 points).

## Boss's toilet, next step

- The morning before the theatre is built (`BossToilet` scene) and the raft loads it. After it Gordan goes out to the food stand in the city (`Journey.Leg.ToTheatre`).
- The brief wants the phone to ring for the theatre as soon as he comes in. Now the card after the cleaning says that the boss called.
- Firing the boss (full game): Gordan finds him on the toilet in the office.

## Gordan's own firm (full game)

- The big office on the office street is for sale. When Gordan buys it for his firm, set `BIG_OFFICE_BOUGHT = True` in `Tools/Models/etru_models/landmarks.py` (giant toilet on the roof and warning lights come back) and put the sign `SignOffice` (E.T.R.U) back instead of `SignForSale` in `CityBuilder.BuildBigOffice`.
- The sign of the boss's small office is a placeholder (`sign_small_office.png`, "privremeni natpis"). The author decides what it says.

## Food stand and the way to the theatre, next step

- Built: Mića's stand "El Pasulj" in front of the small office, one dish (bean burrito, 350 din, +85 % gas, `Data/Food/FoodSettings.asset`). Gas is carried in `Journey.GasFill` and shown under the bladder.
- More dishes later: each is one entry in `FoodSettings.dishes` with its own price, gas and eating time, and one board (`Interactable`) on the stand in the same order. The menu picture `sign_food_menu.png` shows only the burrito.
- The vendor is his own Tripo character (`prodavac-hrane-3Dmodel.glb`). His name Mića, the name of the stand and his lines are placeholders the author can change.
- If his money is short, Mića gives the burrito on tab (`givesOnTab`), so nobody gets stuck before the theatre.
- Sounds: frying, the bell, eating, the stomach rumbling.

## Theatre, next step

- Built: the theatre on the west street, the foyer, the hall and the toilet next to it (`Theatre.unity`), the play behind the wall, the gas, the squeeze, the warnings and the usher. Numbers in `Data/Theatre/TheatreSettings.asset`, points in `Data/Cleaning/TheatreToiletRules.asset`.
- The bow on the stage with the actors: a cinematic, made later together with the other cinematics. It goes in `TheatreMission.EndPrologue`, before the card that ends the prologue.
- The card that ends the prologue (`theatre.end`) starts the game again from the office. When the game goes on after the prologue (Gordan saving money for his own firm), the next part starts from there instead.
- Sounds (ElevenLabs): the slots wait in `TheatreAudio` (a loop for each kind of hall noise, the farts, the "Psssst!"). The game itself runs on the simulated hall noise, so it works without them.
- Actors: three pedestrians stand on the stage as placeholders, and the audience are pedestrians too. The theatre could get its own Tripo actors (in costume) and an usher.
- A longer squeeze as an upgrade (the author's idea): `GasRules.maxHoldSeconds`.
- Numbers to try out when the author plays it: how fast the gas builds (`risePerSecond`), the loudness of the farts and of the hall parts, and the points for a warning (5) and for being thrown out (30).

## Moto pub, later

- Playable billiards: walk up to the pool table and press E to play. Darts the same way (the pub has no dartboard yet).
- Assets the author makes outside the code: the neon beer mug sign (Nano Banana or ChatGPT), the leather jacket and the scarf on the hooks by the door (Tripo).

## Theatre, assets from the author

- Paintings and sculptures in the foyer, and the coats in the cloakroom behind the counter (Tripo, ChatGPT, Nano Banana).

## Inspector, later (the author's idea, Dec 31)

- A Tripo model of the inspector who shows up at the toilet door after the cleaning: "No, no, let me check first." He waits and checks the toilet with a magnifying glass. A clean job (100 %, nothing around the bowl): he looks it over slowly and thoroughly. Stains in or around the bowl: he goes straight to the dirty spots with the glass. Then the paper that Gordan signs.

## Gordan and the boss's money, later (the author's idea, Dec 31)

- Gordan complains that the boss barely gives him enough for beer to cover a month, and that he sometimes pays for it out of his own pocket. In the prologue the beer money (`ReportSettings.wages.beerBonus`, 250 din) is on top of the pay and never enough to fill the bladder to the top.
- Once Gordan runs his own firm: canned beer as a buff he can buy, dearer than draught in the pub.
- The farts and their sounds in more detail once the ElevenLabs sounds exist.
