using UnityEngine;
using UnityEngine.UIElements;

namespace MegaPint.Editor.Scripts.Internal
{
    public class EventsTrack : TimelineTrack
    {
        public static string MenuName = "Events (All)";

        private ParsedLogfile _logfile;
        
        public EventsTrack(ParsedLogfile logfile)
        {
            _logfile = logfile;
            trackName = "Events (All)";
        }
        
        public override void BindUI(VisualElement element)
        {
            base.BindUI(element);
            
            var content = element.Q<VisualElement>("Content");
            var amountLabel = content.Q<Label>("Amount");
            
            amountLabel.text = $"x{_logfile.GetAmount(DataType.Event):N0}";
        }

        protected override string ToJsonInternal()
        {
            return string.Empty;
        }

        // Called via reflection during track loading / LogfileViewerWindow creation
        public static TimelineTrack FromJson(ParsedLogfile logfile, string _)
        {
            return new EventsTrack(logfile);
        }
    }
}