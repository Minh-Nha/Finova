using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using BUS;
using BUS.Services;
using GUI.Helpers;

namespace GUI.Views
{
    public partial class QuenMatKhauWindow : Window
    {
        private readonly NguoiDungBUS _nguoiDungBus = new NguoiDungBUS();
        private readonly IEmailService _emailService = new EmailService();

        private string _emailReset = string.Empty;
        private string _otpVerified = string.Empty;
        private DispatcherTimer? _countdownTimer;
        private int _countdownSeconds = 120;

        public QuenMatKhauWindow()
        {
            InitializeComponent();

            // 1. Gắn kiểm soát realtime cho ô OTP (chỉ số, tối đa 6 chữ số)
            InputValidationHelper.AttachOtp(txtOTP, 6);

            // 2. Tự động ẩn lỗi khi người dùng bắt đầu sửa nội dung
            txtEmailStep1.TextChanged += (s, e) => HideError(tbErrorStep1);
            txtOTP.TextChanged += (s, e) => HideError(tbErrorStep2);
            pbMatKhauMoi.PasswordChanged += (s, e) => HideError(tbErrorStep3);
            pbXacNhanMoi.PasswordChanged += (s, e) => HideError(tbErrorStep3);
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                this.DragMove();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            _countdownTimer?.Stop();
            var loginWin = new DangNhapWindow();
            loginWin.Show();
            this.Close();
        }

        // ─── STEP 1: Gửi OTP ──────────────────────────────────────────
        private async void BtnGuiOTP_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmailStep1.Text.Trim();

            // Kiểm tra Email bằng Helper dùng chung
            if (!InputValidationHelper.ValidateEmail(email, out string emailError))
            {
                ShowError(tbErrorStep1, emailError);
                txtEmailStep1.Focus();
                return;
            }

            HideError(tbErrorStep1);

            // 1. Gọi BUS tạo mã OTP và lưu mã băm xuống SQL Server
            bool success = _nguoiDungBus.TaoMaDatLaiMatKhau(email, out string plainOtp, out string errorMessage);
            if (!success)
            {
                ShowError(tbErrorStep1, errorMessage);
                return;
            }

            _emailReset = email;

            // 2. Gửi email qua EmailService
            if (EmailService.IsSmtpConfigured)
            {
                var sendResult = await _emailService.SendOtpEmailAsync(email, "Người dùng Finova", plainOtp);
                if (!sendResult.Success)
                {
                    Controls.CustomMessageBox.ShowWarning(sendResult.Message, "Thông báo Email", this);
                }
            }
            else
            {
                Controls.CustomMessageBox.ShowInfo(
                    $"[Chế độ phát triển - Dev Mode]\nMã OTP đặt lại mật khẩu: {plainOtp}\n(Khi cấu hình SMTP tại BUS/Services/EmailService.cs, mã sẽ được tự động gửi vào hòm thư {email})",
                    "Mã OTP (Dev Mode)",
                    this);
            }

            tbOTPSentTo.Text = $"Mã OTP đã được gửi đến: {email}\nMã có hiệu lực trong 2 phút.";

            // 3. Chuyển sang Bước 2
            panelStep1.Visibility = Visibility.Collapsed;
            panelStep2.Visibility = Visibility.Visible;
            txtOTP.Focus();

            StartCountdown();
        }

        // ─── STEP 2: Xác thực OTP ────────────────────────────────────────
        private void BtnXacNhanOTP_Click(object sender, RoutedEventArgs e)
        {
            string otp = txtOTP.Text.Trim();

            if (string.IsNullOrWhiteSpace(otp))
            {
                ShowError(tbErrorStep2, "Vui lòng nhập mã OTP.");
                txtOTP.Focus();
                return;
            }

            if (!ValidationRegex.IsDigitsOnly(otp) || otp.Length != 6)
            {
                ShowError(tbErrorStep2, "Mã OTP phải bao gồm đúng 6 chữ số.");
                txtOTP.Focus();
                return;
            }

            HideError(tbErrorStep2);

            // Gọi BUS xác thực OTP qua Stored Procedure
            bool success = _nguoiDungBus.XacThucOTP(_emailReset, otp, out string errorMessage);
            if (!success)
            {
                ShowError(tbErrorStep2, errorMessage);
                return;
            }

            // OTP hợp lệ -> Lưu OTP đã xác thực, dừng đếm ngược và chuyển sang Bước 3
            _otpVerified = otp;
            _countdownTimer?.Stop();

            panelStep2.Visibility = Visibility.Collapsed;
            panelStep3.Visibility = Visibility.Visible;
            pbMatKhauMoi.Focus();
        }

        private async void BtnGuiLai_Click(object sender, RoutedEventArgs e)
        {
            HideError(tbErrorStep2);

            bool success = _nguoiDungBus.TaoMaDatLaiMatKhau(_emailReset, out string plainOtp, out string errorMessage);
            if (!success)
            {
                ShowError(tbErrorStep2, errorMessage);
                return;
            }

            if (EmailService.IsSmtpConfigured)
            {
                await _emailService.SendOtpEmailAsync(_emailReset, "Người dùng Finova", plainOtp);
            }
            else
            {
                Controls.CustomMessageBox.ShowInfo(
                    $"[Chế độ phát triển - Dev Mode]\nMã OTP mới: {plainOtp}",
                    "Mã OTP (Dev Mode)",
                    this);
            }

            _countdownSeconds = 120;
            StartCountdown();
            txtOTP.Text = string.Empty;
            txtOTP.Focus();
        }

        // ─── STEP 3: Đặt lại mật khẩu mới ──────────────────────────────────
        private void BtnDatLaiMatKhau_Click(object sender, RoutedEventArgs e)
        {
            string matKhauMoi = pbMatKhauMoi.Password;
            string xacNhan = pbXacNhanMoi.Password;

            // Kiểm tra mật khẩu mới
            if (!ValidationRegex.IsPasswordValid(matKhauMoi, out string passError))
            {
                ShowError(tbErrorStep3, passError);
                pbMatKhauMoi.Focus();
                return;
            }

            // Kiểm tra xác nhận mật khẩu
            if (!ValidationRegex.IsConfirmPasswordMatch(matKhauMoi, xacNhan, out string confirmError))
            {
                ShowError(tbErrorStep3, confirmError);
                pbXacNhanMoi.Focus();
                return;
            }

            HideError(tbErrorStep3);

            // Gọi BUS cập nhật mật khẩu mới qua Stored Procedure trong SQL Server
            bool success = _nguoiDungBus.DatLaiMatKhau(_emailReset, _otpVerified, matKhauMoi, out string errorMessage);
            if (!success)
            {
                ShowError(tbErrorStep3, errorMessage);
                return;
            }

            // Thành công -> Chuyển sang panel thông báo thành công
            panelStep3.Visibility = Visibility.Collapsed;
            panelSuccess.Visibility = Visibility.Visible;
        }

        // ─── SUCCESS & NAVIGATION ──────────────────────────────────────────
        private void BtnVeDangNhap_Click(object sender, RoutedEventArgs e)
        {
            _countdownTimer?.Stop();
            var loginWin = new DangNhapWindow();
            loginWin.Show();
            this.Close();
        }

        private void BtnDangNhap_Click(object sender, RoutedEventArgs e)
        {
            _countdownTimer?.Stop();
            var loginWin = new DangNhapWindow();
            loginWin.Show();
            this.Close();
        }

        // ─── HELPERS ──────────────────────────────────────────────────
        private void StartCountdown()
        {
            _countdownTimer?.Stop();
            _countdownSeconds = 120;
            tbCountdown.Text = $"Mã hết hạn sau: {_countdownSeconds / 60:D2}:{_countdownSeconds % 60:D2}";

            _countdownTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _countdownTimer.Tick += (s, e) =>
            {
                _countdownSeconds--;
                if (_countdownSeconds > 0)
                {
                    tbCountdown.Text = $"Mã hết hạn sau: {_countdownSeconds / 60:D2}:{_countdownSeconds % 60:D2}";
                }
                else
                {
                    _countdownTimer.Stop();
                    tbCountdown.Text = "Mã OTP đã hết hạn. Vui lòng bấm 'Gửi lại' để nhận mã mới.";
                }
            };
            _countdownTimer.Start();
        }

        private void ShowError(System.Windows.Controls.TextBlock tb, string msg)
        {
            tb.Text = msg;
            tb.Visibility = string.IsNullOrEmpty(msg) ? Visibility.Collapsed : Visibility.Visible;
        }

        private void HideError(System.Windows.Controls.TextBlock tb)
        {
            tb.Visibility = Visibility.Collapsed;
        }
    }
}
