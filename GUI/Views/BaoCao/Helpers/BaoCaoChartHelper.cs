using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace GUI.Views.BaoCao.Helpers
{
    /// <summary>
    /// Helper tiện ích dùng chung để vẽ biểu đồ vector, đường cong Bezier và định dạng số liệu phân hệ Báo cáo
    /// </summary>
    public static class BaoCaoChartHelper
    {
        public static string FormatShortMoney(decimal amount)
        {
            decimal abs = Math.Abs(amount);
            if (abs >= 1_000_000_000m)
                return $"{amount / 1_000_000_000m:0.#}B";
            if (abs >= 1_000_000m)
                return $"{amount / 1_000_000m:0.#}M";
            if (abs >= 1_000m)
                return $"{amount / 1_000m:0.#}K";
            return $"{amount:N0} đ";
        }

        public static void DrawHorizontalGridLines(Canvas canvas, double width, double height, int lineCount, string colorHex = "#F3EFE9")
        {
            if (canvas == null || width <= 0 || height <= 0 || lineCount <= 1) return;

            var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorHex));
            brush.Freeze();

            for (int l = 0; l < lineCount; l++)
            {
                double y = 5 + l * ((height - 15) / (lineCount - 1.0));
                var line = new Line
                {
                    X1 = 0,
                    Y1 = y,
                    X2 = width,
                    Y2 = y,
                    Stroke = brush,
                    StrokeThickness = 1
                };
                canvas.Children.Add(line);
            }
        }

        public static void DrawCurveSeries(Canvas canvas, List<Point> points, double width, double height, string areaColorHex, string strokeColorHex, double strokeThickness)
        {
            if (canvas == null || points == null || points.Count == 0) return;

            var strokeBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(strokeColorHex));
            strokeBrush.Freeze();

            if (points.Count == 1)
            {
                var dot = new Ellipse
                {
                    Width = 8,
                    Height = 8,
                    Fill = strokeBrush
                };
                Canvas.SetLeft(dot, points[0].X - 4);
                Canvas.SetTop(dot, points[0].Y - 4);
                canvas.Children.Add(dot);
                return;
            }

            var areaBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(areaColorHex));
            areaBrush.Freeze();

            var areaFigure = new PathFigure { StartPoint = points[0], IsClosed = true };
            var lineFigure = new PathFigure { StartPoint = points[0], IsClosed = false };

            for (int i = 1; i < points.Count; i++)
            {
                Point prev = points[i - 1];
                Point curr = points[i];

                double ctrlX1 = prev.X + (curr.X - prev.X) / 2.0;
                double ctrlY1 = prev.Y;
                double ctrlX2 = prev.X + (curr.X - prev.X) / 2.0;
                double ctrlY2 = curr.Y;

                var bezier = new BezierSegment(new Point(ctrlX1, ctrlY1), new Point(ctrlX2, ctrlY2), curr, true);
                areaFigure.Segments.Add(bezier);
                lineFigure.Segments.Add(bezier);
            }

            areaFigure.Segments.Add(new LineSegment(new Point(points[points.Count - 1].X, height), true));
            areaFigure.Segments.Add(new LineSegment(new Point(points[0].X, height), true));

            var areaGeometry = new PathGeometry();
            areaGeometry.Figures.Add(areaFigure);
            var areaPath = new Path
            {
                Fill = areaBrush,
                Data = areaGeometry
            };
            canvas.Children.Add(areaPath);

            var lineGeometry = new PathGeometry();
            lineGeometry.Figures.Add(lineFigure);
            var linePath = new Path
            {
                Stroke = strokeBrush,
                StrokeThickness = strokeThickness,
                Data = lineGeometry
            };
            canvas.Children.Add(linePath);
        }
    }
}
