using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using BUS;
using DTO;

namespace GUI.Views
{
    public partial class SuaMucTieuWindow : Window
    {
        private readonly MucTieuBUS _mucTieuBUS;
        private readonly MucTieuDTO _goal;

        public SuaMucTieuWindow(MucTieuDTO goal)
        {
            InitializeComponent();
            _mucTieuBUS = new MucTieuBUS();
            _goal = goal ?? throw new ArgumentNullException(nameof(goal));

            Helpers.CurrencyInputHelper.Attach(txtSoTienMucTieu);
            Helpers.CurrencyInputHelper.Attach(txtDuKienNap);

            txtTenMucTieu.TextChanged += (s, e) => { if (lblError != null) lblError.Visibility = Visibility.Collapsed; };
            txtSoTienMucTieu.TextChanged += (s, e) => { if (lblError != null) lblError.Visibility = Visibility.Collapsed; };
            txtDuKienNap.TextChanged += (s, e) => { if (lblError != null) lblError.Visibility = Visibility.Collapsed; };

            LoadGoalData();
        }

        private void LoadGoalData()
        {
            // Banner tóm tắt tiến độ thực tế
            lblBannerGoalTitle.Text = _goal.TenMucTieu;
            lblBannerSavedInfo.Text = $"Đã tích lũy: {_goal.SoTienHienTaiFormatted} ({_goal.PhanTramFormatted})";
            lblBannerMissingInfo.Text = _goal.SoTienConThieu > 0 ? $"Còn thiếu: {_goal.SoTienConThieuFormatted}" : "Đã đạt mục tiêu 🏆";
            pbBannerProgress.Value = Math.Min(100.0, _goal.PhanTramHoanThanh);
            lblBannerStatus.Text = _goal.TrangThaiText;
            lblMinTargetHint.Text = $"(Tối thiểu: {_goal.SoTienHienTaiFormatted})";

            lblBannerDailyRate.Text = _goal.IsHoanThanh
                ? "🏆 Mục tiêu đã hoàn thành 100%!"
                : (_goal.IsDaHuy ? "🚫 Mục tiêu đã bị hủy."
                : (_goal.IsTamDung ? "⏸️ Mục tiêu đang tạm dừng tích lũy."
                : (_goal.SoNgayConLai > 0 && _goal.SoTienConThieu > 0
                    ? $"💡 Mỗi ngày cần tích lũy: ~{_goal.SoTienMoiNgay:N0} ₫/ngày ({_goal.SoNgayConLai} ngày)"
                    : "⚠️ Mục tiêu đã đến hạn.")));

            try
            {
                borderGoalColorBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(!string.IsNullOrEmpty(_goal.MauSac) ? _goal.MauSac : "#E8472A"));
            }
            catch
            {
                borderGoalColorBadge.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E8472A"));
            }

            // Style status badge
            if (_goal.IsHoanThanh)
            {
                badgeCurrentStatus.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DCFCE7"));
                lblBannerStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#16A34A"));
            }
            else if (_goal.IsTamDung)
            {
                badgeCurrentStatus.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FEF3C7"));
                lblBannerStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D97706"));
            }
            else if (_goal.IsDaHuy)
            {
                badgeCurrentStatus.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FEE2E2"));
                lblBannerStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DC2626"));
            }
            else
            {
                badgeCurrentStatus.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E0F2FE"));
                lblBannerStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0284C7"));
            }

            // Điền dữ liệu vào form nhập liệu
            txtTenMucTieu.Text = _goal.TenMucTieu;
            Helpers.CurrencyInputHelper.SetAmount(txtSoTienMucTieu, _goal.SoTienMucTieu);
            Helpers.CurrencyInputHelper.SetAmount(txtDuKienNap, _goal.SoTienMoiThang);
            txtMoTa.Text = _goal.MoTa ?? string.Empty;
            dpHanHoanThanh.SelectedDate = _goal.HanHoanThanh;

            // Set priority
            if (_goal.MucDoUuTien.Equals("Cao", StringComparison.OrdinalIgnoreCase))
                radCao.IsChecked = true;
            else if (_goal.MucDoUuTien.Equals("Thấp", StringComparison.OrdinalIgnoreCase))
                radThap.IsChecked = true;
            else
                radTrungBinh.IsChecked = true;

            // Set color
            if (pnlColors != null)
            {
                foreach (var child in pnlColors.Children)
                {
                    if (child is RadioButton rb && rb.Tag != null)
                    {
                        if (rb.Tag.ToString()!.Equals(_goal.MauSac, StringComparison.OrdinalIgnoreCase))
                        {
                            rb.IsChecked = true;
                            break;
                        }
                    }
                }
            }

            // Set status in ComboBox
            if (cboTrangThai != null)
            {
                foreach (var item in cboTrangThai.Items)
                {
                    if (item is ComboBoxItem cbi && cbi.Tag != null)
                    {
                        if (cbi.Tag.ToString()!.Equals(_goal.TrangThai, StringComparison.OrdinalIgnoreCase))
                        {
                            cbi.IsSelected = true;
                            break;
                        }
                    }
                }
            }
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (lblError != null) lblError.Visibility = Visibility.Collapsed;

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0 || userId != _goal.MaNguoiDung)
            {
                ShowError("Bạn không có quyền chỉnh sửa mục tiêu này hoặc phiên làm việc đã hết hạn.");
                return;
            }

            var valName = Helpers.InputValidationHelper.ValidateRequiredText(txtTenMucTieu.Text, "Tên mục tiêu", maxLength: 100);
            if (!valName.IsValid)
            {
                ShowError(valName.ErrorMessage);
                txtTenMucTieu.Focus();
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtMoTa.Text) && txtMoTa.Text.Trim().Length > 255)
            {
                ShowError("Ghi chú không được vượt quá 255 ký tự.");
                txtMoTa.Focus();
                return;
            }

            if (!Helpers.InputValidationHelper.ValidatePositiveNumber(txtSoTienMucTieu.Text, "Số tiền mục tiêu", out decimal targetAmount, out string errTarget))
            {
                ShowError(errTarget);
                txtSoTienMucTieu.Focus();
                return;
            }

            if (targetAmount < _goal.SoTienHienTai)
            {
                ShowError($"Số tiền mục tiêu mới không được nhỏ hơn số tiền đã tích lũy hiện tại ({_goal.SoTienHienTai:N0} ₫).");
                txtSoTienMucTieu.Focus();
                return;
            }

            decimal monthlyAmount = 0;
            if (!string.IsNullOrWhiteSpace(txtDuKienNap.Text))
            {
                if (!Helpers.InputValidationHelper.ValidateNonNegativeNumber(txtDuKienNap.Text, "Số tiền dự kiến nạp", out monthlyAmount, out string errMonthly))
                {
                    ShowError(errMonthly);
                    txtDuKienNap.Focus();
                    return;
                }
            }

            DateTime deadline = dpHanHoanThanh.SelectedDate ?? _goal.HanHoanThanh;
            if (deadline.Date < _goal.NgayBatDau.Date)
            {
                ShowError($"Hạn hoàn thành không được trước ngày bắt đầu ({_goal.NgayBatDau:dd/MM/yyyy}).");
                dpHanHoanThanh.Focus();
                return;
            }

            string selectedColor = GetSelectedColor();
            string selectedPriority = GetSelectedPriority();
            string selectedStatus = GetSelectedStatus();

            // Không sửa trực tiếp object đang bind lên danh sách trước khi SQL xác nhận thành công.
            var updatedGoal = new MucTieuDTO
            {
                MaMucTieu = _goal.MaMucTieu,
                MaNguoiDung = _goal.MaNguoiDung,
                TenMucTieu = txtTenMucTieu.Text.Trim(),
                MoTa = string.IsNullOrWhiteSpace(txtMoTa.Text) ? null : txtMoTa.Text.Trim(),
                SoTienMucTieu = targetAmount,
                SoTienHienTai = _goal.SoTienHienTai,
                NgayBatDau = _goal.NgayBatDau,
                HanHoanThanh = deadline,
                MauSac = selectedColor,
                MucDoUuTien = selectedPriority,
                SoTienMoiThang = monthlyAmount,
                TrangThai = selectedStatus,
                NgayTao = _goal.NgayTao
            };

            btnSave.IsEnabled = false;

            try
            {
                bool success = _mucTieuBUS.Update(updatedGoal);
                if (success)
                {
                    _goal.TenMucTieu = updatedGoal.TenMucTieu;
                    _goal.MoTa = updatedGoal.MoTa;
                    _goal.SoTienMucTieu = updatedGoal.SoTienMucTieu;
                    _goal.HanHoanThanh = updatedGoal.HanHoanThanh;
                    _goal.MauSac = updatedGoal.MauSac;
                    _goal.MucDoUuTien = updatedGoal.MucDoUuTien;
                    _goal.SoTienMoiThang = updatedGoal.SoTienMoiThang;
                    _goal.TrangThai = updatedGoal.TrangThai;
                    var mainWindow = Owner as MainWindow ?? Window.GetWindow(this) as MainWindow;
                    Controls.CustomMessageBox.ShowSuccess("Cập nhật mục tiêu tài chính thành công!", "Thông báo", mainWindow);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    ShowError("Không thể cập nhật mục tiêu. Vui lòng thử lại.");
                }
            }
            catch (Exception ex)
            {
                ShowError("Lỗi: " + ex.Message);
            }
            finally
            {
                btnSave.IsEnabled = true;
            }
        }

        private string GetSelectedColor()
        {
            if (pnlColors != null)
            {
                foreach (var child in pnlColors.Children)
                {
                    if (child is RadioButton rb && rb.IsChecked == true && rb.Tag != null)
                    {
                        return rb.Tag.ToString()!;
                    }
                }
            }
            return _goal.MauSac ?? "#E8472A";
        }

        private string GetSelectedPriority()
        {
            if (radCao?.IsChecked == true) return "Cao";
            if (radThap?.IsChecked == true) return "Thấp";
            return "Trung bình";
        }

        private string GetSelectedStatus()
        {
            if (cboTrangThai?.SelectedItem is ComboBoxItem item && item.Tag != null)
            {
                return item.Tag.ToString()!;
            }
            return _goal.TrangThai ?? "DANG_THUC_HIEN";
        }

        private void ShowError(string message)
        {
            if (lblError != null)
            {
                lblError.Text = message;
                lblError.Visibility = Visibility.Visible;
            }
        }
    }
}
