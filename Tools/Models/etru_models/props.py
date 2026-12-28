"""Things that stand in more than one room."""
import math

import bpy

from .kit import ball, box, group, join, lathe, rounded, to_blender, tube
from .materials import brass, chrome, material, paint, plastic


def lamp_glow():
    return material("LampGlow", "fff1d0", 0.4, glow="ffdf9e", glow_strength=3.0)


def globe_lamp(x, y, z):
    return join("Lamp", [
        lathe((x, y + 0.12, z), [(0, 0.06), (0.13, 0.06), (0.14, 0.045), (0.13, 0.0), (0.09, -0.02), (0, -0.02)],
              brass()),
        ball((x, y, z), (0.17, 0.12, 0.17), lamp_glow()),
    ])


def radiator(wall_x, z, ribs=9):
    """Stands at a wall on the left side."""
    x = wall_x + 0.1
    cream = material("Radiator", "f1e7d0", 0.35)
    pitch = 0.085
    parts = [box((x, 0.42, z + (i - (ribs - 1) / 2) * pitch), (0.1, 0.56, 0.068), cream, 0.03, 4) for i in range(ribs)]
    end = ribs * pitch / 2
    parts += [tube([(x, y, z - end), (x, y, z + end)], 0.02, cream) for y in (0.2, 0.64)]
    parts.append(tube([(x, 0.2, z + end - 0.02), (x, 0.2, z + end + 0.07), (x, 0.0, z + end + 0.07)], 0.014, chrome()))
    parts.append(lathe((x, 0.64, z + end), rounded(0.028, 0.05, 0.01), plastic("ButtonOrange", "f07b22"), tilt=-90))
    return join("Radiator", parts)


def pedal_bin(x, z):
    steel = material("BinSteel", "cfd6da", 0.32, 0.7)
    dark = plastic("DarkPlastic", "2c3338")
    return join("Bin", [
        lathe((x, 0, z), rounded(0.142, 0.03, 0.01), dark),
        lathe((x, 0.028, z), rounded(0.138, 0.33, 0.012), steel, 36),
        lathe((x, 0.355, z), [(0, 0), (0.144, 0), (0.146, 0.012), (0.138, 0.034), (0.1, 0.058), (0.05, 0.068),
                              (0, 0.07)], dark, 36),
        box((x - 0.165, 0.025, z), (0.09, 0.014, 0.07), dark, 0.006),
    ])


def pendant_lamp(x, top, z, drop, shade_colour):
    """An enamel shade on a cable. Returns the height of its bulb through the drop."""
    enamel = material("Enamel" + shade_colour, shade_colour, 0.25)
    y = top - drop
    return join("Pendant Lamp", [
        lathe((x, top - 0.03, z), rounded(0.055, 0.03, 0.01), brass(), 20),
        tube([(x, top - 0.02, z), (x, y + 0.12, z)], 0.006, plastic("DarkPlastic", "2c3338"), 8),
        lathe((x, y, z), [(0.2, 0.0), (0.208, 0.004), (0.195, 0.03), (0.12, 0.085), (0.05, 0.12), (0.035, 0.16),
                          (0.0, 0.165)], enamel, 32),
        lathe((x, y, z), [(0, 0.1), (0.05, 0.1), (0.115, 0.072), (0.188, 0.022), (0.2, 0.0)],
              material("EnamelInside", "fff6e2", 0.5), 32),
        ball((x, y + 0.03, z), (0.055, 0.055, 0.055), lamp_glow(), 18),
    ])


def dry_plant(x, z):
    """It has seen better days, like everything in this post office."""
    leaf, tired = material("LeafGreen", "6c9a45", 0.6), material("LeafTired", "b59a3d", 0.65)
    stem = material("Stem", "7a6a38", 0.8)
    parts = [
        lathe((x, 0, z), [(0, 0), (0.12, 0), (0.15, 0.24), (0.17, 0.245), (0.17, 0.3), (0.145, 0.3), (0.14, 0.27),
                          (0, 0.27)], material("Terracotta", "cf6a3c", 0.7)),
        lathe((x, 0.262, z), [(0.139, 0), (0.08, 0.018), (0, 0.022)], material("Soil", "4b3626", 0.95), 20),
    ]
    for k in range(9):
        a = k * 2.4
        reach, height = 0.16 + 0.035 * (k % 3), 0.62 + 0.09 * (k % 4)
        dx, dz = math.cos(a), math.sin(a)
        tip = (x + dx * reach * 1.7, height - 0.16, z + dz * reach * 1.7)
        parts.append(tube([(x + dx * 0.03, 0.27, z + dz * 0.03), (x + dx * 0.07, height, z + dz * 0.07), tip],
                          0.007, stem, 8, 5))
        blade = lathe(tip, [(0, -0.13), (0.03, -0.09), (0.05, -0.02), (0.045, 0.04), (0.02, 0.09), (0, 0.11)],
                      tired if k % 3 == 0 else leaf, 10, scale=(1, 0.22), turn=90 - math.degrees(a))
        parts.append(blade)
    return join("Plant", parts)


def wall_clock(x, y, z, facing=-1):
    """On a wall along the x axis. facing is the side of z that it looks to."""
    dark = plastic("DarkPlastic", "2c3338")
    tilt = 90 * facing
    parts = [
        lathe((x, y, z), rounded(0.18, 0.045, 0.014), material("ClockRim", "e8782a", 0.35), 36, tilt=tilt),
        lathe((x, y, z + facing * 0.0445), [(0, 0.003), (0.155, 0.003), (0.157, 0)], material("ClockFace", "fbf4e2", 0.5),
              36, tilt=tilt),
    ]
    face = z + facing * 0.049
    for k in range(12):
        a = math.tau * k / 12
        parts.append(box((x + 0.13 * math.sin(a), y + 0.13 * math.cos(a), face),
                         (0.012 if k % 3 else 0.02, 0.012 if k % 3 else 0.02, 0.003), dark, 0))
    parts.append(box((x - 0.02, y + 0.034, face), (0.015, 0.085, 0.004), dark, 0, roll=30 * -facing))
    parts.append(box((x, y - 0.052, face + facing * 0.003), (0.01, 0.115, 0.004), dark, 0))
    parts.append(lathe((x, y, face), rounded(0.012, 0.01, 0.003), brass(), 14, tilt=tilt))
    return join("Wall Clock", parts)


def toilet_for_light(models_folder, x, z):
    """The toilet is its own model, so it is here only for its shadow. It faces -z like in the game.

    Returns the parts, which have to be removed after the bake.
    """
    before = set(bpy.data.objects)
    bpy.ops.import_scene.gltf(filepath=str(models_folder / "wc_solja_v1.glb"))
    parts = [o for o in bpy.data.objects if o not in before]
    turn = group("Toilet turn")
    turn.rotation_euler = (0, 0, math.pi / 2)
    # The origin of the model is half a metre above its foot.
    turn.location = to_blender((x, 0.499, z))
    for part in parts:
        if part.parent is None:
            part.parent = turn
    bpy.context.view_layer.update()
    return [*parts, turn]
