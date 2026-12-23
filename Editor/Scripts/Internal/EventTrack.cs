using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using GUIUtility = MegaPint.Editor.Scripts.GUI.Utility.GUIUtility;

namespace MegaPint.Editor.Scripts.Internal
{
    public class EventTrack : TimelineTrack
    {
        public static string MenuName = "Event";
        
        public EventTrack()
        {
            var inputWindow = ScriptableObject.CreateInstance<InputWindow>();
            inputWindow.ShowModalUtility();
        }

        private class InputWindow : EditorWindow
        {
            private void CreateGUI()
            {
                var contentTemplate = Resources.Load<VisualTreeAsset>(Constants.Logging.UserInterface.InputWindowEventTrack);
                
                var content = GUIUtility.Instantiate(contentTemplate, rootVisualElement);
                content.style.flexGrow = 1;
            }
        }
    }
}