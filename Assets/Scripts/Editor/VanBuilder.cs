using Etru.Driving;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Etru.EditorTools
{
    /// <summary>The van: the model with turning wheels inside a solid box.</summary>
    internal static class VanBuilder
    {
        private const string ModelPath = "Assets/Art/Models/kombi_v2.glb";
        // The model is about one unit long.
        private const float Scale = 3.3f;
        // Just above the paint of the road.
        private const float ContactShadowHeight = 0.04f;
        private static readonly Vector3 BoxSize = new(2f, 2.9f, 3.25f);

        /// <summary>How far to the side of the van he stands after getting out.</summary>
        private const float ExitSide = 1.7f;

        public static Van Build(Vector3 position, float turn)
        {
            var root = new GameObject("Van", typeof(Rigidbody), typeof(BoxCollider), typeof(Van), typeof(VanLook));
            root.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, turn, 0f));

            var body = root.GetComponent<Rigidbody>();
            body.mass = 1200f;
            body.useGravity = false;
            body.isKinematic = true;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.constraints = RigidbodyConstraints.FreezePositionY
                | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

            // The box ends above the ground and slides along walls instead of sticking to them.
            var box = root.GetComponent<BoxCollider>();
            box.size = BoxSize;
            box.center = new Vector3(0f, BoxSize.y * 0.5f + 0.15f, 0f);
            box.sharedMaterial = new PhysicsMaterial("Van Sides")
            {
                dynamicFriction = 0f,
                staticFriction = 0f,
                bounciness = 0f,
                frictionCombine = PhysicsMaterialCombine.Minimum
            };

            var model = (GameObject)PrefabUtility.InstantiatePrefab(SceneParts.Load<GameObject>(ModelPath), root.transform);
            model.transform.localScale *= Scale;

            BuildContactShadow(root.transform);

            var settings = SceneParts.Load<VanSettings>("Assets/Data/Driving/VanSettings.asset");
            Transform Part(string name) => SceneParts.FindDeep(model.transform, name);
            var van = root.GetComponent<Van>();
            SceneParts.Assign(van, ("settings", settings));
            SceneParts.Assign(root.GetComponent<VanLook>(),
                ("settings", settings),
                ("van", van),
                ("frontWheels", new[] { Part("Wheel_FL"), Part("Wheel_FR") }),
                ("rearWheels", new[] { Part("Wheel_BL"), Part("Wheel_BR") }),
                ("shell", new[] { Part("Body"), Part("Glass"), Part("Interior") }),
                ("wheelRadius", Part("Wheel_FL").GetComponentInChildren<MeshRenderer>().localBounds.extents.y * Scale));
            return van;
        }

        /// <summary>A soft dark patch on the ground. Without it the van seems to float.</summary>
        private static void BuildContactShadow(Transform van)
        {
            GameObject shadow = SceneParts.Decoration(PrimitiveType.Quad, "Contact Shadow", van,
                new Vector3(0f, ContactShadowHeight, 0f), new Vector3(3.2f, 4.7f, 1f),
                SceneParts.Load<Material>("Assets/Materials/VanShadow.mat"));
            shadow.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            shadow.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        }

        /// <summary>Places next to the van: the driver's door on the left, the other door, and behind it.</summary>
        public static Transform[] BuildExits(Van van)
        {
            Transform parent = van.transform;
            Transform left = SceneParts.Child("Exit Left", parent, new Vector3(-ExitSide, 0f, 0.6f)).transform;
            Transform right = SceneParts.Child("Exit Right", parent, new Vector3(ExitSide, 0f, 0.6f)).transform;
            Transform back = SceneParts.Child("Exit Back", parent, new Vector3(0f, 0f, -2.4f)).transform;
            return new[] { left, right, back };
        }
    }
}
