#if UNITY_EDITOR

namespace MegaPint.Editor.Scripts
{

/// <summary> Partial class used to store MenuItems </summary>
internal static partial class ContextMenu
{
    public static class Logging
    {
        // ----------------- EXAMPLE -----------------
        /*private static readonly MenuItemSignature s_validatorViewSignature = new()
        {
            package = PackageKey.PlayModeStartScene, signature = "Validator View"
        };*/

        #region Private Methods

        // ----------------- EXAMPLE -----------------
        /*[MenuItem(MenuItemPackages + "/Validator View", false, 13)]
        private static void OpenValidatorView()
        {
            TryOpen <ValidatorView>(false, s_validatorViewSignature);
        }*/

        #endregion
    }
}

}
#endif
