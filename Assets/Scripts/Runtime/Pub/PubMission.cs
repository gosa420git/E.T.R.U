using System;
using Etru.Cleaning;
using Etru.Core;
using Etru.Dialogues;
using Etru.Mission;
using Etru.Tutorial;
using Etru.Walking;
using UnityEngine;

namespace Etru.Pub
{
    /// <summary>
    /// The pub between two jobs: Gordan buys beer with the money from cleaning and fills his bladder.
    /// After the first beer the boss calls and sends him to the raft.
    /// </summary>
    public sealed class PubMission : MonoBehaviour
    {
        private enum Stage
        {
            BeforeCall,
            Ringing,
            Call,
            ReadyToLeave,
            Leaving,

            /// <summary>He came in on his own between two jobs: a beer if he wants, no call, and out when he likes.</summary>
            Visit
        }

        [SerializeField] private PubSettings settings;
        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private PointerLock pointerLock;

        [Header("Things to use")]
        [Tooltip("In the order of PubSettings.Beers.")]
        [SerializeField] private Interactable[] beers = Array.Empty<Interactable>();
        [SerializeField] private Interactable bartender;
        [SerializeField] private Interactable exit;
        [Tooltip("The phone of the pub on the bar.")]
        [SerializeField] private Phone landline;

        [Header("Dialogues")]
        [SerializeField] private DialogueScript arrival;
        [SerializeField] private DialogueScript bartenderTalk;
        [Tooltip("The boss calls Gordan's own phone.")]
        [SerializeField] private DialogueScript callMobile;
        [Tooltip("The boss calls the phone of the pub.")]
        [SerializeField] private DialogueScript callLandline;

        private Interactable _landlineButton;
        private Stage _stage;
        private Bladder _bladder;
        private Drinking _drinking;
        private int _beersDrunk;
        private float _callWait;
        private float _messageLeft;
        private float _mobileTime;

        /// <summary>Localization key of a short message, such as "not enough money", or null.</summary>
        public string MessageKey { get; private set; }

        /// <summary>The beer that Gordan drinks right now, or null.</summary>
        public Drinking Drinking => _drinking;

        /// <summary>The beer that Gordan looks at, or null.</summary>
        public Beer? FocusedBeer
        {
            get
            {
                int index = Array.IndexOf(beers, play.Focus);
                return index >= 0 ? settings.Beers[index] : (Beer?)null;
            }
        }

        /// <summary>One of the phones makes noise in this moment.</summary>
        public bool IsRinging => _stage == Stage.Ringing &&
            (IsMobileCall ? landline.Pattern.IsRingingAt(_mobileTime) : landline.IsRinging);

        /// <summary>The boss calls Gordan's own phone, not the one of the pub.</summary>
        public bool IsMobileCall { get; private set; }

        private void Awake()
        {
            _landlineButton = landline.GetComponent<Interactable>();
        }

        private void OnEnable()
        {
            play.Used += OnUsed;
            play.HintUsed += OnHintUsed;
        }

        private void OnDisable()
        {
            play.Used -= OnUsed;
            play.HintUsed -= OnHintUsed;
        }

        private void Start()
        {
            // Played on its own, for example with Play in this scene, he comes in as if from a job:
            // with money for a few rounds and an empty bladder.
            if (!Journey.HasBeenPaid && Journey.Wallet.Dinars == 0)
            {
                Journey.Wallet.Earn(settings.TestDinars);
                Journey.BladderMl = 0f;
            }

            _bladder = new Bladder(settings.CapacityMl, Journey.BladderMl);
            foreach (Interactable beer in beers)
            {
                beer.IsAvailable = true;
            }

            bartender.IsAvailable = true;
            if (Journey.IsPubVisit)
            {
                _stage = Stage.Visit;
                exit.IsAvailable = true;
                play.ObjectiveKey = "objective.pubVisit";
                return;
            }

            exit.IsAvailable = false;
            Tips.Raise(Tips.Pub);
            play.ObjectiveKey = "objective.beer";
            play.Dialogue.Play(arrival.Lines);
        }

        private void Update()
        {
            if (!play.Tick(Time.deltaTime))
            {
                return;
            }

            landline.Tick(Time.deltaTime);
            UpdateMessage(Time.deltaTime);
            UpdateDrinking(Time.deltaTime);

            switch (_stage)
            {
                case Stage.BeforeCall when _drinking == null && IsTimeForTheCall():
                    _callWait += Time.deltaTime;
                    if (_callWait >= settings.CallDelaySeconds)
                    {
                        StartRinging();
                    }

                    break;
                case Stage.Ringing:
                    _mobileTime += Time.deltaTime;
                    break;
                case Stage.Call when !play.Dialogue.IsPlaying:
                    EndCall();
                    break;
                case Stage.ReadyToLeave:
                    play.ObjectiveKey = _bladder.Fill >= settings.ReadyFill ? "objective.raft" : "objective.fillUp";
                    break;
                case Stage.Leaving when play.Fade.IsDark:
                    if (Journey.IsPubVisit)
                    {
                        // Back to the same leg of the story, in front of the pub.
                        Journey.IsPubVisit = false;
                        Journey.IsBackFromPub = true;
                    }
                    else
                    {
                        Journey.Current = Journey.Leg.ToRaft;
                    }

                    GameScenes.Continue(GameScenes.City, pointerLock);
                    break;
            }
        }

        private bool IsTimeForTheCall() =>
            _beersDrunk >= settings.BeersBeforeCall || !BarRules.CanAffordAny(settings.Beers, Journey.Wallet.Dinars);

        private void OnUsed(Interactable thing)
        {
            int beer = Array.IndexOf(beers, thing);
            if (beer >= 0)
            {
                Order(settings.Beers[beer]);
            }
            else if (thing == bartender && !play.Dialogue.IsPlaying)
            {
                play.Dialogue.Play(bartenderTalk.Lines);
            }
            else if (thing == _landlineButton && _stage == Stage.Ringing)
            {
                landline.PickUp();
                Answer(callLandline);
            }
            else if (thing == exit && _stage is Stage.ReadyToLeave or Stage.Visit)
            {
                play.CanWalk = false;
                play.Fade.GoDark();
                _stage = Stage.Leaving;
            }
        }

        private void OnHintUsed()
        {
            if (_stage == Stage.Ringing && IsMobileCall)
            {
                play.HintKey = null;
                Answer(callMobile);
            }
        }

        private void Order(Beer beer)
        {
            if (_drinking != null)
            {
                return;
            }

            OrderResult result = BarRules.Check(beer, Journey.Wallet.Dinars, _bladder.Fill, settings.FullFill);
            if (result != OrderResult.Served || !Journey.Wallet.TrySpend(beer.price))
            {
                ShowMessage(result == OrderResult.BladderFull ? "pub.full" : "pub.noMoney");
                return;
            }

            _drinking = new Drinking(beer, settings.DrinkSeconds);
            play.CanWalk = false;
        }

        private void UpdateDrinking(float deltaTime)
        {
            if (_drinking == null)
            {
                return;
            }

            _bladder.Add(_drinking.Tick(deltaTime));
            Journey.BladderMl = _bladder.CurrentMl;
            if (_drinking.IsDone)
            {
                _drinking = null;
                _beersDrunk++;
                play.CanWalk = true;
            }
        }

        private void StartRinging()
        {
            Tips.Raise(Tips.Phone);
            IsMobileCall = UnityEngine.Random.value < settings.MobileChance;
            if (IsMobileCall)
            {
                _mobileTime = 0f;
                play.HintKey = "use.mobile";
            }
            else
            {
                landline.StartRinging();
            }

            play.ObjectiveKey = "objective.answer";
            _stage = Stage.Ringing;
        }

        private void Answer(DialogueScript call)
        {
            play.CanWalk = false;
            play.ObjectiveKey = null;
            play.Dialogue.Play(call.Lines);
            _stage = Stage.Call;
        }

        private void EndCall()
        {
            if (!IsMobileCall)
            {
                landline.HangUp();
            }

            play.CanWalk = true;
            exit.IsAvailable = true;
            _stage = Stage.ReadyToLeave;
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
