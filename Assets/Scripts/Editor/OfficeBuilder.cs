using Etru.Mission;
using Etru.UI;
using Etru.Walking;
using UnityEditor;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>The office: a desk with a phone in front of the player and the exit behind him.</summary>
    internal static class OfficeBuilder
    {
        public const string ScenePath = "Assets/Scenes/Office.unity";

        private const float Width = 5f;
        private const float Depth = 5f;
        private const float DeskHeight = 0.76f;
        private const float CabinetX = -2.05f;
        private const float CabinetZ = 1.6f;
        private const float CabinetHeight = 1.1f;

        public static void Build()
        {
            RoomLightBuilder.Build();
            Transform room = BuildRoom();
            Phone phone = BuildPhone(room);
            BuildTrophy(room);
            Interactable exit = BuildExit(room);

            SceneSystems systems = SceneSystems.Build(MissionScenes.MissionTexts, MissionScenes.CleaningTexts);
            Walker walker = FirstPersonBuilder.BuildWalker(new Vector3(0f, 0f, -0.9f), 0f);
            RoomLightBuilder.UseLook(walker.GetComponentInChildren<Camera>());

            var missionObject = new GameObject("Office Mission");
            FirstPersonPlay play = FirstPersonBuilder.BuildPlay(missionObject, systems, walker);
            var mission = missionObject.AddComponent<OfficeMission>();
            SceneParts.Assign(mission,
                ("play", play),
                ("pointerLock", systems.PointerLock),
                ("phone", phone),
                ("exit", exit),
                ("intro", FirstPersonBuilder.Dialogue("OfficeIntro")),
                ("call", FirstPersonBuilder.Dialogue("OfficeCall")));

            MissionHud hud = FirstPersonBuilder.BuildHud(play, systems, "office.start");
            SceneParts.Assign(hud.gameObject.AddComponent<RingLabel>(),
                ("mission", mission), ("localizer", systems.Localizer));
        }

        private static Transform BuildRoom()
        {
            Material material = RoomModelBuilder.WallMaterial;
            Transform room = new GameObject("Office").transform;
            var size = new Vector2(Width, Depth);
            RoomModelBuilder.PlaceRoom("kancelarija", room);

            RoomModelBuilder.Hide(SceneParts.Floor("Floor", room, Vector3.zero, size, material));
            RoomModelBuilder.Hide(SceneParts.WallX(
                "Wall Back", room, new Vector3(0f, 0f, Depth * 0.5f), Width, material));
            RoomModelBuilder.Hide(SceneParts.WallX(
                "Wall Front", room, new Vector3(0f, 0f, -Depth * 0.5f), Width, material));
            RoomModelBuilder.Hide(SceneParts.WallZ(
                "Wall Right", room, new Vector3(Width * 0.5f, 0f, 0f), Depth, material));
            RoomModelBuilder.Ceiling(room, Vector3.zero, size);
            RoomModelBuilder.WindowWall(room, -Width * 0.5f, -Depth * 0.5f, Depth * 0.5f, _ => { },
                new RoomModelBuilder.Window(-1.3f, 0.2f, 1f, 2.2f));
            BuildBlockers(room);

            RoomLightBuilder.Lamp(room, new Vector3(0f, 1.9f, 0.4f), 5f, 1.8f);
            RoomLightBuilder.Reflections(room, Vector3.up * (RoomModelBuilder.WallHeight * 0.5f),
                new Vector3(Width, RoomModelBuilder.WallHeight, Depth));
            SceneParts.Sign("PosterEtru", room, new Vector3(0f, 1.6f, Depth * 0.5f - 0.07f), 0f, new Vector2(0.9f, 1.35f));
            return room;
        }

        /// <summary>The same places as in Tools/Models/etru_models/office.py.</summary>
        private static void BuildBlockers(Transform room)
        {
            Transform blockers = SceneParts.Child("Blockers", room, Vector3.zero).transform;
            RoomModelBuilder.Blocker("Desk", blockers,
                new Vector3(0f, DeskHeight * 0.5f, 0.85f), new Vector3(1.7f, DeskHeight, 0.8f));
            RoomModelBuilder.Blocker("Chair", blockers, new Vector3(0.05f, 0.5f, 1.65f), new Vector3(0.6f, 1f, 0.6f));
            RoomModelBuilder.Blocker("Cabinet", blockers,
                new Vector3(CabinetX, CabinetHeight * 0.5f, CabinetZ), new Vector3(0.62f, CabinetHeight, 0.9f));
            RoomModelBuilder.Blocker("Coat Rack", blockers, new Vector3(2.05f, 0.9f, -2.05f), new Vector3(0.45f, 1.8f, 0.45f));
            RoomModelBuilder.Blocker("Water Cooler", blockers, new Vector3(2.2f, 0.65f, -0.75f), new Vector3(0.42f, 1.3f, 0.4f));
            RoomModelBuilder.Blocker("Boxes", blockers, new Vector3(2.1f, 0.3f, 2.08f), new Vector3(0.56f, 0.6f, 0.46f));
            RoomModelBuilder.Blocker("Bin", blockers, new Vector3(1.25f, 0.2f, 1f), new Vector3(0.32f, 0.4f, 0.32f));
        }

        private static Phone BuildPhone(Transform room)
        {
            GameObject phone = SceneParts.Child("Phone", room,
                new Vector3(0.3f, DeskHeight, 0.73f), typeof(Interactable), typeof(Phone), typeof(BoxCollider));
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
            trophy.transform.position += new Vector3(CabinetX, CabinetHeight, CabinetZ) - foot;
        }

        private static Interactable BuildExit(Transform room)
        {
            GameObject door = SceneParts.Child("Exit Door", room, new Vector3(-0.475f, 0f, -Depth * 0.5f), typeof(BoxCollider));
            var body = door.GetComponent<BoxCollider>();
            body.center = new Vector3(0.475f, 1.05f, 0f);
            body.size = new Vector3(0.95f, 2.1f, 0.2f);
            RoomModelBuilder.Place("vrata", door.transform);
            SceneParts.Sign("SignExit", room, new Vector3(0f, 2.36f, -Depth * 0.5f + 0.08f), 180f, new Vector2(0.6f, 0.3f));
            return FirstPersonBuilder.MakeInteractable(door, "use.exit", isAvailable: false);
        }
    }
}
