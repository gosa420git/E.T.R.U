using Etru.Mission;
using Etru.Tutorial;
using Etru.UI;
using Etru.Walking;
using UnityEditor;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>
    /// The office: the boss's desk in front of the player, the exit behind him, Gordan's desk in front of the
    /// right window, a phone on each desk and the boss's toilet in the room itself, without walls of its own.
    /// The room is moved so that the toilet stands at the origin, where the cleaning game expects it.
    /// </summary>
    internal static class OfficeBuilder
    {
        public const string ScenePath = "Assets/Scenes/Office.unity";
        public const string BossToiletScenePath = "Assets/Scenes/BossToilet.unity";

        private const float Width = 5f;
        private const float Depth = 5f;
        private const float DeskHeight = 0.76f;
        private const float CabinetX = -2.05f;
        private const float CabinetZ = 1.6f;
        private const float CabinetHeight = 1.1f;
        // Built-in layer "Ignore Raycast": the stream and the eyes pass through, the body does not.
        private const int BodyOnlyLayer = 2;

        /// <summary>Where the toilet stands in the room. The same place as TOILET in office.py.</summary>
        private static readonly Vector3 ToiletSpot = new(1.2f, 0f, 1.95f);

        /// <summary>Things next to the toilet that a careless stream can hit. Names of parts of the model.</summary>
        private static readonly string[] PropsNearToilet = { "Bin", "Boxes", "Chair", "Desk", "Plunger Rack", "Rug" };

        /// <summary>The first morning: both phones ring, and the boss's toilet is clean.</summary>
        public static void Build()
        {
            RoomLightBuilder.Build();
            Transform room = BuildRoom(_ => { });
            Phone[] phones = BuildPhones(room);
            BuildTrophy(room);
            Interactable exit = BuildExit(room);
            // Nobody has used it yet on this morning, but the boss leaves it the same way.
            CleaningRigBuilder.BuildCleanToilet(ToiletJob.Boss);

            SceneSystems systems = SceneSystems.Build(MissionScenes.MissionTexts, MissionScenes.CleaningTexts);
            Walker walker = FirstPersonBuilder.BuildWalker(room.TransformPoint(new Vector3(0f, 0f, -0.9f)), 0f);
            RoomLightBuilder.UseLook(walker.GetComponentInChildren<Camera>());

            var missionObject = new GameObject("Office Mission");
            FirstPersonPlay play = FirstPersonBuilder.BuildPlay(missionObject, systems, walker);
            var mission = missionObject.AddComponent<OfficeMission>();
            SceneParts.Assign(mission,
                ("play", play),
                ("pointerLock", systems.PointerLock),
                ("phones", phones),
                ("exit", exit),
                ("intro", FirstPersonBuilder.Dialogue("OfficeIntro")),
                ("call", FirstPersonBuilder.Dialogue("OfficeCall")));

            MissionHud hud = FirstPersonBuilder.BuildHud(play, systems, "office.start");
            SceneParts.Assign(hud.gameObject.AddComponent<RingLabel>(),
                ("mission", mission), ("localizer", systems.Localizer));
        }

        /// <summary>The morning before the theatre: Gordan comes in and finds the boss's toilet dirty.</summary>
        public static void BuildBossToilet()
        {
            RoomLightBuilder.Build();
            Transform room = BuildRoom(ToiletRoomBuilder.AddTiles);
            Transform props = SceneParts.FindDeep(room, "Props");
            foreach (string prop in PropsNearToilet)
            {
                ToiletRoomBuilder.MakeSprayable(SceneParts.FindDeep(props, prop));
            }

            BuildPhones(room);
            BuildTrophy(room);
            BuildExit(room);

            SceneSystems systems = SceneSystems.Build(
                MissionScenes.MissionTexts, MissionScenes.CleaningTexts, MissionScenes.BossToiletTexts);
            CleaningRig cleaning = CleaningRigBuilder.Build(systems, ToiletJob.Boss);

            // He has just come in through the door.
            Walker walker = FirstPersonBuilder.BuildWalker(room.TransformPoint(new Vector3(0f, 0f, -1.9f)), 0f);
            RoomLightBuilder.UseLook(walker.GetComponentInChildren<Camera>());

            var missionObject = new GameObject("Boss Toilet Mission");
            FirstPersonPlay play = FirstPersonBuilder.BuildPlay(missionObject, systems, walker);
            CleaningJob job = CleaningJobBuilder.Build(missionObject, play, systems, walker, cleaning,
                "report.place.bossToilet", "bossToilet.end", isPaid: false, usesCarriedBladder: true,
                cleaningTips: new[] { Tips.Boss });
            SceneParts.Assign(missionObject.AddComponent<BossToiletMission>(),
                ("play", play),
                ("pointerLock", systems.PointerLock),
                ("job", job),
                ("arrival", FirstPersonBuilder.Dialogue("BossToiletArrival")));

            FirstPersonBuilder.BuildHud(play, systems, "bossToilet.start", cleaning.Session);
        }

        /// <param name="onSurface">Gets each hidden wall, the floor and the ceiling.</param>
        private static Transform BuildRoom(System.Action<GameObject> onSurface)
        {
            Material material = RoomModelBuilder.WallMaterial;
            Transform room = new GameObject("Office").transform;
            room.position = -ToiletSpot;
            var size = new Vector2(Width, Depth);
            RoomModelBuilder.PlaceRoom("kancelarija", room);

            onSurface(RoomModelBuilder.Hide(SceneParts.Floor("Floor", room, Vector3.zero, size, material)));
            onSurface(RoomModelBuilder.Hide(SceneParts.WallX(
                "Wall Back", room, new Vector3(0f, 0f, Depth * 0.5f), Width, material)));
            onSurface(RoomModelBuilder.Hide(SceneParts.WallX(
                "Wall Front", room, new Vector3(0f, 0f, -Depth * 0.5f), Width, material)));
            onSurface(RoomModelBuilder.Ceiling(room, Vector3.zero, size));
            RoomModelBuilder.WindowWall(room, -Width * 0.5f, -Depth * 0.5f, Depth * 0.5f, onSurface,
                new RoomModelBuilder.Window(-1.3f, 0.2f, 1f, 2.2f));
            RoomModelBuilder.WindowWall(room, Width * 0.5f, -Depth * 0.5f, Depth * 0.5f, onSurface,
                new RoomModelBuilder.Window(-1.75f, -0.25f, 1f, 2.2f));
            BuildBlockers(room);

            RoomLightBuilder.Lamp(room, new Vector3(0f, 1.9f, 0.4f), 5f, 1.8f);
            RoomLightBuilder.Reflections(room, Vector3.up * (RoomModelBuilder.WallHeight * 0.5f),
                new Vector3(Width, RoomModelBuilder.WallHeight, Depth));
            SceneParts.Sign("PosterEtru", room, new Vector3(0f, 1.8f, Depth * 0.5f - 0.07f), 0f, new Vector2(0.9f, 1.35f));
            return room;
        }

        /// <summary>
        /// The same places as in Tools/Models/etru_models/office.py. They only stop the body, so the stream
        /// hits the furniture itself and never these rough boxes.
        /// </summary>
        private static void BuildBlockers(Transform room)
        {
            Transform blockers = SceneParts.Child("Blockers", room, Vector3.zero).transform;
            RoomModelBuilder.Blocker("Desk", blockers,
                new Vector3(0f, DeskHeight * 0.5f, 0.85f), new Vector3(1.7f, DeskHeight, 0.8f));
            RoomModelBuilder.Blocker("Chair", blockers, new Vector3(0.05f, 0.5f, 1.65f), new Vector3(0.6f, 1f, 0.6f));
            RoomModelBuilder.Blocker("Cabinet", blockers,
                new Vector3(CabinetX, CabinetHeight * 0.5f, CabinetZ), new Vector3(0.62f, CabinetHeight, 0.9f));
            RoomModelBuilder.Blocker("Coat Rack", blockers, new Vector3(-2.05f, 0.9f, -2.05f), new Vector3(0.45f, 1.8f, 0.45f));
            RoomModelBuilder.Blocker("Water Cooler", blockers, new Vector3(2.2f, 0.65f, -2.15f), new Vector3(0.42f, 1.3f, 0.4f));
            RoomModelBuilder.Blocker("Gordan Desk", blockers,
                new Vector3(1.35f, DeskHeight * 0.5f, -1f), new Vector3(0.7f, DeskHeight, 1.4f));
            RoomModelBuilder.Blocker("Gordan Chair", blockers, new Vector3(2f, 0.5f, -1f), new Vector3(0.6f, 1f, 0.6f));
            RoomModelBuilder.Blocker("Boxes", blockers, new Vector3(2.1f, 0.3f, 2.08f), new Vector3(0.56f, 0.6f, 0.46f));
            RoomModelBuilder.Blocker("Bin", blockers, new Vector3(0.65f, 0.2f, 2.15f), new Vector3(0.32f, 0.4f, 0.32f));
            RoomModelBuilder.Blocker("Toilet", blockers,
                ToiletSpot + new Vector3(0f, 0.5f, -0.03f), new Vector3(0.56f, 1f, 0.93f));

            foreach (Transform blocker in blockers)
            {
                blocker.gameObject.layer = BodyOnlyLayer;
            }
        }

        /// <summary>One phone on the boss's desk and one on Gordan's, turned towards the chair at that desk.</summary>
        private static Phone[] BuildPhones(Transform room) => new[]
        {
            BuildPhone(room, "Boss Phone", new Vector3(0.3f, DeskHeight, 0.73f), 0f),
            BuildPhone(room, "Gordan Phone", new Vector3(1.4f, DeskHeight, -1.38f), -90f)
        };

        private static Phone BuildPhone(Transform room, string name, Vector3 position, float turn)
        {
            GameObject phone = SceneParts.Child(name, room,
                position, typeof(Interactable), typeof(Phone), typeof(BoxCollider));
            phone.transform.localRotation = Quaternion.Euler(0f, turn, 0f);
            var body = phone.GetComponent<BoxCollider>();
            body.center = new Vector3(0f, 0.09f, 0f);
            body.size = new Vector3(0.3f, 0.18f, 0.24f);
            Transform model = RoomModelBuilder.Place("telefon", phone.transform);

            SceneParts.Assign(phone.GetComponent<Interactable>(), ("promptKey", "use.phone"));
            var result = phone.GetComponent<Phone>();
            SceneParts.Assign(result,
                ("settings", SceneParts.Load<PhoneSettings>("Assets/Data/Mission/PhoneSettings.asset")),
                ("handset", SceneParts.FindDeep(model, "Handset")));
            return result;
        }

        /// <summary>The company trophy on the filing cabinet: a small toilet.</summary>
        private static void BuildTrophy(Transform room)
        {
            var model = SceneParts.Load<GameObject>("Assets/Art/Models/wc_solja_v1.glb");
            var trophy = (GameObject)PrefabUtility.InstantiatePrefab(model, room);
            trophy.name = "Trophy";
            trophy.transform.localScale *= 0.35f;

            // Placed by measuring it, because the origin of the model is not at its foot.
            Bounds bounds = trophy.GetComponentInChildren<MeshRenderer>().bounds;
            foreach (MeshRenderer part in trophy.GetComponentsInChildren<MeshRenderer>())
            {
                bounds.Encapsulate(part.bounds);
            }

            var foot = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
            trophy.transform.position += room.TransformPoint(new Vector3(CabinetX, CabinetHeight, CabinetZ)) - foot;
        }

        private static Interactable BuildExit(Transform room)
        {
            GameObject door = SceneParts.Child("Exit Door", room, new Vector3(-0.475f, 0f, -Depth * 0.5f), typeof(BoxCollider));
            var body = door.GetComponent<BoxCollider>();
            body.center = new Vector3(0.475f, 1.05f, 0f);
            body.size = new Vector3(0.95f, 2.1f, 0.2f);
            // The door that is seen belongs to kancelarija.glb: the same as outside (entrance.py, "office").
            SceneParts.Sign("SignExit", room, new Vector3(0f, 2.42f, -Depth * 0.5f + 0.08f), 180f, new Vector2(0.6f, 0.3f));
            return FirstPersonBuilder.MakeInteractable(door, "use.exit", isAvailable: false);
        }
    }
}
