"""Walls, windows, door frames and floors that all rooms share."""
from .kit import box, join, panel
from .materials import material, paint

SPLIT = 1.4  # Height of the trim between the lower and the upper half of a wall.
FRAME = 0.1  # How far the frame of a door reaches past its opening.


def trim():
    return material("TrimTeal", "1f6f72", 0.18)


def plaster():
    return paint("CreamPlaster", "f3e4c8")


def white():
    return material("WhitePaint", "f5f0e4", 0.4)


def wall(name, corner, right, length, top, lower, holes=(), split=SPLIT, cell=0.08, upper=None, edge=None):
    """A wall seen from inside the room, with a lower half, a trim and plaster above.

    corner is its lower left corner, right its direction and holes are (from, to, low, high) along it.
    upper and edge replace the plaster and the teal trim.
    """
    across = tuple(length * r for r in right)
    inward = (-right[2], 0, right[0])
    below = [(a, b, low, min(high, split)) for a, b, low, high in holes if low < split]
    above = [(a, b, low - split, high - split) for a, b, low, high in holes if high > split]
    parts = [
        panel(corner, across, (0, split, 0), lower, cell=cell, holes=below),
        panel((corner[0], split, corner[2]), across, (0, top - split, 0), upper or plaster(), cell=cell * 1.25,
              holes=above),
    ]
    for height, thick, tall in ((0.05, 0.03, 0.1), (split, 0.036, 0.055)):
        # Windows cut the upper trim. Doors cut both and their frame has to stay free.
        cuts = sorted((a, b) if low > 0 else (a - FRAME, b + FRAME) for a, b, low, high in holes if low < height < high)
        for start, end in _runs(length, cuts):
            # In short pieces, so that the baked light can change along them.
            pieces = max(1, round((end - start) / 0.25))
            for k in range(pieces):
                at = start + (end - start) * (k + 0.5) / pieces
                centre = [corner[i] + right[i] * at - inward[i] * thick / 2 for i in range(3)]
                size = [abs(right[i]) * (end - start) / pieces + abs(inward[i]) * thick for i in range(3)]
                parts.append(box((centre[0], height, centre[2]), (size[0], tall, size[2]), edge or trim(), 0.01, 2))
    return join(name, parts)


def _runs(length, cuts):
    start = 0
    for left, right in cuts:
        yield start, left
        start = right
    yield start, length


def floor(left, right, front, back, surface, cell=0.05):
    return join("Floor", [
        panel((left, 0, front), (right - left, 0, 0), (0, 0, back - front), surface, cell=cell)])


def ceiling(left, right, front, back, top, cell=0.15):
    return join("Ceiling", [
        panel((left, top, back), (right - left, 0, 0), (0, 0, front - back), white(), cell=cell)])


def door_frame(face, width, height, name="Door Frame"):
    """Around a door in a wall along the x axis. face is the z of the middle of the frame."""
    half = width / 2
    return join(name, [
        *(box((side * (half + 0.045), height / 2, face), (0.11, height, 0.15), white(), 0.015) for side in (-1, 1)),
        box((0, height + 0.05, face), (width + 0.2, 0.1, 0.15), white(), 0.015),
    ])


def left_window(wall_x, opening, name="Window"):
    """A bright window in a wall on the left side. opening is (z from, z to, y from, y to)."""
    return side_window(wall_x, opening, 1, name)


def right_window(wall_x, opening, name="Window Right"):
    """A bright window in a wall on the right side. opening is (z from, z to, y from, y to)."""
    return side_window(wall_x, opening, -1, name)


def side_window(wall_x, opening, inward, name):
    """inward is +1 when the room lies on the +x side of the wall, and -1 when it lies on the -x side."""
    z0, z1, y0, y1 = opening
    middle, high = (z0 + z1) / 2, (y0 + y1) / 2
    width, height = z1 - z0, y1 - y0
    frame, glass = white(), bright_glass()
    x = wall_x - inward * 0.05
    return join(name, [
        box((x - inward * 0.045, high, middle), (0.01, height, width), glass, 0),
        *(box((x + inward * 0.01, high, z), (0.13, height + 0.12, 0.07), frame, 0.015) for z in (z0, z1)),
        *(box((x + inward * 0.01, y, middle), (0.13, 0.07, width + 0.12), frame, 0.015) for y in (y0, y1)),
        box((x - inward * 0.02, high, middle), (0.05, height, 0.035), frame, 0.01),
        box((x - inward * 0.02, high + height * 0.115, middle), (0.05, 0.035, width), frame, 0.01),
        box((x + inward * 0.075, y0 - 0.045, middle), (0.18, 0.035, width + 0.22), frame, 0.014),
    ])


def bright_glass():
    return material("BrightGlass", "fff4d8", 0.4, glow="ffe9b8", glow_strength=1.6)
