"""Bakes soft light and contact shadows into vertex colours, so the game does not have to compute them."""
import bpy
import numpy as np

from .kit import to_blender

LAYER = "Light"
draft = False


def lamp(position, power, radius=0.15, colour=(1.0, 0.86, 0.68)):
    data = bpy.data.lights.new("lamp", "POINT")
    data.energy, data.shadow_soft_size, data.color = power, radius, colour
    holder = bpy.data.objects.new("lamp", data)
    holder.location = to_blender(position)
    bpy.context.collection.objects.link(holder)
    return holder


def sky(colour, strength):
    """Light from all sides, for models that are lit without a room."""
    world = bpy.data.worlds.new("sky")
    world.use_nodes = True
    background = world.node_tree.nodes["Background"]
    background.inputs["Color"].default_value = (*colour, 1)
    background.inputs["Strength"].default_value = strength
    bpy.context.scene.world = world


def bake(models, samples=256, darkest=0.2, bright=70, contrast=1.1, corner_reach=0.35, tint_share=0.35):
    """Writes the light that falls on each vertex, together with the shadow of corners and contacts.

    It is scaled so that the `bright` percentile becomes 1, because the lights of the game add the rest.
    """
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    scene.cycles.samples = 16 if draft else samples
    scene.cycles.use_denoising = False
    scene.cycles.max_bounces = 4
    scene.render.bake.target = "VERTEX_COLORS"
    if scene.world is None:
        scene.world = bpy.data.worlds.new("dark")
    scene.world.light_settings.distance = corner_reach

    for model in models:
        layer = model.data.color_attributes.new(LAYER, "FLOAT_COLOR", "POINT")
        model.data.color_attributes.active_color = layer
        model.data.color_attributes.render_color_index = model.data.color_attributes.find(LAYER)

    bpy.ops.object.select_all(action="DESELECT")
    for model in models:
        model.select_set(True)
    bpy.context.view_layer.objects.active = models[0]
    bpy.ops.object.bake(type="AO")
    corners = [_smooth(model, _read(model))[:, :3] for model in models]
    bpy.ops.object.bake(type="DIFFUSE", pass_filter={"DIRECT", "INDIRECT"})
    lights = [_smooth(model, _read(model))[:, :3] for model in models]

    brightness = np.concatenate([light.mean(1) for light in lights])
    scale = 1 / np.percentile(brightness[brightness > 0.01], bright)
    for model, light, corner in zip(models, lights, corners):
        level = light.mean(1, keepdims=True)
        # Only a hint of the lamp colour, so that tiles keep their own colour in bright and dark places.
        tint = 1 + (light / np.maximum(level, 1e-4) - 1) * tint_share
        shade = np.clip(level * scale, 0, 1) ** contrast * corner * tint
        value = np.ones((len(shade), 4), np.float32)
        value[:, :3] = np.clip(darkest + (1 - darkest) * shade, 0, 1)
        model.data.color_attributes[LAYER].data.foreach_set("color", value.ravel())


def _read(model):
    data = model.data.color_attributes[LAYER].data
    value = np.zeros(len(data) * 4, np.float32)
    data.foreach_get("color", value)
    return value.reshape(-1, 4)


def _smooth(model, value, rounds=3):
    """Averages neighbouring vertices, which removes the grain of the bake."""
    edges = np.zeros(len(model.data.edges) * 2, np.int32)
    model.data.edges.foreach_get("vertices", edges)
    first, second = edges.reshape(-1, 2).T
    count = np.bincount(edges, minlength=len(value))[:, None] + 1
    for _ in range(rounds):
        total = value.copy()
        np.add.at(total, first, value[second])
        np.add.at(total, second, value[first])
        value = total / count
    return value
