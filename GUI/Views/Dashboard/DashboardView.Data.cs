using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DTO;

namespace GUI.Views
{
    public partial class DashboardView
    {
        public async void LoadDashboardData()
        {
            try
            {
                loadingOverlay.Visibility = Visibility.Visible;

                int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                int currentMonth = DateTime.Now.Month;
                int currentYear = DateTime.Now.Year;

                // Lấy toàn bộ dữ liệu qua BUS trên background thread để không chặn UI thread
                _currentData = await System.Threading.Tasks.Task.Run(() => 
                    _dashboardBUS.GetDashboardData(userId, currentMonth, currentYear, _currentPeriodMonths));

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

        #region Banner & Welcome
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

        #region 4 Stat Cards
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
        #endregion

        #region Giao Dịch Gần Đây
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

        #region AI Advisor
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
    }
}
