"""The houses along the streets, each in two colours. The sizes are repeated in HouseCatalogue.cs."""
import itertools

from .kit import box, join, lathe, reset, rounded
from .town import (Face, awning, blob, chimney, colour, cooler, door, finish, flat_roof, gable_roof, glass, hip_roof,
                   sides, walls, window)

CREAM = "f7efdd"


def build(models_folder):
    reset()
    kinds = (_cottage, _family_house, _shop, _flats, _town_house, _bakery)
    palettes = {
        _cottage: (("f4d58a", "c9683f", "2f7f79"), ("a9d3e0", "b5523a", "c9683f")),
        _family_house: (("f2b48c", "b5523a", "2f7f79"), ("f3e4c8", "c9683f", "3d78b0")),
        _shop: (("9fd0b8", "2f7f79", "e2703a"), ("f0c46a", "2c5d96", "2c5d96")),
        _flats: (("f3e4c8", "e2703a", "2f7f79"), ("e8a07c", "f7efdd", "2c5d96")),
        _town_house: (("d98468", "4d6673", "2f7f79"), ("b9cfe0", "5a5f6b", "c9683f")),
        _bakery: (("f7e3b4", "b5523a", "d8412f"), ("c6dfb4", "c9683f", "e8a23a")),
    }
    models = []
    for (index, kind), version in itertools.product(enumerate(kinds, 1), (0, 1)):
        models.append(join(f"House {index}{'AB'[version]}", kind(*palettes[kind][version])))
    finish(models)


def _around(width, depth, rows, frame, xs_side=(-2.4, 2.4), xs_back=(-3.5, 0, 3.5)):
    """Simple windows on the sides and on the back."""
    parts = []
    for face, xs in ((Face("left", width / 2), xs_side), (Face("right", width / 2), xs_side),
                     (Face("back", depth / 2), xs_back)):
        for y in rows:
            for x in xs:
                parts += window(face, x, y, frame, plain=True)
    return parts


def _cottage(wall, roof, accent):
    w, d, h = 12, 10, 3.6
    front, frame = Face("front", d / 2), colour(CREAM)
    parts = walls(w, d, h, colour(wall), colour("c9b796"), 0.7)
    parts += hip_roof(w, d, h, 3.2, roof)
    parts += chimney(3, h + 1.6, 1.2)
    parts += door(front, 0, frame, colour(accent))
    for x in (-3.7, 3.7):
        parts += window(front, x, 1.95, frame, 1.5, 1.4, colour(accent), colour("e4553a"))
    # A small porch.
    for x in (-1.3, 1.3):
        parts.append(front.box(x, 1.3, (0.16, 2.6, 0.16), frame, 0.85))
    parts.append(front.box(0, 2.72, (3.3, 0.22, 1.3), colour(roof)))
    parts.append(front.box(0, 2.9, (2.5, 0.2, 1.0), colour(roof)))
    for x in (-5.2, -2.2, 2.2, 5.2):
        parts.append(blob(front.at(x, 0.3, 0.45), (0.55, 0.45, 0.38), colour("5a9c56"), 2, 0.12, int(x * 10) + 60))
    return parts + _around(w, d, (1.95,), frame, (-2.2, 2.2))


def _family_house(wall, roof, accent):
    w, d, h = 13, 11, 6.2
    front, frame = Face("front", d / 2), colour(CREAM)
    parts = walls(w, d, h, colour(wall), colour("d9c7a4"), 0.8)
    parts += gable_roof(w, d, h, 3.4, roof, colour(wall))
    parts += chimney(-3.4, h + 1.5, 1.6, 2.2)
    parts += door(front, 0, frame, colour(accent))
    parts += awning(front, 0, 2.95, 2.2, colour(accent), colour(accent), 1.0, 0.35)
    for x in (-4.2, 4.2):
        parts += window(front, x, 1.95, frame, 1.5, 1.5, colour(accent))
    for x in (-4.2, 0, 4.2):
        parts += window(front, x, 4.75, frame, 1.3, 1.45, colour(accent), colour("e4553a"))
    # Two small windows look out of the roof.
    for x in (-2.6, 2.6):
        parts.append(front.box(x, h + 1.15, (1.5, 1.5, 1.9), colour(wall), -2.3))
        parts.append(front.box(x, h + 1.2, (1.05, 1.0, 0.05), frame, -0.4))
        parts.append(front.box(x, h + 1.2, (0.85, 0.8, 0.02), glass(), -0.35))
        parts.append(front.box(x, h + 2.0, (1.9, 0.18, 2.3), colour(roof), -2.45))
    parts += cooler(Face("right", w / 2), 0.4, 3.4)
    return parts + _around(w, d, (1.95, 4.75), frame)


def _shop(wall, accent, cloth):
    w, d, h = 15, 12, 7.2
    front, frame = Face("front", d / 2), colour(CREAM)
    parts = walls(w, d, h, colour(wall), colour(accent), 3.3)
    parts += flat_roof(w, d, h, frame)
    for x in (-4.6, 4.6):
        parts.append(front.box(x, 1.55, (4.6, 2.5, 0.1), frame))
        parts.append(front.box(x, 1.6, (4.3, 2.1, 0.02), glass(), 0.1))
        for k in (-1.05, 0, 1.05):
            parts.append(front.box(x + k, 1.6, (0.08, 2.1, 0.05), frame, 0.1))
        parts += awning(front, x, 3.25, 5.0, colour(cloth), frame)
    parts += door(front, 0, frame, colour(cloth), 1.3, 2.3)
    # An empty board for the name of the shop.
    parts.append(front.box(0, 3.85, (13.6, 0.75, 0.16), colour(accent)))
    parts.append(front.box(0, 3.85, (13.2, 0.5, 0.03), colour("f0b440"), 0.16))
    for x in (-5.4, -1.8, 1.8, 5.4):
        parts += window(front, x, 5.6, frame, 1.5, 1.5, None, colour("e4553a") if abs(x) > 3 else None)
    parts += _roof_things(h, -3.5, 2.0)
    parts += cooler(Face("left", w / 2), 1.5, 5.4) + cooler(Face("left", w / 2), 3.4, 5.4)
    return parts + _around(w, d, (5.6,), frame, (-3.2, 3.2), (-4.5, 0, 4.5))


def _flats(wall, accent, rail):
    w, d, h = 17, 13, 12.4
    front, frame = Face("front", d / 2), colour(CREAM)
    parts = walls(w, d, h, colour(wall), colour("c7b08c"), 2.9)
    parts += flat_roof(w, d, h, colour(accent))
    parts += door(front, 0, frame, colour(rail), 1.7, 2.3)
    parts.append(front.box(0, 2.75, (3.2, 0.18, 1.3), colour(accent)))
    # The staircase in the middle stands out in another colour.
    parts.append(front.box(0, 7.7, (2.6, 9.2, 0.18), colour(accent)))
    for floor in range(3):
        y = 4.55 + floor * 3
        parts.append(front.box(0, y + 0.3, (1.5, 1.7, 0.04), glass(), 0.18))
        for x in (-5.2, 5.2):
            parts.append(front.box(x + 1.0, y - 0.1, (1.1, 2.3, 0.05), glass()))
            parts += window(front, x - 1.2, y + 0.15, frame, 1.5, 1.6)
            parts.append(front.box(x, y - 1.35, (5.2, 0.18, 1.35), frame))
            parts.append(front.box(x, y - 0.82, (5.2, 0.8, 0.07), colour(rail), 1.28))
            for side in (-2.56, 2.56):
                parts.append(front.box(x + side, y - 0.82, (0.07, 0.8, 1.3), colour(rail)))
            parts.append(front.box(x, y - 0.38, (5.3, 0.08, 0.14), frame, 1.24))
    for x in (-6.6, -3.8, 3.8, 6.6):
        parts += window(front, x, 1.7, frame, 1.5, 1.2)
    parts += _roof_things(h, 4.2, 1.5) + _roof_things(h, -5, -1.5)
    for face in (Face("left", w / 2), Face("right", w / 2)):
        for y in (5.3, 8.3):
            parts += cooler(face, 0, y)
    return parts + _around(w, d, (1.7, 4.7, 7.7, 10.7), frame, (-3.6, 3.6), (-5.5, 0, 5.5))


def _town_house(wall, roof, accent):
    w, d, h = 11, 12, 8.6
    front, frame = Face("front", d / 2), colour(CREAM)
    parts = walls(w, d, h, colour(wall), colour("cdbfa4"), 2.9)
    parts += hip_roof(w, d, h, 2.6, roof, rows=4, flat=4.2, reach=0.3)
    parts.append(box((0, h + 2.75, 0), (w - 2.4, 0.12, d - 2.4), colour("8a8d90"), 0))
    parts += door(front, -3.2, frame, colour(accent), 1.2, 2.3)
    parts += window(front, 1.4, 1.7, frame, 3.4, 1.7)
    for y in (4.4, 7.1):
        for x in (-3.3, 0, 3.3):
            parts += window(front, x, y, frame, 1.25, 1.7, None, colour("f0b440") if y < 5 else None)
            parts.append(front.box(x, y + 1.12, (1.9, 0.14, 0.18), frame))
    for x in (-2.6, 2.6):
        parts.append(front.box(x, h + 1.25, (1.7, 1.9, 1.2), frame, -1.0))
        parts.append(front.box(x, h + 1.3, (1.1, 1.3, 0.03), glass(), 0.2))
        parts.append(front.box(x, h + 2.3, (2.0, 0.2, 1.5), colour(roof), -1.1))
    for side in (-1, 1):
        for k in range(8):
            parts.append(front.box(side * (w / 2 - 0.3), 0.55 + k * 1.08, (0.75 if k % 2 else 0.55, 0.5, 0.07), frame))
    parts += chimney(3.6, h + 1.8, 3.4, 2.0)
    return parts + _around(w, d, (4.4, 7.1), frame, (-3, 3), (-3.2, 0, 3.2))


def _bakery(wall, roof, cloth):
    w, d, h = 13, 11, 4.6
    front, frame = Face("front", d / 2), colour(CREAM)
    parts = walls(w, d, h, colour(wall), colour("d9b98a"), 0.8)
    parts += gable_roof(w, d, h, 3.8, roof, colour(wall), along_street=False)
    parts += chimney(3.6, h + 1.0, 2.5, 2.4)
    parts.append(front.box(-3.0, 1.75, (4.8, 2.0, 0.1), frame))
    parts.append(front.box(-3.0, 1.75, (4.5, 1.7, 0.02), glass(), 0.1))
    for k in (-1.1, 1.1):
        parts.append(front.box(-3.0 + k, 1.75, (0.08, 1.7, 0.05), frame, 0.1))
    parts += awning(front, -3.0, 3.35, 5.4, colour(cloth), frame, 1.4, 0.6)
    parts += door(front, 1.6, frame, colour(cloth), 1.2, 2.3)
    parts += window(front, 4.5, 1.85, frame, 1.5, 1.5, None, colour("e4553a"))
    # A round sign with a loaf of bread.
    parts.append(lathe(front.at(0, 6.1, 0.0), rounded(1.05, 0.16, 0.04, 2), colour("2f7f79"), 24, tilt=-90))
    parts.append(lathe(front.at(0, 6.1, 0.1), rounded(0.9, 0.1, 0.03, 2), frame, 24, tilt=-90))
    parts.append(blob(front.at(0, 6.08, 0.22), (0.66, 0.34, 0.16), colour("cf8a3c"), 2, 0.02, 3))
    for k in (-0.3, 0, 0.3):
        parts.append(box(front.at(k, 6.16, 0.38), (0.08, 0.36, 0.05), colour("f3cf8a"), 0, roll=-24))
    return parts + _around(w, d, (1.95,), frame)


def _roof_things(y, x, z):
    """A water tank, a ventilator and an aerial."""
    return [box((x, y + 0.55, z), (1.7, 1.0, 1.3), colour("ddd6c6"), 0),
            box((x, y + 1.1, z), (1.9, 0.12, 1.5), colour("8f9896"), 0),
            lathe((x + 2.2, y, z + 0.8), rounded(0.32, 1.1, 0.05, 1), colour("8f9896"), 10),
            box((x - 1.6, y + 1.3, z - 0.6), (0.06, 2.6, 0.06), colour("6c7371"), 0),
            box((x - 1.6, y + 2.4, z - 0.6), (1.0, 0.05, 0.05), colour("6c7371"), 0),
            box((x - 1.6, y + 2.05, z - 0.6), (0.7, 0.05, 0.05), colour("6c7371"), 0)]
