using System;
using UnityEditor;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>Small helpers shared by the scene builders.</summary>
    internal static class SceneParts
    {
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
    }
}
