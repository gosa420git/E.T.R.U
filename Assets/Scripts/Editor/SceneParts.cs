using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Etru.EditorTools
{
    /// <summary>Small helpers shared by the scene builders.</summary>
    internal static class SceneParts
    {
        private const string PanelSettingsPath = "Assets/UI/HudPanelSettings.asset";
        private const float WallHeight = 2.6f;
        private const float WallThickness = 0.1f;

        /// <summary>Builds a scene from code, so its setup is repeatable and reviewable.</summary>
        public static bool CreateScene(string path, Action build)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return false;
            }

            bool replacesScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null;
            if (replacesScene && !EditorUtility.DisplayDialog(
                    "E.T.R.U", $"{path} already exists. Rebuild it and lose manual changes?", "Rebuild", "Cancel"))
            {
                return false;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            build();
            EditorSceneManager.SaveScene(scene, path);
            AssetDatabase.SaveAssets();
            Debug.Log($"E.T.R.U: scene created at {path}.");
            return true;
        }

        public static void Sun()
        {
            var light = new GameObject("Sun", typeof(Light)).GetComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 0.7f;
            light.shadows = LightShadows.Soft;
            light.transform.rotation = Quaternion.Euler(62f, -28f, 0f);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.46f, 0.48f, 0.53f);
        }

        public static T Load<T>(string path) where T : UnityEngine.Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                throw new InvalidOperationException($"Missing or not imported: {path}");
            }

            return asset;
        }

        /// <summary>Fills private [SerializeField] references the same way the Inspector does.</summary>
        public static void Assign(UnityEngine.Object target, params (string field, object value)[] values)
        {
            var serialized = new SerializedObject(target);
            foreach ((string field, object value) in values)
            {
                SerializedProperty property = serialized.FindProperty(field)
                    ?? throw new InvalidOperationException($"{target.GetType().Name} has no field '{field}'.");

                switch (value)
                {
                    // Opening a new scene unloads assets that nothing uses yet, and Unity then treats them as null.
                    case UnityEngine.Object reference when reference == null:
                        throw new InvalidOperationException($"The value for '{field}' was unloaded. Load it later.");
                    case UnityEngine.Object reference:
                        property.objectReferenceValue = reference;
                        break;
                    case UnityEngine.Object[] references:
                        property.arraySize = references.Length;
                        for (int i = 0; i < references.Length; i++)
                        {
                            property.GetArrayElementAtIndex(i).objectReferenceValue = references[i];
                        }

                        break;
                    case string text:
                        property.stringValue = text;
                        break;
                    case bool flag:
                        property.boolValue = flag;
                        break;
                    case Enum enumValue:
                        property.intValue = Convert.ToInt32(enumValue);
                        break;
                    case Vector2 vector:
                        property.vector2Value = vector;
                        break;
                    case Vector3 vector:
                        property.vector3Value = vector;
                        break;
                    case float number:
                        property.floatValue = number;
                        break;
                    default:
                        throw new ArgumentException($"Unsupported value for '{field}'.");
                }
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static GameObject Primitive(
            PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent, worldPositionStays: false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
            return part;
        }

        public static GameObject Child(string name, Transform parent, Vector3 position, params Type[] components)
        {
            var child = new GameObject(name, components);
            child.transform.SetParent(parent, worldPositionStays: false);
            child.transform.localPosition = position;
            return child;
        }

        public static Transform FindDeep(Transform root, string name)
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(includeInactive: true))
            {
                if (child.name == name)
                {
                    return child;
                }
            }

            throw new InvalidOperationException($"'{root.name}' has no part named '{name}'.");
        }

        /// <summary>A box without a collider, for things nobody can bump into.</summary>
        public static GameObject Decoration(
            PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale, Material material)
        {
            GameObject part = Primitive(type, name, parent, position, scale, material);
            UnityEngine.Object.DestroyImmediate(part.GetComponent<Collider>());
            return part;
        }

        /// <summary>The famous belly. The stream comes out from under it and nothing else is ever shown.</summary>
        public static void Belly(Transform player)
        {
            GameObject belly = Decoration(PrimitiveType.Sphere, "Belly", player,
                new Vector3(0f, 1.1f, -0.2f), new Vector3(0.62f, 0.5f, 0.56f),
                Load<Material>("Assets/Materials/BellyPlaceholder.mat"));
            belly.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        }

        /// <param name="centre">Middle of the walking surface.</param>
        public static GameObject Floor(string name, Transform parent, Vector3 centre, Vector2 size, Material material) =>
            Primitive(PrimitiveType.Cube, name, parent, centre + Vector3.down * (WallThickness * 0.5f),
                new Vector3(size.x, WallThickness, size.y), material);

        /// <summary>It casts no shadow, because the only light of a room is the sun above it.</summary>
        public static void Ceiling(Transform parent, Vector3 centre, Vector2 size, Material material)
        {
            GameObject ceiling = Primitive(PrimitiveType.Cube, "Ceiling", parent,
                centre + Vector3.up * (WallHeight + WallThickness * 0.5f),
                new Vector3(size.x, WallThickness, size.y), material);
            ceiling.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        }

        /// <summary>A wall that runs along the X axis.</summary>
        /// <param name="foot">Middle of its lower edge.</param>
        public static GameObject WallX(string name, Transform parent, Vector3 foot, float length, Material material) =>
            Primitive(PrimitiveType.Cube, name, parent, foot + Vector3.up * (WallHeight * 0.5f),
                new Vector3(length, WallHeight, WallThickness), material);

        /// <summary>A wall that runs along the Z axis.</summary>
        /// <param name="foot">Middle of its lower edge.</param>
        public static GameObject WallZ(string name, Transform parent, Vector3 foot, float length, Material material) =>
            Primitive(PrimitiveType.Cube, name, parent, foot + Vector3.up * (WallHeight * 0.5f),
                new Vector3(WallThickness, WallHeight, length), material);

        /// <summary>A wall along the X axis with a hole for a door in its middle.</summary>
        public static IEnumerable<GameObject> WallWithDoor(
            string name, Transform parent, Vector3 foot, float length, float doorWidth, float doorHeight,
            Material material)
        {
            if (doorWidth <= 0f)
            {
                yield return WallX(name, parent, foot, length, material);
                yield break;
            }

            float side = (length - doorWidth) * 0.5f;
            Vector3 offset = Vector3.right * ((doorWidth + side) * 0.5f);
            yield return WallX(name + " Left", parent, foot - offset, side, material);
            yield return WallX(name + " Right", parent, foot + offset, side, material);

            float above = WallHeight - doorHeight;
            yield return Primitive(PrimitiveType.Cube, name + " Above", parent,
                foot + Vector3.up * (doorHeight + above * 0.5f),
                new Vector3(doorWidth, above, WallThickness), material);
        }

        /// <summary>A picture that is seen when looking along +Z, turned by the given angle.</summary>
        public static void Sign(
            string materialName, Transform parent, Vector3 position, float turn, Vector2 size)
        {
            GameObject sign = Decoration(PrimitiveType.Quad, materialName, parent, position,
                new Vector3(size.x, size.y, 1f), Load<Material>($"Assets/Materials/{materialName}.mat"));
            sign.transform.localRotation = Quaternion.Euler(0f, turn, 0f);
            sign.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        }

        /// <param name="order">A higher number is drawn above the others.</param>
        public static T Hud<T>(
            string name, Transform parent, string layoutPath, int order, params (string field, object value)[] values)
            where T : MonoBehaviour
        {
            // Inactive while it is wired up, because UIDocument reacts as soon as it is enabled.
            GameObject hudObject = Child(name, parent, Vector3.zero);
            hudObject.SetActive(false);
            var document = hudObject.AddComponent<UIDocument>();
            document.panelSettings = LoadOrCreatePanelSettings();
            document.visualTreeAsset = Load<VisualTreeAsset>(layoutPath);
            document.sortingOrder = order;
            var hud = hudObject.AddComponent<T>();
            Assign(hud, values);
            hudObject.SetActive(true);
            return hud;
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
    }
}
