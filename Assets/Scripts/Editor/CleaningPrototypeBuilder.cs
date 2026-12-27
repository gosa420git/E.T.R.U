using Etru.Cleaning;
using Etru.Core;
using Etru.Localization;
using Etru.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Etru.EditorTools
{
    /// <summary>
    /// Builds the grey-box cleaning scene from code, so its setup is repeatable and reviewable.
    /// The toilet stands at the origin with its front towards -Z, where the player is.
    /// </summary>
    public static class CleaningPrototypeBuilder
    {
        public const string ScenePath = "Assets/Scenes/CleaningPrototype.unity";

        private const string ToiletPath = "Assets/Art/Models/wc_solja_v1.glb";
        private const string PanelSettingsPath = "Assets/UI/HudPanelSettings.asset";
        private static readonly Vector3 Drain = new(0f, 0.2f, -0.115f);
        private const float LidStretch = 1.16f;
        private const float RoomSize = 3f;
        private const float WallHeight = 2.6f;
        private const float WallThickness = 0.1f;

        [MenuItem("E.T.R.U/1. Create Cleaning Prototype Scene", priority = 1)]
        public static void CreateScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            bool replacesScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null;
            if (replacesScene && !EditorUtility.DisplayDialog(
                    "E.T.R.U", "The scene already exists. Rebuild it and lose manual changes?", "Rebuild", "Cancel"))
            {
                return;
            }

            // Loaded first, so a missing asset stops the build before anything is created.
            var toiletModel = SceneParts.Load<GameObject>(ToiletPath);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildLight();
            BuildRoom();
            Collider bowl = BuildToilet(toiletModel, out ToiletCovers covers);
            StainGroup stains = BuildStains(bowl);
            BuildGame(stains, covers);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log($"E.T.R.U: scene created at {ScenePath}. Press Play to try it.");
        }

        private static void BuildLight()
        {
            var light = new GameObject("Sun", typeof(Light)).GetComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 0.7f;
            light.shadows = LightShadows.Soft;
            light.transform.rotation = Quaternion.Euler(62f, -28f, 0f);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.46f, 0.48f, 0.53f);
        }

        private static void BuildRoom()
        {
            var tiles = SceneParts.Load<Material>("Assets/Materials/GreyTiles.mat");
            var walls = SceneParts.Load<Material>("Assets/Materials/GreyWall.mat");
            Transform room = new GameObject("Room").transform;

            // The room is centred a little in front of the toilet, so its tank is near the back wall.
            const float centreZ = -0.95f;
            float half = RoomSize * 0.5f;
            var sideScale = new Vector3(WallThickness, WallHeight, RoomSize);
            var backScale = new Vector3(RoomSize, WallHeight, WallThickness);
            float wallY = WallHeight * 0.5f;

            AddSurface(SceneParts.Primitive(PrimitiveType.Cube, "Floor", room,
                new Vector3(0f, -WallThickness * 0.5f, centreZ), new Vector3(RoomSize, WallThickness, RoomSize), tiles));
            AddSurface(SceneParts.Primitive(PrimitiveType.Cube, "Wall Back", room,
                new Vector3(0f, wallY, centreZ + half), backScale, walls));
            AddSurface(SceneParts.Primitive(PrimitiveType.Cube, "Wall Front", room,
                new Vector3(0f, wallY, centreZ - half), backScale, walls));
            AddSurface(SceneParts.Primitive(PrimitiveType.Cube, "Wall Left", room,
                new Vector3(-half, wallY, centreZ), sideScale, walls));
            AddSurface(SceneParts.Primitive(PrimitiveType.Cube, "Wall Right", room,
                new Vector3(half, wallY, centreZ), sideScale, walls));
        }

        private static void AddSurface(GameObject part) =>
            SceneParts.Assign(part.AddComponent<SpraySurface>(), ("kind", SurfaceKind.Tiles));

        private static Collider BuildToilet(GameObject model, out ToiletCovers covers)
        {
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
            return bowl.GetComponent<Collider>();
        }

        private static void BuildWater(Transform toilet)
        {
            GameObject water = SceneParts.Primitive(PrimitiveType.Cylinder, "Water", null,
                Drain, new Vector3(0.11f, 0.001f, 0.11f),
                SceneParts.Load<Material>("Assets/Materials/Water.mat"));
            Object.DestroyImmediate(water.GetComponent<Collider>());
            water.transform.SetParent(toilet, worldPositionStays: true);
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

        private static void BuildGame(StainGroup stains, ToiletCovers covers)
        {
            var flowSettings = SceneParts.Load<FlowSettings>("Assets/Data/Cleaning/FlowSettings.asset");
            var streamSettings = SceneParts.Load<StreamSettings>("Assets/Data/Cleaning/StreamSettings.asset");

            Transform player = new GameObject("Gordan").transform;
            player.position = new Vector3(0f, 0f, -0.75f);

            GameObject cameraObject = SceneParts.Child(
                "Camera", player, new Vector3(0f, 1.6f, 0f), typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.localRotation = Quaternion.Euler(60f, 0f, 0f);
            var camera = cameraObject.GetComponent<Camera>();
            camera.fieldOfView = 50f;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 50f;

            // The famous belly. The stream comes out from under it and nothing else is ever shown.
            GameObject belly = SceneParts.Primitive(PrimitiveType.Sphere, "Belly", player,
                new Vector3(0f, 1.1f, -0.2f), new Vector3(0.62f, 0.5f, 0.56f),
                SceneParts.Load<Material>("Assets/Materials/BellyPlaceholder.mat"));
            Object.DestroyImmediate(belly.GetComponent<Collider>());
            belly.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

            GameObject nozzle = SceneParts.Child("Nozzle", player, new Vector3(0f, 0.88f, 0.03f), typeof(StreamEmitter));
            StreamView view = BuildStreamView();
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

            var game = new GameObject("Cleaning Session");
            var input = game.AddComponent<CleaningInput>();
            var pointerLock = game.AddComponent<PointerLock>();
            var localizer = game.AddComponent<Localizer>();
            var session = game.AddComponent<CleaningSession>();
            SceneParts.Assign(input,
                ("actions", SceneParts.Load<InputActionAsset>("Assets/Input/CleaningControls.inputactions")),
                ("lookSettings", SceneParts.Load<LookSettings>("Assets/Data/Cleaning/LookSettings.asset")));
            SceneParts.Assign(localizer,
                ("table", SceneParts.Load<LocalizationTable>("Assets/Data/Localization/CleaningTexts.asset")));
            SceneParts.Assign(session,
                ("bladderSettings", SceneParts.Load<BladderSettings>("Assets/Data/Cleaning/BladderSettings.asset")),
                ("flowSettings", flowSettings),
                ("rules", SceneParts.Load<CleaningRules>("Assets/Data/Cleaning/CleaningRules.asset")),
                ("input", input),
                ("pointerLock", pointerLock),
                ("aim", aim),
                ("approach", approach),
                ("emitter", emitter),
                ("stains", stains),
                ("splats", splats),
                ("drips", drips),
                ("covers", covers));

            BuildHud(session, input, localizer);
        }

        private static StreamView BuildStreamView()
        {
            var material = SceneParts.Load<Material>("Assets/Materials/Stream.mat");

            var stream = new GameObject("Stream", typeof(LineRenderer), typeof(StreamView));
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

        private static void BuildHud(CleaningSession session, CleaningInput input, Localizer localizer)
        {
            // Inactive while it is wired up, because UIDocument reacts as soon as it is enabled.
            var hudObject = new GameObject("HUD");
            hudObject.SetActive(false);
            var document = hudObject.AddComponent<UIDocument>();
            document.panelSettings = LoadOrCreatePanelSettings();
            document.visualTreeAsset = SceneParts.Load<VisualTreeAsset>("Assets/UI/CleaningHud.uxml");
            SceneParts.Assign(hudObject.AddComponent<CleaningHud>(),
                ("session", session), ("input", input), ("localizer", localizer));
            hudObject.SetActive(true);
        }

        private static PanelSettings LoadOrCreatePanelSettings()
        {
            var settings = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelSettingsPath);
            if (settings != null)
            {
                return settings;
            }

            settings = ScriptableObject.CreateInstance<PanelSettings>();
            settings.themeStyleSheet = SceneParts.Load<ThemeStyleSheet>("Assets/UI/RuntimeTheme.tss");
            settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int(1920, 1080);
            settings.match = 0.5f;
            AssetDatabase.CreateAsset(settings, PanelSettingsPath);
            return settings;
        }

        private static Bounds BoundsOf(Transform part) => part.GetComponent<MeshRenderer>().bounds;
    }
}
