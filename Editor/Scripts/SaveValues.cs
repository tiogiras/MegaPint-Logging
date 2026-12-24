using MegaPint.Editor.Scripts.Settings;

#if UNITY_EDITOR

namespace MegaPint.Editor.Scripts
{

/// <summary> Partial class storing saveData values (Logging) </summary>
internal static partial class SaveValues
{
    public static class Logging
    {
        private static CacheValue <bool> s_applyPSLogfileViewer = new() {defaultValue = true};
        private static CacheValue <string> s_lastLogfileDirectory = new() {defaultValue = "", value = ""};
        private static CacheValue <string> s_tracksConfig = new() {defaultValue = "", value = ""};
        
        
        private static SettingsBase s_settings;
        
        private static SettingsBase _Settings
        {
            get
            {
                if (MegaPintMainSettings.Exists())
                    return s_settings ??= MegaPintMainSettings.instance.GetSetting("Logging");

                return null;
            }
        }
        
        public static bool ApplyPSLogfileViewer
        {
            get => ValueProperty.Get("ApplyPS_LogfileViewer", ref s_applyPSLogfileViewer, _Settings);
            set => ValueProperty.Set("ApplyPS_LogfileViewer", value, ref s_applyPSLogfileViewer, _Settings);
        }
        
        public static string LastLogfileDirectory
        {
            get => ValueProperty.Get("LastLogfileDirectory", ref s_lastLogfileDirectory, _Settings);
            set => ValueProperty.Set("LastLogfileDirectory", value, ref s_lastLogfileDirectory, _Settings);
        }

        public static string TracksConfig
        {
            get => ValueProperty.Get("TracksConfig", ref s_tracksConfig, _Settings);
            set => ValueProperty.Set("TracksConfig", value, ref s_tracksConfig, _Settings);
        }
    }
}

}
#endif
