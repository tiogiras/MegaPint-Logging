#if UNITY_EDITOR
using System;

namespace MegaPint.Editor.Scripts.Internal
{
    public class TimelineViewport
    {
        public event Action changed;
        
        public DateTime Origin { get; }
        public double TotalDuration { get; }
        
        public double VisibleStart { get; private set; }
        public double VisibleDuration { get; private set; }
        
        public double VisibleEnd => VisibleStart + VisibleDuration;
        public double ZoomFactor => TotalDuration / VisibleDuration;

        private const double _MIN_DURATION = 0.001;

        public TimelineViewport(ParsedLogfile logfile)
        {
            Origin = logfile.StartTime;
            TotalDuration = Math.Max(_MIN_DURATION, logfile.Duration.TotalSeconds);

            FitAll();
        }

        public void FitAll()
        {
            VisibleStart = 0;
            VisibleDuration = TotalDuration;
            
            changed?.Invoke();
        }
        
        public double ToSeconds(DateTime timestamp)
        {
            return (timestamp - Origin).TotalSeconds;
        }

        public DateTime ToTimestamp(double seconds)
        {
            return Origin.AddSeconds(seconds);
        }
        
        public double TimeToPixel(double time, double width)
        {
            return (time - VisibleStart) / VisibleDuration * width;
        }

        public double PixelToTime(double pixel, double width)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));

            return VisibleStart + pixel / width * VisibleDuration;
        }
        
        // anchor: 0-left border 0.25-left 0.5-center 0.75-right 1-right border
        public void Zoom(double factor, double anchor)
        {
            if (factor <= 0 || double.IsNaN(factor) || double.IsInfinity(factor))
                return;

            anchor = Math.Clamp(anchor, 0, 1);

            var anchorTime = VisibleStart + VisibleDuration * anchor;

            VisibleDuration = Math.Clamp(VisibleDuration / factor, _MIN_DURATION, TotalDuration);
            VisibleStart = anchorTime - VisibleDuration * anchor;

            ClampPosition();
            changed?.Invoke();
        }

        private void ClampPosition()
        {
            VisibleStart = Math.Clamp(VisibleStart, 0, TotalDuration - VisibleDuration);
        }
        
        public void Pan(double seconds)
        {
            VisibleStart += seconds;

            ClampPosition();
            changed?.Invoke();
        }
    }
}
#endif