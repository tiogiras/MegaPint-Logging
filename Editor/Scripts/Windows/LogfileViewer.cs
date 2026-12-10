#if UNITY_EDITOR
using System.IO;
using System.Linq;
using MegaPint.Editor.Scripts.Internal;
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
    
    private VisualElement _loadingScreen;
    private Label _loadingProcess;
    private Label _loadingError;
    private VisualElement _loadingSpinner;
    private Button _btnRetryLoad;
    
    private VisualElement _contentScreen;

    private ParsedLogfile _parsedLogfile;
    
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
        _btnRetryLoad.clicked += StartParsing;
    }

    protected override void UnRegisterCallbacks()
    {
        _btnSelectLogfile.clicked -= OnBtnSelectLogfile;
        _btnRetryLoad.clicked -= StartParsing;
    }

    #endregion
    
    private void CreateGUIContent(VisualElement content)
    {
        _logfilePath = content.Q<Label>("LogfilePath");
        UpdateLogfilePathVisuals();
        
        _btnSelectLogfile = content.Q<Button>("BTN_Select");
        
        _loadingScreen = content.Q<VisualElement>("LoadingScreen");
        _loadingScreen.style.display = DisplayStyle.None;
        
        _loadingProcess = _loadingScreen.Q<Label>("CurrentLoadingProcess");
        _loadingSpinner = _loadingScreen.Q<VisualElement>("Spinner");
        _loadingSpinner.style.display = DisplayStyle.Flex;
        _loadingError = _loadingScreen.Q<Label>("Error");
        _loadingError.style.display = DisplayStyle.None;
        _btnRetryLoad = _loadingScreen.Q<Button>("BTN_Retry");
        _btnRetryLoad.style.display = DisplayStyle.None;
        
        _contentScreen = content.Q<VisualElement>("ContentScreen");
        _contentScreen.style.display = DisplayStyle.None;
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
        
        if (string.IsNullOrEmpty(path))
            return;
        
        SaveValues.Logging.LastLogfileDirectory = Path.GetDirectoryName(path);
        
        if (!File.Exists(path))
            return;
        
        _path = path;
        UpdateLogfilePathVisuals();
        
        StartParsing();
    }

    private void StartParsing()
    {
        _btnSelectLogfile.SetEnabled(false);
        
        _loadingSpinner.style.display = DisplayStyle.Flex;
        _loadingError.style.display = DisplayStyle.None;
        _btnRetryLoad.style.display = DisplayStyle.None;
        _loadingScreen.style.display = DisplayStyle.Flex;
        _contentScreen.style.display = DisplayStyle.None;
        _loadingProcess.text = string.Empty;

        LogfileParser.subProcessStarted += OnParsingSubProcessStarted;
        LogfileParser.parsingFailed += OnParsingFailed;
        LogfileParser.parsingFinished += OnParsingFinished;
        
        LogfileParser.Parse(_path);
    }

    private void OnParsingFailed(string error)
    {
        _btnSelectLogfile.SetEnabled(true);
        
        _loadingError.text = error;
        
        _loadingSpinner.style.display = DisplayStyle.None;
        _loadingError.style.display = DisplayStyle.Flex;
        _btnRetryLoad.style.display = DisplayStyle.Flex;
        _loadingScreen.style.display = DisplayStyle.Flex;
        _contentScreen.style.display = DisplayStyle.None;
        
        LogfileParser.subProcessStarted -= OnParsingSubProcessStarted;
        LogfileParser.parsingFailed -= OnParsingFailed;
        LogfileParser.parsingFinished -= OnParsingFinished;
    }
    
    private void OnParsingSubProcessStarted(string process)
    {
        _loadingProcess.text = process;
    }

    private void OnParsingFinished(ParsedLogfile parsedLogfile)
    {
        _btnSelectLogfile.SetEnabled(true);

        _contentScreen.style.display = DisplayStyle.Flex;
        _loadingScreen.style.display = DisplayStyle.None;

        LogfileParser.subProcessStarted -= OnParsingSubProcessStarted;
        LogfileParser.parsingFailed -= OnParsingFailed;
        LogfileParser.parsingFinished -= OnParsingFinished;

        _parsedLogfile = parsedLogfile;
    }
}

}
#endif
