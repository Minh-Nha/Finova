using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace GUI.Views
{
    public partial class QuenMatKhauWindow : Window
    {
        private string _emailReset = string.Empty;
        private string _otpCode = string.Empty;         // In production: from server
        private DispatcherTimer? _countdownTimer;
        private int _countdownSeconds = 120;

        public QuenMatKhauWindow()
        {
            InitializeComponent();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                this.DragMove();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // ─── STEP 1: Send OTP ──────────────────────────────────────────
        private void BtnGuiOTP_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmailStep1.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            { ShowError(tbErrorStep1, "Vui lòng nhập địa chỉ email."); return; }

            if (!IsValidEmail(email))
            { ShowError(tbErrorStep1, "Email không hợp lệ."); return; }

            _emailReset = email;

            // TODO: Check email exists in DB via BUS layer
            // bool exists = BUS.NguoiDungBUS.EmailTonTai(email);

            // Generate OTP (mock – replace with server-side in production)
            _otpCode = new Random().Next(100000, 999999).ToString();
            // TODO: Send OTP via email service
            // For demo: show OTP in message
            MessageBox.Show($"[Demo] Mã OTP của bạn: {_otpCode}\n(Trong thực tế, mã sẽ được gửi qua email)", "OTP Demo",
                MessageBoxButton.OK, MessageBoxImage.Information);

            tbOTPSentTo.Text = $"Mã OTP đã được gửi đến: {email}\nMã có hiệu lực trong 2 phút.";

            // Switch to step 2
            panelStep1.Visibility = Visibility.Collapsed;
            panelStep2.Visibility = Visibility.Visible;

            StartCountdown();
        }

        // ─── STEP 2: Verify OTP ────────────────────────────────────────
        private void BtnXacNhanOTP_Click(object sender, RoutedEventArgs e)
        {
            string otp = txtOTP.Text.Trim();

            if (string.IsNullOrWhiteSpace(otp))
            { ShowError(tbErrorStep2, "Vui lòng nhập mã OTP."); return; }

            if (otp != _otpCode)
            { ShowError(tbErrorStep2, "Mã OTP không đúng. Vui lòng kiểm tra lại."); return; }

            // OTP correct – stop timer and go to step 3
            _countdownTimer?.Stop();
            panelStep2.Visibility = Visibility.Collapsed;
            panelStep3.Visibility = Visibility.Visible;
        }

        private void BtnGuiLai_Click(object sender, RoutedEventArgs e)
        {
            // Resend OTP
            _otpCode = new Random().Next(100000, 999999).ToString();
            MessageBox.Show($"[Demo] Mã OTP mới: {_otpCode}", "OTP Demo",
                MessageBoxButton.OK, MessageBoxImage.Information);

            _countdownSeconds = 120;
            StartCountdown();
            ShowError(tbErrorStep2, "");
        }

        // ─── STEP 3: Set New Password ──────────────────────────────────
        private void BtnDatLaiMatKhau_Click(object sender, RoutedEventArgs e)
        {
            string matKhauMoi = pbMatKhauMoi.Password;
            string xacNhan = pbXacNhanMoi.Password;

            if (string.IsNullOrWhiteSpace(matKhauMoi) || matKhauMoi.Length < 6)
            { ShowError(tbErrorStep3, "Mật khẩu phải có ít nhất 6 ký tự."); return; }

            if (matKhauMoi != xacNhan)
            { ShowError(tbErrorStep3, "Mật khẩu xác nhận không khớp."); return; }

            // TODO: Update password in DB via BUS layer
            // BUS.NguoiDungBUS.DoiMatKhau(_emailReset, matKhauMoi);

            // Show success
            panelStep3.Visibility = Visibility.Collapsed;
            panelSuccess.Visibility = Visibility.Visible;
        }

        // ─── SUCCESS ──────────────────────────────────────────────────
        private void BtnVeDangNhap_Click(object sender, RoutedEventArgs e)
        {
            var loginWin = new DangNhapWindow();
            loginWin.Show();
            this.Close();
        }

        private void BtnDangNhap_Click(object sender, RoutedEventArgs e)
        {
            var loginWin = new DangNhapWindow();
            loginWin.Show();
            this.Close();
        }

        // ─── HELPERS ──────────────────────────────────────────────────
        private void StartCountdown()
        {
            _countdownTimer?.Stop();
            _countdownSeconds = 120;
            _countdownTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _countdownTimer.Tick += (s, e) =>
            {
                _countdownSeconds--;
                tbCountdown.Text = $"Mã hết hạn sau: {_countdownSeconds / 60:D2}:{_countdownSeconds % 60:D2}";
                if (_countdownSeconds <= 0)
                {
                    _countdownTimer.Stop();
                    tbCountdown.Text = "Mã OTP đã hết hạn. Vui lòng gửi lại.";
                }
            };
            _countdownTimer.Start();
        }

        private void ShowError(System.Windows.Controls.TextBlock tb, string msg)
        {
            tb.Text = msg;
            tb.Visibility = string.IsNullOrEmpty(msg) ? Visibility.Collapsed : Visibility.Visible;
        }

        private bool IsValidEmail(string email)
        {
            try { var a = new System.Net.Mail.MailAddress(email); return a.Address == email; }
            catch { return false; }
        }
    }
}
