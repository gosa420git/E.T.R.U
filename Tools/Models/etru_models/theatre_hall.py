"""The inside of the theatre: the foyer that Gordan comes into, and the hall with the stage on its right.

The toilet of the job (theatre_toilet.py) stands at the origin and faces -z, into the foyer. Its right wall is the
left wall of the hall, so the play is heard in the toilet and the toilet is heard in the hall.
The audience looks at the stage, towards +x. TheatreBuilder.cs and TheatreModel.cs have the same numbers.
"""
import math

import bpy

from . import light, room
from .kit import ball, box, group, join, lathe, panel, reset, rounded, tube
from .materials import material, paint, planks, plastic, tiles
from .props import lamp_glow
from .theatre_toilet import gold, velvet

# Inner faces of the walls.
FOYER = dict(left=-4.0, right=1.6, front=-10.45, back=-2.45, top=3.4)
# The hall wall stands a hand behind the foyer wall, so the two never cover each other.
HALL = dict(left=1.7, right=19.6, front=-10.45, back=4.55, top=6.5)
TOILET_DOOR = (0.95, 2.1)
# The doorway from the foyer into the hall, in their shared wall: z from, z to, height.
HALL_DOOR = (-7.2, -5.6, 2.5)
STREET_DOOR_X = -1.8
# The stage: its front edge, height, and the opening of the frame around it (z from, z to, top).
STAGE_FRONT, STAGE_HEIGHT = 14.6, 0.9
OPENING = (-7.4, 1.5, 5.4)
# Rows of seats, from the back to the front. Each seat looks at the stage.
ROWS = [5.0 + i for i in range(9)]
SEATS = [-9.4 + k * 0.58 for k in range(10)] + [-2.9 + k * 0.58 for k in range(12)]
CHANDELIERS = [(7.5, -5.6), (7.5, 0.6)]
FOYER_LAMP = (-1.2, -6.4)


def build(models_folder):
    reset()
    shell, props = group("Shell"), group("Props")
    for part in _walls():
        part.parent = shell
    for part in _foyer_things():
        part.parent = props
    for part in _hall_things():
        part.parent = props

    helpers = [light.lamp((x, HALL["top"] - 1.4, z), 900, 0.4, (1.0, 0.86, 0.66)) for x, z in CHANDELIERS]
    # Spotlights on the stage.
    helpers += [light.lamp((STAGE_FRONT + 0.8, 5.0, z), 500, 0.3, (1.0, 0.95, 0.85)) for z in (-5.5, -3.0, -0.5)]
    helpers.append(light.lamp((FOYER_LAMP[0], FOYER["top"] - 0.7, FOYER_LAMP[1]), 220, 0.3, (1.0, 0.85, 0.64)))
    helpers += [light.lamp((-3.6, 2.4, z), 40, colour=(1.0, 0.82, 0.6)) for z in (-8.6, -4.4)]
    light.bake([o for o in bpy.data.objects if o.type == "MESH"], samples=128)
    for helper in helpers:
        bpy.data.objects.remove(helper)


def _wine():
    return material("TheatreWine", "7a1a26", 0.8)


def _panel_wood():
    return material("TheatrePanelWood", "5a2f1b", 0.4)


def _cream():
    return paint("TheatreCream", "eedcb4")


def _wall(name, corner, right, length, top, upper, holes=(), split=1.2, cell=0.3):
    """A wall seen from inside: dark wood below, a gold rail, and the upper colour above."""
    across = tuple(length * r for r in right)
    below = [(a, b, low, min(high, split)) for a, b, low, high in holes if low < split]
    above = [(a, b, low - split, high - split) for a, b, low, high in holes if high > split]
    parts = [panel(corner, across, (0, split, 0), _panel_wood(), cell=cell, holes=below),
             panel((corner[0], split, corner[2]), across, (0, top - split, 0), upper, cell=cell * 1.5, holes=above)]
    inward = (right[2], 0, -right[0])
    cuts = sorted((a, b) for a, b, low, high in holes if low < split < high)
    start = 0.0
    for end_at, next_start in [*cuts, (length, length)]:
        if end_at - start > 0.05:
            mid = (start + end_at) / 2
            centre = [corner[i] + right[i] * mid + inward[i] * 0.02 for i in range(3)]
            size = [abs(right[i]) * (end_at - start) + abs(inward[i]) * 0.04 for i in range(3)]
            parts.append(box((centre[0], split, centre[2]), (size[0], 0.06, size[2]), gold(), 0.01, 1))
        start = next_start
    return join(name, parts)


def _walls():
    f, h = FOYER, HALL
    marble = tiles("FoyerMarble", ["efe6d3", "8a2c32"], 2, "c9b996", roughness=0.15, seed=31)
    carpet = material("HallCarpet", "6e1621", 0.95)
    yield join("Foyer Floor", [panel((f["left"], 0, f["front"]), (f["right"] - f["left"], 0, 0),
                                     (0, 0, f["back"] - f["front"]), marble, cell=0.35)])
    yield join("Hall Floor", [panel((f["right"], 0, h["front"]), (h["right"] - f["right"], 0, 0),
                                    (0, 0, h["back"] - h["front"]), carpet, cell=0.6)])
    yield room.ceiling(f["left"], f["right"], f["front"], f["back"], f["top"], cell=0.5)
    yield join("Hall Ceiling", [panel((h["left"], h["top"], h["back"]), (h["right"] - h["left"], 0, 0),
                                      (0, 0, h["front"] - h["back"]), paint("HallCeiling", "2b2f4a"), cell=1.0)])

    width, depth = f["right"] - f["left"], f["back"] - f["front"]
    door = (-f["left"] - TOILET_DOOR[0] / 2, -f["left"] + TOILET_DOOR[0] / 2, -1, TOILET_DOOR[1])
    hall_door = (f["back"] - HALL_DOOR[1], f["back"] - HALL_DOOR[0], -1, HALL_DOOR[2])
    yield _wall("Foyer Back", (f["left"], 0, f["back"]), (1, 0, 0), width, f["top"], _cream(), [door])
    yield _wall("Foyer Right", (f["right"], 0, f["back"]), (0, 0, -1), depth, f["top"], _cream(), [hall_door])
    yield _wall("Foyer Left", (f["left"], 0, f["front"]), (0, 0, 1), depth, f["top"], _cream())
    yield _wall("Foyer Front", (f["right"], 0, f["front"]), (-1, 0, 0), width, f["top"], _cream())

    width, depth = h["right"] - h["left"], h["back"] - h["front"]
    into_hall = (HALL_DOOR[0] - h["front"], HALL_DOOR[1] - h["front"], -1, HALL_DOOR[2])
    yield _wall("Hall Left", (h["left"], 0, h["front"]), (0, 0, 1), depth, h["top"], _wine(), [into_hall])
    yield _wall("Hall Back", (h["left"], 0, h["back"]), (1, 0, 0), width, h["top"], _wine())
    yield _wall("Hall Front", (h["right"], 0, h["front"]), (-1, 0, 0), width, h["top"], _wine())
    yield _wall("Hall Right", (h["right"], 0, h["back"]), (0, 0, -1), depth, h["top"], _wine())
    yield _door_frames()


def _door_frames():
    """Gold frames around the door of the toilet and the doorway of the hall, seen from the foyer."""
    w, hgt = TOILET_DOOR
    z0, z1, top = HALL_DOOR
    # The frame of the doorway also covers the gap between the foyer wall and the hall wall.
    x = (FOYER["right"] + HALL["left"]) / 2
    parts = [*(box((side * (w / 2 + 0.06), hgt / 2, FOYER["back"] - 0.04), (0.12, hgt, 0.08), gold(), 0.01)
               for side in (-1, 1)),
             box((0, hgt + 0.06, FOYER["back"] - 0.04), (w + 0.24, 0.12, 0.08), gold(), 0.01),
             *(box((x, top / 2, z), (0.26, top, 0.14), gold(), 0.01) for z in (z0 - 0.07, z1 + 0.07)),
             box((x, top + 0.08, (z0 + z1) / 2), (0.26, 0.16, z1 - z0 + 0.3), gold(), 0.01),
             # A plate over the doorway of the hall.
             box((FOYER["right"] - 0.02, top + 0.45, (z0 + z1) / 2), (0.04, 0.32, 1.1), gold(), 0.01),
             box((FOYER["right"] - 0.045, top + 0.45, (z0 + z1) / 2), (0.01, 0.2, 0.9), _wine(), 0)]
    return join("Door Frames", parts)


# ---------------------------------------------------------------- the foyer

def _foyer_things():
    yield _runner()
    yield _street_door()
    yield _cloakroom()
    yield _bust()
    yield _sofa()
    yield _rope()
    yield _foyer_chandelier()
    for z in (-8.6, -4.4):
        yield _sconce_left(z)
    for k, (x, *_) in enumerate(POSTERS):
        yield _poster(x, k)


def _runner():
    """A red carpet from the street door to the toilet. It counts as floor."""
    # The gold edge lies lower than the red middle, so their tops never meet in one plane (that flickers).
    x = STREET_DOOR_X * 0.5
    return join("Runner", [box((x, 0.009, -6.4), (1.5, 0.018, 7.6), velvet(), 0.004, 1),
                           box((x, 0.004, -6.4), (1.62, 0.008, 7.72), gold(), 0.002, 1)])


def _street_door():
    """Two tall doors to the street, closed behind him."""
    z = FOYER["front"] + 0.04
    wood = material("TheatreDoorWood", "6b3320", 0.45)
    glass = material("TheatreDoorGlass", "f6e2b6", 0.3, glow="f2d79c", glow_strength=0.8)
    parts = [box((STREET_DOOR_X, 1.3, z), (1.9, 2.6, 0.06), gold(), 0.01)]
    for side in (-1, 1):
        cx = STREET_DOOR_X + side * 0.41
        parts.append(box((cx, 1.2, z + 0.03), (0.8, 2.36, 0.05), wood, 0.01))
        parts.append(box((cx, 1.62, z + 0.06), (0.52, 1.0, 0.01), glass, 0))
        parts.append(box((STREET_DOOR_X + side * 0.07, 1.1, z + 0.08), (0.04, 0.32, 0.04), gold(), 0.01))
    return join("Street Door", parts)


def _cloakroom():
    """The cloakroom counter on the left wall, with coats behind it."""
    x = FOYER["left"] + 0.85
    wood = material("TheatreCounterWood", "7a3b22", 0.4)
    parts = [box((x, 0.52, -7.4), (0.55, 1.04, 2.6), wood, 0.02),
             box((x, 1.06, -7.4), (0.66, 0.05, 2.7), gold(), 0.01),
             tube([(FOYER["left"] + 0.3, 1.9, -8.6), (FOYER["left"] + 0.3, 1.9, -6.2)], 0.015, gold(), 8, 0)]
    for k, colour in enumerate(("2e3b55", "6b4a2f", "1f1f24", "7a2a2a", "3d5a3a", "5c5c66")):
        z = -8.4 + k * 0.4
        parts.append(box((FOYER["left"] + 0.3, 1.45, z), (0.42, 0.85, 0.3), paint(f"Coat{colour}", colour), 0.05))
    # A little bell on the counter.
    parts.append(lathe((x, 1.09, -6.6), [(0.05, 0), (0.05, 0.01), (0.03, 0.05), (0.008, 0.07), (0, 0.075)], gold(), 16))
    return join("Cloakroom", parts)


def _bust():
    """The bust of a famous actor on a pedestal, in the corner next to the toilet."""
    x, z = -3.3, -3.2
    marble = material("BustMarble", "eee9dd", 0.3)
    return join("Bust", [box((x, 0.55, z), (0.45, 1.1, 0.45), material("PedestalGreen", "2d4a3e", 0.35), 0.02),
                         box((x, 1.13, z), (0.52, 0.06, 0.52), gold(), 0.01),
                         ball((x, 1.32, z), (0.2, 0.16, 0.13), marble, 16),
                         ball((x, 1.6, z), (0.12, 0.15, 0.13), marble, 16),
                         ball((x + 0.12, 1.6, z), (0.03, 0.04, 0.03), marble, 8)])


def _sofa():
    """A velvet sofa by the front wall, for those who come too early."""
    x, z = -2.95, FOYER["front"] + 0.5
    parts = [box((x, 0.25, z), (1.8, 0.4, 0.7), velvet(), 0.06),
             box((x, 0.7, z - 0.28), (1.8, 0.6, 0.18), velvet(), 0.06),
             *(box((x + s * 0.92, 0.45, z), (0.16, 0.5, 0.7), velvet(), 0.05) for s in (-1, 1)),
             *(box((x + s * 0.8, 0.03, z + d * 0.25), (0.06, 0.06, 0.06), gold(), 0.01)
               for s in (-1, 1) for d in (-1, 1))]
    return join("Sofa", parts)


def _rope():
    """Two brass posts and a red rope across the doorway of the hall. The play has started."""
    z0, z1, _ = HALL_DOOR
    x = FOYER["right"] - 0.4
    parts = []
    for z in (z0 + 0.05, z1 - 0.05):
        parts.append(lathe((x, 0, z), rounded(0.16, 0.04, 0.01), gold(), 16))
        parts.append(lathe((x, 0, z), rounded(0.025, 0.9, 0.01), gold(), 10))
        parts.append(ball((x, 0.93, z), (0.045, 0.045, 0.045), gold(), 10))
    parts.append(tube([(x, 0.86, z0 + 0.05), (x, 0.68, (z0 + z1) / 2), (x, 0.86, z1 - 0.05)], 0.025, velvet(), 8, 6))
    return join("Rope", parts)


def _chandelier(x, y, z, scale, name):
    parts = [tube([(x, y + 1.0 * scale, z), (x, y + 0.25 * scale, z)], 0.012 * scale, gold(), 8),
             ball((x, y, z), (0.22 * scale, 0.3 * scale, 0.22 * scale), gold(), 16)]
    for ring, (reach, drop, count) in enumerate(((0.55, 0.05, 8), (0.35, -0.25, 6))):
        for k in range(count):
            a = math.tau * (k + ring * 0.5) / count
            tip = (x + math.cos(a) * reach * scale, y + drop * scale, z + math.sin(a) * reach * scale)
            parts.append(tube([(x, y - 0.05 * scale, z), tip], 0.01 * scale, gold(), 6, 0))
            parts.append(ball(tip, (0.05 * scale, 0.07 * scale, 0.05 * scale), lamp_glow(), 8))
    return join(name, parts)


def _foyer_chandelier():
    return _chandelier(FOYER_LAMP[0], FOYER["top"] - 0.75, FOYER_LAMP[1], 1.0, "Foyer Chandelier")


def _sconce_left(z):
    x, y = FOYER["left"], 2.3
    shade = material("SconceShade", "f4dcb0", 0.6, glow="ffcf8a", glow_strength=1.2)
    return join("Sconce", [box((x + 0.02, y - 0.05, z), (0.04, 0.2, 0.1), gold(), 0.01),
                           tube([(x + 0.03, y - 0.05, z), (x + 0.16, y - 0.05, z), (x + 0.18, y, z)], 0.01, gold(), 6, 4),
                           lathe((x + 0.18, y, z), [(0.09, 0), (0.065, 0.14), (0, 0.14)], shade, 16)])


# The two posters of the season on the back wall of the foyer: (x, y, width, height). Their pictures are textures that
# TheatreBuilder puts on the paper (sign_theatre_poster.png and sign_theatre_poster_next.png).
POSTERS = [(-3.0, 1.95, 0.7, 1.05), (-1.8, 1.95, 0.7, 1.05)]


def _poster(x, index):
    _, y, width, height = POSTERS[index]
    z = FOYER["back"] - 0.03
    return join("Poster", [box((x, y, z), (width + 0.1, height + 0.1, 0.04), gold(), 0.012),
                           box((x, y, z - 0.022), (width, height, 0.005), paint("PosterPaper", "f0dfb4"), 0)])


# ---------------------------------------------------------------- the hall

def _hall_things():
    yield _stage()
    yield _frame_and_curtains()
    yield _backdrop()
    yield _band()
    for index, x in enumerate(ROWS):
        yield _row(x, index)
    for k, (x, z) in enumerate(CHANDELIERS):
        yield _chandelier(x, HALL["top"] - 1.6, z, 1.6, f"Hall Chandelier {k + 1}")
    for x in (4.0, 8.0, 12.0):
        for z, facing in ((HALL["front"], 1), (HALL["back"], -1)):
            yield _sconce_side(x, z, facing)


def _stage():
    wood = planks("StageBoards", ["8a5a34", "7d5030", "94643b"], boards=8, seed=33)
    dark = material("StageFront", "2a1a14", 0.7)
    depth = HALL["right"] - STAGE_FRONT
    width = HALL["back"] - HALL["front"]
    middle_z = (HALL["back"] + HALL["front"]) / 2
    parts = [box((STAGE_FRONT + depth / 2, STAGE_HEIGHT / 2, middle_z), (depth, STAGE_HEIGHT, width), dark, 0.01, 1),
             panel((STAGE_FRONT, STAGE_HEIGHT + 0.002, HALL["front"]), (depth, 0, 0), (0, 0, width), wood, cell=0.5),
             box((STAGE_FRONT + 0.03, STAGE_HEIGHT, middle_z), (0.08, 0.05, width), gold(), 0.01)]
    # Footlights along the edge.
    z0, z1, _ = OPENING
    for k in range(14):
        z = z0 + 0.4 + k * (z1 - z0 - 0.8) / 13
        parts.append(box((STAGE_FRONT + 0.18, STAGE_HEIGHT + 0.05, z), (0.12, 0.08, 0.22), dark, 0.01))
        parts.append(box((STAGE_FRONT + 0.12, STAGE_HEIGHT + 0.06, z), (0.01, 0.05, 0.16), lamp_glow(), 0))
    return join("Stage", parts)


def _frame_and_curtains():
    """The gold frame around the opening of the stage, and the red curtains, open for the play."""
    z0, z1, top = OPENING
    x = STAGE_FRONT
    h = HALL
    parts = [
        # The wall around the opening, facing the audience.
        # Seen from the audience, towards +x, "across" runs to -z.
        panel((x, 0, z0), (0, 0, h["front"] - z0), (0, h["top"], 0), _wine(), cell=1.0),
        panel((x, 0, h["back"]), (0, 0, z1 - h["back"]), (0, h["top"], 0), _wine(), cell=1.0),
        panel((x, top, z1), (0, 0, z0 - z1), (0, h["top"] - top, 0), _wine(), cell=1.0),
        *(box((x - 0.06, (top + STAGE_HEIGHT) / 2, z), (0.14, top - STAGE_HEIGHT + 0.3, 0.3), gold(), 0.03)
          for z in (z0 - 0.15, z1 + 0.15)),
        box((x - 0.06, top + 0.1, (z0 + z1) / 2), (0.14, 0.3, z1 - z0 + 0.6), gold(), 0.03),
        # A crest in the middle of the top.
        ball((x - 0.12, top + 0.55, (z0 + z1) / 2), (0.08, 0.45, 0.55), gold(), 16),
    ]
    curtain = velvet()
    for side, start in ((1, z0), (-1, z1)):
        # Folds: narrow strips that stand in and out.
        for k in range(9):
            z = start + side * (0.12 + k * 0.19)
            parts.append(box((x + 0.2 + (k % 2) * 0.08, (top + STAGE_HEIGHT) / 2, z),
                             (0.1, top - STAGE_HEIGHT, 0.2), curtain, 0.04, 2))
        tie = (x + 0.33, 2.2, start + side * 1.0)
        parts.append(tube([(tie[0], tie[1], tie[2] - side * 0.85), tie, (tie[0], tie[1], tie[2] + side * 0.85)],
                          0.03, gold(), 6, 4))
    # The valance along the top of the opening.
    for k in range(int((z1 - z0) / 0.3)):
        z = z0 + 0.15 + k * 0.3
        parts.append(box((x + 0.22, top - 0.35, z), (0.1, 0.7, 0.28), curtain, 0.04, 2))
    return join("Frame And Curtains", parts)


def _backdrop():
    """The painted back of the stage: an evening sky, two hills and a castle of cardboard."""
    x = HALL["right"] - 0.05
    z0, z1, top = OPENING
    sky = material("BackdropSky", "3a5f9e", 0.9)
    hill = paint("BackdropHill", "4f7a3c")
    far = paint("BackdropHillFar", "6d8f56")
    stone = paint("CardboardStone", "b7a78a")
    parts = [panel((x, STAGE_HEIGHT, z1), (0, 0, z0 - z1), (0, top - STAGE_HEIGHT + 0.5, 0), sky, cell=1.0),
             ball((x - 0.05, 1.3, -5.0), (0.05, 1.4, 3.2), far, 18),
             ball((x - 0.08, 1.1, -0.5), (0.05, 1.2, 3.6), hill, 18),
             # The moon.
             lathe((x - 0.07, 4.3, -1.2), [(0, 0), (0.45, 0), (0.45, 0.02), (0, 0.02)],
                   material("BackdropMoon", "f6eccb", 0.5, glow="f6eccb", glow_strength=0.6), 24, roll=90)]
    # The castle stands in front of the hills.
    cx, cz = x - 0.6, -3.2
    parts.append(box((cx, STAGE_HEIGHT + 1.0, cz), (0.1, 2.0, 2.4), stone, 0.01, 1))
    for dz in (-1.3, 1.3):
        parts.append(box((cx, STAGE_HEIGHT + 1.4, cz + dz), (0.12, 2.8, 0.7), stone, 0.01, 1))
        parts.append(lathe((cx - 0.02, STAGE_HEIGHT + 2.8, cz + dz), [(0.4, 0), (0, 0.8)],
                           paint("CardboardRoof", "a8323a"), 4, scale=(0.3, 1)))
    for k in range(5):
        parts.append(box((cx, STAGE_HEIGHT + 2.1, cz - 0.9 + k * 0.45), (0.1, 0.2, 0.24), stone, 0.005, 1))
    parts.append(box((cx - 0.06, STAGE_HEIGHT + 0.55, cz), (0.02, 1.1, 0.7), paint("CardboardGate", "4a2e1e"), 0.005, 1))
    # A throne in the middle of the stage.
    tx, tz = STAGE_FRONT + 2.6, -2.9
    parts += [box((tx, STAGE_HEIGHT + 0.25, tz), (0.7, 0.5, 0.8), velvet(), 0.04),
              box((tx + 0.33, STAGE_HEIGHT + 0.95, tz), (0.12, 1.4, 0.9), gold(), 0.03),
              box((tx + 0.27, STAGE_HEIGHT + 0.85, tz), (0.04, 1.0, 0.65), velvet(), 0.02)]
    return join("Backdrop", parts)


def _band():
    """A drum kit and an upright piano at the right edge of the stage, for the music between the scenes."""
    x, z = STAGE_FRONT + 1.4, 0.9
    y = STAGE_HEIGHT
    shell = material("DrumRed", "b3242f", 0.3)
    skin = material("DrumSkin", "f2ead8", 0.6)
    chrome_ = material("DrumChrome", "d8dde0", 0.2, 0.8)
    parts = [lathe((x, y + 0.35, z), [(0, 0), (0.28, 0), (0.28, 0.4), (0, 0.4)], shell, 20, tilt=90),
             lathe((x - 0.21, y + 0.35, z), [(0, 0), (0.27, 0), (0.27, 0.01), (0, 0.01)], skin, 20, tilt=90),
             lathe((x - 0.3, y, z - 0.4), [(0, 0), (0.18, 0), (0.18, 0.22), (0, 0.22)], shell, 16),
             lathe((x - 0.3, y, z - 0.4), [(0, 0.22), (0.17, 0.22), (0.17, 0.23), (0, 0.23)], skin, 16),
             tube([(x - 0.3, y, z + 0.45), (x - 0.3, y + 1.0, z + 0.45)], 0.01, chrome_, 6),
             lathe((x - 0.3, y + 1.0, z + 0.45), [(0, 0), (0.22, 0.02), (0.22, 0.025), (0, 0.015)],
                   material("Cymbal", "d9b24a", 0.25, 0.8), 20)]
    px, pz = STAGE_FRONT + 2.0, 3.6
    wood = material("PianoBlack", "1c1a1d", 0.25)
    parts += [box((px, y + 0.65, pz), (0.6, 1.3, 1.5), wood, 0.02),
              box((px - 0.35, y + 0.72, pz), (0.3, 0.06, 1.4), wood, 0.01),
              box((px - 0.36, y + 0.76, pz), (0.24, 0.01, 1.32), material("PianoKeys", "f4f1e8", 0.3), 0)]
    return join("Band", parts)


def _row(x, index):
    """One row of red seats. The audience sits in some of them (TheatreBuilder places the people)."""
    base = material("SeatFrame", "2a1a14", 0.6)
    parts = []
    for z in SEATS:
        parts.append(box((x, 0.2, z), (0.46, 0.4, 0.44), base, 0.02, 1))
        parts.append(box((x + 0.02, 0.46, z), (0.48, 0.12, 0.5), velvet(), 0.03, 1))
        parts.append(box((x - 0.23, 0.75, z), (0.1, 0.62, 0.52), velvet(), 0.03, 1))
        parts.append(box((x - 0.24, 1.07, z), (0.1, 0.03, 0.52), gold(), 0.01, 1))
    return join(f"Row {index + 1}", parts)


def _sconce_side(x, z, facing):
    y = 3.2
    shade = material("SconceShade", "f4dcb0", 0.6, glow="ffcf8a", glow_strength=1.2)
    return join("Hall Sconce", [box((x, y - 0.05, z + facing * 0.02), (0.12, 0.24, 0.04), gold(), 0.01),
                                tube([(x, y - 0.05, z + facing * 0.03), (x, y - 0.05, z + facing * 0.2),
                                      (x, y, z + facing * 0.22)], 0.012, gold(), 6, 4),
                                lathe((x, y, z + facing * 0.22), [(0.11, 0), (0.08, 0.17), (0, 0.17)], shade, 16)])
