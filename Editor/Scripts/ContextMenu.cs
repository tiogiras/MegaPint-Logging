using MegaPint.Editor.Scripts.PackageManager.Packages;
using MegaPint.Editor.Scripts.Windows;
using UnityEditor;

#if UNITY_EDITOR

namespace MegaPint.Editor.Scripts
{

/// <summary> Partial class used to store MenuItems </summary>
internal static partial class ContextMenu
{
    public static class Logging
    {
        private static readonly MenuItemSignature s_logfileViewerSignature = new()
        {
            package = PackageKey.Logging, signature = "Logfile Viewer"
        };

        #region Private Methods
        
        [MenuItem(MenuItemPackages + "/Logfile Viewer %l", false)]
        private static void OpenLogfileViewer()
        {
            TryOpen <LogfileViewer>(false, s_logfileViewerSignature);
        }

        #endregion
    }
}

}
#endif
