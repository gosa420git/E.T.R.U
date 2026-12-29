"""Parts and light that the houses and the street share.

Every model of the town is one object. Its colours are written into the vertices together with the baked
light, so the whole town needs only one material for the walls and one for the glass.
"""
import math

import bmesh
import bpy
import numpy as np

from . import light
from .kit import _finish, box, group, join, lathe, panel, rounded, to_blender
from .materials import material, paint

SPACING = 45  # Metres between two models while the light is baked, so they do not shade each other.
GLASS = "TownGlass"
LAMP = "TownLamp"


def colour(hex_colour):
    return paint("Town" + hex_colour, hex_colour)


def glass():
    return material(GLASS, "4f8496", 0.12)


def glow():
    return material(LAMP, "ffe2a0", 0.5, glow="ffd280", glow_strength=1.5)


NEON = "TownNeon"


def neon(hex_colour):
    """A glowing tube, as on the moto pub. It keeps its own material, like the glass and the lamps."""
    return material(NEON + hex_colour, hex_colour, 0.3, glow=hex_colour, glow_strength=4.0)


class Face:
    """One side of a building. Places are (to the right, up, outwards) as seen from the street."""

    RIGHT = {"front": (1, 0), "back": (-1, 0), "left": (0, -1), "right": (0, 1)}
    OUT = {"front": (0, -1), "back": (0, 1), "left": (-1, 0), "right": (1, 0)}

    def __init__(self, side, distance, middle=(0, 0)):
        """distance is how far the side is from the middle (x, z) of the building."""
        self.right, self.out = self.RIGHT[side], self.OUT[side]
        self.origin = [middle[i] + self.out[i] * distance for i in (0, 1)]

    def at(self, across, up, out=0.0):
        x, z = (self.origin[i] + self.right[i] * across + self.out[i] * out for i in (0, 1))
        return x, up, z

    def box(self, across, up, size, surface, out=0.0, bevel=0.0):
        """size is (width, height, thickness). The box starts at the wall and stands out by its thickness."""
        width, height, thick = size
        turned = (width, height, thick) if self.right[0] else (thick, height, width)
        return box(self.at(across, up, out + thick / 2), turned, surface, bevel, 1)

    def wall(self, width, low, high, surface, cell=1.6):
        corner = self.at(-width / 2, low)
        return panel(corner, (self.right[0] * width, 0, self.right[1] * width), (0, high - low, 0), surface, cell)


def sides(width, depth, middle=(0, 0)):
    """The four sides with their lengths."""
    return [(Face("front", depth / 2, middle), width), (Face("right", width / 2, middle), depth),
            (Face("back", depth / 2, middle), width), (Face("left", width / 2, middle), depth)]


def walls(width, depth, height, upper, lower, split, middle=(0, 0)):
    parts = []
    for face, length in sides(width, depth, middle):
        parts.append(face.wall(length, 0, split, lower, 1.2))
        parts.append(face.wall(length, split, height, upper))
        parts.append(face.box(0, split, (length + 0.12, 0.14, 0.06), colour("f7efdd")))
    return parts


def window(face, x, y, frame, width=1.25, height=1.5, shutters=None, flowers=None, plain=False):
    """y is its middle. A plain one is for the sides that nobody looks at for long."""
    parts = [face.box(x, y, (width + 0.24, height + 0.24, 0.07), frame),
             face.box(x, y, (width, height, 0.02), glass(), 0.07)]
    if plain:
        return parts
    parts += [face.box(x, y, (0.07, height, 0.03), frame, 0.08),
              face.box(x, y + height * 0.16, (width, 0.06, 0.03), frame, 0.08),
              face.box(x, y - height / 2 - 0.13, (width + 0.44, 0.1, 0.2), frame)]
    if shutters:
        for side in (-1, 1):
            parts.append(face.box(x + side * (width * 0.75 + 0.16), y, (width * 0.46, height + 0.16, 0.07), shutters))
            for k in (-0.3, 0, 0.3):
                parts.append(face.box(x + side * (width * 0.75 + 0.16), y + k * height,
                                      (width * 0.36, height * 0.2, 0.02), shutters, 0.07))
    if flowers:
        bottom = y - height / 2 + 0.02
        parts.append(face.box(x, bottom, (width + 0.1, 0.22, 0.24), colour("a9552f"), 0.2))
        for k in range(5):
            centre = face.at(x + (k - 2) * width * 0.22, bottom + 0.2, 0.32)
            parts.append(blob(centre, (0.17, 0.15, 0.15), flowers if k % 2 == 0 else colour("4f9a55"), 1, 0.1, k))
    return parts


def door(face, x, frame, leaf, width=1.1, height=2.2):
    return [face.box(x, height / 2 + 0.06, (width + 0.3, height + 0.16, 0.08), frame),
            face.box(x, height / 2, (width, height, 0.05), leaf, 0.08),
            face.box(x, height * 0.72, (width * 0.66, height * 0.3, 0.02), glass(), 0.13),
            face.box(x, height * 0.24, (width * 0.66, height * 0.28, 0.03), leaf, 0.13),
            face.box(x + width * 0.38, height * 0.47, (0.06, 0.2, 0.09), colour("f0b440"), 0.13),
            face.box(x, 0.05, (width + 0.5, 0.1, 0.45), colour("cfc6b4"))]


def awning(face, x, y, width, first, second, reach=1.3, drop=0.55):
    """Striped cloth that leans out over a shop window."""
    count = max(4, 2 * round(width / 0.9) // 2)
    stripe = width / count
    parts = []
    for k in range(count):
        cloth = first if k % 2 == 0 else second
        left, right = x - width / 2 + k * stripe, x - width / 2 + (k + 1) * stripe
        parts.append(solid([face.at(left, y, 0.05), face.at(right, y, 0.05), face.at(right, y - drop, reach),
                            face.at(left, y - drop, reach), face.at(left, y - 0.08, 0.05), face.at(right, y - 0.08, 0.05),
                            face.at(right, y - drop - 0.08, reach), face.at(left, y - drop - 0.08, reach)],
                           BOX_FACES, cloth))
        parts.append(face.box((left + right) / 2, y - drop - 0.17, (stripe, 0.3, 0.04), cloth, reach - 0.02))
    return parts


BOX_FACES = [(0, 1, 2, 3), (7, 6, 5, 4), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)]


def solid(points, faces, surface):
    """Any closed shape from its corners in Unity's axes."""
    mesh = bmesh.new()
    corners = [mesh.verts.new(to_blender(p)) for p in points]
    for face in faces:
        mesh.faces.new([corners[i] for i in face])
    return _finish(mesh, (0, 0, 0), surface)


def frustum(low, high, y0, y1, surface, middle=(0, 0)):
    """A block that gets narrower towards the top. low and high are half sizes (x, z)."""
    points = [(middle[0] + sx * half[0], y, middle[1] + sz * half[1])
              for half, y in ((low, y0), (high, y1)) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
    return solid(points, [(0, 1, 2, 3), (7, 6, 5, 4), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], surface)


def shades(hex_colour, count):
    """The same colour a little lighter and darker, for rows of roof tiles."""
    rgb = [int(hex_colour[i:i + 2], 16) for i in (0, 2, 4)]
    steps = (1.0, 0.92, 1.05, 0.95, 1.02, 0.9)
    return [colour("".join(f"{min(255, round(c * steps[k % len(steps)])):02x}" for c in rgb)) for k in range(count)]


def hip_roof(width, depth, y, height, tiles, rows=5, flat=0.0, reach=0.55):
    """Rows of tiles on all four sides. flat is the half width of the part that stays level on top."""
    parts = [box((0, y + 0.05, 0), (width + 2 * reach - 0.1, 0.16, depth + 2 * reach - 0.1), colour("f7efdd"), 0)]
    half = (width / 2 + reach, depth / 2 + reach)
    inwards = min(half) - flat
    for k, tone in enumerate(shades(tiles, rows)):
        a, b = inwards * k / rows, inwards * (k + 1) / rows
        parts.append(frustum((half[0] - a + 0.09, half[1] - a + 0.09), (half[0] - b + 0.01, half[1] - b + 0.01),
                             y + 0.12 + height * k / rows, y + 0.12 + height * (k + 1) / rows + 0.03, tone))
    return parts


def gable_roof(width, depth, y, height, tiles, wall, rows=6, reach=0.55, along_street=True):
    """Two slopes with rows of tiles. The ridge runs along the street or towards it."""
    length, across = (width, depth) if along_street else (depth, width)
    half, slope = across / 2 + reach, height / (across / 2)

    def spot(along, out, up):
        return (along, up, out) if along_street else (out, up, along)

    parts = []
    end = length / 2
    for side in (-1, 1):
        points = [spot(side * end, -across / 2, y), spot(side * end, across / 2, y), spot(side * end, 0, y + height)]
        inner = [spot(side * (end - 0.1), *p) for p in ((-across / 2, y), (across / 2, y), (0, y + height))]
        parts.append(solid(points + inner, [(0, 1, 2), (5, 4, 3), (0, 3, 4, 1), (1, 4, 5, 2), (2, 5, 3, 0)], wall))
        low = y - reach * slope
        for k, tone in enumerate(shades(tiles, rows)):
            a, b = half * k / rows, half * (k + 1) / rows
            outer = [(half - a, low + a * slope + 0.17), (half - b, low + b * slope + 0.1),
                     (half - b, low + b * slope - 0.02), (half - a, low + a * slope - 0.02)]
            ring = [spot(e * (end + reach * 0.8), side * o, u) for e in (-1, 1) for o, u in outer]
            parts.append(solid(ring, [(0, 1, 2, 3), (7, 6, 5, 4), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)],
                               tone))
    size = spot(2 * end + reach * 1.6, 0.3, 0.2)
    parts.append(box((0, y + height + 0.12, 0), size, shades(tiles, 2)[1], 0))
    return parts


def flat_roof(width, depth, y, trim, middle=(0, 0)):
    parts = [box((middle[0], y - 0.02, middle[1]), (width, 0.1, depth), colour("b9b2a4"), 0)]
    for face, length in sides(width, depth, middle):
        parts.append(face.box(0, y + 0.2, (length + 0.5, 0.62, 0.45), trim, -0.2))
        parts.append(face.box(0, y - 0.2, (length + 0.2, 0.2, 0.12), trim))
    return parts


def chimney(x, y, z, height=1.6):
    return [box((x, y + height / 2, z), (0.75, height, 0.6), colour("b5613f"), 0),
            box((x, y + height, z), (0.95, 0.16, 0.8), colour("f7efdd"), 0),
            box((x, y + height + 0.2, z), (0.36, 0.3, 0.3), colour("7d3f2c"), 0)]


def cooler(face, x, y):
    """The box of an air conditioner on a wall."""
    return [face.box(x, y, (0.95, 0.66, 0.36), colour("ece7da")),
            face.box(x - 0.14, y, (0.5, 0.5, 0.02), colour("8f9896"), 0.36)]


def blob(position, radii, surface, detail=2, rough=0.1, seed=0):
    """A soft lump, for leaves and clouds."""
    mesh = bmesh.new()
    bmesh.ops.create_icosphere(mesh, subdivisions=detail, radius=1)
    rng = np.random.default_rng(seed)
    push = rng.normal(0, 1, (6, 3))
    for vertex in mesh.verts:
        wave = sum(math.sin(3 * vertex.co.dot(p) + i) for i, p in enumerate(push)) / 6
        vertex.co *= 1 + rough * 2 * wave
        vertex.co.x, vertex.co.y, vertex.co.z = (
            vertex.co.x * radii[0], vertex.co.y * radii[2], vertex.co.z * radii[1])
    return _finish(mesh, position, surface)


def rod(position, radius, height, surface, steps=10):
    return lathe(position, rounded(radius, height, min(0.02, radius * 0.4), 1), surface, steps)


def finish(models, name="Town", ground=True):
    """Bakes daylight into the models and paints their colours into the vertices."""
    for index, model in enumerate(models):
        # Models in the air are painted far away from the ones that stand on the ground.
        model.location = to_blender((index * SPACING, 0 if ground else 500, 0))
    light.sky((0.93, 0.97, 1.0), 1.0)
    floor = None
    if ground:
        middle = (len(models) - 1) * SPACING / 2
        floor = box((middle, -0.05, 0), (len(models) * SPACING + 60, 0.1, 100), colour("a9ab8c"), 0)
    light.bake(models, samples=96, darkest=0.5, bright=60, contrast=1.0, corner_reach=1.2, tint_share=0.6)
    if floor:
        bpy.data.objects.remove(floor)
    for model in models:
        model.location = (0, 0, 0)
        _paint(model)
    root = group(name)
    for model in models:
        model.parent = root


def _paint(model):
    """Replaces the plain colours by one white material and multiplies them into the baked light."""
    mesh = model.data
    names = [slot.name for slot in mesh.materials]
    keep = {GLASS, LAMP, *(n for n in names if n.startswith(NEON))}
    tones = np.ones((len(names), 4), np.float32)
    for index, slot in enumerate(mesh.materials):
        if slot.name not in keep:
            tones[index] = slot.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value
    count = len(mesh.polygons)
    of_face = np.zeros(count, np.int32)
    mesh.polygons.foreach_get("material_index", of_face)
    totals = np.zeros(count, np.int32)
    mesh.polygons.foreach_get("loop_total", totals)
    corners = np.zeros(len(mesh.loops), np.int32)
    mesh.loops.foreach_get("vertex_index", corners)
    # Parts are never welded together, so a vertex belongs to one colour only.
    of_vertex = np.zeros(len(mesh.vertices), np.int32)
    of_vertex[corners] = np.repeat(of_face, totals)
    data = mesh.color_attributes[light.LAYER].data
    value = np.zeros(len(data) * 4, np.float32)
    data.foreach_get("color", value)
    data.foreach_set("color", (value.reshape(-1, 4) * tones[of_vertex]).ravel())

    order = ["TownPaint", *(n for n in (GLASS, LAMP) if n in names), *sorted(n for n in names if n.startswith(NEON))]
    target = np.array([order.index(n) if n in keep else 0 for n in names], np.int32)
    surfaces = [paint("TownPaint", "ffffff"), *(bpy.data.materials[n] for n in order[1:])]
    mesh.materials.clear()
    for surface in surfaces:
        mesh.materials.append(surface)
    mesh.polygons.foreach_set("material_index", target[of_face])
    # Nothing here has a texture.
    while mesh.uv_layers:
        mesh.uv_layers.remove(mesh.uv_layers[0])
