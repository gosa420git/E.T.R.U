using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>Paints the water in the bowl.</summary>
    [RequireComponent(typeof(MeshRenderer))]
    public sealed class BowlWater : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private WaterSettings settings;

        private MeshRenderer _renderer;
        private MaterialPropertyBlock _properties;

        private void Awake()
        {
            _renderer = GetComponent<MeshRenderer>();
            // A property block leaves the shared material asset untouched.
            _properties = new MaterialPropertyBlock();
            Show(0f, 0f);
        }

        public void Show(float bowlMl, float washedFraction)
        {
            _properties.SetColor(BaseColor, settings.Rules.ColorFor(bowlMl, washedFraction));
            _renderer.SetPropertyBlock(_properties);
        }
    }
}
