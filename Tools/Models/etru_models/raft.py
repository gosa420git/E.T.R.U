"""The raft on the south shore, seen from outside. Its origin is the toilet in the women's cabin, because the
toilet room (raft_toilet.py) is built around the same point and fits into the cabin exactly.

The deck is at y 0 and faces -z towards the gangway. The gangway goes up to the sea wall, which stands 2.3 m
higher than the deck. CityBuilder.cs and RaftBuilder.cs place the model with the same numbers.
"""
import math

from .kit import ball, box, join, lathe, reset, rounded, tube
from .town import blob, colour, finish, glass, glow, rod

# The deck.
LEFT, RIGHT, FRONT, BACK = -7.0, 7.0, -13.0, 1.6
# Outer faces of the women's cabin. Inside, the room is 2.9 x 2.9 m (toilet_room.py) with 0.1 m walls.
CABIN = (-1.55, 1.55, -2.5, 0.6)
CABIN_HEIGHT = 2.75
DOOR_WIDTH, DOOR_HEIGHT = 0.95, 2.1
# z from, z to, y from, y to of the window in the left wall, the same as inside.
WINDOW = (-1.45, -0.65, 1.5, 2.2)
# The men's cabin next to it. Its door is painted on: it is out of order.
MEN = (1.75, 4.85, -2.5, 0.6)
# The bar on the left side, under a striped roof.
BAR_X, BAR_FROM, BAR_TO = -4.8, -9.6, -5.0
CANOPY = (-7.0, -3.6, -10.2, -4.4)
TABLES = ((3.9, -6.6), (4.4, -10.4), (-2.6, -11.6))
# Where the gangway reaches the sea wall, and how high that is above the deck. The land behind the wall
# is 1 m lower than its top.
GANGWAY_END, SHORE_HEIGHT, GROUND = -18.0, 2.3, 1.3
WALL_LAND_FACE = -18.3
GANGWAY_WIDTH = 1.4

WHITE, BLUE, NAVY, RED, WOOD, DARK_WOOD = "f4f1e8", "2f6fa8", "1f3f66", "d8412f", "a8764a", "6e4a2c"
ROPE, STEEL = "d9c49a", "b8c0c4"


def build(models_folder):
    reset()
    parts = []
    for make in (_deck, _pontoons, _railings, _women_cabin, _men_cabin, _bar, _tables, _gangway, _gate,
                 _string_lights, _extras):
        parts += make()
    finish([join("Raft", parts)], name="Splav", ground=False)


def _deck():
    parts = []
    tones = [colour(c) for c in ("a8764a", "9c6a3f", "b07e52", "8f5f37")]
    width = 0.3
    count = round((RIGHT - LEFT) / width)
    left, right, front, back = CABIN
    gap = 0.015
    for k in range(count):
        x0, x1 = LEFT + width * k, LEFT + width * (k + 1) - gap
        # The women's cabin has its own floor (raft_toilet.py) at the same height. Boards under it would show
        # through it and flicker, so they stop at its walls. Outside the walls a board stays whole.
        pieces = [(x0, x1, FRONT, BACK)]
        a, b = max(x0, left), min(x1, right)
        if a < b:
            pieces = [(x0, a, FRONT, BACK), (b, x1, FRONT, BACK), (a, b, FRONT, front), (a, b, back, BACK)]
        for p0, p1, z0, z1 in pieces:
            if p1 - p0 > 1e-3 and z1 - z0 > 1e-3:
                parts.append(box(((p0 + p1) / 2, -0.06, (z0 + z1) / 2), (p1 - p0, 0.12, z1 - z0), tones[k % 4], 0))
    # The frame under the boards, painted blue all around.
    blue = colour(BLUE)
    for z in (FRONT, BACK):
        parts.append(box((0, -0.3, z), (RIGHT - LEFT + 0.1, 0.36, 0.12), blue, 0.02))
    for x in (LEFT, RIGHT):
        parts.append(box((x, -0.3, (FRONT + BACK) / 2), (0.12, 0.36, BACK - FRONT + 0.1), blue, 0.02))
    parts.append(box((0, -0.3, (FRONT + BACK) / 2), (RIGHT - LEFT - 0.2, 0.3, BACK - FRONT - 0.2), colour(DARK_WOOD), 0))
    return parts


def _pontoons():
    """Three long floats under the deck. They reach 1.25 m down, into the water."""
    steel, rust = colour("d9dcd6"), colour("a24b2c")
    parts = []
    for x in (-5.0, 0.0, 5.0):
        parts.append(box((x, -0.82, (FRONT + BACK) / 2), (1.05, 0.86, BACK - FRONT - 0.6), steel, 0.4, 4))
        parts.append(box((x, -1.1, (FRONT + BACK) / 2), (1.07, 0.3, BACK - FRONT - 0.5), rust, 0.12, 2))
    return parts


def _railings():
    """Posts and two rails around the deck, open at the front for the gangway."""
    parts = []
    post, rail = colour(WHITE), colour(BLUE)
    height = 1.05

    def run(start, end):
        sx, sz = start
        ex, ez = end
        length = math.hypot(ex - sx, ez - sz)
        steps = max(1, round(length / 1.5))
        for k in range(steps + 1):
            t = k / steps
            parts.append(rod((sx + (ex - sx) * t, 0, sz + (ez - sz) * t), 0.04, height, post, 8))
        for y in (height, height * 0.5):
            parts.append(tube([(sx, y, sz), (ex, y, ez)], 0.03 if y == height else 0.018, rail, 8, 0))

    inset = 0.12
    gap = GANGWAY_WIDTH / 2 + 0.05
    run((LEFT + inset, FRONT + inset), (-gap, FRONT + inset))
    run((gap, FRONT + inset), (RIGHT - inset, FRONT + inset))
    run((LEFT + inset, FRONT + inset), (LEFT + inset, BACK - inset))
    run((RIGHT - inset, FRONT + inset), (RIGHT - inset, BACK - inset))
    run((LEFT + inset, BACK - inset), (RIGHT - inset, BACK - inset))
    # A life ring on the front rail.
    parts += _life_ring((-3.2, 0.72, FRONT + inset - 0.05))
    parts += _life_ring((3.2, 0.72, FRONT + inset - 0.05))
    return parts


def _life_ring(centre):
    x, y, z = centre
    red, white = colour(RED), colour(WHITE)
    # A whole white ring, and the red bands a little thicker on top of it, so the circle has no gaps.
    circle = [(x + math.cos(a) * 0.3, y + math.sin(a) * 0.3, z) for a in (math.tau * k / 48 for k in range(48))]
    parts = [tube(circle, 0.07, white, 8, 0, closed=True)]
    for k in range(0, 12, 4):
        arc = [math.tau * (k + 2 * j / 6) / 12 for j in range(7)]
        parts.append(tube([(x + math.cos(a) * 0.3, y + math.sin(a) * 0.3, z) for a in arc], 0.074, red, 8, 0))
    return parts


def _cabin(area, door, painted_door=False):
    """Weatherboard walls with blue corners and a roof that reaches out a little.

    door is (from x, to x, top y) in the front wall. A painted door is a closed door on the wall.
    """
    left, right, front, back = area
    white, blue, trim = colour(WHITE), colour(BLUE), colour(NAVY)
    thick = 0.05
    parts = []
    # Front wall around the door, the other walls whole except the window of the women's cabin.
    d0, d1, top = door
    parts.append(box(((left + d0) / 2, CABIN_HEIGHT / 2, front + thick / 2), (d0 - left, CABIN_HEIGHT, thick), white, 0))
    parts.append(box(((d1 + right) / 2, CABIN_HEIGHT / 2, front + thick / 2), (right - d1, CABIN_HEIGHT, thick), white, 0))
    parts.append(box(((d0 + d1) / 2, (top + CABIN_HEIGHT) / 2, front + thick / 2),
                     (d1 - d0, CABIN_HEIGHT - top, thick), white, 0))
    parts.append(box(((left + right) / 2, CABIN_HEIGHT / 2, back - thick / 2), (right - left, CABIN_HEIGHT, thick), white, 0))
    parts.append(box((right - thick / 2, CABIN_HEIGHT / 2, (front + back) / 2), (thick, CABIN_HEIGHT, back - front), white, 0))
    if area == CABIN:
        z0, z1, y0, y1 = WINDOW
        x = left + thick / 2
        parts.append(box((x, y0 / 2, (front + back) / 2), (thick, y0, back - front), white, 0))
        parts.append(box((x, (y1 + CABIN_HEIGHT) / 2, (front + back) / 2), (thick, CABIN_HEIGHT - y1, back - front), white, 0))
        parts.append(box((x, (y0 + y1) / 2, (front + z0) / 2), (thick, y1 - y0, z0 - front), white, 0))
        parts.append(box((x, (y0 + y1) / 2, (z1 + back) / 2), (thick, y1 - y0, back - z1), white, 0))
        # The frame of the window from outside, and a flower box under it.
        for z in (z0, z1):
            parts.append(box((left - 0.02, (y0 + y1) / 2, z), (0.06, y1 - y0 + 0.1, 0.07), trim, 0.01))
        for y in (y0, y1):
            parts.append(box((left - 0.02, y, (z0 + z1) / 2), (0.06, 0.07, z1 - z0 + 0.1), trim, 0.01))
        parts.append(box((left - 0.12, y0 - 0.12, (z0 + z1) / 2), (0.2, 0.16, z1 - z0 + 0.1), colour(DARK_WOOD), 0.02))
        for k, flower in enumerate(("ee6f8f", "f5d143", "e8545b", "ee6f8f")):
            parts.append(ball((left - 0.12, y0 + 0.0, z0 + 0.1 + k * 0.2), (0.07, 0.06, 0.07), colour(flower), 8))
    else:
        parts.append(box((left + thick / 2, CABIN_HEIGHT / 2, (front + back) / 2), (thick, CABIN_HEIGHT, back - front),
                         white, 0))
    # Weatherboards: thin lines across the walls every 0.25 m.
    for y in [0.25 * k for k in range(1, 11)]:
        if y >= CABIN_HEIGHT:
            break
        parts.append(box(((left + right) / 2, y, back + 0.005), (right - left, 0.025, 0.012), colour("dcd8cc"), 0))
        parts.append(box((right + 0.005, y, (front + back) / 2), (0.012, 0.025, back - front), colour("dcd8cc"), 0))
        for a, b in ((left, d0), (d1, right)):
            parts.append(box(((a + b) / 2, y, front - 0.005), (b - a, 0.025, 0.012), colour("dcd8cc"), 0))
        if area != CABIN:
            parts.append(box((left - 0.005, y, (front + back) / 2), (0.012, 0.025, back - front), colour("dcd8cc"), 0))
    # Corners and roof.
    for x in (left, right):
        for z in (front, back):
            parts.append(box((x, CABIN_HEIGHT / 2, z), (0.1, CABIN_HEIGHT, 0.1), blue, 0.01))
    parts.append(box(((left + right) / 2, CABIN_HEIGHT + 0.08, (front + back) / 2),
                     (right - left + 0.4, 0.16, back - front + 0.4), trim, 0.03))
    parts.append(box(((left + right) / 2, CABIN_HEIGHT + 0.2, (front + back) / 2),
                     (right - left + 0.2, 0.08, back - front + 0.2), colour("8f9aa0"), 0.02))
    if painted_door:
        parts.append(box(((d0 + d1) / 2, top / 2, front - 0.03), (d1 - d0, top, 0.05), colour("3c7fb8"), 0.01))
        parts.append(box((d1 - 0.12, 1.0, front - 0.07), (0.06, 0.12, 0.04), colour(STEEL), 0.01))
        # A board nailed across the door, because it is out of order.
        parts.append(box(((d0 + d1) / 2, 1.2, front - 0.08), (d1 - d0 + 0.25, 0.16, 0.04), colour(WOOD), 0.01, turn=0,
                         roll=12))
    return parts


def _women_cabin():
    return _cabin(CABIN, (-DOOR_WIDTH / 2, DOOR_WIDTH / 2, DOOR_HEIGHT))


def _men_cabin():
    middle = (MEN[0] + MEN[1]) / 2
    return _cabin(MEN, (middle - DOOR_WIDTH / 2, middle + DOOR_WIDTH / 2, DOOR_HEIGHT), painted_door=True)


def _bar():
    """A counter along the left side, bottles behind it and a striped roof on four posts."""
    wood, dark, white = colour(WOOD), colour(DARK_WOOD), colour(WHITE)
    parts = []
    middle, length = (BAR_FROM + BAR_TO) / 2, BAR_TO - BAR_FROM
    parts.append(box((BAR_X, 0.52, middle), (0.55, 1.04, length), wood, 0.02))
    parts.append(box((BAR_X + 0.05, 1.08, middle), (0.75, 0.06, length + 0.1), dark, 0.02))
    # Planks on the front of the counter.
    for k in range(int(length / 0.3)):
        parts.append(box((BAR_X + 0.29, 0.52, BAR_FROM + 0.15 + k * 0.3), (0.02, 0.95, 0.24), colour("b98a5e"), 0))
    # Shelf with bottles behind the bar, against the railing.
    shelf_x = LEFT + 0.45
    parts.append(box((shelf_x, 0.6, middle), (0.4, 1.2, length - 0.4), dark, 0.02))
    bottles = ("3d7a50", "8a3b2a", "e9a830", "2f5d8a", "d9e4dc")
    for k in range(14):
        z = BAR_FROM + 0.45 + k * (length - 0.9) / 13
        parts.append(lathe((shelf_x + 0.05, 1.2, z), [(0, 0), (0.045, 0), (0.045, 0.18), (0.018, 0.24), (0.018, 0.3),
                                                       (0, 0.3)], colour(bottles[k % len(bottles)]), 10))
    # A cooler at the end of the counter.
    parts.append(box((BAR_X - 0.6, 0.45, BAR_TO + 0.35), (0.7, 0.9, 0.55), colour("d9e4dc"), 0.04))
    parts.append(box((BAR_X - 0.6, 0.62, BAR_TO + 0.06), (0.6, 0.5, 0.02), glass(), 0))
    # The roof.
    left, right, front, back = CANOPY
    posts = [(left + 0.25, front + 0.2), (right - 0.2, front + 0.2), (left + 0.25, back - 0.2), (right - 0.2, back - 0.2)]
    for x, z in posts:
        parts.append(rod((x, 0, z), 0.07, 2.6, white, 10))
    stripes = 8
    for k in range(stripes):
        z0 = front + (back - front) * k / stripes
        parts.append(box(((left + right) / 2, 2.68, z0 + (back - front) / stripes / 2),
                         (right - left + 0.3, 0.1, (back - front) / stripes), colour(BLUE if k % 2 else WHITE), 0))
    # A frilled edge along the front, and a board for the name of the raft (the sign is put on in Unity).
    for k in range(12):
        x = left + 0.15 + k * (right - left) / 11.5
        parts.append(box((x, 2.55, front - 0.02), (0.26, 0.18, 0.02), colour(BLUE if k % 2 else WHITE), 0))
    parts.append(box(((left + right) / 2, 3.05, front + 0.02), (3.1, 0.82, 0.06), colour(NAVY), 0.02))
    for x in (left + 0.4, right - 0.4):
        parts.append(box((x, 2.85, front + 0.02), (0.06, 0.4, 0.06), colour(NAVY), 0))
    # Bar stools.
    for z in (BAR_FROM + 0.8, middle, BAR_TO - 0.8):
        parts.append(rod((BAR_X + 0.75, 0, z), 0.03, 0.72, colour(STEEL), 8))
        parts.append(lathe((BAR_X + 0.75, 0.72, z), rounded(0.19, 0.07, 0.03), colour(RED), 14))
    return parts


def _tables():
    """Round tables with chairs and umbrellas."""
    parts = []
    for k, (x, z) in enumerate(TABLES):
        top = colour(WHITE)
        parts.append(rod((x, 0, z), 0.04, 0.74, colour(STEEL), 8))
        parts.append(lathe((x, 0, z), rounded(0.28, 0.03, 0.01), colour(STEEL), 12))
        parts.append(lathe((x, 0.72, z), rounded(0.42, 0.04, 0.015), top, 18))
        for a in (0, 120, 240):
            r = math.radians(a + 30 * k)
            cx, cz = x + math.cos(r) * 0.72, z + math.sin(r) * 0.72
            parts.append(box((cx, 0.44, cz), (0.42, 0.05, 0.42), colour(BLUE), 0.02, turn=-a))
            back = (cx + math.cos(r) * 0.2, 0.7, cz + math.sin(r) * 0.2)
            parts.append(box(back, (0.42, 0.5, 0.05) if abs(math.sin(r)) > 0.7 else (0.05, 0.5, 0.42),
                             colour(BLUE), 0.02))
            for dx, dz in ((-0.17, -0.17), (0.17, -0.17), (-0.17, 0.17), (0.17, 0.17)):
                parts.append(rod((cx + dx, 0, cz + dz), 0.015, 0.44, colour(STEEL), 6))
        # The umbrella.
        parts.append(rod((x, 0.74, z), 0.025, 1.6, colour(WHITE), 8))
        cloth = colour(("e4553a", "f0b440", "2f6fa8")[k % 3])
        parts.append(lathe((x, 2.0, z), [(0, 0.42), (0.4, 0.33), (0.9, 0.14), (1.2, 0.0), (1.18, -0.05), (0, 0.2)],
                           cloth, 16))
        # A glass of beer on the table.
        parts.append(lathe((x + 0.12, 0.76, z - 0.1), [(0, 0), (0.035, 0), (0.04, 0.14), (0, 0.14)],
                           colour("e9a830"), 10))
    return parts


def _gangway():
    """Steps up from the deck to the sea wall, with rope rails."""
    parts = []
    steps = 10
    rise = SHORE_HEIGHT / steps
    run = (FRONT - GANGWAY_END) / steps
    wood = colour(WOOD)
    for k in range(steps):
        z = FRONT - run * (k + 0.5)
        parts.append(box((0, rise * (k + 1) - 0.05, z), (GANGWAY_WIDTH, 0.08, run + 0.04), wood, 0.01))
    side, rope = colour(NAVY), colour(ROPE)
    for x in (-GANGWAY_WIDTH / 2, GANGWAY_WIDTH / 2):
        parts.append(tube([(x, -0.05, FRONT), (x, SHORE_HEIGHT - 0.05, GANGWAY_END)], 0.07, side, 8, 0))
        for k in range(0, steps + 1, 2):
            t = k / steps
            parts.append(rod((x, SHORE_HEIGHT * t, FRONT - (FRONT - GANGWAY_END) * t), 0.03, 0.95, colour(STEEL), 6))
        parts.append(tube([(x, 0.95, FRONT), (x, SHORE_HEIGHT + 0.95, GANGWAY_END)], 0.025, rope, 6, 0))
    return parts


def _gate():
    """Steps from the land up onto the sea wall, and an arch over them with a board for the name of the raft."""
    parts = []
    steps, depth = 4, 0.35
    rise = (SHORE_HEIGHT - GROUND) / steps
    stone = colour("c9c4b8")
    for k in range(steps):
        top = GROUND + rise * (k + 1)
        z = WALL_LAND_FACE - depth * (steps - k - 0.5)
        parts.append(box((0, (GROUND + top) / 2, z), (GANGWAY_WIDTH + 0.2, top - GROUND, depth), stone, 0.01))
    navy, white = colour(NAVY), colour(WHITE)
    z = -19.4
    for x in (-0.95, 0.95):
        parts.append(rod((x, GROUND, z), 0.08, 2.9, white, 10))
    parts.append(box((0, GROUND + 2.95, z), (2.3, 0.14, 0.14), navy, 0.02))
    parts.append(box((0, GROUND + 2.75, z - 0.05), (2.2, 0.6, 0.06), navy, 0.02))
    parts += _life_ring((0.95, GROUND + 1.5, z - 0.12))
    return parts


def _string_lights():
    """Bulbs on wires from the cabins to two tall posts at the front corners."""
    parts = []
    wire, white = colour("2b2b2b"), colour(WHITE)
    tall = 3.2
    corners = [(LEFT + 0.25, FRONT + 0.25), (RIGHT - 0.25, FRONT + 0.25)]
    for x, z in corners:
        parts.append(rod((x, 0, z), 0.06, tall, white, 8))
    tops = [(CABIN[0], CABIN_HEIGHT + 0.1, CABIN[2]), (MEN[1], CABIN_HEIGHT + 0.1, MEN[2]),
            (CANOPY[1], 2.75, CANOPY[2])]
    lines = [(tops[0], (corners[0][0], tall, corners[0][1])), (tops[1], (corners[1][0], tall, corners[1][1])),
             ((corners[0][0], tall, corners[0][1]), (corners[1][0], tall, corners[1][1]))]
    for start, end in lines:
        points = []
        count = 12
        length = math.dist(start, end)
        for k in range(count + 1):
            t = k / count
            sag = math.sin(math.pi * t) * 0.06 * length
            points.append(tuple(start[i] + (end[i] - start[i]) * t for i in range(3)))
            points[-1] = (points[-1][0], points[-1][1] - sag, points[-1][2])
        parts.append(tube(points, 0.008, wire, 4, 0))
        bulbs = max(4, round(length / 0.9))
        for k in range(1, bulbs):
            t = k / bulbs
            sag = math.sin(math.pi * t) * 0.06 * length
            point = [start[i] + (end[i] - start[i]) * t for i in range(3)]
            parts.append(ball((point[0], point[1] - sag - 0.06, point[2]), (0.05, 0.06, 0.05), glow(), 8))
    return parts


def _extras():
    """A flag at the back, plants and a bench between the cabins and the bar."""
    parts = []
    parts.append(rod((RIGHT - 0.6, 0, BACK - 0.5), 0.05, 5.0, colour(WHITE), 8))
    parts.append(box((RIGHT - 1.05, 4.6, BACK - 0.5), (0.85, 0.5, 0.02), colour(RED), 0))
    parts.append(box((RIGHT - 1.05, 4.6, BACK - 0.5), (0.85, 0.14, 0.025), colour(WHITE), 0))
    for x, z in ((-2.3, -2.9), (-6.3, -3.2), (6.3, -3.4)):
        parts.append(lathe((x, 0, z), [(0, 0), (0.24, 0), (0.3, 0.45), (0, 0.45)], colour("cf6a3c"), 12))
        parts.append(blob((x, 0.75, z), (0.36, 0.42, 0.36), colour("4f9a4b"), 1, 0.15, int(abs(x) * 10)))
    # A bench in front of the cabins, where people wait.
    bench = colour(WOOD)
    parts.append(box((-3.4, 0.45, -3.3), (1.6, 0.06, 0.42), bench, 0.02))
    for x in (-4.0, -2.8):
        parts.append(box((x, 0.22, -3.3), (0.06, 0.44, 0.38), colour(DARK_WOOD), 0.01))
    # Coiled rope and a small anchor near the gangway.
    rope = colour(ROPE)
    for k in range(4):
        parts.append(lathe((-1.6, 0.04 * k, FRONT + 0.9), [(0.2, 0), (0.24, 0.0), (0.24, 0.04), (0.2, 0.04), (0.2, 0)],
                           rope, 16))
    return parts
