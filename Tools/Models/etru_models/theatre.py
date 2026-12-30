"""The theatre from outside, on the west street (6 on the map). Its origin is on the line of the house fronts,
in the middle of the front, and it faces -z like the other buildings; CityBuilder.cs turns it to the street.

A classic front: steps up to four columns, a frieze for the sign, a pediment with the masks of comedy and tragedy,
three tall doors, posters, and the tall stage house behind the roof.
"""
from . import entrance
from .kit import join, lathe, reset
from .town import BOX_FACES, Face, colour, flat_roof, glass, glow, rod, solid, walls, window

CREAM, STONE, COLUMN, WINE, GOLD, WOOD = "f1e3c4", "d8c39b", "f7efdd", "8e1b2a", "d9a83e", "6b3320"
WIDTH, DEPTH, HEIGHT = 22.0, 18.0, 11.0
# The front wall stands back behind the columns.
PORTICO = 2.6
PLATFORM = 0.45
# Where the frieze with the sign is: its middle, and the front of it.
FRIEZE_Y, FRIEZE_FRONT = 7.75, -0.1
COLUMNS = (-5.0, -1.5, 1.5, 5.0)


def build(models_folder):
    reset()
    from .town import finish
    finish([join("Theatre", _theatre())])


def _theatre():
    depth = DEPTH - PORTICO
    middle = (0, PORTICO + depth / 2)
    front = Face("front", depth / 2, middle)
    flanks = [Face(side, WIDTH / 2, middle) for side in ("left", "right")]
    back = Face("back", depth / 2, middle)
    cream, stone, wine = colour(CREAM), colour(STONE), colour(WINE)
    parts = walls(WIDTH, depth, HEIGHT, cream, stone, 3.6, middle)
    parts += flat_roof(WIDTH, depth, HEIGHT, wine, middle)
    parts += _stage_house()
    parts += _portico()
    parts += _doors(front)
    for x in (-8.3, 8.3):
        parts += window(front, x, 2.2, colour(COLUMN), 1.5, 2.2, plain=True)
        parts += window(front, x, 6.9, colour(COLUMN), 1.5, 2.4)
    for x in (-6.6, 6.6):
        parts += _poster(front, x)
    for x in (-10.4, 10.4):
        parts.append(front.box(x, 6.0, (0.9, 5.0, 0.05), wine))
        parts.append(front.box(x, 8.4, (1.1, 0.12, 0.1), colour(GOLD)))
    for flank in flanks:
        for x in (-5.0, 0.0, 5.0):
            parts += window(flank, x, 6.9, colour(COLUMN), 1.4, 2.4, plain=True)
    for x in (-6.0, 0.0, 6.0):
        parts += window(back, x, 6.9, colour(COLUMN), 1.4, 2.2, plain=True)
    return parts


def _stage_house():
    """The tall box over the stage at the back, where the scenery hangs."""
    cream, wine = colour(CREAM), colour(WINE)
    from .kit import box
    return [box((0, HEIGHT + 2.2, DEPTH - 3.2), (14.0, 4.4, 6.0), cream, 0),
            box((0, HEIGHT + 4.5, DEPTH - 3.2), (14.6, 0.3, 6.6), wine, 0)]


def _portico():
    from .kit import box
    stone, column, gold, wine = colour(STONE), colour(COLUMN), colour(GOLD), colour(WINE)
    parts = []
    # Three steps up to the columns.
    for k in range(3):
        front = 0.2 + k * 0.4
        height = PLATFORM * (k + 1) / 3
        parts.append(box((0, height / 2, (front + PORTICO) / 2), (13.4 - k * 0.3, height, PORTICO - front), stone, 0))
    top = 7.25
    # Four columns, each beside a door and none in front of one (doors at x -3, 0, 3, each 2.2 wide).
    for x in COLUMNS:
        z = 1.35
        parts.append(box((x, PLATFORM + 0.15, z), (1.0, 0.3, 1.0), column, 0))
        parts.append(rod((x, PLATFORM + 0.3, z), 0.36, top - PLATFORM - 0.6, column, 14))
        parts.append(box((x, top - 0.15, z), (1.05, 0.3, 1.05), column, 0))
    # The frieze, with room for the sign on its front.
    parts.append(box((0, FRIEZE_Y, (FRIEZE_FRONT + PORTICO) / 2), (13.6, 1.0, PORTICO - FRIEZE_FRONT), column, 0))
    parts.append(box((0, FRIEZE_Y, FRIEZE_FRONT - 0.03), (8.6, 0.85, 0.06), colour("2b2b2b"), 0))
    # The pediment: a triangle over the frieze.
    y0, y1, z0, z1 = FRIEZE_Y + 0.5, FRIEZE_Y + 2.7, FRIEZE_FRONT, PORTICO
    parts.append(solid([(-6.9, y0, z0), (6.9, y0, z0), (6.9, y0, z1), (-6.9, y0, z1),
                        (0, y1, z0), (0, y1, z0), (0, y1, z1), (0, y1, z1)], BOX_FACES, column))
    parts.append(solid([(-6.0, y0 + 0.2, z0 - 0.02), (6.0, y0 + 0.2, z0 - 0.02), (6.0, y0 + 0.2, z0 + 0.1),
                        (-6.0, y0 + 0.2, z0 + 0.1), (0, y1 - 0.45, z0 - 0.02), (0, y1 - 0.45, z0 - 0.02),
                        (0, y1 - 0.45, z0 + 0.1), (0, y1 - 0.45, z0 + 0.1)], BOX_FACES, wine))
    # Comedy and tragedy.
    for x, tone in ((-0.75, "f0b440"), (0.75, "3e5a8c")):
        parts.append(lathe((x, y0 + 0.85, z0 - 0.1), [(0, 0), (0.48, 0), (0.48, 0.08), (0, 0.08)],
                           colour(tone), 20, scale=(1, 1.2), tilt=90))
    # Two lamps on the steps.
    for x in (-6.4, 6.4):
        parts.append(rod((x, PLATFORM, 0.9), 0.08, 2.6, colour("2b2b2b"), 8))
        parts.append(lathe((x, PLATFORM + 2.6, 0.9), [(0, 0), (0.22, 0.05), (0.24, 0.3), (0.16, 0.45), (0, 0.48)],
                           glow(), 12))
    parts.append(box((0, PLATFORM - 0.01, 2.0), (12.5, 0.02, 1.2), wine, 0))
    return parts


def _doors(front):
    """Three tall doors with glowing windows over them. Only the middle one leads in."""
    wood, gold = colour(WOOD), colour(GOLD)
    parts = []
    # The same doors as the street door inside the foyer (entrance.py, "theatre").
    for x in (-3.0, 0.0, 3.0):
        parts += entrance.town(front, x, "theatre", colour, glass, glow, PLATFORM)
        parts.append(front.box(x, PLATFORM + 3.2, (1.9, 0.5, 0.04), glow(), 0.08))
    return parts


def _poster(front, x):
    """A poster of tonight's play behind glass, in a gold frame."""
    return [front.box(x, 2.3, (1.3, 1.9, 0.08), colour(GOLD)),
            front.box(x, 2.3, (1.1, 1.7, 0.02), colour("b3242f"), 0.08),
            front.box(x, 2.85, (0.9, 0.25, 0.02), colour("f0dfb4"), 0.1),
            front.box(x, 2.1, (0.5, 0.6, 0.02), colour("f0dfb4"), 0.1),
            front.box(x, 1.65, (0.8, 0.12, 0.02), colour("f0dfb4"), 0.1)]
