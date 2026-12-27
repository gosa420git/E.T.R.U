using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>Houses and street things made by Tools/Models. One file holds many of them, each as its own part.</summary>
    internal static class TownModels
    {
        public const string Houses = "kuce";
        public const string Landmarks = "zgrade";
        public const string Street = "ulica";

        /// <summary>A house and the box around its walls in metres. The front looks towards -Z.</summary>
        public readonly struct House
        {
            public readonly string Name;
            public readonly Vector3 Size;

            public House(string name, float width, float height, float depth)
            {
                (Name, Size) = (name, new Vector3(width, height, depth));
            }
        }

        /// <summary>The same sizes as in Tools/Models/etru_models/houses.py. Each kind exists in two colours, A and B.</summary>
        public static readonly House[] Kinds =
        {
            new("House 1", 12f, 3.6f, 10f),
            new("House 2", 13f, 6.2f, 11f),
            new("House 3", 15f, 7.2f, 12f),
            new("House 4", 17f, 12.4f, 13f),
            new("House 5", 11f, 8.6f, 12f),
            new("House 6", 13f, 4.6f, 11f)
        };

        public static GameObject Place(
            string file, string part, Transform parent, Vector3 position, Quaternion rotation)
        {
            var model = SceneParts.Load<GameObject>($"Assets/Art/Models/{file}.glb");
            GameObject copy = Object.Instantiate(SceneParts.FindDeep(model.transform, part).gameObject, parent);
            copy.name = part;
            copy.transform.localPosition = position;
            copy.transform.localRotation = rotation;
            return copy;
        }

        /// <summary>Stops the van and the player.</summary>
        public static void Block(GameObject thing, Vector3 centre, Vector3 size)
        {
            var box = thing.AddComponent<BoxCollider>();
            box.center = centre;
            box.size = size;
        }

        /// <summary>Leaves the thing out when it is only this small on the screen (1 is the whole height).</summary>
        public static void HideWhenSmall(GameObject thing, float screenHeight)
        {
            var group = thing.AddComponent<LODGroup>();
            group.SetLODs(new[] { new LOD(screenHeight, thing.GetComponentsInChildren<Renderer>()) });
            group.RecalculateBounds();
        }
    }
}
