using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Etru.Core
{
    /// <summary>
    /// A mirror that shows the room. Only one mirror at a time really reflects: the nearest one in front of the player
    /// that is on the screen. A second camera stands behind it, at the place of the player mirrored in the glass, and
    /// draws the room at half the size of the screen. The other mirrors show plain glass, so a weak laptop in a browser
    /// pays for one small extra picture at most, and nothing when no mirror is near.
    /// </summary>
    [DefaultExecutionOrder(1000)]
    public sealed class PlanarMirror : MonoBehaviour
    {
        private static readonly List<PlanarMirror> Mirrors = new();
        private static readonly Plane[] Frustum = new Plane[6];
        private static readonly int ReflectionId = Shader.PropertyToID("_ReflectionTex");
        private static readonly int OnId = Shader.PropertyToID("_MirrorOn");

        private static PlanarMirror _active;
        private static Camera _camera;
        private static RenderTexture _picture;
        private static int _chosenInFrame = -1;

        [SerializeField] private Renderer surface;
        [SerializeField] private int materialIndex;
        [Tooltip("The middle of the glass, in the space of this object.")]
        [SerializeField] private Vector3 localCentre;
        [Tooltip("Out of the glass, into the room, in the space of this object.")]
        [SerializeField] private Vector3 localNormal = Vector3.forward;
        [Tooltip("How far away the player may be for the mirror to reflect, in metres.")]
        [SerializeField] private float range = 7f;
        [Tooltip("The size of the reflection compared with the screen.")]
        [SerializeField, Range(0.25f, 1f)] private float resolution = 0.5f;

        private MaterialPropertyBlock _block;

        /// <summary>Set up by the scene builders.</summary>
        public void Fit(Renderer glass, int index, Vector3 centre, Vector3 normal)
        {
            (surface, materialIndex, localCentre, localNormal) = (glass, index, centre, normal);
        }

        private void OnEnable()
        {
            Mirrors.Add(this);
            if (Mirrors.Count == 1)
            {
                RenderPipelineManager.beginCameraRendering += OnBeginCamera;
            }

            Show(null);
        }

        private void OnDisable()
        {
            Mirrors.Remove(this);
            if (_active == this)
            {
                _active = null;
            }

            if (Mirrors.Count == 0)
            {
                RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
                if (_camera != null)
                {
                    Destroy(_camera.gameObject);
                }

                if (_picture != null)
                {
                    _picture.Release();
                    Destroy(_picture);
                }

                (_camera, _picture) = (null, null);
            }
        }

        private void LateUpdate()
        {
            if (_chosenInFrame == Time.frameCount)
            {
                return;
            }

            _chosenInFrame = Time.frameCount;
            Camera eyes = Camera.main;
            PlanarMirror chosen = eyes != null ? Nearest(eyes) : null;
            if (chosen != _active)
            {
                if (_active != null)
                {
                    _active.Show(null);
                }

                _active = chosen;
            }

            if (_active == null)
            {
                if (_camera != null)
                {
                    _camera.enabled = false;
                }

                return;
            }

            _active.Reflect(eyes);
        }

        private static PlanarMirror Nearest(Camera eyes)
        {
            GeometryUtility.CalculateFrustumPlanes(eyes, Frustum);
            Vector3 eye = eyes.transform.position;
            PlanarMirror best = null;
            float bestDistance = float.MaxValue;
            foreach (PlanarMirror mirror in Mirrors)
            {
                if (mirror.surface == null || !mirror.surface.isVisible)
                {
                    continue;
                }

                Vector3 centre = mirror.transform.TransformPoint(mirror.localCentre);
                Vector3 normal = mirror.transform.TransformDirection(mirror.localNormal);
                float distance = Vector3.Distance(eye, centre);
                if (distance < bestDistance && distance < mirror.range && Vector3.Dot(eye - centre, normal) > 0.02f
                    && GeometryUtility.TestPlanesAABB(Frustum, mirror.surface.bounds))
                {
                    best = mirror;
                    bestDistance = distance;
                }
            }

            return best;
        }

        private void Reflect(Camera eyes)
        {
            Prepare(eyes);
            Vector3 centre = transform.TransformPoint(localCentre);
            Vector3 normal = transform.TransformDirection(localNormal).normalized;

            // The player mirrored in the glass, looking the mirrored way. The picture comes out turned left to right,
            // and the shader turns it back.
            Transform eye = eyes.transform;
            Vector3 position = eye.position - 2f * Vector3.Dot(eye.position - centre, normal) * normal;
            Vector3 forward = Vector3.Reflect(eye.forward, normal);
            Vector3 up = Vector3.Reflect(eye.up, normal);
            _camera.transform.SetPositionAndRotation(position, Quaternion.LookRotation(forward, up));
            _camera.fieldOfView = eyes.fieldOfView;
            _camera.aspect = eyes.aspect;
            _camera.nearClipPlane = eyes.nearClipPlane;
            _camera.farClipPlane = Mathf.Min(eyes.farClipPlane, 40f);
            _camera.cullingMask = eyes.cullingMask;
            _camera.clearFlags = eyes.clearFlags;
            _camera.backgroundColor = eyes.backgroundColor;
            _camera.depth = eyes.depth - 1f;
            _camera.ResetProjectionMatrix();

            // Nothing behind the glass may be drawn: the near side of the picture is the glass itself.
            Matrix4x4 view = _camera.worldToCameraMatrix;
            Vector3 onGlass = view.MultiplyPoint(centre + normal * 0.01f);
            Vector3 out_ = view.MultiplyVector(normal).normalized;
            _camera.projectionMatrix = _camera.CalculateObliqueMatrix(
                new Vector4(out_.x, out_.y, out_.z, -Vector3.Dot(onGlass, out_)));
            _camera.enabled = true;
        }

        private void Prepare(Camera eyes)
        {
            int width = Mathf.Max(64, Mathf.RoundToInt(eyes.pixelWidth * resolution));
            int height = Mathf.Max(64, Mathf.RoundToInt(eyes.pixelHeight * resolution));
            if (_picture == null || _picture.width != width || _picture.height != height)
            {
                if (_picture != null)
                {
                    _picture.Release();
                    Destroy(_picture);
                }

                _picture = new RenderTexture(width, height, 16, RenderTextureFormat.ARGB32)
                {
                    name = "Mirror Picture",
                    antiAliasing = 1,
                    useMipMap = false
                };
            }

            if (_camera == null)
            {
                var holder = new GameObject("Mirror Camera") { hideFlags = HideFlags.HideAndDontSave };
                _camera = holder.AddComponent<Camera>();
                _camera.allowHDR = false;
                _camera.allowMSAA = false;
                _camera.useOcclusionCulling = false;
                UniversalAdditionalCameraData data = _camera.GetUniversalAdditionalCameraData();
                data.renderShadows = false;
                data.renderPostProcessing = false;
                data.requiresDepthTexture = false;
                data.requiresColorTexture = false;
                data.antialiasing = AntialiasingMode.None;
            }

            _camera.targetTexture = _picture;
        }

        /// <summary>
        /// The reflecting mirror shows the picture to every camera but its own, which is busy drawing into it.
        /// </summary>
        private static void OnBeginCamera(ScriptableRenderContext context, Camera camera)
        {
            if (_active != null && _picture != null)
            {
                _active.Show(camera == _camera ? null : _picture);
            }
        }

        private void Show(Texture picture)
        {
            if (surface == null)
            {
                return;
            }

            _block ??= new MaterialPropertyBlock();
            surface.GetPropertyBlock(_block, materialIndex);
            _block.SetTexture(ReflectionId, picture != null ? picture : Texture2D.blackTexture);
            _block.SetFloat(OnId, picture != null ? 1f : 0f);
            surface.SetPropertyBlock(_block, materialIndex);
        }
    }
}
