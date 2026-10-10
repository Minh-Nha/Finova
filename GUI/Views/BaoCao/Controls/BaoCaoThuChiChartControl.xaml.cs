using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DTO;
using GUI.Views.BaoCao.Helpers;

namespace GUI.Views.BaoCao.Controls
{
    public partial class BaoCaoThuChiChartControl : UserControl
    {
        private List<BaoCaoMocThoiGianDTO>? _series;

        public BaoCaoThuChiChartControl()
        {
            InitializeComponent();
        }

        public void BindData(List<BaoCaoMocThoiGianDTO>? series, DateTime tuNgay, DateTime denNgay)
        {
            _series = series ?? new List<BaoCaoMocThoiGianDTO>();

            txtPeriodSubtitle.Text = $"{tuNgay:dd/MM/yyyy} - {denNgay:dd/MM/yyyy}";

            if (_series.Count == 0 || _series.All(s => s.TongThu == 0 && s.TongChi == 0))
            {
                txtChartEmpty.Visibility = Visibility.Visible;
            }
            else
            {
                txtChartEmpty.Visibility = Visibility.Collapsed;
            }

            // Cập nhật nhãn trục X
            gridXLabels.Children.Clear();
            if (_series.Count > 0)
            {
                gridXLabels.Columns = _series.Count;
                int step = _series.Count > 15 ? (int)Math.Ceiling(_series.Count / 10.0) : 1;

                var textBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#999999"));
                textBrush.Freeze();

                for (int i = 0; i < _series.Count; i++)
                {
                    string label = (i % step == 0 || i == _series.Count - 1) ? _series[i].NhanThoiGian : "";
                    var tb = new TextBlock
                    {
                        Text = label,
                        Foreground = textBrush,
                        FontSize = 10,
                        HorizontalAlignment = HorizontalAlignment.Center
                    };
                    gridXLabels.Children.Add(tb);
                }
            }

            DrawChart();
        }

        private void CanvasChartLines_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            DrawChart();
        }

        private void DrawChart()
        {
            canvasChartLines.Children.Clear();
            if (_series == null || _series.Count == 0) return;

            double width = canvasChartLines.ActualWidth;
            double height = canvasChartLines.ActualHeight;
            if (width <= 10 || height <= 10) return;

            decimal maxVal = Math.Max(
                _series.Max(s => s.TongThu),
                _series.Max(s => s.TongChi)
            );
            if (maxVal <= 0) maxVal = 10_000_000m;

            // Cập nhật nhãn Y
            txtYLabel4.Text = BaoCaoChartHelper.FormatShortMoney(maxVal);
            txtYLabel3.Text = BaoCaoChartHelper.FormatShortMoney(maxVal * 0.75m);
            txtYLabel2.Text = BaoCaoChartHelper.FormatShortMoney(maxVal * 0.50m);
            txtYLabel1.Text = BaoCaoChartHelper.FormatShortMoney(maxVal * 0.25m);
            txtYLabel0.Text = "0 đ";

            // Vẽ 5 đường lưới ngang
            BaoCaoChartHelper.DrawHorizontalGridLines(canvasChartLines, width, height, 5, "#F3EFE9");

            int n = _series.Count;
            double stepX = n > 1 ? width / (n - 1) : width;

            var incomePoints = new List<Point>();
            var expensePoints = new List<Point>();

            for (int i = 0; i < n; i++)
            {
                double x = n > 1 ? i * stepX : width / 2.0;
                double thuRatio = (double)(_series[i].TongThu / maxVal);
                double chiRatio = (double)(_series[i].TongChi / maxVal);

                double yThu = height - (thuRatio * (height - 20)) - 10;
                double yChi = height - (chiRatio * (height - 20)) - 10;

                incomePoints.Add(new Point(x, Math.Max(5, Math.Min(height - 5, yThu))));
                expensePoints.Add(new Point(x, Math.Max(5, Math.Min(height - 5, yChi))));
            }

            // Vẽ Chi tiêu (Area + Line)
            BaoCaoChartHelper.DrawCurveSeries(canvasChartLines, expensePoints, width, height, "#18FF4785", "#FF4785", 2.2);

            // Vẽ Thu nhập (Area + Line)
            BaoCaoChartHelper.DrawCurveSeries(canvasChartLines, incomePoints, width, height, "#18F59E0B", "#F59E0B", 2.5);
        }
    }
}
