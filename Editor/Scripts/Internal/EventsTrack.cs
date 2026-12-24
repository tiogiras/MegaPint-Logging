namespace MegaPint.Editor.Scripts.Internal
{
    public class EventsTrack : TimelineTrack
    {
        public static string MenuName = "Events (All)";
        
        public EventsTrack()
        {
            trackName = "Events (All)";
        }

        protected override string ToJsonInternal()
        {
            return string.Empty;
        }

        // Called via reflection during track loading / LogfileViewerWindow creation
        public static TimelineTrack FromJson(string _)
        {
            return new EventsTrack();
        }
    }
}