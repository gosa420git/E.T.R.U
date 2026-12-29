"""Gives the Tripo characters depth: clean normals and soft shadows baked into their texture.

Tripo paints a character in flat colours, and its normals are partly averaged and partly turned inside
out. Under the soft room light of the game the face then reads as one flat patch. This script:

1. welds the parts that Tripo split, turns all normals outward and shades the body smooth or faceted,
2. bakes two layers of ambient occlusion (wide for the body, narrow for creases such as the nose and
   the eyes) and multiplies them into the original texture, so nothing at run time costs extra,
3. sharpens the texture a little and saves it as a JPEG of the same size, so the file stays small.

Faceted shading (the low-poly look of the concept images) is the default; Goša chose it on 28 December
2026. The untouched Tripo files are kept in Tools/Models/characters_source, so running the script again
starts from them and never darkens a texture twice. Run it from any folder:

    pip install bpy==5.3.1 numpy pillow
    python Tools/Models/characters.py [name ...] [--smooth] [--draft]

Without names it does every character in CHARACTERS.
"""
import pathlib
import sys
import tempfile

import bpy
import numpy as np
from PIL import Image, ImageFilter

CHARACTERS = [
    "bakica-3Dmodel", "debeljko-3Dmodel", "deda-3Dmodel", "mrsava-crvenaHaljina-3Dmodel",
    "mrsavi-visoki-zeleni-3Dmodel", "niski-poslovni-3Dmodel", "zena-kovrdzava-3Dmodel",
    "zena-sport-krupna-3Dmodel", "pandur-debeli-3Dmodel", "pandur-mrsavi-3Dmodel", "pandur-niski-3Dmodel",
    "pandurka-bakica-3Dmodel", "pandurka-mrsava-3Dmodel", "pandurka-niska-3Dmodel", "salterusa",
    "gordan_flat_v9", "prodavac-hrane-3Dmodel", "sanker-splav-3Dmodel", "sanker-bajker-3Dmodel",
]
ROOT = pathlib.Path(__file__).resolve().parents[2]
SOURCE = ROOT / "Tools/Models/characters_source"
TARGET = ROOT / "Assets/Art/Models"
WIDE_AO = (0.18, 0.55)    # distance as a share of the height, strength
NARROW_AO = (0.035, 0.60)
SHARPEN = dict(radius=1.6, percent=60, threshold=2)
JPEG_QUALITY = 90


def load(path):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(path))
    meshes = [o for o in bpy.context.scene.objects if o.type == "MESH"]
    bpy.ops.object.select_all(action="DESELECT")
    for o in meshes:
        o.select_set(True)
    bpy.context.view_layer.objects.active = meshes[0]
    if len(meshes) > 1:
        bpy.ops.object.join()
    return bpy.context.view_layer.objects.active


def clean_normals(obj, flat):
    bpy.ops.object.mode_set(mode="EDIT")
    bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.mesh.remove_doubles(threshold=1e-5)
    bpy.ops.mesh.normals_make_consistent(inside=False)
    bpy.ops.object.mode_set(mode="OBJECT")
    if obj.data.has_custom_normals:
        bpy.ops.mesh.customdata_custom_splitnormals_clear()
    if flat:
        bpy.ops.object.shade_flat()
    else:
        # Smooth, but keep real edges (cap brim, belt, shoe soles) sharp.
        bpy.ops.object.shade_smooth_by_angle(angle=np.radians(50), keep_sharp_edges=False)


def base_image(obj):
    material = obj.active_material
    for node in material.node_tree.nodes:
        if node.type == "TEX_IMAGE" and node.image:
            return material, node.image
    raise RuntimeError("no base colour texture")


def bake_ao(obj, material, size, distance, samples):
    scene = bpy.context.scene
    scene.render.engine = "CYCLES"
    scene.cycles.device = "CPU"
    scene.cycles.samples = samples
    if scene.world is None:
        scene.world = bpy.data.worlds.new("World")
    scene.world.light_settings.distance = distance
    image = bpy.data.images.new("ao", size, size, float_buffer=True)
    node = material.node_tree.nodes.new("ShaderNodeTexImage")
    node.image = image
    material.node_tree.nodes.active = node
    bpy.ops.object.bake(type="AO", margin=8, use_clear=True)
    pixels = np.array(image.pixels[:], dtype=np.float32).reshape(size, size, 4)[::-1, :, 0]
    material.node_tree.nodes.remove(node)
    bpy.data.images.remove(image)
    return pixels


def bake_shading(obj, material, size, height, draft):
    samples = 16 if draft else 96
    wide = bake_ao(obj, material, size, WIDE_AO[0] * height, samples)
    narrow = bake_ao(obj, material, size, NARROW_AO[0] * height, samples)
    return (1 - WIDE_AO[1] * (1 - wide)) * (1 - NARROW_AO[1] * (1 - narrow))


def new_texture(image, shade, folder):
    source = folder / "source.png"
    image.save(filepath=str(source))
    picture = Image.open(source).convert("RGB")
    if picture.size != shade.shape[::-1]:
        picture = picture.resize(shade.shape[::-1], Image.LANCZOS)
    picture = picture.filter(ImageFilter.UnsharpMask(**SHARPEN))
    colour = np.asarray(picture, dtype=np.float32) / 255.0
    # Darken in linear light, as the renderer would, then return to sRGB.
    linear = np.where(colour <= 0.04045, colour / 12.92, ((colour + 0.055) / 1.055) ** 2.4)
    linear *= shade[:, :, None]
    srgb = np.where(linear <= 0.0031308, linear * 12.92, 1.055 * np.power(linear, 1 / 2.4) - 0.055)
    target = folder / "baked.jpg"
    Image.fromarray((np.clip(srgb, 0, 1) * 255 + 0.5).astype(np.uint8)).save(
        target, quality=JPEG_QUALITY, optimize=True)
    return target


def process(source, target, flat=False, draft=False):
    obj = load(source)
    height = max(obj.dimensions)
    clean_normals(obj, flat)
    material, image = base_image(obj)
    size = max(image.size)
    shade = bake_shading(obj, material, size, height, draft)
    with tempfile.TemporaryDirectory() as tmp:
        texture = new_texture(image, shade, pathlib.Path(tmp))
        baked = bpy.data.images.load(str(texture))
        baked.pack()
        name = image.name
        for node in material.node_tree.nodes:
            if node.type == "TEX_IMAGE" and node.image == image:
                node.image = baked
        bpy.data.images.remove(image)
        baked.name = name
        bpy.ops.export_scene.gltf(
            filepath=str(target),
            export_format="GLB",
            export_yup=True,
            export_image_format="JPEG",
            export_image_quality=JPEG_QUALITY,
            export_normals=True,
            export_materials="EXPORT",
            export_animations=False,
        )


def main(arguments):
    names = [a for a in arguments if not a.startswith("--")] or CHARACTERS
    for name in names:
        process(SOURCE / f"{name}.glb", TARGET / f"{name}.glb", "--smooth" not in arguments, "--draft" in arguments)
        print(f"{name}.glb: {(TARGET / f'{name}.glb').stat().st_size // 1024} KB")


if __name__ == "__main__":
    main(sys.argv[1:])
