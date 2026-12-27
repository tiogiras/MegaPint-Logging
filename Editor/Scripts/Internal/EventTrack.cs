using System;
using System.Linq;
using System.Text.Json.Serialization;
using MegaPint.Editor.Scripts.GUI.Utility;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using GUIUtility = MegaPint.Editor.Scripts.GUI.Utility.GUIUtility;

namespace MegaPint.Editor.Scripts.Internal
{
    public class EventTrack : TimelineTrack
    {
        public static string MenuName = "Event";
        public string EventName;
        [NonSerialized] public bool WasCreated;
        
        private ParsedLogfile _logfile;
        
        public EventTrack(ParsedLogfile logfile)
        {
            _logfile = logfile;
            
            var inputWindow = ScriptableObject.CreateInstance<InputWindow>();
            inputWindow.titleContent = new GUIContent("Track Creation");
            inputWindow.maxSize = new Vector2(340, 140);
            inputWindow.minSize = new Vector2(340, 140);
            
            inputWindow.Logfile = logfile;
            inputWindow.EventTrack = this;
            
            inputWindow.CenterOnMainWin();
            inputWindow.ShowModalUtility();

            // Following is executed after the modal has been closed
            SetTrackName();
        }

        public override void BindUI(VisualElement element)
        {
            base.BindUI(element);
            
            var content = element.Q<VisualElement>("Content");
            var amountLabel = content.Q<Label>("Amount");
            amountLabel.text = $"x{_logfile.GetAmount(DataType.Event, EventName):N0}";
        }
        
        public override void BindTimeline(VisualElement displayArea, TimelineViewport viewport)
        {
            var display = displayArea.Q<EventTimelineDisplay>();

            if (display == null)
            {
                displayArea.Clear();

                display = new EventTimelineDisplay();
                displayArea.Add(display);
            }

            display.SetData(_logfile, viewport, EventName, null);
        }

        private class InputWindow : EditorWindow
        {
            public ParsedLogfile Logfile;
            public EventTrack EventTrack;
            
            private void CreateGUI()
            {
                var contentTemplate = Resources.Load<VisualTreeAsset>(Constants.Logging.UserInterface.InputWindowEventTrack);
                var content = GUIUtility.Instantiate(contentTemplate, rootVisualElement);
                content.style.flexGrow = 1;
                
                var btnCreate = content.Q<Button>("BTN_Create");
                
                var dropdown = content.Q<DropdownField>();
                dropdown.choices = Logfile.EventIdentifiers.ToList();

                dropdown.formatSelectedValueCallback = value =>
                {
                    EventTrack.EventName = value;

                    var hasValue = !string.IsNullOrEmpty(value);
                    btnCreate.SetEnabled(hasValue);
                    
                    return !hasValue ? "Select an event..." : value;
                };

                content.Q<Button>("BTN_Cancel").clickable = new Clickable(Close);
                btnCreate.clickable = new Clickable(() =>
                {
                    EventTrack.WasCreated = true;
                    Close();
                });
            }
        }

        private void SetTrackName()
        {
            trackName = $"Event: {EventName}";
        }
        
        protected override string ToJsonInternal()
        {
            return JsonUtility.ToJson(this);
        }

        // Called via reflection during track loading / LogfileViewerWindow creation
        public static TimelineTrack FromJson(ParsedLogfile logfile, string json)
        {
            var track = JsonUtility.FromJson<EventTrack>(json);
            track.SetTrackName();
            track._logfile = logfile;
            
            return track;
        }
    }
}