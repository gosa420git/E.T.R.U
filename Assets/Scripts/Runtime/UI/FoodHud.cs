using Etru.Food;
using Etru.Localization;
using Etru.Mission;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>
    /// The dish that Gordan looks at on the food stand, with its price and its gas, his eating and short messages.
    /// Money and gas are on <see cref="StatusHud"/>. It only rebuilds a text when what it shows has changed.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class FoodHud : MonoBehaviour
    {
        private const string HiddenClass = "hidden";

        [SerializeField] private FoodStand stand;
        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private Localizer localizer;

        private VisualElement _screen;
        private VisualElement _dish;
        private VisualElement _eat;
        private VisualElement _eatFill;
        private Label _dishName;
        private Label _dishInfo;
        private Label _eatText;
        private Label _message;

        private string _shownDish;
        private string _shownMessage;
        private bool _isEatShown;

        private void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _screen = root.Q("food");
            _dish = root.Q("dish");
            _eat = root.Q("eat");
            _eatFill = root.Q("eat-fill");
            _dishName = root.Q<Label>("dish-name");
            _dishInfo = root.Q<Label>("dish-info");
            _eatText = root.Q<Label>("eat-text");
            _message = root.Q<Label>("message");
            localizer.LanguageChanged += RefreshTexts;
        }

        private void Start() => RefreshTexts();

        private void OnDisable() => localizer.LanguageChanged -= RefreshTexts;

        private void LateUpdate()
        {
            bool isShown = play.State == PlayState.Playing;
            _screen.EnableInClassList(HiddenClass, !isShown);
            if (!isShown)
            {
                return;
            }

            ShowDish(stand.FocusedDish);
            ShowEating(stand.Eating);
            ShowMessage(stand.MessageKey);
        }

        private void RefreshTexts()
        {
            _shownDish = null;
            _shownMessage = null;
            _eatText.text = localizer.Get("food.eating");
            _message.EnableInClassList(HiddenClass, true);
        }

        private void ShowDish(Dish? dish)
        {
            string key = dish?.nameKey;
            if (key == _shownDish)
            {
                return;
            }

            _shownDish = key;
            _dish.EnableInClassList(HiddenClass, dish == null);
            if (dish is { } shown)
            {
                _dishName.text = localizer.Get(shown.nameKey);
                _dishInfo.text = localizer.Format("food.dishInfo", shown.price, Mathf.RoundToInt(shown.gas * 100f));
            }
        }

        private void ShowEating(Eating eating)
        {
            bool isEating = eating != null;
            if (isEating != _isEatShown)
            {
                _isEatShown = isEating;
                _eat.EnableInClassList(HiddenClass, !isEating);
            }

            if (isEating)
            {
                _eatFill.style.width = Length.Percent(eating.Progress * 100f);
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
