using UnityEngine.UIElements;

namespace MegaPint.Editor.Scripts.Internal
{
    public class EventsTrack : TimelineTrack
    {
        public static string MenuName = "Events (All)";

        private readonly ParsedLogfile _logfile;

        public EventsTrack(ParsedLogfile logfile)
        {
            _logfile = logfile;
            trackName = "Events (All)";
        }

        public override void BindUI(VisualElement element)
        {
            base.BindUI(element);

            var content =
                element.Q<VisualElement>("Content");

            var amountLabel =
                content.Q<Label>("Amount");

            amountLabel.text =
                $"x{_logfile.GetAmount(DataType.Event):N0}";
        }

        public override void BindTimeline(
            VisualElement displayArea,
            TimelineViewport viewport)
        {
            var display =
                displayArea.Q<EventTimelineDisplay>();

            if (display == null)
            {
                displayArea.Clear();

                display = new EventTimelineDisplay();

                displayArea.Add(display);
            }

            display.SetData(_logfile, viewport);
        }

        protected override string ToJsonInternal()
        {
            return string.Empty;
        }

        // Called via reflection during track loading
        public static TimelineTrack FromJson(
            ParsedLogfile logfile,
            string _)
        {
            return new EventsTrack(logfile);
        }
    }
}