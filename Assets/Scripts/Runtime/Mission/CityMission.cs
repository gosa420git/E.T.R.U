using System;
using Etru.Core;
using Etru.Driving;
using Etru.Food;
using Etru.Mission.Ride;
using Etru.Route;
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

        private CityDestination _destination;
        private FoodStand _stand;
        private Goal? _goal;
        private bool _hasDeparted;
        private bool _hasArrived;
        private bool _isLeaving;
        private bool _hasLeaked;

        /// <summary>The clock of a way on which Gordan has to hold it, or null.</summary>
        public BladderHold Hold { get; private set; }

        private void Awake()
        {
            _destination = Pick(Journey.Current);
            _stand = _destination.Stand;
            if (_destination.Hold != null)
            {
                Hold = _destination.Hold.Start();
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

            UpdateHold(Time.deltaTime);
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
            return false;
        }

        /// <summary>The clock only runs while the game runs, and stops at the door.</summary>
        private void UpdateHold(float deltaTime)
        {
            if (Hold == null)
            {
                return;
            }

            Journey.BladderMl = Hold.Tick(deltaTime, Journey.BladderMl);
            if (Hold.IsLeaking && !_hasLeaked)
            {
                _hasLeaked = true;
                if (_destination.Leak != null)
                {
                    play.Dialogue.Play(_destination.Leak.Lines);
                }
            }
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
            Transform vanStart = _destination.VanStart;
            van.PlaceAt(vanStart.position, vanStart.rotation);

            // The body of the walker only follows a new position while it is switched off.
            walker.gameObject.SetActive(false);
            walker.StandAt(_destination.WalkerStart.position, _destination.WalkerStart.eulerAngles.y);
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

            if (thing == _destination.Door && thing != null && !_isLeaving)
            {
                _isLeaving = true;
                play.CanWalk = false;
                play.Fade.GoDark();
            }
        }

        private void Leave() => GameScenes.Continue(_destination.Scene, pointerLock);
    }
}
