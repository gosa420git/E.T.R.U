"""A low-poly cartoon cruiser, for the moto pub: one on display inside, a row parked in front of it.

The bike is built with its front towards +z, its middle between the wheels at the origin and its tyres on y = 0.
`motorcycle` turns it and moves it into place, so every bike is one object.
"""
import math

from mathutils import Matrix

from .kit import ball, box, join, lathe, rounded, to_blender, tube

WHEEL = 0.34  # Radius of a tyre. The wheels stand this high.
REAR_Z, FRONT_Z = -0.74, 0.84
LENGTH, WIDTH, HEIGHT = 2.3, 0.9, 1.25  # Its size with the handlebar, for the colliders.


class Look:
    """The surfaces of one bike: real materials inside a room, plain town colours outside."""

    def __init__(self, frame, tank, chrome, tyre, seat, lamp, tail, engine):
        self.frame, self.tank, self.chrome, self.tyre = frame, tank, chrome, tyre
        self.seat, self.lamp, self.tail, self.engine = seat, lamp, tail, engine


def motorcycle(position, turn, look, name="Motorcycle", lean=0.0):
    """position is where the middle between its tyres touches the ground. lean tips it onto its side stand."""
    parts = []
    for z in (REAR_Z, FRONT_Z):
        parts += _wheel(z, look)
    parts += _frame(look)
    parts += _engine(look)
    parts += _body(look)
    parts += _front(look)
    bike = join(name, parts)
    # Unity turns the other way around, because its axes are left-handed (as kit._finish does).
    bike.data.transform(Matrix.Translation(to_blender(position)) @ Matrix.Rotation(math.radians(-turn), 4, "Z")
                        @ Matrix.Rotation(math.radians(lean), 4, "Y"))
    return bike


def _wheel(z, look):
    """A fat tyre round a chrome rim with five spokes. The axle runs along x."""
    ring = [(0.27 + 0.075 * math.cos(a), 0.075 * math.sin(a)) for a in (math.tau * k / 10 for k in range(11))]
    parts = [lathe((0, WHEEL, z), ring, look.tyre, 26, roll=90),
             lathe((0, WHEEL, z), [(0, -0.035), (0.21, -0.035), (0.22, 0), (0.21, 0.035), (0, 0.035)],
                   look.chrome, 22, roll=90),
             lathe((0, WHEEL, z), rounded(0.06, 0.16, 0.02, 2), look.frame, 14, roll=90)]
    for k in range(5):
        parts.append(box((0, WHEEL, z), (0.05, 0.4, 0.035), look.frame, 0.008, 1, tilt=k * 36))
    return parts


def _frame(look):
    rear, neck = (0, WHEEL, REAR_Z), (0, 0.98, 0.52)
    return [
        tube([rear, (0, 0.56, -0.34), (0, 0.64, 0.18), neck], 0.035, look.frame, 8, 4),
        tube([rear, (0, 0.24, -0.1), (0, 0.24, 0.32), neck], 0.035, look.frame, 8, 4),
        # The rear fender, a fat curve over the back tyre.
        tube([(0, WHEEL + 0.38 * math.sin(a), REAR_Z - 0.38 * math.cos(a)) for a in
              (math.radians(d) for d in (20, 60, 100, 140, 175))], 0.075, look.tank, 10, 3),
        box((0, 0.66, -1.08), (0.14, 0.07, 0.04), look.tail, 0.01),
        # Two small black bags hang on the sides, as on every touring bike.
        *(box((side * 0.2, 0.55, -0.82), (0.12, 0.26, 0.4), look.seat, 0.04, 2) for side in (-1, 1)),
    ]


def _engine(look):
    """A V-twin with fins, under the tank, and two chrome pipes along the right side."""
    parts = [box((0, 0.36, 0.06), (0.3, 0.26, 0.38), look.engine, 0.04, 2),
             lathe((-0.17, 0.36, 0.06), rounded(0.12, 0.05, 0.02, 2), look.chrome, 16, roll=90)]
    for tilt, z in ((-28, -0.06), (28, 0.18)):
        parts.append(lathe((0, 0.44, z), rounded(0.085, 0.3, 0.02, 2), look.engine, 14, tilt=tilt))
        for k in range(3):
            # Fins round each cylinder.
            dy, dz = 0.1 + k * 0.08, math.sin(math.radians(tilt)) * (0.1 + k * 0.08)
            parts.append(lathe((0, 0.44 + dy * math.cos(math.radians(tilt)), z + dz),
                               rounded(0.11, 0.018, 0.006, 1), look.chrome, 14, tilt=tilt))
    for k, (y, side) in enumerate(((0.3, 0.16), (0.42, 0.19))):
        parts.append(tube([(side - 0.04, y + 0.12, 0.1 - k * 0.2), (side, y, -0.15), (side + 0.03, y, -0.95),
                           (side + 0.03, y + 0.03, -1.12)], 0.035, look.chrome, 8, 3))
    return parts


def _body(look):
    return [
        ball((0, 0.83, 0.28), (0.17, 0.13, 0.3), look.tank, 18),
        box((0, 0.94, 0.3), (0.06, 0.02, 0.18), look.chrome, 0.008),
        ball((0, 0.69, -0.2), (0.17, 0.065, 0.32), look.seat, 16),
        ball((0, 0.76, -0.47), (0.12, 0.08, 0.08), look.seat, 12),
        # The side stand on the left.
        tube([(-0.12, 0.3, -0.05), (-0.3, 0.0, -0.16)], 0.018, look.chrome, 6, 0),
    ]


def _front(look):
    parts = []
    for side in (-1, 1):
        parts.append(tube([(side * 0.09, 1.02, 0.56), (side * 0.09, WHEEL, FRONT_Z)], 0.03, look.chrome, 8, 0))
        parts.append(tube([(side * 0.22, 1.16, 0.42), (side * 0.25, 1.32, 0.36)], 0.008, look.chrome, 4, 0))
        parts.append(ball((side * 0.25, 1.33, 0.36), (0.045, 0.03, 0.015), look.chrome, 8))
    parts.append(tube([(-0.38, 1.22, 0.42), (-0.16, 1.1, 0.56), (0.16, 1.1, 0.56), (0.38, 1.22, 0.42)],
                      0.018, look.chrome, 8, 4))
    for side in (-1, 1):
        parts.append(tube([(side * 0.3, 1.18, 0.46), (side * 0.4, 1.23, 0.41)], 0.026, look.seat, 8, 0))
    # The front fender and the round lamp.
    parts.append(tube([(0, WHEEL + 0.37 * math.sin(a), FRONT_Z - 0.37 * math.cos(a)) for a in
                       (math.radians(d) for d in (60, 90, 125, 155))], 0.065, look.tank, 10, 3))
    parts.append(lathe((0, 0.96, 0.66), [(0, -0.07), (0.1, -0.06), (0.11, 0.0), (0.1, 0.03), (0, 0.03)],
                       look.chrome, 18, tilt=90))
    parts.append(lathe((0, 0.96, 0.69), [(0, 0), (0.09, 0), (0, 0.01)], look.lamp, 18, tilt=90))
    return parts
