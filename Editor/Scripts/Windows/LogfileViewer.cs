#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MegaPint.Editor.Scripts.Internal;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using GUIUtility = MegaPint.Editor.Scripts.GUI.Utility.GUIUtility;

namespace MegaPint.Editor.Scripts.Windows
{

/// <summary> Editor window to show any and all analytic functions for a logfile of the Logging package </summary>
internal class LogfileViewer : EditorWindowBase
{
    private VisualTreeAsset _baseWindow;
    private VisualTreeAsset _timelineTrackElement;
    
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
    private TimelineViewport _viewport;

    private VisualElement _timelineRuler;
    private static ListView s_tracksList;


    private static readonly List<TimelineTrack> s_tracks = new();
    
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
        _timelineTrackElement = Resources.Load<VisualTreeAsset>(Constants.Logging.UserInterface.TimelineTrackElement);

        return _baseWindow && _timelineTrackElement;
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

        _timelineRuler = _contentScreen.Q<VisualElement>("Timeline");
        _timelineRuler.Q<Label>("Label").text = "Timeline";
        _timelineRuler.Q<Button>("BTN_Remove").style.display = DisplayStyle.None;

        s_tracksList = _contentScreen.Q<ListView>("Tracks");
        s_tracksList.bindItem = BindTrack;
        s_tracksList.makeItem = MakeTrack;

        s_tracksList.itemsSource = s_tracks;
        s_tracksList.RefreshItems();
        
        s_tracksList.Q<ScrollView>().contentViewport.RegisterCallback<GeometryChangedEvent>(evt =>
        {
            _timelineRuler.style.width = evt.newRect.width;
        });

        _addTrackMenu = _contentScreen.Q<ToolbarMenu>("AddTrack");
        _addTrackMenu.menu.AppendAction(EventsTrack.MenuName, _ => { AddTrack(new EventsTrack()); },
            _ => s_tracks.Any(track => track is EventsTrack)
                ? DropdownMenuAction.Status.Disabled
                : DropdownMenuAction.Status.Normal);
        
        _addTrackMenu.menu.AppendAction(EventTrack.MenuName, _ => { AddTrack(new EventTrack());});
        _addTrackMenu.menu.AppendSeparator();
    }

    private ToolbarMenu _addTrackMenu;
    
    private void AddTrack(TimelineTrack newTrack)
    {
        s_tracks.Add(newTrack);
        s_tracksList.RefreshItems();
    }

    private VisualElement MakeTrack()
    {
        return _timelineTrackElement.Instantiate();
    }

    private void BindTrack(VisualElement element, int index)
    {
        var track = s_tracksList.itemsSource[index] as TimelineTrack;
        track?.BindUI(element);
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
        _viewport = new TimelineViewport(parsedLogfile);
        
        Debug.Log($"Total: {_viewport.TotalDuration}");
        Debug.Log($"Visible Start: {_viewport.VisibleStart}");
        Debug.Log($"Visible End: {_viewport.VisibleEnd}");

        _viewport.Zoom(2, 0.5);

        Debug.Log($"Zoom: {_viewport.ZoomFactor}");
        Debug.Log($"Visible Start: {_viewport.VisibleStart}");
        Debug.Log($"Visible End: {_viewport.VisibleEnd}");

        _viewport.FitAll();
    }

    public static void RemoveTrack(TimelineTrack track)
    {
        s_tracks.Remove(track);
        s_tracksList.RefreshItems();
    }
}

}
#endif
