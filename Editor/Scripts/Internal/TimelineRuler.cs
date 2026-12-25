using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace MegaPint.Editor.Scripts.Internal
{
    public class TimelineRuler : VisualElement
    {
        private TimelineViewport _viewport;

        private readonly List<float> _majorTicks = new();
        private readonly List<float> _minorTicks = new();
        private readonly List<Label> _labels = new();

        private const float TargetMajorTickSpacing = 100f;
        private const float TargetMinorTickSpacing = 15f;

        private const float MajorTickHeight = 12f;
        private const float MinorTickHeight = 6f;

        private const float LabelPadding = 4f;
        private const float LabelGap = 6f;

        private const float BoundaryDemoteDistance = 20f;
        private const float BoundaryMergeDistance = 2f;

        private const double MinTickInterval = 0.001;
        private const double Epsilon = 0.000000001;

        private static readonly Color s_majorTickColor = new(0.65f, 0.65f, 0.65f);
        private static readonly Color s_minorTickColor = new(0.4f, 0.4f, 0.4f);

        public TimelineRuler()
        {
            style.flexGrow = 1;
            style.overflow = Overflow.Hidden;

            generateVisualContent += Draw;

            RegisterCallback<GeometryChangedEvent>(_ => Refresh());
        }

        #region Public Methods

        public void SetViewport(TimelineViewport viewport)
        {
            _viewport = viewport;

            Refresh();
        }

        public void Refresh()
        {
            _majorTicks.Clear();
            _minorTicks.Clear();

            foreach (var label in _labels)
                label.style.display = DisplayStyle.None;

            var width = contentRect.width;

            if (_viewport == null || float.IsNaN(width) || float.IsInfinity(width) || width <= 1)
            {
                MarkDirtyRepaint();
                return;
            }

            var start = _viewport.VisibleStart;
            var end = _viewport.VisibleEnd;
            var duration = end - start;

            if (duration <= 0 || double.IsNaN(duration) || double.IsInfinity(duration))
            {
                MarkDirtyRepaint();
                return;
            }

            var majorInterval = CalculateNiceInterval(duration / width * TargetMajorTickSpacing);
            var minorInterval = CalculateMinorInterval(majorInterval, duration, width);
            var labelFormat = CalculateLabelFormat(Math.Min(majorInterval, duration));

            GenerateMajorTicks(start, end, majorInterval, width, labelFormat);
            GenerateMinorTicks(start, end, majorInterval, minorInterval, width);

            MarkDirtyRepaint();
        }

        #endregion

        #region Tick Generation

        private void GenerateMajorTicks(
            double start,
            double end,
            double interval,
            float width,
            string labelFormat)
        {
            // Exact viewport boundaries
            _majorTicks.Add(0.5f);
            _majorTicks.Add(width - 0.5f);

            var labelIndex = 0;

            // End label has priority
            var endLabel = GetLabel(labelIndex++);
            var endLabelWidth = PrepareLabel(endLabel, end, labelFormat);
            var endLabelLeft = Mathf.Max(0, width - endLabelWidth - LabelPadding);

            endLabel.style.left = endLabelLeft;

            // Start label
            var startLabel = GetLabel(labelIndex);
            var startLabelWidth = PrepareLabel(startLabel, start, labelFormat);

            var previousLabelRight = 0f;

            if (LabelPadding + startLabelWidth + LabelGap < endLabelLeft)
            {
                startLabel.style.left = LabelPadding;
                previousLabelRight = LabelPadding + startLabelWidth;
                labelIndex++;
            }
            else
            {
                startLabel.style.display = DisplayStyle.None;
            }

            // Regular major ticks
            var firstTick = (long)Math.Ceiling(start / interval);

            for (var i = firstTick; i * interval < end; i++)
            {
                var time = i * interval;

                // Skip exact viewport boundaries
                if (time <= start + Epsilon || time >= end - Epsilon)
                    continue;

                var x = (float)_viewport.TimeToPixel(time, width);

                var boundaryDistance = Mathf.Min(x, width - x);

                switch (boundaryDistance)
                {
                    // Merge ticks that are almost identical
                    case < BoundaryMergeDistance:
                        continue;
                    // Demote major ticks close to viewport boundaries
                    case < BoundaryDemoteDistance:
                        _minorTicks.Add(x);
                        continue;
                }

                _majorTicks.Add(x);

                // Create or reuse a label
                var label = GetLabel(labelIndex);
                var labelWidth = PrepareLabel(label, time, labelFormat);
                var labelLeft = x + LabelPadding;
                var labelRight = labelLeft + labelWidth;

                // Avoid overlapping labels
                if (labelLeft < previousLabelRight + LabelGap || labelRight + LabelGap > endLabelLeft)
                {
                    label.style.display = DisplayStyle.None;
                    continue;
                }

                label.style.left = labelLeft;
                previousLabelRight = labelRight;
                labelIndex++;
            }
        }

        private void GenerateMinorTicks(
            double start,
            double end,
            double majorInterval,
            double minorInterval,
            float width)
        {
            if (minorInterval >= majorInterval)
                return;

            var firstTick = (long)Math.Ceiling(start / minorInterval);

            for (var i = firstTick; i * minorInterval < end; i++)
            {
                var time = i * minorInterval;

                // Skip exact viewport boundaries
                if (time <= start + Epsilon || time >= end - Epsilon)
                    continue;

                // Skip already processed major ticks
                if (IsMultiple(time, majorInterval))
                    continue;

                var x = (float)_viewport.TimeToPixel(time, width);

                var boundaryDistance = Mathf.Min(x, width - x);

                // Avoid overlapping viewport boundaries
                if (boundaryDistance < BoundaryMergeDistance)
                    continue;

                _minorTicks.Add(x);
            }
        }

        #endregion

        #region Rendering

        private void Draw(MeshGenerationContext context)
        {
            var painter = context.painter2D;
            var height = contentRect.height;

            DrawTicks(painter, _minorTicks, height, MinorTickHeight, s_minorTickColor);
            DrawTicks(painter, _majorTicks, height, MajorTickHeight, s_majorTickColor);
        }

        private static void DrawTicks(
            Painter2D painter,
            List<float> ticks,
            float height,
            float length,
            Color color)
        {
            if (ticks.Count == 0)
                return;

            painter.strokeColor = color;
            painter.lineWidth = 1f;

            painter.BeginPath();

            foreach (var x in ticks)
            {
                painter.MoveTo(new Vector2(x, Mathf.Max(0, height - length)));
                painter.LineTo(new Vector2(x, height));
            }

            painter.Stroke();
        }

        #endregion

        #region Labels

        private Label GetLabel(int index)
        {
            if (index < _labels.Count)
                return _labels[index];

            var label = new Label
            {
                pickingMode = PickingMode.Ignore,
                style =
                {
                    position = Position.Absolute,
                    top = 0,
                    fontSize = 10,
                    whiteSpace = WhiteSpace.NoWrap,
                    marginLeft = 0,
                    marginRight = 0,
                    paddingLeft = 0,
                    paddingRight = 0
                }
            };

            _labels.Add(label);
            Add(label);

            return label;
        }

        private static float PrepareLabel(Label label, double time, string format)
        {
            label.text = FormatTime(time, format);
            label.style.display = DisplayStyle.Flex;

            return label.MeasureTextSize(
                label.text,
                0, MeasureMode.Undefined,
                0, MeasureMode.Undefined
            ).x;
        }

        private static string CalculateLabelFormat(double interval)
        {
            return interval switch
            {
                >= 0.1 - Epsilon => "0.#",
                >= 0.01 - Epsilon => "0.##",
                _ => "0.###"
            };
        }

        #endregion

        #region Interval Calculation

        private static double CalculateNiceInterval(double rawStep)
        {
            rawStep = Math.Max(MinTickInterval, rawStep);

            var magnitude = Math.Pow(10, Math.Floor(Math.Log10(rawStep)));
            var normalized = rawStep / magnitude;

            return normalized switch
            {
                <= 1 + Epsilon => magnitude,
                <= 2 + Epsilon => 2 * magnitude,
                <= 5 + Epsilon => 5 * magnitude,
                _ => 10 * magnitude
            };
        }

        private static double CalculateMinorInterval(double majorInterval, double duration, float width)
        {
            var interval = CalculateNiceInterval(duration / width * TargetMinorTickSpacing);

            // Ensure minor ticks align with major ticks
            while (interval < majorInterval && !IsMultiple(majorInterval, interval))
            {
                interval = CalculateNiceInterval(interval * 1.01);
            }

            return Math.Min(interval, majorInterval);
        }

        private static bool IsMultiple(double value, double divisor)
        {
            var ratio = value / divisor;
            return Math.Abs(ratio - Math.Round(ratio)) < 0.000001;
        }

        #endregion
        
        private static string FormatTime(double time, string format)
        {
            var culture = System.Globalization.CultureInfo.InvariantCulture;

            var decimals = format.Length - 2;
            time = Math.Round(time, decimals);

            if (time < 60)
                return $"{time.ToString(format, culture)}s";

            var minutes = (int)(time / 60);
            var seconds = time % 60;

            if (seconds == 0)
                return $"{minutes}m";

            return $"{minutes}m {seconds.ToString(format, culture)}s";
        }
    }
}