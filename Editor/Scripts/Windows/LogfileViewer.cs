#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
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

    private TimelineRuler _ruler;
    
    private const float ZoomPerTick = 1.2f;
    private const float PanPixelsPerTick = 60f;
    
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
        
        _ruler.RegisterCallback<WheelEvent>(OnTimelineWheel,TrickleDown.TrickleDown);
    }

    protected override void UnRegisterCallbacks()
    {
        _btnSelectLogfile.clicked -= OnBtnSelectLogfile;
        _btnRetryLoad.clicked -= StartParsing;
        
        _ruler.UnregisterCallback<WheelEvent>(OnTimelineWheel,TrickleDown.TrickleDown);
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
        _timelineRuler.Q<Button>("BTN_Remove").style.display = DisplayStyle.None;
        _timelineRuler.Q<VisualElement>("Content").style.display = DisplayStyle.None;

        _ruler = new TimelineRuler();
        _timelineRuler.Q<VisualElement>("DisplayArea").Add(_ruler);

        var label = _timelineRuler.Q<Label>("Label");
        label.text = "Timeline";
        label.style.fontSize = 12;
        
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
        
        // Track: Events (all)
        _addTrackMenu.menu.AppendAction(EventsTrack.MenuName, _ => { AddTrack(new EventsTrack(_parsedLogfile)); },
            _ => s_tracks.Any(track => track is EventsTrack)
                ? DropdownMenuAction.Status.Disabled
                : DropdownMenuAction.Status.Normal);
        
        // Track: Event (single)
        _addTrackMenu.menu.AppendAction(
            EventTrack.MenuName,
            _ =>
            {
                var track = new EventTrack(_parsedLogfile);
                
                if (track.WasCreated)
                    AddTrack(track);
            });
        
        _addTrackMenu.menu.AppendSeparator();

        _contentScreen.Q<ToolbarButton>("FitAll").clickable = new Clickable(() =>
        {
            _viewport.FitAll();
            RefreshTimeline();
        });
    }

    private ToolbarMenu _addTrackMenu;

    private VisualElement MakeTrack()
    {
        var element = _timelineTrackElement.Instantiate();
        
        var displayArea = element.Q<VisualElement>("DisplayArea");
        displayArea.RegisterCallback<WheelEvent>(OnTimelineWheel,TrickleDown.TrickleDown);
        
        return element;
    }

    private void OnTimelineWheel(WheelEvent evt)
    {
        if (_viewport == null)
            return;

        if (evt.currentTarget is not VisualElement area)
            return;

        var rect = area.contentRect;

        if (rect.width <= 0 || float.IsNaN(rect.width))
            return;

        // Zoom: Ctrl + Scroll
        if (evt.ctrlKey || evt.actionKey)
        {
            if (Mathf.Approximately(evt.delta.y, 0f))
                return;

            var mousePosition = area.WorldToLocal(evt.mousePosition);

            var anchor = Mathf.Clamp01(
                (mousePosition.x - rect.xMin) / rect.width
            );

            var scrollTicks =
                evt.delta.y / WheelEvent.scrollDeltaPerTick;

            var factor = Mathf.Pow(
                ZoomPerTick,
                Mathf.Clamp(-scrollTicks, -8f, 8f)
            );

            _viewport.Zoom(factor, anchor);
        }

        // Pan: Shift + Scroll or horizontal touchpad scrolling
        else
        {
            float delta;

            if (evt.shiftKey)
            {
                delta = Mathf.Abs(evt.delta.x) > Mathf.Abs(evt.delta.y)
                    ? evt.delta.x
                    : evt.delta.y;
            }
            else if (Mathf.Abs(evt.delta.x) > Mathf.Abs(evt.delta.y))
            {
                delta = evt.delta.x;
            }
            else
            {
                // Allow normal vertical ListView scrolling
                return;
            }

            if (Mathf.Approximately(delta, 0f))
                return;

            var scrollTicks =
                delta / WheelEvent.scrollDeltaPerTick;

            var deltaPixels = scrollTicks * PanPixelsPerTick;

            var deltaTime =
                deltaPixels / rect.width * _viewport.VisibleDuration;

            _viewport.Pan(deltaTime);
        }

        RefreshTimeline();

        evt.StopImmediatePropagation();
    }
    
    private void RefreshTimeline()
    {
        _ruler?.Refresh();

        if (s_tracksList == null)
            return;

        s_tracksList.Query<TimelineDisplay>()
            .ForEach(display => display.Refresh());
    }

    private void BindTrack(VisualElement element, int index)
    {
        if (s_tracksList.itemsSource[index]
            is not TimelineTrack track)
            return;

        track.BindUI(element);

        var displayArea =
            element.Q<VisualElement>("DisplayArea");

        track.BindTimeline(displayArea, _viewport);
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
        
        LoadTracksConfig();
        
        Debug.Log($"Total: {_viewport.TotalDuration}");
        Debug.Log($"Visible Start: {_viewport.VisibleStart}");
        Debug.Log($"Visible End: {_viewport.VisibleEnd}");

        _viewport.FitAll();
        
        _ruler.SetViewport(_viewport);
    }

    private void AddTrack(TimelineTrack newTrack)
    {
        s_tracks.Add(newTrack);
        s_tracksList.RefreshItems();
        
        UpdateTracksConfig();
    }
    
    public static void RemoveTrack(TimelineTrack track)
    {
        s_tracks.Remove(track);
        s_tracksList.RefreshItems();
        
        UpdateTracksConfig();
    }

    private static void UpdateTracksConfig()
    {
        var config = new StringBuilder();

        for (var i = 0; i < s_tracks.Count; i++)
        {
            if (i > 0)
                config.Append(";;");
            
            var track = s_tracks[i];
            config.Append(track.ToJson());
        }

        SaveValues.Logging.TracksConfig = config.ToString();
    }
    
    private void LoadTracksConfig()
    {
        s_tracks.Clear();

        var config = SaveValues.Logging.TracksConfig;

        if (string.IsNullOrEmpty(config))
            return;

        var tracks = config.Split(";;");

        foreach (var trackString in tracks)
        {
            var args = trackString.Split("::", 2);
            var type = typeof(TimelineTrack).Assembly.GetType(args[0]);

            if (type == null || !typeof(TimelineTrack).IsAssignableFrom(type))
                continue;
            
            var method = type.GetMethod("FromJson", BindingFlags.Public | BindingFlags.Static);

            if (method == null)
            {
                Debug.LogWarning($"Missing FromJson method on {type.Name}");
                continue;
            }

            var json = args.Length == 1 ? null : args[1];
            
            if (method.Invoke(null, new object[] { _parsedLogfile, json }) is TimelineTrack track)
                s_tracks.Add(track);
        }
        
        s_tracksList.RefreshItems();
    }
}

}
#endif
