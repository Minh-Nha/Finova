using System.Windows;
using System.Windows.Input;

namespace GUI.Views
{
    public partial class DangNhapWindow : Window
    {
        private bool _isPasswordVisible = false;

        public DangNhapWindow()
        {
            InitializeComponent();
        }

        // Drag window
        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                this.DragMove();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void BtnShowPassword_Click(object sender, RoutedEventArgs e)
        {
            // Toggle password visibility (basic implementation)
            _isPasswordVisible = !_isPasswordVisible;
            // Note: Full show/hide requires TextBox swap or custom control
        }

        private void BtnDangNhap_Click(object sender, RoutedEventArgs e)
        {
            // Demo: bỏ qua validation, mở thẳng Dashboard
            HideError();
            var dashboard = new MainWindow();
            dashboard.Show();
            this.Close();
        }

        private void BtnQuenMatKhau_Click(object sender, RoutedEventArgs e)
        {
            var quenMatKhauWin = new QuenMatKhauWindow();
            quenMatKhauWin.Show();
            this.Hide();
        }

        private void BtnDangKy_Click(object sender, RoutedEventArgs e)
        {
            var dangKyWin = new DangKyWindow();
            dangKyWin.Show();
            this.Hide();
        }

        private void ShowError(string message)
        {
            tbError.Text = message;
            tbError.Visibility = Visibility.Visible;
        }

        private void HideError()
        {
            tbError.Visibility = Visibility.Collapsed;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
