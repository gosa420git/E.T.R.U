using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>
    /// How a toilet is found when a level starts: which stains lie where, and which assets hold the numbers of
    /// the job (time limit, points, how crusty the stains are, whether the lid and the seat are down).
    /// </summary>
    internal sealed class ToiletJob
    {
        /// <summary>One stain on the bowl. The toilet stands at the origin and faces -Z.</summary>
        public readonly struct StainSpot
        {
            // The stain is projected down onto the bowl from this height.
            private const float Above = 0.6f;

            public readonly string Name;
            public readonly Vector3 Position;
            public readonly float Turn;
            public readonly Vector2 Size;
            public readonly float Seed;

            /// <param name="size">Width (X) and length (Z) in metres.</param>
            public StainSpot(string name, float x, float z, float turn, Vector2 size, float seed)
            {
                Name = name;
                Position = new Vector3(x, Above, z);
                Turn = turn;
                Size = size;
                Seed = seed;
            }
        }

        public readonly string RulesPath;
        public readonly string StainSettingsPath;
        public readonly string ToiletSettingsPath;
        public readonly StainSpot[] Stains;

        private ToiletJob(string rules, string stainSettings, string toiletSettings, params StainSpot[] stains)
        {
            RulesPath = Path(rules);
            StainSettingsPath = Path(stainSettings);
            ToiletSettingsPath = Path(toiletSettings);
            Stains = stains;
        }

        /// <summary>The first job: three fresh stains.</summary>
        public static readonly ToiletJob PostOffice = new("CleaningRules", "FreshStain", "ToiletSettings",
            new StainSpot("Skid Mark Front", 0.015f, -0.27f, 8f, new Vector2(0.1f, 0.2f), 1f),
            new StainSpot("Skid Mark Back", -0.02f, 0.005f, -12f, new Vector2(0.1f, 0.13f), 5f),
            new StainSpot("Spot Side", 0.115f, -0.13f, 0f, new Vector2(0.08f, 0.11f), 9f));

        /// <summary>
        /// The boss never cleans: more stains, and they had all night to dry. He never closes the lid either,
        /// and he always leaves the seat down.
        /// His mess is darker and takes about a third more stream to wash off (BossStain): the boss fight.
        /// </summary>
        public static readonly ToiletJob Boss = new("BossToiletRules", "BossStain", "BossToiletSettings",
            new StainSpot("Skid Mark Front", 0.015f, -0.27f, 8f, new Vector2(0.1f, 0.2f), 2f),
            new StainSpot("Skid Mark Back", -0.02f, 0.005f, -12f, new Vector2(0.1f, 0.13f), 6f),
            new StainSpot("Spot Right", 0.115f, -0.13f, 0f, new Vector2(0.08f, 0.11f), 10f),
            new StainSpot("Spot Left", -0.11f, -0.15f, 6f, new Vector2(0.07f, 0.1f), 13f),
            new StainSpot("Splash Back", 0.08f, -0.03f, -20f, new Vector2(0.06f, 0.08f), 17f));

        /// <summary>
        /// The women's toilet on the raft: four fresh stains and a time limit. When the time is up the job goes on,
        /// but a woman comes in (RaftToiletRules).
        /// </summary>
        public static readonly ToiletJob Raft = new("RaftToiletRules", "FreshStain", "ToiletSettings",
            new StainSpot("Skid Mark Front", -0.01f, -0.26f, -6f, new Vector2(0.1f, 0.19f), 3f),
            new StainSpot("Skid Mark Back", 0.02f, 0.0f, 14f, new Vector2(0.09f, 0.12f), 7f),
            new StainSpot("Spot Left", -0.11f, -0.14f, 4f, new Vector2(0.075f, 0.1f), 11f),
            new StainSpot("Spot Right", 0.105f, -0.08f, -8f, new Vector2(0.07f, 0.09f), 15f));

        /// <summary>
        /// The toilet next to the hall of the theatre: four fresh stains, no time limit, but the audience is listening
        /// (TheatreToiletRules: points for each warning and for being thrown out).
        /// </summary>
        public static readonly ToiletJob Theatre = new("TheatreToiletRules", "FreshStain", "ToiletSettings",
            new StainSpot("Skid Mark Front", 0.0f, -0.25f, 4f, new Vector2(0.1f, 0.2f), 4f),
            new StainSpot("Skid Mark Back", -0.015f, 0.01f, -10f, new Vector2(0.09f, 0.12f), 8f),
            new StainSpot("Spot Left", -0.1f, -0.12f, 10f, new Vector2(0.07f, 0.1f), 12f),
            new StainSpot("Spot Right", 0.11f, -0.16f, -4f, new Vector2(0.075f, 0.1f), 16f));

        private static string Path(string asset) => $"Assets/Data/Cleaning/{asset}.asset";
    }
}
