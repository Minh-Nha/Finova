using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using DTO;
using GUI.Views.BaoCao.Helpers;

namespace GUI.Views.BaoCao.Controls
{
    public partial class BaoCaoTrendControl : UserControl
    {
        private List<BaoCaoMocThoiGianDTO>? _timelineData;
        private List<BaoCaoTuanDTO>? _weeklyData;

        public BaoCaoTrendControl()
        {
            InitializeComponent();
        }

        public void BindData(List<BaoCaoMocThoiGianDTO>? timelineData, List<BaoCaoTuanDTO>? weeklyData)
        {
            _timelineData = timelineData ?? new List<BaoCaoMocThoiGianDTO>();
            _weeklyData = weeklyData ?? new List<BaoCaoTuanDTO>();

            UpdateSavingsTrend();
            UpdateWeeklyBars();
        }

        private void CanvasSavingsTrend_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            DrawSavingsTrendChart();
        }

        private void CanvasWeeklyBars_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            DrawWeeklyBars();
        }

        #region Savings Trend
        private void UpdateSavingsTrend()
        {
            if (_timelineData == null || _timelineData.Count == 0 || _timelineData.All(s => s.TietKiem == 0))
            {
                txtSavingsEmpty.Visibility = Visibility.Visible;
            }
            else
            {
                txtSavingsEmpty.Visibility = Visibility.Collapsed;
            }

            gridSavingsXLabels.Children.Clear();
            if (_timelineData != null && _timelineData.Count > 0)
            {
                gridSavingsXLabels.Columns = _timelineData.Count;
                int step = _timelineData.Count > 12 ? (int)Math.Ceiling(_timelineData.Count / 8.0) : 1;

                var textBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#999999"));
                textBrush.Freeze();

                for (int i = 0; i < _timelineData.Count; i++)
                {
                    string label = (i % step == 0 || i == _timelineData.Count - 1) ? _timelineData[i].NhanThoiGian : "";
                    var tb = new TextBlock
                    {
                        Text = label,
                        Foreground = textBrush,
                        FontSize = 9.5,
                        HorizontalAlignment = HorizontalAlignment.Center
                    };
                    gridSavingsXLabels.Children.Add(tb);
                }
            }

            DrawSavingsTrendChart();
        }

        private void DrawSavingsTrendChart()
        {
            canvasSavingsTrend.Children.Clear();
            if (_timelineData == null || _timelineData.Count == 0) return;

            double width = canvasSavingsTrend.ActualWidth;
            double height = canvasSavingsTrend.ActualHeight;
            if (width <= 10 || height <= 10) return;

            decimal maxVal = _timelineData.Max(s => Math.Abs(s.TietKiem));
            if (maxVal <= 0) maxVal = 5_000_000m;

            txtSavingsY4.Text = BaoCaoChartHelper.FormatShortMoney(maxVal);
            txtSavingsY3.Text = BaoCaoChartHelper.FormatShortMoney(maxVal * 0.33m);
            txtSavingsY2.Text = BaoCaoChartHelper.FormatShortMoney(-maxVal * 0.33m);
            txtSavingsY1.Text = BaoCaoChartHelper.FormatShortMoney(-maxVal);

            // Horizontal grid lines
            BaoCaoChartHelper.DrawHorizontalGridLines(canvasSavingsTrend, width, height, 4, "#F3EFE9");

            int n = _timelineData.Count;
            double stepX = n > 1 ? width / (n - 1) : width;
            var points = new List<Point>();

            for (int i = 0; i < n; i++)
            {
                double x = n > 1 ? i * stepX : width / 2.0;
                double ratio = (double)(_timelineData[i].TietKiem / maxVal);
                double y = (height / 2.0) - (ratio * (height / 2.0 - 8));
                points.Add(new Point(x, Math.Max(5, Math.Min(height - 5, y))));
            }

            BaoCaoChartHelper.DrawCurveSeries(canvasSavingsTrend, points, width, height, "#152ECC71", "#2ECC71", 2.2);

            // Các chấm điểm tròn
            var dotBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2ECC71"));
            dotBrush.Freeze();

            foreach (var p in points)
            {
                var dot = new Ellipse
                {
                    Width = 6,
                    Height = 6,
                    Fill = dotBrush,
                    Stroke = Brushes.White,
                    StrokeThickness = 1
                };
                Canvas.SetLeft(dot, p.X - 3);
                Canvas.SetTop(dot, p.Y - 3);
                canvasSavingsTrend.Children.Add(dot);
            }
        }
        #endregion

        #region Weekly Bars
        private void UpdateWeeklyBars()
        {
            var weeks = _weeklyData ?? new List<BaoCaoTuanDTO>();
            decimal totalWeekChi = weeks.Sum(w => w.TongChi);
            txtWeeklyTotal.Text = $"Tổng chi: {BaoCaoChartHelper.FormatShortMoney(totalWeekChi)}";

            if (weeks.Count > 0 && weeks[0].TuNgay != DateTime.MinValue)
            {
                txtWeeklySubtitle.Text = $"Phân bổ chi tiêu theo tuần trong tháng {weeks[0].TuNgay.Month}/{weeks[0].TuNgay.Year}";
            }
            else
            {
                txtWeeklySubtitle.Text = "Phân bổ chi tiêu trong tháng";
            }

            var highestWeek = weeks.FirstOrDefault(w => w.IsHighest && w.TongChi > 0);
            if (highestWeek != null)
            {
                txtWeeklyWarning.Text = $"Cao nhất: {highestWeek.NhanTuan} ({BaoCaoChartHelper.FormatShortMoney(highestWeek.TongChi)})";
            }
            else
            {
                txtWeeklyWarning.Text = "";
            }

            if (weeks.Count == 0 || totalWeekChi <= 0)
            {
                txtWeeklyEmpty.Visibility = Visibility.Visible;
            }
            else
            {
                txtWeeklyEmpty.Visibility = Visibility.Collapsed;
            }

            DrawWeeklyBars();
        }

        private void DrawWeeklyBars()
        {
            canvasWeeklyBars.Children.Clear();
            var weeks = _weeklyData;
            if (weeks == null || weeks.Count == 0) return;

            double width = canvasWeeklyBars.ActualWidth;
            double height = canvasWeeklyBars.ActualHeight;
            if (width <= 20 || height <= 20) return;

            decimal maxVal = weeks.Max(w => w.TongChi);
            if (maxVal <= 0) maxVal = 1_000_000m;

            int count = weeks.Count;
            double barWidth = Math.Min(34, (width - (count + 1) * 8) / count);
            if (barWidth < 12) barWidth = 12;

            double totalBarSpace = barWidth * count;
            double gap = Math.Max(6, (width - totalBarSpace) / (count + 1));
            double maxBarHeight = height - 26;

            for (int i = 0; i < count; i++)
            {
                var w = weeks[i];
                double left = gap + i * (barWidth + gap);
                double ratio = (double)(w.TongChi / maxVal);
                double barH = Math.Max(4, ratio * maxBarHeight);
                double top = maxBarHeight - barH;

                string dateRangeStr = (w.TuNgay != DateTime.MinValue && w.DenNgay != DateTime.MinValue)
                    ? $" ({w.TuNgay:dd/MM} - {w.DenNgay:dd/MM})"
                    : "";

                var rect = new Border
                {
                    Width = barWidth,
                    Height = barH,
                    CornerRadius = new CornerRadius(5, 5, 0, 0),
                    ToolTip = $"{w.NhanTuan}{dateRangeStr}: {w.TongChi:N0} đ ({w.PhanTram:0.#}%)"
                };

                if (w.IsHighest && w.TongChi > 0)
                {
                    rect.Background = new LinearGradientBrush(
                        (Color)ColorConverter.ConvertFromString("#E8472A"),
                        (Color)ColorConverter.ConvertFromString("#FF7A4D"),
                        new Point(0, 0), new Point(0, 1));
                }
                else
                {
                    rect.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(w.TongChi > 0 ? "#FFD5CE" : "#F3F0EA"));
                }

                Canvas.SetLeft(rect, left);
                Canvas.SetTop(rect, top);
                canvasWeeklyBars.Children.Add(rect);

                // Label bên dưới
                var label = new TextBlock
                {
                    Text = w.NhanTuan,
                    FontSize = 10,
                    FontWeight = (w.IsHighest && w.TongChi > 0) ? FontWeights.Bold : FontWeights.Normal,
                    Foreground = (w.IsHighest && w.TongChi > 0)
                        ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E8472A"))
                        : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#999999")),
                    Width = barWidth + 10,
                    TextAlignment = TextAlignment.Center
                };
                Canvas.SetLeft(label, left - 5);
                Canvas.SetTop(label, maxBarHeight + 4);
                canvasWeeklyBars.Children.Add(label);
            }
        }
        #endregion
    }
}
