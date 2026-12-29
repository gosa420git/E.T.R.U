"""The moto pub "Kod pune bešike": a bikers' bar with five beers along the back wall and the exit behind the player.

Brick walls over dark panels, a chequered floor, black leather stools, a cruiser on a stand, tyres and number
plates on the walls, a pool table, an oil drum for a table and neon signs that glow red and blue.
"""
import math

import bpy
import numpy as np

from . import light, room
from .kit import ball, box, group, join, lathe, panel, reset, rounded, tube
from .materials import _image, brass, chrome, clear_glass, material, paint, planks, plastic, tiles
from .motorcycle import Look, motorcycle
from .props import lamp_glow, pendant_lamp, radiator

# Inner faces of the walls. PubBuilder has the matching colliders.
LEFT, RIGHT, FRONT, BACK, TOP = -4.0, 4.0, -3.5, 3.5, 2.6
DOOR_WIDTH, DOOR_HEIGHT = 0.95, 2.1
WINDOWS = [(-2.9, -1.6, 0.95, 2.15), (-0.4, 0.9, 0.95, 2.15)]
# The bar runs along x. Its front, where Gordan stands, looks towards -z.
BAR_FROM, BAR_TO, BAR_Z, BAR_DEPTH, BAR_HEIGHT = -2.6, 2.2, 1.9, 0.6, 1.1
# Where the five beers stand on the bar, from the cheapest to the dearest. PubBuilder uses the same places.
TAPS = [(-1.8, "f3d35b"), (-0.9, "e3a52a"), (0.0, "f2c867"), (0.9, "3b1d10")]
COOLER_X = 1.7
BOTTLE_GREEN = "2f6b3a"
LAMPS = [(-1.4, BAR_Z - 0.1), (0.8, BAR_Z - 0.1), (2.5, -0.05)]
# The same places as the blockers in PubBuilder.
TABLES = [(-2.6, 0.35)]
HIGH_TABLE = (2.5, 0.0)
POOL_TABLE, POOL_SIZE = (-2.65, -2.0), (1.15, 2.1)  # Its middle, and its width along x and length along z.
BIKE_STAND, BIKE_STAND_SIZE = (3.4, -2.15), (1.05, 2.5)
STOOLS = [-2.35, 1.3]
WC_DOOR_Z = 2.45
SPLIT = 1.1
RED, BLUE, AMBER = "ff3b2f", "3aa8ff", "ffb330"


def build(models_folder):
    reset()
    shell, props = group("Shell"), group("Props")
    for part in _walls():
        part.parent = shell
    for part in _furniture():
        part.parent = props

    amber = (1.0, 0.78, 0.5)
    helpers = [light.lamp((x, TOP - 0.62, z), 42, colour=amber) for x, z in LAMPS]
    helpers.append(light.lamp((POOL_TABLE[0], 1.85, POOL_TABLE[1]), 40, 0.3, colour=(1.0, 0.86, 0.62)))
    helpers.append(light.lamp((0, 2.2, -2.2), 14, colour=amber))
    helpers += [light.lamp((LEFT + 0.4, 1.6, (w[0] + w[1]) / 2), 18, colour=(0.9, 0.92, 1.0)) for w in WINDOWS]
    # The neon signs tint the walls round them.
    helpers.append(light.lamp((3.15, 1.85, BACK - 0.35), 10, 0.3, colour=(1.0, 0.3, 0.25)))
    helpers.append(light.lamp((LEFT + 0.35, 1.75, -1.0), 6, 0.2, colour=(1.0, 0.72, 0.3)))
    helpers.append(light.lamp((RIGHT - 0.35, 2.0, -2.15), 7, 0.2, colour=(0.35, 0.65, 1.0)))
    light.bake([o for o in bpy.data.objects if o.type == "MESH"])
    for helper in helpers:
        bpy.data.objects.remove(helper)


def _dark_wood():
    return material("PubWoodDark", "3a2116", 0.42)


def _wood():
    return material("PubWood", "6b3b20", 0.35)


def _leather():
    return material("PubLeather", "1f1a18", 0.42)


def _steel():
    return material("PubSteel", "2b2d30", 0.35, 0.6)


def _plate_steel():
    return material("PubPlateSteel", "a3a8ad", 0.3, 0.85)


def _dark():
    return plastic("DarkPlastic", "2c3338")


def _rubber():
    return material("TyreRubber", "1d1d1f", 0.8)


def _checker():
    return tiles("PubChecker", ["1c1c1f", "e6e0d2"], 4, "34322f", 0.25)


def _neon(colour):
    return material("Neon" + colour, colour, 0.3, glow=colour, glow_strength=5.0)


def _bricks(name="PubBricks", seed=3, size=512):
    """Old red bricks in running bond. The texture covers one metre: 4 bricks across and 14 rows up."""
    existing = bpy.data.materials.get(name)
    if existing:
        return existing
    rng = np.random.default_rng(seed)
    across, rows = 4, 14
    axis = (np.arange(size) + 0.5) / size
    u, v = np.meshgrid(axis, axis)
    row = (v * rows).astype(int)
    shifted = (u * across + 0.5 * (row % 2)) % across
    column = shifted.astype(int)
    mortar_u = np.minimum(shifted % 1, 1 - shifted % 1) / across
    mortar_v = np.minimum((v * rows) % 1, 1 - (v * rows) % 1) / rows
    edge = np.minimum(mortar_u, mortar_v) * size
    inside = np.clip((edge - 1.6) / 1.4, 0, 1)[..., None]
    palette = np.array([[int(c[i:i + 2], 16) / 255 for i in (0, 2, 4)]
                        for c in ("8e3b26", "7a3020", "9c4a2f", "6c2a1c", "a3553a", "84392a")])
    tone = palette[rng.integers(0, len(palette), (rows, across))][row, column]
    shade = 1 + rng.uniform(-0.08, 0.08, (rows, across))[row, column][..., None]
    grit = 1 + 0.05 * np.sin(u * 211 + np.sin(v * 97) * 3)[..., None] * np.sin(v * 173)[..., None]
    mortar = np.array([0.36, 0.33, 0.3])
    colour = tone * shade * grit * (0.7 + 0.3 * inside) * inside + mortar * (1 - inside)
    result = material(name, "ffffff", 0.85)
    nodes = result.node_tree.nodes
    result.node_tree.links.new(_image(nodes, name + "_colour", colour, "sRGB").outputs["Color"],
                               nodes["Principled BSDF"].inputs["Base Color"])
    return result


def _walls():
    width, depth = RIGHT - LEFT, BACK - FRONT
    lower = planks("PubPanelDark", ["3b2416", "33200f", "43291a", "2e1c10"], boards=9, seed=11)
    upper, edge = _bricks(), _steel()
    yield room.floor(LEFT, RIGHT, FRONT, BACK, _checker(), cell=0.1)
    yield join("Ceiling", [panel((LEFT, TOP, BACK), (width, 0, 0), (0, 0, FRONT - BACK),
                                 paint("PubCeiling", "2a2725"), cell=0.25)])
    door = ((width - DOOR_WIDTH) / 2, (width + DOOR_WIDTH) / 2, -1, DOOR_HEIGHT)
    windows = [(a - FRONT, b - FRONT, low, high) for a, b, low, high in WINDOWS]
    wc_door = (BACK - WC_DOOR_Z - DOOR_WIDTH / 2, BACK - WC_DOOR_Z + DOOR_WIDTH / 2, -1, DOOR_HEIGHT)
    cell = 0.12
    yield room.wall("Wall Back", (LEFT, 0, BACK), (1, 0, 0), width, TOP, lower, split=SPLIT, cell=cell,
                    upper=upper, edge=edge)
    yield room.wall("Wall Right", (RIGHT, 0, BACK), (0, 0, -1), depth, TOP, lower, [wc_door], split=SPLIT, cell=cell,
                    upper=upper, edge=edge)
    yield room.wall("Wall Left", (LEFT, 0, FRONT), (0, 0, 1), depth, TOP, lower, windows, split=SPLIT, cell=cell,
                    upper=upper, edge=edge)
    yield room.wall("Wall Front", (RIGHT, 0, FRONT), (-1, 0, 0), width, TOP, lower, [door], split=SPLIT, cell=cell,
                    upper=upper, edge=edge)
    yield _door_frame()
    yield _wc_door()
    for index, window in enumerate(WINDOWS):
        yield room.left_window(LEFT, window, f"Window {index + 1}")
    yield _beams()
    yield _duct()


def _door_frame():
    """Black steel round the way out."""
    half, face = DOOR_WIDTH / 2, FRONT - 0.045
    return join("Door Frame", [
        *(box((side * (half + 0.045), DOOR_HEIGHT / 2, face), (0.11, DOOR_HEIGHT, 0.15), _steel(), 0.015)
          for side in (-1, 1)),
        box((0, DOOR_HEIGHT + 0.05, face), (DOOR_WIDTH + 0.2, 0.1, 0.15), _steel(), 0.015),
    ])


def _wc_door():
    """The pub's own toilet. Somebody else cleans this one, so it stays shut."""
    x, z = RIGHT - 0.03, WC_DOOR_Z
    leaf = material("PubDoorBlack", "232323", 0.45)
    parts = [box((x, DOOR_HEIGHT / 2, z), (0.045, DOOR_HEIGHT, DOOR_WIDTH), leaf, 0.008)]
    for y, tall in ((1.5, 0.8), (0.55, 0.65)):
        parts.append(box((x - 0.025, y, z), (0.02, tall, 0.64), material("PubDoorPanel", "34312e", 0.4), 0.01, 3))
        for dz in (-0.28, 0.28):
            for dy in (-tall / 2 + 0.05, tall / 2 - 0.05):
                parts.append(ball((x - 0.04, y + dy, z + dz), (0.012, 0.012, 0.012), chrome(), 8))
    parts.append(tube([(x - 0.03, 1.02, z - 0.36), (x - 0.08, 1.02, z - 0.36), (x - 0.08, 1.02, z - 0.22)],
                      0.012, chrome(), 12))
    for side in (-1, 1):
        parts.append(box((x - 0.02, DOOR_HEIGHT / 2, z + side * (DOOR_WIDTH / 2 + 0.045)),
                         (0.15, DOOR_HEIGHT, 0.11), _steel(), 0.015))
    parts.append(box((x - 0.02, DOOR_HEIGHT + 0.05, z), (0.15, 0.1, DOOR_WIDTH + 0.2), _steel(), 0.015))
    return join("WC Door", parts)


def _beams():
    """Black steel beams under the ceiling, as in an old workshop."""
    parts = []
    for k in range(5):
        z = FRONT + 0.7 + k * (BACK - FRONT - 1.4) / 4
        for y, tall in ((TOP - 0.02, 0.03), (TOP - 0.2, 0.03)):
            parts.append(box((0, y, z), (RIGHT - LEFT, tall, 0.18), _steel(), 0.005, 1))
        parts.append(box((0, TOP - 0.11, z), (RIGHT - LEFT, 0.16, 0.025), _steel(), 0.003, 1))
    return join("Beams", parts)


def _duct():
    """A round air duct along the ceiling, held by straps."""
    tin = material("PubDuct", "b5babd", 0.32, 0.8)
    z, y = -0.62, TOP - 0.36
    parts = [tube([(LEFT + 0.05, y, z), (RIGHT - 0.05, y, z)], 0.13, tin, 14, 0)]
    for k in range(9):
        x = LEFT + 0.3 + k * (RIGHT - LEFT - 0.6) / 8
        parts.append(lathe((x, y, z), [(0.134, -0.02), (0.134, 0.02)], tin, 14, roll=90))
    for x in (-2.6, 0.0, 2.6):
        parts.append(box((x, y + 0.2, z), (0.03, 0.26, 0.03), _steel(), 0.004))
    return join("Duct", parts)


def _furniture():
    for x, z in LAMPS:
        yield pendant_lamp(x, TOP, z, 0.62, "1d1d1f")
    yield _bar()
    yield _bar_gates()
    yield _foot_rail()
    yield _taps()
    yield _cooler()
    yield _back_bar()
    yield _menu_board()
    yield _bar_stools()
    for index, (x, z) in enumerate(TABLES):
        yield _drum_table(x, z, index)
    yield _high_table()
    yield _pool_table()
    yield _pool_lamp()
    yield _cue_rack()
    yield _bike_on_stand()
    yield _wall_tyres()
    yield _number_plates()
    yield _tyre_stack()
    yield _chequered_flag()
    yield _neon_sign()
    yield _neon_mug()
    yield _neon_wheel()
    yield _dartboard()
    yield _coat_hooks()
    yield _door_mat()
    yield radiator(LEFT, -0.95 + 0.6, 9)


def _bar():
    """Dark wood with panels of chequer plate, chrome studs and a padded leather edge to lean on."""
    length, middle = BAR_TO - BAR_FROM, (BAR_FROM + BAR_TO) / 2
    front = BAR_Z - BAR_DEPTH / 2
    parts = [
        box((middle, 0.06, BAR_Z + 0.05), (length - 0.04, 0.12, BAR_DEPTH - 0.18), _dark(), 0.01),
        box((middle, BAR_HEIGHT - 0.03, BAR_Z), (length + 0.08, 0.06, BAR_DEPTH + 0.06), _wood(), 0.025, 4),
        tube([(BAR_FROM - 0.02, BAR_HEIGHT - 0.05, front - 0.02), (BAR_TO + 0.02, BAR_HEIGHT - 0.05, front - 0.02)],
             0.045, _leather(), 12, 0),
    ]
    step = length / 6
    for k in range(6):
        x = BAR_FROM + step * (k + 0.5)
        parts.append(box((x, 0.56, BAR_Z), (step - 0.008, 0.96, BAR_DEPTH - 0.04), _dark_wood(), 0.012))
        parts.append(box((x, 0.56, front + 0.012), (step - 0.16, 0.7, 0.02), _plate_steel(), 0.004))
        # The raised bumps of chequer plate, in a few rows.
        for row in range(5):
            for col in range(4):
                bx = x - (step - 0.3) / 2 + col * (step - 0.3) / 3 + 0.04 * (row % 2)
                parts.append(box((bx, 0.3 + row * 0.12, front - 0.0), (0.07, 0.015, 0.01), _plate_steel(), 0.003, 1,
                                 roll=45 if (row + col) % 2 else -45))
        for dy in (-0.31, 0.31):
            for dx in (-(step - 0.22) / 2, (step - 0.22) / 2):
                parts.append(ball((x + dx, 0.56 + dy, front - 0.005), (0.014, 0.014, 0.01), chrome(), 8))
    return join("Bar", parts)


def _bar_gates():
    """Half doors between the ends of the bar and the walls. Behind them only the bartender may go."""
    parts = []
    for start, end in ((LEFT, BAR_FROM), (BAR_TO, RIGHT)):
        middle, width = (start + end) / 2, end - start
        parts.append(box((middle, 0.52, BAR_Z), (width - 0.06, 0.9, 0.05), _dark_wood(), 0.012))
        parts.append(box((middle, 0.99, BAR_Z), (width, 0.06, 0.09), _wood(), 0.015))
        parts.append(box((middle, 0.52, BAR_Z - 0.03), (width - 0.3, 0.5, 0.012), _plate_steel(), 0.003))
    return join("Bar Gates", parts)


def _foot_rail():
    z = BAR_Z - BAR_DEPTH / 2 - 0.16
    parts = [tube([(BAR_FROM + 0.1, 0.18, z), (BAR_TO - 0.1, 0.18, z)], 0.024, chrome(), 14)]
    for k in range(5):
        x = BAR_FROM + 0.3 + k * (BAR_TO - BAR_FROM - 0.6) / 4
        parts.append(tube([(x, 0.18, z), (x, 0.12, z + 0.1), (x, 0.12, z + 0.16)], 0.012, chrome(), 10, 3))
    return join("Foot Rail", parts)


def _beer_glass(x, y, z, beer, cloudy=False):
    """A full pint with a head of foam."""
    glass = material("PintGlass", "e8f2f0", 0.05)
    glass.node_tree.nodes["Principled BSDF"].inputs["Alpha"].default_value = 0.35
    glass.surface_render_method = "BLENDED"
    drink = material("Beer" + beer, beer, 0.25 if not cloudy else 0.55)
    foam = paint("Foam", "fbf6e8")
    return [
        lathe((x, y, z), rounded(0.045, 0.006, 0.002), glass, 18),
        lathe((x, y + 0.006, z), [(0, 0), (0.038, 0), (0.047, 0.13), (0, 0.13)], drink, 18),
        lathe((x, y + 0.136, z), [(0, 0), (0.048, 0), (0.05, 0.018), (0.035, 0.035), (0, 0.04)], foam, 18),
        lathe((x, y, z), [(0.04, 0.006), (0.05, 0.15), (0.051, 0.15)], glass, 18),
    ]


def _taps():
    """Four beer towers. Each handle has the colour of its beer and a full glass stands in front of it."""
    y, z = BAR_HEIGHT, BAR_Z + 0.08
    parts = []
    for x, beer in TAPS:
        parts += [
            lathe((x, y, z), rounded(0.06, 0.02, 0.008), chrome(), 20),
            lathe((x, y + 0.02, z), rounded(0.03, 0.34, 0.01), chrome(), 18),
            tube([(x, y + 0.3, z), (x, y + 0.3, z - 0.11), (x, y + 0.25, z - 0.13)], 0.012, chrome(), 10, 4),
            lathe((x, y + 0.34, z), rounded(0.022, 0.03, 0.008), chrome(), 14),
            lathe((x, y + 0.37, z), [(0, 0), (0.02, 0), (0.028, 0.09), (0.03, 0.16), (0.018, 0.18), (0, 0.18)],
                  material("TapHandle" + beer, beer, 0.3), 14),
            lathe((x, y + 0.43, z - 0.0), rounded(0.033, 0.012, 0.004), brass(), 14, tilt=90),
            box((x, y + 0.008, z - 0.13), (0.16, 0.016, 0.1), chrome(), 0.004),
            lathe((x + 0.0, y, z - 0.3), rounded(0.06, 0.006, 0.002), paint("Coaster", "f3e4c8"), 18),
        ]
        parts += _beer_glass(x, y + 0.006, z - 0.3, beer, cloudy=beer == "f2c867")
    return join("Beer Taps", parts)


def _cooler():
    """A small fridge on the bar, full of bottles."""
    x, y, z = COOLER_X, BAR_HEIGHT, BAR_Z + 0.02
    white = material("CoolerWhite", "eef0ec", 0.3)
    green = material("BottleGreen", BOTTLE_GREEN, 0.15)
    cap = material("BottleCap", "d8a93a", 0.3, 0.6)
    label = paint("BottleLabel", "f3d35b")
    parts = [
        box((x, y + 0.24, z + 0.02), (0.56, 0.48, 0.44), white, 0.03, 3),
        box((x, y + 0.24, z - 0.21), (0.48, 0.38, 0.01), clear_glass(), 0),
        box((x, y + 0.24, z - 0.205), (0.52, 0.42, 0.006), white, 0.004),
        box((x, y + 0.44, z - 0.215), (0.5, 0.05, 0.012), material("CoolerRed", "c8342b", 0.4), 0.005),
        box((x, y + 0.24, z - 0.12), (0.5, 0.012, 0.3), chrome(), 0),
        box((x + 0.25, y + 0.24, z - 0.225), (0.02, 0.18, 0.02), chrome(), 0.006),
        lathe((x, y + 0.42, z), [(0, 0), (0.14, 0), (0.14, 0.05), (0, 0.05)], lamp_glow(), 16, scale=(1.4, 0.8)),
    ]
    for row, height in enumerate((0.05, 0.25)):
        for k in range(5):
            bx = x - 0.18 + k * 0.09
            bz = z - 0.08 + 0.05 * (k % 2)
            parts.append(lathe((bx, y + height, bz), [(0, 0), (0.028, 0), (0.03, 0.01), (0.03, 0.11), (0.012, 0.15),
                                                     (0.012, 0.18), (0, 0.18)], green, 14))
            parts.append(lathe((bx, y + height + 0.175, bz), rounded(0.014, 0.014, 0.003), cap, 10))
            parts.append(lathe((bx, y + height + 0.035, bz), [(0.0305, 0), (0.0305, 0.05)], label, 14))
    # One bottle waits outside, opened.
    parts.append(lathe((x - 0.38, y, z - 0.22), [(0, 0), (0.028, 0), (0.03, 0.01), (0.03, 0.11), (0.012, 0.15),
                                                 (0.012, 0.18), (0, 0.18)], green, 14))
    parts.append(lathe((x - 0.38, y + 0.035, z - 0.22), [(0.0305, 0), (0.0305, 0.05)], label, 14))
    return join("Bottle Cooler", parts)


def _bottle(x, y, z, colour, tall=0.26, wide=0.035):
    return lathe((x, y, z), [(0, 0), (wide, 0), (wide + 0.002, 0.01), (wide, tall * 0.62), (wide * 0.4, tall * 0.82),
                             (wide * 0.38, tall), (0, tall)], material("Liquor" + colour, colour, 0.12), 14)


def _back_bar():
    """Shelves full of bottles in front of a mirror, and a barrel of the house beer."""
    z = BACK - 0.16
    mirror = material("PubMirror", "c9d6d6", 0.05, 0.9)
    parts = [
        box((0, 0.45, BACK - 0.25), (4.6, 0.9, 0.5), _dark_wood(), 0.015),
        box((0, 0.92, BACK - 0.25), (4.7, 0.05, 0.54), _wood(), 0.015),
        box((0, 1.65, BACK - 0.015), (3.0, 0.9, 0.01), mirror, 0),
        box((0, 2.15, z + 0.08), (4.7, 0.12, 0.3), _dark_wood(), 0.015),
    ]
    for side in (-1, 1):
        parts.append(box((side * 1.56, 1.6, BACK - 0.05), (0.1, 1.3, 0.1), _wood(), 0.015))
    colours = ["7a3b16", "c8b15c", "2f6b3a", "8f1d1d", "d8d0b0", "4a2a14", "e0a040", "2f4f86"]
    for shelf, y in enumerate((1.3, 1.78)):
        parts.append(box((0, y - 0.015, z), (3.0, 0.03, 0.26), _wood(), 0.008))
        parts.append(box((0, y - 0.04, z - 0.12), (3.0, 0.04, 0.02), brass(), 0.004))
        for k in range(14):
            x = -1.38 + k * 0.212
            colour = colours[(k * 3 + shelf * 5) % len(colours)]
            parts.append(_bottle(x, y, z + 0.02 * ((k + shelf) % 2), colour, 0.22 + 0.04 * ((k + shelf) % 3)))
    for k in range(6):
        x = -2.1 + k * 0.14
        parts += _beer_glass(x, 0.945, BACK - 0.3, "f3d35b")[3:]
    # The house barrel lies on a stand at the right end.
    parts.append(lathe((1.95, 0.95, BACK - 0.27), [(0, -0.22), (0.17, -0.22), (0.2, 0), (0.17, 0.22), (0, 0.22)],
                       _wood(), 20, roll=90))
    for k in (-0.15, 0.15):
        parts.append(lathe((1.95 + k, 0.95, BACK - 0.27), [(0.19 - abs(k) * 0.1, -0.015), (0.19 - abs(k) * 0.1, 0.015)],
                           _dark(), 20, roll=90))
    parts.append(tube([(1.73, 0.95, BACK - 0.27), (1.68, 0.95, BACK - 0.27)], 0.02, brass(), 10))
    return join("Back Bar", parts)


def _menu_board():
    """A chalk board with five lines, one in the colour of each beer."""
    x, y, z = -2.2, 1.75, BACK - 0.02
    chalk = paint("Chalk", "f2efe6")
    parts = [
        box((x - 0.0, y, z - 0.02), (1.1, 0.9, 0.04), _wood(), 0.015),
        box((x, y, z - 0.045), (0.98, 0.78, 0.012), material("Blackboard", "263028", 0.9), 0.002),
        box((x, y + 0.3, z - 0.053), (0.6, 0.06, 0.004), chalk, 0),
    ]
    beers = [beer for _, beer in TAPS[:1]] + [BOTTLE_GREEN] + [beer for _, beer in TAPS[1:]]
    for k, beer in enumerate(beers):
        line = y + 0.15 - k * 0.12
        parts.append(ball((x - 0.38, line, z - 0.055), (0.03, 0.03, 0.006), material("TapHandle" + beer, beer, 0.3), 10))
        parts.append(box((x - 0.12, line, z - 0.053), (0.38, 0.025, 0.004), chalk, 0))
        parts.append(box((x + 0.32, line, z - 0.053), (0.14, 0.025, 0.004), chalk, 0))
    return join("Menu Board", parts)


def _stool(x, z, height=0.75):
    """Black leather on chrome."""
    parts = [lathe((x, height - 0.06, z), rounded(0.19, 0.08, 0.035), _leather(), 20),
             lathe((x, height - 0.075, z), [(0.195, 0), (0.195, 0.02)], chrome(), 20),
             lathe((x, 0, z), rounded(0.2, 0.025, 0.008), _steel(), 20),
             lathe((x, 0.02, z), rounded(0.03, height - 0.08, 0.005), chrome(), 12)]
    parts.append(lathe((x, height * 0.38, z), [(0.15, 0), (0.15, 0.025)], chrome(), 20))
    return parts


def _bar_stools():
    z = BAR_Z - BAR_DEPTH / 2 - 0.42
    parts = []
    for x in STOOLS:
        parts += _stool(x, z)
    return join("Bar Stools", parts)


def _drum_table(x, z, index):
    """An old oil drum with a round wooden top and three low stools."""
    drum = material("OilDrum", "a3301f", 0.45, 0.3)
    parts = [lathe((x, 0, z), [(0, 0), (0.29, 0), (0.29, 0.86), (0, 0.86)], drum, 24)]
    for y in (0.08, 0.3, 0.56, 0.8):
        parts.append(lathe((x, y, z), [(0.3, 0), (0.305, 0.015), (0.3, 0.03)], drum, 24))
    parts.append(lathe((x, 0.45, z), [(0.2905, 0), (0.2905, 0.12)], paint("DrumBand", "e9dfc6"), 24, scale=(1, 1)))
    parts.append(lathe((x, 0.86, z), rounded(0.44, 0.045, 0.018), _wood(), 28))
    for k in range(3):
        a = k * math.tau / 3 + index
        parts += _stool(x + 0.62 * math.cos(a), z + 0.62 * math.sin(a), 0.5)
    parts += _beer_glass(x + 0.12, 0.905, z - 0.08, "e3a52a")
    parts += _beer_glass(x - 0.15, 0.905, z + 0.1, "3b1d10")
    parts.append(ball((x + 0.05, 0.93, z + 0.22), (0.11, 0.03, 0.14), _leather(), 12))  # Somebody's gloves.
    return join(f"Table {index + 1}", parts)


def _high_table():
    x, z = HIGH_TABLE
    parts = [lathe((x, 0, z), rounded(0.28, 0.03, 0.01), _steel(), 20),
             lathe((x, 0.03, z), rounded(0.04, 1.02, 0.01), chrome(), 12),
             lathe((x, 1.04, z), rounded(0.36, 0.05, 0.02), _wood(), 28)]
    parts += _beer_glass(x - 0.1, 1.09, z + 0.12, "f2c867", cloudy=True)
    parts += _beer_glass(x + 0.12, 1.09, z - 0.05, "f3d35b")
    return join("High Table", parts)


def _pool_table():
    """A small pool table with green cloth, balls set up in a triangle and a cue left on it."""
    (x, z), (w, l) = POOL_TABLE, POOL_SIZE
    top = 0.8
    cloth = material("PoolCloth", "2e6e47", 0.9)
    parts = [box((x, top - 0.12, z), (w, 0.2, l), _dark_wood(), 0.03, 2),
             box((x, top - 0.015, z), (w - 0.2, 0.02, l - 0.2), cloth, 0.004)]
    for side in (-1, 1):
        parts.append(box((x + side * (w / 2 - 0.06), top + 0.015, z), (0.12, 0.07, l - 0.08), _dark_wood(), 0.02))
        parts.append(box((x + side * (w / 2 - 0.115), top + 0.012, z), (0.03, 0.05, l - 0.24), cloth, 0.01))
        parts.append(box((x, top + 0.015, z + side * (l / 2 - 0.06)), (w - 0.08, 0.07, 0.12), _dark_wood(), 0.02))
        parts.append(box((x, top + 0.012, z + side * (l / 2 - 0.115)), (w - 0.24, 0.05, 0.03), cloth, 0.01))
        for end in (-1, 1):
            parts.append(box((x + side * (w / 2 - 0.12), (top - 0.2) / 2, z + end * (l / 2 - 0.15)),
                             (0.14, top - 0.2, 0.14), _dark_wood(), 0.02, 2))
            parts.append(lathe((x + side * (w / 2 - 0.1), top - 0.01, z + end * (l / 2 - 0.1)),
                               rounded(0.06, 0.04, 0.01), _dark(), 14))
        parts.append(lathe((x + side * (w / 2 - 0.09), top - 0.01, z), rounded(0.055, 0.04, 0.01), _dark(), 14))
    colours = ["f6c62b", "2a52a8", "c8342b", "6a2a8a", "e2702a", "2e7d46", "8a2a2a", "1a1a1a", "f6c62b", "2a52a8"]
    ball_y, radius, k = top + 0.03, 0.028, 0
    for row in range(4):
        for col in range(row + 1):
            bx = x + (col - row / 2) * radius * 2.05
            parts.append(ball((bx, ball_y, z + 0.45 + row * radius * 1.8), (radius,) * 3,
                              material("PoolBall" + colours[k], colours[k], 0.15), 10))
            k += 1
    parts.append(ball((x + 0.1, ball_y, z - 0.55), (radius,) * 3, material("PoolBallWhite", "f4f1e8", 0.15), 10))
    parts.append(tube([(x - 0.35, top + 0.04, z - 0.95), (x + 0.12, top + 0.04, z - 0.15)], 0.011, _wood(), 8, 0))
    return join("Pool Table", parts)


def _pool_lamp():
    """A long green shade on two chains over the pool table."""
    x, z = POOL_TABLE
    y = 1.85
    shade = material("PoolShade", "1f4a32", 0.35)
    parts = [box((x, y + 0.08, z), (0.36, 0.16, 1.3), shade, 0.04, 3),
             box((x, y - 0.002, z), (0.3, 0.01, 1.22), lamp_glow(), 0.002, 1),
             box((x, y + 0.165, z), (0.12, 0.01, 1.32), brass(), 0.003)]
    for end in (-0.45, 0.45):
        parts.append(tube([(x, y + 0.16, z + end), (x, TOP - 0.2, z + end)], 0.008, chrome(), 6, 0))
    return join("Pool Lamp", parts)


def _cue_rack():
    """Four cues on the front wall, left of the way out."""
    x0, z = -3.1, FRONT + 0.03
    parts = [box((x0, 0.45, z + 0.03), (0.55, 0.06, 0.06), _wood(), 0.01),
             box((x0, 1.85, z + 0.03), (0.55, 0.06, 0.06), _wood(), 0.01)]
    for k in range(4):
        x = x0 - 0.18 + k * 0.12
        parts.append(tube([(x, 0.47, z + 0.06), (x, 1.95, z + 0.06)], 0.012, _wood(), 8, 0))
        parts.append(tube([(x, 0.47, z + 0.06), (x, 0.9, z + 0.06)], 0.015, _leather(), 8, 0))
    return join("Cue Rack", parts)


def _bike_on_stand():
    """The house cruiser on a low stand of chequer plate, behind a red rope."""
    (x, z), (w, l) = BIKE_STAND, BIKE_STAND_SIZE
    parts = [box((x, 0.06, z), (w, 0.12, l), _plate_steel(), 0.02, 2),
             box((x, 0.06, z), (w + 0.04, 0.06, l + 0.04), _steel(), 0.01)]
    posts = [(x - w / 2 - 0.12, z - l / 2 + 0.1), (x - w / 2 - 0.12, z), (x - w / 2 - 0.12, z + l / 2 - 0.1)]
    for px, pz in posts:
        parts.append(lathe((px, 0, pz), rounded(0.1, 0.03, 0.01), chrome(), 14))
        parts.append(lathe((px, 0.02, pz), rounded(0.022, 0.86, 0.008), chrome(), 10))
        parts.append(ball((px, 0.9, pz), (0.04, 0.04, 0.04), chrome(), 10))
    rope = material("VelvetRope", "8f1d24", 0.8)
    for (ax, az), (bx, bz) in zip(posts, posts[1:]):
        parts.append(tube([(ax, 0.84, az), (ax, 0.68, (az + bz) / 2), (bx, 0.84, bz)], 0.018, rope, 8, 6))
    look = Look(frame=_steel(), tank=material("BikeTank", "b3261e", 0.25, 0.3), chrome=chrome(), tyre=_rubber(),
                seat=_leather(), lamp=lamp_glow(), tail=material("BikeTail", "e5332a", 0.3, glow="ff3020"),
                engine=material("BikeEngine", "54585c", 0.35, 0.7))
    parts.append(motorcycle((x, 0.12, z), 180, look, lean=0))
    return join("Bike On Stand", parts)


def _tyre(position, look_along_x, radius=0.33, fat=0.08):
    ring = [(radius - fat + fat * math.cos(a), fat * math.sin(a)) for a in (math.tau * k / 10 for k in range(11))]
    turn = dict(roll=90) if look_along_x else dict(tilt=90)
    return [lathe(position, ring, _rubber(), 28, **turn),
            lathe(position, [(radius - fat * 1.6, -0.02), (radius - fat * 1.6, 0.02)], _rubber(), 28, **turn)]


def _wall_tyres():
    """Two old tyres hung over the bike, on pegs in the right wall."""
    parts = []
    for z in (-2.85, -1.55):
        parts += _tyre((RIGHT - 0.09, 1.6, z), True)
        parts.append(tube([(RIGHT, 1.87, z), (RIGHT - 0.12, 1.87, z)], 0.015, _steel(), 6, 0))
    return join("Wall Tyres", parts)


def _plate(centre, inward, colours, seed):
    """A number plate: a bright plate with a dark frame and blocks for its letters. No real plate.

    inward is the way the plate looks into the room: (0, 0, -1) on the back wall, (-1, 0, 0) on the right one.
    """
    background, letters = colours
    nx, _, nz = inward
    # To the right as seen from the room.
    rx, rz = -nz, nx
    w, h = 0.36, 0.16

    def sized(along, tall, thick):
        return (abs(rx) * along + abs(nx) * thick, tall, abs(rz) * along + abs(nz) * thick)

    def moved(across, out):
        return (centre[0] + rx * across + nx * out, centre[1], centre[2] + rz * across + nz * out)

    parts = [box(centre, sized(w, h, 0.012), paint("Plate" + background, background), 0.006, 1),
             box(moved(0, -0.009), sized(w + 0.02, h + 0.02, 0.008), _steel(), 0.003, 1)]
    rng = np.random.default_rng(seed)
    for k in range(6):
        if k == 2:
            continue
        tall = 0.07 + 0.01 * rng.integers(0, 2)
        parts.append(box(moved(-w / 2 + 0.05 + k * 0.053, 0.008), sized(0.03, tall, 0.004),
                         paint("PlateInk" + letters, letters), 0, 1))
    return parts


PLATE_COLOURS = [("f2efe6", "1d2a4a"), ("f4cf3a", "1c1c1c"), ("e8f0f6", "a3261e"), ("f2efe6", "1c1c1c"),
                 ("cfe3d0", "1f4a32"), ("f6e3c0", "5a2a12")]


def _number_plates():
    """A row of old plates over the bottles, more on the right wall and between the windows."""
    parts, seed = [], 0
    for k in range(9):
        x = -2.05 + k * 0.5
        if 1.75 < x:
            break
        parts += _plate((x, 2.34 + 0.03 * (k % 2), BACK - 0.02), (0, 0, -1), PLATE_COLOURS[k % len(PLATE_COLOURS)], seed)
        seed += 1
    for z, y in ((-0.95, 1.9), (-0.55, 2.3), (-3.15, 2.3)):
        parts += _plate((RIGHT - 0.02, y, z), (-1, 0, 0), PLATE_COLOURS[seed % len(PLATE_COLOURS)], seed)
        seed += 1
    for z, y in ((-1.3, 2.35), (-0.7, 2.35)):
        parts += _plate((LEFT + 0.02, y, z), (1, 0, 0), PLATE_COLOURS[seed % len(PLATE_COLOURS)], seed)
        seed += 1
    return join("Number Plates", parts)


def _tyre_stack():
    """Three tyres on top of each other right of the way out, with a helmet on top."""
    x, z = 1.6, FRONT + 0.42
    ring = [(0.3 + 0.09 * math.cos(a), 0.09 * math.sin(a)) for a in (math.tau * k / 10 for k in range(11))]
    parts = [lathe((x, 0.09 + k * 0.18, z), ring, _rubber(), 26) for k in range(3)]
    parts.append(lathe((x, 0.5, z), [(0, 0), (0.22, 0), (0, 0.005)], _rubber(), 20))
    parts.append(ball((x, 0.56, z), (0.15, 0.14, 0.17), material("Helmet", "1e1e1e", 0.15, 0.2), 16))
    parts.append(box((x, 0.6, z + 0.15), (0.2, 0.06, 0.02), material("Visor", "3a4a55", 0.05, 0.5), 0.01))
    return join("Tyre Stack", parts)


def _chequered_flag():
    """A racing flag over the tyres. Its black and white squares are the same tiles as the floor."""
    x, y, z = 1.6, 1.85, FRONT + 0.02
    parts = [panel((x + 0.4, y - 0.27, z), (-0.8, 0, 0), (0, 0.54, 0), _checker(), 0.1)]
    parts.append(tube([(x + 0.45, y + 0.3, z + 0.02), (x - 0.45, y + 0.3, z + 0.02)], 0.012, chrome(), 6, 0))
    return join("Chequered Flag", parts)


# Strokes of the neon letters in a box 0.6 wide and 1 tall.
LETTERS = {
    "M": [[(0, 0), (0, 1), (0.3, 0.45), (0.6, 1), (0.6, 0)]],
    "O": [[(0.12, 0), (0.48, 0), (0.6, 0.16), (0.6, 0.84), (0.48, 1), (0.12, 1), (0, 0.84), (0, 0.16), (0.12, 0)]],
    "T": [[(0, 1), (0.6, 1)], [(0.3, 1), (0.3, 0)]],
    "P": [[(0, 0), (0, 1), (0.45, 1), (0.6, 0.86), (0.6, 0.64), (0.45, 0.5), (0, 0.5)]],
    "U": [[(0, 1), (0, 0.16), (0.12, 0), (0.48, 0), (0.6, 0.16), (0.6, 1)]],
    "B": [[(0, 0), (0, 1), (0.42, 1), (0.56, 0.88), (0.56, 0.64), (0.42, 0.53), (0, 0.53)],
          [(0.42, 0.53), (0.6, 0.41), (0.6, 0.13), (0.46, 0), (0, 0)]],
}


def _neon_text(text, place, size, colour):
    """place(u, v) gives the point on the wall. Each letter is 0.6 of size wide, with a gap after it."""
    parts = []
    for index, letter in enumerate(text):
        start = index * size * 0.9
        for stroke in LETTERS.get(letter, []):
            parts.append(tube([place(start + u * size, v * size) for u, v in stroke], 0.012, _neon(colour), 8, 2))
    return parts


def _neon_sign():
    """MOTO PUB in red neon on a black board on the back wall, behind the right end of the bar."""
    x0, x1, y0, y1 = 2.42, 3.92, 1.42, 2.38
    z = BACK - 0.04
    parts = [box(((x0 + x1) / 2, (y0 + y1) / 2, BACK - 0.015), (x1 - x0, y1 - y0, 0.03), _dark(), 0.01)]
    def on_wall(u, v, dx, dy):
        return x0 + dx + u, y0 + dy + v, z

    size = 0.3
    parts += _neon_text("MOTO", lambda u, v: on_wall(u, v, 0.17, 0.54), size, RED)
    parts += _neon_text("PUB", lambda u, v: on_wall(u, v, 0.3, 0.12), size, RED)
    # A blue line round it, and small clips that hold the tubes.
    edge = [(x0 + 0.06, y0 + 0.06), (x1 - 0.06, y0 + 0.06), (x1 - 0.06, y1 - 0.06), (x0 + 0.06, y1 - 0.06)]
    parts.append(tube([(ex, ey, z) for ex, ey in edge] + [(edge[0][0], edge[0][1], z)], 0.01, _neon(BLUE), 8, 0))
    return join("Neon Sign", parts)


def _neon_mug():
    """A yellow neon beer mug on the left wall, between the two windows."""
    x, y, z = LEFT + 0.04, 1.62, -1.0
    glow = _neon(AMBER)

    def at(u, v):
        return x, y + v, z + u
    parts = [box((LEFT + 0.015, y + 0.28, z), (0.03, 0.7, 0.62), _dark(), 0.01)]
    parts.append(tube([at(-0.18, 0.0), at(0.14, 0.0), at(0.16, 0.42), at(-0.2, 0.42), at(-0.18, 0.0)], 0.011, glow, 8, 2))
    parts.append(tube([at(0.15, 0.32), at(0.26, 0.3), at(0.26, 0.12), at(0.15, 0.1)], 0.011, glow, 8, 3))
    parts.append(tube([at(-0.22, 0.44), at(-0.12, 0.54), at(-0.02, 0.48), at(0.08, 0.56), at(0.18, 0.45)], 0.011,
                      _neon("fbf6e8"), 8, 3))
    return join("Neon Mug", parts)


def _neon_wheel():
    """A blue neon wheel with wings on the right wall, over the bike."""
    x, y, z = RIGHT - 0.04, 2.2, -2.2
    glow = _neon(BLUE)

    def at(u, v):
        return x, y + v, z + u
    parts = [tube([at(0.16 * math.cos(a), 0.16 * math.sin(a)) for a in (math.tau * k / 16 for k in range(17))],
                  0.01, glow, 8, 0)]
    for k in range(3):
        a = k * math.pi / 3
        parts.append(tube([at(0.15 * math.cos(a), 0.15 * math.sin(a)), at(-0.15 * math.cos(a), -0.15 * math.sin(a))],
                          0.007, glow, 6, 0))
    for side in (-1, 1):
        for k in range(3):
            parts.append(tube([at(side * 0.19, 0.05 - k * 0.05), at(side * (0.42 - k * 0.07), 0.12 - k * 0.07),
                               at(side * (0.5 - k * 0.09), 0.18 - k * 0.08)], 0.009, glow, 8, 2))
    return join("Neon Wheel", parts)


def _dartboard():
    x, y, z = RIGHT - 0.02, 1.73, 0.95
    colours = [("1f1f1f", 0.23), ("e8dcbc", 0.2), ("1f1f1f", 0.17), ("b9322b", 0.12), ("2e7d46", 0.07),
               ("b9322b", 0.025)]
    parts = [box((x - 0.01, y, z), (0.02, 0.7, 0.7), _dark_wood(), 0.01)]
    for k, (colour, radius) in enumerate(colours):
        parts.append(lathe((x - 0.025 - k * 0.003, y, z), [(0, 0), (radius, 0), (radius, 0.02), (0, 0.02)],
                           paint("Dart" + colour, colour), 32, roll=90))
    for k, (dy, dz) in enumerate(((0.05, 0.03), (-0.08, 0.1), (0.12, -0.06))):
        parts.append(tube([(x - 0.04, y + dy, z + dz), (x - 0.13, y + dy + 0.01, z + dz)], 0.004, chrome(), 6))
        parts.append(box((x - 0.15, y + dy + 0.01, z + dz), (0.04, 0.03, 0.004), paint("Flight", "f6b92c"), 0))
    return join("Dartboard", parts)


def _coat_hooks():
    """Hooks by the door with a black leather jacket and a red bandana."""
    x0, y, z = -1.6, 1.75, FRONT + 0.02
    parts = [box((x0, y, z + 0.015), (0.8, 0.1, 0.03), _wood(), 0.01)]
    for k in range(4):
        x = x0 - 0.3 + k * 0.2
        parts.append(tube([(x, y, z + 0.03), (x, y, z + 0.1), (x, y + 0.05, z + 0.12)], 0.01, chrome(), 8, 3))
    parts.append(box((x0 - 0.1, y - 0.38, z + 0.08), (0.42, 0.66, 0.09), _leather(), 0.04, 3))
    for side in (-1, 1):
        parts.append(box((x0 - 0.1 + side * 0.25, y - 0.42, z + 0.08), (0.1, 0.58, 0.08), _leather(), 0.035, 2))
        parts.append(ball((x0 - 0.1 + side * 0.08, y - 0.2, z + 0.13), (0.012, 0.012, 0.006), chrome(), 6))
    parts.append(tube([(x0 - 0.1, y - 0.06, z + 0.13), (x0 - 0.1, y - 0.7, z + 0.13)], 0.006, chrome(), 4, 0))
    parts.append(box((x0 + 0.3, y - 0.12, z + 0.06), (0.16, 0.26, 0.03), paint("Bandana", "b3261e"), 0.02, 2))
    return join("Coat Hooks", parts)


def _door_mat():
    z = FRONT + 0.5
    return join("Door Mat", [
        box((0, 0.008, z), (1.3, 0.016, 0.65), _dark(), 0.006, 2),
        box((0, 0.014, z), (1.16, 0.01, 0.51), material("MatRed", "8f2c22", 0.95), 0.003, 1),
    ])
