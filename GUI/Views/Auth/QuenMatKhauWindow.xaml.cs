using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using BUS;
using BUS.Services;
using GUI.Helpers;

namespace GUI.Views
{
    /// <summary>
    /// Cửa sổ xử lý quy trình khôi phục mật khẩu gồm 3 bước:
    /// 1. Nhập email và gửi mã xác thực OTP
    /// 2. Nhập và kiểm tra mã xác thực OTP 6 số (kèm bộ đếm ngược 2 phút và gửi lại mã)
    /// 3. Thiết lập mật khẩu mới an toàn
    /// </summary>
    public partial class QuenMatKhauWindow : Window
    {
        private readonly NguoiDungBUS _nguoiDungBus = new();
        private readonly IEmailService _emailService = new EmailService();

        private string _emailReset = string.Empty;
        private string _otpVerified = string.Empty;
        private DispatcherTimer? _countdownTimer;
        private int _countdownSeconds = 120;

        public QuenMatKhauWindow()
        {
            InitializeComponent();

            // Gắn kiểm soát realtime cho ô OTP (chỉ số, tối đa 6 chữ số)
            InputValidationHelper.AttachOtp(txtOTP, 6);

            // Tự động ẩn thông báo lỗi khi người dùng chỉnh sửa input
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

        // ─── BƯỚC 1: XÁC THỰC EMAIL & GỬI OTP ─────────────────────────────

        private async void BtnGuiOTP_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmailStep1.Text.Trim();

            // Kiểm tra Email bằng InputValidationHelper dùng chung
            if (!InputValidationHelper.ValidateEmail(email, out string emailError))
            {
                ShowError(tbErrorStep1, emailError);
                txtEmailStep1.Focus();
                return;
            }

            HideError(tbErrorStep1);

            bool sent = await SendOtpWorkflowAsync(email, tbErrorStep1);
            if (!sent) return;

            _emailReset = email;
            tbOTPSentTo.Text = $"Mã OTP đã được gửi đến: {email}\nMã có hiệu lực trong 2 phút.";

            // Chuyển sang Bước 2
            panelStep1.Visibility = Visibility.Collapsed;
            panelStep2.Visibility = Visibility.Visible;
            txtOTP.Focus();

            StartCountdown();
        }

        // ─── BƯỚC 2: XÁC THỰC MÃ OTP ──────────────────────────────────────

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

            bool sent = await SendOtpWorkflowAsync(_emailReset, tbErrorStep2);
            if (!sent) return;

            txtOTP.Text = string.Empty;
            txtOTP.Focus();
            StartCountdown();
        }

        // ─── BƯỚC 3: THIẾT LẬP MẬT KHẨU MỚI ──────────────────────────────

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

        // ─── ĐIỀU HƯỚNG VỀ MÀN HÌNH ĐĂNG NHẬP ────────────────────────────

        private void BtnVeDangNhap_Click(object sender, RoutedEventArgs e)
        {
            NavigateToLogin();
        }

        private void BtnDangNhap_Click(object sender, RoutedEventArgs e)
        {
            NavigateToLogin();
        }

        private void NavigateToLogin()
        {
            _countdownTimer?.Stop();
            var loginWin = new DangNhapWindow();
            loginWin.Show();
            this.Close();
        }

        // ─── PHƯƠNG THỨC TIỆN ÍCH DÙNG CHUNG ─────────────────────────────

        /// <summary>
        /// Tạo và phát hành mã OTP mới, sau đó gửi qua email hoặc hiển thị dev dialog.
        /// Tái sử dụng đồng nhất cho cả lần gửi đầu tiên và các lần bấm 'Gửi lại mã'.
        /// </summary>
        private async Task<bool> SendOtpWorkflowAsync(string email, TextBlock errorBlock)
        {
            bool success = _nguoiDungBus.TaoMaDatLaiMatKhau(email, out string plainOtp, out string errorMessage);
            if (!success)
            {
                ShowError(errorBlock, errorMessage);
                return false;
            }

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

            return true;
        }

        /// <summary>
        /// Khởi chạy bộ đếm ngược 120 giây có hiệu lực của mã OTP và cập nhật giao diện người dùng.
        /// </summary>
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

        private static void ShowError(TextBlock textBlock, string message)
        {
            textBlock.Text = message;
            textBlock.Visibility = string.IsNullOrEmpty(message) ? Visibility.Collapsed : Visibility.Visible;
        }

        private static void HideError(TextBlock textBlock)
        {
            textBlock.Visibility = Visibility.Collapsed;
        }
    }
}
