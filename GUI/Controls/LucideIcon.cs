using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace GUI.Controls
{
    /// <summary>
    /// Custom WPF Control rendering Lucide Icons (ISC License) with vector fidelity.
    /// Scaled smoothly, crisp line caps, inherits Foreground from parent buttons/text elements.
    /// </summary>
    public class LucideIcon : Control
    {
        static LucideIcon()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(LucideIcon), new FrameworkPropertyMetadata(typeof(LucideIcon)));
            FocusableProperty.OverrideMetadata(typeof(LucideIcon), new FrameworkPropertyMetadata(false));
            IsHitTestVisibleProperty.OverrideMetadata(typeof(LucideIcon), new FrameworkPropertyMetadata(false));
            SnapsToDevicePixelsProperty.OverrideMetadata(typeof(LucideIcon), new FrameworkPropertyMetadata(false));
            UseLayoutRoundingProperty.OverrideMetadata(typeof(LucideIcon), new FrameworkPropertyMetadata(true));
        }

        public LucideIcon()
        {
            ClipToBounds = true;
            SnapsToDevicePixels = false;
            UseLayoutRounding = true;
            RenderOptions.SetEdgeMode(this, EdgeMode.Unspecified);
        }

        public static readonly DependencyProperty KindProperty =
            DependencyProperty.Register(
                nameof(Kind),
                typeof(string),
                typeof(LucideIcon),
                new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.AffectsRender, OnKindChanged));

        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.Register(
                nameof(Size),
                typeof(double),
                typeof(LucideIcon),
                new FrameworkPropertyMetadata(18.0, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender, OnSizeChanged));

        public static readonly DependencyProperty StrokeProperty =
            DependencyProperty.Register(
                nameof(Stroke),
                typeof(Brush),
                typeof(LucideIcon),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty StrokeThicknessProperty =
            DependencyProperty.Register(
                nameof(StrokeThickness),
                typeof(double),
                typeof(LucideIcon),
                new FrameworkPropertyMetadata(2.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public string Kind
        {
            get => (string)GetValue(KindProperty);
            set => SetValue(KindProperty, value);
        }

        public double Size
        {
            get => (double)GetValue(SizeProperty);
            set => SetValue(SizeProperty, value);
        }

        public Brush Stroke
        {
            get => (Brush)GetValue(StrokeProperty);
            set => SetValue(StrokeProperty, value);
        }

        public double StrokeThickness
        {
            get => (double)GetValue(StrokeThicknessProperty);
            set => SetValue(StrokeThicknessProperty, value);
        }

        private static void OnKindChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((LucideIcon)d).InvalidateVisual();
        }

        private static void OnSizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var icon = (LucideIcon)d;
            if (e.NewValue is double s && s > 0)
            {
                if (double.IsNaN(icon.Width)) icon.Width = s;
                if (double.IsNaN(icon.Height)) icon.Height = s;
            }
        }

        protected override Size MeasureOverride(Size constraint)
        {
            double w = !double.IsNaN(Width) && Width > 0 ? Width : (Size > 0 ? Size : 18.0);
            double h = !double.IsNaN(Height) && Height > 0 ? Height : (Size > 0 ? Size : 18.0);
            return new Size(w, h);
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);

            var geom = LucideGeometries.GetGeometry(Kind);
            if (geom == null) return;

            Brush brush = Stroke ?? Foreground ?? Brushes.Black;
            double w = ActualWidth > 0 ? ActualWidth : (Size > 0 ? Size : 18.0);
            double h = ActualHeight > 0 ? ActualHeight : (Size > 0 ? Size : 18.0);
            if (w <= 0 || h <= 0) return;

            // Geometry coordinate space is 24x24
            double scale = Math.Min(w / 24.0, h / 24.0);
            double offsetX = (w - 24.0 * scale) / 2.0;
            double offsetY = (h - 24.0 * scale) / 2.0;

            var pen = new Pen(brush, StrokeThickness)
            {
                StartLineCap = PenLineCap.Round,
                EndLineCap = PenLineCap.Round,
                LineJoin = PenLineJoin.Round
            };
            if (pen.CanFreeze) pen.Freeze();

            dc.PushTransform(new TranslateTransform(offsetX, offsetY));
            dc.PushTransform(new ScaleTransform(scale, scale));
            dc.DrawGeometry(null, pen, geom);
            dc.Pop();
            dc.Pop();
        }
    }
}
