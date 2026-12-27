using System;
using Etru.Core;
using Etru.Dialogues;
using Etru.Mission.Ride;
using Etru.Route;
using Etru.Walking;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>The way to a job: from the office door into the van, through the city and to the next door.</summary>
    public sealed class CityMission : MonoBehaviour
    {
        [SerializeField] private RouteSettings settings;
        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private PointerLock pointerLock;
        [SerializeField] private VanRide ride;
        [SerializeField] private Transform van;
        [SerializeField] private GoalMarker marker;
        [SerializeField] private DialogueScript departure;
        [SerializeField] private DialogueScript arrival;

        [Header("Places")]
        [SerializeField] private Transform vanMark;
        [SerializeField] private Transform parking;
        [SerializeField] private Transform doorMark;
        [SerializeField] private Interactable door;

        private Goal? _goal;
        private bool _hasDeparted;
        private bool _hasArrived;
        private bool _isLeaving;

        private void OnEnable() => play.Used += OnUsed;

        private void OnDisable() => play.Used -= OnUsed;

        private void Start() => UpdateGoal();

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
                    PostOfficeStart.Current = PostOfficeStart.Place.Entrance;
                    GameScenes.Continue(GameScenes.PostOffice, pointerLock);
                }

                return;
            }

            UpdateGoal();
        }

        private void UpdateGoal()
        {
            bool isVanThere = RouteRules.Distance(van.position, parking.position) <= settings.ParkingRadius;
            Goal goal = RouteRules.Next(ride.IsInVan, isVanThere);
            if (goal == _goal)
            {
                return;
            }

            _goal = goal;
            door.IsAvailable = goal == Goal.Enter;
            (string objective, Transform place) = goal switch
            {
                Goal.GetIn => ("objective.van", vanMark),
                Goal.Drive => ("objective.drive", parking),
                Goal.GetOut => ("objective.getOut", parking),
                Goal.Enter => ("objective.postDoor", doorMark),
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
                play.Dialogue.Play(departure.Lines);
            }
            else if (goal == Goal.Enter && !_hasArrived)
            {
                _hasArrived = true;
                play.Dialogue.Play(arrival.Lines);
            }
        }

        private void OnUsed(Interactable thing)
        {
            if (thing == door && !_isLeaving)
            {
                _isLeaving = true;
                play.CanWalk = false;
                play.Fade.GoDark();
            }
        }
    }
}
