"""The red phone. The handset is a separate part, because Gordan picks it up."""
import math

import bpy

from . import light
from .kit import ball, box, join, lathe, reset, rounded, tube
from .materials import brass, material, plastic

HANDSET_PIVOT = (0, 0.14, 0.05)


def build(models_folder):
    reset()
    red, dark = material("PhoneRed", "d3342a", 0.22), plastic("DarkPlastic", "2c3338")
    cream = material("DialCream", "fbf1da", 0.35)
    slope = -24
    centre = (0, 0.083, -0.035)
    tilt, lift = math.radians(-slope), 0.01

    def on_dial(across, along, above):
        """A point on the sloped front, measured from the middle of the dial."""
        return (centre[0] + across, centre[1] + along * math.sin(tilt) + above * math.cos(tilt),
                centre[2] + along * math.cos(tilt) - above * math.sin(tilt))

    parts = [
        box((0, 0.022, 0), (0.24, 0.044, 0.22), red, 0.02, 5),
        box((0, 0.05, 0.012), (0.2, 0.06, 0.17), red, 0.028, 5, tilt=slope * 0.5),
        box((0, 0.088, 0.055), (0.11, 0.05, 0.065), red, 0.02, 4),
        lathe(on_dial(0, 0, -0.012), rounded(0.07, 0.022, 0.006), brass(), 36, tilt=slope),
        lathe(on_dial(0, 0, 0.006), rounded(0.06, 0.01, 0.004), cream, 36, tilt=slope),
        lathe(on_dial(0, 0, 0.012), rounded(0.022, 0.009, 0.003), red, 24, tilt=slope),
    ]
    for k in range(10):
        a = math.radians(60 + k * 30)
        parts.append(lathe(on_dial(0.043 * math.cos(a), 0.043 * math.sin(a), 0.0145), [(0.0085, 0), (0, 0.002)], dark, 12,
                           tilt=slope))
    for side in (-1, 1):
        parts.append(tube([(side * 0.05, 0.1, 0.055), (side * 0.068, 0.126, 0.055)], 0.008, brass(), 10, 0))
        parts.append(ball((side * 0.07, 0.013, 0.09), (0.012, 0.013, 0.012), dark, 10))
    join("Base", parts)

    x, y, z = HANDSET_PIVOT
    handset = [tube([(-0.112, y - 0.008, z), (-0.08, y + 0.03, z), (0.08, y + 0.03, z), (0.112, y - 0.008, z)], 0.0165, red, 16, 6)]
    for side in (-1, 1):
        handset.append(lathe((side * 0.115, y - 0.042, z), [(0, 0), (0.03, 0), (0.036, 0.006), (0.036, 0.018), (0.024, 0.036),
                                                            (0.012, 0.046), (0, 0.048)], red, 24, roll=side * 12))
        handset.append(lathe((side * 0.1165, y - 0.0445, z), [(0, 0), (0.026, 0), (0.028, 0.004)], dark, 20, roll=side * 12))
    join("Handset", handset, pivot=HANDSET_PIVOT)

    light.sky((1.0, 0.96, 0.9), 1.0)
    light.bake([o for o in bpy.data.objects if o.type == "MESH"], darkest=0.45)
