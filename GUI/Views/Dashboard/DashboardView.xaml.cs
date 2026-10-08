using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using BUS;
using DTO;

namespace GUI.Views
{
    public partial class DashboardView : UserControl
    {
        private readonly DashboardBUS _dashboardBUS = new DashboardBUS();
        private DashboardDataDTO _currentData = new DashboardDataDTO();
        private int _currentPeriodMonths = 6;

        public DashboardView()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            LoadDashboardData();
        }

        public void LoadDashboardData()
        {
            try
            {
                loadingOverlay.Visibility = Visibility.Visible;

                int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                int currentMonth = DateTime.Now.Month;
                int currentYear = DateTime.Now.Year;

                // Lấy toàn bộ dữ liệu qua BUS
                _currentData = _dashboardBUS.GetDashboardData(userId, currentMonth, currentYear, _currentPeriodMonths);

                // 1. Cập nhật Banner
                UpdateWelcomeBanner();

                // 2. Cập nhật 4 Stat Cards
                UpdateStatCards(currentMonth);

                // 3. Cập nhật Biểu đồ Thu chi
                UpdateMonthlyChart(_currentData.MonthlySeries);

                // 4. Cập nhật Chi tiêu theo danh mục (Donut Chart & Legend)
                UpdateCategoryExpenses();

                // 5. Cập nhật Giao dịch gần đây
                UpdateRecentTransactions();

                // 6. Cập nhật Ngân sách
                UpdateBudgets();

                // 7. Cập nhật Mục tiêu tiết kiệm
                UpdateGoals();

                // 8. Cập nhật Chi tiêu tuần này
                UpdateWeeklyExpenses();

                // 9. Cập nhật AI Advisor
                UpdateAIAdvisor();

                // 10. Cập nhật Hóa đơn sắp đến hạn
                UpdateRecurringBills();
            }
            catch (Exception ex)
            {
                Controls.CustomMessageBox.ShowError(
                    "Đã xảy ra lỗi khi tải dữ liệu tổng quan: " + ex.Message,
                    "Lỗi dữ liệu",
                    Window.GetWindow(this));
            }
            finally
            {
                loadingOverlay.Visibility = Visibility.Collapsed;
            }
        }

        #region 1. Banner & Welcome
        private void UpdateWelcomeBanner()
        {
            string? userName = UserSession.CurrentUser?.HoTen;
            if (string.IsNullOrWhiteSpace(userName))
                userName = "Người dùng";

            txtWelcomeUser.Text = $"Chào mừng trở lại, {userName} ";
            txtHealthStatus.Text = _currentData.HealthStatusText;

            // Featured Goal
            if (_currentData.FeaturedGoal != null && _currentData.FeaturedGoal.SoTienMucTieu > 0)
            {
                var g = _currentData.FeaturedGoal;
                txtBannerGoalTitle.Text = g.TenMucTieu;
                txtBannerGoalCurrent.Text = g.TienHienTaiShort;
                txtBannerGoalTarget.Text = " / " + g.TienMucTieuShort + " đ";

                double pct = Math.Min(100.0, Math.Max(0.0, g.PhanTramHoanThanh));
                colBannerGoalProgress.Width = new GridLength(pct, GridUnitType.Star);
                colBannerGoalRemaining.Width = new GridLength(Math.Max(0.1, 100.0 - pct), GridUnitType.Star);

                txtBannerGoalSubtext.Text = $"Còn {g.TienConThieuShort} đ nữa để đạt mục tiêu · {g.SoNgayConLai} ngày còn lại";
            }
            else
            {
                txtBannerGoalTitle.Text = "Mục tiêu tiết kiệm";
                txtBannerGoalCurrent.Text = "0 đ";
                txtBannerGoalTarget.Text = " / 0 đ";
                colBannerGoalProgress.Width = new GridLength(0, GridUnitType.Star);
                colBannerGoalRemaining.Width = new GridLength(100, GridUnitType.Star);
                txtBannerGoalSubtext.Text = "Chưa thiết lập mục tiêu · Nhấn để tạo mới";
            }
        }
        #endregion

        #region 2. 4 Stat Cards
        private void UpdateStatCards(int currentMonth)
        {
            txtTitleThuNhap.Text = $"Thu nhập T{currentMonth}";
            txtTitleChiTieu.Text = $"Chi tiêu T{currentMonth}";
            txtTitleTietKiem.Text = $"Tiết kiệm T{currentMonth}";

            var s = _currentData.Summary;

            // Số dư
            txtTongSoDu.Text = s.TongSoDuFormatted;
            txtBadgeSoDu.Text = s.ThayDoiSoDuText;
            SetBadgeStyle(bdBadgeSoDu, txtBadgeSoDu, s.SoDuTang);

            // Thu nhập
            txtTongThu.Text = s.TongThuFormatted;
            txtBadgeThu.Text = s.ThayDoiThuText;
            SetBadgeStyle(bdBadgeThu, txtBadgeThu, s.ThuTang);

            // Chi tiêu (giảm là tốt -> xanh lá, tăng là xấu -> đỏ)
            txtTongChi.Text = s.TongChiFormatted;
            txtBadgeChi.Text = s.ThayDoiChiText;
            SetBadgeStyle(bdBadgeChi, txtBadgeChi, s.ChiGiam);

            // Tiết kiệm
            txtTietKiem.Text = s.TietKiemFormatted;
            txtBadgeTietKiem.Text = s.ThayDoiTietKiemText;
            SetBadgeStyle(bdBadgeTietKiem, txtBadgeTietKiem, s.TietKiemTang);
        }

        private void SetBadgeStyle(Border border, TextBlock textBlock, bool isPositive)
        {
            if (textBlock.Text == "—")
            {
                border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F0EFF4"));
                textBlock.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8A92A6"));
                return;
            }

            if (isPositive)
            {
                border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E8F9F3"));
                textBlock.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00C48C"));
            }
            else
            {
                border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FEE2E2"));
                textBlock.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF4B6E"));
            }
        }
        #endregion

        #region 3. Chart Thu Nhập & Chi Tiêu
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

        #region 4. Donut Chart & Category Expenses
        private void UpdateCategoryExpenses()
        {
            panelCategoryLegend.Children.Clear();

            // Xóa các segment động cũ khỏi canvasDonut (giữ lại 2 phần tử đầu là background ring và center hole)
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

        #region 5. Giao Dịch Gần Đây
        private void UpdateRecentTransactions()
        {
            panelRecentTransactions.Children.Clear();
            var txs = _currentData.RecentTransactions;

            if (txs.Count == 0)
            {
                txtRecentEmpty.Visibility = Visibility.Visible;
                txtRecentTotalThu.Text = "+0 đ";
                txtRecentTotalChi.Text = "-0 đ";
                return;
            }

            txtRecentEmpty.Visibility = Visibility.Collapsed;
            txtRecentTotalThu.Text = "+" + DashboardMonthlySeriesDTO.FormatShortMoney(_currentData.RecentTotalThu);
            txtRecentTotalChi.Text = "-" + DashboardMonthlySeriesDTO.FormatShortMoney(_currentData.RecentTotalChi);

            for (int i = 0; i < txs.Count; i++)
            {
                var tx = txs[i];
                var border = new Border
                {
                    BorderThickness = new Thickness(0, 0, 0, i < txs.Count - 1 ? 1 : 0),
                    BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F0EFF4")),
                    Padding = new Thickness(0, 0, 0, 10),
                    Margin = new Thickness(0, 0, 0, 10)
                };

                var grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                // Icon
                var iconBorder = new Border
                {
                    Width = 36,
                    Height = 36,
                    CornerRadius = new CornerRadius(10),
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(tx.BackgroundIcon)),
                    Margin = new Thickness(0, 0, 12, 0)
                };
                var iconTb = new TextBlock
                {
                    Text = tx.BieuTuong,
                    FontSize = 17,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                iconBorder.Child = iconTb;
                Grid.SetColumn(iconBorder, 0);

                // Note & Date
                var textStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                var noteTb = new TextBlock
                {
                    Text = tx.NoiDung,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1C1B1B")),
                    FontSize = 14,
                    FontWeight = FontWeights.SemiBold,
                    TextTrimming = TextTrimming.CharacterEllipsis
                };
                var dateTb = new TextBlock
                {
                    Text = tx.NgayTaiKhoanText,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B0A8A8")),
                    FontSize = 12.5
                };
                textStack.Children.Add(noteTb);
                textStack.Children.Add(dateTb);
                Grid.SetColumn(textStack, 1);

                // Amount
                var amountTb = new TextBlock
                {
                    Text = tx.SoTienFormatted,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(tx.TextColor)),
                    FontSize = 14.5,
                    FontWeight = FontWeights.SemiBold,
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetColumn(amountTb, 2);

                grid.Children.Add(iconBorder);
                grid.Children.Add(textStack);
                grid.Children.Add(amountTb);

                border.Child = grid;
                panelRecentTransactions.Children.Add(border);
            }
        }
        #endregion

        #region 6. Ngân Sách Tháng Này
        private void UpdateBudgets()
        {
            panelBudgets.Children.Clear();
            var budgets = _currentData.Budgets;

            if (budgets.Count == 0)
            {
                txtBudgetsEmpty.Visibility = Visibility.Visible;
                return;
            }

            txtBudgetsEmpty.Visibility = Visibility.Collapsed;

            foreach (var b in budgets.Take(4))
            {
                var container = new StackPanel { Margin = new Thickness(0, 0, 0, 14) };

                // Header
                var gridHeader = new Grid { Margin = new Thickness(0, 0, 0, 5) };
                gridHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                gridHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                gridHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var leftStack = new StackPanel { Orientation = Orientation.Horizontal };
                leftStack.Children.Add(new TextBlock { Text = b.BieuTuong, FontSize = 15.5, Margin = new Thickness(0, 0, 6, 0) });
                leftStack.Children.Add(new TextBlock
                {
                    Text = b.TenDanhMuc,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1C1B1B")),
                    FontSize = 14,
                    FontWeight = FontWeights.SemiBold,
                    VerticalAlignment = VerticalAlignment.Center
                });
                Grid.SetColumn(leftStack, 0);

                var pctTb = new TextBlock
                {
                    Text = $"{b.PhanTram:0.#}%",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(b.MauSac)),
                    FontSize = 14.5,
                    FontWeight = FontWeights.Bold
                };
                Grid.SetColumn(pctTb, 2);

                gridHeader.Children.Add(leftStack);
                gridHeader.Children.Add(pctTb);

                // Progress Bar
                double pct = Math.Min(100.0, Math.Max(0.0, b.PhanTram));
                var pbBorder = new Border
                {
                    CornerRadius = new CornerRadius(4),
                    Height = 7,
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F0EFF4"))
                };
                var pbGrid = new Grid();
                pbGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(pct, GridUnitType.Star) });
                pbGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Math.Max(0.1, 100.0 - pct), GridUnitType.Star) });

                var fillBorder = new Border
                {
                    CornerRadius = new CornerRadius(4),
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(b.MauSac))
                };
                Grid.SetColumn(fillBorder, 0);
                pbGrid.Children.Add(fillBorder);
                pbBorder.Child = pbGrid;

                // Footer
                var footerGrid = new Grid { Margin = new Thickness(0, 4, 0, 0) };
                footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var spentTb = new TextBlock
                {
                    Text = $"{b.DaChiShort} đã dùng",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B0A8A8")),
                    FontSize = 12
                };
                Grid.SetColumn(spentTb, 0);

                var limitTb = new TextBlock
                {
                    Text = $"Hạn mức {b.HanMucShort}",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B0A8A8")),
                    FontSize = 12
                };
                Grid.SetColumn(limitTb, 1);

                footerGrid.Children.Add(spentTb);
                footerGrid.Children.Add(limitTb);

                container.Children.Add(gridHeader);
                container.Children.Add(pbBorder);
                container.Children.Add(footerGrid);

                panelBudgets.Children.Add(container);
            }
        }
        #endregion

        #region 7. Mục Tiêu Tiết Kiệm
        private void UpdateGoals()
        {
            panelGoals.Children.Clear();
            var goals = _currentData.Goals;

            if (goals.Count == 0)
            {
                txtGoalsEmpty.Visibility = Visibility.Visible;
                return;
            }

            txtGoalsEmpty.Visibility = Visibility.Collapsed;

            foreach (var g in goals.Take(3))
            {
                var card = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F5F4F9")),
                    CornerRadius = new CornerRadius(12),
                    Padding = new Thickness(12, 10, 12, 10),
                    Margin = new Thickness(0, 0, 0, 10)
                };

                var stack = new StackPanel();

                // Header
                var gridHeader = new Grid { Margin = new Thickness(0, 0, 0, 6) };
                gridHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                gridHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                gridHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var leftStack = new StackPanel { Orientation = Orientation.Horizontal };
                leftStack.Children.Add(new TextBlock { Text = g.BieuTuong, FontSize = 15.5, Margin = new Thickness(0, 0, 6, 0) });
                leftStack.Children.Add(new TextBlock
                {
                    Text = g.TenMucTieu,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1C1B1B")),
                    FontSize = 14,
                    FontWeight = FontWeights.SemiBold,
                    VerticalAlignment = VerticalAlignment.Center
                });
                Grid.SetColumn(leftStack, 0);

                var pctTb = new TextBlock
                {
                    Text = $"{g.PhanTramHoanThanh:0.#}%",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(g.MauSac)),
                    FontSize = 14.5,
                    FontWeight = FontWeights.Bold
                };
                Grid.SetColumn(pctTb, 2);

                gridHeader.Children.Add(leftStack);
                gridHeader.Children.Add(pctTb);

                // Progress
                double pct = Math.Min(100.0, Math.Max(0.0, g.PhanTramHoanThanh));
                var pbBorder = new Border
                {
                    CornerRadius = new CornerRadius(4),
                    Height = 6,
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E0EFF9"))
                };
                var pbGrid = new Grid();
                pbGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(pct, GridUnitType.Star) });
                pbGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Math.Max(0.1, 100.0 - pct), GridUnitType.Star) });

                var fillBorder = new Border
                {
                    CornerRadius = new CornerRadius(4),
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(g.MauSac))
                };
                Grid.SetColumn(fillBorder, 0);
                pbGrid.Children.Add(fillBorder);
                pbBorder.Child = pbGrid;

                // Footer
                var footerGrid = new Grid { Margin = new Thickness(0, 5, 0, 0) };
                footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                footerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var currentTb = new TextBlock
                {
                    Text = $"{g.TienHienTaiShort} đã tích lũy",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6B6464")),
                    FontSize = 12
                };
                Grid.SetColumn(currentTb, 0);

                var targetTb = new TextBlock
                {
                    Text = $"Mục tiêu {g.TienMucTieuShort}",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B0A8A8")),
                    FontSize = 12
                };
                Grid.SetColumn(targetTb, 1);

                footerGrid.Children.Add(currentTb);
                footerGrid.Children.Add(targetTb);

                stack.Children.Add(gridHeader);
                stack.Children.Add(pbBorder);
                stack.Children.Add(footerGrid);

                card.Child = stack;
                panelGoals.Children.Add(card);
            }
        }
        #endregion

        #region 8. Chi Tiêu Tuần Này (Bar Chart)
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

        #region 9. AI Advisor
        private void UpdateAIAdvisor()
        {
            panelAIInsights.Children.Clear();
            var insights = _currentData.AIInsights;

            foreach (var item in insights)
            {
                var border = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(item.MauNenHex)),
                    CornerRadius = new CornerRadius(10),
                    Padding = new Thickness(12, 10, 12, 10),
                    Margin = new Thickness(0, 0, 0, 8)
                };

                var stack = new StackPanel { Orientation = Orientation.Horizontal };
                stack.Children.Add(new TextBlock
                {
                    Text = item.Icon,
                    FontSize = 15.5,
                    Margin = new Thickness(0, 0, 8, 0),
                    VerticalAlignment = VerticalAlignment.Top
                });

                stack.Children.Add(new TextBlock
                {
                    Text = item.NoiDung,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(item.MauChuHex)),
                    FontSize = 13.5,
                    TextWrapping = TextWrapping.Wrap,
                    VerticalAlignment = VerticalAlignment.Center
                });

                border.Child = stack;
                panelAIInsights.Children.Add(border);
            }
        }
        #endregion

        #region 10. Hóa Đơn Sắp Đến Hạn
        private void UpdateRecurringBills()
        {
            gridRecurringBills.Children.Clear();
            gridRecurringBills.ColumnDefinitions.Clear();

            var bills = _currentData.RecurringBills;
            if (bills.Count == 0)
            {
                txtRecurringEmpty.Visibility = Visibility.Visible;
                return;
            }

            txtRecurringEmpty.Visibility = Visibility.Collapsed;

            // Setup columns
            for (int i = 0; i < bills.Count; i++)
            {
                gridRecurringBills.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                if (i < bills.Count - 1)
                {
                    gridRecurringBills.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
                }
            }

            int col = 0;
            for (int i = 0; i < bills.Count; i++)
            {
                var b = bills[i];
                var card = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F5F4F9")),
                    CornerRadius = new CornerRadius(14),
                    Padding = new Thickness(14, 12, 14, 12)
                };

                var stack = new StackPanel();

                // Top row with icon & badge
                var topGrid = new Grid { Margin = new Thickness(0, 0, 0, 10) };
                topGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                topGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var iconBd = new Border
                {
                    Width = 34,
                    Height = 34,
                    CornerRadius = new CornerRadius(9),
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF0ED")),
                    HorizontalAlignment = HorizontalAlignment.Left
                };
                iconBd.Child = new TextBlock
                {
                    Text = b.BieuTuong,
                    FontSize = 17.5,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetColumn(iconBd, 0);

                var badgeBd = new Border
                {
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(b.NenBadge)),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(6, 3, 6, 3)
                };
                badgeBd.Child = new TextBlock
                {
                    Text = b.DaysBadge,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(b.MauSac)),
                    FontSize = 12,
                    FontWeight = FontWeights.SemiBold
                };
                Grid.SetColumn(badgeBd, 1);

                topGrid.Children.Add(iconBd);
                topGrid.Children.Add(badgeBd);

                // Title
                var titleTb = new TextBlock
                {
                    Text = b.TenGiaoDich,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6B6464")),
                    FontSize = 13.5,
                    Margin = new Thickness(0, 0, 0, 2),
                    TextTrimming = TextTrimming.CharacterEllipsis
                };

                // Amount
                var amountTb = new TextBlock
                {
                    Text = b.SoTienShort,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(b.MauSac)),
                    FontSize = 19.5,
                    FontWeight = FontWeights.Bold
                };

                // Due date
                var dueTb = new TextBlock
                {
                    Text = b.HanFormatted,
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#B0A8A8")),
                    FontSize = 12.5,
                    Margin = new Thickness(0, 2, 0, 0)
                };

                stack.Children.Add(topGrid);
                stack.Children.Add(titleTb);
                stack.Children.Add(amountTb);
                stack.Children.Add(dueTb);

                card.Child = stack;
                Grid.SetColumn(card, col);
                gridRecurringBills.Children.Add(card);

                col += 2; // skip gap column
            }
        }
        #endregion

        #region 11. Navigation & Quick Actions
        private MainWindow? GetMainWindow()
        {
            return Window.GetWindow(this) as MainWindow;
        }

        private void btnQuickChuyenTien_Click(object sender, RoutedEventArgs e)
        {
            GetMainWindow()?.NavigateTo("ChuyenTien");
        }

        private void btnQuickTaiKhoan_Click(object sender, RoutedEventArgs e)
        {
            GetMainWindow()?.NavigateTo("TaiKhoan");
        }

        private void btnQuickMucTieu_Click(object sender, RoutedEventArgs e)
        {
            GetMainWindow()?.NavigateTo("MucTieu");
        }

        private void btnQuickDinhKy_Click(object sender, RoutedEventArgs e)
        {
            GetMainWindow()?.NavigateTo("DinhKy");
        }

        private void BannerGoal_Click(object sender, MouseButtonEventArgs e)
        {
            GetMainWindow()?.NavigateTo("MucTieu");
        }

        private void btnCategoryDetail_Click(object sender, MouseButtonEventArgs e)
        {
            GetMainWindow()?.NavigateTo("DanhMuc");
        }

        private void btnTransactionsAll_Click(object sender, MouseButtonEventArgs e)
        {
            GetMainWindow()?.NavigateTo("GiaoDich");
        }

        private void btnBudgetDetail_Click(object sender, MouseButtonEventArgs e)
        {
            GetMainWindow()?.NavigateTo("NganSach");
        }

        private void btnGoalsAll_Click(object sender, MouseButtonEventArgs e)
        {
            GetMainWindow()?.NavigateTo("MucTieu");
        }

        private void btnAIChat_Click(object sender, RoutedEventArgs e)
        {
            GetMainWindow()?.NavigateTo("AIChat");
        }

        private void btnRecurringAll_Click(object sender, MouseButtonEventArgs e)
        {
            GetMainWindow()?.NavigateTo("DinhKy");
        }
        #endregion
    }
}
