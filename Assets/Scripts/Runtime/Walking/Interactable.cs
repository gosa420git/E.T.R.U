using UnityEngine;

namespace Etru.Walking
{
    /// <summary>Something Gordan can use while he looks at it. The mission decides when it is available.</summary>
    public sealed class Interactable : MonoBehaviour
    {
        [Tooltip("Localization key of what using it does.")]
        [SerializeField] private string promptKey;
        [SerializeField] private bool isAvailable;

        public string PromptKey => promptKey;

        public bool IsAvailable
        {
            get => isAvailable;
            set => isAvailable = value;
        }
    }
}
