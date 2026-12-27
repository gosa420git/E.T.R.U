using Etru.Cleaning;
using Etru.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Etru.EditorTools
{
    /// <summary>The parts of a cleaning job that a scene has to connect to its mission.</summary>
    internal struct CleaningRig
    {
        /// <summary>Holds everything that only exists while he cleans. The dirt and the toilet are not in it.</summary>
        public GameObject Root;
        public GameObject Hud;
        public CleaningSession Session;
        public Transform Player;
        public Camera View;
        public GameObject Toilet;
    }

    /// <summary>
    /// Builds the toilet, its stains and the cleaning game around the origin. The toilet faces -Z,
    /// where the player stands, because its hinge and its drain are given in world space.
    /// </summary>
    internal static class CleaningRigBuilder
    {
        private const string ToiletPath = "Assets/Art/Models/wc_solja_v1.glb";
        private static readonly Vector3 Drain = new(0f, 0.2f, -0.115f);
        private const float LidStretch = 1.16f;

        /// <summary>Call it after the new scene is open, because opening a scene unloads assets.</summary>
        public static CleaningRig Build(SceneSystems systems)
        {
            GameObject toilet = BuildToilet(out Collider bowl, out ToiletCovers covers);
            StainGroup stains = BuildStains(bowl);
            return BuildGame(systems, toilet, stains, covers);
        }

        private static GameObject BuildToilet(out Collider bowlCollider, out ToiletCovers covers)
        {
            var model = SceneParts.Load<GameObject>(ToiletPath);
            var settings = SceneParts.Load<ToiletSettings>("Assets/Data/Cleaning/ToiletSettings.asset");
            var toilet = (GameObject)PrefabUtility.InstantiatePrefab(model);
            toilet.name = "Toilet";

            Transform bowl = SceneParts.FindDeep(toilet.transform, "Bowl");
            Transform tank = SceneParts.FindDeep(toilet.transform, "Tank");
            Transform seat = SceneParts.FindDeep(toilet.transform, "Seat");
            Transform lid = SceneParts.FindDeep(toilet.transform, "Lid");

            // Turned by measuring the model, so it does not depend on the importer's axis rules.
            Vector3 front = BoundsOf(bowl).center - BoundsOf(tank).center;
            front.y = 0f;
            toilet.transform.rotation = Quaternion.FromToRotation(front.normalized, Vector3.back)
                * toilet.transform.rotation;
            toilet.transform.position += Vector3.down * BoundsOf(bowl).min.y;

            // The lid of the model is too short for its seat and would leave a hole at the front.
            lid.localScale = Vector3.Scale(lid.localScale, new Vector3(1f, LidStretch, 1f));
            // The model has an open lid, and ToiletCovers expects both parts closed.
            lid.rotation = Quaternion.AngleAxis(-settings.LidOpenAngle, Vector3.right) * lid.rotation;

            foreach (MeshFilter part in toilet.GetComponentsInChildren<MeshFilter>())
            {
                part.gameObject.AddComponent<MeshCollider>().sharedMesh = part.sharedMesh;
                SurfaceKind kind = part.transform == bowl ? SurfaceKind.Bowl
                    : part.transform == seat || part.transform == lid ? SurfaceKind.Cover
                    : SurfaceKind.Neutral;
                SpraySurface surface = part.transform == bowl
                    ? part.gameObject.AddComponent<BowlSurface>()
                    : part.gameObject.AddComponent<SpraySurface>();
                SceneParts.Assign(surface, ("kind", kind));
            }

            SceneParts.Assign(bowl.GetComponent<BowlSurface>(), ("drain", Drain));

            covers = toilet.AddComponent<ToiletCovers>();
            SceneParts.Assign(covers, ("settings", settings), ("lid", lid), ("seat", seat));

            BuildWater(toilet.transform);
            bowlCollider = bowl.GetComponent<Collider>();
            return toilet;
        }

        private static void BuildWater(Transform toilet)
        {
            GameObject water = SceneParts.Primitive(PrimitiveType.Cylinder, "Water", null,
                Drain, new Vector3(0.11f, 0.001f, 0.11f),
                SceneParts.Load<Material>("Assets/Materials/Water.mat"));
            Object.DestroyImmediate(water.GetComponent<Collider>());
            water.transform.SetParent(toilet, worldPositionStays: true);
            SceneParts.Assign(water.AddComponent<BowlWater>(),
                ("settings", SceneParts.Load<WaterSettings>("Assets/Data/Cleaning/WaterSettings.asset")));
        }

        private static StainGroup BuildStains(Collider bowl)
        {
            var group = new GameObject("Stains", typeof(StainGroup)).GetComponent<StainGroup>();
            AddStain(group.transform, bowl, "Skid Mark Front", new Vector3(0.015f, 0.6f, -0.27f), 8f,
                new Vector2(0.1f, 0.2f), 1f);
            AddStain(group.transform, bowl, "Skid Mark Back", new Vector3(-0.02f, 0.6f, 0.005f), -12f,
                new Vector2(0.1f, 0.13f), 5f);
            AddStain(group.transform, bowl, "Spot Side", new Vector3(0.115f, 0.6f, -0.13f), 0f,
                new Vector2(0.08f, 0.11f), 9f);
            return group;
        }

        private static void AddStain(
            Transform group, Collider bowl, string name, Vector3 position, float turn, Vector2 size, float seed)
        {
            GameObject stain = SceneParts.Child(name, group, position, typeof(Stain));
            stain.transform.localRotation = Quaternion.Euler(0f, turn, 0f);
            var meshRenderer = stain.GetComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = SceneParts.Load<Material>("Assets/Materials/Stain.mat");
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
            SceneParts.Assign(stain.GetComponent<Stain>(),
                ("settings", SceneParts.Load<StainSettings>("Assets/Data/Cleaning/FreshStain.asset")),
                ("targetSurface", bowl),
                ("size", size),
                ("seed", seed));
        }

        private static CleaningRig BuildGame(
            SceneSystems systems, GameObject toilet, StainGroup stains, ToiletCovers covers)
        {
            Transform root = new GameObject("Cleaning").transform;
            var flowSettings = SceneParts.Load<FlowSettings>("Assets/Data/Cleaning/FlowSettings.asset");
            var streamSettings = SceneParts.Load<StreamSettings>("Assets/Data/Cleaning/StreamSettings.asset");

            Transform player = SceneParts.Child("Gordan", root, new Vector3(0f, 0f, -0.75f)).transform;

            GameObject cameraObject = SceneParts.Child(
                "Camera", player, new Vector3(0f, 1.6f, 0f), typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.localRotation = Quaternion.Euler(60f, 0f, 0f);
            var camera = cameraObject.GetComponent<Camera>();
            camera.fieldOfView = 50f;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 50f;
            RoomLightBuilder.UseLook(camera);

            SceneParts.Belly(player);

            GameObject nozzle = SceneParts.Child("Nozzle", player, new Vector3(0f, 0.88f, 0.03f), typeof(StreamEmitter));
            StreamView view = BuildStreamView(root);
            var emitter = nozzle.GetComponent<StreamEmitter>();
            SceneParts.Assign(emitter, ("settings", streamSettings), ("view", view));

            var aim = player.gameObject.AddComponent<StreamAim>();
            SceneParts.Assign(aim, ("settings", streamSettings), ("nozzle", nozzle.transform),
                ("cameraRig", cameraObject.transform));

            var approach = player.gameObject.AddComponent<PlayerApproach>();
            SceneParts.Assign(approach, ("settings", flowSettings));

            var splatMaterial = SceneParts.Load<Material>("Assets/Materials/Splat.mat");
            var splats = new GameObject("Splats", typeof(SplatPainter)).GetComponent<SplatPainter>();
            SceneParts.Assign(splats,
                ("settings", SceneParts.Load<SplatSettings>("Assets/Data/Cleaning/SplatSettings.asset")),
                ("material", splatMaterial));

            var drips = new GameObject("Drips", typeof(DripPainter)).GetComponent<DripPainter>();
            SceneParts.Assign(drips,
                ("settings", SceneParts.Load<DripSettings>("Assets/Data/Cleaning/DripSettings.asset")),
                ("splats", splats),
                ("material", splatMaterial),
                ("drain", Drain));
            SceneParts.Assign(covers, ("drips", drips));

            var session = SceneParts.Child("Cleaning Session", root, Vector3.zero, typeof(CleaningSession))
                .GetComponent<CleaningSession>();
            SceneParts.Assign(session,
                ("bladderSettings", SceneParts.Load<BladderSettings>("Assets/Data/Cleaning/BladderSettings.asset")),
                ("flowSettings", flowSettings),
                ("rules", SceneParts.Load<CleaningRules>("Assets/Data/Cleaning/CleaningRules.asset")),
                ("input", systems.Input),
                ("pointerLock", systems.PointerLock),
                ("aim", aim),
                ("approach", approach),
                ("emitter", emitter),
                ("stains", stains),
                ("splats", splats),
                ("drips", drips),
                ("covers", covers),
                ("water", toilet.GetComponentInChildren<BowlWater>()));

            var hud = SceneParts.Hud<CleaningHud>("Cleaning HUD", root, "Assets/UI/CleaningHud.uxml", 0,
                ("session", session), ("input", systems.Input), ("localizer", systems.Localizer));

            return new CleaningRig
            {
                Root = root.gameObject,
                Hud = hud.gameObject,
                Session = session,
                Player = player,
                View = camera,
                Toilet = toilet
            };
        }

        private static StreamView BuildStreamView(Transform root)
        {
            var material = SceneParts.Load<Material>("Assets/Materials/Stream.mat");

            GameObject stream = SceneParts.Child("Stream", root, Vector3.zero, typeof(LineRenderer), typeof(StreamView));
            var line = stream.GetComponent<LineRenderer>();
            line.sharedMaterial = material;
            line.numCapVertices = 4;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.positionCount = 0;

            GameObject dropletObject = SceneParts.Child("Droplets", stream.transform, Vector3.zero, typeof(ParticleSystem));
            var droplets = dropletObject.GetComponent<ParticleSystem>();

            ParticleSystem.MainModule main = droplets.main;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.12f, 0.3f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.25f, 0.7f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.003f, 0.007f);
            main.gravityModifier = 0.6f;
            main.maxParticles = 60;

            ParticleSystem.EmissionModule emission = droplets.emission;
            emission.rateOverTime = 70f;

            ParticleSystem.ShapeModule shape = droplets.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 45f;
            shape.radius = 0.004f;

            var dropletRenderer = dropletObject.GetComponent<ParticleSystemRenderer>();
            dropletRenderer.sharedMaterial = material;
            dropletRenderer.shadowCastingMode = ShadowCastingMode.Off;

            var view = stream.GetComponent<StreamView>();
            SceneParts.Assign(view, ("droplets", droplets));
            return view;
        }

        private static Bounds BoundsOf(Transform part) => part.GetComponent<MeshRenderer>().bounds;
    }
}
