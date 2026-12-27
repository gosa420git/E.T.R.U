using Etru.Mission;
using Etru.UI;
using Etru.Walking;
using UnityEditor;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>Grey-box office: a desk with a phone in front of the player and the exit behind him.</summary>
    internal static class OfficeBuilder
    {
        public const string ScenePath = "Assets/Scenes/Office.unity";

        private const float Width = 5f;
        private const float Depth = 5f;
        private const float DeskHeight = 0.76f;

        public static void Build()
        {
            SceneParts.Sun();
            Transform room = BuildRoom();
            Phone phone = BuildDesk(room);
            BuildCabinet(room);
            Interactable exit = BuildExit(room);

            SceneSystems systems = SceneSystems.Build(MissionScenes.MissionTexts, MissionScenes.CleaningTexts);
            Walker walker = FirstPersonBuilder.BuildWalker(new Vector3(0f, 0f, -0.9f), 0f);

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
            var walls = SceneParts.Load<Material>("Assets/Materials/GreyWall.mat");
            Transform room = new GameObject("Office").transform;
            var size = new Vector2(Width, Depth);

            SceneParts.Floor("Floor", room, Vector3.zero, size,
                SceneParts.Load<Material>("Assets/Materials/OfficeFloor.mat"));
            SceneParts.Ceiling(room, Vector3.zero, size, SceneParts.Load<Material>("Assets/Materials/Ceiling.mat"));
            SceneParts.WallX("Wall Back", room, new Vector3(0f, 0f, Depth * 0.5f), Width, walls);
            SceneParts.WallX("Wall Front", room, new Vector3(0f, 0f, -Depth * 0.5f), Width, walls);
            SceneParts.WallZ("Wall Left", room, new Vector3(-Width * 0.5f, 0f, 0f), Depth, walls);
            SceneParts.WallZ("Wall Right", room, new Vector3(Width * 0.5f, 0f, 0f), Depth, walls);

            SceneParts.Sign("PosterEtru", room, new Vector3(0f, 1.6f, Depth * 0.5f - 0.06f), 0f, new Vector2(0.9f, 1.35f));
            return room;
        }

        private static Phone BuildDesk(Transform room)
        {
            var wood = SceneParts.Load<Material>("Assets/Materials/Wood.mat");
            var metal = SceneParts.Load<Material>("Assets/Materials/DarkMetal.mat");
            var red = SceneParts.Load<Material>("Assets/Materials/PhoneRed.mat");

            Transform desk = SceneParts.Child("Desk", room, new Vector3(0f, 0f, 0.85f)).transform;
            SceneParts.Primitive(PrimitiveType.Cube, "Top", desk,
                new Vector3(0f, DeskHeight - 0.03f, 0f), new Vector3(1.7f, 0.06f, 0.8f), wood);
            SceneParts.Primitive(PrimitiveType.Cube, "Side Left", desk,
                new Vector3(-0.8f, 0.35f, 0f), new Vector3(0.06f, 0.7f, 0.74f), wood);
            SceneParts.Primitive(PrimitiveType.Cube, "Side Right", desk,
                new Vector3(0.8f, 0.35f, 0f), new Vector3(0.06f, 0.7f, 0.74f), wood);
            SceneParts.Primitive(PrimitiveType.Cube, "Chair", desk,
                new Vector3(0f, 0.45f, 0.75f), new Vector3(0.5f, 0.9f, 0.5f), metal);

            GameObject phone = SceneParts.Child(
                "Phone", desk, new Vector3(0.3f, DeskHeight, -0.12f), typeof(Interactable), typeof(Phone));
            SceneParts.Primitive(PrimitiveType.Cube, "Base", phone.transform,
                new Vector3(0f, 0.05f, 0f), new Vector3(0.24f, 0.1f, 0.22f), red);
            SceneParts.Decoration(PrimitiveType.Cylinder, "Dial", phone.transform,
                new Vector3(0f, 0.105f, -0.03f), new Vector3(0.12f, 0.008f, 0.12f), metal);

            Transform handset = SceneParts.Child("Handset", phone.transform, new Vector3(0f, 0.14f, 0.05f)).transform;
            SceneParts.Primitive(PrimitiveType.Cube, "Grip", handset, Vector3.zero, new Vector3(0.28f, 0.035f, 0.05f), red);
            SceneParts.Primitive(PrimitiveType.Cube, "Ear", handset,
                new Vector3(-0.12f, -0.025f, 0f), new Vector3(0.06f, 0.04f, 0.07f), red);
            SceneParts.Primitive(PrimitiveType.Cube, "Mouth", handset,
                new Vector3(0.12f, -0.025f, 0f), new Vector3(0.06f, 0.04f, 0.07f), red);

            SceneParts.Assign(phone.GetComponent<Interactable>(), ("promptKey", "use.phone"));
            var result = phone.GetComponent<Phone>();
            SceneParts.Assign(result,
                ("settings", SceneParts.Load<PhoneSettings>("Assets/Data/Mission/PhoneSettings.asset")),
                ("handset", handset));
            return result;
        }

        /// <summary>A filing cabinet with the company trophy: a small toilet.</summary>
        private static void BuildCabinet(Transform room)
        {
            const float height = 1.1f;
            SceneParts.Primitive(PrimitiveType.Cube, "Cabinet", room,
                new Vector3(-2.05f, height * 0.5f, 1.6f), new Vector3(0.6f, height, 0.9f),
                SceneParts.Load<Material>("Assets/Materials/DarkMetal.mat"));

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
            trophy.transform.position += new Vector3(-2.05f, height, 1.6f) - foot;
        }

        private static Interactable BuildExit(Transform room)
        {
            const float wallFace = -Depth * 0.5f + 0.06f;
            GameObject door = SceneParts.Primitive(PrimitiveType.Cube, "Exit Door", room,
                new Vector3(0f, 1.05f, wallFace), new Vector3(0.95f, 2.1f, 0.06f),
                SceneParts.Load<Material>("Assets/Materials/DoorBlue.mat"));
            SceneParts.Sign("SignExit", room, new Vector3(0f, 2.33f, wallFace + 0.02f), 180f, new Vector2(0.6f, 0.3f));
            return FirstPersonBuilder.MakeInteractable(door, "use.exit", isAvailable: false);
        }
    }
}
