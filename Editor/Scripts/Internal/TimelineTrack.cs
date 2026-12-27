using MegaPint.Editor.Scripts.Windows;
using UnityEngine.UIElements;

namespace MegaPint.Editor.Scripts.Internal
{
    public abstract class TimelineTrack
    {
        protected string trackName;

        public string TrackName => trackName;

        public virtual void BindUI(VisualElement element)
        {
            var label = element.Q<Label>("Label");

            label.text = trackName ?? "Unknown Track";
            label.tooltip = trackName ?? "Unknown Track";

            element.Q<Button>("BTN_Remove").clickable =
                new Clickable(() =>
                    LogfileViewer.RemoveTrack(this));
        }

        public virtual void BindTimeline(
            VisualElement displayArea,
            TimelineViewport viewport)
        {
            displayArea.Clear();
        }

        public string ToJson()
        {
            return $"{GetType()}::{ToJsonInternal()}";
        }

        protected abstract string ToJsonInternal();
    }
}