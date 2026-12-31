using System;
using Etru.Core;
using Etru.Driving;
using Etru.Food;
using Etru.Mission.Ride;
using Etru.Route;
using Etru.Tutorial;
using Etru.Walking;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>The way to the next place of the story: into the van, through the city and to the next door.</summary>
    public sealed class CityMission : MonoBehaviour
    {
        [SerializeField] private RouteSettings settings;
        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private PointerLock pointerLock;
        [SerializeField] private VanRide ride;
        [SerializeField] private Walker walker;
        [SerializeField] private Van van;
        [SerializeField] private GoalMarker marker;

        [Tooltip("The mark above the van.")]
        [SerializeField] private Transform vanMark;
        [Tooltip("One for each leg of the journey. Journey.Current picks one of them.")]
        [SerializeField] private CityDestination[] destinations = Array.Empty<CityDestination>();

        [Header("The pub is open on every leg")]
        [SerializeField] private Interactable pubDoor;
        [Tooltip("The leg that starts in front of the pub. After a visit he and the van stand where it starts.")]
        [SerializeField] private CityDestination pubStart;

        private CityDestination _destination;
        private FoodStand _stand;
        private Goal? _goal;
        private bool _hasDeparted;
        private bool _hasArrived;
        private bool _isLeaving;
        private string _leavingTo;

        private void Awake()
        {
            _destination = Pick(Journey.Current);
            _stand = _destination.Stand;
            // Back from the pub after he ate at the stand: the gas shows that he already did.
            if (Journey.IsBackFromPub && Journey.GasFill > 0f)
            {
                _stand = null;
            }
        }

        private void OnEnable() => play.Used += OnUsed;

        private void OnDisable() => play.Used -= OnUsed;

        private void Start()
        {
            foreach (CityDestination destination in destinations)
            {
                if (destination.Door != null)
                {
                    destination.Door.IsAvailable = false;
                }
            }

            PlaceAtStart();
            Journey.IsBackFromPub = false;
            if (_stand != null)
            {
                OpenStand();
                return;
            }

            UpdateGoal();
        }

        private void Update()
        {
            if (!play.Tick(Time.deltaTime))
            {
                ride.Hold();
                return;
            }

            ride.Tick(Time.deltaTime);
            if (_isLeaving)
            {
                if (play.Fade.IsDark)
                {
                    Leave();
                }

                return;
            }

            if (_stand != null && UpdateStand(Time.deltaTime))
            {
                return;
            }

            UpdateGoal();
        }

        /// <summary>The van stays locked until he has eaten at the stand.</summary>
        private void OpenStand()
        {
            ride.IsLocked = true;
            Tips.Raise(Tips.Food);
            play.ObjectiveKey = "objective.foodStand";
            marker.MoveTo(_stand.MarkerPlace);
            _stand.Open(play);
        }

        /// <summary>Returns true while the stand is still his goal.</summary>
        private bool UpdateStand(float deltaTime)
        {
            _stand.Tick(deltaTime);
            if (!_stand.IsDone)
            {
                play.ObjectiveKey = _stand.IsOpen ? "objective.foodStand" : null;
                return true;
            }

            _stand = null;
            ride.IsLocked = false;
            // The burrito brings gas, and with it a new skill: holding it in.
            Tips.Raise(Tips.Squeeze);
            return false;
        }

        private CityDestination Pick(Journey.Leg leg)
        {
            foreach (CityDestination destination in destinations)
            {
                if (destination.Leg == leg)
                {
                    return destination;
                }
            }

            return destinations[0];
        }

        /// <summary>Gordan and the van start in front of the place he comes from.</summary>
        private void PlaceAtStart()
        {
            CityDestination start = Journey.IsBackFromPub && pubStart != null ? pubStart : _destination;
            Transform vanStart = start.VanStart;
            van.PlaceAt(vanStart.position, vanStart.rotation);

            // The body of the walker only follows a new position while it is switched off.
            walker.gameObject.SetActive(false);
            walker.StandAt(start.WalkerStart.position, start.WalkerStart.eulerAngles.y);
            walker.gameObject.SetActive(true);
        }

        private void UpdateGoal()
        {
            Transform parking = _destination.Parking;
            bool isVanThere = RouteRules.Distance(van.transform.position, parking.position) <= settings.ParkingRadius;
            Goal goal = RouteRules.Next(ride.IsInVan, isVanThere);
            if (goal == _goal)
            {
                return;
            }

            _goal = goal;
            Interactable door = _destination.Door;
            if (door != null)
            {
                door.IsAvailable = goal == Goal.Enter;
            }

            // Between two jobs he may always stop for a beer, only not before he ate at the stand.
            if (pubDoor != null && pubDoor != door)
            {
                pubDoor.IsAvailable = _stand == null;
            }

            (string objective, Transform place) = goal switch
            {
                Goal.GetIn => ("objective.van", vanMark),
                Goal.Drive => (_destination.DriveKey, parking),
                Goal.GetOut => ("objective.getOut", parking),
                Goal.Enter => (_destination.EnterKey, _destination.transform),
                _ => throw new ArgumentOutOfRangeException()
            };
            play.ObjectiveKey = objective;
            marker.MoveTo(place);
            Speak(goal);
        }

        /// <summary>He comments on each part of the way only once.</summary>
        private void Speak(Goal goal)
        {
            if (goal == Goal.Drive && !_hasDeparted)
            {
                _hasDeparted = true;
                play.Dialogue.Play(_destination.Departure.Lines);
            }
            else if (goal == Goal.Enter && !_hasArrived)
            {
                _hasArrived = true;
                play.Dialogue.Play(_destination.Arrival.Lines);
            }
        }

        private void OnUsed(Interactable thing)
        {
            if (_stand != null && _stand.Use(thing))
            {
                return;
            }

            if (thing == null || _isLeaving)
            {
                return;
            }

            if (thing == _destination.Door)
            {
                GoThrough(_destination.Scene);
            }
            else if (thing == pubDoor)
            {
                Journey.IsPubVisit = true;
                GoThrough(GameScenes.Pub);
            }
        }

        private void GoThrough(string scene)
        {
            _isLeaving = true;
            _leavingTo = scene;
            play.CanWalk = false;
            play.Fade.GoDark();
        }

        private void Leave() => GameScenes.Continue(_leavingTo, pointerLock);
    }
}
