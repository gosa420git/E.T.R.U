using Etru.Dialogues;
using Etru.Food;
using Etru.Walking;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>
    /// One way through the city: where Gordan and the van stand at the start, where to park and which door to go
    /// through. Its own position is the place in front of the door where the marker floats at the end.
    /// </summary>
    public sealed class CityDestination : MonoBehaviour
    {
        [SerializeField] private Journey.Leg leg;

        [Header("Start")]
        [SerializeField] private Transform walkerStart;
        [SerializeField] private Transform vanStart;

        [Header("End")]
        [SerializeField] private Transform parking;
        [Tooltip("Leave empty when the place is not built yet. The way then ends at the parking place.")]
        [SerializeField] private Interactable door;
        [Tooltip("Scene behind the door.")]
        [SerializeField] private string scene;

        [Header("Texts")]
        [SerializeField] private string driveKey;
        [SerializeField] private string enterKey;
        [SerializeField] private DialogueScript departure;
        [SerializeField] private DialogueScript arrival;

        [Header("Stop on foot before the van (leave empty when there is none)")]
        [Tooltip("A food stand near the start. He eats there before he can get into the van.")]
        [SerializeField] private FoodStand stand;

        [Header("Holding it (leave empty when he does not have to)")]
        [Tooltip("How long he can hold it on this way before the bladder starts to leak.")]
        [SerializeField] private HoldSettings hold;
        [Tooltip("What he says when it starts to leak.")]
        [SerializeField] private DialogueScript leak;

        public Journey.Leg Leg => leg;
        public Transform WalkerStart => walkerStart;
        public Transform VanStart => vanStart;
        public Transform Parking => parking;
        public Interactable Door => door;
        public string Scene => scene;
        public string DriveKey => driveKey;
        public string EnterKey => enterKey;
        public DialogueScript Departure => departure;
        public DialogueScript Arrival => arrival;
        public FoodStand Stand => stand;
        public HoldSettings Hold => hold;
        public DialogueScript Leak => leak;
    }
}
