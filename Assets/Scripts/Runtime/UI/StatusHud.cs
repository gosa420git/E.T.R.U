using Etru.Cleaning;
using Etru.Localization;
using Etru.Mission;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>
    /// Gordan's money and bladder, always on the screen: on foot, in the van, in the pub and at the toilet.
    /// The gas in his belly shows up once he has eaten something.
    /// It only reads the game state and rebuilds a text when what it shows has changed.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class StatusHud : MonoBehaviour
    {
        [SerializeField] private BladderSettings bladder;
        [Tooltip("Colours of the bars. Without it the bars keep the colours of StatusHud.uss.")]
        [SerializeField] private HudSettings hud;
        [SerializeField] private Localizer localizer;
        [Tooltip("The cleaning of this scene, if it has one. While it runs, its bladder is the one that drains.")]
        [SerializeField] private CleaningSession cleaning;

        private const string HiddenClass = "hidden";

        private VisualElement _fill;
        private VisualElement _gas;
        private VisualElement _gasFill;
        private Label _gasText;
        private Label _money;
        private Label _bladder;
        private int _shownDinars = -1;
        private int _shownMl = -1;
        private int _shownGas = -1;
        private bool _isDanger;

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
            _gas = root.Q("gas");
            _gasFill = root.Q("gas-fill");
            _gasText = root.Q<Label>("gas-text");
            if (hud != null)
            {
                _gasFill.style.backgroundColor = hud.GasColour;
            }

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
                float fill = Mathf.Clamp01(ml / bladder.CapacityMl);
                _fill.style.width = Length.Percent(fill * 100f);
                if (hud != null)
                {
                    _fill.style.backgroundColor = hud.BladderColour(fill);
                    _isDanger = hud.IsDanger(fill);
                    if (!_isDanger)
                    {
                        _fill.style.opacity = 1f;
                    }
                }
            }

            if (_isDanger)
            {
                // Unscaled, so a full bladder still blinks under the pause menu.
                float wave = Mathf.Sin(Time.unscaledTime * hud.DangerBlinksPerSecond * Mathf.PI * 2f);
                _fill.style.opacity = Mathf.Lerp(hud.DangerLowestOpacity, 1f, 0.5f + 0.5f * wave);
            }

            int gas = Mathf.RoundToInt(Journey.GasFill * 100f);
            if (gas != _shownGas)
            {
                _shownGas = gas;
                _gas.EnableInClassList(HiddenClass, gas <= 0);
                _gasText.text = localizer.Format("status.gas", gas);
                _gasFill.style.width = Length.Percent(Mathf.Clamp(gas, 0, 100));
            }
        }

        private void Refresh()
        {
            _shownDinars = -1;
            _shownMl = -1;
            _shownGas = -1;
        }
    }
}
