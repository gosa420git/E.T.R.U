using UnityEngine;

namespace Etru.Driving
{
    /// <summary>Finds the place of the camera behind the van. Walls push it closer and over the roof.</summary>
    public sealed class ChaseCamera : MonoBehaviour
    {
        [SerializeField] private ChaseSettings settings;
        [SerializeField] private Van van;

        private ChaseOrbit _orbit;
        private float _distance;

        /// <summary>Starts right behind the van, also if the player looked somewhere else before.</summary>
        public void Restart()
        {
            _orbit = new ChaseOrbit(settings.Rules, van.transform.eulerAngles.y);
            _distance = settings.Distance;
        }

        public Pose Follow(Vector2 look, float deltaTime)
        {
            Transform target = van.transform;
            bool isMoving = Mathf.Abs(van.Motion.ForwardSpeed) > settings.MovingSpeed;
            _orbit.Tick(target.eulerAngles.y, look, isMoving, deltaTime);

            Quaternion rotation = Quaternion.Euler(_orbit.Pitch, _orbit.Yaw, 0f);
            Vector3 centre = target.position + Vector3.up * settings.LookHeight;
            Vector3 back = rotation * Vector3.back;
            _distance = Mathf.Min(
                FreeDistance(centre, back),
                Mathf.MoveTowards(_distance, settings.Distance, settings.ReturnSpeed * deltaTime));
            return new Pose(centre + back * _distance + Vector3.up * _orbit.Lift(_distance), rotation);
        }

        /// <summary>The cast starts inside the van, so it does not hit the van itself.</summary>
        private float FreeDistance(Vector3 centre, Vector3 back) =>
            Physics.SphereCast(
                centre, settings.WallRadius, back, out RaycastHit hit, settings.Distance,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                ? hit.distance
                : settings.Distance;
    }
}
