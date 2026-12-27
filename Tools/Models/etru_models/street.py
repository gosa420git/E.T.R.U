"""Trees, lamps and other things along the streets. Their front looks at the road, towards -z."""
from .kit import ball, box, join, lathe, reset, rounded, tube
from .town import awning, blob, colour, Face, finish, glass, glow, hip_roof, rod

DARK, TEAL, ORANGE = "3b4a4d", "2f7f79", "e2703a"


def build(models_folder):
    reset()
    finish([
        join("Tree Round", _round_tree()),
        join("Tree Tall", _tall_tree()),
        join("Bush", _bush()),
        join("Street Lamp", _lamp()),
        join("Bench", _bench()),
        join("Bin", _bin()),
        join("Hydrant", _hydrant()),
        join("Kiosk", _kiosk()),
        join("Toilet Cabin", _toilet_cabin()),
    ], name="Street")
    finish([join("Cloud", _cloud())], name="Sky", ground=False)


def _trunk(height, radius):
    return [lathe((0, 0, 0), [(radius * 1.7, 0), (radius * 1.1, 0.25), (radius, height * 0.6), (radius * 0.8, height)],
                  colour("8a5a3a"), 8)]


def _round_tree():
    light_leaf, leaf, dark_leaf = colour("8cc063"), colour("6dab55"), colour("4f9250")
    return _trunk(2.6, 0.2) + [
        blob((0, 3.7, 0), (1.75, 1.5, 1.7), leaf, 2, 0.1, 1),
        blob((1.0, 3.1, 0.4), (1.1, 0.95, 1.1), dark_leaf, 2, 0.1, 2),
        blob((-1.0, 3.2, -0.3), (1.15, 1.0, 1.1), dark_leaf, 2, 0.1, 3),
        blob((0.2, 4.8, -0.2), (1.15, 0.95, 1.1), light_leaf, 2, 0.1, 4),
    ]


def _tall_tree():
    parts = _trunk(1.6, 0.17)
    for k, (y, r, tone) in enumerate(((2.1, 1.35, "3f8456"), (3.4, 1.15, "4b9460"), (4.7, 0.9, "5ba569"), (5.9, 0.6, "70b574"))):
        parts.append(blob((0, y, 0), (r, 0.95, r), colour(tone), 2, 0.07, 10 + k))
    return parts


def _bush():
    return [blob((0, 0.42, 0), (0.8, 0.6, 0.65), colour("6dab55"), 2, 0.1, 20),
            blob((0.65, 0.32, 0.1), (0.5, 0.42, 0.48), colour("4f9250"), 1, 0.1, 21),
            blob((-0.6, 0.3, -0.05), (0.5, 0.4, 0.45), colour("8cc063"), 1, 0.1, 22)]


def _lamp():
    dark = colour(TEAL)
    return [lathe((0, 0, 0), [(0.24, 0), (0.24, 0.12), (0.13, 0.4), (0.075, 0.6), (0.06, 4.6), (0, 4.6)], dark, 10),
            tube([(0, 4.5, 0), (0, 5.3, 0), (0, 5.3, -1.3)], 0.05, dark, 6, 4),
            lathe((0, 4.85, -1.3), [(0.42, 0), (0.36, 0.16), (0.12, 0.34), (0.08, 0.5), (0, 0.5)], colour(ORANGE), 14),
            ball((0, 4.86, -1.3), (0.2, 0.2, 0.2), glow(), 10)]


def _bench():
    wood, metal = colour("c07a43"), colour(DARK)
    parts = [box((0, 0.46, z), (1.8, 0.06, 0.13), wood, 0) for z in (-0.17, 0, 0.17)]
    parts += [box((0, y, 0.3), (1.8, 0.13, 0.05), wood, 0) for y in (0.68, 0.88)]
    for x in (-0.7, 0.7):
        parts += [box((x, 0.22, -0.15), (0.07, 0.44, 0.07), metal, 0), box((x, 0.48, 0.27), (0.07, 0.95, 0.07), metal, 0)]
    return parts


def _bin():
    return [lathe((0, 0.12, 0), [(0, 0), (0.24, 0), (0.29, 0.7), (0.29, 0.75), (0.24, 0.75), (0.22, 0.4), (0, 0.4)],
                  colour(ORANGE), 14),
            lathe((0, 0.62, 0), [(0.29, 0), (0.31, 0), (0.31, 0.08), (0.29, 0.08)], colour("f7efdd"), 14),
            rod((0, 0, 0), 0.07, 0.2, colour(DARK), 8)]


def _hydrant():
    red = colour("d8412f")
    return [lathe((0, 0, 0), [(0.2, 0), (0.2, 0.08), (0.13, 0.1), (0.13, 0.55), (0.18, 0.57), (0.18, 0.62), (0.12, 0.74),
                              (0.05, 0.8), (0.05, 0.86), (0, 0.86)], red, 12),
            *(lathe((side * 0.1, 0.4, 0), rounded(0.07, 0.14, 0.02, 1), colour("f0b440"), 10, roll=side * 90) for side in (-1, 1))]


def _kiosk():
    front = Face("front", 1.1)
    teal, cream, orange = colour(TEAL), colour("f7efdd"), colour(ORANGE)
    parts = [box((0, 0.6, 0), (3.0, 1.2, 2.2), teal, 0.03, 1), box((0, 1.85, 0), (2.9, 1.4, 2.1), cream, 0),
             front.box(0, 1.8, (2.4, 1.0, 0.02), glass(), -0.03),
             front.box(0, 1.24, (2.8, 0.08, 0.4), colour("c07a43"))]
    for k in range(5):
        parts.append(front.box(-0.96 + k * 0.48, 1.44, (0.36, 0.3, 0.03),
                               colour(("d8412f", "f0b440", "2c5d96", "f7efdd", "6dab55")[k]), 0.12))
    parts += awning(front, 0, 2.65, 3.2, orange, cream, 1.0, 0.35)
    return parts + hip_roof(3.0, 2.2, 2.6, 0.5, ORANGE, rows=2, flat=0.5, reach=0.2)


def _toilet_cabin():
    front = Face("front", 0.6)
    blue, light_blue, white = colour("2f72a8"), colour("5aa0cc"), colour("f7efdd")
    parts = [box((0, 1.15, 0), (1.2, 2.3, 1.2), blue, 0.03, 1),
             front.box(0, 1.1, (0.9, 1.95, 0.05), light_blue),
             front.box(0.33, 1.1, (0.06, 0.18, 0.05), white, 0.05),
             front.box(0, 1.65, (0.4, 0.4, 0.02), white, 0.05),
             box((0, 2.36, 0), (1.32, 0.12, 1.32), white, 0),
             box((0, 2.5, 0), (1.0, 0.18, 1.0), white, 0.05, 1),
             rod((0.4, 2.4, 0.4), 0.06, 0.6, colour(DARK), 8)]
    # A drop on the sign.
    parts.append(lathe(front.at(0, 1.55, 0.07), [(0, 0), (0.09, 0.02), (0.1, 0.09), (0.05, 0.19), (0, 0.27)], colour("f0b440"), 10,
                       (1, 0.3)))
    return parts


def _cloud():
    white = colour("ffffff")
    return [blob((0, 0, 0), (9, 5, 6), white, 2, 0.06, 30), blob((8, -1, 1), (6.5, 3.6, 5), white, 2, 0.06, 31),
            blob((-8, -1.2, -1), (7, 3.4, 5), white, 2, 0.06, 32), blob((3, 3, 0), (5.5, 4, 4.5), white, 2, 0.06, 33),
            blob((14, -2, 0), (4.5, 2.3, 3.5), white, 2, 0.06, 34)]
