using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>
    /// The numbers of the raft model, the same ones as in Tools/Models/etru_models/raft.py. Its origin is the
    /// toilet in the women's cabin, the deck is at height 0 and the gangway goes along -Z to the sea wall.
    /// </summary>
    internal static class RaftModel
    {
        public const string File = "splav";
        public const string Part = "Raft";
        /// <summary>The door of the women's toilet, at the front of the toilet room (ToiletRoomBuilder.FrontZ).</summary>
        public const float ToiletDoorWidth = 0.95f;

        // The deck.
        public const float Left = -7f;
        public const float Right = 7f;
        public const float Front = -13f;
        public const float Back = 1.6f;
        public const float GangwayWidth = 1.4f;

        /// <summary>From the toilet along -Z to the place where the gangway meets the sea wall.</summary>
        public const float GangwayReach = 18f;
        /// <summary>The land behind the sea wall lies this much higher than the deck.</summary>
        public const float GroundHeight = 1.3f;
        /// <summary>The top of the sea wall above the deck.</summary>
        public const float WallTop = 2.3f;
        /// <summary>The water around the raft. The floats reach down to -1.25.</summary>
        public const float WaterHeight = -1.2f;

        /// <summary>The men's cabin next to the women's. It is out of order.</summary>
        public static readonly Vector3 MenCabinCentre = new(3.3f, 1.4f, -0.95f);
        public static readonly Vector3 MenCabinSize = new(3.1f, 2.8f, 3.1f);

        /// <summary>The bar under the striped roof on the left side, and its name board.</summary>
        public static readonly Vector3 BarCentre = new(-4.8f, 0.55f, -7.3f);
        public static readonly Vector3 BarSize = new(0.75f, 1.1f, 4.7f);
        public static readonly Vector3 ShelfCentre = new(-6.55f, 0.6f, -7.3f);
        public static readonly Vector3 ShelfSize = new(0.45f, 1.2f, 4.2f);
        public static readonly Vector3 CoolerCentre = new(-5.4f, 0.45f, -4.65f);
        public static readonly Vector3 CoolerSize = new(0.7f, 0.9f, 0.55f);
        public static readonly Vector3 BarSign = new(-5.3f, 3.05f, -10.24f);
        public static readonly Vector2 BarSignSize = new(2.9f, 0.72f);

        public static readonly Vector2[] Tables = { new(3.9f, -6.6f), new(4.4f, -10.4f), new(-2.6f, -11.6f) };

        /// <summary>The steps from the land up to the sea wall, and the arch over them. Seen from the land.</summary>
        public static readonly Vector3 GateCentre = new(0f, GroundHeight + 1.2f, -19.4f);
        public static readonly Vector3 GateSign = new(0f, GroundHeight + 2.75f, -19.52f);
        public static readonly Vector2 GateSignSize = new(2.1f, 0.52f);
    }
}
