"""The Mexican food stand in front of the boss's small office, where Gordan eats a bean burrito before the theatre.

The origin is on the ground in the middle of the front edge of the counter; the front looks to -z. In the city it is
turned a little towards the office door (CityPlan.FoodStandTurn), so Gordan sees the counter when he comes out.
The vendor stands behind the counter (VENDOR) and the customer in front of it on the sidewalk.
The sign over the counter and the menu board get their pictures in Unity (CityBuilder.cs), so the boards here
are only frames.
"""
import math

from .kit import ball, box, join, lathe, reset, rounded, tube
from .town import blob, colour, finish, rod, solid

WIDTH, DEPTH = 2.6, 1.6
COUNTER_HEIGHT = 1.02
# The front of the sign board over the counter: (y of its middle, z of its face). CityBuilder puts the picture there.
SIGN = (2.95, -0.06)
SIGN_SIZE = (2.3, 0.62)
# The menu board on its post, to the left of the counter: (x, y of its middle, z of its face).
MENU = (-1.85, 1.15, -0.33)
MENU_SIZE = (0.62, 0.82)
# Where the vendor stands behind the counter.
VENDOR = (0.0, 0.0, 0.95)

YELLOW, RED, GREEN, CREAM, WOOD = "f2c230", "d8412f", "3d9a50", "f7efdd", "c07a43"
BLUE, DARK, METAL = "2c5d96", "2b2b2b", "aab3b8"


def build(models_folder):
    reset()
    finish([join("Food Stand", _stand())], name="Food")


def _stand():
    parts = _body() + _back() + _posts() + _roof() + _sign_board() + _counter_things()
    parts += _menu_board() + _cactus((1.72, 0, 0.95)) + _giant_burrito()
    return parts


def _body():
    """The front cabinet with the counter, the low side walls and a floor for the vendor."""
    yellow, red, wood, dark = colour(YELLOW), colour(RED), colour(WOOD), colour(DARK)
    half = WIDTH / 2
    parts = [
        # Front cabinet under the counter.
        box((0, 0.5, 0.42), (WIDTH, 1.0, 0.5), yellow, 0.03, 1),
        box((0, 0.06, 0.42), (WIDTH + 0.04, 0.12, 0.54), dark, 0.02, 1),
        box((0, 0.86, 0.165), (WIDTH + 0.02, 0.1, 0.02), red, 0),
        # The counter leans out over the sidewalk, so the customer can put his elbows on it.
        box((0, COUNTER_HEIGHT, 0.3), (WIDTH + 0.2, 0.07, 0.72), wood, 0.02, 1),
        # Low side walls and the floor behind the counter.
        box((-half + 0.04, 0.5, 1.0), (0.08, 1.0, 1.2), yellow, 0.02, 1),
        box((half - 0.04, 0.5, 1.0), (0.08, 1.0, 1.2), yellow, 0.02, 1),
        box((0, 0.06, 1.0), (WIDTH, 0.12, 1.2), dark, 0.01, 1),
    ]
    # Painted tiles on the front, in two rows, as on a Mexican kitchen wall.
    tiles = (BLUE, CREAM, GREEN, CREAM, RED, CREAM, BLUE, CREAM)
    for row in range(2):
        for k, tone in enumerate(tiles):
            x = -half + 0.18 + k * (WIDTH - 0.36) / (len(tiles) - 1)
            parts.append(box((x, 0.36 + row * 0.3, 0.165), (0.24, 0.24, 0.02), colour(tiles[(k + row * 3) % len(tiles)]), 0))
            parts.append(box((x, 0.36 + row * 0.3, 0.16), (0.08, 0.08, 0.02), colour(YELLOW if tone == CREAM else CREAM), 0))
    return parts


def _back():
    """The back wall with a hot plate, a pot of beans, shelves and the gas bottle."""
    yellow, wood, metal, dark = colour(YELLOW), colour(WOOD), colour(METAL), colour(DARK)
    parts = [
        box((0, 1.15, DEPTH - 0.04), (WIDTH, 2.3, 0.08), yellow, 0.02, 1),
        # Back counter with the hot plate.
        box((0, 0.46, 1.38), (WIDTH - 0.2, 0.92, 0.36), colour(RED), 0.02, 1),
        box((0, 0.94, 1.38), (WIDTH - 0.16, 0.05, 0.4), wood, 0.01, 1),
        box((-0.55, 0.99, 1.36), (0.9, 0.05, 0.32), dark, 0.01, 1),
        # Shelves with jars and sauce bottles.
        box((0, 1.6, 1.47), (2.2, 0.04, 0.2), wood, 0.01, 1),
        box((0, 1.95, 1.47), (2.2, 0.04, 0.2), wood, 0.01, 1),
    ]
    # Three burritos on the hot plate.
    for k in range(3):
        parts.append(_burrito((-0.85 + k * 0.3, 1.05, 1.36), 0.05, 0.24, 0))
    # The big pot of beans.
    parts.append(lathe((0.45, 0.965, 1.36), [(0, 0), (0.2, 0), (0.22, 0.04), (0.22, 0.3), (0.24, 0.32), (0, 0.32)], metal, 18))
    parts.append(lathe((0.45, 1.25, 1.36), [(0, 0), (0.2, 0), (0.2, 0.02), (0, 0.02)], colour("7a3e1f"), 18))
    parts.append(tube([(0.25, 1.4, 1.36), (0.45, 1.5, 1.32), (0.62, 1.4, 1.36)], 0.012, metal, 6, 3))
    jars = ("e2703a", "7a3e1f", GREEN, RED, "f0b440", "7a3e1f")
    for k, tone in enumerate(jars):
        x = -0.95 + k * 0.38
        parts.append(lathe((x, 1.62, 1.47), rounded(0.06, 0.18, 0.02, 2), colour(tone), 10))
        parts.append(lathe((x, 1.97, 1.47), rounded(0.045, 0.2 if k % 2 else 0.14, 0.015, 2),
                           colour((RED, GREEN, "f0b440")[k % 3]), 10))
    # The gas bottle that feeds the hot plate, outside behind the right side.
    parts.append(lathe((1.05, 0, 1.95), [(0, 0), (0.16, 0), (0.17, 0.05), (0.17, 0.55), (0.12, 0.66), (0, 0.68)],
                       colour(BLUE), 14))
    parts.append(rod((1.05, 0.66, 1.95), 0.04, 0.1, metal, 8))
    return parts


def _posts():
    red = colour(RED)
    parts = []
    for x in (-WIDTH / 2 + 0.06, WIDTH / 2 - 0.06):
        parts.append(rod((x, COUNTER_HEIGHT, 0.12), 0.04, 2.38 - COUNTER_HEIGHT, red, 8))
        parts.append(rod((x, 0, DEPTH - 0.06), 0.04, 2.55, red, 8))
    return parts


def _roof():
    """A striped cloth roof that slopes down towards the street, with a scalloped edge in front."""
    reach_front, reach_back = -0.55, DEPTH + 0.15
    high, low = 2.62, 2.36
    length = reach_back - reach_front
    tilt = math.degrees(math.atan2(high - low, length))
    count = 8
    stripe = (WIDTH + 0.4) / count
    parts = []
    for k in range(count):
        x = -(WIDTH + 0.4) / 2 + (k + 0.5) * stripe
        tone = colour(RED if k % 2 == 0 else CREAM)
        parts.append(box((x, (high + low) / 2, (reach_front + reach_back) / 2), (stripe, 0.05, length), tone, 0,
                         tilt=-tilt))
        # The scalloped edge hangs down in front.
        parts.append(box((x, low - 0.14, reach_front + 0.01), (stripe, 0.26, 0.03), tone, 0))
        parts.append(lathe((x, low - 0.27, reach_front + 0.01), [(0, 0), (stripe / 2, 0), (0, -0.1)], tone, 12,
                           (1, 0.12), tilt=180))
    # Paper flags (papel picado) on a string between the front posts.
    for k in range(9):
        x = -1.1 + k * 0.275
        sag = 0.12 * (1 - ((x / 1.15) ** 2))
        tone = colour(("e4553a", "f0b440", "3d9a50", "2c8fc9", "d14c9b")[k % 5])
        outline = [(x - 0.1, 2.2 - sag), (x + 0.1, 2.2 - sag), (x + 0.1, 2.0 - sag), (x, 1.95 - sag), (x - 0.1, 2.0 - sag)]
        points = [(a, b, z) for z in (-0.004, 0.004) for a, b in outline]
        faces = [(0, 1, 2, 3, 4), (9, 8, 7, 6, 5)] + [(i, i + 5, (i + 1) % 5 + 5, (i + 1) % 5) for i in range(5)]
        parts.append(solid(points, faces, tone))
    parts.append(tube([(-1.24, 2.22, 0.0), (0, 2.08, 0.0), (1.24, 2.22, 0.0)], 0.006, colour(DARK), 4, 6))
    return parts


def _sign_board():
    """The frame of the sign over the counter. The picture with the name is laid on it in Unity."""
    y, z = SIGN
    w, h = SIGN_SIZE
    dark, yellow = colour(DARK), colour(YELLOW)
    parts = [box((0, y, z + 0.05), (w + 0.12, h + 0.12, 0.08), yellow, 0.02, 1),
             box((0, y, z + 0.1), (w + 0.2, h + 0.2, 0.04), dark, 0.01, 1)]
    for x in (-0.9, 0.9):
        parts.append(rod((x, 2.5, z + 0.12), 0.025, y - h / 2 - 2.45, dark, 6))
    return parts


def _counter_things():
    """What stands on the counter: napkins, sauces, a little bell and a tip jar."""
    top = COUNTER_HEIGHT + 0.035
    parts = [box((-0.95, top + 0.07, 0.25), (0.16, 0.14, 0.1), colour(METAL), 0.01, 1),
             box((-0.95, top + 0.16, 0.25), (0.12, 0.06, 0.08), colour("ffffff"), 0.01, 1)]
    for k, tone in enumerate((RED, GREEN, "f0b440")):
        x = -0.6 + k * 0.12
        parts.append(lathe((x, top, 0.25), [(0, 0), (0.04, 0), (0.045, 0.14), (0.02, 0.2), (0.012, 0.24), (0, 0.24)],
                           colour(tone), 10))
    # The bell that nobody rings, because Mića hears everything.
    parts.append(lathe((0.75, top, 0.22), [(0, 0), (0.07, 0), (0.07, 0.01), (0.05, 0.04), (0.02, 0.07), (0, 0.08)],
                       colour("d4a640"), 12))
    parts.append(ball((0.75, top + 0.09, 0.22), (0.015, 0.015, 0.015), colour(DARK), 6))
    # The tip jar.
    parts.append(lathe((1.0, top, 0.28), [(0, 0), (0.07, 0), (0.08, 0.18), (0, 0.18)], colour("bfe0e6"), 12))
    parts.append(box((1.0, top + 0.06, 0.2), (0.1, 0.06, 0.01), colour(CREAM), 0))
    return parts


def _menu_board():
    """The menu on a post next to the counter. Its picture is laid on it in Unity."""
    x, y, z = MENU
    w, h = MENU_SIZE
    wood, dark = colour(WOOD), colour(DARK)
    return [rod((x, 0, z + 0.06), 0.035, y - h / 2 + 0.02, wood, 8),
            box((x, 0.03, z + 0.06), (0.36, 0.06, 0.36), dark, 0.01, 1),
            box((x, y, z + 0.04), (w + 0.1, h + 0.1, 0.05), wood, 0.015, 1)]


def _cactus(foot):
    x, _, z = foot
    pot, green, dark_green = colour("b5613f"), colour("4f9a55"), colour("3d7a50")
    parts = [lathe((x, 0, z), [(0, 0), (0.2, 0), (0.25, 0.4), (0.28, 0.42), (0.28, 0.48), (0, 0.48)], pot, 14),
             lathe((x, 0.45, z), [(0, 0), (0.25, 0), (0, 0.02)], colour("7a4526"), 14),
             lathe((x, 0.45, z), rounded(0.12, 0.85, 0.11, 3), green, 10)]
    for side, height in ((-1, 0.7), (1, 0.95)):
        parts.append(tube([(x, 0.45 + height - 0.2, z), (x + side * 0.22, 0.45 + height - 0.2, z),
                           (x + side * 0.22, 0.45 + height + 0.12, z)], 0.065, dark_green, 8, 4))
        parts.append(ball((x + side * 0.22, 0.45 + height + 0.12, z), (0.065, 0.065, 0.065), dark_green, 8))
    parts.append(ball((x, 1.32, z), (0.06, 0.05, 0.06), colour("e4553a"), 8))
    return parts


def _burrito(centre, radius, length, turn):
    """A burrito wrapped in foil, lying along x."""
    return lathe(centre, [(0, -length / 2), (radius * 0.7, -length / 2), (radius, -length / 2 + 0.03),
                          (radius, length / 2 - 0.03), (radius * 0.7, length / 2), (0, length / 2)],
                 colour("c9d1d6"), 10, roll=90, turn=turn)


def _giant_burrito():
    """The pride of the stand: a giant burrito on the roof, open at one end so the beans show."""
    tortilla, beans, rice, salad = colour("e8c27a"), colour("7a3e1f"), colour("f7efdd"), colour("6dab55")
    x, y, z, r, length = 0.0, 3.55, 0.55, 0.32, 1.9
    parts = [lathe((x, y, z), [(0, -length / 2), (r * 0.55, -length / 2), (r, -length / 2 + 0.25), (r, length / 2 - 0.04),
                               (r * 0.92, length / 2)], tortilla, 18, roll=90, turn=6)]
    end = x + math.cos(math.radians(6)) * length / 2
    side = -math.sin(math.radians(6)) * length / 2
    parts.append(lathe((end, y, z + side), [(0, 0), (r * 0.9, 0), (r * 0.9, 0.02), (0, 0.05)], beans, 16, roll=90, turn=6))
    for k, (dy, dz, tone) in enumerate(((0.12, 0.05, rice), (-0.1, -0.08, salad), (0.02, 0.14, colour(RED)),
                                        (-0.15, 0.12, rice))):
        parts.append(blob((end + 0.04, y + dy, z + side + dz), (0.06, 0.06, 0.06), tone, 1, 0.08, 40 + k))
    # Two short legs hold it on the roof.
    for k in (-0.5, 0.5):
        parts.append(rod((k, 2.55, z), 0.03, y - r - 2.5, colour(DARK), 6))
    return parts
