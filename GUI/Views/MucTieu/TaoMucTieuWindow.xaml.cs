using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BUS;
using DTO;

namespace GUI.Views
{
    public partial class TaoMucTieuWindow : Window
    {
        private readonly MucTieuBUS _mucTieuBUS;
        private bool _isUpdatingMonthlySuggestion;
        private bool _monthlyAmountEditedByUser;

        public TaoMucTieuWindow()
        {
            InitializeComponent();
            _mucTieuBUS = new MucTieuBUS();

            Helpers.CurrencyInputHelper.Attach(txtSoTienMucTieu);
            Helpers.CurrencyInputHelper.Attach(txtDaTietKiem);
            Helpers.CurrencyInputHelper.Attach(txtDuKienNap);

            dpHanHoanThanh.SelectedDate = DateTime.Today.AddMonths(6);

            txtTenMucTieu.TextChanged += (s, e) => { if (lblError != null) lblError.Visibility = Visibility.Collapsed; };
            txtSoTienMucTieu.TextChanged += (s, e) =>
            {
                if (lblError != null) lblError.Visibility = Visibility.Collapsed;
                UpdateAmountPreviews();
                UpdateLiveDailyRate();
            };
            txtDaTietKiem.TextChanged += (s, e) =>
            {
                if (lblError != null) lblError.Visibility = Visibility.Collapsed;
                UpdateAmountPreviews();
                UpdateLiveDailyRate();
            };
            txtDuKienNap.TextChanged += (s, e) =>
            {
                if (lblError != null) lblError.Visibility = Visibility.Collapsed;

                // Chỉ khóa gợi ý tự động khi người dùng thật sự sửa ô này.
                // Thay đổi do UpdateLiveDailyRate tạo ra không được xem là nhập tay.
                if (!_isUpdatingMonthlySuggestion)
                {
                    _monthlyAmountEditedByUser = true;
                }
            };
            dpHanHoanThanh.SelectedDateChanged += (s, e) => UpdateLiveDailyRate();

            UpdateAmountPreviews();
            UpdateLiveDailyRate();
        }

        private void UpdateAmountPreviews()
        {
            if (lblTargetPreview != null)
            {
                if (Helpers.CurrencyInputHelper.TryParse(txtSoTienMucTieu.Text, out decimal target) && target > 0)
                    lblTargetPreview.Text = $"({MucTieuDTO.FormatShortMoney(target)})";
                else
                    lblTargetPreview.Text = string.Empty;
            }

            if (lblSavedPreview != null)
            {
                if (Helpers.CurrencyInputHelper.TryParse(txtDaTietKiem.Text, out decimal saved) && saved > 0)
                    lblSavedPreview.Text = $"({MucTieuDTO.FormatShortMoney(saved)})";
                else
                    lblSavedPreview.Text = string.Empty;
            }
        }

        private void UpdateLiveDailyRate()
        {
            if (borderLiveDailyRate == null || lblLiveDailyRate == null) return;

            Helpers.CurrencyInputHelper.TryParse(txtSoTienMucTieu.Text, out decimal target);
            Helpers.CurrencyInputHelper.TryParse(txtDaTietKiem.Text, out decimal saved);

            DateTime deadline = dpHanHoanThanh.SelectedDate ?? DateTime.Today.AddMonths(6);
            int days = (deadline - DateTime.Today).Days;

            decimal remaining = target - saved;
            if (remaining > 0 && days > 0)
            {
                decimal daily = Math.Ceiling(remaining / days);
                decimal monthly = Math.Ceiling(daily * 30);
                lblLiveDailyRate.Text = $"💡 Dự kiến cần tích lũy: ~{daily:N0} ₫/ngày ({days} ngày tới) • ~{monthly:N0} ₫/tháng";
                borderLiveDailyRate.Visibility = Visibility.Visible;

                // Tiếp tục làm mới gợi ý trong suốt lúc người dùng nhập số tiền
                // mục tiêu. Chỉ dừng tự động khi họ chủ động sửa ô tiền mỗi tháng.
                decimal currentMonthly = Helpers.CurrencyInputHelper.GetAmount(txtDuKienNap);
                if (!_monthlyAmountEditedByUser || currentMonthly <= 0)
                {
                    _isUpdatingMonthlySuggestion = true;
                    try
                    {
                        Helpers.CurrencyInputHelper.SetAmount(txtDuKienNap, (long)monthly);
                    }
                    finally
                    {
                        _isUpdatingMonthlySuggestion = false;
                    }
                }
            }
            else
            {
                borderLiveDailyRate.Visibility = Visibility.Collapsed;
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
            if (userId <= 0)
            {
                ShowError("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.");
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

            decimal savedAmount = 0;
            if (!string.IsNullOrWhiteSpace(txtDaTietKiem.Text))
            {
                if (!Helpers.InputValidationHelper.ValidateNonNegativeNumber(txtDaTietKiem.Text, "Số tiền đã tiết kiệm", out savedAmount, out string errSaved))
                {
                    ShowError(errSaved);
                    txtDaTietKiem.Focus();
                    return;
                }

                if (savedAmount > targetAmount)
                {
                    ShowError("Số tiền đã có sẵn không được vượt quá số tiền mục tiêu cần đạt.");
                    txtDaTietKiem.Focus();
                    return;
                }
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

            DateTime deadline = dpHanHoanThanh.SelectedDate ?? DateTime.Today.AddMonths(6);
            if (deadline < DateTime.Today)
            {
                ShowError("Thời hạn hoàn thành mục tiêu không được ở quá khứ.");
                dpHanHoanThanh.Focus();
                return;
            }

            string selectedColor = GetSelectedColor();
            string selectedPriority = GetSelectedPriority();

            var newGoal = new MucTieuDTO
            {
                MaNguoiDung = userId,
                TenMucTieu = txtTenMucTieu.Text.Trim(),
                MoTa = string.IsNullOrWhiteSpace(txtMoTa.Text) ? null : txtMoTa.Text.Trim(),
                SoTienMucTieu = targetAmount,
                SoTienHienTai = savedAmount,
                NgayBatDau = DateTime.Today,
                HanHoanThanh = deadline,
                MauSac = selectedColor,
                MucDoUuTien = selectedPriority,
                SoTienMoiThang = monthlyAmount
            };

            btnSave.IsEnabled = false;

            try
            {
                int newId = _mucTieuBUS.Insert(newGoal);
                if (newId > 0)
                {
                    var mainWindow = Owner as MainWindow ?? Window.GetWindow(this) as MainWindow;
                    Controls.CustomMessageBox.ShowSuccess("Tạo mục tiêu tài chính thành công!", "Thông báo", mainWindow);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    ShowError("Không thể tạo mục tiêu. Vui lòng thử lại.");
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
            return "#E8472A";
        }

        private string GetSelectedPriority()
        {
            if (radCao?.IsChecked == true) return "Cao";
            if (radThap?.IsChecked == true) return "Thấp";
            return "Trung bình";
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
