"""A door leaf with handles on both sides. Its origin is at the foot of the hinge and it reaches towards +x."""
import bpy

from . import light
from .kit import box, join, lathe, reset, rounded, tube
from .materials import brass, material

WIDTH, HEIGHT, THICKNESS = 0.95, 2.1, 0.045


def build(models_folder):
    reset()
    blue = material("DoorBlue", "2f6fa8", 0.38)
    panel_blue = material("DoorPanel", "3f86c2", 0.38)
    middle = WIDTH / 2
    parts = [box((middle, HEIGHT / 2 + 0.004, 0), (WIDTH - 0.012, HEIGHT - 0.012, THICKNESS), blue, 0.008)]
    for side in (-1, 1):
        z = side * THICKNESS / 2
        parts.append(box((middle, 1.5, z), (0.66, 0.86, 0.022), panel_blue, 0.01, 4))
        parts.append(box((middle, 0.52, z), (0.66, 0.66, 0.022), panel_blue, 0.01, 4))
        parts.append(box((middle, 0.09, z + side * 0.002), (0.84, 0.13, 0.012), brass(), 0.004, 2))
        parts.append(box((WIDTH - 0.075, 1.0, z + side * 0.004), (0.05, 0.2, 0.012), brass(), 0.005, 3))
        parts.append(tube([(WIDTH - 0.075, 1.03, z), (WIDTH - 0.075, 1.03, z + side * 0.06),
                           (WIDTH - 0.21, 1.03, z + side * 0.06)], 0.012, brass(), 14))
    for height in (0.25, 1.05, 1.85):
        parts.append(lathe((0.002, height - 0.05, -THICKNESS / 2), rounded(0.012, 0.1, 0.004), brass(), 14))
    join("Door Leaf", parts)

    light.sky((1.0, 0.96, 0.9), 1.0)
    light.bake(list(bpy.data.objects), darkest=0.6)
