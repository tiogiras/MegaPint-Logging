#if UNITY_EDITOR
using MegaPint.Editor.Scripts.GUI.Utility;
using MegaPint.Editor.Scripts.Logic;
using UnityEditor;
using UnityEngine.UIElements;

namespace MegaPint.Editor.Scripts
{

internal static partial class DisplayContent
{
    #region Private Methods

    // Called by reflection
    // ReSharper disable once UnusedMember.Local
    private static void Logging(DisplayContentReferences refs)
    {
        InitializeDisplayContent(
            refs,
            new TabSettings {info = true, guides = false, help = false, api = false},
            new TabActions
            {
                info = LoggingActivateLinks,
            });
    }

    /// <summary> Activate the links needed in the display content </summary>
    /// <param name="root"> Root visual element of the display content </param>
    private static void LoggingActivateLinks(VisualElement root)
    {
        root.ActivateLinks(
            evt =>
            {
                switch (evt.linkID)
                {
                    // ----------------- EXAMPLE -----------------
                    // case "validatorView":
                    //     EditorApplication.ExecuteMenuItem(
                    //         Constants.Validators.Links.ValidatorView);
                    //
                    //     break;
                }
            });
    }

    #endregion
}

}
#endif
