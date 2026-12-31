using Etru.Core;
using Etru.Driving;
using Etru.Food;
using Etru.Mission;
using Etru.Mission.Ride;
using Etru.Route;
using Etru.UI;
using Etru.Walking;
using UnityEngine;
using UnityEngine.Rendering;

namespace Etru.EditorTools
{
    /// <summary>
    /// The city between the jobs. One scene serves every leg of the story: from the office to the post office,
    /// from there to the pub, from the pub to the raft, and on the morning after from the office past the food stand
    /// to the theatre. <see cref="Journey"/> picks the leg.
    /// </summary>
    internal static class CityBuilder
    {
        public const string ScenePath = "Assets/Scenes/City.unity";

        private const float East = 90f;
        private const float West = 270f;

        /// <summary>The model made by Tools/Models/etru_models/food_stand.py and its part.</summary>
        private const string FoodStandFile = "meksicki_stand";
        private const string FoodStandPart = "Food Stand";

        public static void Build()
        {
            CityLightBuilder.Build();
            Transform island = IslandBuilder.Build();
            BuildBigOffice(island);
            Transform office = BuildOffice(island);
            Transform post = BuildPost(island);
            Transform pub = BuildPub(island);
            Transform raft = BuildRaft(island);
            Transform theatre = BuildTheatre(island);
            FoodStand stand = BuildFoodStand(island);

            Vector2 officeFront = CityPlan.OfficeFront;
            // On the right side of the street in front of the office, ready to go west.
            Van van = VanBuilder.Build(IslandBuilder.ToWorld(LaneBefore(officeFront)), West);
            Interactable vanDoors = FirstPersonBuilder.MakeInteractable(van.gameObject, "use.van", isAvailable: true);
            GoalMarker marker = BuildMarker();

            SceneSystems systems = SceneSystems.Build(
                MissionScenes.MissionTexts, MissionScenes.CleaningTexts, MissionScenes.RaftTexts, MissionScenes.FoodTexts);
            SceneParts.Assign(systems.Input.gameObject.AddComponent<ShadowRange>(),
                ("settings", LoadSettings<ShadowSettings>("CityShadows")));

            // The mission moves him and the van to the start of the leg.
            Walker walker = FirstPersonBuilder.BuildWalker(IslandBuilder.ToWorld(WalkerPlace(officeFront)), 190f);
            CityLightBuilder.ShowOutdoors(walker.GetComponentInChildren<Camera>(), 0.1f);

            Transform postParking = BuildParking(island, LaneBefore(CityPlan.PostFront));
            Transform pubParking = BuildParking(island, LaneBefore(CityPlan.PubFront));
            Transform raftParking = BuildParking(island, CityPlan.RaftParking, 90f);
            Transform theatreParking = BuildParking(island, CityPlan.TheatreParking, 90f);
            Transform officeParking = BuildParking(island, LaneBefore(officeFront));
            Interactable pubDoor = Door(pub, "use.pubDoor");
            CityDestination[] destinations =
            {
                BuildDestination("Way To The Post Office", Journey.Leg.ToPostOffice, island,
                    LegStart(island, officeFront, 190f, LaneBefore(officeFront), West),
                    postParking, Door(post, "use.postDoor"), GameScenes.PostOffice, Above(post),
                    "objective.drive", "objective.postDoor", "CityDeparture", "CityArrival"),
                BuildDestination("Way To The Pub", Journey.Leg.ToPub, island,
                    LegStart(island, CityPlan.PostFront, 180f, LaneBefore(CityPlan.PostFront), East),
                    pubParking, pubDoor, GameScenes.Pub, Above(pub),
                    "objective.drivePub", "objective.pubDoor", "PubDeparture", "PubArrival"),
                BuildDestination("Way To The Raft", Journey.Leg.ToRaft, island,
                    LegStart(island, CityPlan.PubFront, 180f, LaneBefore(CityPlan.PubFront), West),
                    raftParking, RaftGate(raft), GameScenes.Raft, raft.TransformPoint(RaftModel.GateCentre + Vector3.up * 2f),
                    "objective.driveRaft", "objective.raftGate", "RaftDeparture", "RaftArrival"),
                BuildDestination("Way To The Theatre", Journey.Leg.ToTheatre, island,
                    LegStart(island, officeFront, 85f, LaneBefore(officeFront), West),
                    theatreParking, TheatreDoor(theatre), GameScenes.Theatre, Above(theatre),
                    "objective.driveTheatre", "objective.theatreDoor", "TheatreDeparture", "TheatreArrival"),
                // After the raft he sleeps at home; in the morning he starts at his door on the roundabout.
                BuildDestination("Way To The Office", Journey.Leg.ToOffice, island, HomeStart(island),
                    officeParking, Door(office, "use.officeDoor"), GameScenes.BossToilet, Above(office),
                    "objective.driveOffice", "objective.officeDoor", "HomeDeparture", "HomeArrival")
            };
            // He eats at the stand in front of the office before he can get into the van.
            SceneParts.Assign(destinations[3], ("stand", stand));
            // Goša (Dec 30): no more holding it from the pub to the raft, so the bladder never leaks on the way.
            RoadMap roads = BuildRoadMap();

            var missionObject = new GameObject("City Mission");
            FirstPersonPlay play = FirstPersonBuilder.BuildPlay(missionObject, systems, walker);
            VanRide ride = BuildRide(missionObject, systems, play, walker, van, vanDoors);
            SceneParts.Assign(missionObject.AddComponent<CityMission>(),
                ("settings", LoadSettings<RouteSettings>("RouteSettings")),
                ("play", play),
                ("pointerLock", systems.PointerLock),
                ("ride", ride),
                ("walker", walker),
                ("van", van),
                ("marker", marker),
                ("vanMark", SceneParts.Child("Mark", van.transform, Vector3.up * 3.3f).transform),
                ("destinations", destinations),
                ("pubDoor", pubDoor),
                ("pubStart", destinations[2]));

            FirstPersonBuilder.BuildHud(play, systems, "city.start");
            SceneParts.Hud<FoodHud>("Food HUD", null, "Assets/UI/FoodHud.uxml", 0,
                ("stand", stand), ("play", play), ("localizer", systems.Localizer));
            // Above the other displays and the tips, so the whole map covers them; below the pause menu.
            SceneParts.Hud<RouteHud>("Route HUD", null, "Assets/UI/RouteHud.uxml", 5,
                ("play", play), ("ride", ride), ("van", van), ("marker", marker), ("roads", roads),
                ("hud", SceneParts.Load<HudSettings>(FirstPersonBuilder.HudSettingsPath)),
                ("localizer", systems.Localizer),
                ("home", SceneParts.Child("Home On The Map", island,
                    IslandBuilder.ToWorld(HomeStreetBuilder.HouseFront)).transform),
                ("pub", pub), ("work", office));
        }

        /// <summary>
        /// Gordan at his front fence on the roundabout, the van in the outer lane in front of it, going round
        /// the way the traffic goes.
        /// </summary>
        private static (Transform walker, Transform van) HomeStart(Transform island)
        {
            Vector2 front = HomeStreetBuilder.HouseFront;
            Vector2 outward = (front - CityPlan.Roundabout).normalized;
            Vector2 lane = CityPlan.Roundabout + outward * (CityPlan.RoundaboutRadius + CityPlan.LaneOffset);
            // Counter-clockwise on the map, so at the south of the ring the van looks east.
            var ahead = new Vector2(-outward.y, outward.x);
            float vanTurn = Mathf.Atan2(ahead.x, ahead.y) * Mathf.Rad2Deg;
            float walkerTurn = Mathf.Atan2(-outward.x, -outward.y) * Mathf.Rad2Deg;
            Vector2 walkerPlace = front - outward * 1.2f + ahead * 1.5f;

            Transform walker = SceneParts.Child("Walker Start", island, IslandBuilder.ToWorld(walkerPlace)).transform;
            walker.localRotation = Quaternion.Euler(0f, walkerTurn, 0f);
            Transform van = SceneParts.Child("Van Start", island, IslandBuilder.ToWorld(lane)).transform;
            van.localRotation = Quaternion.Euler(0f, vanTurn, 0f);
            return (walker, van);
        }

        /// <summary>The roads of CityPlan for the mini map and its GPS.</summary>
        private static RoadMap BuildRoadMap()
        {
            var holder = new GameObject("Road Map", typeof(RoadMap));
            (Vector2[] nodes, int[] edges) = RoadMapBaker.Bake();
            var map = holder.GetComponent<RoadMap>();
            map.Bake(nodes, edges, CityPlan.Shore);
            return map;
        }

        /// <summary>Where he stands on the sidewalk after he came out of a door.</summary>
        private static Vector2 WalkerPlace(Vector2 front) => front + new Vector2(1.5f, -0.6f);

        /// <summary>Where Gordan and the van stand when a leg starts in front of a house.</summary>
        private static (Transform walker, Transform van) LegStart(
            Transform island, Vector2 front, float walkerTurn, Vector2 vanPlace, float vanTurn)
        {
            Transform walker = SceneParts.Child("Walker Start", island, IslandBuilder.ToWorld(WalkerPlace(front))).transform;
            walker.localRotation = Quaternion.Euler(0f, walkerTurn, 0f);
            Transform van = SceneParts.Child("Van Start", island, IslandBuilder.ToWorld(vanPlace)).transform;
            van.localRotation = Quaternion.Euler(0f, vanTurn, 0f);
            return (walker, van);
        }

        private static Interactable Door(Transform house, string promptKey) =>
            FirstPersonBuilder.MakeInteractable(SceneParts.FindDeep(house, "Door").gameObject, promptKey, isAvailable: false);

        /// <summary>The place in front of the door, above the heads, where the marker floats at the end.</summary>
        private static Vector3 Above(Transform house) => house.TransformPoint(new Vector3(0f, 3f, -1f));

        private static CityDestination BuildDestination(string name, Journey.Leg leg, Transform island,
            (Transform walker, Transform van) start, Transform parking, Interactable door, string scene, Vector3 end,
            string driveKey, string enterKey, string departure, string arrival)
        {
            GameObject holder = SceneParts.Child(name, island, end, typeof(CityDestination));
            start.walker.SetParent(holder.transform, worldPositionStays: true);
            start.van.SetParent(holder.transform, worldPositionStays: true);
            var destination = holder.GetComponent<CityDestination>();
            SceneParts.Assign(destination,
                ("leg", leg),
                ("walkerStart", start.walker),
                ("vanStart", start.van),
                ("parking", parking),
                ("scene", scene),
                ("driveKey", driveKey),
                ("enterKey", enterKey),
                ("departure", FirstPersonBuilder.Dialogue(departure)),
                ("arrival", FirstPersonBuilder.Dialogue(arrival)));
            if (door != null)
            {
                SceneParts.Assign(destination, ("door", door));
            }

            return destination;
        }

        /// <summary>Middle of the lane next to a house on the north side of its street.</summary>
        private static Vector2 LaneBefore(Vector2 front) =>
            new(front.x, front.y - CityPlan.SidewalkWidth - CityPlan.RoadHalfWidth + CityPlan.LaneOffset);

        private static VanRide BuildRide(
            GameObject mission, SceneSystems systems, FirstPersonPlay play, Walker walker, Van van, Interactable vanDoors)
        {
            GameObject viewObject = SceneParts.Child(
                "Van Camera", null, new Vector3(0f, 5f, 0f), typeof(Camera), typeof(AudioListener));
            viewObject.tag = "MainCamera";
            var view = viewObject.GetComponent<Camera>();
            view.fieldOfView = 62f;
            CityLightBuilder.ShowOutdoors(view, 0.2f);
            viewObject.SetActive(false);

            var chase = mission.AddComponent<ChaseCamera>();
            SceneParts.Assign(chase, ("settings", LoadSettings<ChaseSettings>("ChaseSettings")), ("van", van));

            var ride = mission.AddComponent<VanRide>();
            SceneParts.Assign(ride,
                ("settings", LoadSettings<RideSettings>("RideSettings")),
                ("play", play),
                ("input", systems.Input),
                ("walker", walker),
                ("van", van),
                ("vanDoors", vanDoors),
                ("chase", chase),
                ("view", view),
                ("exits", VanBuilder.BuildExits(van)));
            return ride;
        }

        /// <summary>The big office stands empty and is for sale. Gordan buys it in the full game.</summary>
        private static void BuildBigOffice(Transform island)
        {
            Transform office = BuildHouse("Big Office", island, CityPlan.BigOfficeFront, new Vector3(20f, 8f, 14f));
            SceneParts.Sign("SignForSale", office, new Vector3(0f, 4.2f, -0.05f), 0f, new Vector2(8f, 2f));
        }

        /// <summary>The boss's office: outside it is as small as the room in Office.unity, with the same windows.</summary>
        private static Transform BuildOffice(Transform island)
        {
            Transform office = BuildHouse("Small Office", island, CityPlan.OfficeFront, new Vector3(5.3f, 3.2f, 5.3f));
            // Its words are a placeholder, and the sign says so.
            SceneParts.Sign("SignSmallOffice", office, new Vector3(0f, 2.68f, -0.05f), 0f, new Vector2(2.95f, 0.59f));
            return office;
        }

        private static Transform BuildPost(Transform island)
        {
            Transform post = BuildHouse("Post Office", island, CityPlan.PostFront, new Vector3(26f, 9f, 14f));
            SceneParts.Sign("SignPost", post, new Vector3(0f, 4.6f, -0.05f), 0f, new Vector2(10f, 2.5f));
            return post;
        }

        /// <summary>The moto pub, with a row of bikes parked in front of it.</summary>
        private static Transform BuildPub(Transform island)
        {
            Transform pub = BuildHouse("Pub", island, CityPlan.PubFront, new Vector3(16f, 7f, 12f));
            SceneParts.Sign("SignPub", pub, new Vector3(0f, 4.2f, -0.05f), 0f, new Vector2(8f, 2f));
            // The bikes parked on the sidewalk in front of the moto pub (BIKES in landmarks.py). The middle stays free
            // for the way from the van to the door.
            GameObject model = pub.Find("Pub").gameObject;
            TownModels.Block(model, new Vector3(-5.2f, 0.6f, -1.35f), new Vector3(4.6f, 1.2f, 2f));
            TownModels.Block(model, new Vector3(4.5f, 0.6f, -1.35f), new Vector3(3.2f, 1.2f, 2f));
            return pub;
        }

        /// <summary>
        /// The raft lies in the sea at the end of the street down to the shore, with its gangway up to the sea wall.
        /// Its origin is the toilet of the women's cabin, as in Raft.unity.
        /// </summary>
        private static Transform BuildRaft(Transform island)
        {
            Transform raft = SceneParts.Child("Raft", island,
                IslandBuilder.ToWorld(CityPlan.RaftOrigin, -RaftModel.GroundHeight)).transform;
            raft.localRotation = Quaternion.Euler(0f, CityPlan.RaftTurn, 0f);
            GameObject model = TownModels.Place(RaftModel.File, RaftModel.Part, raft, Vector3.zero, Quaternion.identity);
            TownModels.Block(model, new Vector3(0f, 1.4f, (RaftModel.Front + RaftModel.Back) * 0.5f),
                new Vector3(RaftModel.Right - RaftModel.Left, 2.8f, RaftModel.Back - RaftModel.Front));
            SceneParts.Sign("SignRaft", raft, RaftModel.BarSign, 0f, RaftModel.BarSignSize);
            SceneParts.Sign("SignRaft", raft, RaftModel.GateSign, 0f, RaftModel.GateSignSize);
            // The women's toilet has a swinging door in Raft.unity (RaftBuilder.BuildToiletDoor). From the street the
            // same door is seen, closed.
            Transform toiletDoor = SceneParts.Child("Toilet Door", raft,
                new Vector3(-RaftModel.ToiletDoorWidth * 0.5f, 0f, ToiletRoomBuilder.FrontZ)).transform;
            RoomModelBuilder.Place("vrata", toiletDoor);
            return raft;
        }

        /// <summary>
        /// Mića's stand on the right of the small office, turned a little towards its door. Its counter is where
        /// Gordan orders the only dish, the bean burrito. The pictures of the name and the menu lie on the frames
        /// of the model.
        /// </summary>
        private static FoodStand BuildFoodStand(Transform island)
        {
            Transform stand = SceneParts.Child("Food Stand", island, IslandBuilder.ToWorld(CityPlan.FoodStandFront)).transform;
            stand.localRotation = Quaternion.Euler(0f, CityPlan.FoodStandTurn, 0f);
            GameObject model = TownModels.Place(
                FoodStandFile, FoodStandPart, stand, Vector3.up * IslandBuilder.SidewalkHeight, Quaternion.identity);
            // The cabinets and the back wall. The roof is high enough to walk under.
            TownModels.Block(model, new Vector3(0f, 1.2f, 0.9f), new Vector3(2.7f, 2.4f, 1.45f));
            SceneParts.Sign("SignFoodStand", stand, new Vector3(0f, 2.95f, -0.07f), 0f, new Vector2(2.3f, 0.62f));
            SceneParts.Sign("SignFoodMenu", stand, new Vector3(-1.85f, 1.15f, -0.34f), 0f, new Vector2(0.62f, 0.82f));
            // His Tripo model is scaled by the reach of his arms, not by his height: 1.9 makes him about 1.73 m tall.
            BuildPerson(stand, "Vendor", "prodavac-hrane", new Vector3(0f, 0.12f, 0.95f), 180f, 1.9f);

            GameObject counter = SceneParts.Child("Counter", stand, new Vector3(0f, 1.0f, 0.1f), typeof(BoxCollider));
            counter.GetComponent<BoxCollider>().size = new Vector3(2.6f, 0.8f, 0.45f);
            Interactable burrito = FirstPersonBuilder.MakeInteractable(counter, "use.burrito", isAvailable: false);

            var result = stand.gameObject.AddComponent<FoodStand>();
            SceneParts.Assign(result,
                ("settings", SceneParts.Load<FoodSettings>("Assets/Data/Food/FoodSettings.asset")),
                ("dishes", new Object[] { burrito }),
                ("markerPlace", SceneParts.Child("Marker Place", stand, new Vector3(0f, 4.3f, 0.2f)).transform),
                ("intro", FirstPersonBuilder.Dialogue("FoodStandIntro")),
                ("order", FirstPersonBuilder.Dialogue("FoodStandOrder")),
                ("onTab", FirstPersonBuilder.Dialogue("FoodStandOnTab")),
                ("afterMeal", FirstPersonBuilder.Dialogue("FoodStandAfter")));
            return result;
        }

        /// <summary>A Tripo character standing still. The models are one unit tall and look along +Z.</summary>
        private static void BuildPerson(Transform parent, string name, string model, Vector3 position, float turn, float height)
        {
            GameObject person = SceneParts.Child(name, parent, position);
            person.transform.localRotation = Quaternion.Euler(0f, turn, 0f);
            Transform body = RoomModelBuilder.Place(model + "-3Dmodel", person.transform);
            body.localScale *= height;
            RoomModelBuilder.Blocker("Body", person.transform,
                new Vector3(0f, height * 0.5f, 0f), new Vector3(0.6f, height, 0.45f));
        }

        /// <summary>
        /// The theatre on the west side of the west street, its columns looking at the street. Its origin is the
        /// middle of its front, on the line of the house fronts; the steps and the columns stand behind that line.
        /// </summary>
        private static Transform BuildTheatre(Transform island)
        {
            Transform theatre = SceneParts.Child("Theatre", island, IslandBuilder.ToWorld(CityPlan.TheatreFront)).transform;
            theatre.localRotation = Quaternion.Euler(0f, CityPlan.TheatreTurn, 0f);
            GameObject model = TownModels.Place(TheatreModel.OutsideFile, TheatreModel.OutsidePart, theatre,
                Vector3.up * IslandBuilder.SidewalkHeight, Quaternion.identity);
            Vector3 size = TheatreModel.OutsideSize;
            TownModels.Block(model, new Vector3(0f, size.y * 0.5f, size.z * 0.5f), size);
            SceneParts.Sign("SignTheatre", theatre, TheatreModel.FriezeSign, 0f, TheatreModel.FriezeSignSize);
            return theatre;
        }

        /// <summary>The middle door, used from the foot of the steps.</summary>
        private static Interactable TheatreDoor(Transform theatre)
        {
            GameObject door = SceneParts.Child("Door", theatre, TheatreModel.Entrance, typeof(BoxCollider));
            door.GetComponent<BoxCollider>().size = new Vector3(4f, 3.2f, 0.24f);
            return FirstPersonBuilder.MakeInteractable(door, "use.theatreDoor", isAvailable: false);
        }

        /// <summary>The arch over the steps to the gangway. Going through it leads onto the raft.</summary>
        private static Interactable RaftGate(Transform raft)
        {
            GameObject gate = SceneParts.Child("Gate", raft, RaftModel.GateCentre, typeof(BoxCollider));
            gate.GetComponent<BoxCollider>().size = new Vector3(1.8f, 2.4f, 0.4f);
            return FirstPersonBuilder.MakeInteractable(gate, "use.raftGate", isAvailable: false);
        }

        /// <summary>A building with a door in the middle of its south side. Its origin is on the doorstep.</summary>
        /// <param name="size">Its walls, as in Tools/Models/etru_models/landmarks.py.</param>
        private static Transform BuildHouse(string name, Transform island, Vector2 front, Vector3 size)
        {
            Transform house = SceneParts.Child(name, island, IslandBuilder.ToWorld(front)).transform;
            GameObject model = TownModels.Place(
                TownModels.Landmarks, name, house, Vector3.up * IslandBuilder.SidewalkHeight, Quaternion.identity);
            TownModels.Block(model, new Vector3(0f, size.y * 0.5f, size.z * 0.5f), size);

            // The door that is seen belongs to the model. This one only answers to the player.
            GameObject door = SceneParts.Child("Door", house, new Vector3(0f, 1.2f, -0.03f), typeof(BoxCollider));
            door.GetComponent<BoxCollider>().size = new Vector3(1.8f, 2.4f, 0.24f);
            return house;
        }

        /// <summary>A painted frame on the road. The marker floats above its middle.</summary>
        /// <param name="turn">0 for a frame along a road from west to east, 90 along a road from north to south.</param>
        private static Transform BuildParking(Transform island, Vector2 centre, float turn = 0f)
        {
            var paint = new FlatMesh();
            bool isAlongNorth = Mathf.Approximately(turn, 90f);
            var half = isAlongNorth ? new Vector2(1.5f, 3f) : new Vector2(3f, 1.5f);
            var corner = new Vector2(half.x, -half.y);
            paint.Strip(centre - half, centre - corner, 0.1f);
            paint.Strip(centre - corner, centre + half, 0.1f);
            paint.Strip(centre + half, centre + corner, 0.1f);
            paint.Strip(centre + corner, centre - half, 0.1f);
            paint.Build("Parking Place", island, 0.03f, LoadMaterial("Stream"));
            return SceneParts.Child("Parking", island, IslandBuilder.ToWorld(centre, 1.6f)).transform;
        }

        private static GoalMarker BuildMarker()
        {
            var marker = new GameObject("Goal Marker", typeof(GoalMarker));
            const float beamHeight = 60f;
            GameObject beam = SceneParts.Decoration(PrimitiveType.Cylinder, "Beam", marker.transform,
                new Vector3(0f, beamHeight * 0.5f + 1.2f, 0f), new Vector3(0.5f, beamHeight * 0.5f, 0.5f),
                LoadMaterial("GoalBeam"));
            beam.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

            Transform sign = SceneParts.Child("Sign", marker.transform, new Vector3(0f, 0.7f, 0f)).transform;
            GameObject diamond = SceneParts.Decoration(
                PrimitiveType.Cube, "Diamond", sign, Vector3.zero, Vector3.one * 0.55f, LoadMaterial("Stream"));
            // Stands on one of its corners.
            diamond.transform.localRotation = Quaternion.FromToRotation(Vector3.one, Vector3.up);
            diamond.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

            var result = marker.GetComponent<GoalMarker>();
            SceneParts.Assign(result, ("settings", LoadSettings<RouteSettings>("RouteSettings")), ("sign", sign));
            return result;
        }

        private static Material LoadMaterial(string name) => SceneParts.Load<Material>($"Assets/Materials/{name}.mat");

        private static T LoadSettings<T>(string name) where T : ScriptableObject =>
            SceneParts.Load<T>($"Assets/Data/Driving/{name}.asset");
    }
}
