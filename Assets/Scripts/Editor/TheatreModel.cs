using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>
    /// The numbers of the theatre models (Tools/Models/etru_models/theatre*.py), so the scenes put colliders,
    /// people and lights where the models have their walls, seats and stage.
    /// </summary>
    internal static class TheatreModel
    {
        /// <summary>The theatre from outside, as the city shows it. Its part in pozoriste.glb.</summary>
        public const string OutsideFile = "pozoriste";
        public const string OutsidePart = "Theatre";
        public static readonly Vector3 OutsideSize = new(22f, 11f, 18f);
        /// <summary>The sign on the frieze over the columns.</summary>
        public static readonly Vector3 FriezeSign = new(0f, 7.75f, -0.17f);
        public static readonly Vector2 FriezeSignSize = new(8.2f, 0.82f);
        /// <summary>
        /// What Gordan uses to go in: the foot of the steps, just in front of the block that stops him, like the
        /// doors of the other buildings.
        /// </summary>
        public static readonly Vector3 Entrance = new(0f, 1.6f, -0.12f);

        /// <summary>The foyer and the hall, with the toilet at the origin. Their file is pozoriste_sala.glb.</summary>
        public const string InsideFile = "pozoriste_sala";
        public const string ToiletFile = "wc_pozoriste";

        public const float FoyerLeft = -4f;
        public const float FoyerRight = 1.6f;
        public const float FoyerFront = -10.45f;
        public const float FoyerBack = -2.45f;
        public const float FoyerTop = 3.4f;
        public const float HallLeft = 1.7f;
        public const float HallRight = 19.6f;
        public const float HallFront = -10.45f;
        public const float HallBack = 4.55f;
        public const float HallTop = 6.5f;

        /// <summary>The doorway from the foyer into the hall: from and to along Z.</summary>
        public const float HallDoorFromZ = -7.2f;
        public const float HallDoorToZ = -5.6f;
        public const float StreetDoorX = -1.8f;

        public const float StageFront = 14.6f;
        public const float StageHeight = 0.9f;

        /// <summary>Rows of seats from the back to the front (X), and the seats in each row (Z).</summary>
        public static readonly float[] Rows = { 5f, 6f, 7f, 8f, 9f, 10f, 11f, 12f, 13f };
        public static readonly float[] Seats = BuildSeats();

        public static readonly Vector2[] Chandeliers = { new(7.5f, -5.6f), new(7.5f, 0.6f) };
        public static readonly Vector2 FoyerLamp = new(-1.2f, -6.4f);

        /// <summary>
        /// The papers in the poster frames: the play of tonight in the toilet and on the left in the foyer, the next
        /// play on the right in the foyer. Each is (middle, size); the picture faces -Z, into the room.
        /// </summary>
        public static readonly (Vector3 middle, Vector2 size) ToiletPoster = (new(-0.9f, 1.95f, 0.455f), new(0.48f, 0.7f));
        public static readonly (Vector3 middle, Vector2 size)[] FoyerPosters =
        {
            (new(-3.0f, 1.95f, FoyerBack - 0.06f), new(0.7f, 1.05f)),
            (new(-1.8f, 1.95f, FoyerBack - 0.06f), new(0.7f, 1.05f))
        };

        public static readonly Vector3 CloakroomCentre = new(-3.15f, 0.55f, -7.4f);
        public static readonly Vector3 CloakroomSize = new(1.7f, 1.1f, 2.8f);
        public static readonly Vector3 BustCentre = new(-3.3f, 0.8f, -3.2f);
        /// <summary>Right of the street door and its carpet, so it covers neither (theatre_hall.py, SOFA_X).</summary>
        public static readonly Vector3 SofaCentre = new(0.78f, 0.45f, FoyerFront + 0.45f);

        private static float[] BuildSeats()
        {
            var seats = new float[22];
            for (int k = 0; k < 10; k++)
            {
                seats[k] = -9.4f + k * 0.58f;
            }

            for (int k = 0; k < 12; k++)
            {
                seats[10 + k] = -2.9f + k * 0.58f;
            }

            return seats;
        }
    }
}
