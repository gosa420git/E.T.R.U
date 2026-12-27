using Etru.Core;
using Etru.Driving;
using Etru.Mission;
using Etru.Mission.Ride;
using Etru.Route;
using Etru.UI;
using Etru.Walking;
using UnityEngine;
using UnityEngine.Rendering;

namespace Etru.EditorTools
{
    /// <summary>The city between the jobs. Now it leads from the office to the post office.</summary>
    internal static class CityBuilder
    {
        public const string ScenePath = "Assets/Scenes/City.unity";

        private const float ViewDistance = 700f;
        private const float DrivingWest = 270f;
        private static readonly Color Sky = new(0.66f, 0.8f, 0.9f);

        public static void Build()
        {
            SceneParts.Sun();
            Transform island = IslandBuilder.Build();
            BuildOffice(island);
            Interactable postDoor = BuildPostOffice(island);

            // On the right side of the street in front of the office, ready to go west.
            Vector2 officeFront = CityPlan.OfficeFront;
            var vanPlace = new Vector2(officeFront.x - 1f, LaneBefore(officeFront));
            Van van = VanBuilder.Build(IslandBuilder.ToWorld(vanPlace), DrivingWest);
            Interactable vanDoors = FirstPersonBuilder.MakeInteractable(van.gameObject, "use.van", isAvailable: true);

            Vector2 postFront = CityPlan.PostFront;
            Transform parking = BuildParking(island, new Vector2(postFront.x, LaneBefore(postFront)));
            GoalMarker marker = BuildMarker();

            SceneSystems systems = SceneSystems.Build(MissionScenes.MissionTexts, MissionScenes.CleaningTexts);
            SceneParts.Assign(systems.Input.gameObject.AddComponent<ShadowRange>(),
                ("settings", LoadSettings<ShadowSettings>("CityShadows")));

            Walker walker = FirstPersonBuilder.BuildWalker(
                IslandBuilder.ToWorld(officeFront + new Vector2(1.5f, -0.6f)), 190f);
            ShowOutdoors(walker.GetComponentInChildren<Camera>(), 0.1f);

            var missionObject = new GameObject("City Mission");
            FirstPersonPlay play = FirstPersonBuilder.BuildPlay(missionObject, systems, walker);
            VanRide ride = BuildRide(missionObject, systems, play, walker, van, vanDoors);
            SceneParts.Assign(missionObject.AddComponent<CityMission>(),
                ("settings", LoadSettings<RouteSettings>("RouteSettings")),
                ("play", play),
                ("pointerLock", systems.PointerLock),
                ("ride", ride),
                ("van", van.transform),
                ("marker", marker),
                ("departure", FirstPersonBuilder.Dialogue("CityDeparture")),
                ("arrival", FirstPersonBuilder.Dialogue("CityArrival")),
                ("vanMark", SceneParts.Child("Mark", van.transform, Vector3.up * 3.3f).transform),
                ("parking", parking),
                ("doorMark", SceneParts.Child("Mark", postDoor.transform.parent, new Vector3(0f, 3f, -1f)).transform),
                ("door", postDoor));

            FirstPersonBuilder.BuildHud(play, systems, "city.start");
            // Below the pause screen of the mission display.
            SceneParts.Hud<RouteHud>("Route HUD", null, "Assets/UI/RouteHud.uxml", 0,
                ("play", play), ("ride", ride), ("van", van), ("marker", marker), ("localizer", systems.Localizer));
        }

        /// <summary>Middle of the lane next to a house on the north side of its street.</summary>
        private static float LaneBefore(Vector2 front) =>
            front.y - CityPlan.SidewalkWidth - CityPlan.RoadHalfWidth + CityPlan.LaneOffset;

        private static VanRide BuildRide(
            GameObject mission, SceneSystems systems, FirstPersonPlay play, Walker walker, Van van, Interactable vanDoors)
        {
            GameObject viewObject = SceneParts.Child(
                "Van Camera", null, new Vector3(0f, 5f, 0f), typeof(Camera), typeof(AudioListener));
            viewObject.tag = "MainCamera";
            var view = viewObject.GetComponent<Camera>();
            view.fieldOfView = 62f;
            ShowOutdoors(view, 0.2f);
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

        private static void ShowOutdoors(Camera camera, float nearest)
        {
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Sky;
            camera.nearClipPlane = nearest;
            camera.farClipPlane = ViewDistance;
        }

        private static void BuildOffice(Transform island)
        {
            Transform office = BuildHouse("Office", island, CityPlan.OfficeFront, new Vector3(20f, 8f, 14f), "HouseLight");
            SceneParts.Sign("SignOffice", office, new Vector3(0f, 4.2f, -0.05f), 0f, new Vector2(8f, 2f));
        }

        private static Interactable BuildPostOffice(Transform island)
        {
            Transform post = BuildHouse("Post Office", island, CityPlan.PostFront, new Vector3(26f, 9f, 14f), "HouseMid");
            SceneParts.Sign("SignPost", post, new Vector3(0f, 4.6f, -0.05f), 0f, new Vector2(10f, 2.5f));
            return FirstPersonBuilder.MakeInteractable(
                SceneParts.FindDeep(post, "Door").gameObject, "use.postDoor", isAvailable: false);
        }

        /// <summary>A house with a door in the middle of its south side. Its origin is on the doorstep.</summary>
        private static Transform BuildHouse(string name, Transform island, Vector2 front, Vector3 size, string material)
        {
            Transform house = SceneParts.Child(name, island, IslandBuilder.ToWorld(front)).transform;
            SceneParts.Primitive(PrimitiveType.Cube, "Walls", house,
                new Vector3(0f, size.y * 0.5f - 0.1f, size.z * 0.5f), size, LoadMaterial(material));
            SceneParts.Decoration(PrimitiveType.Cube, "Roof", house,
                new Vector3(0f, size.y, size.z * 0.5f), new Vector3(size.x + 0.8f, 0.5f, size.z + 0.8f),
                LoadMaterial("HouseRoof"));
            SceneParts.Primitive(PrimitiveType.Cube, "Door", house,
                new Vector3(0f, 1.2f, 0f), new Vector3(1.8f, 2.4f, 0.12f), LoadMaterial("DoorBlue"));
            return house;
        }

        /// <summary>A painted frame on the road. The marker floats above its middle.</summary>
        private static Transform BuildParking(Transform island, Vector2 centre)
        {
            var paint = new FlatMesh();
            var half = new Vector2(3f, 1.5f);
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
