"""The doors that Gordan walks through, one look for each place, the same seen from the street and from inside.

parts(style) describes a door once, as boxes on a wall: (across, up, (width, height, thickness), role, out).
across runs to the right as seen from the street, up from the doorstep, and out is where the back of the box
starts in front of the wall. landmarks.py and theatre.py draw it on the town houses (town(...)), the rooms draw it
in their wall (inside(...)), so a door can never look one way outside and another way inside.
"""
from .kit import box
from .materials import material

STYLES = {
    # The post office: blue glass doors in a cream frame, yellow handles.
    "post": dict(width=1.8, height=2.2, leaves=2, frame="f7efdd", leaf="2c5d96", panel="24507f", handle="f0b440",
                 glass=(1.05, 2.0, 0.6), low_panel=(0.25, 0.8, 0.6)),
    # The moto pub: black steel with chrome handles.
    "pub": dict(width=1.8, height=2.2, leaves=2, frame="2d2f33", leaf="1f1e1d", panel="2d2f33", handle="c9ced2",
                glass=(1.05, 2.0, 0.6), low_panel=(0.25, 0.8, 0.6)),
    # The small office of E.T.R.U: one blue door in a cream frame.
    "office": dict(width=0.95, height=2.1, leaves=1, frame="f7efdd", leaf="2c5d96", panel="24507f", handle="f0b440",
                   glass=(1.25, 1.9, 0.55), low_panel=(0.25, 0.9, 0.62)),
    # The theatre: tall wooden doors with warm glass, in gold.
    "theatre": dict(width=1.9, height=2.6, leaves=2, frame="d9a83e", leaf="6b3320", panel="5a2a1a", handle="d9a83e",
                    glass=(1.2, 2.25, 0.52), low_panel=(0.3, 0.95, 0.52), warm=True),
}
FRAME = 0.16
FRAME_THICK, LEAF_THICK = 0.17, 0.07


def parts(style):
    s = STYLES[style]
    w, h, count = s["width"], s["height"], s["leaves"]
    result = [(side * (w + FRAME) / 2, (h + FRAME) / 2, (FRAME, h + FRAME, FRAME_THICK), "frame", 0.0)
              for side in (-1, 1)]
    result.append((0, h + FRAME / 2, (w + 2 * FRAME, FRAME, FRAME_THICK), "frame", 0.0))
    leaf_width = w / count
    for k in range(count):
        middle = -w / 2 + leaf_width * (k + 0.5)
        result.append((middle, h / 2, (leaf_width - 0.012, h - 0.006, LEAF_THICK), "leaf", 0.0))
        low, high, wide = s["glass"]
        result.append((middle, (low + high) / 2, (wide, high - low, 0.02), "glass", LEAF_THICK))
        low, high, wide = s["low_panel"]
        result.append((middle, (low + high) / 2, (wide, high - low, 0.02), "panel", LEAF_THICK))
        # The handle: in the middle of a pair of doors, on the far side of a single door.
        across = middle + (leaf_width / 2 - 0.09) * (1 if count == 1 else (1 if k == 0 else -1))
        result.append((across, 1.05, (0.045, 0.42 if count > 1 else 0.2, 0.06), "handle", LEAF_THICK))
    return result


def size(style):
    """The hole in the wall: width and height."""
    return STYLES[style]["width"], STYLES[style]["height"]


def town(face, x, style, colour, glass, glow, up=0.0):
    """On a house of the town. colour, glass and glow are the town's own surfaces."""
    s = STYLES[style]
    surfaces = {"frame": colour(s["frame"]), "leaf": colour(s["leaf"]), "panel": colour(s["panel"]),
                "handle": colour(s["handle"]), "glass": glow() if s.get("warm") else glass()}
    return [face.box(x + across, up + y, dims, surfaces[role], out) for across, y, dims, role, out in parts(style)]


def inside(style, x, wall_z, towards, bright_glass, recess=-0.12):
    """In the wall of a room. wall_z is its inner face and towards (+1 or -1) is the side the room is on.

    The door sits back in the hole of the wall, so only the frame stands out into the room. A wall without a hole
    takes recess 0, and then the door stands on it.
    """
    s = STYLES[style]
    surfaces = {"frame": material(f"Entrance{s['frame']}", s["frame"], 0.35),
                "leaf": material(f"Entrance{s['leaf']}", s["leaf"], 0.4),
                "panel": material(f"Entrance{s['panel']}", s["panel"], 0.4),
                "handle": material(f"EntranceHandle{s['handle']}", s["handle"], 0.25, 0.6),
                "glass": (material("EntranceWarmGlass", "f6e2b6", 0.3, glow="f2d79c", glow_strength=0.8)
                          if s.get("warm") else bright_glass())}
    result = []
    for across, up, (width, height, thick), role, out in parts(style):
        z = wall_z + towards * (recess + out + thick / 2)
        result.append(box((x + across, up, z), (width, height, thick), surfaces[role], 0.004 if thick > 0.03 else 0))
    return result
