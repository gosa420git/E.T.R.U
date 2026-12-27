using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Etru.Core
{
    /// <summary>
    /// Shadows of a large scene. The pipeline settings are made for small rooms, so this changes the
    /// distance and the bias while the scene is open and puts the old ones back afterwards.
    /// </summary>
    public sealed class ShadowRange : MonoBehaviour
    {
        [SerializeField] private ShadowSettings settings;

        private UniversalRenderPipelineAsset _pipeline;
        private float _roomDistance;
        private float _roomDepthBias;
        private float _roomNormalBias;

        private void OnEnable()
        {
            _pipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (_pipeline != null)
            {
                _roomDistance = _pipeline.shadowDistance;
                _roomDepthBias = _pipeline.shadowDepthBias;
                _roomNormalBias = _pipeline.shadowNormalBias;
                _pipeline.shadowDistance = settings.Distance;
                _pipeline.shadowDepthBias = settings.DepthBias;
                _pipeline.shadowNormalBias = settings.NormalBias;
            }
        }

        private void OnDisable()
        {
            if (_pipeline != null)
            {
                _pipeline.shadowDistance = _roomDistance;
                _pipeline.shadowDepthBias = _roomDepthBias;
                _pipeline.shadowNormalBias = _roomNormalBias;
            }
        }
    }
}
