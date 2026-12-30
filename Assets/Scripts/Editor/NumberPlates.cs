using UnityEngine;
using UnityEngine.Rendering;

namespace Etru.EditorTools
{
    /// <summary>
    /// Serbian number plates from one picture, sign_plates.png (Tools/Textures/signs.py, number_plates). Each plate
    /// is a small quad of its own that shows one cell of the picture; the quad is saved with the scene.
    /// </summary>
    internal static class NumberPlates
    {
        /// <summary>BG 112-WC, the plate of the van. The others are for the walls of the moto pub.</summary>
        public const int Van = 0;
        public const int Count = 8;
        /// <summary>A real plate is 520 by 110 mm.</summary>
        public const float Aspect = 512f / 108f;

        private const string MaterialPath = "Assets/Materials/SignPlates.mat";
        // The cells of the picture, as in signs.py: two columns of 512 x 128 pixels, the plate 108 high, 10 down.
        private const float AtlasSize = 1024f;
        private const float CellWidth = 512f;
        private const float CellHeight = 128f;
        private const float PlateTop = 10f;
        private const float PlateHeight = 108f;

        /// <summary>A plate that looks along -Z of its parent after the turn, like a Unity quad.</summary>
        /// <param name="width">Its width in metres; the height follows from a real plate.</param>
        public static GameObject Place(
            string name, Transform parent, Vector3 position, Quaternion rotation, int index, float width)
        {
            var plate = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            plate.transform.SetParent(parent, false);
            plate.transform.SetLocalPositionAndRotation(position, rotation);
            plate.GetComponent<MeshFilter>().sharedMesh = Quad(index % Count, width, width / Aspect);
            var look = plate.GetComponent<MeshRenderer>();
            look.sharedMaterial = SceneParts.Load<Material>(MaterialPath);
            look.shadowCastingMode = ShadowCastingMode.Off;
            return plate;
        }

        private static Mesh Quad(int index, float width, float height)
        {
            float column = index % 2, row = index / 2;
            float u0 = column * CellWidth / AtlasSize;
            float u1 = (column + 1f) * CellWidth / AtlasSize;
            float v1 = 1f - (row * CellHeight + PlateTop) / AtlasSize;
            float v0 = 1f - (row * CellHeight + PlateTop + PlateHeight) / AtlasSize;
            float x = width * 0.5f, y = height * 0.5f;
            var mesh = new Mesh
            {
                name = $"Number Plate {index}",
                vertices = new[] { new Vector3(-x, -y, 0f), new Vector3(x, -y, 0f), new Vector3(-x, y, 0f), new Vector3(x, y, 0f) },
                uv = new[] { new Vector2(u0, v0), new Vector2(u1, v0), new Vector2(u0, v1), new Vector2(u1, v1) },
                normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back },
                triangles = new[] { 0, 3, 1, 3, 0, 2 }
            };
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
