using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace GUI.Views
{
    public partial class DangKyWindow : Window
    {
        public DangKyWindow()
        {
            InitializeComponent();
            pbMatKhau.PasswordChanged += PbMatKhau_PasswordChanged;
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                this.DragMove();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void PbMatKhau_PasswordChanged(object sender, RoutedEventArgs e)
        {
            UpdatePasswordStrength(pbMatKhau.Password);
        }

        private void UpdatePasswordStrength(string password)
        {
            int score = 0;
            if (password.Length >= 6) score++;
            if (password.Length >= 10) score++;
            if (Regex.IsMatch(password, @"[A-Z]") || Regex.IsMatch(password, @"\d")) score++;
            if (Regex.IsMatch(password, @"[^a-zA-Z0-9]")) score++;

            var weakColor = new SolidColorBrush(Color.FromRgb(0xFF, 0x4B, 0x6E));      // red
            var medColor = new SolidColorBrush(Color.FromRgb(0xFF, 0xA5, 0x00));       // orange
            var goodColor = new SolidColorBrush(Color.FromRgb(0x00, 0xE5, 0xA0));      // green
            var emptyColor = new SolidColorBrush(Color.FromRgb(0x2A, 0x28, 0x50));

            strengthBar1.Background = score >= 1 ? weakColor : emptyColor;
            strengthBar2.Background = score >= 2 ? medColor : emptyColor;
            strengthBar3.Background = score >= 3 ? goodColor : emptyColor;
            strengthBar4.Background = score >= 4 ? goodColor : emptyColor;
        }

        private void BtnDangKy_Click(object sender, RoutedEventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();
            string email = txtEmail.Text.Trim();
            string soDt = txtSoDienThoai.Text.Trim();
            string matKhau = pbMatKhau.Password;
            string xacNhan = pbXacNhan.Password;

            if (string.IsNullOrWhiteSpace(hoTen))
            { ShowError("Vui lòng nhập họ và tên."); return; }

            if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
            { ShowError("Email không hợp lệ."); return; }

            if (string.IsNullOrWhiteSpace(matKhau) || matKhau.Length < 6)
            { ShowError("Mật khẩu phải có ít nhất 6 ký tự."); return; }

            if (matKhau != xacNhan)
            { ShowError("Mật khẩu xác nhận không khớp."); return; }

            HideError();

            // TODO: Call BUS layer to register
            // BUS.NguoiDungBUS.DangKy(hoTen, email, matKhau, soDt)
            MessageBox.Show($"Đăng ký thành công!\nTên: {hoTen}\nEmail: {email}", "Finova",
                MessageBoxButton.OK, MessageBoxImage.Information);

            // Go back to login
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

        private void ShowError(string msg) { tbError.Text = msg; tbError.Visibility = Visibility.Visible; }
        private void HideError() { tbError.Visibility = Visibility.Collapsed; }

        private bool IsValidEmail(string email)
        {
            try { var a = new System.Net.Mail.MailAddress(email); return a.Address == email; }
            catch { return false; }
        }
    }
}
