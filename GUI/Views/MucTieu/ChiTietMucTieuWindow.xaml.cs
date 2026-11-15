using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using BUS;
using DTO;

namespace GUI.Views
{
    public partial class ChiTietMucTieuWindow : Window
    {
        private readonly MucTieuBUS _mucTieuBUS;
        private MucTieuDTO _goal;

        public bool HasChanges { get; private set; }

        public ChiTietMucTieuWindow(MucTieuDTO goal)
        {
            InitializeComponent();
            _mucTieuBUS = new MucTieuBUS();
            _goal = goal ?? throw new ArgumentNullException(nameof(goal));

            ReloadData();
        }

        public void ReloadData()
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId > 0)
            {
                var refreshed = _mucTieuBUS.GetById(userId, _goal.MaMucTieu);
                if (refreshed != null)
                {
                    _goal = refreshed;
                }
            }

            RenderGoalData();
            LoadHistory();
        }

        private void RenderGoalData()
        {
            txtGoalTitle.Text = _goal.TenMucTieu;
            iconGoal.Kind = _goal.LucideIconKind;
            iconGoal.Stroke = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_goal.MauSac));

            try
            {
                if (!string.IsNullOrEmpty(_goal.MauSac))
                    borderGoalIcon.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_goal.MauSac + "1A"));
                else
                    borderGoalIcon.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF0ED"));
            }
            catch
            {
                borderGoalIcon.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF0ED"));
            }

            // Status Badge
            txtStatus.Text = _goal.TrangThaiText;
            txtStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_goal.TrangThaiBadgeColor));
            badgeStatus.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_goal.TrangThaiBadgeBg));

            // Priority Badge
            txtPriority.Text = _goal.MucDoUuTienText;
            txtPriority.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(_goal.MucDoUuTienColor));
            iconPriority.Kind = _goal.PriorityIconKind;
            iconPriority.Stroke = txtPriority.Foreground;

            // Hero Amounts & Progress
            txtSavedAmount.Text = _goal.SoTienHienTaiFormatted;
            txtTargetAmount.Text = _goal.SoTienMucTieuFormatted;
            txtMissingAmount.Text = _goal.SoTienConThieu > 0 ? _goal.SoTienConThieuFormatted : "0 ₫ (Đạt 100%)";
            txtPercentProgress.Text = _goal.PhanTramFormatted;
            pbProgress.Value = Math.Min(100.0, _goal.PhanTramHoanThanh);

            // Smart Rate Hint
            txtSmartRateHint.Text = _goal.IsHoanThanh
                ? "🏆 Mục tiêu đã hoàn thành xuất sắc 100%!"
                : (_goal.IsDaHuy ? "🚫 Mục tiêu đã bị hủy."
                : (_goal.IsTamDung ? "⏸️ Mục tiêu đang tạm dừng tích lũy."
                : (_goal.SoNgayConLai > 0 && _goal.SoTienConThieu > 0
                    ? $"Dự kiến cần tích lũy: ~{_goal.SoTienMoiNgay:N0} ₫/ngày ({_goal.SoNgayConLai} ngày tới)"
                    : "⚠️ Mục tiêu đã đến hạn hoàn thành.")));

            // Metadata Grid
            txtStartDate.Text = _goal.NgayBatDau.ToString("dd/MM/yyyy");
            txtDeadline.Text = _goal.HanHoanThanh.ToString("dd/MM/yyyy");
            txtDaysLeft.Text = _goal.SoNgayConLaiText;
            txtMonthlyTarget.Text = _goal.SoTienMoiThang > 0 ? $"{_goal.SoTienMoiThang:N0} ₫ / tháng" : "Chưa cài đặt";

            // Description / Note
            if (!string.IsNullOrWhiteSpace(_goal.MoTa))
            {
                txtGoalDescription.Text = _goal.MoTa;
                borderGoalNote.Visibility = Visibility.Visible;
            }
            else
            {
                borderGoalNote.Visibility = Visibility.Collapsed;
            }

            // Can deposit button state
            btnDeposit.IsEnabled = _goal.CanNapTien;
        }

        private void LoadHistory()
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                borderEmptyHistory.Visibility = Visibility.Visible;
                scrollHistory.Visibility = Visibility.Collapsed;
                txtHistoryCount.Text = "(0 lượt)";
                return;
            }

            try
            {
                var historyList = _mucTieuBUS.GetLichSuNapTien(userId, _goal.MaMucTieu);
                if (historyList == null || historyList.Count == 0)
                {
                    borderEmptyHistory.Visibility = Visibility.Visible;
                    scrollHistory.Visibility = Visibility.Collapsed;
                    txtHistoryCount.Text = "(0 lượt)";
                }
                else
                {
                    borderEmptyHistory.Visibility = Visibility.Collapsed;
                    scrollHistory.Visibility = Visibility.Visible;
                    icHistoryList.ItemsSource = historyList;
                    txtHistoryCount.Text = $"({historyList.Count} lượt)";
                }
            }
            catch (Exception ex)
            {
                var mainWindow = Owner as MainWindow ?? Window.GetWindow(this) as MainWindow;
                Controls.CustomMessageBox.ShowError("Lỗi khi tải lịch sử nạp tiền: " + ex.Message, "Lỗi kết nối", mainWindow);
            }
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = HasChanges;
            Close();
        }

        private void BtnDeposit_Click(object sender, RoutedEventArgs e)
        {
            if (!_goal.CanNapTien)
            {
                var mainWindow = Owner as MainWindow ?? Window.GetWindow(this) as MainWindow;
                Controls.CustomMessageBox.ShowWarning("Mục tiêu này hiện không cho phép nạp thêm tiền.", "Cảnh báo", mainWindow);
                return;
            }

            var napWindow = new NapTienMucTieuWindow(_goal);
            napWindow.Owner = this;

            bool? res = napWindow.ShowDialog();
            if (res == true)
            {
                HasChanges = true;
                ReloadData();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var suaWindow = new SuaMucTieuWindow(_goal);
            suaWindow.Owner = this;

            bool? res = suaWindow.ShowDialog();
            if (res == true)
            {
                HasChanges = true;
                ReloadData();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var xoaWindow = new XoaMucTieuWindow(_goal);
            xoaWindow.Owner = this;

            bool? res = xoaWindow.ShowDialog();
            if (res == true)
            {
                HasChanges = true;
                DialogResult = true;
                Close();
            }
        }
    }
}
