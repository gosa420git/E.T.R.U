using Etru.Cleaning;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Etru.EditorTools
{
    /// <summary>
    /// The tiled room around a toilet at the origin. Everything in it costs points when it gets wet.
    /// What the player sees is one model; plain boxes behind it stop him and cast the shadows of the walls.
    /// </summary>
    internal static class ToiletRoomBuilder
    {
        public const float Size = 3f;
        private const string ModelPath = "Assets/Art/Models/wc_posta.glb";
        private const float WallHeight = 2.6f;
        private const float WallThickness = 0.1f;
        // The room is centred a little in front of the toilet, so its tank is near the back wall.
        private const float CentreZ = -0.95f;

        // The same numbers as in Tools/Models/etru_models/toilet_room.py.
        private static readonly Vector2 WindowZ = new(-1.45f, -0.65f);
        private static readonly Vector2 WindowY = new(1.5f, 2.2f);

        /// <summary>Middle of the front wall, where the door is.</summary>
        public const float FrontZ = CentreZ - Size * 0.5f;

        /// <summary>A door width of zero leaves the front wall closed.</summary>
        public static void Build(float doorWidth, float doorHeight)
        {
            Transform room = new GameObject("Toilet Room").transform;
            BuildCollision(room, doorWidth, doorHeight);
            BuildModel(room);
            RoomLightBuilder.Lamp(room, new Vector3(0f, 2.1f, CentreZ), 3.4f, 1.2f);
            RoomLightBuilder.Reflections(room, new Vector3(0f, WallHeight * 0.5f, CentreZ),
                new Vector3(Size, WallHeight, Size));
        }

        public static void AddTiles(GameObject part) =>
            SceneParts.Assign(part.AddComponent<SpraySurface>(), ("kind", SurfaceKind.Tiles));

        /// <summary>Lets the stream hit every mesh of a model, and counts the hits as misses.</summary>
        public static void MakeSprayable(Transform model)
        {
            foreach (MeshFilter part in model.GetComponentsInChildren<MeshFilter>())
            {
                part.gameObject.AddComponent<MeshCollider>().sharedMesh = part.sharedMesh;
                AddTiles(part.gameObject);
            }
        }

        private static void BuildModel(Transform room)
        {
            var model = (GameObject)PrefabUtility.InstantiatePrefab(SceneParts.Load<GameObject>(ModelPath), room);
            model.name = "Model";
            MakeSprayable(SceneParts.FindDeep(model.transform, "Props"));
            // These two stand out of the flat walls. The boxes below cover the rest of the shell.
            MakeSprayable(SceneParts.FindDeep(model.transform, "Window"));
            MakeSprayable(SceneParts.FindDeep(model.transform, "Door Frame"));

            // The boxes cast the shadows of the walls, and the bright window must not stop the sun.
            foreach (MeshRenderer part in SceneParts.FindDeep(model.transform, "Shell")
                .GetComponentsInChildren<MeshRenderer>())
            {
                part.shadowCastingMode = ShadowCastingMode.Off;
            }
        }

        private static void BuildCollision(Transform room, float doorWidth, float doorHeight)
        {
            // Never seen from the front, because only its shadow is drawn.
            var material = SceneParts.Load<Material>("Assets/Materials/GreyWall.mat");
            const float half = Size * 0.5f;

            AddWall(SceneParts.Floor("Floor", room, new Vector3(0f, 0f, CentreZ), new Vector2(Size, Size), material));
            AddWall(SceneParts.WallX("Wall Back", room, new Vector3(0f, 0f, CentreZ + half), Size, material));
            AddWall(SceneParts.WallZ("Wall Right", room, new Vector3(half, 0f, CentreZ), Size, material));
            AddWall(SceneParts.Primitive(PrimitiveType.Cube, "Ceiling", room,
                new Vector3(0f, WallHeight + WallThickness * 0.5f, CentreZ),
                new Vector3(Size + WallThickness, WallThickness, Size + WallThickness), material));
            foreach (GameObject part in SceneParts.WallWithDoor(
                "Wall Front", room, new Vector3(0f, 0f, FrontZ), Size, doorWidth, doorHeight, material))
            {
                AddWall(part);
            }

            BuildWindowWall(room, -half, material);
        }

        private static void BuildWindowWall(Transform room, float x, Material material)
        {
            void Part(string name, float fromZ, float toZ, float fromY, float toY) =>
                AddWall(SceneParts.Primitive(PrimitiveType.Cube, name, room,
                    new Vector3(x, (fromY + toY) * 0.5f, (fromZ + toZ) * 0.5f),
                    new Vector3(WallThickness, toY - fromY, toZ - fromZ), material));

            const float backZ = CentreZ + Size * 0.5f;
            Part("Wall Left Front", FrontZ, WindowZ.x, 0f, WallHeight);
            Part("Wall Left Back", WindowZ.y, backZ, 0f, WallHeight);
            Part("Wall Left Below", WindowZ.x, WindowZ.y, 0f, WindowY.x);
            Part("Wall Left Above", WindowZ.x, WindowZ.y, WindowY.y, WallHeight);
        }

        private static void AddWall(GameObject part)
        {
            AddTiles(part);
            part.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.ShadowsOnly;
        }
    }
}
