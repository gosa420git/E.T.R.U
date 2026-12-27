"""The toilet of the post office. The toilet stands at the origin and faces -z, towards the door."""
import math

import bpy

from . import light, room
from .kit import ball, box, group, join, lathe, reset, rounded, tube
from .materials import chrome, material, paint, plastic, porcelain, tiles, wood
from .props import globe_lamp, pedal_bin, radiator

# Inner faces of the walls. ToiletRoomBuilder has the matching colliders.
LEFT, RIGHT, FRONT, BACK, TOP = -1.45, 1.45, -2.4, 0.5, 2.6
DOOR_WIDTH, DOOR_HEIGHT = 0.95, 2.1
# z from, z to, y from, y to. The sun shines in through it.
WINDOW = (-1.45, -0.65, 1.5, 2.2)
LAMP = (0.0, 2.42, -0.95)

SEEN_BY_LIGHT_ONLY = "wc_solja_v1.glb"


def build(models_folder):
    reset()
    shell = group("Shell")
    props = group("Props")
    for part in _walls():
        part.parent = shell
    for part in _furniture():
        part.parent = props

    helpers = _toilet(models_folder)
    helpers.append(light.lamp((LAMP[0], LAMP[1] - 0.22, LAMP[2]), 45, colour=(1.0, 0.94, 0.86)))
    helpers.append(light.lamp((LEFT + 0.35, 1.85, -1.05), 14, colour=(1.0, 0.93, 0.8)))
    light.bake([o for o in bpy.data.objects if o.type == "MESH" and o not in helpers])
    for helper in helpers:
        bpy.data.objects.remove(helper)


def _toilet(models_folder):
    """The toilet is its own model. It is here only for its shadow."""
    before = set(bpy.data.objects)
    bpy.ops.import_scene.gltf(filepath=str(models_folder / SEEN_BY_LIGHT_ONLY))
    parts = [o for o in bpy.data.objects if o not in before]
    turn = group("Toilet turn")
    turn.rotation_euler = (0, 0, math.pi / 2)
    turn.location = (0, 0, 0.499)
    for part in parts:
        if part.parent is None:
            part.parent = turn
    bpy.context.view_layer.update()
    return [*parts, turn]


def _wall_tiles():
    return tiles("WallTiles", ["62aa9f"], 5, "d9e4dc", seed=2)


def _floor_tiles():
    return tiles("FloorTiles", ["f0ece0", "93adb8"], 4, "b9b6ab", roughness=0.25, seed=3)


def _walls():
    width, depth = RIGHT - LEFT, BACK - FRONT
    yield room.floor(LEFT, RIGHT, FRONT, BACK, _floor_tiles())
    yield room.ceiling(LEFT, RIGHT, FRONT, BACK, TOP)

    door = ((width - DOOR_WIDTH) / 2, (width + DOOR_WIDTH) / 2, -1, DOOR_HEIGHT)
    window = (WINDOW[0] - FRONT, WINDOW[1] - FRONT, WINDOW[2], WINDOW[3])
    yield room.wall("Wall Back", (LEFT, 0, BACK), (1, 0, 0), width, TOP, _wall_tiles())
    yield room.wall("Wall Right", (RIGHT, 0, BACK), (0, 0, -1), depth, TOP, _wall_tiles())
    yield room.wall("Wall Left", (LEFT, 0, FRONT), (0, 0, 1), depth, TOP, _wall_tiles(), [window])
    yield room.wall("Wall Front", (RIGHT, 0, FRONT), (-1, 0, 0), width, TOP, _wall_tiles(), [door])
    yield room.door_frame(FRONT - 0.045, DOOR_WIDTH, DOOR_HEIGHT)
    yield room.left_window(LEFT, WINDOW)


def _furniture():
    yield globe_lamp(*LAMP)
    yield _sink()
    yield _mirror()
    yield _dryer()
    yield radiator(LEFT, -1.05)
    yield _paper()
    yield _brush()
    yield _plunger()
    yield pedal_bin(1.1, -0.95)
    yield _shelf()
    yield _pipes()
    yield _wet_floor_sign()
    yield _drain()


def _sink():
    x, z, top = RIGHT, -1.55, 0.86
    white = porcelain()
    # Half of the basin profile goes down on the outside, the other half is the hollow.
    basin = [(0, -0.2), (0.1, -0.2), (0.17, -0.15), (0.23, -0.06), (0.255, 0), (0.25, 0.018), (0.232, 0.022),
             (0.21, 0.008), (0.185, -0.05), (0.13, -0.1), (0.05, -0.118), (0, -0.12)]
    return join("Sink", [
        lathe((x - 0.27, top, z), basin, white, 36, scale=(1.0, 1.15)),
        box((x - 0.05, top - 0.045, z), (0.1, 0.13, 0.52), white, 0.03),
        lathe((x - 0.2, 0, z), [(0, 0), (0.13, 0), (0.135, 0.02), (0.1, 0.07), (0.075, 0.3), (0.085, 0.55),
                                (0.13, 0.7), (0, 0.7)], white),
        lathe((x - 0.27, top - 0.121, z), [(0, 0.008), (0.022, 0.008), (0.026, 0.002), (0.026, 0)], chrome()),
        lathe((x - 0.075, top + 0.015, z), rounded(0.026, 0.05, 0.008), chrome()),
        tube([(x - 0.075, top + 0.04, z), (x - 0.075, top + 0.23, z), (x - 0.22, top + 0.23, z),
              (x - 0.22, top + 0.13, z)], 0.014, chrome(), 14),
        *(part for side, colour in ((-1, plastic("TapRed", "d8412f")), (1, plastic("TapBlue", "2f72c4")))
          for part in (
              lathe((x - 0.075, top + 0.015, z + side * 0.13), rounded(0.02, 0.045, 0.006), chrome()),
              lathe((x - 0.075, top + 0.058, z + side * 0.13), rounded(0.034, 0.024, 0.01), colour))),
        box((x - 0.12, top + 0.035, z + 0.215), (0.07, 0.03, 0.05), plastic("Soap", "f08a2c"), 0.014),
        tube([(x - 0.2, 0.6, z), (x - 0.02, 0.6, z)], 0.02, chrome(), 12),
    ])


def _mirror():
    x, y, z = RIGHT, 1.62, -1.55
    glass = material("MirrorGlass", "eef6f6", 0.04, 0.9)
    return join("Mirror", [
        box((x - 0.018, y, z), (0.036, 0.78, 0.58), wood(), 0.017, 4),
        box((x - 0.034, y, z), (0.012, 0.68, 0.48), glass, 0.005, 2),
    ])


def _dryer():
    x, y, z = RIGHT, 1.2, -2.12
    return join("Hand Dryer", [
        box((x - 0.09, y, z), (0.18, 0.28, 0.27), room.white(), 0.05, 5),
        lathe((x - 0.11, y - 0.19, z), rounded(0.042, 0.07, 0.012), chrome()),
        lathe((x - 0.176, y + 0.03, z), rounded(0.035, 0.022, 0.009), plastic("ButtonOrange", "f07b22"), roll=90),
    ])


def _paper():
    x, y, z = -0.62, 0.72, BACK
    paper = paint("Paper", "fffaf0")
    axis = z - 0.1
    roll = lathe((x - 0.055, y, axis), [(0.022, 0), (0.058, 0), (0.064, 0.006), (0.064, 0.104), (0.058, 0.11),
                                       (0.022, 0.11), (0.022, 0)], paper, 32, roll=-90)
    return join("Paper Holder", [
        roll,
        # The loose end hangs from the front of the roll.
        box((x, y - 0.085, axis - 0.063), (0.108, 0.17, 0.003), paper, 0),
        tube([(x + 0.09, y, z - 0.005), (x + 0.09, y, axis), (x - 0.07, y, axis)], 0.009, chrome(), 12, 4),
        lathe((x + 0.09, y, z), rounded(0.028, 0.012, 0.005), chrome(), tilt=-90),
        lathe((x, y, axis), [(0.021, -0.053), (0.018, -0.053), (0.018, 0.053), (0.021, 0.053)],
              paint("Cardboard", "b98a58"), roll=90),
    ])


def _brush():
    x, z = 0.44, 0.27
    return join("Toilet Brush", [
        lathe((x, 0, z), [(0, 0), (0.06, 0), (0.068, 0.01), (0.062, 0.1), (0.05, 0.15), (0.044, 0.155), (0.04, 0.15),
                          (0.04, 0.12), (0, 0.12)], porcelain()),
        tube([(x, 0.12, z), (x, 0.4, z)], 0.01, chrome(), 12),
        ball((x, 0.41, z), (0.019, 0.026, 0.019), plastic("ButtonOrange", "f07b22"), 16),
    ])


def _plunger():
    x, z = -0.46, 0.26
    rubber = material("RedRubber", "c8432b", 0.42)
    return join("Plunger", [
        lathe((x, 0, z), [(0, 0.03), (0.06, 0.012), (0.082, 0), (0.09, 0.006), (0.092, 0.022), (0.082, 0.032),
                          (0.076, 0.06), (0.056, 0.095), (0.03, 0.112), (0.026, 0.135), (0, 0.138)], rubber),
        lathe((x, 0.12, z), rounded(0.0135, 0.42, 0.008), wood(), 16),
    ])


def _shelf():
    y, z = 1.42, BACK - 0.09
    leaf, pot = material("CactusGreen", "4f9a4b", 0.6), material("Terracotta", "cf6a3c", 0.7)
    paper, tube_inside = paint("Paper", "fffaf0"), paint("Cardboard", "b98a58")
    parts = [
        box((0, y, z), (0.78, 0.032, 0.18), wood(), 0.012),
        *(box((side * 0.29, y - 0.06, z + 0.04), (0.03, 0.1, 0.1), wood(), 0.01) for side in (-1, 1)),
    ]
    for x, height in ((-0.29, 0), (-0.155, 0), (-0.222, 0.112)):
        parts.append(lathe((x, y + 0.016 + height, z), [(0.02, 0.0), (0.058, 0), (0.064, 0.006), (0.064, 0.105),
                                                        (0.058, 0.111), (0.02, 0.111), (0.02, 0.09)], paper, 28))
        parts.append(lathe((x, y + 0.016 + height, z), [(0.0205, 0.112), (0.0175, 0.112), (0.0175, 0.05), (0, 0.05)],
                           tube_inside, 16))
    # Air freshener.
    parts += [
        lathe((0.08, y + 0.016, z), rounded(0.034, 0.15, 0.01), plastic("CanGreen", "7cc242")),
        lathe((0.08, y + 0.06, z), rounded(0.0348, 0.055, 0.002), room.white()),
        lathe((0.08, y + 0.164, z), [(0, 0), (0.03, 0), (0.03, 0.025), (0.014, 0.05), (0, 0.052)], room.white()),
    ]
    # Cactus.
    parts += [
        lathe((0.27, y + 0.016, z), [(0, 0), (0.042, 0), (0.052, 0.07), (0.058, 0.072), (0.058, 0.092), (0.048, 0.092),
                                     (0.046, 0.082), (0, 0.082)], pot),
        ball((0.27, y + 0.175, z), (0.042, 0.092, 0.042), leaf, 16),
        ball((0.318, y + 0.195, z), (0.028, 0.02, 0.02), leaf, 12),
        ball((0.334, y + 0.22, z), (0.017, 0.038, 0.017), leaf, 12),
        ball((0.27, y + 0.268, z), (0.02, 0.014, 0.02), plastic("FlowerPink", "ee6f8f"), 12),
    ]
    return join("Shelf", parts)


def _pipes():
    z = BACK - 0.03
    return join("Pipes", [
        tube([(0.27, 0.62, z - 0.12), (0.34, 0.62, z - 0.12), (0.34, 0.62, z), (0.34, 0.12, z)], 0.012, chrome(), 12, 4),
        lathe((0.34, 0.12, BACK), rounded(0.03, 0.014, 0.005), chrome(), tilt=-90),
        lathe((0.34, 0.3, z - 0.05), rounded(0.022, 0.03, 0.007), plastic("TapBlue", "2f72c4"), tilt=-90),
        tube([(0.34, 0.3, z), (0.34, 0.3, z - 0.05)], 0.009, chrome(), 12),
    ])


def _wet_floor_sign():
    x, z = 1.1, 0.05
    yellow = plastic("SignYellow", "f9c22b")
    dark = plastic("DarkPlastic", "2c3338")
    parts = []
    for side in (-1, 1):
        lean = 13 * side
        centre = z + side * 0.066
        parts.append(box((x, 0.3, centre), (0.27, 0.6, 0.016), yellow, 0.007, 2, tilt=-lean))
    # An exclamation mark on the front.
    face = z - 0.066 - 0.0095
    parts.append(box((x, 0.36, face + 0.0135), (0.034, 0.17, 0.004), dark, 0.0015, 1, tilt=13))
    parts.append(box((x, 0.23, face - 0.016), (0.034, 0.034, 0.004), dark, 0.0015, 1, tilt=13))
    parts.append(box((x, 0.597, z), (0.1, 0.03, 0.04), dark, 0.01))
    return join("Wet Floor Sign", parts)


def _drain():
    x, z = -0.75, -1.0
    parts = [lathe((x, 0, z), [(0.062, 0.001), (0.062, 0.004), (0.052, 0.005), (0.052, 0.001)], chrome()),
             lathe((x, 0, z), [(0.053, 0.0015), (0, 0.0015)], material("DrainDark", "1c2022", 0.6))]
    parts += [box((x, 0.003, z + k * 0.021), (2 * math.sqrt(0.054 ** 2 - (k * 0.021) ** 2), 0.003, 0.009), chrome(), 0)
              for k in range(-2, 3)]
    return join("Floor Drain", parts)
