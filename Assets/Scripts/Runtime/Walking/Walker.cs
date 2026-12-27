using UnityEngine;

namespace Etru.Walking
{
    /// <summary>Gordan on foot, seen through his own eyes.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class Walker : MonoBehaviour
    {
        [SerializeField] private WalkSettings settings;
        [SerializeField] private Camera eyes;

        private CharacterController _body;
        private WalkMotion _motion;

        public Transform Eyes => eyes.transform;

        private void Awake()
        {
            _body = GetComponent<CharacterController>();
            _motion = new WalkMotion(settings.Rules, transform.eulerAngles.y);
        }

        public void Tick(Vector2 move, Vector2 look, float deltaTime)
        {
            _motion.Look(look);
            _motion.Walk(move, deltaTime);
            transform.rotation = Quaternion.Euler(0f, _motion.Yaw, 0f);
            Eyes.localRotation = Quaternion.Euler(-_motion.Pitch, 0f, 0f);
            // SimpleMove adds gravity, which keeps him on the floor.
            _body.SimpleMove(_motion.Velocity);
        }

        /// <summary>Starts a smooth move to the place and the view of another player object.</summary>
        public StepUp StepUpTo(Transform place, Camera view)
        {
            _body.enabled = false;
            return new StepUp(transform, eyes, place, view, settings.StepUpSeconds);
        }
    }
}
