#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UIElements;

namespace MegaPint.Editor.Scripts.Internal
{
    public class EventTimelineDisplay : TimelineDisplay
    {
        private const float BinWidth = 3f;
        private const float MarkerWidth = 2f;
        private const float MarkerPadding = 4f;

        private const int MaxTooltipEvents = 3;

        private static readonly Color s_markerColor =
            new(0.45f, 0.7f, 0.9f);

        private ParsedLogfile _logfile;
        private TimelineViewport _viewport;

        private List<LogData>[] _bins =
            Array.Empty<List<LogData>>();

        private int _binCount;

        private Vector2 _pointerPosition;
        private bool _isPointerOver;

        #region Constructor

        public EventTimelineDisplay()
        {
            style.flexGrow = 1;
            style.minWidth = 0;
            style.minHeight = 0;
            style.alignSelf = Align.Stretch;
            style.overflow = Overflow.Hidden;

            pickingMode = PickingMode.Position;

            generateVisualContent += Draw;

            RegisterCallback<GeometryChangedEvent>(
                _ => Refresh());

            RegisterCallback<PointerEnterEvent>(evt =>
            {
                _isPointerOver = true;
                _pointerPosition = (Vector2)evt.position;
            });

            RegisterCallback<PointerMoveEvent>(evt =>
            {
                _isPointerOver = true;
                _pointerPosition = (Vector2)evt.position;
            });

            RegisterCallback<PointerLeaveEvent>(_ =>
            {
                _isPointerOver = false;
            });

            RegisterCallback<TooltipEvent>(OnTooltip);
        }

        #endregion

        [CanBeNull] private string _logIdentifier;
        [CanBeNull] private string _objectIdentifier;
        
        #region Public Methods

        public void SetData(
            ParsedLogfile logfile,
            TimelineViewport viewport,
            [CanBeNull] string logIdentifier,
            [CanBeNull] string objectIdentifier)
        {
            _logIdentifier = logIdentifier;
            _objectIdentifier = objectIdentifier;
            
            // Release old bin allocations when loading
            // a different logfile.
            if (_logfile != logfile)
            {
                _bins = Array.Empty<List<LogData>>();
                _binCount = 0;
            }

            _logfile = logfile;
            _viewport = viewport;

            Refresh();
        }

        public override void Refresh()
        {
            ClearBins();

            var width = contentRect.width;

            if (_logfile == null ||
                _viewport == null ||
                width <= 0 ||
                float.IsNaN(width) ||
                float.IsInfinity(width))
            {
                MarkDirtyRepaint();
                return;
            }

            _binCount = Mathf.Max(
                1,
                Mathf.CeilToInt(width / BinWidth));

            if (_bins.Length < _binCount)
                Array.Resize(ref _bins, _binCount);

            GenerateBins(width);

            MarkDirtyRepaint();
        }

        /// <summary>
        /// Returns all events belonging to the marker
        /// at the given local position.
        /// Valid until the next Refresh.
        /// </summary>
        public IReadOnlyList<LogData> GetEventsAtPosition(
            Vector2 localPosition)
        {
            var index = GetBinIndex(localPosition);

            if (index < 0)
                return Array.Empty<LogData>();

            return _bins[index];
        }

        #endregion

        #region Bin Generation

        private void ClearBins()
        {
            for (var i = 0; i < _binCount; i++)
                _bins[i]?.Clear();

            _binCount = 0;
        }

        private void GenerateBins(float width)
        {
            LogData[] events;

            if (_logIdentifier != null)
            {
                events = _objectIdentifier != null 
                    ? _logfile.GetEntries(DataType.Event, _logIdentifier, _objectIdentifier)
                    : _logfile.GetEntries(DataType.Event, _logIdentifier);
            }
            else
            {
                events = _logfile.GetEntries(DataType.Event);
            }
            
            if (events == null || events.Length == 0)
                return;

            var visibleStart = _viewport.VisibleStart;
            var visibleEnd = _viewport.VisibleEnd;

            foreach (var entry in events)
            {
                var time = (
                    entry.Timestamp -
                    _logfile.StartTime
                ).TotalSeconds;

                if (time < visibleStart ||
                    time > visibleEnd)
                    continue;

                var pixel = _viewport.VisibleDuration > 0
                    ? (float)_viewport.TimeToPixel(
                        time, width)
                    : 0f;

                var index = Mathf.Clamp(
                    Mathf.FloorToInt(pixel / BinWidth),
                    0,
                    _binCount - 1);

                _bins[index] ??= new List<LogData>();

                _bins[index].Add(entry);
            }
        }

        #endregion

        #region Rendering

        private void Draw(MeshGenerationContext context)
        {
            if (_binCount == 0)
                return;

            var painter = context.painter2D;

            for (var i = 0; i < _binCount; i++)
            {
                var entries = _bins[i];

                if (entries == null || entries.Count == 0)
                    continue;

                var rect = GetMarkerRect(i);

                if (rect.width <= 0 || rect.height <= 0)
                    continue;

                var color = s_markerColor;

                color.a = Mathf.Clamp01(
                    0.6f +
                    Mathf.Log(entries.Count, 2f) * 0.12f);

                painter.fillColor = color;

                painter.BeginPath();

                painter.MoveTo(
                    new Vector2(rect.xMin, rect.yMin));

                painter.LineTo(
                    new Vector2(rect.xMax, rect.yMin));

                painter.LineTo(
                    new Vector2(rect.xMax, rect.yMax));

                painter.LineTo(
                    new Vector2(rect.xMin, rect.yMax));

                painter.ClosePath();
                painter.Fill();
            }
        }

        private Rect GetMarkerRect(int index)
        {
            var rect = contentRect;

            var binStart = index * BinWidth;

            var actualBinWidth = Mathf.Min(
                BinWidth,
                rect.width - binStart);

            var markerWidth = Mathf.Min(
                MarkerWidth,
                actualBinWidth);

            var horizontalOffset =
                (actualBinWidth - markerWidth) * 0.5f;

            var padding = Mathf.Min(
                MarkerPadding,
                rect.height * 0.2f);

            return new Rect(
                rect.xMin + binStart + horizontalOffset,
                rect.yMin + padding,
                markerWidth,
                rect.height - padding * 2f);
        }

        #endregion

        #region Hit Detection

        private int GetBinIndex(Vector2 localPosition)
        {
            if (_binCount == 0 ||
                !contentRect.Contains(localPosition))
                return -1;

            var x = localPosition.x - contentRect.xMin;

            var index = Mathf.Clamp(
                Mathf.FloorToInt(x / BinWidth),
                0,
                _binCount - 1);

            if (_bins[index] == null ||
                _bins[index].Count == 0)
                return -1;

            var markerRect = GetMarkerRect(index);

            if (localPosition.y < markerRect.yMin ||
                localPosition.y > markerRect.yMax)
                return -1;

            return index;
        }

        #endregion

        #region Tooltip

        private void OnTooltip(TooltipEvent evt)
        {
            if (!_isPointerOver)
                return;

            var localPosition =
                this.WorldToLocal(_pointerPosition);

            var index = GetBinIndex(localPosition);

            if (index < 0)
                return;

            evt.tooltip = CreateTooltip(_bins[index]);

            evt.rect = this.LocalToWorld(
                GetMarkerRect(index));

            evt.StopImmediatePropagation();
        }

        private string CreateTooltip(List<LogData> entries)
        {
            var builder = new StringBuilder();

            if (entries.Count > 1)
                builder.AppendLine(
                    $"{entries.Count:N0} Events\n");

            var firstEntries = GetFirstEvents(entries);

            foreach (var entry in firstEntries)
            {
                if (entry == null)
                    continue;

                builder.AppendLine(
                    $"Event: {entry.LogIdentifier}");

                builder.AppendLine(
                    $"Object: {entry.ObjectIdentifier}");

                builder.AppendLine();
            }

            var remaining = entries.Count - MaxTooltipEvents;

            if (remaining > 0)
                builder.AppendLine(
                    $"... {remaining:N0} more events");

            return builder.ToString().TrimEnd();
        }

        private LogData[] GetFirstEvents(List<LogData> entries)
        {
            var first = new LogData[
                Math.Min(entries.Count, MaxTooltipEvents)];

            foreach (var entry in entries)
            {
                for (var i = 0; i < first.Length; i++)
                {
                    if (first[i] != null &&
                        first[i].Timestamp <= entry.Timestamp)
                        continue;

                    for (var j = first.Length - 1; j > i; j--)
                        first[j] = first[j - 1];

                    first[i] = entry;

                    break;
                }
            }

            return first;
        }

        #endregion
    }
}
#endif