using Etru.Cleaning;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>The tiled room around a toilet at the origin. Everything in it costs points when it gets wet.</summary>
    internal static class ToiletRoomBuilder
    {
        public const float Size = 3f;
        // The room is centred a little in front of the toilet, so its tank is near the back wall.
        private const float CentreZ = -0.95f;

        /// <summary>Middle of the front wall, where the door is.</summary>
        public const float FrontZ = CentreZ - Size * 0.5f;

        /// <summary>A door width of zero leaves the front wall closed.</summary>
        public static void Build(float doorWidth, float doorHeight)
        {
            var tiles = SceneParts.Load<Material>("Assets/Materials/GreyTiles.mat");
            var walls = SceneParts.Load<Material>("Assets/Materials/GreyWall.mat");
            Transform room = new GameObject("Toilet Room").transform;
            const float half = Size * 0.5f;

            AddTiles(SceneParts.Floor("Floor", room, new Vector3(0f, 0f, CentreZ), new Vector2(Size, Size), tiles));
            AddTiles(SceneParts.WallX("Wall Back", room, new Vector3(0f, 0f, CentreZ + half), Size, walls));
            AddTiles(SceneParts.WallZ("Wall Left", room, new Vector3(-half, 0f, CentreZ), Size, walls));
            AddTiles(SceneParts.WallZ("Wall Right", room, new Vector3(half, 0f, CentreZ), Size, walls));
            foreach (GameObject part in SceneParts.WallWithDoor(
                "Wall Front", room, new Vector3(0f, 0f, FrontZ), Size, doorWidth, doorHeight, walls))
            {
                AddTiles(part);
            }
        }

        public static void AddTiles(GameObject part) =>
            SceneParts.Assign(part.AddComponent<SpraySurface>(), ("kind", SurfaceKind.Tiles));
    }
}
