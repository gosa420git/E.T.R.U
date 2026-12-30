"""The women's toilet on the raft. The same room as the post office toilet, so ToiletRoomBuilder fits it,
but it is a wooden cabin on the water: planks on the floor, pink tiles, a round mirror with bulbs and flowers.
The toilet stands at the origin and faces -z, towards the door.
"""
import math

import bpy

from . import light, room
from .kit import ball, box, group, join, lathe, reset, rounded, tube
from .materials import chrome, material, paint, planks, plastic, porcelain, tiles
from .props import pedal_bin, toilet_for_light
from .toilet_room import (BACK, DOOR_HEIGHT, DOOR_WIDTH, FRONT, LAMP, LEFT, RIGHT, TOP, WINDOW, _brush, _dryer,
                          _paper, _sink)


def build(models_folder):
    reset()
    shell = group("Shell")
    props = group("Props")
    for part in _walls():
        part.parent = shell
    for part in _furniture():
        part.parent = props

    helpers = toilet_for_light(models_folder, 0, 0)
    helpers.append(light.lamp((LAMP[0], LAMP[1] - 0.22, LAMP[2]), 45, colour=(1.0, 0.92, 0.86)))
    helpers.append(light.lamp((LEFT + 0.35, 1.85, -1.05), 16, colour=(0.95, 0.97, 1.0)))
    light.bake([o for o in bpy.data.objects if o.type == "MESH" and o not in helpers])
    for helper in helpers:
        bpy.data.objects.remove(helper)


def _pink_tiles():
    return tiles("PinkTiles", ["f2b3c2", "f7cdd6"], 6, "fff4f6", seed=11)


def _deck_floor():
    return planks("DeckBoards", ["9c6a3f", "a8764a", "8f5f37", "b07e52"], boards=6, seed=12)


def _walls():
    width, depth = RIGHT - LEFT, BACK - FRONT
    yield room.floor(LEFT, RIGHT, FRONT, BACK, _deck_floor())
    yield room.ceiling(LEFT, RIGHT, FRONT, BACK, TOP)

    door = ((width - DOOR_WIDTH) / 2, (width + DOOR_WIDTH) / 2, -1, DOOR_HEIGHT)
    window = (WINDOW[0] - FRONT, WINDOW[1] - FRONT, WINDOW[2], WINDOW[3])
    yield room.wall("Wall Back", (LEFT, 0, BACK), (1, 0, 0), width, TOP, _pink_tiles())
    yield room.wall("Wall Right", (RIGHT, 0, BACK), (0, 0, -1), depth, TOP, _pink_tiles())
    yield room.wall("Wall Left", (LEFT, 0, FRONT), (0, 0, 1), depth, TOP, _pink_tiles(), [window])
    yield room.wall("Wall Front", (RIGHT, 0, FRONT), (-1, 0, 0), width, TOP, _pink_tiles(), [door])
    yield room.door_frame(FRONT - 0.045, DOOR_WIDTH, DOOR_HEIGHT)
    yield room.left_window(LEFT, WINDOW)


def _furniture():
    yield _ship_lamp()
    yield _sink()
    yield _bulb_mirror()
    yield _dryer()
    yield _paper()
    yield _brush()
    yield pedal_bin(1.1, -0.95)
    yield _flower_shelf()
    yield _life_ring()
    yield _hooks()
    yield _rug()


def _ship_lamp():
    """A ship's lamp in a brass cage."""
    x, y, z = LAMP
    brass = material("RaftBrass", "d4a24c", 0.3, 0.7)
    glow = material("RaftLampGlow", "fff1d6", 0.3, glow="ffe2b0", glow_strength=3.0)
    parts = [lathe((x, y - 0.05, z), rounded(0.07, 0.05, 0.015), brass),
             ball((x, y - 0.2, z), (0.085, 0.11, 0.085), glow, 20),
             lathe((x, y - 0.33, z), rounded(0.06, 0.03, 0.01), brass),
             tube([(x, y - 0.05, z), (x, TOP, z)], 0.012, brass, 8)]
    for k in range(4):
        a = math.tau * k / 4
        dx, dz = math.cos(a) * 0.09, math.sin(a) * 0.09
        parts.append(tube([(x + dx * 0.7, y - 0.07, z + dz * 0.7), (x + dx, y - 0.2, z + dz),
                           (x + dx * 0.7, y - 0.32, z + dz * 0.7)], 0.006, brass, 6, 3))
    return join("Ceiling Lamp", parts)


def _bulb_mirror():
    """A round mirror with bulbs around it, over the sink on the right wall."""
    x, y, z = RIGHT, 1.62, -1.55
    glass = material("MirrorGlass", "eef6f6", 0.04, 0.9)
    frame = material("MirrorFrameWhite", "fbf7ef", 0.35)
    bulb = material("MirrorBulb", "fff6e2", 0.3, glow="fff0cc", glow_strength=2.0)
    parts = [lathe((x - 0.015, y, z), [(0, 0), (0.33, 0), (0.33, 0.03), (0, 0.03)], frame, 40, roll=90),
             lathe((x - 0.03, y, z), [(0, 0), (0.28, 0), (0.28, 0.006), (0, 0.006)], glass, 40, roll=90)]
    for k in range(10):
        a = math.tau * k / 10
        parts.append(ball((x - 0.05, y + math.sin(a) * 0.305, z + math.cos(a) * 0.305), (0.022, 0.022, 0.022),
                          bulb, 10))
    return join("Mirror", parts)


def _flower_shelf():
    """A shelf on the back wall with flowers, perfume and a basket of small towels."""
    y, z = 1.42, BACK - 0.09
    white = material("ShelfWhite", "fbf7ef", 0.4)
    vase = material("VaseBlue", "5aa7d8", 0.2)
    stem = material("StemGreen", "4f9a4b", 0.6)
    parts = [box((0, y, z), (0.82, 0.03, 0.18), white, 0.012),
             *(box((side * 0.31, y - 0.06, z + 0.04), (0.03, 0.1, 0.1), white, 0.01) for side in (-1, 1))]
    # A vase with three flowers.
    vx = -0.24
    parts.append(lathe((vx, y + 0.015, z), [(0, 0), (0.04, 0), (0.055, 0.06), (0.03, 0.14), (0.034, 0.16),
                                            (0.028, 0.16), (0, 0.15)], vase, 20))
    for k, (dx, colour) in enumerate(((-0.04, "ee6f8f"), (0.0, "f5d143"), (0.045, "e8545b"))):
        top = (vx + dx, y + 0.3 + 0.03 * (k % 2), z)
        parts.append(tube([(vx, y + 0.15, z), top], 0.004, stem, 6))
        parts.append(ball(top, (0.032, 0.022, 0.032), plastic(f"Flower{k}", colour), 12))
        parts.append(ball((top[0], top[1] + 0.008, top[2]), (0.012, 0.01, 0.012), plastic("FlowerMiddle", "fff2a8"), 8))
    # Perfume.
    parts.append(box((0.02, y + 0.075, z), (0.06, 0.12, 0.04), material("PerfumeGlass", "e9a7c4", 0.1), 0.01))
    parts.append(lathe((0.02, y + 0.135, z), rounded(0.014, 0.03, 0.005), chrome()))
    # Rolled towels in a basket.
    basket = material("Wicker", "c99a5b", 0.8)
    parts.append(box((0.22, y + 0.06, z), (0.24, 0.09, 0.14), basket, 0.02))
    for k in range(3):
        parts.append(lathe((0.15 + k * 0.07, y + 0.12, z), rounded(0.03, 0.12, 0.012),
                           paint(f"Towel{k}", ("f6c1cf", "ffffff", "bfe3ea")[k]), 14, tilt=90))
    return join("Shelf", parts)


def _life_ring():
    """A red and white life ring on the left wall, because this is a raft."""
    x, y, z = LEFT, 1.75, 0.0
    red, white = paint("RingRed", "d8412f"), paint("RingWhite", "fbf7ef")
    # A whole white ring, and the red bands a little thicker on top of it, so the circle has no gaps.
    circle = [(x + 0.07, y + math.sin(a) * 0.22, z + math.cos(a) * 0.22)
              for a in (math.tau * k / 48 for k in range(48))]
    parts = [tube(circle, 0.055, white, 10, 0, closed=True)]
    for k in range(0, 16, 4):
        arc = [math.tau * (k + 2 * j / 6) / 16 for j in range(7)]
        points = [(x + 0.07, y + math.sin(a) * 0.22, z + math.cos(a) * 0.22) for a in arc]
        parts.append(tube(points, 0.058, red, 10, 0))
    rope = paint("Rope", "d9c49a")
    parts.append(tube([(x + 0.02, y + 0.3, z), (x + 0.05, y + 0.27, z)], 0.012, rope, 6, 0))
    return join("Life Ring", parts)


def _hooks():
    """Two hooks on the front wall, one with a handbag somebody forgot."""
    x0, y, z = 0.95, 1.6, FRONT
    brass = material("RaftBrass", "d4a24c", 0.3, 0.7)
    bag = material("BagPink", "e0507e", 0.45)
    parts = []
    for x in (x0, x0 + 0.25):
        parts.append(tube([(x, y, z + 0.005), (x, y, z + 0.06), (x, y + 0.04, z + 0.07)], 0.008, brass, 8, 4))
    parts.append(box((x0, y - 0.28, z + 0.08), (0.24, 0.17, 0.08), bag, 0.025))
    parts.append(tube([(x0 - 0.09, y - 0.2, z + 0.08), (x0, y + 0.01, z + 0.07), (x0 + 0.09, y - 0.2, z + 0.08)],
                      0.006, bag, 6, 4))
    return join("Hooks", parts)


def _rug():
    """A round rug in front of the sink. It counts as floor."""
    return join("Rug", [lathe((0.85, 0, -1.6), [(0, 0.004), (0.36, 0.004), (0.37, 0.0), (0.36, 0.008), (0, 0.008)],
                              paint("RugPink", "f4a6b8"), 32)])
