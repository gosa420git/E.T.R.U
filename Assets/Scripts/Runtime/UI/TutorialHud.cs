using System;
using Etru.Core;
using Etru.Localization;
using Etru.Tutorial;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>
    /// The window over the whole screen for the tips of the prologue and for yes-or-no questions. A tip waits until
    /// the player has the controls, then the game pauses under it; OK shows the next tip or goes back to playing.
    /// The tip for the cleaning has three steps with a little animation: the mouse on the right, what it does in the
    /// game on the left.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class TutorialHud : MonoBehaviour, IModalScreen
    {
        private const string HiddenClass = "hidden";
        private const string BossClass = "modal-window--boss";
        private const int CleanSteps = 3;

        /// <summary>One loop of a step's animation, in seconds.</summary>
        private const float LoopSeconds = 2.4f;

        [Tooltip("The parts that can be paused: FirstPersonPlay and, in a scene with a toilet, its CleaningSession.")]
        [SerializeField] private MonoBehaviour[] sources = Array.Empty<MonoBehaviour>();
        [SerializeField] private Localizer localizer;
        [SerializeField] private HudSettings hud;

        private VisualElement _modal;
        private VisualElement _window;
        private VisualElement _demo;
        private VisualElement _demoGame;
        private VisualElement _demoMouse;
        private Label _badge;
        private Label _title;
        private Label _step;
        private Label _body;
        private Button _yes;
        private Button _no;

        private IPauseSource _paused;
        private string _tip;
        private int _page;
        private float _pageStart;
        private string _questionTitle;
        private string _questionBody;
        private string _yesKey;
        private string _noKey;
        private Action<bool> _answer;

        public bool IsOpen { get; private set; }

        private bool IsQuestion => _answer != null;

        private void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            root.pickingMode = PickingMode.Ignore;
            _modal = root.Q("modal");
            _window = root.Q("modal-window");
            _demo = root.Q("demo");
            _demoGame = root.Q("demo-game");
            _demoMouse = root.Q("demo-mouse");
            _badge = root.Q<Label>("modal-badge");
            _title = root.Q<Label>("modal-title");
            _step = root.Q<Label>("modal-step");
            _body = root.Q<Label>("modal-body");
            _yes = root.Q<Button>("modal-yes");
            _no = root.Q<Button>("modal-no");
            _demoGame.generateVisualContent += DrawGame;
            _demoMouse.generateVisualContent += DrawMouse;
            // On the press: going back to playing asks the browser for the mouse, which only a click may do.
            MenuButtons.OnPress(_yes, () => Choose(true));
            MenuButtons.OnPress(_no, () => Choose(false));
            localizer.LanguageChanged += RefreshTexts;
            ModalScreen.Current = this;
            Close();
        }

        private void OnDisable()
        {
            _demoGame.generateVisualContent -= DrawGame;
            _demoMouse.generateVisualContent -= DrawMouse;
            localizer.LanguageChanged -= RefreshTexts;
            if (ReferenceEquals(ModalScreen.Current, this))
            {
                ModalScreen.Current = null;
            }
        }

        public void Ask(string titleKey, string bodyKey, string yesKey, string noKey, Action<bool> answer)
        {
            _questionTitle = titleKey;
            _questionBody = bodyKey;
            _yesKey = yesKey;
            _noKey = noKey;
            _answer = answer;
            _tip = null;
            Open();
        }

        private void LateUpdate()
        {
            if (IsOpen)
            {
                if (_tip == Tips.Clean)
                {
                    _demoGame.MarkDirtyRepaint();
                    _demoMouse.MarkDirtyRepaint();
                }

                return;
            }

            // A tip waits for a moment when the player has the controls and no other window is up.
            if (MapScreen.Current is { IsOpen: true } || FindPlaying() == null || !Tips.TryNext(out string next))
            {
                return;
            }

            _tip = next;
            _page = 0;
            Open();
        }

        private IPauseSource FindPlaying()
        {
            foreach (MonoBehaviour behaviour in sources)
            {
                if (behaviour != null && behaviour.isActiveAndEnabled && behaviour is IPauseSource { IsPlaying: true } source)
                {
                    return source;
                }
            }

            return null;
        }

        private void Open()
        {
            if (!IsOpen)
            {
                _paused = FindPlaying();
                _paused?.Pause();
            }

            IsOpen = true;
            _pageStart = Time.unscaledTime;
            _modal.EnableInClassList(HiddenClass, false);
            RefreshTexts();
        }

        private void Close()
        {
            IsOpen = false;
            _tip = null;
            _answer = null;
            _modal.EnableInClassList(HiddenClass, true);
        }

        private void Choose(bool yes)
        {
            if (!IsOpen)
            {
                return;
            }

            if (IsQuestion)
            {
                Action<bool> answer = _answer;
                Finish();
                answer(yes);
                return;
            }

            if (_tip == Tips.Clean && _page < CleanSteps - 1)
            {
                _page++;
                _pageStart = Time.unscaledTime;
                RefreshTexts();
                return;
            }

            // The next tip in the same window, or back to the game.
            if (Tips.TryNext(out string next))
            {
                _tip = next;
                _page = 0;
                _pageStart = Time.unscaledTime;
                RefreshTexts();
                return;
            }

            Finish();
        }

        private void Finish()
        {
            Close();
            _paused?.Resume();
            _paused = null;
        }

        private void RefreshTexts()
        {
            if (!IsOpen)
            {
                return;
            }

            bool isBoss = _tip == Tips.Boss;
            bool hasSteps = _tip == Tips.Clean;
            _window.EnableInClassList(BossClass, isBoss);
            _demo.EnableInClassList(HiddenClass, !hasSteps);
            _step.EnableInClassList(HiddenClass, !hasSteps);
            _no.EnableInClassList(HiddenClass, !IsQuestion);
            _badge.EnableInClassList(HiddenClass, IsQuestion);
            if (IsQuestion)
            {
                _title.text = localizer.Get(_questionTitle);
                _body.text = localizer.Get(_questionBody);
                _yes.text = localizer.Get(_yesKey);
                _no.text = localizer.Get(_noKey);
                return;
            }

            _badge.text = localizer.Get(isBoss ? "tutorial.bossBadge" : "tutorial.new");
            _title.text = localizer.Get($"tutorial.{_tip}.title");
            _body.text = localizer.Get(hasSteps ? $"tutorial.{_tip}.{_page + 1}.body" : $"tutorial.{_tip}.body");
            _step.text = localizer.Format("tutorial.step", _page + 1, CleanSteps);
            _yes.text = localizer.Get("tutorial.ok");
        }

        /// <summary>0 to 1 over most of a loop, then a short rest at the end.</summary>
        private float Progress()
        {
            float loop = Mathf.Repeat(Time.unscaledTime - _pageStart, LoopSeconds) / LoopSeconds;
            return Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(loop / 0.7f));
        }

        /// <summary>Where the circle of the start and the mouse go in the third step.</summary>
        private Vector2 Wander(float time) =>
            new(Mathf.Cos(time * 1.3f) * 0.3f + Mathf.Sin(time * 0.7f) * 0.05f, Mathf.Sin(time * 2.1f) * 0.25f);

        /// <summary>The left square: the toilet from Gordan's eyes, nearer or further, or the circle of the start.</summary>
        private void DrawGame(MeshGenerationContext context)
        {
            Rect area = context.visualElement.contentRect;
            if (area.width <= 0f)
            {
                return;
            }

            Painter2D painter = context.painter2D;
            Vector2 middle = area.center;
            float unit = Mathf.Min(area.width, area.height);
            if (_page < 2)
            {
                // Mouse forward: he steps closer and the toilet grows. Mouse back: it shrinks.
                float near = _page == 0 ? Progress() : 1f - Progress();
                float scale = Mathf.Lerp(0.55f, 1f, near) * unit * 0.42f;
                Ellipse(painter, middle + new Vector2(0f, scale * 0.15f), new Vector2(scale * 0.75f, scale), Color.white);
                Ellipse(painter, middle + new Vector2(0f, scale * 0.25f), new Vector2(scale * 0.5f, scale * 0.7f),
                    new Color(0.62f, 0.8f, 0.9f));
                Ellipse(painter, middle + new Vector2(scale * 0.12f, scale * 0.05f), new Vector2(scale * 0.16f, scale * 0.1f),
                    new Color(0.35f, 0.2f, 0.08f));
                return;
            }

            // Hold: the circle wanders and the pointer chases it until the ring is full.
            float time = Time.unscaledTime - _pageStart;
            Vector2 ring = middle + Wander(time) * unit;
            Vector2 pointer = middle + Wander(time - 0.35f) * unit;
            float fill = Mathf.Repeat(time / 3f, 1f);
            painter.lineWidth = 6f;
            painter.strokeColor = new Color(1f, 1f, 1f, 0.6f);
            painter.BeginPath();
            painter.Arc(ring, unit * 0.12f, Angle.Degrees(0f), Angle.Degrees(360f));
            painter.Stroke();
            painter.strokeColor = hud.MapGoal;
            painter.BeginPath();
            painter.Arc(ring, unit * 0.12f, Angle.Degrees(-90f), Angle.Degrees(-90f + 360f * fill));
            painter.Stroke();
            MapView.DrawDot(painter, pointer, 7f, Color.white);
        }

        /// <summary>The right square: the mouse that moves forward, back, or is held and steered.</summary>
        private void DrawMouse(MeshGenerationContext context)
        {
            Rect area = context.visualElement.contentRect;
            if (area.width <= 0f)
            {
                return;
            }

            Painter2D painter = context.painter2D;
            float unit = Mathf.Min(area.width, area.height);
            Vector2 offset = _page switch
            {
                0 => new Vector2(0f, -Progress() * unit * 0.25f + unit * 0.1f),
                1 => new Vector2(0f, Progress() * unit * 0.25f - unit * 0.1f),
                _ => Wander(Time.unscaledTime - _pageStart) * unit * 0.6f
            };

            if (_page < 2)
            {
                // A faint arrow shows the way the mouse goes.
                float tip = _page == 0 ? -1f : 1f;
                Vector2 arrow = area.center + new Vector2(unit * 0.36f, 0f);
                painter.strokeColor = new Color(1f, 1f, 1f, 0.35f);
                painter.lineWidth = 6f;
                painter.BeginPath();
                painter.MoveTo(arrow - new Vector2(0f, tip * unit * 0.2f));
                painter.LineTo(arrow + new Vector2(0f, tip * unit * 0.2f));
                painter.MoveTo(arrow + new Vector2(-unit * 0.06f, tip * unit * 0.12f));
                painter.LineTo(arrow + new Vector2(0f, tip * unit * 0.2f));
                painter.LineTo(arrow + new Vector2(unit * 0.06f, tip * unit * 0.12f));
                painter.Stroke();
            }

            Vector2 centre = area.center + offset;
            var half = new Vector2(unit * 0.14f, unit * 0.22f);
            Ellipse(painter, centre, half, new Color(0.9f, 0.9f, 0.92f));
            // The left button is held in the third step.
            painter.fillColor = _page == 2 ? hud.MapGoal : new Color(0.75f, 0.75f, 0.8f);
            painter.BeginPath();
            painter.MoveTo(centre + new Vector2(-half.x * 0.92f, -half.y * 0.15f));
            painter.LineTo(centre + new Vector2(-half.x * 0.92f, -half.y * 0.45f));
            painter.Arc(centre, half.x * 0.92f, Angle.Degrees(180f), Angle.Degrees(270f));
            painter.LineTo(centre + new Vector2(0f, -half.y * 0.15f));
            painter.ClosePath();
            painter.Fill();
            painter.strokeColor = new Color(0.3f, 0.3f, 0.35f);
            painter.lineWidth = 3f;
            painter.BeginPath();
            painter.MoveTo(centre + new Vector2(0f, -half.y));
            painter.LineTo(centre + new Vector2(0f, -half.y * 0.15f));
            painter.MoveTo(centre + new Vector2(-half.x, -half.y * 0.15f));
            painter.LineTo(centre + new Vector2(half.x, -half.y * 0.15f));
            painter.Stroke();
        }

        /// <summary>A filled ellipse made of short lines, because Painter2D only draws circular arcs.</summary>
        private static void Ellipse(Painter2D painter, Vector2 centre, Vector2 radius, Color colour)
        {
            const int segments = 32;
            painter.fillColor = colour;
            painter.BeginPath();
            for (int i = 0; i <= segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                Vector2 point = centre + new Vector2(Mathf.Cos(angle) * radius.x, Mathf.Sin(angle) * radius.y);
                if (i == 0)
                {
                    painter.MoveTo(point);
                }
                else
                {
                    painter.LineTo(point);
                }
            }

            painter.ClosePath();
            painter.Fill();
        }
    }
}
