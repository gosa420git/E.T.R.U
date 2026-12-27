using UnityEngine;
using UnityEngine.Rendering;

namespace Etru.EditorTools
{
    /// <summary>Daylight of the city: a warm sun, light from the sky and haze over the sea.</summary>
    internal static class CityLightBuilder
    {
        private const float ViewDistance = 700f;
        private static readonly Color Sky = new(0.62f, 0.8f, 0.92f);

        public static void Build()
        {
            var sun = new GameObject("Sun", typeof(Light)).GetComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.93f, 0.8f);
            sun.intensity = 1.35f;
            sun.shadows = LightShadows.Soft;
            // From the south, so the fronts of the office and the post office are in the sun.
            sun.transform.rotation = Quaternion.Euler(50f, -32f, 0f);

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.66f, 0.73f, 0.82f);
            RenderSettings.ambientEquatorColor = new Color(0.62f, 0.63f, 0.64f);
            RenderSettings.ambientGroundColor = new Color(0.5f, 0.47f, 0.42f);

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = Sky;
            RenderSettings.fogStartDistance = 130f;
            RenderSettings.fogEndDistance = ViewDistance;

            RoomLightBuilder.BuildLook("City Look");
        }

        public static void ShowOutdoors(Camera camera, float nearest)
        {
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Sky;
            camera.nearClipPlane = nearest;
            camera.farClipPlane = ViewDistance;
            RoomLightBuilder.UseLook(camera);
        }
    }
}
