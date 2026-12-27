"""The hall of the post office, between the entrance and the wall of the toilet room."""
import math

from . import light, room
from .kit import ball, box, group, join, lathe, reset, rounded, tube
from .materials import brass, chrome, clear_glass, material, paint, plastic, tiles, wood
from .props import dry_plant, pedal_bin, pendant_lamp, radiator, wall_clock

import bpy

# Inner faces of the walls. PostOfficeBuilder has the matching colliders.
LEFT, RIGHT, FRONT, BACK, TOP = -3.45, 3.45, -10.4, -2.5, 2.6
CENTRE = -6.45
DOOR_WIDTH, DOOR_HEIGHT = 0.95, 2.1
WINDOWS = [(-9.0, -7.7, 1.0, 2.2), (-5.2, -3.9, 1.0, 2.2)]
LAMPS = [(-0.6, -8.6), (-0.6, -6.45), (-0.6, -4.3)]
COUNTER_X, COUNTER_FROM, COUNTER_TO = 2.1, -8.45, -4.45
ENTRANCE_WIDTH, ENTRANCE_HEIGHT = 1.8, 2.2


def build(models_folder):
    reset()
    shell, props = group("Shell"), group("Props")
    for part in _walls():
        part.parent = shell
    for part in _furniture():
        part.parent = props

    helpers = [light.lamp((x, TOP - 0.62, z), 60, colour=(1.0, 0.94, 0.86)) for x, z in LAMPS]
    helpers.append(light.lamp((2.7, 2.3, CENTRE), 25, colour=(1.0, 0.94, 0.86)))
    helpers += [light.lamp((LEFT + 0.4, 1.7, (w[0] + w[1]) / 2), 25, colour=(1.0, 0.93, 0.8)) for w in WINDOWS]
    light.bake([o for o in bpy.data.objects if o.type == "MESH"])
    for helper in helpers:
        bpy.data.objects.remove(helper)


def _lower():
    return material("WainscotGreen", "6fb0a2", 0.45)


def _navy():
    return material("PostBlue", "274f86", 0.4)


def _yellow():
    return material("PostYellow", "f6b92c", 0.35)


def _walls():
    width, depth = RIGHT - LEFT, BACK - FRONT
    yield room.floor(LEFT, RIGHT, FRONT, BACK,
                     tiles("HallTiles", ["efe0c2", "d99a6c"], 2, "bfae90", roughness=0.22, seed=8), cell=0.1)
    yield room.ceiling(LEFT, RIGHT, FRONT, BACK, TOP, cell=0.25)
    door = ((width - DOOR_WIDTH) / 2, (width + DOOR_WIDTH) / 2, -1, DOOR_HEIGHT)
    entrance = ((width - ENTRANCE_WIDTH) / 2, (width + ENTRANCE_WIDTH) / 2, -1, ENTRANCE_HEIGHT)
    windows = [(a - FRONT, b - FRONT, low, high) for a, b, low, high in WINDOWS]
    cell = 0.12
    yield room.wall("Wall Back", (LEFT, 0, BACK), (1, 0, 0), width, TOP, _lower(), [door], cell=cell)
    yield room.wall("Wall Right", (RIGHT, 0, BACK), (0, 0, -1), depth, TOP, _lower(), cell=cell)
    yield room.wall("Wall Left", (LEFT, 0, FRONT), (0, 0, 1), depth, TOP, _lower(), windows, cell=cell)
    yield room.wall("Wall Front", (RIGHT, 0, FRONT), (-1, 0, 0), width, TOP, _lower(), [entrance], cell=cell)
    for index, window in enumerate(WINDOWS):
        yield room.left_window(LEFT, window, f"Window {index + 1}")
    yield _entrance()


def _entrance():
    """Two glass doors to the street. They stay closed."""
    half, z = ENTRANCE_WIDTH / 2, FRONT - 0.045
    parts = [
        *(box((side * (half + 0.045), ENTRANCE_HEIGHT / 2, z), (0.11, ENTRANCE_HEIGHT, 0.15), room.white(), 0.015)
          for side in (-1, 1)),
        box((0, ENTRANCE_HEIGHT + 0.05, z), (ENTRANCE_WIDTH + 0.2, 0.1, 0.15), room.white(), 0.015),
        box((0, ENTRANCE_HEIGHT / 2, z - 0.045), (ENTRANCE_WIDTH, ENTRANCE_HEIGHT, 0.01), room.bright_glass(), 0),
    ]
    for side in (-1, 1):
        middle = side * half / 2
        for x in (middle - half / 2 + 0.045, middle + half / 2 - 0.045):
            parts.append(box((x, ENTRANCE_HEIGHT / 2, z), (0.085, ENTRANCE_HEIGHT, 0.05), _navy(), 0.01))
        for y, tall in ((0.12, 0.24), (1.0, 0.08), (ENTRANCE_HEIGHT - 0.05, 0.1)):
            parts.append(box((middle, y, z), (half - 0.09, tall, 0.046), _navy(), 0.01))
        x = side * 0.05
        parts.append(tube([(x, 0.95, z + 0.02), (x, 0.95, z + 0.08), (x, 1.45, z + 0.08), (x, 1.45, z + 0.02)],
                          0.013, brass(), 12))
    return join("Entrance", parts)


def _furniture():
    for x, z in LAMPS:
        yield pendant_lamp(x, TOP, z, 0.5, "e8782a")
    yield _counter()
    yield _counter_glass()
    yield _computer()
    yield _scale()
    yield _bell_and_stamps()
    yield _letter_shelf(-7.62)
    yield _letter_shelf(-5.9)
    yield _parcels()
    yield _queue()
    yield _bench()
    yield _mailbox()
    yield _notice_board()
    yield radiator(LEFT, -4.55, 11)
    yield wall_clock(-1.9, 2.02, BACK)
    yield dry_plant(-3.05, -2.95)
    yield pedal_bin(1.35, -2.85)
    yield _door_mat()


def _counter():
    length, middle = COUNTER_TO - COUNTER_FROM, (COUNTER_FROM + COUNTER_TO) / 2
    x = COUNTER_X
    parts = [
        box((x, 0.06, middle), (0.42, 0.12, length - 0.06), plastic("DarkPlastic", "2c3338"), 0.01),
        box((x, 1.07, middle), (0.56, 0.06, length + 0.04), wood(), 0.022, 4),
    ]
    # Four modules with a sunk panel each.
    step = length / 4
    for k in range(4):
        z = COUNTER_FROM + step * (k + 0.5)
        parts.append(box((x, 0.58, z), (0.46, 0.94, step - 0.006), _navy(), 0.012))
        parts.append(box((x - 0.23, 0.6, z), (0.026, 0.68, step - 0.2), material("PostBlueLight", "3b6cab", 0.4), 0.012))
        parts.append(box((x - 0.245, 0.6, z), (0.014, 0.2, 0.28), _yellow(), 0.006))
        # The flap of an envelope, made from two strips.
        for side in (-1, 1):
            parts.append(box((x - 0.253, 0.635, z + side * 0.066), (0.006, 0.014, 0.15), _navy(), 0.002, 1,
                             tilt=side * 32))
    parts.append(box((x - 0.2, 1.0, middle), (0.09, 0.05, length), _yellow(), 0.012))
    return join("Counter", parts)


def _counter_glass():
    parts = []
    for start, end in ((-8.4, -7.5), (-6.2, -5.35), (-5.3, -4.5)):
        z, width = (start + end) / 2, end - start
        for edge in (start, end):
            parts.append(box((COUNTER_X, 1.5, edge), (0.035, 0.8, 0.035), wood(), 0.01))
        parts.append(box((COUNTER_X, 1.9, z), (0.045, 0.04, width + 0.035), wood(), 0.012))
        parts.append(box((COUNTER_X, 1.56, z), (0.01, 0.66, width - 0.03), clear_glass(), 0))
        parts.append(box((COUNTER_X, 1.23, z), (0.03, 0.025, width), wood(), 0.008))
    return join("Counter Glass", parts)


def _computer():
    x, y, z = COUNTER_X + 0.04, 1.1, -7.95
    beige = material("OldBeige", "d8ccab", 0.55)
    dark = plastic("DarkPlastic", "2c3338")
    return join("Computer", [
        box((x, y + 0.02, z), (0.26, 0.04, 0.3), beige, 0.012),
        lathe((x, y + 0.035, z), rounded(0.07, 0.04, 0.008), beige, 18),
        box((x + 0.05, y + 0.235, z), (0.16, 0.33, 0.38), beige, 0.03, 4),
        box((x - 0.08, y + 0.23, z), (0.16, 0.25, 0.28), beige, 0.05, 4),
        box((x + 0.128, y + 0.25, z), (0.012, 0.24, 0.3), dark, 0.005),
        *(box((x - 0.162, y + 0.17 + k * 0.03, z), (0.004, 0.012, 0.18), dark, 0) for k in range(5)),
    ])


def _scale():
    x, y, z = COUNTER_X, 1.1, -5.75
    return join("Parcel Scale", [
        box((x, y + 0.04, z), (0.3, 0.08, 0.3), material("ScaleRed", "c8432b", 0.35), 0.025, 4),
        lathe((x, y + 0.075, z), rounded(0.03, 0.04, 0.006), chrome(), 16),
        box((x, y + 0.118, z), (0.32, 0.016, 0.32), chrome(), 0.007),
        box((x, y + 0.19, z), (0.2, 0.13, 0.24), material("Carton", "c89a63", 0.8), 0.006),
        box((x, y + 0.256, z), (0.202, 0.003, 0.04), material("Tape", "e6cf9f", 0.4), 0),
    ])


def _bell_and_stamps():
    x, y, dark = COUNTER_X - 0.14, 1.1, plastic("DarkPlastic", "2c3338")
    paper = paint("Paper", "fffaf0")
    parts = [
        lathe((x, y, -6.45), rounded(0.05, 0.014, 0.005), dark, 24),
        lathe((x, y + 0.014, -6.45), [(0.046, 0), (0.046, 0.006), (0.04, 0.026), (0.022, 0.04), (0, 0.043)], brass(), 24),
        lathe((x, y + 0.055, -6.45), rounded(0.009, 0.014, 0.004), brass(), 12),
        box((COUNTER_X + 0.1, y + 0.012, -6.72), (0.11, 0.024, 0.16), dark, 0.008),
        box((COUNTER_X + 0.1, y + 0.025, -6.72), (0.085, 0.004, 0.13), material("Ink", "4a3f8f", 0.6), 0.001, 1),
        lathe((COUNTER_X + 0.1, y, -6.92), [(0, 0), (0.026, 0), (0.026, 0.018), (0.011, 0.03), (0.011, 0.06),
                                            (0.02, 0.08), (0.014, 0.1), (0, 0.104)], wood(), 18),
    ]
    for k in range(5):
        parts.append(box((COUNTER_X + 0.02 + 0.004 * k, y + 0.003 + k * 0.005, -7.2), (0.13, 0.005, 0.2), paper, 0,
                         turn=k * 5 - 8))
    return join("Bell And Stamps", parts)


def _letter_shelf(z):
    """Pigeon holes with letters behind the clerk."""
    x, width, height, columns, rows = RIGHT - 0.15, 1.6, 1.68, 6, 7
    parts = [box((x + 0.13, height / 2, z), (0.02, height, width), material("ShelfBack", "8a5630", 0.6), 0)]
    for k in range(columns + 1):
        parts.append(box((x, height / 2, z - width / 2 + width * k / columns), (0.28, height, 0.022), wood(), 0.005, 2))
    for k in range(rows + 1):
        parts.append(box((x - 0.002, 0.02 + (height - 0.03) * k / rows, z), (0.284, 0.022, width + 0.02), wood(), 0.005, 2))
    colours = [paint("Paper", "fffaf0"), paint("EnvelopeBlue", "a9c9e2"), paint("EnvelopePink", "efb9a4"), _yellow()]
    for column in range(columns):
        for row in range(rows):
            seed = (column * 7 + row * 5 + int(-z * 10)) % 11
            cell_z = z - width / 2 + width * (column + 0.5) / columns
            base = 0.035 + (height - 0.03) * row / rows
            for k in range(seed % 5):
                parts.append(box((x - 0.02 - 0.008 * (k % 2), base + 0.008 + k * 0.015, cell_z + 0.012 * ((k + seed) % 3 - 1)),
                                 (0.2, 0.012, 0.19), colours[(seed + k) % 4], 0))
    return join("Letter Shelf", parts)


def _parcels():
    carton, tape = material("Carton", "c89a63", 0.8), material("Tape", "e6cf9f", 0.4)
    dark_carton, string = material("CartonDark", "a9743f", 0.8), material("String", "c8432b", 0.7)
    parts = []

    def parcel(x, y, z, size, turn, surface, band):
        parts.append(box((x, y + size[1] / 2, z), size, surface, 0.01, 2, turn=turn))
        parts.append(box((x, y + size[1] / 2, z), (size[0] + 0.004, size[1] + 0.004, 0.045), band, 0, turn=turn))

    parcel(3.05, 0, -4.35, (0.5, 0.4, 0.5), 6, carton, tape)
    parcel(3.08, 0.4, -4.38, (0.38, 0.28, 0.42), -10, dark_carton, string)
    parcel(3.05, 0.68, -4.36, (0.26, 0.18, 0.28), 18, carton, string)
    parcel(3.05, 0, -3.72, (0.42, 0.55, 0.46), -5, dark_carton, tape)
    parcel(3.0, 0.55, -3.74, (0.3, 0.2, 0.36), 12, carton, tape)
    parcel(3.02, 0, -8.98, (0.52, 0.36, 0.56), 4, carton, string)
    parcel(3.05, 0.36, -8.95, (0.34, 0.3, 0.36), -14, dark_carton, tape)
    return join("Parcels", parts)


def _queue():
    x, posts = 0.95, (CENTRE - 1.5, CENTRE, CENTRE + 1.5)
    velvet = material("VelvetRed", "b9322b", 0.75)
    parts = []
    for z in posts:
        parts += [
            lathe((x, 0, z), [(0, 0), (0.15, 0), (0.155, 0.01), (0.14, 0.025), (0.05, 0.045), (0.024, 0.06)], brass(), 28),
            lathe((x, 0.05, z), rounded(0.024, 0.83, 0.005), brass(), 18),
            lathe((x, 0.8, z), rounded(0.036, 0.05, 0.01), brass(), 18),
            ball((x, 0.905, z), (0.038, 0.038, 0.038), brass(), 18),
        ]
    for start, end in zip(posts, posts[1:]):
        rope = []
        for k in range(13):
            t = k / 12
            rope.append((x, 0.825 - 0.2 * 4 * t * (1 - t), start + 0.03 + (end - start - 0.06) * t))
        parts.append(tube(rope, 0.02, velvet, 10, 0))
    return join("Queue Posts", parts)


def _bench():
    x, legs = -3.0, plastic("DarkPlastic", "2c3338")
    parts = []
    for k in range(4):
        parts.append(box((x - 0.18 + k * 0.12, 0.455, CENTRE), (0.105, 0.045, 2.4), wood(), 0.014, 3))
    for z in (CENTRE - 0.95, CENTRE, CENTRE + 0.95):
        parts.append(tube([(x - 0.19, 0, z), (x - 0.19, 0.42, z), (x + 0.19, 0.42, z), (x + 0.19, 0, z)], 0.02, legs, 12, 5))
    return join("Bench", parts)


def _mailbox():
    """The classic yellow box for letters."""
    x, z = -2.35, FRONT + 0.24
    return join("Mailbox", [
        box((x, 0.05, z), (0.36, 0.1, 0.3), plastic("DarkPlastic", "2c3338"), 0.02),
        box((x, 0.62, z), (0.46, 1.08, 0.38), _yellow(), 0.05, 5),
        box((x, 1.14, z), (0.5, 0.1, 0.42), _yellow(), 0.045, 5),
        box((x, 0.97, z + 0.192), (0.32, 0.035, 0.012), plastic("DarkPlastic", "2c3338"), 0.005),
        box((x, 1.0, z + 0.205), (0.36, 0.03, 0.045), _navy(), 0.01, tilt=-18),
        box((x, 0.55, z + 0.19), (0.32, 0.5, 0.016), material("PostYellowDark", "e5a21c", 0.4), 0.007),
        lathe((x + 0.12, 0.55, z + 0.196), rounded(0.018, 0.01, 0.003), chrome(), 14, tilt=90),
        # An envelope sign.
        box((x, 0.66, z + 0.2), (0.2, 0.13, 0.008), paint("Paper", "fffaf0"), 0.003, 1),
        *(box((x + side * 0.048, 0.69, z + 0.2055), (0.115, 0.009, 0.004), _navy(), 0.001, 1, roll=side * -30)
          for side in (-1, 1)),
    ])


def _notice_board():
    x, y, z = LEFT, 1.9, CENTRE
    parts = [
        box((x + 0.012, y, z), (0.024, 0.62, 1.5), wood(), 0.01),
        box((x + 0.022, y, z), (0.012, 0.54, 1.42), material("Cork", "c79a62", 0.95), 0.002, 1),
    ]
    papers = [("fffaf0", -0.52, 0.06, 0.2, 0.28, 4), ("f6b92c", -0.27, -0.06, 0.18, 0.18, -6),
              ("a9c9e2", 0.0, 0.07, 0.24, 0.17, 3), ("efb9a4", 0.02, -0.14, 0.15, 0.15, -4),
              ("fffaf0", 0.3, -0.02, 0.2, 0.28, -3), ("8cc27a", 0.55, 0.07, 0.17, 0.2, 7)]
    for k, (colour, across, up, wide, tall, tilt) in enumerate(papers):
        parts.append(box((x + 0.03, y + up, z + across), (0.003, tall, wide), paint("Notice" + colour, colour), 0,
                         tilt=tilt))
        parts.append(ball((x + 0.034, y + up + tall / 2 - 0.02, z + across), (0.01, 0.01, 0.01),
                          plastic("TapRed", "d8412f") if k % 2 else plastic("TapBlue", "2f72c4"), 10))
        for line in range(3):
            parts.append(box((x + 0.0318, y + up - 0.01 - line * 0.03, z + across), (0.001, 0.008, wide * 0.65),
                             plastic("DarkPlastic", "2c3338"), 0, tilt=tilt))
    return join("Notice Board", parts)


def _door_mat():
    z = FRONT + 0.55
    return join("Door Mat", [
        box((0, 0.008, z), (1.5, 0.016, 0.75), plastic("DarkPlastic", "2c3338"), 0.006, 2),
        box((0, 0.014, z), (1.36, 0.01, 0.61), material("MatBrown", "8b6a45", 0.95), 0.003, 1),
    ])
