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

## Textures (`Assets/Art/Textures/`)

| File | What it is | Made with |
|---|---|---|
| `grey_tile.png` | Placeholder floor tile for the grey-box room | Claude Code (Python script) |
| `sign_wc.png` | Toilet sign | Claude Code (Python script), 27 December 2026 |
| `sign_post.png` | Post office sign | Claude Code (Python script), 27 December 2026 |
| `sign_exit.png` | Exit sign | Claude Code (Python script), 27 December 2026 |
| `poster_etru.png` | E.T.R.U poster in the office | Claude Code (Python script), 27 December 2026 |
| `sign_office.png` | Sign on the E.T.R.U office in the city | Claude Code (Python script), 27 December 2026 |
| `sign_soon.png` | Board in front of the locked bridges | Claude Code (Python script), 27 December 2026 |
