using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using BUS;
using GUI.Helpers;

namespace GUI.Views
{
    /// <summary>
    /// Cửa sổ đăng ký tài khoản người dùng mới:
    /// Kiểm soát nhập liệu họ tên tiếng Việt, số điện thoại, đánh giá độ mạnh mật khẩu và đăng ký tài khoản.
    /// </summary>
    public partial class DangKyWindow : Window
    {
        private readonly NguoiDungBUS _nguoiDungBus = new();

        public DangKyWindow()
        {
            InitializeComponent();

            // 1. Gắn kiểm soát realtime typing & paste bằng InputValidationHelper
            InputValidationHelper.AttachVietnameseName(txtHoTen);
            InputValidationHelper.AttachPhone(txtSoDienThoai); // Chỉ nhận số, tối đa đúng 10 số

            // 2. Theo dõi độ mạnh mật khẩu và tự động ẩn lỗi khi người dùng gõ
            pbMatKhau.PasswordChanged += PbMatKhau_PasswordChanged;
            txtHoTen.TextChanged += (s, e) => HideError();
            txtEmail.TextChanged += (s, e) => HideError();
            txtSoDienThoai.TextChanged += (s, e) => HideError();
            pbXacNhan.PasswordChanged += (s, e) => HideError();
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
            HideError();
            UpdatePasswordStrength(pbMatKhau.Password);
        }

        /// <summary>
        /// Đánh giá độ mạnh của mật khẩu theo 4 tiêu chí (độ dài >= 6, độ dài >= 10, chữ hoa/số, ký tự đặc biệt)
        /// và cập nhật màu sắc các thanh hiển thị độ mạnh.
        /// </summary>
        private void UpdatePasswordStrength(string password)
        {
            int score = 0;
            if (password.Length >= 6) score++;
            if (password.Length >= 10) score++;
            if (Regex.IsMatch(password, @"[A-Z]") || Regex.IsMatch(password, @"\d")) score++;
            if (Regex.IsMatch(password, @"[^a-zA-Z0-9]")) score++;

            var weakColor = new SolidColorBrush(Color.FromRgb(0xFF, 0x4B, 0x6E));      // đỏ
            var medColor = new SolidColorBrush(Color.FromRgb(0xFF, 0xA5, 0x00));       // cam
            var goodColor = new SolidColorBrush(Color.FromRgb(0x00, 0xE5, 0xA0));      // xanh lá
            var emptyColor = new SolidColorBrush(Color.FromRgb(0x2A, 0x28, 0x50));     // xám nền

            strengthBar1.Background = score >= 1 ? weakColor : emptyColor;
            strengthBar2.Background = score >= 2 ? medColor : emptyColor;
            strengthBar3.Background = score >= 3 ? goodColor : emptyColor;
            strengthBar4.Background = score >= 4 ? goodColor : emptyColor;
        }

        /// <summary>
        /// Xử lý sự kiện đăng ký: kiểm tra họ tên, email, số điện thoại, mật khẩu và xác nhận mật khẩu,
        /// sau đó gọi NguoiDungBUS để tạo tài khoản mới.
        /// </summary>
        private void BtnDangKy_Click(object sender, RoutedEventArgs e)
        {
            string hoTen = txtHoTen.Text.Trim();
            string email = txtEmail.Text.Trim();
            string soDt = txtSoDienThoai.Text.Trim();
            string matKhau = pbMatKhau.Password;
            string xacNhan = pbXacNhan.Password;

            // 1. Kiểm tra Họ và tên (chỉ chữ và khoảng trắng)
            if (!InputValidationHelper.ValidateVietnameseName(hoTen, out string nameError))
            {
                ShowError(nameError);
                txtHoTen.Focus();
                return;
            }

            // 2. Kiểm tra Email
            if (!InputValidationHelper.ValidateEmail(email, out string emailError))
            {
                ShowError(emailError);
                txtEmail.Focus();
                return;
            }

            // 3. Kiểm tra Số điện thoại: nếu có nhập BẮT BUỘC CHÍNH XÁC 10 CHỮ SỐ
            if (!InputValidationHelper.ValidatePhoneNumber(soDt, out string phoneError, isRequired: false))
            {
                ShowError(phoneError);
                txtSoDienThoai.Focus();
                return;
            }

            // 4. Kiểm tra Mật khẩu (cho phép chữ, số, ký tự đặc biệt, >= 6 ký tự)
            if (!ValidationRegex.IsPasswordValid(matKhau, out string passError))
            {
                ShowError(passError);
                pbMatKhau.Focus();
                return;
            }

            // 5. Kiểm tra Xác nhận mật khẩu khớp nhau
            if (!ValidationRegex.IsConfirmPasswordMatch(matKhau, xacNhan, out string confirmError))
            {
                ShowError(confirmError);
                pbXacNhan.Focus();
                return;
            }

            HideError();

            btnDangKy.IsEnabled = false;
            try
            {
                // 6. Gọi tầng BUS để đăng ký tài khoản
                bool success = _nguoiDungBus.DangKy(hoTen, email, matKhau, string.IsNullOrEmpty(soDt) ? null : soDt, out string errorMessage);
                if (!success)
                {
                    ShowError(errorMessage);
                    return;
                }

                // 7. Đăng ký thành công -> Thông báo và chuyển về màn hình đăng nhập
                Controls.CustomMessageBox.ShowSuccess(
                    $"Chào mừng {hoTen} đến với Finova!\nTài khoản của bạn đã được đăng ký thành công. Vui lòng đăng nhập để bắt đầu.",
                    "Đăng ký thành công",
                    this);

                var loginWin = new DangNhapWindow();
                loginWin.Show();
                this.Close();
            }
            finally
            {
                btnDangKy.IsEnabled = true;
            }
        }

        private void BtnDangNhap_Click(object sender, RoutedEventArgs e)
        {
            var loginWin = new DangNhapWindow();
            loginWin.Show();
            this.Close();
        }

        private void ShowError(string msg)
        {
            tbError.Text = msg;
            tbError.Visibility = Visibility.Visible;
        }

        private void HideError()
        {
            tbError.Visibility = Visibility.Collapsed;
        }
    }
}
