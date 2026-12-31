# Asset log

Where each art asset in this repository came from and which tools made it. All assets were made in December 2026.

## Design sketches and maps (`Docs/Design/`)

| File | What it is | Made with |
|---|---|---|
| `mapa_makro.jpg` | Macro map of the world: 5 islands. Island 1 is the hackathon scope. | Author's sketch |
| `mapa_ostrvo1.jpg` | Map of island 1: a grid of about 2x3 blocks with a ring road. 1 House (top right, roundabout), 2 Office, 3 Post office, 4 Pub, 5 Raft (south shore), 6 Theatre, 7 Pontoons (wooden boardwalk). Bridges to other islands are locked. | Author's sketch |
| `kombi_koncept_pogledi.png` | E.T.R.U van concept, several views | GPT Image 2.5 (in Tripo) |
| `kombi_koncept_34.webp` | E.T.R.U van concept, 3/4 view | GPT Image 2.5 (in Tripo) |

## 3D models (`Assets/Art/Models/`)

Textures are embedded in each `.glb` file.

### `gordan_flat_v9.glb` — Gordan (main character)
- Concept: GPT Image 2.5, created in Tripo.
- 3D model: Tripo.
- Claude: cleaned up the texture with Python scripts (flat cartoon colours, face, eyes, eyelids, shirt, shoes). The red nose and the Tripo shoe shape were kept on purpose.
- Claude Code: depth pass on 29 December 2026 (see above).

### Depth pass on all Tripo characters (29 December 2026)
Gordan, the clerk, the pedestrians and the police officers went through `Tools/Models/characters.py` (Claude Code, Blender's Python module bpy 5.3.1). It welds the parts Tripo split, turns the normals outward (Tripo had some inside out), shades the body faceted like the low-poly concept images, bakes two layers of ambient occlusion into the original texture (nose, eyes, chin, creases) and sharpens it a little. The colours and details of the Tripo texture stay. The untouched Tripo files are in `Tools/Models/characters_source/`, so the script always starts from them. The police car is not part of it.

### `wc_solja_v1.glb` — WC toilet
- Concept: GPT Image 2.5, created in Tripo.
- 3D model: Tripo.
- Claude: split the mesh into separate parts with Python scripts.
- Parts: `Bowl`, `Tank`, `Button`, `Hinge`, `Seat`, `Lid`.
- `Seat` and `Lid` pivot on the hinge; the lid closes at about -90° around Z.
- Orientation: tank at -X, up is +Y, about 1 unit tall.
- Water is added in Unity, not in the model.

### `kombi_v2.glb` — E.T.R.U van
- Concept: GPT Image 2.5, created in Tripo.
- 3D model: Tripo (original Tripo texture kept).
- Claude: added the "E.T.R.U" lettering and the slogan "We come when you go!", made 8 transparent glass parts, and separated the wheels as `Wheel_FL`, `Wheel_FR`, `Wheel_BL`, `Wheel_BR`.
- Known issue: licence plates still show unreadable Tripo text.

### `salterusa.glb` — clerk of the post office
- 3D model: Tripo, 28 December 2026 (original Tripo texture kept, 1024 px).
- Claude Code: depth pass on 29 December 2026 (see above).
- Orientation: looks along +Z, up is +Y, 1 unit tall. It has no skeleton.

### `prodavac-hrane-3Dmodel.glb` — Mića, the vendor of the food stand
- Concept: ChatGPT (a chubby man with a moustache, a red cap and a green apron), 29 December 2026. Views (front, back, left, right) are in `Docs/Design/Modeli/prodavac-hrane-*.png`.
- 3D model: Tripo, from Goša on 29 December 2026. The untouched file is in `Tools/Models/characters_source/`.
- Claude Code: the same depth pass as the other characters (`Tools/Models/characters.py`: welded parts, outward normals, faceted shading, ambient occlusion baked into the texture).
- Orientation: looks along +Z, up is +Y. Tripo scaled it by the reach of its arms, so it is about 0.91 units tall; the stand scales it by 1.9.

### `sanker-splav-3Dmodel.glb` — the bartender on the raft
- Concept: ChatGPT (a young man in a Hawaiian shirt), 29 December 2026. Views (front, back, left, right) are in `Docs/Design/Modeli/sanker-splav-*.png`.
- 3D model: Tripo, from Goša on 29 December 2026. The untouched file is in `Tools/Models/characters_source/`.
- Claude Code: the same depth pass as the other characters (`Tools/Models/characters.py`: welded parts, outward normals, faceted shading, ambient occlusion baked into the texture).
- Orientation: looks along +Z, up is +Y, 1 unit tall. The raft scales it to 1.78 m.

### `sanker-bajker-3Dmodel.glb` — the biker bartender of the moto pub
- Concept: ChatGPT (a bald biker with a grey braided beard, sunglasses and a leather vest), 29 December 2026. Views (front, back, left, right) are in `Docs/Design/Modeli/sanker-bajker-*.png`.
- 3D model: Tripo, from Goša on 29 December 2026. The untouched file is in `Tools/Models/characters_source/`.
- Claude Code: the same depth pass as the other characters (`Tools/Models/characters.py`: welded parts, outward normals, faceted shading, ambient occlusion baked into the texture), 29 December 2026.
- Orientation: looks along +Z, up is +Y. Tripo scaled it by the reach of its arms, so it is about 0.81 units tall; `PubBuilder` scales it by 2.25 (about 1.82 m).

### Pedestrians, police and the police car (`*-3Dmodel.glb`)
In the pub, `deda` and `zena-kovrdzava` are guests at the high table. `debeljko` was the bartender until the biker bartender came (29 December 2026).

Added on 28 December 2026. Concept views for each one (front, back, left, right) are in `Docs/Design/Modeli/`.
- Concept: AI image model, created in Tripo.
- 3D model: Tripo (original Tripo texture kept).
- Claude Code: depth pass on 29 December 2026 for all of them except the police car (see above).

| File | What it is |
|---|---|
| `bakica-3Dmodel.glb` | Pedestrian: grandma |
| `deda-3Dmodel.glb` | Pedestrian: grandpa |
| `debeljko-3Dmodel.glb` | Pedestrian: chubby man |
| `mrsavi-visoki-zeleni-3Dmodel.glb` | Pedestrian: tall thin man in green |
| `niski-poslovni-3Dmodel.glb` | Pedestrian: short man in business clothes |
| `mrsava-crvenaHaljina-3Dmodel.glb` | Pedestrian: thin woman in a red dress |
| `zena-kovrdzava-3Dmodel.glb` | Pedestrian: curly-haired woman |
| `zena-sport-krupna-3Dmodel.glb` | Pedestrian: big woman in sportswear |
| `pandur-debeli-3Dmodel.glb` | Police officer: chubby man |
| `pandur-mrsavi-3Dmodel.glb` | Police officer: thin man |
| `pandur-niski-3Dmodel.glb` | Police officer: short man |
| `pandurka-bakica-3Dmodel.glb` | Police officer: older woman |
| `pandurka-mrsava-3Dmodel.glb` | Police officer: thin woman |
| `pandurka-niska-3Dmodel.glb` | Police officer: short woman |
| `policijsko-vozilo-3Dmodel.glb` | Police car |

### Rooms and furniture
Modelled in code by Claude Code with Blender's Python module (bpy 5.3.1). The scripts are in `Tools/Models`, and `python Tools/Models/build.py` makes the files again. Tile textures are generated by the same scripts. Soft light and contact shadows are baked into the vertex colours.

| File | What it is | Made on |
|---|---|---|
| `wc_posta.glb` | Toilet of the post office: tiled walls, window, lamp, sink, mirror, hand dryer, radiator, paper holder, brush, plunger, bin, shelf, pipes, wet floor sign | 27 December 2026 |
| `sala_poste.glb` | Hall of the post office: counter with glass, letter shelves, parcels, queue posts, bench, mailbox, notice board, plant, clock, lamps, entrance | 27 December 2026 |
| `kancelarija.glb` | Office: desk, chair, cabinet, coat rack with the work jacket, water cooler, plunger rack, city map, rug, window with blinds. A free place at the back wall for the boss's toilet (the toilet itself is `wc_solja_v1.glb`, baked in only for its shadow), bin moved next to it. Gordan's own desk with his chair, mug, job sheets and a photo of the van in front of a second window on the right wall; coat rack, water cooler and city map moved | 27 December 2026, toilet place and Gordan's desk 28 December 2026 |
| `kuce.glb` | Six kinds of houses in two colours each: cottage, family house, shop, flats, town house, bakery | 27 December 2026 |
| `zgrade.glb` | From outside: the big office, empty and for sale (its giant toilet on the roof and warning lights come back when Gordan buys it, `BIG_OFFICE_BOUGHT` in `landmarks.py`), the boss's small one-room office as small as the room inside, with the same side windows, the post office and the moto pub "Kod pune bešike" (dark brick over black panels, black steel door and window frames, red neon round the sign, black and red awnings, tyre stacks, a hanging wheel with a neon ring, five cruisers parked on the sidewalk, `motorcycle.py`) | 27 December 2026, pub added 28 December 2026, small office and the big one for sale 29 December 2026, pub made a moto pub 29 December 2026 |
| `pab.glb` | Inside of the moto pub: brick walls over dark panels, black and white chequered floor, steel beams and an air duct, bar with chequer plate panels and a leather edge, four beer taps and a bottle cooler, half doors at its ends, back bar with bottles and a mirror, chalk menu board, black leather stools, a cruiser on a stand behind a red rope (`motorcycle.py`), pool table with its lamp and a cue rack, an oil drum table, a high table, tyres and number plates (made up, no real ones) on the walls, a tyre stack with a helmet, a chequered flag, neon signs "MOTO PUB", a beer mug and a winged wheel, dartboard, a leather jacket on the hooks, a closed black toilet door | 28 December 2026, made a moto pub 29 December 2026 |
| `splav.glb` | The raft from outside: a wooden deck on three floats, railings with life rings, the women's cabin (its inside is `wc_splav.glb`) and the men's cabin with a board nailed across its door, a bar with bottles and a cooler under a striped roof with a board for the name, three tables with umbrellas, bar stools, light bulbs on wires, a flag, plants, a bench, the gangway up to the sea wall and the steps with an arch on the land. Used in the city and in the raft scene | 29 December 2026 |
| `wc_splav.glb` | Women's toilet on the raft, the same room as the post office toilet: pink tiles, deck boards, a ship's lamp, a round mirror with bulbs, a shelf with flowers, perfume and towels, a life ring, hooks with a forgotten handbag, a rug, sink, hand dryer, paper holder, brush, bin | 29 December 2026 |
| `kuca_gordan.glb` | Gordan's house and the round street around it, a gentle nod to a famous cul-de-sac of old games and not a copy: an old two-storey wooden house with a slate hip roof and a dormer, a garage with a roll-up door, boarded windows below, a green front door under a small roof, steps up to a porch with a balustrade, a low dark fence, a driveway, a bin and an old toilet full of flowers in the yard; four bungalows (two with a porch on posts, two with a carport) and two palm trees | 29 December 2026 |
| `meksicki_stand.glb` | Mića's Mexican food stand "El Pasulj" in front of the small office: yellow cabinet with painted tiles, wooden counter, striped cloth roof with a scalloped edge, paper flags, a back counter with a hot plate, foil burritos and a pot of beans, shelves with jars, sauces, napkins, a bell and a tip jar on the counter, a menu board on a post, a cactus in a pot, a gas bottle and a giant burrito on the roof. The boards for the name and the menu get their pictures in Unity | 29 December 2026 |
| `pozoriste.glb` | The theatre from outside (6 on the map): cream walls on a stone base, three steps up to six columns, a frieze for the sign, a pediment with the masks of comedy and tragedy, three tall wooden doors with glowing windows over them, two posters behind glass, wine red banners, lamps on the steps and the tall stage house behind the roof. The sign on the frieze gets its picture in Unity | 29 December 2026 |
| `pozoriste_sala.glb` | Inside of the theatre: the foyer (marble floor, red carpet, street doors, cloakroom with coats and a bell, bust on a pedestal, velvet sofa, posters, chandelier, sconces, a brass rope across the doorway of the hall) and the hall (red walls, carpet, nine rows of velvet seats, two big chandeliers, sconces, the stage with footlights, a gold frame and red curtains, a painted sky with hills, a moon and a cardboard castle, a throne, a drum kit and an upright piano) | 29 December 2026 |
| `wc_pozoriste.glb` | Toilet of the theatre, next to the hall, the same room as the post office toilet: wine red tiles, black and white marble floor, a small chandelier, an oval gold mirror, two sconces on the wall to the hall, an old poster with the two masks, a vase of red roses, a brass plate by the door, sink, hand dryer, paper holder, brush, bin | 29 December 2026 |
| `ulica.glb` | Trees, bush, street lamp, bench, bin, hydrant, kiosk, toilet cabin, cloud | 27 December 2026 |
| `telefon.glb` | Phone. The handset is a separate part | 27 December 2026 |
| `vrata.glb` | Door leaf with handles. The origin is at the hinge | 27 December 2026 |

### Doors and mirrors (30 December 2026)
- The doors to the street of the post office, the moto pub, the small office and the theatre are drawn once in `Tools/Models/etru_models/entrance.py` and used both by the houses of the town (`zgrade.glb`, `pozoriste.glb`) and by the rooms (`sala_poste.glb`, `pab.glb`, `kancelarija.glb`, `pozoriste_sala.glb`), so they look the same outside and inside. Claude Code with Blender (bpy 5.3.1).
- `Assets/Shaders/Mirror.shader` and `Assets/Materials/Mirror.mat`: the glass of the mirrors, with the reflection from `PlanarMirror`. Claude Code.

## Textures (`Assets/Art/Textures/`)

| File | What it is | Made with |
|---|---|---|
| `grey_tile.png` | Placeholder floor tile for the grey-box room | Claude Code (Python script) |
| `sign_wc.png` | Toilet sign | Claude Code (Python script), 27 December 2026 |
| `sign_post.png` | Post office sign | Claude Code (Python script), 27 December 2026 |
| `sign_exit.png` | Exit sign | Claude Code (Python script), 27 December 2026 |
| `poster_etru.png` | E.T.R.U poster in the office | Claude Code (Python script), 27 December 2026 |
| `van_shadow.png` | Soft shadow under the van | Claude Code (Python script), 27 December 2026 |
| `sign_office.png` | Sign of the E.T.R.U office. Not used now: it goes on the big office when Gordan buys it | Claude Code (Python script), 27 December 2026 |
| `sign_for_sale.png` | "Na prodaju / For sale" on the big office | Claude Code (`Tools/Textures/signs.py`), 29 December 2026 |
| `sign_small_office.png` | Placeholder sign of the boss's small office, marked as temporary | Claude Code (`Tools/Textures/signs.py`), 29 December 2026 |
| `sign_soon.png` | Board in front of the locked bridges | Claude Code (Python script), 27 December 2026 |
| `sign_pub.png` | Sign on the moto pub in the city: "KOD PUNE BEŠIKE / MOTO PUB · THE FULL BLADDER", with two small winged wheels (drawn, not taken from any club). The name is the old one and can still change | Claude Code (`Tools/Textures/signs.py`, Pillow, DejaVu Sans Bold), 28 December 2026, moto version 29 December 2026 |
| `sign_raft.png` | Board on the raft and over its gangway: "SPLAV ~ RAFT". The raft has no name yet | Claude Code (`Tools/Textures/signs.py`), 29 December 2026 |
| `sign_wc_women.png` | Women's toilet sign on the raft: "ŽENSKI / WOMEN" with a figure | Claude Code (`Tools/Textures/signs.py`), 29 December 2026 |
| `sign_wc_men.png` | Men's toilet sign on the raft: "MUŠKI / MEN · NE RADI / OUT OF ORDER" | Claude Code (`Tools/Textures/signs.py`), 29 December 2026 |
| `sign_food_stand.png` | Sign over the counter of the food stand: "EL PASULJ / BURITO · BURRITO" with two chili peppers | Claude Code (`Tools/Textures/signs.py`), 29 December 2026 |
| `sign_food_menu.png` | Menu board of the food stand: "MENI / MENU, Burito sa pasuljem / Bean burrito, 350 din". The price is written on it, so it has to change together with `Data/Food/FoodSettings.asset` | Claude Code (`Tools/Textures/signs.py`), 29 December 2026 |
| `sign_theatre.png` | Sign on the frieze of the theatre: "POZORIŠTE · THEATRE" in gold on wine red | Claude Code (`Tools/Textures/signs.py`), 29 December 2026 |
| `sign_theatre_poster.png` | Poster of tonight's play in the theatre toilet and in the foyer: "KRALJ BEZ ŠOLJE / THE KING WITHOUT A TOILET", a comedy in three acts, with the masks of comedy and tragedy. The title is a placeholder | Claude Code (`Tools/Textures/signs.py`), 30 December 2026 |
| `sign_theatre_poster_next.png` | Poster of the next play in the foyer: "TIŠINA, MOLIM / SILENCE, PLEASE", a drama without words. The title is a placeholder | Claude Code (`Tools/Textures/signs.py`), 30 December 2026 |
| `sign_plates.png` | Eight Serbian number plates in one picture (blue band with SRB, city, coat of arms, number). BG 112-WC is the van's, the others hang in the moto pub. Made-up numbers, the coat of arms simplified to a red shield with a white cross | Claude Code (`Tools/Textures/signs.py`, Pillow, DejaVu Sans Bold made narrower), 30 December 2026 |

## Menus (`Assets/UI/`)

| File | What it is | Made with |
|---|---|---|
| `MainMenu.uxml`, `PauseMenu.uxml`, `Menu.uss` | Layout and look of the main menu and the pause menu (dark panels, yellow for the button under the mouse). Colours of the bars and the menu title are in `Assets/Data/UI/HudSettings.asset` | Claude Code, 30 December 2026 |
| `Icons/icon_tiles.png`, `Icons/icon_rim.png`, `Icons/icon_seat.png` | Icons of the misses during the cleaning: tiles with a yellow splash, the bowl from the side with a yellow rim, the seat from above with yellow hinges | Claude Code (Pillow), 31 December 2026 |
| `TutorialHud.uxml`, `TutorialHud.uss` | The card of the prologue's tips, marked NEW, red for the boss fight | Claude Code, 31 December 2026 |
| `Icons/icon_bin.png` | The bin on the button that throws the inspector's paper away | Claude Code (Pillow), 31 December 2026 |
| `CleaningFloor.uxml/.uss`, `TheatreNoise.uxml` | The panels that stand in the room during the cleaning: how clean, misses and gas on the floor left of the toilet; the noise of the hall right of it (theatre). The scene builders draw them into textures in `Assets/UI/Generated/` | Claude Code, 31 December 2026 |
