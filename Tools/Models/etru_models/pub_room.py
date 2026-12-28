"""The pub "Kod pune bešike": a bar with five beers along the back wall and the exit behind the player."""
import math

import bpy

from . import light, room
from .kit import ball, box, group, join, lathe, reset, rounded, tube
from .materials import brass, chrome, clear_glass, material, paint, planks, plastic
from .props import lamp_glow, pendant_lamp, radiator, wall_clock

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
LAMPS = [(-1.4, BAR_Z - 0.1), (0.8, BAR_Z - 0.1), (-2.5, -1.2), (2.4, -1.2)]
TABLES = [(-2.7, -1.6), (-2.6, 0.2)]
HIGH_TABLE = (2.6, -1.1)
WC_DOOR_Z = 2.45


def build(models_folder):
    reset()
    shell, props = group("Shell"), group("Props")
    for part in _walls():
        part.parent = shell
    for part in _furniture():
        part.parent = props

    helpers = [light.lamp((x, TOP - 0.62, z), 45, colour=(1.0, 0.86, 0.66)) for x, z in LAMPS]
    helpers.append(light.lamp((0, 2.2, -2.2), 20, colour=(1.0, 0.9, 0.78)))
    helpers += [light.lamp((LEFT + 0.4, 1.6, (w[0] + w[1]) / 2), 25, colour=(1.0, 0.93, 0.8)) for w in WINDOWS]
    light.bake([o for o in bpy.data.objects if o.type == "MESH"])
    for helper in helpers:
        bpy.data.objects.remove(helper)


def _dark_wood():
    return material("PubWoodDark", "5a2f1b", 0.42)


def _wood():
    return material("PubWood", "8a4a26", 0.35)


def _red():
    return material("PubRed", "9e2f25", 0.5)


def _dark():
    return plastic("DarkPlastic", "2c3338")


def _walls():
    width, depth = RIGHT - LEFT, BACK - FRONT
    lower = material("PubPanel", "6e3a22", 0.4)
    yield room.floor(LEFT, RIGHT, FRONT, BACK, planks("PubPlanks", ["7a4526", "6a3a1f", "86502b"], boards=6), cell=0.1)
    yield room.ceiling(LEFT, RIGHT, FRONT, BACK, TOP, cell=0.25)
    door = ((width - DOOR_WIDTH) / 2, (width + DOOR_WIDTH) / 2, -1, DOOR_HEIGHT)
    windows = [(a - FRONT, b - FRONT, low, high) for a, b, low, high in WINDOWS]
    wc_door = (BACK - WC_DOOR_Z - DOOR_WIDTH / 2, BACK - WC_DOOR_Z + DOOR_WIDTH / 2, -1, DOOR_HEIGHT)
    cell = 0.12
    yield room.wall("Wall Back", (LEFT, 0, BACK), (1, 0, 0), width, TOP, lower, split=1.1, cell=cell)
    yield room.wall("Wall Right", (RIGHT, 0, BACK), (0, 0, -1), depth, TOP, lower, [wc_door], split=1.1, cell=cell)
    yield room.wall("Wall Left", (LEFT, 0, FRONT), (0, 0, 1), depth, TOP, lower, windows, split=1.1, cell=cell)
    yield room.wall("Wall Front", (RIGHT, 0, FRONT), (-1, 0, 0), width, TOP, lower, [door], split=1.1, cell=cell)
    yield room.door_frame(FRONT - 0.045, DOOR_WIDTH, DOOR_HEIGHT)
    yield _wc_door()
    for index, window in enumerate(WINDOWS):
        yield room.left_window(LEFT, window, f"Window {index + 1}")
    yield _beams()


def _wc_door():
    """The pub's own toilet. Somebody else cleans this one, so it stays shut."""
    x, z = RIGHT - 0.03, WC_DOOR_Z
    leaf = material("PubDoorGreen", "2e5a3c", 0.4)
    parts = [box((x, DOOR_HEIGHT / 2, z), (0.045, DOOR_HEIGHT, DOOR_WIDTH), leaf, 0.008)]
    for y, tall in ((1.5, 0.8), (0.55, 0.65)):
        parts.append(box((x - 0.025, y, z), (0.02, tall, 0.64), material("PubDoorPanel", "3c7350", 0.4), 0.01, 3))
    parts.append(tube([(x - 0.03, 1.02, z - 0.36), (x - 0.08, 1.02, z - 0.36), (x - 0.08, 1.02, z - 0.22)],
                      0.012, brass(), 12))
    for side in (-1, 1):
        parts.append(box((x - 0.02, DOOR_HEIGHT / 2, z + side * (DOOR_WIDTH / 2 + 0.045)),
                         (0.15, DOOR_HEIGHT, 0.11), room.white(), 0.015))
    parts.append(box((x - 0.02, DOOR_HEIGHT + 0.05, z), (0.15, 0.1, DOOR_WIDTH + 0.2), room.white(), 0.015))
    return join("WC Door", parts)


def _beams():
    """Dark beams under the ceiling, as in an old tavern."""
    parts = []
    for k in range(5):
        z = FRONT + 0.7 + k * (BACK - FRONT - 1.4) / 4
        parts.append(box((0, TOP - 0.09, z), (RIGHT - LEFT, 0.18, 0.2), _dark_wood(), 0.015, 2))
    return join("Beams", parts)


def _furniture():
    for x, z in LAMPS:
        yield pendant_lamp(x, TOP, z, 0.62, "2e6b45")
    yield _bar()
    yield _bar_gates()
    yield _foot_rail()
    yield _taps()
    yield _cooler()
    yield _back_bar()
    yield _menu_board()
    yield _bar_stools()
    for index, (x, z) in enumerate(TABLES):
        yield _table(x, z, index)
    yield _high_table()
    yield _dartboard()
    yield _barrels()
    yield _coat_hooks()
    yield _door_mat()
    yield radiator(LEFT, -0.95 + 0.6, 9)
    yield wall_clock(-2.6, 2.05, BACK)


def _bar():
    length, middle = BAR_TO - BAR_FROM, (BAR_FROM + BAR_TO) / 2
    front = BAR_Z - BAR_DEPTH / 2
    parts = [
        box((middle, 0.06, BAR_Z + 0.05), (length - 0.04, 0.12, BAR_DEPTH - 0.18), _dark(), 0.01),
        box((middle, BAR_HEIGHT - 0.03, BAR_Z), (length + 0.08, 0.06, BAR_DEPTH + 0.06), _wood(), 0.025, 4),
        box((middle, BAR_HEIGHT - 0.075, front + 0.02), (length + 0.06, 0.04, 0.06), brass(), 0.012),
    ]
    step = length / 6
    for k in range(6):
        x = BAR_FROM + step * (k + 0.5)
        parts.append(box((x, 0.56, BAR_Z), (step - 0.008, 0.96, BAR_DEPTH - 0.04), _dark_wood(), 0.012))
        parts.append(box((x, 0.6, front + 0.02), (step - 0.2, 0.68, 0.026), _wood(), 0.012))
        parts.append(box((x, 0.6, front + 0.005), (step - 0.32, 0.5, 0.012), _red(), 0.006))
    return join("Bar", parts)


def _bar_gates():
    """Half doors between the ends of the bar and the walls. Behind them only the bartender may go."""
    parts = []
    for start, end in ((LEFT, BAR_FROM), (BAR_TO, RIGHT)):
        middle, width = (start + end) / 2, end - start
        parts.append(box((middle, 0.52, BAR_Z), (width - 0.06, 0.9, 0.05), _dark_wood(), 0.012))
        parts.append(box((middle, 0.99, BAR_Z), (width, 0.06, 0.09), _wood(), 0.015))
        for k in range(3):
            parts.append(box((middle - width / 3 + k * width / 3, 0.52, BAR_Z - 0.03), (0.04, 0.8, 0.012), _wood(), 0.004))
    return join("Bar Gates", parts)


def _foot_rail():
    z = BAR_Z - BAR_DEPTH / 2 - 0.16
    parts = [tube([(BAR_FROM + 0.1, 0.18, z), (BAR_TO - 0.1, 0.18, z)], 0.024, brass(), 14)]
    for k in range(5):
        x = BAR_FROM + 0.3 + k * (BAR_TO - BAR_FROM - 0.6) / 4
        parts.append(tube([(x, 0.18, z), (x, 0.12, z + 0.1), (x, 0.12, z + 0.16)], 0.012, brass(), 10, 3))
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
    seat = material("StoolSeat", "9e2f25", 0.55)
    parts = [lathe((x, height - 0.06, z), rounded(0.19, 0.08, 0.03), seat, 20),
             lathe((x, 0, z), rounded(0.2, 0.025, 0.008), _dark(), 20),
             lathe((x, 0.02, z), rounded(0.03, height - 0.08, 0.005), chrome(), 12)]
    parts.append(lathe((x, height * 0.38, z), [(0.15, 0), (0.15, 0.025)], chrome(), 20))
    return parts


def _bar_stools():
    z = BAR_Z - BAR_DEPTH / 2 - 0.42
    parts = []
    for x in (-2.35, 1.3):
        parts += _stool(x, z)
    return join("Bar Stools", parts)


def _table(x, z, index):
    """A round table with three low stools."""
    parts = [lathe((x, 0, z), rounded(0.25, 0.03, 0.01), _dark(), 20),
             lathe((x, 0.03, z), rounded(0.04, 0.68, 0.01), _dark(), 12),
             lathe((x, 0.7, z), rounded(0.42, 0.05, 0.02), _wood(), 28)]
    for k in range(3):
        a = k * math.tau / 3 + index
        parts += _stool(x + 0.62 * math.cos(a), z + 0.62 * math.sin(a), 0.46)
    parts += _beer_glass(x + 0.12, 0.75, z - 0.08, "e3a52a")
    parts += _beer_glass(x - 0.15, 0.75, z + 0.1, "3b1d10")
    parts.append(lathe((x, 0.75, z + 0.15), [(0, 0), (0.09, 0), (0.1, 0.02), (0.09, 0.03), (0, 0.025)],
                       material("Ashtray", "c9d2d4", 0.2, 0.5), 18))
    return join(f"Table {index + 1}", parts)


def _high_table():
    x, z = HIGH_TABLE
    parts = [lathe((x, 0, z), rounded(0.28, 0.03, 0.01), _dark(), 20),
             lathe((x, 0.03, z), rounded(0.04, 1.02, 0.01), _dark(), 12),
             lathe((x, 1.04, z), rounded(0.36, 0.05, 0.02), _wood(), 28)]
    parts += _beer_glass(x - 0.1, 1.09, z + 0.12, "f2c867", cloudy=True)
    parts += _beer_glass(x + 0.12, 1.09, z - 0.05, "f3d35b")
    return join("High Table", parts)


def _dartboard():
    x, y, z = RIGHT - 0.02, 1.73, -0.8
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


def _barrels():
    """Old barrels by the front wall. One serves as a table."""
    parts = []
    for x, z in ((3.45, -3.0), (2.85, -3.05)):
        parts.append(lathe((x, 0, z), [(0, 0), (0.24, 0), (0.29, 0.38), (0.24, 0.76), (0, 0.76)], _wood(), 20))
        for y in (0.12, 0.64):
            parts.append(lathe((x, y, z), [(0.27 - 0.02 * (y > 0.5), 0), (0.27 - 0.02 * (y > 0.5), 0.03)], _dark(), 20))
    parts.append(lathe((3.45, 0.76, -3.0), [(0, 0), (0.24, 0), (0, 0.005)], _dark_wood(), 20))
    return join("Barrels", parts)


def _coat_hooks():
    x0, y, z = -1.6, 1.75, FRONT + 0.02
    parts = [box((x0, y, z + 0.015), (0.8, 0.1, 0.03), _wood(), 0.01)]
    for k in range(4):
        x = x0 - 0.3 + k * 0.2
        parts.append(tube([(x, y, z + 0.03), (x, y, z + 0.1), (x, y + 0.05, z + 0.12)], 0.01, brass(), 8, 3))
    parts.append(box((x0 - 0.1, y - 0.35, z + 0.08), (0.36, 0.62, 0.08), paint("Coat", "4a5a3a"), 0.04, 3))
    parts.append(lathe((x0 + 0.3, y + 0.08, z + 0.12), rounded(0.13, 0.08, 0.03), paint("Cap", "c8342b"), 18))
    return join("Coat Hooks", parts)


def _door_mat():
    z = FRONT + 0.5
    return join("Door Mat", [
        box((0, 0.008, z), (1.3, 0.016, 0.65), _dark(), 0.006, 2),
        box((0, 0.014, z), (1.16, 0.01, 0.51), material("MatRed", "8f2c22", 0.95), 0.003, 1),
    ])
