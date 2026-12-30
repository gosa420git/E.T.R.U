"""Builds the room models. Run it from any folder:

    pip install bpy==5.3.1
    python Tools/Models/build.py [toilet_room] [post_hall] [office] [door] [phone] [houses] [landmarks] [street] [pub_room] [raft] [raft_toilet] [home_street] [food_stand] [theatre] [theatre_hall] [theatre_toilet]

Add --draft for a fast, grainy bake while working on a shape.
"""
import importlib
import pathlib
import sys

import bpy

from etru_models import light

MODELS = {
    "toilet_room": "wc_posta.glb",
    "post_hall": "sala_poste.glb",
    "office": "kancelarija.glb",
    "door": "vrata.glb",
    "phone": "telefon.glb",
    "houses": "kuce.glb",
    "landmarks": "zgrade.glb",
    "street": "ulica.glb",
    "pub_room": "pab.glb",
    "raft": "splav.glb",
    "raft_toilet": "wc_splav.glb",
    "home_street": "kuca_gordan.glb",
    "food_stand": "meksicki_stand.glb",
    "theatre": "pozoriste.glb",
    "theatre_hall": "pozoriste_sala.glb",
    "theatre_toilet": "wc_pozoriste.glb",
}
FOLDER = pathlib.Path(__file__).resolve().parents[2] / "Assets/Art/Models"


def main(arguments):
    names = [a for a in arguments if a != "--draft"]
    light.draft = "--draft" in arguments
    for name in names or MODELS:
        importlib.import_module(f"etru_models.{name}").build(FOLDER)
        bpy.ops.export_scene.gltf(
            filepath=str(FOLDER / MODELS[name]),
            export_format="GLB",
            export_yup=True,
            export_apply=True,
            export_vertex_color="ACTIVE",
            export_all_vertex_colors=False,
            export_image_format="JPEG",
            export_jpeg_quality=88,
            export_animations=False,
            export_cameras=False,
            export_lights=False)
        triangles = sum(len(o.data.polygons) for o in bpy.data.objects if o.type == "MESH")
        print(f"{MODELS[name]}: {len(bpy.data.objects)} objects, {triangles} faces")


if __name__ == "__main__":
    main(sys.argv[1:])
