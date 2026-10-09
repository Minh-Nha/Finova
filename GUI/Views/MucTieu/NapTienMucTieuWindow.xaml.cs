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

            Helpers.InputValidationHelper.AttachNumericOnly(txtSoTienNap);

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
                if (decimal.TryParse(txtSoTienNap.Text, out decimal val) && val > 0)
                    lblPreviewNap.Text = $"(+{MucTieuDTO.FormatShortMoney(val)})";
                else
                    lblPreviewNap.Text = string.Empty;
            }
        }

        private void BtnQuickAmount_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                txtSoTienNap.Text = btn.Tag.ToString();
                txtSoTienNap.Focus();
                txtSoTienNap.SelectAll();
            }
        }

        private void BtnFillMissing_Click(object sender, RoutedEventArgs e)
        {
            if (_goal.SoTienConThieu > 0)
            {
                txtSoTienNap.Text = ((long)_goal.SoTienConThieu).ToString();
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
                txtSoTienNap.Text = ((long)_goal.SoTienMoiThang).ToString();
            }
            else
            {
                txtSoTienNap.Text = "1000000";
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

            var valAmount = Helpers.InputValidationHelper.ValidatePositiveNumber(txtSoTienNap.Text, "Số tiền nạp");
            if (!valAmount.IsValid)
            {
                ShowError(valAmount.ErrorMessage);
                txtSoTienNap.Focus();
                return;
            }

            decimal amount = decimal.Parse(txtSoTienNap.Text);
            string note = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? "Tiết kiệm nạp vào mục tiêu" : txtGhiChu.Text.Trim();

            btnSave.IsEnabled = false;

            try
            {
                var updatedGoal = _mucTieuBUS.NapTien(userId, _goal.MaMucTieu, amount, note);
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
