"""Materials and tile textures. Colours are written the way they look on the screen (sRGB hex)."""
import bpy
import numpy as np


def _linear(hex_colour):
    values = [int(hex_colour[i:i + 2], 16) / 255 for i in (0, 2, 4)]
    return [v / 12.92 if v <= 0.04045 else ((v + 0.055) / 1.055) ** 2.4 for v in values]


def material(name, colour, roughness=0.5, metallic=0.0, glow=None, glow_strength=1.0):
    existing = bpy.data.materials.get(name)
    if existing:
        return existing
    result = bpy.data.materials.new(name)
    result.use_nodes = True
    shader = result.node_tree.nodes["Principled BSDF"]
    shader.inputs["Base Color"].default_value = (*_linear(colour), 1)
    shader.inputs["Roughness"].default_value = roughness
    shader.inputs["Metallic"].default_value = metallic
    if glow:
        shader.inputs["Emission Color"].default_value = (*_linear(glow), 1)
        shader.inputs["Emission Strength"].default_value = glow_strength
    return result


def tiles(name, colours, per_metre, grout, roughness=0.18, size=512, seed=1):
    """Glazed tiles with rounded edges. Several colours make a checkerboard. The texture covers one metre."""
    existing = bpy.data.materials.get(name)
    if existing:
        return existing
    rng = np.random.default_rng(seed)
    axis = (np.arange(size) + 0.5) / size * per_metre
    column, row = np.meshgrid(axis, axis)
    column_index, row_index = column.astype(int), row.astype(int)
    # Distance to the edge of the tile, with rounded corners.
    gap, corner = 0.028, 0.09
    dx = np.abs(column % 1 - 0.5) - (0.5 - gap - corner)
    dy = np.abs(row % 1 - 0.5) - (0.5 - gap - corner)
    distance = np.hypot(np.maximum(dx, 0), np.maximum(dy, 0)) + np.minimum(np.maximum(dx, dy), 0) - corner
    pixel = per_metre / size
    inside = np.clip(0.5 - distance / pixel, 0, 1)[..., None]

    palette = np.array([[int(c[i:i + 2], 16) / 255 for i in (0, 2, 4)] for c in colours])
    shade = 1 + rng.uniform(-0.035, 0.035, (per_metre, per_metre))[row_index, column_index][..., None]
    tile = palette[(column_index + row_index) % len(colours)] * shade
    grout_colour = np.array([int(grout[i:i + 2], 16) / 255 for i in (0, 2, 4)])
    colour = tile * inside + grout_colour * (1 - inside)

    pillow = np.clip(-distance / 0.075, 0, 1)
    height = np.sqrt(1 - (1 - pillow) ** 2) * 0.05
    slope_x = (np.roll(height, -1, 1) - np.roll(height, 1, 1)) / (2 * pixel)
    slope_y = (np.roll(height, -1, 0) - np.roll(height, 1, 0)) / (2 * pixel)
    normal = np.dstack([-slope_x, -slope_y, np.ones_like(height)])
    normal /= np.linalg.norm(normal, axis=2, keepdims=True)
    rough = (roughness * inside + 0.9 * (1 - inside))[..., 0]

    result = material(name, "ffffff", roughness)
    nodes, links = result.node_tree.nodes, result.node_tree.links
    shader = nodes["Principled BSDF"]
    links.new(_image(nodes, name + "_colour", colour, "sRGB").outputs["Color"], shader.inputs["Base Color"])
    bump = nodes.new("ShaderNodeNormalMap")
    links.new(_image(nodes, name + "_normal", normal * 0.5 + 0.5).outputs["Color"], bump.inputs["Color"])
    links.new(bump.outputs["Normal"], shader.inputs["Normal"])
    split = nodes.new("ShaderNodeSeparateColor")
    surface = np.dstack([np.ones_like(rough), rough, np.zeros_like(rough)])
    links.new(_image(nodes, name + "_surface", surface).outputs["Color"], split.inputs["Color"])
    links.new(split.outputs["Green"], shader.inputs["Roughness"])
    links.new(split.outputs["Blue"], shader.inputs["Metallic"])
    return result


def _image(nodes, name, pixels, space="Non-Color"):
    height, width = pixels.shape[:2]
    image = bpy.data.images.new(name, width, height)
    image.colorspace_settings.name = space
    alpha = np.ones((height, width, 1))
    image.pixels.foreach_set(np.concatenate([np.clip(pixels, 0, 1), alpha], 2).astype(np.float32).ravel())
    image.pack()
    node = nodes.new("ShaderNodeTexImage")
    node.image = image
    return node


def plastic(name, colour):
    return material(name, colour, 0.35)


def paint(name, colour):
    return material(name, colour, 0.75)


def chrome():
    return material("Chrome", "e6eaed", 0.2, 0.75)


def brass():
    return material("Brass", "e8b04a", 0.3, 0.7)


def porcelain():
    return material("Porcelain", "f3f1ea", 0.12)


def wood():
    return material("WarmWood", "b0703a", 0.45)


def planks(name, colours, boards=7, size=512, seed=5):
    """Wooden floor boards. The texture covers one metre, and the boards run along its up direction."""
    existing = bpy.data.materials.get(name)
    if existing:
        return existing
    rng = np.random.default_rng(seed)
    axis = (np.arange(size) + 0.5) / size
    x, y = np.meshgrid(axis * boards, axis)
    board = x.astype(int)
    start = rng.uniform(0, 1, boards)[board]
    along = (y + start) % 1
    edge = np.minimum(np.minimum(x % 1, 1 - x % 1) / boards, np.minimum(along, 1 - along)) * size
    inside = np.clip((edge - 1.2) / 1.5, 0, 1)[..., None]

    palette = np.array([[int(c[i:i + 2], 16) / 255 for i in (0, 2, 4)] for c in colours])
    tone = palette[rng.integers(0, len(colours), boards)][board]
    phase = rng.uniform(0, 6.28, boards)[board]
    # Whole periods along the board, so that the texture repeats without a seam.
    wave = np.sin((x % 1) * 22 + 2.2 * np.sin(_turns(y, 1) + phase) + 0.8 * np.sin(_turns(y, 3) + phase * 2))
    grain = 1 + 0.045 * wave[..., None]
    colour = tone * grain * (0.45 + 0.55 * inside)

    result = material(name, "ffffff", 0.42)
    nodes = result.node_tree.nodes
    image = _image(nodes, name + "_colour", colour, "sRGB")
    result.node_tree.links.new(image.outputs["Color"], nodes["Principled BSDF"].inputs["Base Color"])
    return result


def _turns(values, periods):
    return values * 2 * np.pi * periods


def clear_glass():
    result = material("ClearGlass", "cfe8ea", 0.05)
    result.node_tree.nodes["Principled BSDF"].inputs["Alpha"].default_value = 0.2
    result.surface_render_method = "BLENDED"
    return result
