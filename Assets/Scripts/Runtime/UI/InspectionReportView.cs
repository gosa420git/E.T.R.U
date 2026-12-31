using System.Collections.Generic;
using Etru.Cleaning;
using Etru.Localization;
using Etru.Mission;
using Etru.Mission.Report;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>
    /// The inspector's paper after a cleaning job with the pay and the boss's beer money. The player signs it by
    /// scribbling on its line with the mouse, or throws it in the bin at the bottom to clean again. The closing card
    /// of the prologue comes behind it.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class InspectionReportView : MonoBehaviour
    {
        private const string HiddenClass = "hidden";
        private const string FailedClass = "failed";
        private const string SignedClass = "signature--signed";
        private static readonly string[] TickParts = { "mark--tick" };
        private static readonly string[] CrossParts = { "mark--slash", "mark--backslash" };

        [SerializeField] private CleaningJob job;
        [SerializeField] private CleaningInput input;
        [SerializeField] private Localizer localizer;

        private VisualElement _paper;
        private VisualElement _rows;
        private VisualElement _card;
        private Label _title;
        private Label _place;
        private Label _total;
        private Label _pay;
        private Label _bonus;
        private Label _signLabel;
        private VisualElement _signature;
        private Button _bin;
        private Label _binLabel;
        private readonly List<Vector2> _strokes = new();
        private readonly List<int> _strokeStarts = new();
        private float _signedPixels;
        private bool _isSigning;
        private bool _isSigned;
        private Label _stamp;
        private Label _remark;
        private Label _hint;
        private Label _cardTitle;
        private Label _cardBody;
        private InspectionReport _report;

        private void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _paper = root.Q("paper");
            _rows = root.Q("rows");
            _card = root.Q("card");
            _title = root.Q<Label>("title");
            _place = root.Q<Label>("place");
            _total = root.Q<Label>("total");
            _pay = root.Q<Label>("pay");
            _bonus = root.Q<Label>("bonus");
            _signLabel = root.Q<Label>("sign-label");
            _signature = root.Q("signature");
            _bin = root.Q<Button>("bin");
            _binLabel = root.Q<Label>("bin-label");
            _signature.generateVisualContent += DrawSignature;
            _signature.RegisterCallback<PointerDownEvent>(OnSignDown);
            _signature.RegisterCallback<PointerMoveEvent>(OnSignMove);
            _signature.RegisterCallback<PointerUpEvent>(OnSignUp);
            _bin.clicked += job.Reject;
            _stamp = root.Q<Label>("stamp");
            _remark = root.Q<Label>("remark");
            _hint = root.Q<Label>("hint");
            _cardTitle = root.Q<Label>("card-title");
            _cardBody = root.Q<Label>("card-body");

            job.ReportReady += Show;
            job.ReportClosed += Hide;
            localizer.LanguageChanged += RefreshText;
        }

        private void OnDisable()
        {
            _signature.generateVisualContent -= DrawSignature;
            _bin.clicked -= job.Reject;
            job.ReportReady -= Show;
            job.ReportClosed -= Hide;
            localizer.LanguageChanged -= RefreshText;
        }

        private void LateUpdate()
        {
            if (_report == null)
            {
                return;
            }

            // While he walks out, the display on foot listens for this key.
            if (input.LanguagePressed && !_paper.ClassListContains(HiddenClass))
            {
                localizer.Toggle();
            }

            _card.EnableInClassList(HiddenClass, !job.IsEndCardShown);
        }

        private void Show(InspectionReport report)
        {
            _report = report;
            _strokes.Clear();
            _strokeStarts.Clear();
            _signedPixels = 0f;
            _isSigned = false;
            _signature.RemoveFromClassList(SignedClass);
            RefreshText();
            _paper.RemoveFromClassList(HiddenClass);
            _bin.RemoveFromClassList(HiddenClass);
        }

        private void Hide()
        {
            _paper.AddToClassList(HiddenClass);
            _bin.AddToClassList(HiddenClass);
        }

        private void OnSignDown(PointerDownEvent evt)
        {
            if (_isSigned || evt.button != 0)
            {
                return;
            }

            _isSigning = true;
            _signature.CapturePointer(evt.pointerId);
            _strokeStarts.Add(_strokes.Count);
            _strokes.Add(evt.localPosition);
        }

        private void OnSignMove(PointerMoveEvent evt)
        {
            if (!_isSigning)
            {
                return;
            }

            Vector2 point = evt.localPosition;
            _signedPixels += Vector2.Distance(_strokes[_strokes.Count - 1], point);
            _strokes.Add(point);
            _signature.MarkDirtyRepaint();
        }

        /// <summary>A scribble long enough counts as the signature: the same as accepting the paper.</summary>
        private void OnSignUp(PointerUpEvent evt)
        {
            if (!_isSigning)
            {
                return;
            }

            _isSigning = false;
            _signature.ReleasePointer(evt.pointerId);
            if (_signedPixels >= job.SignaturePixels && job.CanSign)
            {
                _isSigned = true;
                _signature.AddToClassList(SignedClass);
                job.Sign();
            }
        }

        private void DrawSignature(MeshGenerationContext context)
        {
            Painter2D painter = context.painter2D;
            painter.strokeColor = new Color(0.1f, 0.15f, 0.45f);
            painter.lineWidth = 4f;
            painter.lineCap = LineCap.Round;
            painter.lineJoin = LineJoin.Round;
            painter.BeginPath();
            for (int s = 0; s < _strokeStarts.Count; s++)
            {
                int from = _strokeStarts[s];
                int to = s + 1 < _strokeStarts.Count ? _strokeStarts[s + 1] : _strokes.Count;
                painter.MoveTo(_strokes[from]);
                for (int i = from + 1; i < to; i++)
                {
                    painter.LineTo(_strokes[i]);
                }
            }

            painter.Stroke();
        }

        private void RefreshText()
        {
            if (_report == null)
            {
                return;
            }

            _title.text = localizer.Get("report.title");
            _place.text = localizer.Get(job.PlaceKey);
            _total.text = localizer.Format("report.total", _report.Total);
            _pay.text = localizer.Format("report.pay", _report.Pay);
            _bonus.EnableInClassList(HiddenClass, _report.BeerBonus <= 0);
            _bonus.text = localizer.Format("report.beerBonus", _report.BeerBonus);
            _signLabel.text = localizer.Get("report.sign");
            _binLabel.text = localizer.Get("report.bin");
            _hint.text = localizer.Get("report.hint");
            _cardTitle.text = localizer.Get(job.CardTitleKey);
            _cardBody.text = localizer.Get(job.CardBodyKey);

            string verdict = _report.Verdict switch
            {
                Verdict.Excellent => "excellent",
                Verdict.Passed => "passed",
                _ => "failed"
            };
            _stamp.text = localizer.Get("report.stamp." + verdict);
            _remark.text = localizer.Get("report.remark." + verdict);
            _stamp.EnableInClassList(FailedClass, _report.Verdict == Verdict.Failed);

            _rows.Clear();
            foreach (ReportRow row in _report.Rows)
            {
                _rows.Add(BuildRow(row));
            }
        }

        private VisualElement BuildRow(ReportRow row)
        {
            var line = new VisualElement();
            line.AddToClassList("row");
            line.EnableInClassList(FailedClass, !row.IsPassed);

            line.Add(BuildBox(row.IsPassed));
            line.Add(new Label(localizer.Get(row.LabelKey)) { name = "row-label" });
            line.Add(new Label(row.Points == 0 ? "0" : row.Points.ToString("+0;-0")) { name = "row-points" });
            return line;
        }

        /// <summary>The marks are drawn as shapes, because the default font may not have a tick.</summary>
        private static VisualElement BuildBox(bool isPassed)
        {
            var box = new VisualElement();
            box.AddToClassList("row-box");
            foreach (string part in isPassed ? TickParts : CrossParts)
            {
                var mark = new VisualElement();
                mark.AddToClassList("mark");
                mark.AddToClassList(part);
                box.Add(mark);
            }

            return box;
        }
    }
}
