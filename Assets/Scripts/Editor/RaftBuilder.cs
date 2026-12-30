using Etru.Cleaning;
using Etru.Mission;
using Etru.UI;
using Etru.Walking;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>
    /// The raft: a wooden deck on the water with a bar, tables and two cabins at the back. The women's cabin holds
    /// the toilet of the job at the origin, the men's is out of order. Only the bartender talks to Gordan. The woman
    /// who comes in when the time is up stands with the guests at the railing until then.
    /// </summary>
    internal static class RaftBuilder
    {
        public const string ScenePath = "Assets/Scenes/Raft.unity";

        private const float DoorWidth = RaftModel.ToiletDoorWidth;
        private const float DoorHeight = 2.1f;
        private const float WomanHeight = 1.68f;
        private const float ShoreWall = -RaftModel.GangwayReach;
        /// <summary>In the toilet he only sees the room and, through the door, the deck.</summary>
        private const float CleaningViewDistance = 40f;

        /// <summary>The woman spends the evening at the right railing and looks at the river.</summary>
        private static readonly Vector3 WomanSpot = new(6.2f, 0f, -7.9f);
        /// <summary>Where she stands in the open door when she comes in.</summary>
        private static readonly Vector3 Doorway = new(0.12f, 0f, ToiletRoomBuilder.FrontZ - 0.55f);

        public static void Build()
        {
            CityLightBuilder.Build();
            BuildWaterAndShore();
            Transform raft = BuildRaft();
            ToiletRoomBuilder.Build(DoorWidth, DoorHeight, "wc_splav");
            SwingDoor door = BuildToiletDoor(raft);
            Interactable bartender = BuildGuests(raft);
            Transform woman = BuildPerson(raft, "Woman", "mrsava-crvenaHaljina", WomanSpot, 75f, WomanHeight);

            SceneSystems systems = SceneSystems.Build(
                MissionScenes.MissionTexts, MissionScenes.CleaningTexts, MissionScenes.RaftTexts);
            CleaningRig cleaning = CleaningRigBuilder.Build(systems, ToiletJob.Raft);
            // The door stands open behind him when she comes in, so the outside has to look like outside.
            // A short view keeps the depth of the floor and the stains precise, so nothing flickers.
            CityLightBuilder.ShowOutdoors(cleaning.View, 0.05f);
            cleaning.View.farClipPlane = CleaningViewDistance;

            // He has just come down the gangway.
            Walker walker = FirstPersonBuilder.BuildWalker(new Vector3(0f, 0f, RaftModel.Front + 1.2f), 0f);
            CityLightBuilder.ShowOutdoors(walker.GetComponentInChildren<Camera>(), 0.05f);

            var missionObject = new GameObject("Raft Mission");
            FirstPersonPlay play = FirstPersonBuilder.BuildPlay(missionObject, systems, walker);
            CleaningJob job = CleaningJobBuilder.Build(missionObject, play, systems, walker, cleaning,
                "report.place.raft", "raft.end", usesCarriedBladder: true);
            SceneParts.Assign(missionObject.AddComponent<RaftMission>(),
                ("play", play),
                ("pointerLock", systems.PointerLock),
                ("job", job),
                ("bladderSettings", SceneParts.Load<BladderSettings>("Assets/Data/Cleaning/BladderSettings.asset")),
                ("bartender", bartender),
                ("toiletDoor", FirstPersonBuilder.MakeInteractable(door.gameObject, "use.raftToiletDoor", isAvailable: true)),
                ("toiletDoorHinge", door),
                ("arrival", FirstPersonBuilder.Dialogue("RaftEntrance")),
                ("bartenderTalk", FirstPersonBuilder.Dialogue("RaftBartender")));

            BargeIn bargeIn = BuildBargeIn(missionObject, systems, play, cleaning, door, woman);

            FirstPersonBuilder.BuildHud(play, systems, "raft.start", cleaning.Session);
            SceneParts.Hud<BargeInHud>("Barge In HUD", null, "Assets/UI/BargeInHud.uxml", 1,
                ("bargeIn", bargeIn), ("play", play), ("localizer", systems.Localizer));
        }

        /// <summary>The sea around the raft, and the shore behind the gangway with houses looking at the water.</summary>
        private static void BuildWaterAndShore()
        {
            Transform shore = new GameObject("Shore").transform;
            SceneParts.Decoration(PrimitiveType.Cube, "Sea", shore,
                new Vector3(0f, RaftModel.WaterHeight - 0.5f, 0f), new Vector3(1200f, 1f, 1200f), LoadMaterial("Sea"));

            const float grassFrom = ShoreWall - 0.3f;
            const float grassTo = -160f;
            SceneParts.Decoration(PrimitiveType.Cube, "Grass", shore,
                new Vector3(0f, RaftModel.GroundHeight - 0.5f, (grassFrom + grassTo) * 0.5f),
                new Vector3(400f, 1f, grassFrom - grassTo), LoadMaterial("Grass"));
            const float wallHeight = RaftModel.WallTop - RaftModel.WaterHeight + 0.5f;
            SceneParts.Primitive(PrimitiveType.Cube, "Sea Wall", shore,
                new Vector3(0f, RaftModel.WallTop - wallHeight * 0.5f, ShoreWall), new Vector3(400f, wallHeight, 0.6f),
                LoadMaterial("Sidewalk"));

            var random = new System.Random(3);
            for (int i = -4; i <= 4; i++)
            {
                TownModels.House house = TownModels.Kinds[(i + 4) % TownModels.Kinds.Length];
                var place = new Vector3(i * 21f + (float)random.NextDouble() * 4f, RaftModel.GroundHeight, -40f);
                // Their fronts look at the sea.
                TownModels.Place(TownModels.Houses, house.Name + (i % 2 == 0 ? "A" : "B"), shore, place,
                    Quaternion.Euler(0f, 180f, 0f));
            }

            for (int i = -6; i <= 6; i++)
            {
                if (i == 0)
                {
                    continue;
                }

                string kind = i % 3 == 0 ? "Tree Tall" : "Tree Round";
                TownModels.Place(TownModels.Street, kind, shore,
                    new Vector3(i * 8.5f, RaftModel.GroundHeight, -24f - (i % 2) * 3f), Quaternion.Euler(0f, i * 37f, 0f));
            }
        }

        private static Transform BuildRaft()
        {
            Transform raft = new GameObject("Raft").transform;
            TownModels.Place(RaftModel.File, RaftModel.Part, raft, Vector3.zero, Quaternion.identity);
            SceneParts.Sign("SignRaft", raft, RaftModel.BarSign, 0f, RaftModel.BarSignSize);
            SceneParts.Sign("SignRaft", raft, RaftModel.GateSign, 0f, RaftModel.GateSignSize);
            // Above the doors of the two cabins, seen from the deck.
            const float signZ = ToiletRoomBuilder.FrontZ - 0.07f;
            SceneParts.Sign("SignWcWomen", raft, new Vector3(0f, 2.42f, signZ), 0f, new Vector2(0.8f, 0.4f));
            SceneParts.Sign("SignWcMen", raft, new Vector3(RaftModel.MenCabinCentre.x, 2.42f, signZ), 0f,
                new Vector2(0.9f, 0.45f));
            BuildBlockers(raft);
            return raft;
        }

        /// <summary>The deck under his feet and the things on it. The same places as in raft.py.</summary>
        private static void BuildBlockers(Transform raft)
        {
            Transform blockers = SceneParts.Child("Blockers", raft, Vector3.zero).transform;
            const float width = RaftModel.Right - RaftModel.Left;
            const float depth = RaftModel.Back - RaftModel.Front;
            const float middleZ = (RaftModel.Front + RaftModel.Back) * 0.5f;
            RoomModelBuilder.Blocker("Deck", blockers, new Vector3(0f, -0.1f, middleZ), new Vector3(width, 0.2f, depth));

            // The railing all around. The gangway is closed too: he came to work, not to walk.
            const float rail = 1.1f;
            RoomModelBuilder.Blocker("Rail Front", blockers,
                new Vector3(0f, rail * 0.5f, RaftModel.Front), new Vector3(width, rail, 0.2f));
            RoomModelBuilder.Blocker("Rail Back", blockers,
                new Vector3(0f, rail * 0.5f, RaftModel.Back), new Vector3(width, rail, 0.2f));
            RoomModelBuilder.Blocker("Rail Left", blockers,
                new Vector3(RaftModel.Left, rail * 0.5f, middleZ), new Vector3(0.2f, rail, depth));
            RoomModelBuilder.Blocker("Rail Right", blockers,
                new Vector3(RaftModel.Right, rail * 0.5f, middleZ), new Vector3(0.2f, rail, depth));

            RoomModelBuilder.Blocker("Men Cabin", blockers, RaftModel.MenCabinCentre, RaftModel.MenCabinSize);
            RoomModelBuilder.Blocker("Bar", blockers, RaftModel.BarCentre, RaftModel.BarSize);
            RoomModelBuilder.Blocker("Bottles", blockers, RaftModel.ShelfCentre, RaftModel.ShelfSize);
            RoomModelBuilder.Blocker("Cooler", blockers, RaftModel.CoolerCentre, RaftModel.CoolerSize);
            foreach (Vector2 table in RaftModel.Tables)
            {
                RoomModelBuilder.Blocker("Table", blockers, new Vector3(table.x, 0.5f, table.y), new Vector3(1.9f, 1f, 1.9f));
            }

            RoomModelBuilder.Blocker("Bench", blockers, new Vector3(-3.4f, 0.25f, -3.3f), new Vector3(1.6f, 0.5f, 0.42f));
            foreach (Vector2 plant in new[] { new Vector2(-2.3f, -2.9f), new Vector2(-6.3f, -3.2f), new Vector2(6.3f, -3.4f) })
            {
                RoomModelBuilder.Blocker("Plant", blockers, new Vector3(plant.x, 0.6f, plant.y), new Vector3(0.6f, 1.2f, 0.6f));
            }
        }

        private static SwingDoor BuildToiletDoor(Transform raft)
        {
            GameObject hinge = SceneParts.Child("Toilet Door", raft,
                new Vector3(-DoorWidth * 0.5f, 0f, ToiletRoomBuilder.FrontZ), typeof(SwingDoor));
            // The model has its origin at the hinge. From the inside it is a part of the wall.
            RoomModelBuilder.Place("vrata", hinge.transform);
            ToiletRoomBuilder.MakeSprayable(hinge.transform);

            var door = hinge.GetComponent<SwingDoor>();
            SceneParts.Assign(door,
                ("settings", SceneParts.Load<DoorSettings>("Assets/Data/Walking/DoorSettings.asset")));
            return door;
        }

        /// <summary>The bartender in his Hawaiian shirt and three guests. Only the bartender can be talked to.</summary>
        private static Interactable BuildGuests(Transform raft)
        {
            Transform bartender = BuildPerson(raft, "Bartender", "sanker-splav", new Vector3(-5.85f, 0f, -7.6f), 90f, 1.78f);
            BuildPerson(raft, "Guest At The Bar", "zena-sport-krupna", new Vector3(-3.75f, 0f, -6.1f), -90f, 1.7f);
            BuildPerson(raft, "Guest At The Table", "mrsavi-visoki-zeleni", new Vector3(3.0f, 0f, -7.3f), 50f, 1.85f);
            BuildPerson(raft, "Guest Grandma", "bakica", new Vector3(5.2f, 0f, -10.0f), -110f, 1.55f);
            // Talked to across the bar, so the place to use reaches over the counter.
            RoomModelBuilder.Blocker("Talk Area", bartender, new Vector3(0f, 1.3f, 0.9f), new Vector3(0.5f, 0.6f, 1.2f));
            return FirstPersonBuilder.MakeInteractable(bartender.gameObject, "use.bartender", isAvailable: true);
        }

        /// <summary>A Tripo character standing still. The models are one unit tall and look along +Z.</summary>
        private static Transform BuildPerson(
            Transform raft, string name, string model, Vector3 position, float turn, float height)
        {
            GameObject person = SceneParts.Child(name, raft, position);
            person.transform.localRotation = Quaternion.Euler(0f, turn, 0f);
            Transform body = RoomModelBuilder.Place(model + "-3Dmodel", person.transform);
            body.localScale *= height;
            RoomModelBuilder.Blocker("Body", person.transform,
                new Vector3(0f, height * 0.5f, 0f), new Vector3(0.6f, height, 0.45f));
            return person.transform;
        }

        /// <summary>The woman comes in when the time is up. A second camera turns Gordan's head to her and back.</summary>
        private static BargeIn BuildBargeIn(GameObject mission, SceneSystems systems, FirstPersonPlay play,
            CleaningRig cleaning, SwingDoor door, Transform woman)
        {
            GameObject doorway = SceneParts.Child("Doorway", cleaning.Root.transform, Doorway);
            doorway.transform.localRotation = Quaternion.identity;

            GameObject viewObject = SceneParts.Child("Look Back Camera", cleaning.Root.transform,
                cleaning.View.transform.position, typeof(Camera));
            var lookBack = viewObject.GetComponent<Camera>();
            lookBack.fieldOfView = 62f;
            CityLightBuilder.ShowOutdoors(lookBack, 0.05f);
            lookBack.enabled = false;

            var bargeIn = mission.AddComponent<BargeIn>();
            SceneParts.Assign(bargeIn,
                ("settings", SceneParts.Load<BargeInSettings>("Assets/Data/Mission/RaftBargeIn.asset")),
                ("session", cleaning.Session),
                ("play", play),
                ("input", systems.Input),
                ("lines", FirstPersonBuilder.Dialogue("RaftBargeIn")),
                ("door", door),
                ("woman", woman),
                ("doorway", doorway.transform),
                ("cleaningView", cleaning.View),
                ("lookBack", lookBack));
            return bargeIn;
        }

        private static Material LoadMaterial(string name) => SceneParts.Load<Material>($"Assets/Materials/{name}.mat");
    }
}
