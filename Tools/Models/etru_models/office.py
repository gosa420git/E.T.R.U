"""The office of E.T.R.U. Gordan starts in front of the boss's desk and the exit is behind him.

The boss's toilet stands in the room itself, with its back to the back wall and nothing around it.
Gordan's own desk stands in front of the window on the right wall, and he sits with his back to it.
"""
import math

import bpy

from . import entrance, light, room
from .kit import ball, box, group, join, lathe, reset, rounded, tube
from .materials import brass, chrome, material, paint, planks, plastic, porcelain, wood
from .props import pedal_bin, pendant_lamp, radiator, toilet_for_light, wall_clock

# Inner faces of the walls. OfficeBuilder has the matching colliders.
LEFT, RIGHT, FRONT, BACK, TOP = -2.45, 2.45, -2.45, 2.45, 2.6
DOOR_WIDTH, DOOR_HEIGHT = entrance.size("office")
WINDOW = (-1.3, 0.2, 1.0, 2.2)
WINDOW_RIGHT = (-1.75, -0.25, 1.0, 2.2)
DESK_Z, DESK_HEIGHT = 0.85, 0.76
CABINET = (-2.05, 1.6)
LAMP = (0.0, 0.55)
# Middle of the boss's toilet. Its tank touches the back wall.
TOILET = (1.2, BACK - 0.5)
BIN = (0.65, 2.15)
# Gordan's desk runs along the right wall. His chair stands between it and the window.
GORDAN_DESK = (1.35, -1.0)
GORDAN_CHAIR = (2.0, -1.0)
# Length of his desk along the wall. It leaves a way past it to the toilet.
GORDAN_DESK_LENGTH = 1.4
COAT_RACK = (-2.05, -2.05)
WATER_COOLER = (2.2, -2.15)
CITY_MAP_Z = 0.82


def build(models_folder):
    reset()
    shell, props = group("Shell"), group("Props")
    for part in _walls():
        part.parent = shell
    for part in _furniture():
        part.parent = props

    helpers = toilet_for_light(models_folder, *TOILET)
    helpers += [
        light.lamp((LAMP[0], TOP - 0.6, LAMP[1]), 55, colour=(1.0, 0.94, 0.86)),
        light.lamp((0, 2.2, -1.5), 22, colour=(1.0, 0.94, 0.86)),
        light.lamp((LEFT + 0.4, 1.7, -0.55), 25, colour=(1.0, 0.93, 0.8)),
        light.lamp((RIGHT - 0.4, 1.7, -1.0), 25, colour=(1.0, 0.93, 0.8)),
    ]
    light.bake([o for o in bpy.data.objects if o.type == "MESH" and o not in helpers])
    for helper in helpers:
        bpy.data.objects.remove(helper)


def _dark():
    return plastic("DarkPlastic", "2c3338")


def _orange():
    return material("VanOrange", "ef8a26", 0.4)


def _walls():
    width, depth = RIGHT - LEFT, BACK - FRONT
    lower = material("WainscotGreen", "6fb0a2", 0.45)
    yield room.floor(LEFT, RIGHT, FRONT, BACK, planks("OfficePlanks", ["b9804a", "a8703d", "c48d55"]), cell=0.08)
    yield room.ceiling(LEFT, RIGHT, FRONT, BACK, TOP, cell=0.2)
    window = (WINDOW[0] - FRONT, WINDOW[1] - FRONT, WINDOW[2], WINDOW[3])
    door = ((width - DOOR_WIDTH) / 2, (width + DOOR_WIDTH) / 2, -1, DOOR_HEIGHT)
    yield room.wall("Wall Back", (LEFT, 0, BACK), (1, 0, 0), width, TOP, lower, split=0.95)
    window_right = (BACK - WINDOW_RIGHT[1], BACK - WINDOW_RIGHT[0], WINDOW_RIGHT[2], WINDOW_RIGHT[3])
    yield room.wall("Wall Right", (RIGHT, 0, BACK), (0, 0, -1), depth, TOP, lower, [window_right], split=0.95)
    yield room.wall("Wall Left", (LEFT, 0, FRONT), (0, 0, 1), depth, TOP, lower, [window], split=0.95)
    yield room.wall("Wall Front", (RIGHT, 0, FRONT), (-1, 0, 0), width, TOP, lower, [door], split=0.95)
    # The way out: the same door as seen from the street (entrance.py, "office").
    yield join("Entrance", entrance.inside("office", 0, FRONT, 1, room.bright_glass))
    yield room.left_window(LEFT, WINDOW)
    yield room.right_window(RIGHT, WINDOW_RIGHT)


def _furniture():
    yield pendant_lamp(LAMP[0], TOP, LAMP[1], 0.48, "1f6f72")
    yield _blinds()
    yield _rug()
    yield _desk()
    yield _desk_things()
    yield _chair("Chair", 0.05, 1.62, 0)
    yield _gordan_desk()
    yield _gordan_desk_things()
    yield _chair("Gordan Chair", *GORDAN_CHAIR, -math.pi / 2)
    yield _cabinet()
    yield _coat_rack()
    yield _water_cooler()
    yield _plunger_rack()
    yield _city_map()
    yield _boxes()
    yield _poster_frame()
    yield radiator(LEFT, -0.55, 11)
    yield pedal_bin(*BIN)
    yield wall_clock(-1.45, 1.95, BACK)


def _blinds():
    x, (z0, z1, _, y1) = LEFT + 0.055, WINDOW
    slat = material("Blinds", "f0dfb8", 0.55)
    middle, width = (z0 + z1) / 2, z1 - z0 + 0.06
    parts = [box((x, y1 + 0.03, middle), (0.06, 0.06, width), slat, 0.012)]
    for k in range(9):
        parts.append(box((x, y1 - 0.03 - k * 0.048, middle), (0.05, 0.005, width - 0.03), slat, 0, roll=28))
    for z in (z0 + 0.25, z1 - 0.25):
        parts.append(tube([(x, y1, z), (x, y1 - 0.42, z)], 0.003, room.white(), 6))
    parts.append(tube([(x + 0.03, y1, z1 - 0.08), (x + 0.03, y1 - 0.75, z1 - 0.08)], 0.003, room.white(), 6))
    parts.append(lathe((x + 0.03, y1 - 0.8, z1 - 0.08), rounded(0.01, 0.05, 0.004), wood(), 10))
    return join("Blinds", parts)


def _rug():
    colours = [_orange(), paint("RugCream", "f3dfb4"), paint("RugTeal", "2d7f80"), paint("RugCream", "f3dfb4"),
               _orange()]
    parts = []
    for k, colour in enumerate(colours):
        outer = 1.35 - k * 0.24
        inner = 0 if k == len(colours) - 1 else outer - 0.24
        height = 0.012
        profile = [(outer, 0 if k == 0 else height), (outer, height), (inner, height)]
        parts.append(lathe((0, 0, 0.35), profile, colour, 48))
    return join("Rug", parts)


def _desk():
    z, top = DESK_Z, DESK_HEIGHT
    front = material("DeskDark", "8f5527", 0.5)
    parts = [box((0, top - 0.025, z), (1.7, 0.05, 0.8), wood(), 0.018, 4)]
    for side in (-1, 1):
        x = side * 0.58
        parts.append(box((x, 0.38, z), (0.46, 0.64, 0.7), wood(), 0.012))
        parts.append(box((x, 0.035, z), (0.42, 0.07, 0.64), _dark(), 0.008))
        # Drawers on Gordan's side of the desk.
        for k in range(3):
            y = 0.17 + k * 0.2
            parts.append(box((x, y, z + 0.352), (0.4, 0.18, 0.02), front, 0.009))
            parts.append(ball((x, y, z + 0.372), (0.016, 0.016, 0.016), brass(), 14))
        parts.append(box((x, 0.38, z - 0.352), (0.36, 0.5, 0.018), front, 0.009))
    parts.append(box((0, 0.46, z - 0.3), (0.72, 0.46, 0.03), front, 0.006))
    return join("Desk", parts)


def _desk_things():
    y, z = DESK_HEIGHT, DESK_Z
    paper = paint("Paper", "fffaf0")
    parts = [
        # Desk lamp.
        lathe((-0.66, y, z + 0.12), rounded(0.085, 0.022, 0.008), _orange(), 28),
        tube([(-0.66, y + 0.02, z + 0.12), (-0.7, y + 0.24, z + 0.16), (-0.55, y + 0.42, z + 0.1)], 0.009, brass(), 10, 4),
        lathe((-0.52, y + 0.35, z + 0.085), [(0.088, 0), (0.09, 0.006), (0.055, 0.075), (0.028, 0.1), (0, 0.105)],
              _orange(), 24, roll=-18),
        ball((-0.52, y + 0.365, z + 0.085), (0.034, 0.034, 0.034),
             material("LampGlow", "fff1d0", 0.4, glow="ffdf9e", glow_strength=3.0), 14),
        # Coffee mug.
        lathe((-0.2, y, z - 0.2), [(0, 0), (0.036, 0), (0.041, 0.008), (0.041, 0.09), (0.038, 0.094), (0.035, 0.09),
                                   (0.035, 0.07), (0, 0.07)], material("MugTeal", "2f8f8c", 0.25), 24),
        lathe((-0.2, y + 0.072, z - 0.2), [(0.035, 0), (0, 0.001)], material("Coffee", "3b2314", 0.2), 20),
        tube([(-0.162, y + 0.075, z - 0.2), (-0.125, y + 0.07, z - 0.2), (-0.125, y + 0.025, z - 0.2),
              (-0.162, y + 0.02, z - 0.2)], 0.007, material("MugTeal", "2f8f8c", 0.25), 10, 4),
        # Desk pad and pencils.
        box((0.0, y + 0.003, z + 0.16), (0.52, 0.006, 0.34), material("PadGreen", "2d6b57", 0.7), 0.002, 1),
        lathe((0.62, y, z + 0.2), rounded(0.035, 0.1, 0.004), _dark(), 20),
    ]
    for k, colour in enumerate(("f6b92c", "d8412f", "2f72c4")):
        parts.append(lathe((0.612 + k * 0.009, y + 0.02, z + 0.195 + 0.008 * (k % 2)), rounded(0.004, 0.16 + 0.012 * k, 0.001),
                           paint("Pencil" + colour, colour), 8, roll=k * 7 - 7))
    # Files and papers.
    for k, colour in enumerate(("d8412f", "2f72c4", "f6b92c", "5aa05a")):
        parts.append(box((-0.4, y + 0.014 + k * 0.026, z - 0.12), (0.24, 0.022, 0.31), paint("File" + colour, colour),
                         0.004, 1, turn=k * 6 - 9))
        parts.append(box((-0.396, y + 0.014 + k * 0.026, z - 0.12), (0.242, 0.014, 0.32), paper, 0, turn=k * 6 - 9))
    for k in range(4):
        parts.append(box((0.02, y + 0.012 + k * 0.004, z + 0.16), (0.21, 0.004, 0.297), paper, 0, turn=k * 4 - 5))
    return join("Desk Things", parts)


def _chair(name, x, z, turn):
    """An office chair that faces -z, turned by turn (radians, Blender's z axis) around its foot."""
    leather = material("ChairLeather", "b5502a", 0.5)
    parts = [
        box((x, 0.48, z), (0.5, 0.09, 0.48), leather, 0.04, 5),
        box((x, 0.84, z + 0.23), (0.46, 0.56, 0.08), leather, 0.038, 5, tilt=6),
        lathe((x, 0.12, z), rounded(0.028, 0.34, 0.005), chrome(), 18),
        tube([(x, 0.42, z + 0.05), (x, 0.42, z + 0.29), (x, 0.62, z + 0.285)], 0.018, _dark(), 10),
    ]
    for side in (-1, 1):
        parts.append(tube([(x + side * 0.2, 0.46, z), (x + side * 0.285, 0.46, z), (x + side * 0.285, 0.69, z)], 0.013,
                          chrome(), 10, 4))
        parts.append(box((x + side * 0.285, 0.7, z), (0.055, 0.035, 0.28), _dark(), 0.016))
    for k in range(5):
        a = math.tau * k / 5 + 0.3
        tip = (x + 0.27 * math.cos(a), 0.07, z + 0.27 * math.sin(a))
        parts.append(tube([(x, 0.14, z), tip], 0.017, _dark(), 10, 0))
        parts.append(ball((tip[0], 0.032, tip[2]), (0.03, 0.032, 0.03), _dark(), 12))
    chair = join(name, parts, pivot=(x, 0, z))
    chair.rotation_euler[2] = turn
    return chair


def _gordan_desk():
    """Gordan's own desk, smaller than the boss's. It runs along the right wall and he works facing the room."""
    x, z = GORDAN_DESK
    top = DESK_HEIGHT
    front = material("DeskDark", "8f5527", 0.5)
    half = GORDAN_DESK_LENGTH / 2
    parts = [box((x, top - 0.025, z), (0.7, 0.05, GORDAN_DESK_LENGTH), wood(), 0.018, 4)]
    for side in (-1, 1):
        parts.append(box((x, 0.37, z + side * (half - 0.055)), (0.62, 0.7, 0.05), wood(), 0.01))
    # Drawers on his side, to the right of his knees.
    drawers = z - 0.42
    parts.append(box((x, 0.38, drawers), (0.6, 0.64, 0.4), wood(), 0.012))
    for k in range(3):
        y = 0.17 + k * 0.2
        parts.append(box((x + 0.302, y, drawers), (0.02, 0.18, 0.36), front, 0.009))
        parts.append(ball((x + 0.322, y, drawers), (0.016, 0.016, 0.016), brass(), 14))
    parts.append(box((x - 0.3, 0.46, z + 0.2), (0.03, 0.46, 0.8), front, 0.006))
    return join("Gordan Desk", parts)


def _gordan_desk_things():
    x, z = GORDAN_DESK
    y = DESK_HEIGHT
    paper = paint("Paper", "fffaf0")
    parts = [
        # His mug, in the colour of the van.
        lathe((x + 0.12, y, z + 0.45), [(0, 0), (0.036, 0), (0.041, 0.008), (0.041, 0.09), (0.038, 0.094),
                                       (0.035, 0.09), (0.035, 0.07), (0, 0.07)], _orange(), 24),
        lathe((x + 0.12, y + 0.072, z + 0.45), [(0.035, 0), (0, 0.001)], material("Coffee", "3b2314", 0.2), 20),
        # Job sheets waiting for the inspector.
        box((x + 0.02, y + 0.012, z - 0.05), (0.3, 0.02, 0.24), material("ClipBoard", "8f5527", 0.5), 0.004, 1,
            turn=84),
        box((x + 0.02, y + 0.024, z - 0.05), (0.27, 0.004, 0.2), paper, 0, turn=84),
        # A photo of the van in a frame.
        box((x - 0.22, y + 0.09, z - 0.5), (0.02, 0.17, 0.13), brass(), 0.004, turn=-20),
        box((x - 0.209, y + 0.09, z - 0.5), (0.004, 0.13, 0.095), _orange(), 0, turn=-20),
    ]
    return join("Gordan Desk Things", parts)


def _cabinet():
    x, z = CABINET
    steel, face = material("CabinetGreen", "4d7f78", 0.4), material("CabinetFace", "5f978f", 0.4)
    parts = [box((x, 0.55, z), (0.6, 1.1, 0.9), steel, 0.014)]
    for k in range(3):
        y = 0.2 + k * 0.345
        parts.append(box((x + 0.302, y, z), (0.02, 0.32, 0.84), face, 0.01))
        parts.append(box((x + 0.314, y + 0.075, z), (0.01, 0.05, 0.13), paint("Paper", "fffaf0"), 0.003, 1))
        parts.append(tube([(x + 0.31, y - 0.02, z - 0.07), (x + 0.345, y - 0.02, z - 0.07), (x + 0.345, y - 0.02, z + 0.07),
                           (x + 0.31, y - 0.02, z + 0.07)], 0.007, chrome(), 10, 4))
    return join("Cabinet", parts)


def _coat_rack():
    x, z = COAT_RACK
    # +1 when the rack stands at the left wall, so the jacket always hangs towards the room.
    toward = 1 if x < 0 else -1
    cloth = material("JacketOrange", "ee7d1e", 0.8)
    stripe = material("ReflectiveStripe", "f4f1c0", 0.35)
    parts = [
        lathe((x, 0, z), [(0, 0), (0.2, 0), (0.205, 0.012), (0.18, 0.03), (0.04, 0.05)], wood(), 28),
        lathe((x, 0.03, z), rounded(0.022, 1.7, 0.01), wood(), 18),
        ball((x, 1.76, z), (0.035, 0.035, 0.035), brass(), 16),
    ]
    for k in range(4):
        a = math.tau * k / 4 + 0.75
        dx, dz = math.cos(a), math.sin(a)
        parts.append(tube([(x, 1.55, z), (x + dx * 0.13, 1.55, z + dz * 0.13), (x + dx * 0.15, 1.64, z + dz * 0.15)],
                          0.01, brass(), 10, 4))
    # The work jacket hangs towards the room.
    jx, jz = x + toward * 0.12, z + 0.12
    parts += [
        lathe((jx, 0.82, jz), [(0, 0.0), (0.17, 0.0), (0.185, 0.02), (0.175, 0.3), (0.17, 0.5), (0.13, 0.62), (0.07, 0.7),
                               (0.045, 0.73), (0, 0.73)], cloth, 24, scale=(1.05, 0.62), turn=-45 * toward),
        lathe((jx, 1.0, jz), [(0.186, 0), (0.186, 0.055)], stripe, 24, scale=(1.06, 0.64), turn=-45 * toward),
        lathe((jx, 1.22, jz), [(0.181, 0), (0.18, 0.055)], stripe, 24, scale=(1.06, 0.64), turn=-45 * toward),
    ]
    for side in (-1, 1):
        dx, dz = -toward * side * 0.707, side * 0.707
        shoulder = (jx + dx * 0.13, 1.42, jz + dz * 0.13)
        parts.append(tube([shoulder, (jx + dx * 0.215, 1.2, jz + dz * 0.215), (jx + dx * 0.22, 0.9, jz + dz * 0.22)],
                          0.055, cloth, 14, 5))
    # Cap on the top hook.
    parts.append(lathe((x - toward * 0.03, 1.7, z), [(0.1, 0), (0.105, 0.03), (0.08, 0.08), (0, 0.1)], _orange(), 20))
    return join("Coat Rack", parts)


def _water_cooler():
    """This is where he refills."""
    x, z = WATER_COOLER
    white = room.white()
    water = material("WaterBottle", "78bfe0", 0.12)
    return join("Water Cooler", [
        box((x, 0.46, z), (0.36, 0.92, 0.36), white, 0.035, 4),
        box((x - 0.176, 0.62, z), (0.024, 0.26, 0.26), _dark(), 0.01),
        box((x - 0.2, 0.505, z), (0.07, 0.018, 0.22), chrome(), 0.006),
        *(part for side, colour in ((-1, plastic("TapRed", "d8412f")), (1, plastic("TapBlue", "2f72c4")))
          for part in (box((x - 0.2, 0.7, z + side * 0.055), (0.05, 0.026, 0.028), colour, 0.008),
                       box((x - 0.215, 0.678, z + side * 0.055), (0.016, 0.03, 0.016), colour, 0.005))),
        lathe((x, 0.915, z), [(0.0, 0.0), (0.06, 0), (0.06, 0.03), (0.135, 0.09), (0.145, 0.11), (0.14, 0.17), (0.145, 0.19),
                              (0.14, 0.25), (0.145, 0.27), (0.14, 0.36), (0.11, 0.395), (0, 0.4)], water, 28),
        lathe((x - 0.1, 0.0, z + 0.27), [(0, 0), (0.03, 0), (0.04, 0.1), (0.036, 0.1), (0, 0.02)], paint("Paper", "fffaf0"),
              16),
    ])


def _plunger_rack():
    """Tools of the trade on the right wall."""
    x, y, z = RIGHT, 1.62, 0.95
    rubber = [material("RedRubber", "c8432b", 0.42), _dark(), brass()]
    parts = [box((x - 0.015, y, z), (0.03, 0.12, 1.25), wood(), 0.012)]
    for k, surface in enumerate(rubber):
        at = z - 0.42 + k * 0.42
        for side in (-1, 1):
            parts.append(tube([(x - 0.02, y, at + side * 0.024), (x - 0.1, y, at + side * 0.024)], 0.007, brass(), 8))
        parts.append(lathe((x - 0.1, y + 0.02, at), [(0, 0.0), (0.03, 0.005), (0.056, 0.02), (0.078, 0.055), (0.084, 0.085),
                                                    (0.092, 0.095), (0.09, 0.112), (0.08, 0.116), (0.05, 0.09), (0, 0.08)],
                           surface, 24))
        parts.append(lathe((x - 0.1, y - 0.42, at), rounded(0.0135, 0.45, 0.006), wood(), 14))
    return join("Plunger Rack", parts)


def _city_map():
    """The island with pins where the emergencies were. It hangs on the left wall."""
    x, y, z = LEFT, 1.65, CITY_MAP_Z
    parts = [
        box((x + 0.012, y, z), (0.024, 0.8, 1.1), wood(), 0.01),
        box((x + 0.022, y, z), (0.012, 0.72, 1.02), paint("MapSea", "8cc6dc"), 0.002, 1),
        box((x + 0.029, y + 0.02, z), (0.004, 0.52, 0.8), paint("MapLand", "b9d48a"), 0.0019, 1),
    ]
    face = x + 0.0322
    road = paint("MapRoad", "fff3cf")
    for up in (-0.16, 0.02, 0.2):
        parts.append(box((face, y + up, z), (0.002, 0.022, 0.72), road, 0))
    for across in (-0.34, -0.11, 0.11, 0.34):
        parts.append(box((face, y + 0.02, z + across), (0.0024, 0.38, 0.022), road, 0))
    blocks = [paint("MapHouse", "e59a6b"), paint("MapPark", "86b565")]
    for i, across in enumerate((-0.225, 0.0, 0.225)):
        for j, up in enumerate((-0.07, 0.11)):
            parts.append(box((face, y + up, z + across), (0.003, 0.1, 0.13), blocks[(i + j) % 2], 0))
    for across, up, colour in ((-0.2, 0.13, "d8412f"), (0.24, -0.1, "d8412f"), (0.02, -0.18, "f6b92c"), (0.33, 0.21, "2f72c4")):
        parts.append(ball((face + 0.014, y + up, z + across), (0.015, 0.015, 0.015), plastic("Pin" + colour, colour), 12))
    return join("City Map", parts)


def _boxes():
    carton, tape = material("Carton", "c89a63", 0.8), material("Tape", "e6cf9f", 0.4)
    paper = paint("Paper", "fffaf0")
    x, z = 2.1, 2.08
    parts = [
        box((x, 0.17, z), (0.52, 0.34, 0.42), carton, 0.01, 2, turn=4),
        box((x, 0.342, z), (0.5, 0.003, 0.05), tape, 0, turn=4),
    ]
    for across, up in ((-0.13, 0.345), (0.005, 0.345), (0.14, 0.345), (-0.065, 0.458), (0.07, 0.458), (0.0, 0.571)):
        parts.append(lathe((x + across, up, z - 0.02), [(0.02, 0), (0.058, 0), (0.063, 0.006), (0.063, 0.105), (0.058, 0.111),
                                                        (0.02, 0.111), (0.02, 0.05), (0, 0.05)], paper, 22))
    return join("Boxes", parts)


def _poster_frame():
    """The poster itself is a picture that the scene puts in front of it."""
    y, z = 1.8, BACK  # Its lower edge stays above the tile trim (0.98 m).
    return join("Poster Frame", [box((0, y, z - 0.004), (1.0, 1.45, 0.02), brass(), 0.008)])
