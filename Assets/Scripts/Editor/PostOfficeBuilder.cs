using Etru.Mission;
using Etru.Mission.Report;
using Etru.UI;
using Etru.Walking;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>The post office: a hall with a counter, and the toilet behind the door at its end.</summary>
    internal static class PostOfficeBuilder
    {
        public const string ScenePath = "Assets/Scenes/PostOffice.unity";

        private const float HallWidth = 7f;
        private const float HallDepth = 8f;
        private const float HallCentreZ = ToiletRoomBuilder.FrontZ - HallDepth * 0.5f;
        private const float DoorWidth = 0.95f;
        private const float DoorHeight = 2.1f;
        private const float ClerkHeight = 1.8f;

        public static void Build()
        {
            RoomLightBuilder.Build();
            ToiletRoomBuilder.Build(DoorWidth, DoorHeight);
            Transform hall = BuildHall();
            Interactable clerk = BuildClerk(hall);
            SwingDoor door = BuildToiletDoor(hall);

            SceneSystems systems = SceneSystems.Build(MissionScenes.MissionTexts, MissionScenes.CleaningTexts);
            CleaningRig cleaning = CleaningRigBuilder.Build(systems);
            // The mission switches it on when he stands at the toilet.
            cleaning.Root.SetActive(false);

            Walker walker = FirstPersonBuilder.BuildWalker(
                new Vector3(0f, 0f, HallCentreZ - HallDepth * 0.5f + 0.8f), 0f);
            RoomLightBuilder.UseLook(walker.GetComponentInChildren<Camera>());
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
            Transform hall = new GameObject("Hall").transform;
            RoomModelBuilder.PlaceRoom("sala_poste", hall);
            BuildCollision(hall);

            RoomLightBuilder.Lamp(hall, new Vector3(-0.6f, 1.9f, HallCentreZ - 1.6f), 5.5f, 1.6f);
            RoomLightBuilder.Lamp(hall, new Vector3(-0.6f, 1.9f, HallCentreZ + 1.6f), 5.5f, 1.6f);
            RoomLightBuilder.Reflections(hall, new Vector3(0f, RoomModelBuilder.WallHeight * 0.5f, HallCentreZ),
                new Vector3(HallWidth, RoomModelBuilder.WallHeight, HallDepth));

            SceneParts.Sign("SignToilet", hall,
                new Vector3(0f, DoorHeight + 0.32f, ToiletRoomBuilder.FrontZ - 0.06f), 0f, new Vector2(0.7f, 0.35f));
            SceneParts.Sign("SignPost", hall,
                new Vector3(HallWidth * 0.5f - 0.06f, 2.12f, HallCentreZ), 90f, new Vector2(2.4f, 0.6f));
            return hall;
        }

        /// <summary>The same places as in Tools/Models/etru_models/post_hall.py.</summary>
        private static void BuildCollision(Transform hall)
        {
            Material material = RoomModelBuilder.WallMaterial;
            var centre = new Vector3(0f, 0f, HallCentreZ);
            var size = new Vector2(HallWidth, HallDepth);
            const float halfWidth = HallWidth * 0.5f;
            const float halfDepth = HallDepth * 0.5f;

            RoomModelBuilder.Hide(SceneParts.Floor("Floor", hall, centre, size, material));
            RoomModelBuilder.Hide(SceneParts.WallX(
                "Wall Entrance", hall, centre + Vector3.back * halfDepth, HallWidth, material));
            RoomModelBuilder.Hide(SceneParts.WallZ(
                "Wall Right", hall, centre + Vector3.right * halfWidth, HallDepth, material));
            RoomModelBuilder.Ceiling(hall, centre, size);
            RoomModelBuilder.WindowWall(hall, -halfWidth, HallCentreZ - halfDepth, ToiletRoomBuilder.FrontZ, _ => { },
                new RoomModelBuilder.Window(-9f, -7.7f, 1f, 2.2f), new RoomModelBuilder.Window(-5.2f, -3.9f, 1f, 2.2f));

            // The wall of the toilet room is narrower than the hall, so the rest is filled up on both sides.
            const float side = (HallWidth - ToiletRoomBuilder.Size) * 0.5f;
            const float sideX = (ToiletRoomBuilder.Size + side) * 0.5f;
            foreach (float x in new[] { -sideX, sideX })
            {
                RoomModelBuilder.Hide(SceneParts.WallX(
                    "Wall End", hall, new Vector3(x, 0f, ToiletRoomBuilder.FrontZ), side, material));
            }

            Transform blockers = SceneParts.Child("Blockers", hall, Vector3.zero).transform;
            for (int i = -1; i <= 1; i++)
            {
                RoomModelBuilder.Blocker("Queue Post", blockers,
                    new Vector3(0.95f, 0.45f, HallCentreZ + i * 1.5f), new Vector3(0.2f, 0.9f, 0.2f));
            }

            RoomModelBuilder.Blocker("Rope", blockers,
                new Vector3(0.95f, 0.7f, HallCentreZ), new Vector3(0.05f, 0.3f, 3f));
            RoomModelBuilder.Blocker("Bench", blockers,
                new Vector3(-3f, 0.24f, HallCentreZ), new Vector3(0.5f, 0.48f, 2.4f));
            RoomModelBuilder.Blocker("Mailbox", blockers,
                new Vector3(-2.35f, 0.6f, -10.16f), new Vector3(0.5f, 1.2f, 0.45f));
            RoomModelBuilder.Blocker("Plant", blockers,
                new Vector3(-3.05f, 0.5f, -2.95f), new Vector3(0.45f, 1f, 0.45f));
            RoomModelBuilder.Blocker("Bin", blockers,
                new Vector3(1.35f, 0.2f, -2.85f), new Vector3(0.32f, 0.4f, 0.32f));
            RoomModelBuilder.Blocker("Counter", blockers,
                new Vector3(2.1f, 0.55f, HallCentreZ), new Vector3(0.56f, 1.1f, 4f));
        }

        /// <summary>The clerk. She stands behind the gap in the glass and looks at the customers.</summary>
        private static Interactable BuildClerk(Transform hall)
        {
            GameObject clerk = SceneParts.Child("Clerk", hall, new Vector3(2.75f, 0f, HallCentreZ - 0.4f));
            Transform model = RoomModelBuilder.Place("salterusa", clerk.transform);
            model.localRotation = Quaternion.Euler(0f, -90f, 0f) * model.localRotation;
            // The model is one unit tall.
            model.localScale *= ClerkHeight;
            RoomModelBuilder.Blocker("Body", clerk.transform,
                new Vector3(0f, ClerkHeight * 0.5f, 0f), new Vector3(0.6f, ClerkHeight, 0.9f));
            // Fills the gap in the glass, so that she can be talked to across the counter.
            RoomModelBuilder.Blocker("Talk Area", clerk.transform,
                new Vector3(-0.65f, 1.4f, 0f), new Vector3(0.5f, 0.7f, 1f));
            return FirstPersonBuilder.MakeInteractable(clerk, "use.clerk", isAvailable: true);
        }

        private static SwingDoor BuildToiletDoor(Transform hall)
        {
            GameObject hinge = SceneParts.Child("Toilet Door", hall,
                new Vector3(-DoorWidth * 0.5f, 0f, ToiletRoomBuilder.FrontZ), typeof(SwingDoor));
            // The model has its origin at the hinge. From the inside it is a part of the wall.
            RoomModelBuilder.Place("vrata", hinge.transform);
            ToiletRoomBuilder.MakeSprayable(hinge.transform);

            var door = hinge.GetComponent<SwingDoor>();
            SceneParts.Assign(door,
                ("settings", SceneParts.Load<DoorSettings>("Assets/Data/Walking/DoorSettings.asset")));
            return door;
        }
    }
}
