using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using DTO;

namespace GUI.Views
{
    public partial class DashboardView
    {
        #region Biểu đồ Thu nhập & Chi tiêu (3T, 6T, 1N)
        private void btnPeriod_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                var defaultStyle = (Style)FindResource("PeriodBtnStyle");
                var activeStyle = (Style)FindResource("PeriodBtnActiveStyle");

                btnPeriod3T.Style = defaultStyle;
                btnPeriod6T.Style = defaultStyle;
                btnPeriod1N.Style = defaultStyle;

                btn.Style = activeStyle;

                string period = btn.Content?.ToString() ?? "6T";
                _currentPeriodMonths = period switch
                {
                    "3T" => 3,
                    "6T" => 6,
                    "1N" => 12,
                    _ => 6
                };

                int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                var series = _dashboardBUS.GetMonthlySeries(userId, _currentPeriodMonths);
                _currentData.MonthlySeries = series;
                UpdateMonthlyChart(series);
            }
        }

        private void UpdateMonthlyChart(List<DashboardMonthlySeriesDTO> series)
        {
            if (series == null || series.Count == 0)
            {
                txtChartEmpty.Visibility = Visibility.Visible;
                gridXLabels.Children.Clear();
                canvasChartLines.Children.Clear();
                return;
            }

            decimal maxVal = series.Count > 0 ? Math.Max(series.Max(m => m.TongThu), series.Max(m => m.TongChi)) : 0;
            if (maxVal <= 0)
            {
                maxVal = 10_000_000;
                txtChartEmpty.Visibility = Visibility.Visible;
            }
            else
            {
                txtChartEmpty.Visibility = Visibility.Collapsed;
            }

            // Tính các mốc Y
            txtYLabel4.Text = DashboardMonthlySeriesDTO.FormatShortMoney(maxVal);
            txtYLabel3.Text = DashboardMonthlySeriesDTO.FormatShortMoney(maxVal * 0.75M);
            txtYLabel2.Text = DashboardMonthlySeriesDTO.FormatShortMoney(maxVal * 0.50M);
            txtYLabel1.Text = DashboardMonthlySeriesDTO.FormatShortMoney(maxVal * 0.25M);

            // Cập nhật nhãn trục X
            gridXLabels.Columns = series.Count;
            gridXLabels.Children.Clear();
            foreach (var item in series)
            {
                var tb = new TextBlock
                {
                    Text = item.NhanThang,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B0A8A8")),
                    FontSize = 11.5,
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                gridXLabels.Children.Add(tb);
            }

            DrawChartCurves(series, maxVal);
        }

        private void canvasChartLines_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (_currentData.MonthlySeries != null && _currentData.MonthlySeries.Count > 0)
            {
                decimal maxVal = Math.Max(_currentData.MonthlySeries.Max(m => m.TongThu), _currentData.MonthlySeries.Max(m => m.TongChi));
                if (maxVal <= 0) maxVal = 10_000_000;
                DrawChartCurves(_currentData.MonthlySeries, maxVal);
            }
        }

        private void DrawChartCurves(List<DashboardMonthlySeriesDTO> series, decimal maxVal)
        {
            canvasChartLines.Children.Clear();
            if (series == null || series.Count == 0) return;

            double width = canvasChartLines.ActualWidth;
            double height = canvasChartLines.ActualHeight;

            if (width <= 10 || height <= 10) return;

            int n = series.Count;
            double stepX = width / Math.Max(1, n - 1);

            var incomePoints = new List<Point>();
            var expensePoints = new List<Point>();

            for (int i = 0; i < n; i++)
            {
                double x = i * stepX;
                double thuRatio = (double)(series[i].TongThu / maxVal);
                double chiRatio = (double)(series[i].TongChi / maxVal);

                double yThu = height - (thuRatio * (height - 20)) - 10;
                double yChi = height - (chiRatio * (height - 20)) - 10;

                incomePoints.Add(new Point(x, Math.Max(5, Math.Min(height - 5, yThu))));
                expensePoints.Add(new Point(x, Math.Max(5, Math.Min(height - 5, yChi))));
            }

            // Vẽ Thu nhập (Income Area & Line)
            DrawCurveSeries(incomePoints, width, height, "#18E8472A", "#E8472A", 2.5);

            // Vẽ Chi tiêu (Expense Area & Line)
            DrawCurveSeries(expensePoints, width, height, "#15FFAEC7", "#FFAEC7", 2.0);
        }

        private void DrawCurveSeries(List<Point> points, double width, double height, string areaColorHex, string strokeColorHex, double strokeThickness)
        {
            if (points == null || points.Count < 2) return;

            // Area path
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
                Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString(areaColorHex)),
                Data = areaGeometry
            };
            canvasChartLines.Children.Add(areaPath);

            var lineGeometry = new PathGeometry();
            lineGeometry.Figures.Add(lineFigure);
            var linePath = new Path
            {
                Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(strokeColorHex)),
                StrokeThickness = strokeThickness,
                Data = lineGeometry
            };
            canvasChartLines.Children.Add(linePath);
        }
        #endregion

        #region Biểu đồ Chi tiêu theo danh mục (Donut Chart & Legend)
        private void UpdateCategoryExpenses()
        {
            panelCategoryLegend.Children.Clear();

            // Xóa các segment động cũ khỏi canvasDonut (giữ lại background ring và center hole)
            while (canvasDonut.Children.Count > 4)
            {
                canvasDonut.Children.RemoveAt(1);
            }

            var cats = _currentData.CategoryExpenses;
            decimal totalChi = cats.Sum(c => c.TongChi);
            txtCategoryTotal.Text = DashboardMonthlySeriesDTO.FormatShortMoney(totalChi);

            if (cats.Count == 0 || totalChi <= 0)
            {
                txtCategoryEmpty.Visibility = Visibility.Visible;
                return;
            }

            txtCategoryEmpty.Visibility = Visibility.Collapsed;

            // Vẽ các cung tròn trên canvasDonut (Tâm 75, 75, R = 65, Thickness = 26)
            double currentAngle = -90; // Bắt đầu từ 12h
            double centerX = 75, centerY = 75, radius = 65;

            int insertIndex = 1;
            foreach (var cat in cats)
            {
                double sweepAngle = (cat.PhanTram / 100.0) * 360.0;
                if (sweepAngle <= 0.5) continue;

                if (sweepAngle >= 359.5)
                {
                    // Full ring
                    var fullCircle = new Ellipse
                    {
                        Width = 130,
                        Height = 130,
                        Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(cat.MauSacHex)),
                        StrokeThickness = 26,
                        Fill = Brushes.Transparent
                    };
                    Canvas.SetLeft(fullCircle, 10);
                    Canvas.SetTop(fullCircle, 10);
                    canvasDonut.Children.Insert(insertIndex++, fullCircle);
                    break;
                }

                double startRad = currentAngle * Math.PI / 180.0;
                double endRad = (currentAngle + sweepAngle) * Math.PI / 180.0;

                Point p1 = new Point(centerX + radius * Math.Cos(startRad), centerY + radius * Math.Sin(startRad));
                Point p2 = new Point(centerX + radius * Math.Cos(endRad), centerY + radius * Math.Sin(endRad));

                var arcFigure = new PathFigure { StartPoint = p1, IsClosed = false };
                arcFigure.Segments.Add(new ArcSegment(p2, new Size(radius, radius), 0, sweepAngle > 180, SweepDirection.Clockwise, true));

                var arcGeom = new PathGeometry();
                arcGeom.Figures.Add(arcFigure);

                var arcPath = new Path
                {
                    Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(cat.MauSacHex)),
                    StrokeThickness = 26,
                    Data = arcGeom
                };

                canvasDonut.Children.Insert(insertIndex++, arcPath);
                currentAngle += sweepAngle;
            }

            // Cập nhật Legend (Top 6)
            foreach (var cat in cats.Take(6))
            {
                var grid = new Grid { Margin = new Thickness(0, 3, 0, 3) };
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(34) });

                var dotStack = new StackPanel { Orientation = Orientation.Horizontal };
                var dot = new Ellipse
                {
                    Width = 9,
                    Height = 9,
                    Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString(cat.MauSacHex)),
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 6, 0)
                };
                var nameTb = new TextBlock
                {
                    Text = cat.TenDanhMuc,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1C1B1B")),
                    FontSize = 12.5
                };
                dotStack.Children.Add(dot);
                dotStack.Children.Add(nameTb);
                Grid.SetColumn(dotStack, 0);

                var amountTb = new TextBlock
                {
                    Text = cat.TongChiShort,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6B6464")),
                    FontSize = 12.5
                };
                Grid.SetColumn(amountTb, 2);

                var pctTb = new TextBlock
                {
                    Text = $"{cat.PhanTram:0.#}%",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B0A8A8")),
                    FontSize = 11.5,
                    HorizontalAlignment = HorizontalAlignment.Right
                };
                Grid.SetColumn(pctTb, 3);

                grid.Children.Add(dotStack);
                grid.Children.Add(amountTb);
                grid.Children.Add(pctTb);

                panelCategoryLegend.Children.Add(grid);
            }
        }
        #endregion

        #region Biểu đồ Chi tiêu tuần này (Bar Chart)
        private void UpdateWeeklyExpenses()
        {
            txtWeeklyTotal.Text = $"Tổng: {DashboardMonthlySeriesDTO.FormatShortMoney(_currentData.WeeklyTotalExpense)} đ";
            txtWeeklyWarning.Text = _currentData.HighestSpendingDayText;

            DrawWeeklyBars();
        }

        private void canvasWeeklyBars_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            DrawWeeklyBars();
        }

        private void DrawWeeklyBars()
        {
            canvasWeeklyBars.Children.Clear();
            var days = _currentData.DailyExpenses;
            if (days == null || days.Count == 0) return;

            double width = canvasWeeklyBars.ActualWidth;
            double height = canvasWeeklyBars.ActualHeight;

            if (width <= 20 || height <= 20) return;

            int count = days.Count;
            double barWidth = 30;
            double totalBarSpace = barWidth * count;
            double gap = Math.Max(6, (width - totalBarSpace) / (count + 1));
            double maxBarHeight = height - 28; // chừa chỗ cho label text

            for (int i = 0; i < count; i++)
            {
                var day = days[i];
                double left = gap + i * (barWidth + gap);
                double barH = Math.Max(4, day.BarHeightPercentage * maxBarHeight);
                double top = maxBarHeight - barH;

                var rect = new Rectangle
                {
                    Width = barWidth,
                    Height = barH,
                    RadiusX = 5,
                    RadiusY = 5
                };

                if (day.IsHighest && day.TongChi > 0)
                {
                    var gradient = new LinearGradientBrush(
                        (Color)ColorConverter.ConvertFromString("#E8472A"),
                        (Color)ColorConverter.ConvertFromString("#FF7A4D"),
                        new Point(0, 0), new Point(0, 1));
                    rect.Fill = gradient;
                }
                else
                {
                    rect.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString(day.TongChi > 0 ? "#FFD5CE" : "#F0EFF4"));
                }

                Canvas.SetLeft(rect, left);
                Canvas.SetTop(rect, top);
                canvasWeeklyBars.Children.Add(rect);

                // Label ngày (T2, T3, ...)
                var label = new TextBlock
                {
                    Text = day.ThuTrongTuan,
                    FontSize = 11.5,
                    FontWeight = (day.IsHighest && day.TongChi > 0) ? FontWeights.Bold : FontWeights.Normal,
                    Foreground = (day.IsHighest && day.TongChi > 0)
                        ? (Brush)FindResource("PrimaryAccentBrush")
                        : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B0A8A8")),
                    Width = barWidth,
                    TextAlignment = TextAlignment.Center
                };

                Canvas.SetLeft(label, left);
                Canvas.SetTop(label, maxBarHeight + 4);
                canvasWeeklyBars.Children.Add(label);
            }
        }
        #endregion
    }
}
