using System;
using Etru.Dialogues;
using Etru.Mission;
using Etru.Walking;
using UnityEngine;

namespace Etru.Food
{
    /// <summary>
    /// A food stand on the street. Gordan orders a dish, pays with the money from cleaning and eats it on the spot.
    /// The dish fills his belly with gas, which he carries into the next scene (<see cref="Journey.GasFill"/>).
    /// The mission of the scene opens it, runs <see cref="Tick"/> and passes on what the player uses.
    /// </summary>
    public sealed class FoodStand : MonoBehaviour
    {
        private enum Stage
        {
            Closed,
            Open,
            Ordering,
            Eating,
            Finishing,
            Done
        }

        [SerializeField] private FoodSettings settings;

        [Header("Things to use")]
        [Tooltip("In the order of FoodSettings.Dishes.")]
        [SerializeField] private Interactable[] dishes = Array.Empty<Interactable>();
        [Tooltip("Where the marker floats while the stand waits for him.")]
        [SerializeField] private Transform markerPlace;

        [Header("Dialogues")]
        [Tooltip("What Gordan says when the stand becomes his goal.")]
        [SerializeField] private DialogueScript intro;
        [Tooltip("Gordan orders and the vendor answers.")]
        [SerializeField] private DialogueScript order;
        [Tooltip("The vendor writes it down because the money is short.")]
        [SerializeField] private DialogueScript onTab;
        [Tooltip("What Gordan says when he has eaten.")]
        [SerializeField] private DialogueScript afterMeal;

        private FirstPersonPlay _play;
        private Stage _stage;
        private Dish _ordered;
        private float _messageLeft;

        /// <summary>Localization key of a short message, such as "he can't eat any more", or null.</summary>
        public string MessageKey { get; private set; }

        /// <summary>The dish that Gordan eats right now, or null.</summary>
        public Eating Eating { get; private set; }

        /// <summary>He has eaten and said his line. The way goes on.</summary>
        public bool IsDone => _stage == Stage.Done;

        /// <summary>The stand waits for him and the player can order.</summary>
        public bool IsOpen => _stage == Stage.Open;

        /// <summary>The vendor gave the last dish on tab.</summary>
        public bool WasOnTab { get; private set; }

        public Transform MarkerPlace => markerPlace;

        /// <summary>The dish that Gordan looks at, or null.</summary>
        public Dish? FocusedDish
        {
            get
            {
                if (_play == null || _stage != Stage.Open)
                {
                    return null;
                }

                int index = Array.IndexOf(dishes, _play.Focus);
                return index >= 0 ? settings.Dishes[index] : (Dish?)null;
            }
        }

        /// <summary>Makes the stand his goal: the boards can be used and Gordan says why he is hungry.</summary>
        public void Open(FirstPersonPlay play)
        {
            _play = play;
            // Played on its own, for example with the editor menu, he comes as if from a job, with a little money.
            if (!Journey.HasBeenPaid && Journey.Wallet.Dinars == 0)
            {
                Journey.Wallet.Earn(settings.TestDinars);
            }

            SetBoards(true);
            _stage = Stage.Open;
            if (intro != null)
            {
                play.Dialogue.Play(intro.Lines);
            }
        }

        /// <summary>Returns true if the thing belongs to the stand.</summary>
        public bool Use(Interactable thing)
        {
            int index = Array.IndexOf(dishes, thing);
            if (index < 0)
            {
                return false;
            }

            if (_stage == Stage.Open)
            {
                Order(settings.Dishes[index]);
            }

            return true;
        }

        /// <summary>Runs one frame. Call it only while the game runs.</summary>
        public void Tick(float deltaTime)
        {
            UpdateMessage(deltaTime);
            switch (_stage)
            {
                case Stage.Ordering when !_play.Dialogue.IsPlaying:
                    Eating = new Eating(_ordered, Journey.GasFill);
                    _stage = Stage.Eating;
                    break;
                case Stage.Eating:
                    Journey.GasFill = Eating.Tick(deltaTime);
                    if (Eating.IsDone)
                    {
                        Eating = null;
                        _stage = Stage.Finishing;
                        if (afterMeal != null)
                        {
                            _play.Dialogue.Play(afterMeal.Lines);
                        }
                    }

                    break;
                case Stage.Finishing when !_play.Dialogue.IsPlaying:
                    _play.CanWalk = true;
                    _stage = Stage.Done;
                    break;
            }
        }

        private void Order(Dish dish)
        {
            StandOrder result = StandRules.Check(
                dish, Journey.Wallet.Dinars, Journey.GasFill, settings.FullGas, settings.GivesOnTab);
            switch (result)
            {
                case StandOrder.Full:
                    ShowMessage("food.full");
                    return;
                case StandOrder.NotEnoughMoney:
                    ShowMessage("food.noMoney");
                    return;
                case StandOrder.Paid:
                    Journey.Wallet.TrySpend(dish.price);
                    break;
            }

            WasOnTab = result == StandOrder.OnTab;
            _ordered = dish;
            SetBoards(false);
            _play.CanWalk = false;
            _play.Dialogue.Play(WasOnTab && onTab != null ? onTab.Lines : order.Lines);
            _stage = Stage.Ordering;
        }

        private void SetBoards(bool isAvailable)
        {
            foreach (Interactable dish in dishes)
            {
                dish.IsAvailable = isAvailable;
            }
        }

        private void ShowMessage(string key)
        {
            MessageKey = key;
            _messageLeft = settings.MessageSeconds;
        }

        private void UpdateMessage(float deltaTime)
        {
            if (MessageKey == null)
            {
                return;
            }

            _messageLeft -= deltaTime;
            if (_messageLeft <= 0f)
            {
                MessageKey = null;
            }
        }
    }
}
