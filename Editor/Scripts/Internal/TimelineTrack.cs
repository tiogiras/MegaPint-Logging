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
            element.Q<Label>("Label").text = trackName ?? "Unknown Track";
            element.Q<Button>("BTN_Remove").clickable = new Clickable(() => LogfileViewer.RemoveTrack(this));
        }
    }
}