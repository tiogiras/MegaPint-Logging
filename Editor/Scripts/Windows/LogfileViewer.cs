#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using GUIUtility = MegaPint.Editor.Scripts.GUI.Utility.GUIUtility;

namespace MegaPint.Editor.Scripts.Windows
{

/// <summary> Editor window to show any and all analytic functions for a logfile of the Logging package </summary>
internal class LogfileViewer : EditorWindowBase
{
    private VisualTreeAsset _baseWindow;
    private VisualElement _root;
    private Label _logfilePath;

    private Button _btnSelectLogfile;

    private string _path;

    #region Public Methods
    
    public override EditorWindowBase ShowWindow()
    {
        titleContent.text = "Logfile Viewer";

        // minSize = new Vector2(700, 350); TODO Define ------------------------------------------------------------------------------

        if (!SaveValues.Logging.ApplyPSLogfileViewer)
            return this;

        // this.CenterOnMainWin(850, 450); TODO Define ------------------------------------------------------------------------------
        SaveValues.Logging.ApplyPSLogfileViewer = false;

        return this;
    }

    #endregion

    #region Protected Methods

    protected override string BasePath()
    {
        return Constants.Logging.UserInterface.LogfileViewer;
    }

    protected override void CreateGUI()
    {
        base.CreateGUI();

        _root = rootVisualElement;
        _root.Clear();

        var content = GUIUtility.Instantiate(_baseWindow, _root);
        content.style.flexGrow = 1;
        
        CreateGUIContent(content);
        RegisterCallbacks();
    }

    protected override bool LoadResources()
    {
        _baseWindow = Resources.Load <VisualTreeAsset>(BasePath());

        return _baseWindow;
    }

    protected override void RegisterCallbacks()
    {
        _btnSelectLogfile.clicked += OnBtnSelectLogfile;
    }

    protected override void UnRegisterCallbacks()
    {
        _btnSelectLogfile.clicked -= OnBtnSelectLogfile;
    }

    #endregion
    
    private void CreateGUIContent(VisualElement content)
    {
        _logfilePath = content.Q<Label>("LogfilePath");
        UpdateLogfilePathVisuals();
        
        _btnSelectLogfile = content.Q<Button>("BTN_Select");
    }

    private void UpdateLogfilePathVisuals()
    {
        if (string.IsNullOrEmpty(_path))
        {
            const string placeholder = "Select a logfile to continue...";
            _logfilePath.text = placeholder;
            _logfilePath.tooltip = placeholder;
            
            return;
        }
        
        _logfilePath.text = $"<b>{Path.GetFileName(_path)}</b> ({_path})";
        _logfilePath.tooltip = _path;
    }
    
    private void OnBtnSelectLogfile()
    {
        var path = EditorUtility.OpenFilePanel("Select logfile", SaveValues.Logging.LastLogfileDirectory, "txt");
        SaveValues.Logging.LastLogfileDirectory = Path.GetDirectoryName(path);
        
        if (!File.Exists(path))
            return;
        
        _path = path;
        UpdateLogfilePathVisuals();
    }
}

}
#endif
