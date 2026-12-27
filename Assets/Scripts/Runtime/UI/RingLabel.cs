using Etru.Localization;
using Etru.Mission;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>Writes the ringing of the phone on the screen, for players without sound.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class RingLabel : MonoBehaviour
    {
        [SerializeField] private OfficeMission mission;
        [SerializeField] private Localizer localizer;

        private Label _label;

        private void OnEnable()
        {
            _label = GetComponent<UIDocument>().rootVisualElement.Q<Label>("ring");
            _label.visible = false;
        }

        private void LateUpdate()
        {
            bool isRinging = mission.IsPhoneRinging;
            if (isRinging == _label.visible)
            {
                return;
            }

            _label.visible = isRinging;
            _label.text = localizer.Get("phone.ring");
        }
    }
}
