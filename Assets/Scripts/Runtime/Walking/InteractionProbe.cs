using UnityEngine;

namespace Etru.Walking
{
    /// <summary>Finds the thing Gordan is looking at. Walls block the view.</summary>
    public sealed class InteractionProbe
    {
        private readonly float _reach;
        private Collider _lastCollider;
        private Interactable _lastFound;

        public InteractionProbe(float reach) => _reach = reach;

        public Interactable Find(Transform eyes)
        {
            Physics.Raycast(
                eyes.position, eyes.forward, out RaycastHit hit, _reach,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

            // Only searches the hierarchy when the view moves to another object.
            if (hit.collider != _lastCollider)
            {
                _lastCollider = hit.collider;
                _lastFound = _lastCollider == null ? null : _lastCollider.GetComponentInParent<Interactable>();
            }

            return _lastFound != null && _lastFound.IsAvailable ? _lastFound : null;
        }
    }
}
