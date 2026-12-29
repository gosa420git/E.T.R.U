"""Gordan's house and the round street around it.

A gentle nod to a famous cul-de-sac of old games, not a copy: an old two-storey wooden house with a hip roof,
a garage at its side, boarded windows below, steps up to a porch with a balustrade and a low fence, with
bungalows and palm trees around the roundabout. Everything is in the shapes and colours of the town.

Gordan's house has its origin in the middle of its front fence, where the yard meets the sidewalk. The bungalows
have it in the middle of their walls, like the houses in houses.py. All fronts look towards -z.
The numbers of the colliders are repeated in HomeStreetBuilder.cs.
"""
import math

from .kit import ball, box, join, lathe, reset, rounded
from .town import BOX_FACES, Face, blob, colour, door, finish, glass, hip_roof, solid, walls, window

CREAM = "f7efdd"
PLANK, PLANK_DARK, PLANK_LIGHT = "c99a63", "a5764a", "d9ad78"
SLATE = "6f7f96"
CONCRETE = "b9b4aa"
BOARD = "e0a25a"
FENCE = "5e4632"
GARAGE_DOOR = "aeb3b4"
# The one green thing: the front door. Those who know, know.
FRONT_DOOR = "3e8a4a"

# Gordan's house, measured from the middle of the house itself.
HOUSE_WIDTH, HOUSE_DEPTH, HOUSE_HEIGHT = 11.0, 9.0, 6.6
FLOOR = 0.8  # The ground floor stands on a low concrete base, so steps lead up to the door.
STOREY = 2.9
GARAGE = (-8.3, -2.5, 5.6, 3.2, 6.0)  # middle x, middle z, width, height, depth
PORCH = (1.6, -5.55, 7.2, 2.1)  # middle x, middle z, width, depth
DOOR_X = -0.8
FENCE_Z = -9.5
LOT_LEFT = GARAGE[0] - GARAGE[2] / 2 - 0.6
LOT_RIGHT = PORCH[0] + PORCH[2] / 2 + 1.2
LOT_BACK = HOUSE_DEPTH / 2 + 3.5
# The origin of the model: the middle of the front fence of the whole lot.
PIVOT = ((LOT_LEFT + LOT_RIGHT) / 2, 0.0, FENCE_Z)

# Bungalows: width, height of the walls, depth.
BUNGALOW = (12.0, 3.4, 10.0)


def build(models_folder):
    reset()
    models = [join("Gordan House", _gordan_house(), PIVOT)]
    palettes = (("a9cbd8", "8a9aa6", "f3efe4"), ("efe0bd", "8c5a3c", "c9683f"),
                ("e9b9a0", "6d7a86", "f3efe4"), ("cfe0b8", "9b6447", "f7efdd"))
    for index, palette in enumerate(palettes):
        kind = _bungalow_porch if index % 2 == 0 else _bungalow_carport
        models.append(join(f"Bungalow {index + 1}", kind(*palette)))
    models.append(join("Palm Tall", _palm(8.2, 0.9, 11, 1)))
    models.append(join("Palm Short", _palm(5.6, 0.6, 10, 2)))
    finish(models, name="Home Street")


# ---------------------------------------------------------------- Gordan's house

def _gordan_house():
    w, d, h = HOUSE_WIDTH, HOUSE_DEPTH, HOUSE_HEIGHT
    front = Face("front", d / 2)
    frame = colour(CREAM)
    parts = walls(w, d, h, colour(PLANK), colour(CONCRETE), FLOOR)
    for side, length in ((Face("front", d / 2), w), (Face("left", w / 2), d), (Face("right", w / 2), d),
                         (Face("back", d / 2), w)):
        parts += _planks(side, length, FLOOR + 0.1, h - 0.1)
    # The board between the floors and the one under the roof.
    for side, length in ((Face("front", d / 2), w), (Face("left", w / 2), d), (Face("right", w / 2), d),
                         (Face("back", d / 2), w)):
        parts.append(side.box(0, FLOOR + STOREY, (length + 0.16, 0.2, 0.08), colour(PLANK_DARK)))
        parts.append(side.box(0, h - 0.12, (length + 0.16, 0.24, 0.1), frame))
        for x in (-length / 2, length / 2):
            parts.append(side.box(x, (FLOOR + h) / 2, (0.18, h - FLOOR, 0.1), colour(PLANK_DARK)))
    parts += hip_roof(w, d, h, 2.5, SLATE, rows=5, reach=0.6)
    parts += _dormer(front, h)

    ground, upper = FLOOR + 1.35, FLOOR + STOREY + 1.45
    parts += _front_door(front)
    parts += _boarded_window(front, -3.6, ground, 2.8, 1.5)
    parts += window(front, 3.3, ground, frame, 2.0, 1.1)
    parts += window(front, -3.0, upper, frame, 1.7, 1.3)
    parts += window(front, 2.9, upper, frame, 1.9, 1.3)
    for side, xs in ((Face("left", w / 2), (-2.0, 2.0)), (Face("right", w / 2), (-2.0, 2.0)),
                     (Face("back", d / 2), (-3.0, 0.5, 3.4))):
        for y in (ground, upper):
            for x in xs:
                parts += window(side, x, y, frame, 1.3, 1.2, plain=True)
    # An old box of an air conditioner and a dish, because the house is old and so is the dish.
    right = Face("right", w / 2)
    parts.append(right.box(1.0, upper - 1.0, (0.9, 0.62, 0.36), colour("ddd6c6")))
    parts.append(lathe(right.at(-1.0, h - 0.6, 0.55), rounded(0.42, 0.12, 0.04, 2), colour("e4e0d6"), 14,
                       tilt=-70, turn=90))

    parts += _garage()
    parts += _porch()
    parts += _yard()
    return parts


def _planks(face, length, low, high, gap=0.34):
    """Thin dark lines between the boards, with a lighter board here and there."""
    parts = []
    count = int((high - low) / gap)
    for k in range(count + 1):
        y = low + k * gap
        parts.append(face.box(0, y, (length - 0.1, 0.035, 0.025), colour(PLANK_DARK)))
        if k % 3 == 1 and k < count:
            parts.append(face.box(((k * 37) % 7 - 3) * 0.45, y + gap / 2, (length * 0.38, gap - 0.06, 0.015),
                                  colour(PLANK_LIGHT)))
    return parts


def _dormer(front, h):
    """A small window that looks out of the roof above the door."""
    frame = colour(CREAM)
    x, y = DOOR_X + 0.8, h + 1.0
    parts = [front.box(x, y, (2.0, 1.2, 1.9), colour(PLANK), -1.9)]
    parts.append(front.box(x, y, (1.3, 0.7, 0.05), frame, 0.0))
    parts.append(front.box(x, y, (1.1, 0.5, 0.02), glass(), 0.05))
    half = 1.25
    out = front.out[1]
    z0, z1 = front.origin[1] + out * 0.25, front.origin[1] - out * 1.9
    roof = []
    for sx in (-1, 1):
        corners = [(x, y + 1.2, z0), (x + sx * half, y + 0.5, z0), (x + sx * half, y + 0.5, z1), (x, y + 1.2, z1)]
        lower = [(px, py - 0.12, pz) for px, py, pz in corners]
        roof.append(solid(corners + lower, BOX_FACES, colour(SLATE)))
    gable = [(x - half + 0.15, y + 0.58, z0 - out * 0.02), (x + half - 0.15, y + 0.58, z0 - out * 0.02),
             (x, y + 1.1, z0 - out * 0.02)]
    gable_back = [(px, py, pz + out * 0.08) for px, py, pz in gable]
    roof.append(solid(gable + gable_back, [(0, 1, 2), (5, 4, 3), (0, 3, 4, 1), (1, 4, 5, 2), (2, 5, 3, 0)], frame))
    return parts + roof


def _front_door(front):
    """A plain door with a little gable roof over it, up the steps."""
    frame, leaf = colour(CREAM), colour(FRONT_DOOR)
    x, width, height, y0 = DOOR_X, 1.1, 2.15, FLOOR
    parts = [front.box(x, y0 + height / 2 + 0.06, (width + 0.3, height + 0.16, 0.08), frame),
             front.box(x, y0 + height / 2, (width, height, 0.05), leaf, 0.08),
             front.box(x, y0 + height * 0.72, (width * 0.66, height * 0.3, 0.02), glass(), 0.13),
             front.box(x, y0 + height * 0.24, (width * 0.66, height * 0.28, 0.03), leaf, 0.13),
             front.box(x + width * 0.38, y0 + height * 0.47, (0.06, 0.2, 0.09), colour("f0b440"), 0.13)]
    x, y = DOOR_X, FLOOR + 2.55
    out = front.out[1]
    z0, z1 = front.origin[1], front.origin[1] + out * 0.9
    for sx in (-1, 1):
        corners = [(x, y + 0.55, z0), (x + sx * 1.05, y, z0), (x + sx * 1.05, y, z1), (x, y + 0.55, z1)]
        lower = [(px, py - 0.1, pz) for px, py, pz in corners]
        parts.append(solid(corners + lower, BOX_FACES, colour(SLATE)))
    gable = [(x - 0.9, y + 0.02, z1), (x + 0.9, y + 0.02, z1), (x, y + 0.5, z1)]
    gable_in = [(px, py, pz - out * 0.08) for px, py, pz in gable]
    parts.append(solid(gable + gable_in, [(0, 1, 2), (5, 4, 3), (0, 3, 4, 1), (1, 4, 5, 2), (2, 5, 3, 0)], frame))
    for sx in (-1, 1):
        parts.append(box(front.at(x + sx * 0.82, y - 0.25, 0.75), (0.1, 0.5, 0.1), frame, 0))
    return parts


def _boarded_window(face, x, y, width, height):
    """A wide window, nailed shut with boards of different ages."""
    parts = [face.box(x, y, (width + 0.26, height + 0.26, 0.07), colour(CREAM)),
             face.box(x, y, (width, height, 0.02), colour("3d3a36"), 0.07)]
    boards = ((-0.95, 0.85, BOARD), (0.0, 0.9, "c98a45"), (0.95, 0.85, "e8b46e"))
    for k, (across, part, tone) in enumerate(boards):
        parts.append(face.box(x + across, y, (part, height - 0.06, 0.04), colour(tone), 0.09))
        # Nails, two at the top and two at the bottom.
        for dy in (-1, 1):
            for dx in (-0.25, 0.25):
                parts.append(face.box(x + across + dx, y + dy * (height / 2 - 0.15), (0.05, 0.05, 0.02),
                                      colour("5b5550"), 0.13))
    parts.append(face.box(x, y + 0.1, (width + 0.4, 0.22, 0.05), colour("b07a3e"), 0.14))
    parts.append(face.box(x, y - height / 2 - 0.14, (width + 0.44, 0.1, 0.2), colour(CREAM)))
    return parts


def _garage():
    gx, gz, gw, gh, gd = GARAGE
    front = Face("front", gd / 2, (gx, gz))
    parts = walls(gw, gd, gh, colour("cbbf9f"), colour(CONCRETE), 0.5, (gx, gz))
    parts.append(box((gx, gh + 0.05, gz), (gw + 0.3, 0.12, gd + 0.3), colour("8c8a82"), 0))
    for side, length in ((Face("front", gd / 2, (gx, gz)), gw), (Face("left", gw / 2, (gx, gz)), gd)):
        parts.append(side.box(0, gh + 0.22, (length + 0.4, 0.32, 0.18), colour("9e9a90")))
    # The roll-up door: slats from top to bottom.
    door_width, door_height = 4.3, 2.65
    parts.append(front.box(0, door_height / 2 + 0.05, (door_width + 0.3, door_height + 0.2, 0.06), colour(CREAM)))
    slats = 12
    for k in range(slats):
        tone = GARAGE_DOOR if k % 2 == 0 else "9ea3a5"
        parts.append(front.box(0, 0.06 + (k + 0.5) * door_height / slats,
                               (door_width, door_height / slats - 0.02, 0.05), colour(tone), 0.06))
    parts.append(front.box(0, 0.45, (0.7, 0.1, 0.06), colour("4a4f52"), 0.12))
    parts.append(front.box(0, door_height + 0.35, (door_width + 0.2, 0.36, 0.22), colour("8c8a82")))
    return parts


def _porch():
    """A raised deck along the front, with a balustrade and steps down to the path."""
    px, pz, pw, pd = PORCH
    frame = colour(CREAM)
    top = FLOOR
    parts = [box((px, top / 2, pz), (pw, top, pd), colour(CONCRETE), 0),
             box((px, top + 0.04, pz), (pw + 0.08, 0.08, pd + 0.08), colour(PLANK_DARK), 0)]
    left, right = px - pw / 2, px + pw / 2
    front_z = pz - pd / 2
    step_left, step_right = DOOR_X - 0.85, DOOR_X + 0.85
    rail_y = top + 0.95
    # The balustrade: posts, rails and many little turned columns.
    runs = [((step_right, front_z), (right, front_z)), ((right, front_z), (right, pz + pd / 2)),
            ((left, front_z), (step_left, front_z))]
    for (x0, z0), (x1, z1) in runs:
        length = math.hypot(x1 - x0, z1 - z0)
        along_x = abs(x1 - x0) > abs(z1 - z0)
        mx, mz = (x0 + x1) / 2, (z0 + z1) / 2
        size = (length, 0.12, 0.18) if along_x else (0.18, 0.12, length)
        parts.append(box((mx, rail_y, mz), size, frame, 0))
        parts.append(box((mx, top + 0.16, mz), (size[0], 0.08, size[2]), frame, 0))
        count = max(2, int(length / 0.32))
        for k in range(count):
            t = (k + 0.5) / count
            parts.append(lathe((x0 + (x1 - x0) * t, top + 0.2, z0 + (z1 - z0) * t),
                               [(0.06, 0), (0.08, 0.15), (0.045, 0.4), (0.075, 0.6), (0.05, 0.69), (0, 0.69)],
                               frame, 6))
        for x, z in ((x0, z0), (x1, z1)):
            parts.append(box((x, top + 0.55, z), (0.22, 1.1, 0.22), frame, 0))
    # Steps down to the path, with low walls at their sides.
    steps = 4
    rise = top / steps
    for k in range(steps):
        depth = 0.42 * (steps - k)
        parts.append(box((DOOR_X, rise * (k + 0.5), front_z - depth / 2), (1.7, rise, depth), colour("c8c3b8"), 0))
    for x in (step_left - 0.11, step_right + 0.11):
        parts.append(solid([(x - 0.11, 0, front_z), (x + 0.11, 0, front_z), (x + 0.11, 0, front_z - 1.75),
                            (x - 0.11, 0, front_z - 1.75), (x - 0.11, top + 0.3, front_z),
                            (x + 0.11, top + 0.3, front_z), (x + 0.11, 0.35, front_z - 1.75),
                            (x - 0.11, 0.35, front_z - 1.75)], BOX_FACES, colour(CONCRETE)))
    return parts


def _yard():
    """The fence, the path, the driveway, the toilet full of flowers and a bin."""
    gx, gz, gw, _, gd = GARAGE
    parts = []
    path_z0 = PORCH[1] - PORCH[3] / 2 - 1.7
    parts.append(box((DOOR_X, 0.03, (path_z0 + FENCE_Z) / 2), (1.5, 0.06, path_z0 - FENCE_Z), colour("cfc9bd"), 0))
    garage_front = gz - gd / 2
    parts.append(box((gx, 0.025, (garage_front + FENCE_Z) / 2), (4.8, 0.05, garage_front - FENCE_Z),
                     colour("bdb7aa"), 0))
    # Oil stains on the driveway: Gordan's old car had problems too.
    parts.append(box((gx + 0.6, 0.055, FENCE_Z + 1.6), (1.1, 0.01, 0.8), colour("8f897d"), 0))

    lot_left, lot_right = LOT_LEFT, LOT_RIGHT
    gaps = [(gx - 2.5, gx + 2.5), (DOOR_X - 1.0, DOOR_X + 1.0)]
    edges = sorted([lot_left, lot_right] + [e for g in gaps for e in g])
    runs = [(edges[i], edges[i + 1]) for i in range(0, len(edges), 2)]
    for x0, x1 in runs:
        parts += _fence((x0, FENCE_Z), (x1, FENCE_Z))
    back = LOT_BACK
    parts += _fence((lot_right, FENCE_Z), (lot_right, back))
    parts += _fence((lot_left, FENCE_Z), (lot_left, garage_front - 0.2))
    parts += _fence((lot_left, gz + gd / 2 + 0.2), (lot_left, back))
    parts += _fence((lot_left, back), (lot_right, back))

    # An old toilet in the front yard, full of flowers.
    toilet = (3.0, 0, FENCE_Z + 1.5)
    white = colour("f4f2ec")
    parts.append(lathe(toilet, [(0.2, 0), (0.17, 0.12), (0.14, 0.28), (0.3, 0.38), (0.34, 0.44), (0.25, 0.46),
                                (0.2, 0.3), (0, 0.3)], white, 16, scale=(1, 1.3)))
    parts.append(box((toilet[0], 0.66, toilet[2] + 0.46), (0.55, 0.44, 0.2), white, 0.04))
    parts.append(box((toilet[0], 0.9, toilet[2] + 0.46), (0.6, 0.05, 0.24), white, 0.02))
    for k, tone in enumerate(("e4553a", "f0b440", "e86aa0", "e4553a", "f7efdd")):
        angle = k * 2.4
        parts.append(blob((toilet[0] + math.cos(angle) * 0.13, 0.52, toilet[2] + math.sin(angle) * 0.16),
                          (0.11, 0.1, 0.11), colour(tone), 1, 0.1, 40 + k))
    parts.append(blob((toilet[0], 0.46, toilet[2]), (0.26, 0.12, 0.3), colour("4f9a55"), 1, 0.1, 47))
    # A bin by the driveway and a black bag next to it.
    parts.append(lathe((gx + 3.0, 0, FENCE_Z + 0.7), [(0.28, 0), (0.33, 0.95), (0.36, 0.98), (0, 1.0)],
                       colour("3f6a8a"), 12))
    parts.append(blob((gx + 3.7, 0.28, FENCE_Z + 0.5), (0.34, 0.3, 0.3), colour("2e2f33"), 1, 0.12, 51))
    # Grass and bushes along the front of the house.
    for k, x in enumerate((-4.9, -2.4, 2.0, 4.8)):
        parts.append(blob((x, 0.3, -HOUSE_DEPTH / 2 - (2.4 if x > 0 else 0.5)), (0.5, 0.38, 0.4),
                          colour("5a9c56"), 1, 0.12, 60 + k))
    return parts


def _fence(start, end, height=0.85):
    """Dark wooden boards on two rails."""
    (x0, z0), (x1, z1) = start, end
    length = math.hypot(x1 - x0, z1 - z0)
    if length < 0.3:
        return []
    along_x = abs(x1 - x0) > abs(z1 - z0)
    mx, mz = (x0 + x1) / 2, (z0 + z1) / 2
    wood, dark = colour(FENCE), colour("4b3828")
    parts = []
    for y in (0.3, height - 0.25):
        parts.append(box((mx, y, mz), (length, 0.08, 0.06) if along_x else (0.06, 0.08, length), dark, 0))
    count = max(1, int(length / 0.24))
    for k in range(count):
        t = (k + 0.5) / count
        tall = height - (0.06 if k % 2 else 0)
        size = (0.17, tall, 0.04) if along_x else (0.04, tall, 0.17)
        offset = (0, 0.05) if along_x else (0.05, 0)
        parts.append(box((x0 + (x1 - x0) * t - offset[0], tall / 2, z0 + (z1 - z0) * t - offset[1]), size, wood, 0))
    return parts


# ---------------------------------------------------------------- bungalows

def _bungalow_base(wall, roof):
    w, h, d = BUNGALOW
    parts = walls(w, d, h, colour(wall), colour(CONCRETE), 0.45)
    parts += hip_roof(w, d, h, 2.4, roof, rows=4, reach=0.7)
    for side, xs in ((Face("left", w / 2), (-2.2, 2.2)), (Face("right", w / 2), (-2.2, 2.2)),
                     (Face("back", d / 2), (-3.6, 0, 3.6))):
        for x in xs:
            parts += window(side, x, 1.75, colour(CREAM), 1.3, 1.2, plain=True)
    return parts


def _bungalow_porch(wall, roof, trim):
    """A bungalow with a deep porch roof on posts all along the front."""
    w, h, d = BUNGALOW
    front, frame = Face("front", d / 2), colour(trim)
    parts = _bungalow_base(wall, roof)
    parts += door(front, -0.6, frame, colour("c9683f"))
    for x in (-3.9, 3.0):
        parts += window(front, x, 1.75, frame, 2.0, 1.3)
    parts.append(box((0, 0.12, -d / 2 - 1.1), (w - 1.2, 0.24, 2.2), colour(CONCRETE), 0))
    for x in (-5.0, -1.6, 1.6, 5.0):
        parts.append(box((x, 1.5, -d / 2 - 2.0), (0.18, 2.8, 0.18), frame, 0))
    roof_front = [(-w / 2 + 0.4, h - 0.05, -d / 2), (w / 2 - 0.4, h - 0.05, -d / 2),
                  (w / 2 - 0.4, 2.95, -d / 2 - 2.4), (-w / 2 + 0.4, 2.95, -d / 2 - 2.4)]
    parts.append(solid(roof_front + [(x, y - 0.14, z) for x, y, z in roof_front], BOX_FACES, colour(roof)))
    parts.append(box((0, 2.9, -d / 2 - 2.0), (w - 0.8, 0.16, 0.14), frame, 0))
    for x in (-4.5, 4.5):
        parts.append(blob((x, 0.35, -d / 2 - 2.6), (0.55, 0.4, 0.4), colour("5a9c56"), 1, 0.12, int(x * 3) + 80))
    return parts


def _bungalow_carport(wall, roof, trim):
    """A bungalow with a wide window, a white band and a flat carport at its side."""
    w, h, d = BUNGALOW
    front, frame = Face("front", d / 2), colour(trim)
    parts = _bungalow_base(wall, roof)
    parts.append(front.box(0, 2.6, (w + 0.1, 0.35, 0.06), colour(CREAM)))
    parts += door(front, 2.6, frame, colour("2c5d96"))
    parts += window(front, -2.2, 1.7, frame, 4.2, 1.35)
    parts += window(front, 4.7, 1.75, frame, 1.2, 1.2)
    parts.append(front.box(2.6, 0.08, (2.2, 0.16, 1.2), colour(CONCRETE)))
    # The carport on the right, as seen from the street.
    cx = w / 2 + 1.7
    parts.append(box((cx, 2.55, 0.5), (3.4, 0.14, 6.0), colour("a6a49c"), 0))
    for z in (-2.3, 3.3):
        parts.append(box((cx + 1.55, 1.25, z), (0.14, 2.5, 0.14), frame, 0))
    parts.append(box((cx, 0.02, -0.5), (3.2, 0.04, 8.0), colour("bdb7aa"), 0))
    parts.append(blob((-w / 2 + 0.8, 0.4, -d / 2 - 0.7), (0.7, 0.5, 0.55), colour("5a9c56"), 1, 0.12, 90))
    return parts


# ---------------------------------------------------------------- palms

def _palm(height, lean, fronds, seed):
    """A curved trunk of rings and a crown of drooping leaves."""
    parts = []
    rings = 11
    top = (0.0, 0.0)
    for k in range(rings):
        t0, t1 = k / rings, (k + 1) / rings
        x0, x1 = lean * t0 ** 2, lean * t1 ** 2
        radius = 0.26 - 0.09 * t0
        tone = "9a7a55" if k % 2 == 0 else "86684a"
        segment = height / rings
        parts.append(lathe((x0, height * t0, 0), [(radius * 1.15, 0), (radius, segment * 0.35),
                                                  (radius * 0.92, segment * 0.98), (0, segment * 1.02)],
                           colour(tone), 8, roll=-math.degrees(math.atan2(2 * lean * t0, height)) * 0.8))
        top = (x1, height * t1)
    tx, ty = top
    parts.append(ball((tx, ty + 0.05, 0), (0.42, 0.32, 0.42), colour("7a6a3a"), 10))
    for k in range(3):
        a = k * math.tau / 3 + seed
        parts.append(ball((tx + math.cos(a) * 0.3, ty - 0.18, math.sin(a) * 0.3), (0.15, 0.15, 0.15),
                          colour("6b4b2a"), 8))
    greens = ("4f9250", "5ea85a", "3f8456", "6dab55")
    for k in range(fronds):
        angle = k * math.tau / fronds + seed * 0.7
        length = 3.3 + 0.5 * math.sin(k * 2.1 + seed)
        parts.append(_frond((tx, ty + 0.1, 0), angle, length, 0.5 + 0.3 * (k % 2), colour(greens[k % 4])))
    # A few young leaves stand up in the middle.
    for k in range(4):
        angle = k * math.tau / 4 + seed + 0.4
        parts.append(_frond((tx, ty + 0.2, 0), angle, 1.8, 1.0, colour(greens[(k + 1) % 4]), 6, 0.7))
    return parts


def _frond(base, angle, length, rise, surface, segments=8, width=1.1):
    """One leaf: two halves in a V that go up a little and then hang down, widest in the middle."""
    way = (math.cos(angle), math.sin(angle))
    side = (-way[1], way[0])
    sections = []
    for i in range(segments + 1):
        s = i / segments
        out = length * s
        up = rise * 4 * s * (1 - s) - 1.9 * s ** 2
        half = max(0.05, width * 0.5 * math.sin(math.pi * min(1.0, 0.15 + s * 0.95)) ** 0.6)
        cx, cy, cz = base[0] + way[0] * out, base[1] + up, base[2] + way[1] * out
        drop = half * 0.35
        left = (cx - side[0] * half, cy - drop, cz - side[1] * half)
        right = (cx + side[0] * half, cy - drop, cz + side[1] * half)
        sections.append((left, (cx, cy, cz), right))
    parts = []
    thick = 0.05
    for a, b in zip(sections, sections[1:]):
        for edge in (0, 2):
            top = [a[1], a[edge], b[edge], b[1]]
            low = [(x, y - thick, z) for x, y, z in top]
            parts.append(solid([top[0], top[1], low[1], low[0], top[3], top[2], low[2], low[3]], BOX_FACES, surface))
    return join("frond", parts)
