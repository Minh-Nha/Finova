using System.Windows;
using System.Windows.Input;
using BUS;
using DTO;
using GUI.Helpers;

namespace GUI.Views
{
    /// <summary>
    /// Cửa sổ đăng nhập tài khoản ứng dụng Finova:
    /// Xử lý xác thực người dùng, hiển thị/ẩn mật khẩu, kiểm tra đầu vào và chuyển sang Dashboard chính.
    /// </summary>
    public partial class DangNhapWindow : Window
    {
        private readonly NguoiDungBUS _nguoiDungBus = new();
        private bool _isPasswordVisible = false;

        public DangNhapWindow()
        {
            InitializeComponent();

            txtEmail.KeyDown += Input_KeyDown;
            pbMatKhau.KeyDown += Input_KeyDown;
            txtMatKhau.KeyDown += Input_KeyDown;

            // Tự động ẩn thông báo lỗi khi người dùng bắt đầu chỉnh sửa nội dung
            txtEmail.TextChanged += (s, e) => HideError();
            pbMatKhau.PasswordChanged += (s, e) => HideError();
            txtMatKhau.TextChanged += (s, e) => HideError();
        }

        private void Input_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                BtnDangNhap_Click(sender, new RoutedEventArgs());
            }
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

        /// <summary>
        /// Bật/tắt chế độ hiển thị mật khẩu dạng văn bản thuần hoặc ký tự che giấu.
        /// </summary>
        private void BtnShowPassword_Click(object sender, RoutedEventArgs e)
        {
            _isPasswordVisible = !_isPasswordVisible;
            if (_isPasswordVisible)
            {
                txtMatKhau.Text = pbMatKhau.Password;
                pbMatKhau.Visibility = Visibility.Collapsed;
                txtMatKhau.Visibility = Visibility.Visible;
                txtMatKhau.Focus();
                txtMatKhau.CaretIndex = txtMatKhau.Text.Length;
                iconShowPassword.Kind = "EyeOff";
                btnShowPassword.ToolTip = "Ẩn mật khẩu";
            }
            else
            {
                pbMatKhau.Password = txtMatKhau.Text;
                txtMatKhau.Visibility = Visibility.Collapsed;
                pbMatKhau.Visibility = Visibility.Visible;
                pbMatKhau.Focus();
                iconShowPassword.Kind = "Eye";
                btnShowPassword.ToolTip = "Hiện mật khẩu";
            }
        }

        /// <summary>
        /// Xử lý sự kiện bấm nút đăng nhập: kiểm tra tính hợp lệ của email và mật khẩu,
        /// gọi tầng nghiệp vụ NguoiDungBUS và điều hướng sang MainWindow khi thành công.
        /// </summary>
        private void BtnDangNhap_Click(object sender, RoutedEventArgs e)
        {
            HideError();

            string email = txtEmail.Text.Trim();
            string password = _isPasswordVisible ? txtMatKhau.Text : pbMatKhau.Password;

            // Kiểm tra Email bằng Helper tập trung
            if (!InputValidationHelper.ValidateEmail(email, out string emailError))
            {
                ShowError(emailError);
                txtEmail.Focus();
                return;
            }

            // Kiểm tra Mật khẩu bằng Helper tập trung
            if (!ValidationRegex.IsPasswordValid(password, out string passError))
            {
                ShowError(passError);
                if (_isPasswordVisible) txtMatKhau.Focus(); else pbMatKhau.Focus();
                return;
            }

            // Gọi tầng BUS xử lý đăng nhập
            NguoiDungDTO? user = _nguoiDungBus.DangNhap(email, password, out string errorMessage);
            if (user == null)
            {
                ShowError(errorMessage);
                return;
            }

            // Đăng nhập thành công -> Mở giao diện Dashboard chính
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
    }
}
