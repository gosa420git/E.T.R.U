using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Etru.EditorTools
{
    /// <summary>
    /// Puts a room model (made by Tools/Models) into a scene, together with the plain boxes behind it.
    /// The boxes stop the player and cast the shadows of the walls, and are never seen themselves.
    /// </summary>
    internal static class RoomModelBuilder
    {
        public const float WallHeight = 2.6f;
        public const float WallThickness = 0.1f;

        /// <summary>A hole for a window in a wall along the Z axis.</summary>
        public readonly struct Window
        {
            public readonly float FromZ, ToZ, FromY, ToY;

            public Window(float fromZ, float toZ, float fromY, float toY)
            {
                (FromZ, ToZ, FromY, ToY) = (fromZ, toZ, fromY, toY);
            }
        }

        public static Transform Place(string modelName, Transform parent)
        {
            var model = (GameObject)PrefabUtility.InstantiatePrefab(
                SceneParts.Load<GameObject>($"Assets/Art/Models/{modelName}.glb"), parent);
            MirrorBuilder.Fit(model.transform);
            return model.transform;
        }

        /// <summary>Places a model that has the parts "Shell" (walls) and "Props" (things in the room).</summary>
        public static Transform PlaceRoom(string modelName, Transform room)
        {
            Transform model = Place(modelName, room);
            // The boxes cast the shadows of the walls, and a bright window must not stop the sun.
            foreach (MeshRenderer part in SceneParts.FindDeep(model, "Shell").GetComponentsInChildren<MeshRenderer>())
            {
                part.shadowCastingMode = ShadowCastingMode.Off;
            }

            return model;
        }

        /// <summary>Draws only the shadow of a box.</summary>
        public static GameObject Hide(GameObject box)
        {
            box.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            return box;
        }

        /// <summary>A box that nobody sees, for things that only have to stop the player or be used.</summary>
        public static GameObject Blocker(string name, Transform parent, Vector3 centre, Vector3 size)
        {
            GameObject blocker = SceneParts.Child(name, parent, centre, typeof(BoxCollider));
            blocker.GetComponent<BoxCollider>().size = size;
            return blocker;
        }

        public static GameObject Ceiling(Transform room, Vector3 centre, Vector2 size) =>
            Hide(SceneParts.Primitive(PrimitiveType.Cube, "Ceiling", room,
                centre + Vector3.up * (WallHeight + WallThickness * 0.5f),
                new Vector3(size.x + WallThickness, WallThickness, size.y + WallThickness), WallMaterial));

        /// <summary>A hidden wall along the Z axis with holes that let the sun in.</summary>
        /// <param name="windows">Ordered by their Z.</param>
        public static void WindowWall(
            Transform room, float x, float fromZ, float toZ, System.Action<GameObject> onPart, params Window[] windows)
        {
            void Part(float startZ, float endZ, float fromY, float toY) =>
                onPart(Hide(SceneParts.Primitive(PrimitiveType.Cube, "Window Wall", room,
                    new Vector3(x, (fromY + toY) * 0.5f, (startZ + endZ) * 0.5f),
                    new Vector3(WallThickness, toY - fromY, endZ - startZ), WallMaterial)));

            float z = fromZ;
            foreach (Window window in windows)
            {
                Part(z, window.FromZ, 0f, WallHeight);
                Part(window.FromZ, window.ToZ, 0f, window.FromY);
                Part(window.FromZ, window.ToZ, window.ToY, WallHeight);
                z = window.ToZ;
            }

            Part(z, toZ, 0f, WallHeight);
        }

        /// <summary>Any material works, because it is never drawn.</summary>
        public static Material WallMaterial => SceneParts.Load<Material>("Assets/Materials/GreyWall.mat");
    }
}
