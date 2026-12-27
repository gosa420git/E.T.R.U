"""Shapes that every model is put together from.

Positions and sizes are given in Unity's axes (x right, y up, z forward, metres),
so the numbers here are the same ones that the scene builders use.
"""
import math

import bmesh
import bpy
from mathutils import Matrix, Vector


def to_blender(point):
    """The glTF importer of Unity turns the result back into the given Unity point."""
    x, y, z = point
    return Vector((-x, -z, y))


def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def group(name, position=(0, 0, 0)):
    """An empty parent. Its origin becomes the pivot in Unity."""
    empty = bpy.data.objects.new(name, None)
    empty.location = to_blender(position)
    bpy.context.collection.objects.link(empty)
    return empty


def join(name, parts, pivot=(0, 0, 0)):
    """Merges parts into one object, so one prop is one renderer."""
    bpy.ops.object.select_all(action="DESELECT")
    for part in parts:
        part.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]
    bpy.ops.object.join()
    result = bpy.context.view_layer.objects.active
    result.name = result.data.name = name
    offset = to_blender(pivot)
    result.data.transform(Matrix.Translation(-offset))
    result.location = offset
    return result


def box(position, size, material, bevel=0.01, segments=3, turn=0.0, tilt=0.0, roll=0.0):
    """A box with rounded edges.

    turn, tilt and roll are degrees around the Unity axes y, x and z.
    """
    mesh = bmesh.new()
    bmesh.ops.create_cube(mesh, size=1)
    bmesh.ops.scale(mesh, vec=(size[0], size[2], size[1]), verts=mesh.verts)
    if bevel > 0:
        width = min(bevel, min(size) * 0.49)
        bmesh.ops.bevel(mesh, geom=mesh.edges, offset=width, segments=segments, profile=0.5, affect="EDGES")
    return _finish(mesh, position, material, turn, tilt, roll)


def lathe(position, profile, material, steps=28, scale=(1, 1), turn=0.0, tilt=0.0, roll=0.0):
    """Spins a list of (radius, height) points around the up axis. scale squashes it along x and z."""
    mesh = bmesh.new()
    rings = []
    for radius, height in profile:
        if radius < 1e-5:
            rings.append([mesh.verts.new((0, 0, height))])
            continue
        rings.append([
            mesh.verts.new((radius * scale[0] * math.cos(a), radius * scale[1] * math.sin(a), height))
            for a in (math.tau * i / steps for i in range(steps))])
    for low, high in zip(rings, rings[1:]):
        for i in range(steps):
            j = (i + 1) % steps
            corners = [low[i % len(low)], low[j % len(low)], high[j % len(high)], high[i % len(high)]]
            unique = list(dict.fromkeys(corners))
            if len(unique) > 2:
                mesh.faces.new(unique)
    return _finish(mesh, position, material, turn, tilt, roll)


def rounded(radius, height, edge=0.01, steps=3):
    """Profile of a closed cylinder with soft edges."""
    points = [(0, 0)]
    for i in range(steps + 1):
        a = math.pi / 2 * i / steps
        points.append((radius - edge + edge * math.sin(a), edge - edge * math.cos(a)))
    for i in range(steps + 1):
        a = math.pi / 2 * i / steps
        points.append((radius - edge + edge * math.cos(a), height - edge + edge * math.sin(a)))
    points.append((0, height))
    return points


def ball(position, radii, material, steps=24):
    """An ellipsoid with the given half sizes."""
    rings = steps // 2
    profile = [(math.sin(math.pi * i / rings), -math.cos(math.pi * i / rings)) for i in range(rings + 1)]
    profile[0], profile[-1] = (0, -1), (0, 1)
    points = [(r, h * radii[1]) for r, h in profile]
    return lathe(position, points, material, steps, scale=(radii[0], radii[2]))


def tube(points, radius, material, sides=10, smooth=6, closed=False):
    """A pipe through the given points, with rounded bends."""
    path = [to_blender(p) for p in points]
    if smooth > 0 and len(path) > 2:
        path = _rounded_path(path, smooth, closed)
    curve = bpy.data.curves.new("tube", "CURVE")
    curve.dimensions = "3D"
    curve.bevel_depth = radius
    curve.bevel_resolution = max(1, sides // 4)
    curve.use_fill_caps = not closed
    spline = curve.splines.new("POLY")
    spline.points.add(len(path) - 1)
    spline.use_cyclic_u = closed
    for target, point in zip(spline.points, path):
        target.co = (*point, 1)
    holder = bpy.data.objects.new("tube", curve)
    bpy.context.collection.objects.link(holder)
    mesh = bpy.data.meshes.new_from_object(holder.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    bpy.data.objects.remove(holder)
    mesh.materials.clear()
    mesh.materials.append(material)
    return _link(mesh)


def _rounded_path(path, smooth, closed, reach=0.45):
    result = [] if closed else [path[0]]
    count = len(path)
    for i in range(count) if closed else range(1, count - 1):
        before, corner, after = path[i - 1], path[i], path[(i + 1) % count]
        start = corner.lerp(before, reach)
        end = corner.lerp(after, reach)
        for step in range(smooth + 1):
            t = step / smooth
            result.append(start.lerp(corner, t).lerp(corner.lerp(end, t), t))
    if not closed:
        result.append(path[-1])
    return result


def panel(corner, across, up, material, cell=0.1, holes=(), texture_origin=None):
    """A flat wall or floor piece, cut into cells so that the baked light has enough points.

    corner, across and up span the rectangle. The visible side is the one that sees `across` go to
    the right and `up` go up. holes are (across0, across1, up0, up1) in metres.
    The texture repeats once per metre and starts at texture_origin.
    """
    corner, across, up = Vector(corner), Vector(across), Vector(up)
    width, height = across.length, up.length
    across_unit, up_unit = across.normalized(), up.normalized()
    columns = _stops(width, cell, [edge for hole in holes for edge in hole[:2]])
    rows = _stops(height, cell, [edge for hole in holes for edge in hole[2:]])
    origin = Vector(texture_origin or (0, 0, 0))
    shift = ((corner - origin).dot(across_unit), (corner - origin).dot(up_unit))

    mesh = bmesh.new()
    uv = mesh.loops.layers.uv.new("UVMap")
    grid = {}

    def vertex(i, j):
        if (i, j) not in grid:
            grid[i, j] = mesh.verts.new(to_blender(corner + across_unit * columns[i] + up_unit * rows[j]))
        return grid[i, j]

    for i in range(len(columns) - 1):
        for j in range(len(rows) - 1):
            middle = ((columns[i] + columns[i + 1]) / 2, (rows[j] + rows[j + 1]) / 2)
            if any(h[0] < middle[0] < h[1] and h[2] < middle[1] < h[3] for h in holes):
                continue
            cells = [(i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1)]
            face = mesh.faces.new([vertex(*c) for c in cells])
            for loop, (a, b) in zip(face.loops, cells):
                loop[uv].uv = (columns[a] + shift[0], rows[b] + shift[1])
    result = _finish(mesh, (0, 0, 0), material, smooth=False, unwrap=False, recalculate=False)
    return result


def _stops(length, cell, edges):
    stops = {0.0, length, *(e for e in edges if 0 < e < length)}
    ordered = sorted(stops)
    result = [0.0]
    for low, high in zip(ordered, ordered[1:]):
        parts = max(1, round((high - low) / cell))
        result += [low + (high - low) * k / parts for k in range(1, parts + 1)]
    return result


def _finish(mesh, position, material, turn=0.0, tilt=0.0, roll=0.0,
            smooth=True, unwrap=True, recalculate=True):
    if recalculate:
        bmesh.ops.recalc_face_normals(mesh, faces=mesh.faces)
    data = bpy.data.meshes.new("part")
    mesh.to_mesh(data)
    mesh.free()
    # Unity turns the other way around, because its axes are left-handed.
    rotation = (Matrix.Rotation(math.radians(-turn), 4, "Z")
                @ Matrix.Rotation(math.radians(tilt), 4, "X")
                @ Matrix.Rotation(math.radians(roll), 4, "Y"))
    data.transform(Matrix.Translation(to_blender(position)) @ rotation)
    data.materials.append(material)
    if smooth:
        data.shade_smooth()
        data.set_sharp_from_angle(angle=math.radians(50))
    if unwrap:
        box_project(data)
    return _link(data)


def box_project(data):
    """Texture coordinates in metres, taken from the side that each face looks at."""
    layer = data.uv_layers.get("UVMap") or data.uv_layers.new(name="UVMap")
    for polygon in data.polygons:
        axis = max(range(3), key=lambda k: abs(polygon.normal[k]))
        u, v = ((1, 2), (0, 2), (0, 1))[axis]
        for index in polygon.loop_indices:
            point = data.vertices[data.loops[index].vertex_index].co
            layer.data[index].uv = (point[u], point[v])


def _link(data):
    result = bpy.data.objects.new("part", data)
    bpy.context.collection.objects.link(result)
    return result
