using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BUS;
using DTO;

namespace GUI.Views
{
    public partial class NapTienMucTieuWindow : Window
    {
        private readonly MucTieuBUS _mucTieuBUS;
        private MucTieuDTO _goal;

        public NapTienMucTieuWindow(MucTieuDTO goal)
        {
            InitializeComponent();
            _mucTieuBUS = new MucTieuBUS();
            _goal = goal ?? throw new ArgumentNullException(nameof(goal));

            Helpers.CurrencyInputHelper.Attach(txtSoTienNap);

            dpNgayNap.SelectedDate = DateTime.Today;

            txtSoTienNap.TextChanged += (s, e) =>
            {
                if (lblError != null) lblError.Visibility = Visibility.Collapsed;
                UpdatePreview();
            };

            LoadGoalInfo();
            UpdatePreview();
        }

        private void UpdatePreview()
        {
            if (lblPreviewNap != null)
            {
                if (Helpers.CurrencyInputHelper.TryParse(txtSoTienNap.Text, out decimal val) && val > 0)
                    lblPreviewNap.Text = $"(+{MucTieuDTO.FormatShortMoney(val)})";
                else
                    lblPreviewNap.Text = string.Empty;
            }
        }

        private void BtnQuickAmount_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                if (decimal.TryParse(btn.Tag.ToString(), out decimal val))
                {
                    Helpers.CurrencyInputHelper.SetAmount(txtSoTienNap, val);
                    txtSoTienNap.Focus();
                    txtSoTienNap.SelectAll();
                }
            }
        }

        private void BtnFillMissing_Click(object sender, RoutedEventArgs e)
        {
            if (_goal.SoTienConThieu > 0)
            {
                Helpers.CurrencyInputHelper.SetAmount(txtSoTienNap, _goal.SoTienConThieu);
                txtSoTienNap.Focus();
                txtSoTienNap.SelectAll();
            }
        }

        private void LoadGoalInfo()
        {
            txtGoalTitle.Text = $"🎯 {_goal.TenMucTieu}";
            txtGoalProgressInfo.Text = $"Đã tích lũy: {_goal.SoTienHienTaiFormatted} / {_goal.SoTienMucTieuFormatted} ({_goal.PhanTramFormatted})";
            pbGoalProgress.Value = Math.Min(100.0, _goal.PhanTramHoanThanh);

            if (_goal.SoTienMoiThang > 0)
            {
                Helpers.CurrencyInputHelper.SetAmount(txtSoTienNap, _goal.SoTienMoiThang);
            }
            else
            {
                Helpers.CurrencyInputHelper.SetAmount(txtSoTienNap, 1000000m);
            }
            txtSoTienNap.SelectAll();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (lblError != null) lblError.Visibility = Visibility.Collapsed;

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0 || userId != _goal.MaNguoiDung)
            {
                ShowError("Bạn không có quyền nạp tiền vào mục tiêu này hoặc phiên làm việc đã hết hạn.");
                return;
            }

            if (!Helpers.InputValidationHelper.ValidatePositiveNumber(txtSoTienNap.Text, "Số tiền nạp", out decimal amount, out string errAmount))
            {
                ShowError(errAmount);
                txtSoTienNap.Focus();
                return;
            }
            DateTime depositDate = dpNgayNap.SelectedDate ?? DateTime.Today;
            if (depositDate.Date > DateTime.Today)
            {
                ShowError("Ngày nạp tiền không được ở tương lai.");
                dpNgayNap.Focus();
                return;
            }
            if (depositDate.Date < _goal.NgayBatDau.Date)
            {
                ShowError("Ngày nạp tiền không được trước ngày bắt đầu mục tiêu.");
                dpNgayNap.Focus();
                return;
            }
            string note = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? "Tiết kiệm nạp vào mục tiêu" : txtGhiChu.Text.Trim();

            btnSave.IsEnabled = false;

            try
            {
                var updatedGoal = _mucTieuBUS.NapTien(userId, _goal.MaMucTieu, amount, depositDate, note);
                if (updatedGoal != null)
                {
                    var mainWindow = Window.GetWindow(this) as MainWindow ?? this.Owner as MainWindow;
                    string extraMsg = updatedGoal.IsHoanThanh
                        ? " Chúc mừng bạn đã hoàn thành mục tiêu này! 🏆"
                        : "";

                    Controls.CustomMessageBox.ShowSuccess(
                        $"Đã nạp thành công {amount:N0} đ vào mục tiêu '{_goal.TenMucTieu}'.{extraMsg}",
                        "Nạp tiền thành công",
                        mainWindow);

                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    ShowError("Không thể nạp tiền vào mục tiêu. Vui lòng thử lại.");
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
