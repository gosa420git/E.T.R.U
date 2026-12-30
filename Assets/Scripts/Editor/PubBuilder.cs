using Etru.Mission;
using Etru.Pub;
using Etru.UI;
using Etru.Walking;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>
    /// The moto pub: the bar with five beers in front of the player, the biker bartender behind it, guests, a pool
    /// table, a cruiser on a stand, and the exit behind him.
    /// </summary>
    internal static class PubBuilder
    {
        public const string ScenePath = "Assets/Scenes/Pub.unity";

        // The same places as in Tools/Models/etru_models/pub_room.py.
        private const float Left = -4f;
        private const float Right = 4f;
        private const float Front = -3.5f;
        private const float Back = 3.5f;
        private const float BarFrom = -2.6f;
        private const float BarTo = 2.2f;
        private const float BarZ = 1.9f;
        private const float BarDepth = 0.66f;
        private const float BarHeight = 1.1f;
        private const float CoolerX = 1.7f;
        private const float WcDoorZ = 2.45f;
        private static readonly float[] TapX = { -1.8f, -0.9f, 0f, 0.9f };
        private static readonly Vector2[] Tables = { new(-2.6f, 0.35f) };
        private static readonly Vector2 HighTable = new(2.5f, 0f);
        private static readonly Vector2 PoolTable = new(-2.65f, -2f);
        private static readonly Vector2 PoolTableSize = new(1.15f, 2.1f);
        private static readonly Vector2 BikeStand = new(3.4f, -2.15f);
        private static readonly Vector2 BikeStandSize = new(1.05f, 2.5f);
        private static readonly float[] Stools = { -2.35f, 1.3f };

        // The biker bartender (Tripo, with facets). His model is as tall as 0.81 of his arm span, so this scale makes
        // him about 1.82 m tall. Another bartender: change the name and the scale, and nothing else.
        private const string BartenderModel = "sanker-bajker";
        private const float BartenderScale = 2.25f;
        private const float BartenderHeight = 1.82f;

        private const float DoorWidth = 0.95f;
        private const float DoorHeight = 2.1f;
        /// <summary>The way out to the street, as in Tools/Models/etru_models/entrance.py ("pub").</summary>
        private const float ExitWidth = 1.8f;
        private const float ExitHeight = 2.2f;

        public static void Build()
        {
            RoomLightBuilder.Build();
            Transform room = BuildRoom();
            Interactable[] beers = BuildBeers(room);
            Interactable bartender = FirstPersonBuilder.MakeInteractable(
                BuildPerson(room, "Bartender", BartenderModel, new Vector3(0.45f, 0f, 2.75f), 180f, BartenderScale,
                    BartenderHeight),
                "use.bartender", isAvailable: true);
            BuildPerson(room, "Guest Grandpa", "deda", new Vector3(HighTable.x - 0.5f, 0f, HighTable.y), 90f, 1.7f);
            BuildPerson(room, "Guest Woman", "zena-kovrdzava", new Vector3(HighTable.x + 0.48f, 0f, HighTable.y), -90f, 1.66f);
            Phone landline = BuildPhone(room);
            Interactable exit = BuildExit(room);
            BuildNumberPlates(room);

            SceneSystems systems = SceneSystems.Build(MissionScenes.MissionTexts, MissionScenes.CleaningTexts);
            Walker walker = FirstPersonBuilder.BuildWalker(new Vector3(0f, 0f, Front + 0.8f), 0f);
            RoomLightBuilder.UseLook(walker.GetComponentInChildren<Camera>());

            var missionObject = new GameObject("Pub Mission");
            FirstPersonPlay play = FirstPersonBuilder.BuildPlay(missionObject, systems, walker);
            var mission = missionObject.AddComponent<PubMission>();
            SceneParts.Assign(mission,
                ("settings", SceneParts.Load<PubSettings>("Assets/Data/Pub/PubSettings.asset")),
                ("play", play),
                ("pointerLock", systems.PointerLock),
                ("beers", beers),
                ("bartender", bartender),
                ("exit", exit),
                ("landline", landline),
                ("arrival", FirstPersonBuilder.Dialogue("PubEntrance")),
                ("bartenderTalk", FirstPersonBuilder.Dialogue("PubBartender")),
                ("callMobile", FirstPersonBuilder.Dialogue("PubCallMobile")),
                ("callLandline", FirstPersonBuilder.Dialogue("PubCallLandline")));

            FirstPersonBuilder.BuildHud(play, systems, "pub.start");
            SceneParts.Hud<PubHud>("Pub HUD", null, "Assets/UI/PubHud.uxml", 0,
                ("mission", mission), ("play", play), ("localizer", systems.Localizer));
        }

        private static Transform BuildRoom()
        {
            Material material = RoomModelBuilder.WallMaterial;
            Transform room = new GameObject("Pub").transform;
            const float width = Right - Left;
            const float depth = Back - Front;
            var size = new Vector2(width, depth);
            RoomModelBuilder.PlaceRoom("pab", room);

            RoomModelBuilder.Hide(SceneParts.Floor("Floor", room, Vector3.zero, size, material));
            RoomModelBuilder.Hide(SceneParts.WallX("Wall Back", room, new Vector3(0f, 0f, Back), width, material));
            RoomModelBuilder.Hide(SceneParts.WallX("Wall Front", room, new Vector3(0f, 0f, Front), width, material));
            RoomModelBuilder.Hide(SceneParts.WallZ("Wall Right", room, new Vector3(Right, 0f, 0f), depth, material));
            RoomModelBuilder.Ceiling(room, Vector3.zero, size);
            RoomModelBuilder.WindowWall(room, Left, Front, Back, _ => { },
                new RoomModelBuilder.Window(-2.9f, -1.6f, 0.95f, 2.15f), new RoomModelBuilder.Window(-0.4f, 0.9f, 0.95f, 2.15f));
            BuildBlockers(room);

            RoomLightBuilder.Lamp(room, new Vector3(-0.3f, 1.9f, 1.4f), 5.5f, 1.5f);
            RoomLightBuilder.Lamp(room, new Vector3(0f, 1.9f, -1.4f), 6f, 1.3f);
            RoomLightBuilder.Reflections(room, Vector3.up * (RoomModelBuilder.WallHeight * 0.5f),
                new Vector3(width, RoomModelBuilder.WallHeight, depth));
            SceneParts.Sign("SignToilet", room, new Vector3(Right - 0.06f, 2.38f, WcDoorZ), 90f, new Vector2(0.6f, 0.3f));
            return room;
        }

        private static void BuildBlockers(Transform room)
        {
            Transform blockers = SceneParts.Child("Blockers", room, Vector3.zero).transform;
            const float barMiddle = (BarFrom + BarTo) * 0.5f;
            RoomModelBuilder.Blocker("Bar", blockers,
                new Vector3(barMiddle, BarHeight * 0.5f, BarZ), new Vector3(BarTo - BarFrom, BarHeight, BarDepth));
            // The half doors at both ends of the bar keep him away from the shelves behind it.
            RoomModelBuilder.Blocker("Gate Left", blockers,
                new Vector3((Left + BarFrom) * 0.5f, 1f, BarZ), new Vector3(BarFrom - Left, 2f, 0.12f));
            RoomModelBuilder.Blocker("Gate Right", blockers,
                new Vector3((BarTo + Right) * 0.5f, 1f, BarZ), new Vector3(Right - BarTo, 2f, 0.12f));

            foreach (Vector2 table in Tables)
            {
                RoomModelBuilder.Blocker("Table", blockers,
                    new Vector3(table.x, 0.4f, table.y), new Vector3(1.5f, 0.8f, 1.5f));
            }

            RoomModelBuilder.Blocker("High Table", blockers,
                new Vector3(HighTable.x, 0.55f, HighTable.y), new Vector3(0.75f, 1.1f, 0.75f));
            RoomModelBuilder.Blocker("Pool Table", blockers,
                new Vector3(PoolTable.x, 0.45f, PoolTable.y), new Vector3(PoolTableSize.x, 0.9f, PoolTableSize.y));
            // The stand with the bike and the posts of its rope in front of it.
            RoomModelBuilder.Blocker("Bike Stand", blockers,
                new Vector3(BikeStand.x - 0.08f, 0.7f, BikeStand.y), new Vector3(BikeStandSize.x + 0.3f, 1.4f, BikeStandSize.y));
            RoomModelBuilder.Blocker("Radiator", blockers, new Vector3(Left + 0.1f, 0.4f, -0.35f), new Vector3(0.2f, 0.8f, 0.8f));
            foreach (float x in Stools)
            {
                RoomModelBuilder.Blocker("Bar Stool", blockers,
                    new Vector3(x, 0.38f, BarZ - BarDepth * 0.5f - 0.42f), new Vector3(0.4f, 0.76f, 0.4f));
            }
        }

        /// <summary>One thing to use for each beer: four taps from the cheapest to the dearest, then the bottles.</summary>
        private static Interactable[] BuildBeers(Transform room)
        {
            Transform holder = SceneParts.Child("Beers", room, Vector3.zero).transform;
            string[] keys = { "use.beer.light", "use.beer.draft", "use.beer.wheat", "use.beer.dark" };
            var beers = new Interactable[5];
            for (int i = 0; i < TapX.Length; i++)
            {
                beers[i] = Beer(holder, keys[i], new Vector3(TapX[i], BarHeight + 0.28f, BarZ),
                    new Vector3(0.4f, 0.56f, 0.6f));
            }

            Interactable bottled = Beer(holder, "use.beer.bottled", new Vector3(CoolerX, BarHeight + 0.24f, BarZ + 0.02f),
                new Vector3(0.56f, 0.48f, 0.46f));
            // The order of PubSettings: light, bottled, draft, wheat, dark.
            return new[] { beers[0], bottled, beers[1], beers[2], beers[3] };
        }

        private static Interactable Beer(Transform holder, string promptKey, Vector3 centre, Vector3 size)
        {
            GameObject beer = RoomModelBuilder.Blocker("Beer", holder, centre, size);
            return FirstPersonBuilder.MakeInteractable(beer, promptKey, isAvailable: false);
        }

        /// <summary>A Tripo character standing still. Most models are one unit tall and look along +Z.</summary>
        /// <param name="height">How tall the body stands. scale only differs for a model that is not one unit tall.</param>
        private static GameObject BuildPerson(
            Transform room, string name, string model, Vector3 position, float turn, float scale, float height = 0f)
        {
            if (height <= 0f)
            {
                height = scale;
            }

            GameObject person = SceneParts.Child(name, room, position);
            person.transform.localRotation = Quaternion.Euler(0f, turn, 0f);
            Transform body = RoomModelBuilder.Place(model + "-3Dmodel", person.transform);
            body.localScale *= scale;
            RoomModelBuilder.Blocker("Body", person.transform,
                new Vector3(0f, height * 0.5f, 0f), new Vector3(0.6f, height, 0.45f));
            return person;
        }

        /// <summary>The phone of the pub at the left end of the bar. The boss may call on it.</summary>
        private static Phone BuildPhone(Transform room)
        {
            GameObject phone = SceneParts.Child("Phone", room, new Vector3(-2.3f, BarHeight, BarZ),
                typeof(Interactable), typeof(Phone), typeof(BoxCollider));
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

        /// <summary>
        /// Old Serbian plates on the walls: a row over the bottles, three on the right wall and two between the windows
        /// on the left. The plate of the van (number 0) is not among them.
        /// </summary>
        private static void BuildNumberPlates(Transform room)
        {
            const float width = 0.44f;
            const float off = 0.015f;
            int next = 1;
            void Plate(Vector3 position, float turn)
            {
                NumberPlates.Place("Number Plate", room, position, Quaternion.Euler(0f, turn, 0f), next, width);
                next = next % (NumberPlates.Count - 1) + 1;
            }

            for (int k = 0; k < 8; k++)
            {
                Plate(new Vector3(-2.05f + k * 0.5f, 2.34f + 0.03f * (k % 2), Back - off), 0f);
            }

            foreach (Vector2 place in new[] { new Vector2(-0.95f, 1.9f), new Vector2(-0.55f, 2.3f), new Vector2(-3.15f, 2.3f) })
            {
                Plate(new Vector3(Right - off, place.y, place.x), 90f);
            }

            foreach (float z in new[] { -1.3f, -0.7f })
            {
                Plate(new Vector3(Left + off, 2.35f, z), -90f);
            }
        }

        private static Interactable BuildExit(Transform room)
        {
            // The doors that are seen belong to pab.glb: the same black steel doors as outside (entrance.py, "pub").
            GameObject door = SceneParts.Child("Exit Door", room, new Vector3(0f, 0f, Front), typeof(BoxCollider));
            var body = door.GetComponent<BoxCollider>();
            body.center = new Vector3(0f, ExitHeight * 0.5f, 0f);
            body.size = new Vector3(ExitWidth, ExitHeight, 0.2f);
            SceneParts.Sign("SignExit", room, new Vector3(0f, 2.47f, Front + 0.08f), 180f, new Vector2(0.5f, 0.24f));
            return FirstPersonBuilder.MakeInteractable(door, "use.leavePub", isAvailable: false);
        }
    }
}
