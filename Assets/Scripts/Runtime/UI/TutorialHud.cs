using Etru.Localization;
using Etru.Tutorial;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>
    /// The tips of the prologue, one after another on a card at the right edge, each marked NEW (the boss's toilet:
    /// BOSS FIGHT). It shows what <see cref="Tips"/> has waiting. Its clock stops under the pause menu.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class TutorialHud : MonoBehaviour
    {
        private const string HiddenClass = "hidden";
        private const string BossClass = "tip--boss";

        [SerializeField] private Localizer localizer;
        [SerializeField] private HudSettings hud;

        private VisualElement _card;
        private Label _badge;
        private Label _title;
        private Label _body;
        private string _shown;
        private float _age;
        private float _gap;

        private void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _card = root.Q("tip");
            _badge = root.Q<Label>("tip-badge");
            _title = root.Q<Label>("tip-title");
            _body = root.Q<Label>("tip-body");
            localizer.LanguageChanged += RefreshTexts;
            _card.EnableInClassList(HiddenClass, true);
        }

        private void OnDisable() => localizer.LanguageChanged -= RefreshTexts;

        private void LateUpdate()
        {
            float deltaTime = Time.deltaTime;
            if (_shown != null)
            {
                _age += deltaTime;
                _card.style.opacity = Mathf.Clamp01((hud.TipSeconds - _age) * 2f) * Mathf.Clamp01(_age * 4f);
                if (_age < hud.TipSeconds)
                {
                    return;
                }

                _shown = null;
                _card.EnableInClassList(HiddenClass, true);
                _gap = hud.TipGapSeconds;
            }

            _gap -= deltaTime;
            if (_gap > 0f || !Tips.TryNext(out string next))
            {
                return;
            }

            _shown = next;
            _age = 0f;
            _card.EnableInClassList(HiddenClass, false);
            _card.EnableInClassList(BossClass, next == Tips.Boss);
            RefreshTexts();
        }

        private void RefreshTexts()
        {
            if (_shown == null)
            {
                return;
            }

            _badge.text = localizer.Get(_shown == Tips.Boss ? "tutorial.bossBadge" : "tutorial.new");
            _title.text = localizer.Get($"tutorial.{_shown}.title");
            _body.text = localizer.Get($"tutorial.{_shown}.body");
        }
    }
}
