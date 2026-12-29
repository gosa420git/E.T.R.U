using System;
using Etru.Cleaning;
using Etru.Driving;
using Etru.Walking;
using UnityEngine;

namespace Etru.Mission.Ride
{
    /// <summary>
    /// Getting into the van, driving it and getting out. The camera glides from first to third person
    /// and back. It knows nothing about the story, so every drive in the game can use it.
    /// </summary>
    public sealed class VanRide : MonoBehaviour
    {
        private const string GetOutKey = "use.getOut";

        [SerializeField] private RideSettings settings;
        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private CleaningInput input;
        [SerializeField] private Walker walker;
        [SerializeField] private Van van;
        [SerializeField] private Interactable vanDoors;
        [SerializeField] private ChaseCamera chase;
        [Tooltip("Off while he is on foot. It also carries the ears of the player.")]
        [SerializeField] private Camera view;
        [Tooltip("Where he can stand after getting out, best place first.")]
        [SerializeField] private Transform[] exits = Array.Empty<Transform>();

        private CameraGlide _glide;
        private Pose _eyes;
        private bool _isLocked;

        public RideState State { get; private set; }

        public bool IsInVan => State != RideState.OnFoot;

        /// <summary>While it is locked he cannot get in, for example before he has eaten at the food stand.</summary>
        public bool IsLocked
        {
            get => _isLocked;
            set
            {
                _isLocked = value;
                vanDoors.IsAvailable = !value && !IsInVan;
            }
        }

        /// <summary>The camera the player sees through right now.</summary>
        public Transform View => IsInVan ? view.transform : walker.Eyes;

        private void OnEnable() => play.Used += OnUsed;

        private void OnDisable() => play.Used -= OnUsed;

        /// <summary>Stops the van where it is while the game does not run.</summary>
        public void Hold() => van.Hold();

        /// <summary>Runs one frame. Call it only while the game runs.</summary>
        public void Tick(float deltaTime)
        {
            switch (State)
            {
                case RideState.GettingIn:
                    Glide(deltaTime, toVan: true);
                    if (_glide.IsDone)
                    {
                        State = RideState.Driving;
                    }

                    break;
                case RideState.Driving:
                    UpdateDriving(deltaTime);
                    break;
                case RideState.GettingOut:
                    Glide(deltaTime, toVan: false);
                    if (_glide.IsDone)
                    {
                        FinishGettingOut();
                    }

                    break;
            }
        }

        private void OnUsed(Interactable thing)
        {
            if (thing != vanDoors || IsInVan || _isLocked)
            {
                return;
            }

            _eyes = new Pose(walker.Eyes.position, walker.Eyes.rotation);
            _glide = new CameraGlide(settings.GlideSeconds);
            chase.Restart();
            play.IsOnFoot = false;
            ShowVanView(true);
            State = RideState.GettingIn;
            Glide(0f, toVan: true);
        }

        private void UpdateDriving(float deltaTime)
        {
            van.Drive(input.Drive);
            SetView(chase.Follow(input.ReadLook(deltaTime), deltaTime));

            Transform exit = Mathf.Abs(van.Motion.ForwardSpeed) <= settings.GetOutSpeed ? FindFreeExit() : null;
            play.HintKey = exit == null ? null : GetOutKey;
            if (exit != null && input.InteractPressed)
            {
                StartGettingOut(exit);
            }
        }

        private void StartGettingOut(Transform exit)
        {
            van.Park();
            play.HintKey = null;
            walker.StandAt(exit.position, exit.eulerAngles.y);
            _eyes = new Pose(walker.Eyes.position, walker.Eyes.rotation);
            _glide = new CameraGlide(settings.GlideSeconds);
            State = RideState.GettingOut;
        }

        private void FinishGettingOut()
        {
            ShowVanView(false);
            play.IsOnFoot = true;
            State = RideState.OnFoot;
        }

        private void Glide(float deltaTime, bool toVan)
        {
            _glide.Tick(deltaTime);
            Pose behind = chase.Follow(Vector2.zero, deltaTime);

            // The curve goes around the side of the van where he stands.
            Vector3 bend = settings.GlideBend;
            if (van.transform.InverseTransformPoint(_eyes.position).x < 0f)
            {
                bend.x = -bend.x;
            }

            bend = van.transform.TransformPoint(bend);
            SetView(toVan ? _glide.Between(_eyes, behind, bend) : _glide.Between(behind, _eyes, bend));
        }

        private void SetView(Pose pose) => view.transform.SetPositionAndRotation(pose.position, pose.rotation);

        private void ShowVanView(bool isShown)
        {
            walker.gameObject.SetActive(!isShown);
            view.gameObject.SetActive(isShown);
            vanDoors.IsAvailable = !isShown;
        }

        private Transform FindFreeExit()
        {
            float radius = settings.StandingRadius;
            // Starts a little above the ground, which would count as an obstacle.
            Vector3 low = Vector3.up * (radius + 0.05f);
            Vector3 high = Vector3.up * (settings.StandingHeight - radius);
            foreach (Transform exit in exits)
            {
                if (!Physics.CheckCapsule(
                        exit.position + low, exit.position + high, radius,
                        Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                {
                    return exit;
                }
            }

            return null;
        }
    }
}
