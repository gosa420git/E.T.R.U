"""The toilet of the theatre, next to the hall. The same room as the post office toilet, so ToiletRoomBuilder fits it,
but dressed for a night at the theatre: marble tiles, wine red below, a gold mirror, sconces and an old poster.
Its right wall is the wall of the hall, which is why every sound in here is heard out there.
The toilet stands at the origin and faces -z, towards the door.
"""
import math

import bpy

from . import light, room
from .kit import ball, box, group, join, lathe, reset, rounded, tube
from .materials import material, paint, plastic, tiles
from .props import lamp_glow, pedal_bin, toilet_for_light
from .toilet_room import (BACK, DOOR_HEIGHT, DOOR_WIDTH, FRONT, LAMP, LEFT, RIGHT, TOP, WINDOW, _brush, _dryer,
                          _paper, _sink)


def gold():
    return material("TheatreGold", "d9a83e", 0.28, 0.75)


def velvet():
    return material("TheatreVelvet", "8e1b2a", 0.85)


def build(models_folder):
    reset()
    shell = group("Shell")
    props = group("Props")
    for part in _walls():
        part.parent = shell
    for part in _furniture():
        part.parent = props

    helpers = toilet_for_light(models_folder, 0, 0)
    helpers.append(light.lamp((LAMP[0], LAMP[1] - 0.22, LAMP[2]), 40, colour=(1.0, 0.88, 0.7)))
    helpers += [light.lamp((RIGHT - 0.18, 1.95, z), 9, colour=(1.0, 0.82, 0.6)) for z in (-2.05, -1.05)]
    helpers.append(light.lamp((LEFT + 0.35, 1.85, -1.05), 8, colour=(0.85, 0.9, 1.0)))
    light.bake([o for o in bpy.data.objects if o.type == "MESH" and o not in helpers])
    for helper in helpers:
        bpy.data.objects.remove(helper)


def _wine_tiles():
    return tiles("TheatreWineTiles", ["7d1f2b", "6c1824"], 6, "d8c9a6", seed=21)


def _marble_floor():
    return tiles("TheatreMarbleFloor", ["efe6d3", "2b2626"], 3, "bfb29a", roughness=0.15, seed=22)


def _walls():
    width, depth = RIGHT - LEFT, BACK - FRONT
    yield room.floor(LEFT, RIGHT, FRONT, BACK, _marble_floor())
    yield room.ceiling(LEFT, RIGHT, FRONT, BACK, TOP)

    door = ((width - DOOR_WIDTH) / 2, (width + DOOR_WIDTH) / 2, -1, DOOR_HEIGHT)
    window = (WINDOW[0] - FRONT, WINDOW[1] - FRONT, WINDOW[2], WINDOW[3])
    yield room.wall("Wall Back", (LEFT, 0, BACK), (1, 0, 0), width, TOP, _wine_tiles())
    yield room.wall("Wall Right", (RIGHT, 0, BACK), (0, 0, -1), depth, TOP, _wine_tiles())
    yield room.wall("Wall Left", (LEFT, 0, FRONT), (0, 0, 1), depth, TOP, _wine_tiles(), [window])
    yield room.wall("Wall Front", (RIGHT, 0, FRONT), (-1, 0, 0), width, TOP, _wine_tiles(), [door])
    yield room.door_frame(FRONT - 0.045, DOOR_WIDTH, DOOR_HEIGHT)
    yield room.left_window(LEFT, WINDOW)


def _furniture():
    yield _chandelier()
    yield _sink()
    yield _gold_mirror()
    yield _dryer()
    yield _paper()
    yield _brush()
    yield pedal_bin(1.1, -0.95)
    for z in (-2.05, -1.05):
        yield _sconce(z)
    yield _poster()
    yield _flowers()
    yield _quiet_plate()


def _chandelier():
    """A small chandelier of gold arms and glowing candles."""
    x, y, z = LAMP
    parts = [tube([(x, TOP, z), (x, y - 0.1, z)], 0.01, gold(), 8),
             ball((x, y - 0.14, z), (0.06, 0.06, 0.06), gold(), 14)]
    for k in range(5):
        a = math.tau * k / 5
        tip = (x + math.cos(a) * 0.2, y - 0.12, z + math.sin(a) * 0.2)
        parts.append(tube([(x, y - 0.16, z), (x + math.cos(a) * 0.12, y - 0.22, z + math.sin(a) * 0.12), tip],
                          0.008, gold(), 6, 4))
        parts.append(lathe(tip, rounded(0.018, 0.06, 0.006), material("CandleWhite", "fbf4e2", 0.5), 10))
        parts.append(ball((tip[0], tip[1] + 0.085, tip[2]), (0.014, 0.024, 0.014), lamp_glow(), 8))
    return join("Ceiling Lamp", parts)


def _gold_mirror():
    """An oval mirror in a heavy gold frame, over the sink on the right wall."""
    x, y, z = RIGHT, 1.6, -1.55
    glass = material("MirrorGlass", "eef6f6", 0.04, 0.9)
    return join("Mirror", [
        lathe((x - 0.02, y, z), [(0, 0), (0.3, 0), (0.3, 0.04), (0, 0.04)], gold(), 36, scale=(1, 0.75), roll=90),
        lathe((x - 0.045, y, z), [(0, 0), (0.25, 0), (0.25, 0.006), (0, 0.006)], glass, 36, scale=(1, 0.75), roll=90),
        ball((x - 0.04, y + 0.27, z), (0.03, 0.05, 0.08), gold(), 12),
    ])


def _sconce(z):
    """A wall lamp with a little shade, on the wall to the hall."""
    x, y = RIGHT, 1.95
    shade = material("SconceShade", "f4dcb0", 0.6, glow="ffcf8a", glow_strength=1.2)
    return join("Sconce", [
        box((x - 0.02, y - 0.05, z), (0.04, 0.16, 0.08), gold(), 0.01),
        tube([(x - 0.03, y - 0.05, z), (x - 0.12, y - 0.05, z), (x - 0.14, y + 0.0, z)], 0.008, gold(), 6, 4),
        lathe((x - 0.14, y + 0.0, z), [(0.07, 0), (0.05, 0.11), (0, 0.11)], shade, 16),
    ])


def _poster():
    """An old poster of the play in a gold frame, on the back wall left of the tank."""
    x, y, z = -0.9, 1.65, BACK
    paper = paint("PosterPaper", "f0dfb4")
    red, dark = paint("PosterRed", "b3242f"), paint("PosterInk", "2a1f1a")
    parts = [box((x, y, z - 0.02), (0.56, 0.78, 0.03), gold(), 0.012),
             box((x, y, z - 0.037), (0.48, 0.7, 0.005), paper, 0),
             box((x, y + 0.24, z - 0.042), (0.4, 0.09, 0.004), red, 0),
             box((x, y - 0.27, z - 0.042), (0.36, 0.04, 0.004), dark, 0)]
    # Comedy and tragedy: a happy face and a sad face.
    for dx, colour in ((-0.09, "e8b54a"), (0.09, "3e5a8c")):
        parts.append(ball((x + dx, y - 0.02, z - 0.045), (0.08, 0.1, 0.012), paint(f"Mask{colour}", colour), 16))
    return join("Poster", parts)


def _flowers():
    """A tall vase with red roses on the floor in the back right corner, a gift that nobody took home."""
    x, z = 1.15, 0.25
    vase = material("VaseWhite", "f3efe6", 0.2)
    stem = material("StemGreen", "4f9a4b", 0.6)
    parts = [lathe((x, 0, z), [(0, 0), (0.1, 0), (0.13, 0.25), (0.07, 0.5), (0.085, 0.55), (0, 0.55)], vase, 20)]
    for k in range(5):
        a = k * 1.3
        top = (x + math.cos(a) * 0.09, 0.92 + 0.05 * (k % 2), z + math.sin(a) * 0.09)
        parts.append(tube([(x, 0.5, z), top], 0.005, stem, 6))
        parts.append(ball(top, (0.035, 0.03, 0.035), paint("RoseRed", "c41f30"), 12))
    return join("Flowers", parts)


def _quiet_plate():
    """A brass plate by the door. The audience is right behind the wall."""
    x, y, z = 0.95, 1.45, FRONT
    return join("Quiet Plate", [box((x, y, z + 0.012), (0.3, 0.12, 0.02), gold(), 0.006),
                                box((x, y, z + 0.024), (0.24, 0.03, 0.004), plastic("PlateInk", "3a2a1a"), 0)])
