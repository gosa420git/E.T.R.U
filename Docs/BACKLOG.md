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
- The drive to the raft with a timer and a leaking bladder.
- House, raft, theatre and the boardwalk. Their lots are still empty (`CityPlan.FreeLots`). The pub is built.
- The way to the raft ends at a parking place on the south ring road with a "coming soon" goal (`CityPlan.RaftParking`, `RaftShore`).
- Engine, brakes and crash sounds.

## Pub, next step

- Name of the raft: the boss's line `pubCall.3` holds the placeholder `[IME SPLAVA]` / `[RAFT NAME]`.
- Gordan's line to the bartender after the call: `pubCall.4` is a temporary text marked `[PRIVREMENO]` / `[TEMPORARY]`. The scene shows that he is disappointed in his boss but loves the job.
- A beer glass in Gordan's hand while he drinks. Now only the display shows the drinking.
- Sounds: phone and mobile ringing, the tap, gulping, the pub crowd.
- The raft uses `Journey.BladderMl`, the bladder he leaves the pub with.

## Story for the full game (after the hackathon)

The author's idea, still to be worked out:

- After 3 to 5 missions Gordan gets the chance to start his own toilet cleaning company, because he is unhappy with his job.
- His boss shits a lot in the office and never cleans the toilet, so Gordan has to clean up after him.
- The next day, before level 3 (the theatre), Gordan finds the boss's dirty toilet when he comes to the office.
- When Gordan quits, he finds the boss shitting on the toilet. The toilet stands in the office itself, it is not separated from it.
- Built so far: the toilet in the office and the morning before the theatre (see the next part).

## Boss's toilet, next step

- The morning before the theatre is built (`BossToilet` scene). It still has to be put into the order of the missions: the level before it (raft, house) loads it, and it loads the theatre instead of starting the demo again.
- Firing the boss (full game): Gordan finds him on the toilet in the office.

## Gordan's own firm (full game)

- The big office on the office street is for sale. When Gordan buys it for his firm, set `BIG_OFFICE_BOUGHT = True` in `Tools/Models/etru_models/landmarks.py` (giant toilet on the roof and warning lights come back) and put the sign `SignOffice` (E.T.R.U) back instead of `SignForSale` in `CityBuilder.BuildBigOffice`.
- The sign of the boss's small office is a placeholder (`sign_small_office.png`, "privremeni natpis"). The author decides what it says.
