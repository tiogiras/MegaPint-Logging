#if UNITY_EDITOR

namespace MegaPint.Editor.Scripts
{

/// <summary> Partial class storing saveData values (Logging) </summary>
internal static partial class SaveValues
{
    public static class Logging
    {
        // ----------------- EXAMPLE -----------------
        /*private static CacheValue <bool> s_showChildren = new() {defaultValue = false};

        private static SettingsBase s_settings;

        public static bool ShowChildren
        {
            get => ValueProperty.Get("showChildren", ref s_showChildren, _Settings);
            set => ValueProperty.Set("showChildren", value, ref s_showChildren, _Settings);
        }

        private static SettingsBase _Settings
        {
            get
            {
                if (MegaPintMainSettings.Exists())
                    return s_settings ??= MegaPintMainSettings.instance.GetSetting("Validators");

                return null;
            }
        }*/
    }
}

}
#endif
