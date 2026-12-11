#if UNITY_EDITOR
using System.IO;

namespace MegaPint.Editor.Scripts
{

/// <summary> Partial lookup table for constants containing Logging values  </summary>
internal static partial class Constants
{
    public static class Logging
    {
        public static class Images
        {
            private static readonly string s_images = Path.Combine(s_base, "Images");
        }

        public static class UserInterface
        {
            private static readonly string s_windows = Path.Combine(s_userInterface, "Windows");
            public static readonly string LogfileViewer = Path.Combine(s_windows, "Logfile Viewer");
            public static readonly string TimelineTrackElement = Path.Combine(LogfileViewer, "Timeline Track");
            public static readonly string InputWindowEventTrack = Path.Combine(LogfileViewer, "Input Window Event Track");
        }
        
        private static readonly string s_base = Path.Combine("MegaPint", "Logging");
        private static readonly string s_userInterface = Path.Combine(s_base, "User Interface");
    }
}

}
#endif
