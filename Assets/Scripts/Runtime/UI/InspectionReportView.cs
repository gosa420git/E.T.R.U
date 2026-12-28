using Etru.Cleaning;
using Etru.Localization;
using Etru.Mission;
using Etru.Mission.Report;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>The inspector's paper after a cleaning job with the pay, and the closing card behind it.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class InspectionReportView : MonoBehaviour
    {
        private const string HiddenClass = "hidden";
        private const string FailedClass = "failed";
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

            if (input.LanguagePressed)
            {
                localizer.Toggle();
            }

            _card.EnableInClassList(HiddenClass, !job.IsEndCardShown);
        }

        private void Show(InspectionReport report)
        {
            _report = report;
            RefreshText();
            _paper.RemoveFromClassList(HiddenClass);
        }

        private void Hide() => _paper.AddToClassList(HiddenClass);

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
