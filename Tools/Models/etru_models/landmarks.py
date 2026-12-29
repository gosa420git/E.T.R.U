"""The buildings of the story from outside. Their origin is on the doorstep, as in CityBuilder.cs.

The small office is where Gordan works for the boss: outside it is as small as the room inside. The big office
stands empty and is for sale. Gordan buys it in the full game, and then the giant toilet goes on its roof.
"""
from .kit import ball, box, join, lathe, reset, rounded, tube
from .town import Face, awning, blob, colour, cooler, door, finish, flat_roof, glass, glow, rod, solid, walls, window

CREAM, TEAL, ORANGE, BLUE, YELLOW = "f7efdd", "2f7f79", "e2703a", "2c5d96", "f0b440"
GREEN, BRICK, OAK = "3d7a50", "c0623f", "7a4526"
# True once Gordan has bought the big office for his own firm (full game).
BIG_OFFICE_BOUGHT = False


def build(models_folder):
    reset()
    finish([join("Big Office", _big_office()), join("Small Office", _small_office()), join("Post Office", _post_office()),
            join("Pub", _pub())])


def _faces(width, depth):
    middle = (0, depth / 2)
    return middle, Face("front", depth / 2, middle), [Face(s, width / 2, middle) for s in ("left", "right")]


def _entrance(front, leaf):
    """The same blue door as inside, 1.8 m wide and 2.4 m high."""
    frame = colour(CREAM)
    parts = [front.box(x, 1.25, (0.18, 2.6, 0.16), frame) for x in (-1.0, 1.0)]
    parts.append(front.box(0, 2.5, (2.18, 0.2, 0.16), frame))
    for x in (-0.45, 0.45):
        parts.append(front.box(x, 1.2, (0.88, 2.4, 0.07), leaf))
        parts.append(front.box(x, 1.65, (0.6, 1.1, 0.02), glass(), 0.07))
        parts.append(front.box(x, 0.5, (0.6, 0.6, 0.03), leaf, 0.07))
        parts.append(front.box(x * 0.22, 1.1, (0.05, 0.5, 0.08), colour(YELLOW), 0.07))
    return parts


def _big_office():
    w, d, h = 20, 14, 8
    middle, front, flanks = _faces(w, d)
    frame, teal, orange = colour(CREAM), colour(TEAL), colour(ORANGE)
    parts = walls(w, d, h, colour("f3e4c8"), teal, 2.95, middle)
    parts += flat_roof(w, d, h, orange, middle)
    parts += _entrance(front, colour(BLUE))
    parts.append(front.box(0, 2.78, (3.0, 0.16, 1.1), orange))
    # The frame around the sign.
    parts.append(front.box(0, 4.2, (8.5, 2.5, 0.04), colour("2b2b2b")))
    # The garage of the van.
    parts.append(front.box(-6.2, 1.5, (5.0, 3.0, 0.14), frame))
    for k in range(7):
        parts.append(front.box(-6.2, 0.2 + k * 0.385, (4.5, 0.35, 0.06), orange if k % 2 == 0 else colour("c95c2b"), 0.14))
    parts.append(front.box(-6.2, 0.55, (0.9, 0.1, 0.06), colour("2b2b2b"), 0.2))
    parts.append(front.box(5.6, 1.65, (5.0, 1.9, 0.1), frame))
    parts.append(front.box(5.6, 1.65, (4.7, 1.6, 0.02), glass(), 0.1))
    for k in (-1.2, 0, 1.2):
        parts.append(front.box(5.6 + k, 1.65, (0.08, 1.6, 0.05), frame, 0.1))
    for x in (-7.4, 7.4):
        parts += window(front, x, 5.1, frame, 1.7, 1.7, colour(TEAL), colour("e4553a"))
    for x in (-3, 0, 3):
        parts += window(front, x, 6.6, frame, 1.7, 0.9)
    for flank in flanks:
        for x in (-4, 0, 4):
            parts += window(flank, x, 5.3, frame, 1.6, 1.6, plain=True)
        parts += cooler(flank, 2, 3.7)
    back = Face("back", d / 2, middle)
    for x in (-6, -2, 2, 6):
        parts += window(back, x, 5.3, frame, 1.6, 1.6, plain=True)
    if not BIG_OFFICE_BOUGHT:
        return parts
    for x in (-8.9, 8.9):
        # Warning lights, because this is an emergency service.
        parts.append(rod((x, h + 0.45, 0.6), 0.34, 0.2, colour("2b2b2b"), 14))
        parts.append(lathe((x, h + 0.62, 0.6), rounded(0.27, 0.5, 0.12, 3), glow(), 14))
    return parts + _giant_toilet(0, h + 0.3, 3.4)


# Outside walls of the small office. Inside, the room is 5 x 5 m and 2.6 m high (office.py), and the walls are
# 0.15 m thick, so the middle of the room lies SMALL_DEPTH / 2 behind the doorstep.
SMALL_WIDTH, SMALL_DEPTH, SMALL_HEIGHT = 5.3, 5.3, 3.2
# Windows of the room: (z from, z to, y from, y to) in the room, as WINDOW and WINDOW_RIGHT in office.py.
ROOM_WINDOW_LEFT = (-1.3, 0.2, 1.0, 2.2)
ROOM_WINDOW_RIGHT = (-1.75, -0.25, 1.0, 2.2)
# The floor inside lies a step above the sidewalk.
SMALL_FLOOR = 0.15


def _small_office():
    """A plain one-room office with a flat roof. Its side windows are the windows of the room inside."""
    w, d, h = SMALL_WIDTH, SMALL_DEPTH, SMALL_HEIGHT
    middle, front, (left, right) = _faces(w, d)
    frame, teal = colour(CREAM), colour(TEAL)
    parts = walls(w, d, h, colour("e9dcc2"), colour("7f8c84"), 1.1, middle)
    parts += flat_roof(w, d, h, teal, middle)
    parts += door(front, 0, frame, colour(BLUE), 1.0, 2.15)
    # The frame around the sign.
    parts.append(front.box(0, 2.68, (3.1, 0.68, 0.04), colour("2b2b2b")))
    for face, (z0, z1, y0, y1), turn in ((left, ROOM_WINDOW_LEFT, -1), (right, ROOM_WINDOW_RIGHT, 1)):
        # Along the left side "across" runs to the front, along the right side to the back.
        z = d / 2 + (z0 + z1) / 2
        across = turn * (z - d / 2)
        parts += window(face, across, SMALL_FLOOR + (y0 + y1) / 2, frame, z1 - z0, y1 - y0)
    back = Face("back", d / 2, middle)
    parts += cooler(back, 1.2, 2.3)
    # A drainpipe at the front corner.
    parts.append(rod((w / 2 - 0.15, 0, -0.08), 0.06, h + 0.2, colour("8f9896"), 8))
    return parts


def _giant_toilet(x, y, z):
    """The pride of the company. It stands on the roof and looks at the street."""
    white, seat, chrome = colour("fbf8f0"), colour("ffffff"), colour("c3ccd0")
    parts = [box((x, y + 0.15, z + 0.3), (4.4, 0.3, 4.6), colour(TEAL), 0.05, 2)]
    y += 0.3
    foot = [(0, 0), (0.85, 0), (0.9, 0.12), (0.62, 0.5), (0.6, 0.9), (0.95, 1.35), (1.25, 1.75), (1.3, 1.95), (1.12, 1.98),
            (0.95, 1.7), (0.5, 1.3), (0, 1.2)]
    parts.append(lathe((x, y, z - 0.35), foot, white, 28, (1, 1.28)))
    ring = [(1.0, 1.98), (1.34, 1.98), (1.38, 2.06), (1.34, 2.14), (1.0, 2.14), (0.96, 2.06), (1.0, 1.98)]
    parts.append(lathe((x, y, z - 0.35), ring, seat, 28, (1, 1.28)))
    parts.append(lathe((x, y + 1.55, z - 0.35), [(0, 0), (0.85, 0.02)], colour("6fc0d8"), 24, (1, 1.28)))
    parts.append(lathe((x, y + 3.5, z + 1.16), [(0, 0), (1.25, 0), (1.36, 0.06), (1.36, 0.12), (1.25, 0.18), (0, 0.18)], seat, 28,
                       (1, 1.22), tilt=-82))
    parts.append(box((x, y + 1.1, z + 1.35), (1.2, 2.2, 1.0), white, 0.15, 2))
    parts.append(box((x, y + 3.0, z + 1.85), (2.7, 2.0, 0.95), white, 0.16, 3))
    parts.append(box((x, y + 4.06, z + 1.85), (2.9, 0.22, 1.12), white, 0.08, 2))
    parts.append(lathe((x, y + 4.15, z + 1.85), rounded(0.3, 0.12, 0.04, 2), chrome, 18))
    return parts


def _post_office():
    w, d, h = 26, 14, 9
    middle, front, flanks = _faces(w, d)
    frame, blue, yellow = colour(CREAM), colour(BLUE), colour(YELLOW)
    parts = walls(w, d, h, colour("f3e4c8"), blue, 1.0, middle)
    parts += flat_roof(w, d, h, blue, middle)
    parts += _entrance(front, blue)
    parts += awning(front, 0, 3.15, 4.4, yellow, blue, 1.5, 0.4)
    parts.append(front.box(0, 4.6, (10.5, 3.0, 0.04), blue))
    for side in (-1, 1):
        # Pillars split the front into bays with tall windows.
        for x in (5.6, 9.2, 12.75):
            parts.append(front.box(side * x, 4.4, (0.55, 8.8, 0.26), frame))
            parts.append(front.box(side * x, 0.3, (0.75, 0.6, 0.36), frame))
            parts.append(front.box(side * x, 8.2, (0.75, 0.3, 0.36), yellow))
        for x in (7.4, 11.0):
            parts += window(front, side * x, 2.75, frame, 2.0, 2.7)
            parts.append(front.box(side * x, 4.45, (2.5, 0.2, 0.24), yellow))
            parts += window(front, side * x, 6.4, frame, 1.8, 1.9, None, colour("e4553a"))
        parts += window(front, side * 3.1, 1.75, frame, 1.5, 1.7)
        parts += _letter_box(front, side * 4.5)
    for x in (-3, 0, 3):
        parts += window(front, x, 7.2, frame, 1.7, 1.2)
    # The gable with the clock.
    gable = [(-4.2, h + 0.4), (4.2, h + 0.4), (4.2, h + 1.0), (0, h + 3.2), (-4.2, h + 1.0)]
    points = [front.at(a, u, out) for out in (0.3, -0.6) for a, u in gable]
    parts.append(solid(points, [(0, 1, 2, 3, 4), (9, 8, 7, 6, 5)] + [(i, (i + 1) % 5, (i + 1) % 5 + 5, i + 5) for i in range(5)],
                       frame))
    for side in (-1, 1):
        parts.append(solid([front.at(side * a, u, o) for o in (0.45, -0.7) for a, u in
                            ((0, h + 3.45), (4.55, h + 1.07), (4.55, h + 0.87), (0, h + 3.2))],
                           [(0, 1, 2, 3), (7, 6, 5, 4), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], blue))
    clock = front.at(0, h + 1.75, 0.3)
    parts.append(lathe(clock, rounded(0.85, 0.12, 0.04, 2), yellow, 28, tilt=-90))
    parts.append(lathe(front.at(0, h + 1.75, 0.36), rounded(0.72, 0.1, 0.03, 2), colour("fffdf5"), 28, tilt=-90))
    parts.append(front.box(0, h + 1.98, (0.09, 0.5, 0.03), colour("2b2b2b"), 0.47))
    parts.append(front.box(0.17, h + 1.75, (0.4, 0.08, 0.03), colour("2b2b2b"), 0.47))
    # The flag.
    pole = (9.5, h, 1.2)
    parts.append(rod(pole, 0.07, 5.2, colour("d8d3c6"), 8))
    parts.append(ball((9.5, h + 5.25, 1.2), (0.14, 0.14, 0.14), yellow, 10))
    for k in range(4):
        parts.append(box((9.95 + k * 0.62, h + 4.4 - 0.05 * k, 1.2 + (0.1 if k % 2 else -0.1)), (0.7, 1.4, 0.05), yellow, 0,
                         turn=18 if k % 2 else -18))
    for flank in flanks:
        for x in (-4.6, 0, 4.6):
            parts += window(flank, x, 2.75, frame, 1.8, 2.2, plain=True)
            parts += window(flank, x, 6.4, frame, 1.6, 1.7, plain=True)
    back = Face("back", d / 2, middle)
    for x in (-9, -4.5, 0, 4.5, 9):
        parts += window(back, x, 6.4, frame, 1.6, 1.7, plain=True)
    return parts


def _letter_box(front, x):
    red = colour("d8412f")
    return [front.box(x, 0.45, (0.12, 0.9, 0.12), colour("2b2b2b"), 0.3),
            front.box(x, 1.2, (0.55, 0.75, 0.42), red, 0.15, 0.05),
            front.box(x, 1.42, (0.4, 0.06, 0.02), colour("2b2b2b"), 0.57),
            front.box(x, 1.15, (0.34, 0.22, 0.02), colour(YELLOW), 0.57)]


def _pub():
    """The pub "Kod pune bešike": a green wooden front with warm windows below and brick above."""
    w, d, h = 16, 12, 7
    middle, front, flanks = _faces(w, d)
    frame, green, oak = colour(CREAM), colour(GREEN), colour(OAK)
    parts = walls(w, d, h, colour(BRICK), green, 3.3, middle)
    parts += flat_roof(w, d, h, green, middle)
    parts += _entrance(front, oak)
    # The frame around the sign.
    parts.append(front.box(0, 4.2, (8.5, 2.5, 0.04), colour("2b2b2b")))
    parts.append(front.box(0, 4.2, (8.9, 2.9, 0.03), colour(YELLOW)))
    for side in (-1, 1):
        parts += _pub_window(front, side * 4.6)
        parts += awning(front, side * 4.6, 3.05, 4.2, green, frame, 1.2, 0.45)
        for x in (2.3, 6.9):
            parts += window(front, side * x, 5.6, frame, 1.3, 1.4, green, colour("e4553a"))
        # Wooden pillars between the parts of the front.
        for x in (1.55, 7.75):
            parts.append(front.box(side * x, 1.65, (0.3, 3.3, 0.16), oak))
        parts += _barrel(front.at(side * 1.95, 0, 0.55))
    parts += _hanging_mug(front, 7.7)
    for flank in flanks:
        for x in (-3, 1.5):
            parts += window(flank, x, 1.8, frame, 1.4, 1.4, plain=True)
            parts += window(flank, x, 5.4, frame, 1.3, 1.4, plain=True)
        parts += cooler(flank, 4.2, 4.0)
    back = Face("back", d / 2, middle)
    for x in (-5, 0, 5):
        parts += window(back, x, 5.4, frame, 1.3, 1.4, plain=True)
    return parts


def _pub_window(front, x):
    """A wide window with small panes. The warm light inside is painted on, so it shines in any weather."""
    oak, warm = colour(OAK), glow()
    width, height, y = 4.0, 1.7, 1.75
    parts = [front.box(x, y, (width + 0.3, height + 0.3, 0.1), oak),
             front.box(x, y, (width, height, 0.02), warm, 0.1),
             front.box(x, y - height / 2 - 0.2, (width + 0.5, 0.12, 0.28), oak)]
    for k in range(1, 4):
        parts.append(front.box(x - width / 2 + width * k / 4, y, (0.06, height, 0.03), oak, 0.11))
    parts.append(front.box(x, y + height * 0.2, (width, 0.06, 0.03), oak, 0.11))
    return parts


def _barrel(foot):
    x, _, z = foot
    oak, dark = colour(OAK), colour("2b2b2b")
    parts = [lathe((x, 0, z), [(0, 0), (0.3, 0), (0.36, 0.45), (0.3, 0.9), (0, 0.9)], oak, 18)]
    for y in (0.15, 0.75):
        parts.append(lathe((x, y, z), [(0.33, 0), (0.33, 0.04)], dark, 18))
    return parts


def _hanging_mug(front, x):
    """A beer mug on an iron arm, so the pub can be seen from far down the street."""
    iron, glass_colour, foam = colour("2b2b2b"), colour("e9a830"), colour("fbf6e8")
    arm = [front.at(x, 3.6, 0.0), front.at(x, 3.6, 1.2)]
    parts = [rod(arm[0], 0.05, 0.1, iron, 8),
             box(front.at(x, 3.6, 0.6), (0.06, 0.06, 1.2) if front.right[0] else (1.2, 0.06, 0.06), iron, 0)]
    cup = front.at(x, 2.5, 1.1)
    parts.append(lathe(cup, [(0, 0), (0.32, 0), (0.36, 0.7), (0, 0.7)], glass_colour, 18))
    parts.append(lathe((cup[0], cup[1] + 0.7, cup[2]), [(0, 0), (0.38, 0), (0.42, 0.12), (0.25, 0.25), (0, 0.28)],
                       foam, 18))
    parts.append(blob((cup[0] + 0.45, cup[1] + 0.35, cup[2]), (0.12, 0.28, 0.08), glass_colour, 1, 0.05, 3))
    parts.append(box((cup[0], 3.54, cup[2]), (0.03, 0.12, 0.03), iron, 0))
    return parts
