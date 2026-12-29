using Etru.Cleaning;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>
    /// The tiled room around a toilet at the origin. Everything in it costs points when it gets wet.
    /// Its look comes from one model.
    /// </summary>
    internal static class ToiletRoomBuilder
    {
        public const float Size = 3f;
        // The room is centred a little in front of the toilet, so its tank is near the back wall.
        private const float CentreZ = -0.95f;

        // The same numbers as in Tools/Models/etru_models/toilet_room.py (and raft_toilet.py).
        private static readonly RoomModelBuilder.Window Window = new(-1.45f, -0.65f, 1.5f, 2.2f);

        /// <summary>Middle of the front wall, where the door is.</summary>
        public const float FrontZ = CentreZ - Size * 0.5f;

        /// <summary>A door width of zero leaves the front wall closed.</summary>
        /// <param name="model">The look of the room: wc_posta (post office) or wc_splav (raft). Both have the same walls.</param>
        public static void Build(float doorWidth, float doorHeight, string model = "wc_posta")
        {
            Transform room = new GameObject("Toilet Room").transform;
            BuildCollision(room, doorWidth, doorHeight);
            BuildModel(room, model);
            RoomLightBuilder.Lamp(room, new Vector3(0f, 2.1f, CentreZ), 3.4f, 1.2f);
            RoomLightBuilder.Reflections(room, new Vector3(0f, RoomModelBuilder.WallHeight * 0.5f, CentreZ),
                new Vector3(Size, RoomModelBuilder.WallHeight, Size));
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

        private static void BuildModel(Transform room, string modelName)
        {
            Transform model = RoomModelBuilder.PlaceRoom(modelName, room);
            MakeSprayable(SceneParts.FindDeep(model, "Props"));
            // These two stand out of the flat walls. The boxes below cover the rest of the shell.
            MakeSprayable(SceneParts.FindDeep(model, "Window"));
            MakeSprayable(SceneParts.FindDeep(model, "Door Frame"));
        }

        private static void BuildCollision(Transform room, float doorWidth, float doorHeight)
        {
            Material material = RoomModelBuilder.WallMaterial;
            var centre = new Vector3(0f, 0f, CentreZ);
            var size = new Vector2(Size, Size);
            const float half = Size * 0.5f;

            AddWall(SceneParts.Floor("Floor", room, centre, size, material));
            AddWall(SceneParts.WallX("Wall Back", room, centre + Vector3.forward * half, Size, material));
            AddWall(SceneParts.WallZ("Wall Right", room, centre + Vector3.right * half, Size, material));
            AddTiles(RoomModelBuilder.Ceiling(room, centre, size));
            RoomModelBuilder.WindowWall(room, -half, FrontZ, CentreZ + half, AddTiles, Window);
            foreach (GameObject part in SceneParts.WallWithDoor(
                "Wall Front", room, new Vector3(0f, 0f, FrontZ), Size, doorWidth, doorHeight, material))
            {
                AddWall(part);
            }
        }

        private static void AddWall(GameObject part) => AddTiles(RoomModelBuilder.Hide(part));
    }
}
