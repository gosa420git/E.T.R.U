using Etru.Cleaning;
using Etru.Localization;
using Etru.Mission;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>
    /// Gordan's money and bladder, always on the screen: on foot, in the van, in the pub and at the toilet.
    /// It only reads the game state and rebuilds a text when what it shows has changed.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class StatusHud : MonoBehaviour
    {
        [SerializeField] private BladderSettings bladder;
        [SerializeField] private Localizer localizer;
        [Tooltip("The cleaning of this scene, if it has one. While it runs, its bladder is the one that drains.")]
        [SerializeField] private CleaningSession cleaning;

        private VisualElement _fill;
        private Label _money;
        private Label _bladder;
        private int _shownDinars = -1;
        private int _shownMl = -1;

        /// <summary>Millilitres in the bladder now. During the cleaning the stream drains them.</summary>
        private float CurrentMl =>
            cleaning != null && cleaning.isActiveAndEnabled && cleaning.Bladder != null
                ? cleaning.Bladder.CurrentMl
                : Journey.BladderMl;

        private void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _fill = root.Q("bladder-fill");
            _money = root.Q<Label>("money");
            _bladder = root.Q<Label>("bladder");
            localizer.LanguageChanged += Refresh;
        }

        private void OnDisable() => localizer.LanguageChanged -= Refresh;

        private void LateUpdate()
        {
            int dinars = Journey.Wallet.Dinars;
            if (dinars != _shownDinars)
            {
                _shownDinars = dinars;
                _money.text = localizer.Format("status.money", dinars);
            }

            int ml = Mathf.RoundToInt(CurrentMl);
            if (ml != _shownMl)
            {
                _shownMl = ml;
                _bladder.text = localizer.Format("status.bladder", ml, Mathf.RoundToInt(bladder.CapacityMl));
                _fill.style.width = Length.Percent(Mathf.Clamp01(ml / bladder.CapacityMl) * 100f);
            }
        }

        private void Refresh()
        {
            _shownDinars = -1;
            _shownMl = -1;
        }
    }
}
