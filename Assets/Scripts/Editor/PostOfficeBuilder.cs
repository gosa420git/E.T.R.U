using Etru.Mission;
using Etru.Mission.Report;
using Etru.UI;
using Etru.Walking;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>Grey-box post office: a hall with counters, and the toilet behind the door at its end.</summary>
    internal static class PostOfficeBuilder
    {
        public const string ScenePath = "Assets/Scenes/PostOffice.unity";

        private const float HallWidth = 7f;
        private const float HallDepth = 8f;
        private const float HallCentreZ = ToiletRoomBuilder.FrontZ - HallDepth * 0.5f;
        private const float DoorWidth = 0.95f;
        private const float DoorHeight = 2.1f;

        public static void Build()
        {
            SceneParts.Sun();
            ToiletRoomBuilder.Build(DoorWidth, DoorHeight);
            Transform hall = BuildHall();
            Interactable clerk = BuildCounter(hall);
            SwingDoor door = BuildToiletDoor(hall);

            SceneSystems systems = SceneSystems.Build(MissionScenes.MissionTexts, MissionScenes.CleaningTexts);
            CleaningRig cleaning = CleaningRigBuilder.Build(systems);
            // The mission switches it on when he stands at the toilet.
            cleaning.Root.SetActive(false);

            Walker walker = FirstPersonBuilder.BuildWalker(
                new Vector3(0f, 0f, HallCentreZ - HallDepth * 0.5f + 0.8f), 0f);
            var missionObject = new GameObject("Post Office Mission");
            FirstPersonPlay play = FirstPersonBuilder.BuildPlay(missionObject, systems, walker);
            var mission = missionObject.AddComponent<PostOfficeMission>();
            SceneParts.Assign(mission,
                ("missionSettings", SceneParts.Load<MissionSettings>("Assets/Data/Mission/MissionSettings.asset")),
                ("reportSettings", SceneParts.Load<ReportSettings>("Assets/Data/Mission/ReportSettings.asset")),
                ("play", play),
                ("input", systems.Input),
                ("pointerLock", systems.PointerLock),
                ("walker", walker),
                ("clerk", clerk),
                ("toiletDoor", FirstPersonBuilder.MakeInteractable(door.gameObject, "use.toiletDoor", isAvailable: true)),
                ("toiletDoorHinge", door),
                ("toilet", FirstPersonBuilder.MakeInteractable(cleaning.Toilet, "use.toilet", isAvailable: false)),
                ("arrival", FirstPersonBuilder.Dialogue("PostArrival")),
                ("clerkTalk", FirstPersonBuilder.Dialogue("PostClerk")),
                ("cleaningRoot", cleaning.Root),
                ("cleaningHud", cleaning.Hud),
                ("session", cleaning.Session),
                ("cleaningPlace", cleaning.Player),
                ("cleaningView", cleaning.View));

            FirstPersonBuilder.BuildHud(play, systems, "post.start");
            SceneParts.Hud<InspectionReportView>("Inspection Report", null, "Assets/UI/InspectionReport.uxml", 2,
                ("mission", mission), ("input", systems.Input), ("localizer", systems.Localizer));
        }

        private static Transform BuildHall()
        {
            var walls = SceneParts.Load<Material>("Assets/Materials/GreyWall.mat");
            var ceiling = SceneParts.Load<Material>("Assets/Materials/Ceiling.mat");
            Transform hall = new GameObject("Hall").transform;
            var centre = new Vector3(0f, 0f, HallCentreZ);
            const float half = HallWidth * 0.5f;

            SceneParts.Floor("Floor", hall, centre, new Vector2(HallWidth, HallDepth),
                SceneParts.Load<Material>("Assets/Materials/HallFloor.mat"));
            SceneParts.Ceiling(hall, centre, new Vector2(HallWidth, HallDepth), ceiling);
            SceneParts.Ceiling(hall, new Vector3(0f, 0f, ToiletRoomBuilder.FrontZ + ToiletRoomBuilder.Size * 0.5f),
                new Vector2(ToiletRoomBuilder.Size, ToiletRoomBuilder.Size), ceiling);
            SceneParts.WallX("Wall Entrance", hall, centre + Vector3.back * (HallDepth * 0.5f), HallWidth, walls);
            SceneParts.WallZ("Wall Left", hall, centre + Vector3.left * half, HallDepth, walls);
            SceneParts.WallZ("Wall Right", hall, centre + Vector3.right * half, HallDepth, walls);

            // The wall of the toilet room is narrower than the hall, so the rest is filled up on both sides.
            const float side = (HallWidth - ToiletRoomBuilder.Size) * 0.5f;
            const float sideX = (ToiletRoomBuilder.Size + side) * 0.5f;
            SceneParts.WallX("Wall End Left", hall, new Vector3(-sideX, 0f, ToiletRoomBuilder.FrontZ), side, walls);
            SceneParts.WallX("Wall End Right", hall, new Vector3(sideX, 0f, ToiletRoomBuilder.FrontZ), side, walls);

            SceneParts.Sign("SignToilet", hall,
                new Vector3(0f, DoorHeight + 0.24f, ToiletRoomBuilder.FrontZ - 0.06f), 0f, new Vector2(0.7f, 0.35f));
            SceneParts.Sign("SignPost", hall,
                new Vector3(half - 0.06f, 2.1f, HallCentreZ), 90f, new Vector2(2.4f, 0.6f));

            BuildQueue(hall);
            return hall;
        }

        /// <summary>Posts that keep people in line. Nobody is in line today.</summary>
        private static void BuildQueue(Transform hall)
        {
            var metal = SceneParts.Load<Material>("Assets/Materials/DarkMetal.mat");
            var red = SceneParts.Load<Material>("Assets/Materials/PhoneRed.mat");
            for (int i = 0; i < 3; i++)
            {
                float z = HallCentreZ - 1.5f + i * 1.5f;
                SceneParts.Primitive(PrimitiveType.Cylinder, "Post", hall,
                    new Vector3(0.95f, 0.45f, z), new Vector3(0.08f, 0.45f, 0.08f), metal);
                if (i > 0)
                {
                    SceneParts.Primitive(PrimitiveType.Cube, "Rope", hall,
                        new Vector3(0.95f, 0.82f, z - 0.75f), new Vector3(0.03f, 0.05f, 1.42f), red);
                }
            }

            SceneParts.Primitive(PrimitiveType.Cube, "Bench", hall,
                new Vector3(-3f, 0.24f, HallCentreZ), new Vector3(0.5f, 0.48f, 2.4f),
                SceneParts.Load<Material>("Assets/Materials/Wood.mat"));
        }

        /// <summary>The counter with a placeholder for the clerk.</summary>
        private static Interactable BuildCounter(Transform hall)
        {
            SceneParts.Primitive(PrimitiveType.Cube, "Counter", hall,
                new Vector3(2.1f, 0.55f, HallCentreZ), new Vector3(0.5f, 1.1f, 4f),
                SceneParts.Load<Material>("Assets/Materials/Wood.mat"));

            GameObject clerk = SceneParts.Child("Clerk", hall, new Vector3(2.8f, 0f, HallCentreZ - 0.4f));
            SceneParts.Primitive(PrimitiveType.Capsule, "Body", clerk.transform,
                new Vector3(0f, 0.8f, 0f), new Vector3(0.45f, 0.75f, 0.45f),
                SceneParts.Load<Material>("Assets/Materials/DoorBlue.mat"));
            SceneParts.Primitive(PrimitiveType.Sphere, "Head", clerk.transform,
                new Vector3(0f, 1.65f, 0f), Vector3.one * 0.28f,
                SceneParts.Load<Material>("Assets/Materials/Skin.mat"));
            return FirstPersonBuilder.MakeInteractable(clerk, "use.clerk", isAvailable: true);
        }

        private static SwingDoor BuildToiletDoor(Transform hall)
        {
            GameObject hinge = SceneParts.Child("Toilet Door", hall,
                new Vector3(-DoorWidth * 0.5f, 0f, ToiletRoomBuilder.FrontZ), typeof(SwingDoor));
            GameObject leaf = SceneParts.Primitive(PrimitiveType.Cube, "Leaf", hinge.transform,
                new Vector3(DoorWidth * 0.5f, DoorHeight * 0.5f, 0f), new Vector3(DoorWidth, DoorHeight, 0.05f),
                SceneParts.Load<Material>("Assets/Materials/DoorBlue.mat"));
            // From the inside it is a part of the wall.
            ToiletRoomBuilder.AddTiles(leaf);
            SceneParts.Primitive(PrimitiveType.Sphere, "Handle", hinge.transform,
                new Vector3(DoorWidth - 0.1f, 1f, -0.05f), Vector3.one * 0.07f,
                SceneParts.Load<Material>("Assets/Materials/DarkMetal.mat"));

            var door = hinge.GetComponent<SwingDoor>();
            SceneParts.Assign(door,
                ("settings", SceneParts.Load<DoorSettings>("Assets/Data/Walking/DoorSettings.asset")));
            return door;
        }
    }
}
