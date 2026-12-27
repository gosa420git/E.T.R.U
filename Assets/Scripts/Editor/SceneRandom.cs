using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>Repeatable random numbers for the scene builders.</summary>
    internal static class SceneRandom
    {
        public static float Range(System.Random random, float min, float max) =>
            Mathf.Lerp(min, max, (float)random.NextDouble());
    }
}
