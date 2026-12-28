using UnityEngine;

namespace Etru.Walking
{
    /// <summary>
    /// Finds the thing Gordan is looking at. He does not have to aim exactly, and a thing he looks at
    /// stays chosen when his view shakes a little. Walls block the view.
    /// </summary>
    public sealed class InteractionProbe
    {
        private const int MaxHits = 24;

        private readonly InteractionRules _rules;
        private readonly Transform _body;
        private readonly FocusHold<Interactable> _hold;
        private readonly RaycastHit[] _hits = new RaycastHit[MaxHits];
        private readonly RaycastHit[] _sightHits = new RaycastHit[MaxHits];

        /// <param name="body">Gordan himself. His own body never blocks his view.</param>
        public InteractionProbe(InteractionRules rules, Transform body)
        {
            _rules = rules;
            _body = body;
            _hold = new FocusHold<Interactable>(rules.keepSeconds);
        }

        public Interactable Find(Transform eyes, float deltaTime)
        {
            Interactable held = _hold.Current;
            Interactable seen = LookFor(eyes, _rules.reach);
            if (seen == null && IsUsable(held) && LookFor(eyes, _rules.reach + _rules.keepReach) == held)
            {
                seen = held;
            }

            return _hold.Tick(seen, IsUsable(held), deltaTime);
        }

        public void Forget() => _hold.Forget();

        private Interactable LookFor(Transform eyes, float reach)
        {
            Vector3 origin = eyes.position;
            Vector3 forward = eyes.forward;
            Interactable straight = FirstThing(origin, forward, reach);
            return IsUsable(straight) ? straight : NearestToTheMiddle(origin, forward, reach);
        }

        /// <summary>The usable thing in a thick beam that is closest to the middle of the view.</summary>
        private Interactable NearestToTheMiddle(Vector3 origin, Vector3 forward, float reach)
        {
            int count = Physics.SphereCastNonAlloc(
                origin, _rules.aimRadius, forward, _hits, reach,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

            Interactable best = null;
            float bestCosine = -1f;
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = _hits[i];
                // A distance of zero means the beam started inside of it. Then there is no point to look at.
                if (hit.distance <= 0f || IsOwn(hit.collider))
                {
                    continue;
                }

                var thing = hit.collider.GetComponentInParent<Interactable>();
                Vector3 way = hit.point - origin;
                float cosine = Vector3.Dot(way.normalized, forward);
                if (IsUsable(thing) && cosine > bestCosine && CanSee(origin, way, thing))
                {
                    (best, bestCosine) = (thing, cosine);
                }
            }

            return best;
        }

        private bool CanSee(Vector3 origin, Vector3 way, Interactable thing)
        {
            // Goes a little further, so that it ends in the thing and not right in front of it.
            Interactable first = FirstThing(origin, way.normalized, way.magnitude + 0.05f, out bool isBlocked);
            return !isBlocked || first == thing;
        }

        private Interactable FirstThing(Vector3 origin, Vector3 direction, float reach) =>
            FirstThing(origin, direction, reach, out _);

        /// <summary>What the first solid object in this direction belongs to, or null.</summary>
        private Interactable FirstThing(Vector3 origin, Vector3 direction, float reach, out bool isBlocked)
        {
            int count = Physics.RaycastNonAlloc(
                origin, direction, _sightHits, reach,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

            Collider first = null;
            float nearest = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = _sightHits[i];
                if (hit.distance < nearest && !IsOwn(hit.collider))
                {
                    (first, nearest) = (hit.collider, hit.distance);
                }
            }

            isBlocked = first != null;
            return isBlocked ? first.GetComponentInParent<Interactable>() : null;
        }

        private bool IsOwn(Collider other) => other.transform.IsChildOf(_body);

        private static bool IsUsable(Interactable thing) => thing != null && thing.IsAvailable;
    }
}
