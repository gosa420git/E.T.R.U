using Etru.Cleaning;
using Etru.Localization;
using Etru.Mission;
using Etru.Tutorial;
using UnityEngine.UIElements;
using UnityEngine;

namespace Etru.UI
{
    /// <summary>
    /// Gordan's bladder (a big bar in the middle of the top edge) and his money (upper right corner), always on the
    /// screen: on foot, in the van, in the pub and at the toilet. The gas in his belly shows up under the bladder
    /// once he has eaten something. It only rebuilds a text when what it shows has changed.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class StatusHud : MonoBehaviour
    {
        private const string HiddenClass = "hidden";

        [SerializeField] private BladderSettings bladder;
        [SerializeField] private HudSettings hud;
        [SerializeField] private Localizer localizer;
        [Tooltip("The cleaning of this scene, if it has one. While it runs, its bladder is the one that drains.")]
        [SerializeField] private CleaningSession cleaning;

        private VisualElement _fill;
        private VisualElement _gas;
        private VisualElement _gasFill;
        private Label _gasText;
        private Label _bladderTitle;
        private Label _bladder;
        private Label _moneyTitle;
        private Label _money;
        private Label _coin;
        private Label _change;
        private int _shownDinars = -1;
        private int _shownMl = -1;
        private int _shownGas = -1;
        private bool _isNearlyEmpty;
        private float _changeAge = float.MaxValue;

        /// <summary>Millilitres in the bladder now. During the cleaning the stream drains them.</summary>
        private float CurrentMl =>
            cleaning != null && cleaning.isActiveAndEnabled && cleaning.Bladder != null
                ? cleaning.Bladder.CurrentMl
                : Journey.BladderMl;

        private void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _fill = root.Q("bladder-fill");
            _bladderTitle = root.Q<Label>("bladder-title");
            _bladder = root.Q<Label>("bladder");
            _gas = root.Q("gas");
            _gasFill = root.Q("gas-fill");
            _gasText = root.Q<Label>("gas-text");
            _moneyTitle = root.Q<Label>("money-title");
            _money = root.Q<Label>("money");
            _coin = root.Q<Label>("coin-text");
            _change = root.Q<Label>("money-change");
            _gasFill.style.backgroundColor = hud.GasColour;
            localizer.LanguageChanged += Refresh;
            Refresh();
        }

        private void OnDisable() => localizer.LanguageChanged -= Refresh;

        private void LateUpdate()
        {
            UpdateMoney();
            UpdateBladder();
            UpdateGas();
        }

        private void UpdateMoney()
        {
            int dinars = Journey.Wallet.Dinars;
            if (dinars != _shownDinars)
            {
                // The first value of a scene is no change.
                if (_shownDinars >= 0)
                {
                    int change = dinars - _shownDinars;
                    _change.text = change > 0 ? $"+{change}" : change.ToString();
                    _change.style.color = change > 0 ? hud.MoneyGain : hud.MoneyCost;
                    _changeAge = 0f;
                    Tips.Raise(Tips.Money);
                }

                _shownDinars = dinars;
                _money.text = localizer.Format("status.money", dinars);
            }

            // Unscaled, so it does not stand still in the air under the pause menu.
            bool isFloating = _changeAge < hud.MoneyChangeSeconds;
            _change.EnableInClassList(HiddenClass, !isFloating);
            if (isFloating)
            {
                _changeAge += Time.unscaledDeltaTime;
                float age = _changeAge / hud.MoneyChangeSeconds;
                _change.style.opacity = 1f - age * age;
                _change.style.translate = new Translate(0f, age * 30f);
            }
        }

        private void UpdateBladder()
        {
            int ml = Mathf.RoundToInt(CurrentMl);
            if (ml != _shownMl)
            {
                _shownMl = ml;
                float fill = Mathf.Clamp01(ml / bladder.CapacityMl);
                _bladder.text = localizer.Format("status.bladder", ml, Mathf.RoundToInt(bladder.CapacityMl));
                _fill.style.width = Length.Percent(fill * 100f);
                _fill.style.backgroundColor = hud.BladderColour(fill);
                _isNearlyEmpty = hud.IsNearlyEmpty(fill);
                if (!_isNearlyEmpty)
                {
                    _fill.style.opacity = 1f;
                }
            }

            if (_isNearlyEmpty)
            {
                float wave = Mathf.Sin(Time.unscaledTime * hud.EmptyPulsesPerSecond * Mathf.PI * 2f);
                _fill.style.opacity = Mathf.Lerp(hud.EmptyLowestOpacity, 1f, 0.5f + 0.5f * wave);
            }
        }

        private void UpdateGas()
        {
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
            _bladderTitle.text = localizer.Get("status.bladderTitle");
            _moneyTitle.text = localizer.Get("status.moneyTitle");
            _coin.text = localizer.Get("status.coin");
            _shownMl = -1;
            _shownGas = -1;
            if (_shownDinars >= 0)
            {
                _money.text = localizer.Format("status.money", _shownDinars);
            }
        }
    }
}
