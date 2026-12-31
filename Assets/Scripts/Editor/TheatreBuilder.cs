using Etru.Cleaning;
using Etru.Mission;
using Etru.Theatre;
using Etru.Tutorial;
using Etru.UI;
using Etru.Walking;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.EditorTools
{
    /// <summary>
    /// The theatre during the play: the foyer that Gordan comes into from the street, the toilet of the job at the
    /// origin, and the hall with the stage on the other side of the toilet's right wall. The usher stands at the
    /// doorway of the hall; Gordan can look in, but not go in. The people are Tripo characters: the audience sits
    /// in the rows (their legs are below the floor), and three of the pedestrians stand on the stage as actors
    /// until the theatre has its own.
    /// </summary>
    internal static class TheatreBuilder
    {
        public const string ScenePath = "Assets/Scenes/Theatre.unity";

        private const float DoorWidth = 0.95f;
        private const float DoorHeight = 2.1f;
        private const float UsherHeight = 1.65f;
        /// <summary>How far a seated person sinks, so that a standing model looks seated behind the seat backs.</summary>
        private const float SitDown = 0.42f;

        /// <summary>The usher stands next to the doorway of the hall and looks into the foyer.</summary>
        private static readonly Vector3 UsherSpot = new(1.0f, 0f, -7.75f);
        /// <summary>Where the usher stands in the open door of the toilet when he throws Gordan out.</summary>
        private static readonly Vector3 Doorway = new(0.12f, 0f, ToiletRoomBuilder.FrontZ - 0.55f);

        /// <summary>(row, seat, model, height). Rows count from the back, seats from the left.</summary>
        private static readonly (int row, int seat, string model, float height)[] Audience =
        {
            (8, 2, "bakica", 1.55f), (8, 6, "debeljko", 1.72f), (8, 13, "zena-kovrdzava", 1.66f), (8, 17, "deda", 1.7f),
            (7, 4, "mrsavi-visoki-zeleni", 1.85f), (7, 11, "zena-sport-krupna", 1.7f), (7, 19, "mrsava-crvenaHaljina", 1.68f),
            (6, 1, "mrsava-crvenaHaljina", 1.68f), (6, 8, "deda", 1.7f), (6, 15, "bakica", 1.55f),
            (5, 5, "zena-kovrdzava", 1.66f), (5, 14, "debeljko", 1.72f), (4, 3, "zena-sport-krupna", 1.7f),
            (4, 12, "mrsavi-visoki-zeleni", 1.85f), (3, 7, "deda", 1.7f), (2, 16, "zena-kovrdzava", 1.66f),
            (1, 9, "bakica", 1.55f), (0, 18, "debeljko", 1.72f)
        };

        /// <summary>Placeholders until the theatre has its own actors: (x, z, model, height) on the stage.</summary>
        private static readonly (float x, float z, string model, float height)[] Actors =
        {
            (16.4f, -5.0f, "mrsava-crvenaHaljina", 1.68f), (17.4f, -2.9f, "deda", 1.7f),
            (16.2f, -0.6f, "mrsavi-visoki-zeleni", 1.85f)
        };

        public static void Build()
        {
            RoomLightBuilder.Build();
            ToiletRoomBuilder.Build(DoorWidth, DoorHeight, TheatreModel.ToiletFile);
            Transform inside = BuildInside();
            SwingDoor door = BuildToiletDoor(inside);
            Transform usherBody = BuildPerson(inside, "Usher", "niski-poslovni", UsherSpot, -90f, UsherHeight);
            Interactable usher = MakeUsherTalkable(usherBody);
            BuildAudience(inside);

            SceneSystems systems = SceneSystems.Build(
                MissionScenes.MissionTexts, MissionScenes.CleaningTexts, MissionScenes.TheatreTexts);
            CleaningRig cleaning = CleaningRigBuilder.Build(systems, ToiletJob.Theatre);

            // He has just come in from the street.
            Walker walker = FirstPersonBuilder.BuildWalker(
                new Vector3(TheatreModel.StreetDoorX, 0f, TheatreModel.FoyerFront + 0.9f), 10f);
            RoomLightBuilder.UseLook(walker.GetComponentInChildren<Camera>());

            var missionObject = new GameObject("Theatre Mission");
            FirstPersonPlay play = FirstPersonBuilder.BuildPlay(missionObject, systems, walker);
            CleaningJob job = CleaningJobBuilder.Build(missionObject, play, systems, walker, cleaning,
                "report.place.theatre", "theatre.end", usesCarriedBladder: true, endsWithCard: true,
                cleaningTips: new[] { Tips.Fart, Tips.Squeeze });
            SceneParts.Assign(missionObject.AddComponent<TheatreMission>(),
                ("play", play),
                ("pointerLock", systems.PointerLock),
                ("job", job),
                ("usher", usher),
                ("toiletDoor", FirstPersonBuilder.MakeInteractable(door.gameObject, "use.theatreToiletDoor", isAvailable: true)),
                ("toiletDoorHinge", door),
                ("arrival", FirstPersonBuilder.Dialogue("TheatreEntrance")),
                ("usherTalk", FirstPersonBuilder.Dialogue("TheatreUsher")));

            BargeIn ejection = BuildEjection(missionObject, systems, play, cleaning, door, usherBody);
            TheatreNoise noise = BuildNoise(missionObject, systems, play, cleaning, ejection);

            FirstPersonBuilder.BuildHud(play, systems, "theatre.start", cleaning.Session);
            SceneParts.Hud<BargeInHud>("Ejection HUD", null, "Assets/UI/BargeInHud.uxml", 1,
                ("bargeIn", ejection), ("play", play), ("localizer", systems.Localizer), ("penaltyKey", "theatre.ejected"));
            // The noise of the hall stands in the room right of the toilet. Its document stays on, the panel only
            // shows with the cleaning.
            UIDocument noisePanel = WorldPanelBuilder.Build("Theatre Noise Panel", cleaning.Root.transform, null,
                CleaningRigBuilder.FloorPanelRight, new Vector3(75f, -15f, 0f), CleaningRigBuilder.PanelSize, 560,
                "Assets/UI/TheatreNoise.uxml");
            // Above the cleaning display, below the start and pause screens and the inspector's paper.
            SceneParts.Hud<TheatreHud>("Theatre HUD", null, "Assets/UI/TheatreHud.uxml", 0,
                ("noise", noise), ("settings", LoadSettings()), ("usher", ejection), ("localizer", systems.Localizer),
                ("noisePanel", noisePanel));
        }

        private static TheatreSettings LoadSettings() =>
            SceneParts.Load<TheatreSettings>("Assets/Data/Theatre/TheatreSettings.asset");

        /// <summary>The model of the foyer and the hall, the boxes that stop Gordan, the lamps and the signs.</summary>
        private static Transform BuildInside()
        {
            Transform inside = new GameObject("Foyer And Hall").transform;
            RoomModelBuilder.PlaceRoom(TheatreModel.InsideFile, inside);
            BuildCollision(inside);

            Vector2 foyerLamp = TheatreModel.FoyerLamp;
            RoomLightBuilder.Lamp(inside, new Vector3(foyerLamp.x, TheatreModel.FoyerTop - 0.8f, foyerLamp.y), 7f, 1.4f);
            foreach (Vector2 chandelier in TheatreModel.Chandeliers)
            {
                RoomLightBuilder.Lamp(inside,
                    new Vector3(chandelier.x, TheatreModel.HallTop - 1.7f, chandelier.y), 12f, 1.6f);
            }

            // The stage is the brightest place in the hall.
            RoomLightBuilder.Lamp(inside, new Vector3(TheatreModel.StageFront + 1.5f, 4.5f, -2.9f), 9f, 2.2f);
            const float foyerMiddleZ = (TheatreModel.FoyerFront + TheatreModel.FoyerBack) * 0.5f;
            RoomLightBuilder.Reflections(inside,
                new Vector3((TheatreModel.FoyerLeft + TheatreModel.FoyerRight) * 0.5f, TheatreModel.FoyerTop * 0.5f, foyerMiddleZ),
                new Vector3(TheatreModel.FoyerRight - TheatreModel.FoyerLeft, TheatreModel.FoyerTop,
                    TheatreModel.FoyerBack - TheatreModel.FoyerFront));

            SceneParts.Sign("SignToilet", inside,
                new Vector3(0f, DoorHeight + 0.42f, TheatreModel.FoyerBack - 0.06f), 0f, new Vector2(0.7f, 0.35f));
            // The posters: tonight's play (its scenery is the castle on the stage) and the next one.
            SceneParts.Sign("SignTheatrePoster", inside, TheatreModel.ToiletPoster.middle, 0f, TheatreModel.ToiletPoster.size);
            SceneParts.Sign("SignTheatrePoster", inside, TheatreModel.FoyerPosters[0].middle, 0f, TheatreModel.FoyerPosters[0].size);
            SceneParts.Sign("SignTheatrePosterNext", inside, TheatreModel.FoyerPosters[1].middle, 0f,
                TheatreModel.FoyerPosters[1].size);
            return inside;
        }

        /// <summary>
        /// Gordan only walks in the foyer. The doorway of the hall is closed by the rope and the usher, so the hall
        /// needs no walls of its own to stop him.
        /// </summary>
        private static void BuildCollision(Transform inside)
        {
            Transform blockers = SceneParts.Child("Blockers", inside, Vector3.zero).transform;
            const float left = TheatreModel.FoyerLeft;
            const float right = TheatreModel.FoyerRight;
            const float front = TheatreModel.FoyerFront;
            const float back = TheatreModel.FoyerBack;
            const float height = TheatreModel.FoyerTop;
            const float wall = RoomModelBuilder.WallThickness;

            RoomModelBuilder.Blocker("Floor", blockers,
                new Vector3((left + TheatreModel.HallRight) * 0.5f, -0.25f, (front + TheatreModel.HallBack) * 0.5f),
                new Vector3(TheatreModel.HallRight - left, 0.5f, TheatreModel.HallBack - front));
            RoomModelBuilder.Blocker("Wall Street", blockers,
                new Vector3((left + right) * 0.5f, height * 0.5f, front - wall * 0.5f), new Vector3(right - left, height, wall));
            RoomModelBuilder.Blocker("Wall Left", blockers,
                new Vector3(left - wall * 0.5f, height * 0.5f, (front + back) * 0.5f), new Vector3(wall, height, back - front));

            // The back wall: the toilet room fills its middle and has its own front wall with the door.
            const float toiletHalf = ToiletRoomBuilder.Size * 0.5f;
            RoomModelBuilder.Blocker("Wall Back Left", blockers,
                new Vector3((left - toiletHalf) * 0.5f, height * 0.5f, back + wall * 0.5f),
                new Vector3(-toiletHalf - left, height, wall));
            RoomModelBuilder.Blocker("Wall Back Right", blockers,
                new Vector3((toiletHalf + right) * 0.5f + wall * 0.5f, height * 0.5f, back + wall * 0.5f),
                new Vector3(right - toiletHalf + wall, height, wall));

            // The wall to the hall, on both sides of the doorway, and the rope across it.
            const float doorFrom = TheatreModel.HallDoorFromZ;
            const float doorTo = TheatreModel.HallDoorToZ;
            RoomModelBuilder.Blocker("Wall Hall Front", blockers,
                new Vector3(right + wall * 0.5f, height * 0.5f, (front + doorFrom) * 0.5f),
                new Vector3(wall, height, doorFrom - front));
            RoomModelBuilder.Blocker("Wall Hall Back", blockers,
                new Vector3(right + wall * 0.5f, height * 0.5f, (doorTo + back) * 0.5f),
                new Vector3(wall, height, back - doorTo));
            RoomModelBuilder.Blocker("Rope", blockers,
                new Vector3(right - 0.4f, 0.6f, (doorFrom + doorTo) * 0.5f), new Vector3(0.3f, 1.2f, doorTo - doorFrom));

            RoomModelBuilder.Blocker("Cloakroom", blockers, TheatreModel.CloakroomCentre, TheatreModel.CloakroomSize);
            RoomModelBuilder.Blocker("Bust", blockers, TheatreModel.BustCentre, new Vector3(0.6f, 1.6f, 0.6f));
            RoomModelBuilder.Blocker("Sofa", blockers, TheatreModel.SofaCentre, new Vector3(1.7f, 0.9f, 0.8f));
        }

        private static SwingDoor BuildToiletDoor(Transform inside)
        {
            GameObject hinge = SceneParts.Child("Toilet Door", inside,
                new Vector3(-DoorWidth * 0.5f, 0f, ToiletRoomBuilder.FrontZ), typeof(SwingDoor));
            // The model has its origin at the hinge. From the inside it is a part of the wall.
            RoomModelBuilder.Place("vrata", hinge.transform);
            ToiletRoomBuilder.MakeSprayable(hinge.transform);

            var door = hinge.GetComponent<SwingDoor>();
            SceneParts.Assign(door,
                ("settings", SceneParts.Load<DoorSettings>("Assets/Data/Walking/DoorSettings.asset")));
            return door;
        }

        private static Interactable MakeUsherTalkable(Transform usher)
        {
            // He is talked to from the foyer, so the place to use reaches a little towards Gordan.
            RoomModelBuilder.Blocker("Talk Area", usher, new Vector3(0f, 1.3f, 0.35f), new Vector3(0.6f, 0.6f, 0.4f));
            return FirstPersonBuilder.MakeInteractable(usher.gameObject, "use.theatreUsher", isAvailable: true);
        }

        /// <summary>The audience in the rows and the actors on the stage. Nobody here can be talked to.</summary>
        private static void BuildAudience(Transform inside)
        {
            Transform hall = SceneParts.Child("People", inside, Vector3.zero).transform;
            foreach ((int row, int seat, string model, float height) in Audience)
            {
                var place = new Vector3(TheatreModel.Rows[row] + 0.02f, -SitDown, TheatreModel.Seats[seat]);
                BuildPerson(hall, "Audience", model, place, 90f, height, blocks: false);
            }

            foreach ((float x, float z, string model, float height) in Actors)
            {
                BuildPerson(hall, "Actor", model, new Vector3(x, TheatreModel.StageHeight, z), -90f, height, blocks: false);
            }
        }

        /// <summary>A Tripo character standing still. The models are one unit tall and look along +Z.</summary>
        private static Transform BuildPerson(Transform parent, string name, string model, Vector3 position, float turn,
            float height, bool blocks = true)
        {
            GameObject person = SceneParts.Child(name, parent, position);
            person.transform.localRotation = Quaternion.Euler(0f, turn, 0f);
            Transform body = RoomModelBuilder.Place(model + "-3Dmodel", person.transform);
            body.localScale *= height;
            if (blocks)
            {
                RoomModelBuilder.Blocker("Body", person.transform,
                    new Vector3(0f, height * 0.5f, 0f), new Vector3(0.6f, height, 0.45f));
            }

            return person.transform;
        }

        /// <summary>
        /// When the audience has run out of warnings, the usher opens the door of the toilet and throws Gordan out.
        /// A second camera turns Gordan's head to him, as on the raft.
        /// </summary>
        private static BargeIn BuildEjection(GameObject mission, SceneSystems systems, FirstPersonPlay play,
            CleaningRig cleaning, SwingDoor door, Transform usher)
        {
            GameObject doorway = SceneParts.Child("Doorway", cleaning.Root.transform, Doorway);
            doorway.transform.localRotation = Quaternion.identity;

            GameObject viewObject = SceneParts.Child("Look Back Camera", cleaning.Root.transform,
                cleaning.View.transform.position, typeof(Camera));
            var lookBack = viewObject.GetComponent<Camera>();
            lookBack.fieldOfView = 62f;
            lookBack.nearClipPlane = 0.05f;
            RoomLightBuilder.UseLook(lookBack);
            lookBack.enabled = false;

            var ejection = mission.AddComponent<BargeIn>();
            SceneParts.Assign(ejection,
                ("settings", SceneParts.Load<BargeInSettings>("Assets/Data/Mission/TheatreUsher.asset")),
                ("session", cleaning.Session),
                ("play", play),
                ("input", systems.Input),
                ("lines", FirstPersonBuilder.Dialogue("TheatreEject")),
                ("door", door),
                ("comesWhenTimeRunsOut", false),
                ("throwsHimOut", true),
                ("woman", usher),
                ("doorway", doorway.transform),
                ("cleaningView", cleaning.View),
                ("lookBack", lookBack));
            return ejection;
        }

        /// <summary>The play behind the wall, Gordan's gas and the audience, and the slots for their sounds.</summary>
        private static TheatreNoise BuildNoise(GameObject mission, SceneSystems systems, FirstPersonPlay play,
            CleaningRig cleaning, BargeIn ejection)
        {
            Transform drain = SceneParts.Child("Drain", cleaning.Root.transform, CleaningRigBuilder.Drain).transform;
            var noise = mission.AddComponent<TheatreNoise>();
            SceneParts.Assign(noise,
                ("settings", LoadSettings()),
                ("play", play),
                ("session", cleaning.Session),
                ("input", systems.Input),
                ("usher", ejection),
                ("drain", drain));

            // The hall is heard through the wall on the right; the farts and the hissing are right next to him.
            AudioSource hall = SceneParts.Child("Hall Sound", mission.transform,
                new Vector3(TheatreModel.HallLeft + 4f, 1.5f, -2f), typeof(AudioSource)).GetComponent<AudioSource>();
            AudioSource near = SceneParts.Child("Near Sound", mission.transform, Vector3.zero, typeof(AudioSource))
                .GetComponent<AudioSource>();
            hall.playOnAwake = false;
            near.playOnAwake = false;
            SceneParts.Assign(mission.AddComponent<TheatreAudio>(), ("noise", noise), ("hall", hall), ("near", near));
            return noise;
        }
    }
}
