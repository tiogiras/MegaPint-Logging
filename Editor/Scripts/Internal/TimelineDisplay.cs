#if UNITY_EDITOR
using UnityEngine.UIElements;

namespace MegaPint.Editor.Scripts.Internal
{
    public abstract class TimelineDisplay : VisualElement
    {
        public abstract void Refresh();
    }
}
#endif