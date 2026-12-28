using Etru.Localization;
using Etru.Mission;
using Etru.Pub;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>
    /// Money and bladder in the pub, the price of the beer that Gordan looks at, the ringing phone and short messages.
    /// It only reads the game state and rebuilds a text when what it shows has changed.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class PubHud : MonoBehaviour
    {
        private const string HiddenClass = "hidden";

        [SerializeField] private PubMission mission;
        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private Localizer localizer;

        private VisualElement _screen;
        private VisualElement _bladderFill;
        private VisualElement _bladderReady;
        private VisualElement _beer;
        private VisualElement _drink;
        private VisualElement _drinkFill;
        private Label _money;
        private Label _bladderTitle;
        private Label _bladderText;
        private Label _ring;
        private Label _beerName;
        private Label _beerInfo;
        private Label _drinkText;
        private Label _message;

        private int _shownDinars = -1;
        private int _shownMl = -1;
        private string _shownBeer;
        private string _shownMessage;
        private bool _isRingShown;
        private bool _isDrinkShown;

        private void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _screen = root.Q("pub");
            _bladderFill = root.Q("bladder-fill");
            _bladderReady = root.Q("bladder-ready");
            _beer = root.Q("beer");
            _drink = root.Q("drink");
            _drinkFill = root.Q("drink-fill");
            _money = root.Q<Label>("money");
            _bladderTitle = root.Q<Label>("bladder-title");
            _bladderText = root.Q<Label>("bladder-text");
            _ring = root.Q<Label>("ring");
            _beerName = root.Q<Label>("beer-name");
            _beerInfo = root.Q<Label>("beer-info");
            _drinkText = root.Q<Label>("drink-text");
            _message = root.Q<Label>("message");
            localizer.LanguageChanged += RefreshTexts;
        }

        private void Start()
        {
            _bladderReady.style.left = Length.Percent(mission.ReadyFill * 100f);
            RefreshTexts();
        }

        private void OnDisable() => localizer.LanguageChanged -= RefreshTexts;

        private void LateUpdate()
        {
            bool isShown = play.State == PlayState.Playing;
            _screen.EnableInClassList(HiddenClass, !isShown);
            if (!isShown)
            {
                return;
            }

            ShowMoney(mission.Dinars);
            ShowBladder(Mathf.RoundToInt(mission.BladderMl));
            ShowBeer(mission.FocusedBeer);
            ShowDrinking(mission.Drinking);
            ShowMessage(mission.MessageKey);

            if (mission.IsRinging != _isRingShown)
            {
                _isRingShown = mission.IsRinging;
                _ring.EnableInClassList(HiddenClass, !_isRingShown);
                RefreshRing();
            }
        }

        private void RefreshTexts()
        {
            _shownDinars = -1;
            _shownMl = -1;
            _shownBeer = null;
            _shownMessage = null;
            _bladderTitle.text = localizer.Get("pub.bladder");
            _drinkText.text = localizer.Get("pub.drinking");
            _message.EnableInClassList(HiddenClass, true);
            RefreshRing();
        }

        /// <summary>His own phone and the one of the pub sound different.</summary>
        private void RefreshRing() =>
            _ring.text = localizer.Get(mission.IsMobileCall ? "phone.mobileRing" : "phone.ring");

        private void ShowMoney(int dinars)
        {
            if (dinars != _shownDinars)
            {
                _shownDinars = dinars;
                _money.text = localizer.Format("pub.money", dinars);
            }
        }

        private void ShowBladder(int ml)
        {
            if (ml == _shownMl)
            {
                return;
            }

            _shownMl = ml;
            _bladderText.text = localizer.Format("pub.bladderMl", ml, Mathf.RoundToInt(mission.CapacityMl));
            _bladderFill.style.width = Length.Percent(Mathf.Clamp01(ml / mission.CapacityMl) * 100f);
        }

        private void ShowBeer(Beer? beer)
        {
            string key = beer?.nameKey;
            if (key == _shownBeer)
            {
                return;
            }

            _shownBeer = key;
            _beer.EnableInClassList(HiddenClass, beer == null);
            if (beer is { } shown)
            {
                _beerName.text = localizer.Get(shown.nameKey);
                _beerInfo.text = localizer.Format("pub.beerInfo", shown.price, Mathf.RoundToInt(shown.fillMl));
            }
        }

        private void ShowDrinking(Drinking drinking)
        {
            bool isDrinking = drinking != null;
            if (isDrinking != _isDrinkShown)
            {
                _isDrinkShown = isDrinking;
                _drink.EnableInClassList(HiddenClass, !isDrinking);
            }

            if (isDrinking)
            {
                _drinkFill.style.width = Length.Percent(drinking.Progress * 100f);
            }
        }

        private void ShowMessage(string key)
        {
            if (key == _shownMessage)
            {
                return;
            }

            _shownMessage = key;
            _message.EnableInClassList(HiddenClass, key == null);
            if (key != null)
            {
                _message.text = localizer.Get(key);
            }
        }
    }
}
