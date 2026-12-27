using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Etru.EditorTools
{
    /// <summary>
    /// Light of the furnished rooms. Soft light and contact shadows are baked into the vertex colours of the
    /// room models (Tools/Models), so the scene only adds the sun, one lamp per room and reflections.
    /// </summary>
    internal static class RoomLightBuilder
    {
        private const string LookPath = "Assets/Settings/RoomLook.asset";
        private static readonly Color Warm = new(1f, 0.87f, 0.68f);
        /// <summary>It shines in through the windows on the left side.</summary>
        private static readonly Vector3 SunDirection = new(6f, -5.4f, -2.2f);

        /// <summary>Everything that a scene has once: the sun, the ambient light and the colours of the picture.</summary>
        public static void Build()
        {
            var sun = new GameObject("Sun", typeof(Light)).GetComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = Warm;
            sun.intensity = 2.2f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.LookRotation(SunDirection);

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.76f, 0.73f, 0.69f);

            BuildLook("Room Look");
        }

        /// <summary>Glow and colours for the whole scene. Only cameras with UseLook show it.</summary>
        public static void BuildLook(string name)
        {
            var volume = new GameObject(name, typeof(Volume)).GetComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = SceneParts.Load<VolumeProfile>(LookPath);
        }

        /// <summary>A lamp without real-time shadows, because its shadows are baked into the model.</summary>
        public static void Lamp(Transform room, Vector3 position, float range, float intensity)
        {
            var lamp = SceneParts.Child("Lamp Light", room, position, typeof(Light)).GetComponent<Light>();
            lamp.type = LightType.Point;
            lamp.color = Warm;
            lamp.range = range;
            lamp.intensity = intensity;
            lamp.shadows = LightShadows.None;
        }

        /// <summary>Lets tiles, metal and mirrors reflect the room. It is drawn once, when the scene starts.</summary>
        public static void Reflections(Transform room, Vector3 centre, Vector3 size)
        {
            var probe = SceneParts.Child("Reflections", room, centre, typeof(ReflectionProbe))
                .GetComponent<ReflectionProbe>();
            probe.mode = ReflectionProbeMode.Realtime;
            probe.refreshMode = ReflectionProbeRefreshMode.OnAwake;
            probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.NoTimeSlicing;
            probe.boxProjection = true;
            probe.size = size;
            probe.resolution = 256;
            probe.nearClipPlane = 0.05f;
            probe.farClipPlane = 12f;
            probe.clearFlags = ReflectionProbeClearFlags.SolidColor;
            probe.backgroundColor = Color.black;
        }

        /// <summary>Turns on the glow and the colours of the room look for a camera.</summary>
        public static void UseLook(Camera camera) =>
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
    }
}
