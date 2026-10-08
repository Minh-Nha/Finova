using System.Windows;
using System.Windows.Controls;

namespace GUI.Views
{
    public partial class CaiDatView : UserControl
    {
        public CaiDatView()
        {
            InitializeComponent();
            // Mặc định chọn tab Hồ sơ
            SwitchTab("HoSo");

            Helpers.InputValidationHelper.AttachVietnameseName(txtHoTen);
            Helpers.InputValidationHelper.AttachPhone(txtSoDienThoai);

            txtHoTen.TextChanged += (s, e) => { if (lblErrorHoSo != null) lblErrorHoSo.Visibility = Visibility.Collapsed; };
            txtEmail.TextChanged += (s, e) => { if (lblErrorHoSo != null) lblErrorHoSo.Visibility = Visibility.Collapsed; };
            txtSoDienThoai.TextChanged += (s, e) => { if (lblErrorHoSo != null) lblErrorHoSo.Visibility = Visibility.Collapsed; };

            txtMatKhauHienTai.PasswordChanged += (s, e) => { if (lblErrorBaoMat != null) lblErrorBaoMat.Visibility = Visibility.Collapsed; };
            txtMatKhauMoi.PasswordChanged += (s, e) => { if (lblErrorBaoMat != null) lblErrorBaoMat.Visibility = Visibility.Collapsed; };
            txtXacNhanMatKhauMoi.PasswordChanged += (s, e) => { if (lblErrorBaoMat != null) lblErrorBaoMat.Visibility = Visibility.Collapsed; };
        }

        private void BtnSaveHoSo_Click(object sender, RoutedEventArgs e)
        {
            if (lblErrorHoSo != null) lblErrorHoSo.Visibility = Visibility.Collapsed;

            var valName = Helpers.InputValidationHelper.ValidateVietnameseName(txtHoTen.Text);
            if (!valName.IsValid)
            {
                ShowHoSoError(valName.ErrorMessage);
                txtHoTen.Focus();
                return;
            }

            var valEmail = Helpers.InputValidationHelper.ValidateEmail(txtEmail.Text);
            if (!valEmail.IsValid)
            {
                ShowHoSoError(valEmail.ErrorMessage);
                txtEmail.Focus();
                return;
            }

            var valPhone = Helpers.InputValidationHelper.ValidatePhoneNumber(txtSoDienThoai.Text);
            if (!valPhone.IsValid)
            {
                ShowHoSoError(valPhone.ErrorMessage);
                txtSoDienThoai.Focus();
                return;
            }

            Controls.CustomMessageBox.ShowSuccess("Cập nhật thông tin cá nhân thành công!", "Thông báo", Window.GetWindow(this));
        }

        private void BtnSaveBaoMat_Click(object sender, RoutedEventArgs e)
        {
            if (lblErrorBaoMat != null) lblErrorBaoMat.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(txtMatKhauHienTai.Password))
            {
                ShowBaoMatError("Vui lòng nhập mật khẩu hiện tại.");
                txtMatKhauHienTai.Focus();
                return;
            }

            var valPass = Helpers.InputValidationHelper.ValidatePassword(txtMatKhauMoi.Password);
            if (!valPass.IsValid)
            {
                ShowBaoMatError(valPass.ErrorMessage);
                txtMatKhauMoi.Focus();
                return;
            }

            if (txtMatKhauMoi.Password != txtXacNhanMatKhauMoi.Password)
            {
                ShowBaoMatError("Xác nhận mật khẩu mới không khớp.");
                txtXacNhanMatKhauMoi.Focus();
                return;
            }

            Controls.CustomMessageBox.ShowSuccess("Đổi mật khẩu thành công!", "Thông báo", Window.GetWindow(this));
            txtMatKhauHienTai.Password = "";
            txtMatKhauMoi.Password = "";
            txtXacNhanMatKhauMoi.Password = "";
        }

        private void ShowHoSoError(string message)
        {
            if (lblErrorHoSo != null)
            {
                lblErrorHoSo.Text = message;
                lblErrorHoSo.Visibility = Visibility.Visible;
            }
        }

        private void ShowBaoMatError(string message)
        {
            if (lblErrorBaoMat != null)
            {
                lblErrorBaoMat.Text = message;
                lblErrorBaoMat.Visibility = Visibility.Visible;
            }
        }

        private void BtnHoSo_Click(object sender, RoutedEventArgs e)
        {
            SwitchTab("HoSo");
        }

        private void BtnBaoMat_Click(object sender, RoutedEventArgs e)
        {
            SwitchTab("BaoMat");
        }

        private void BtnTuyChon_Click(object sender, RoutedEventArgs e)
        {
            SwitchTab("TuyChon");
        }

        private void SwitchTab(string tabName)
        {
            // Reset active styles
            BtnHoSo.Style = (Style)FindResource("SidebarItemStyle");
            BtnBaoMat.Style = (Style)FindResource("SidebarItemStyle");
            BtnTuyChon.Style = (Style)FindResource("SidebarItemStyle");
            BtnGoiDichVu.Style = (Style)FindResource("SidebarItemStyle");

            // Hide all content grids
            GridHoSo.Visibility = Visibility.Collapsed;
            GridBaoMat.Visibility = Visibility.Collapsed;
            GridTuyChon.Visibility = Visibility.Collapsed;

            // Activate selected tab
            switch (tabName)
            {
                case "HoSo":
                    BtnHoSo.Style = (Style)FindResource("SidebarItemActiveStyle");
                    GridHoSo.Visibility = Visibility.Visible;
                    break;
                case "BaoMat":
                    BtnBaoMat.Style = (Style)FindResource("SidebarItemActiveStyle");
                    GridBaoMat.Visibility = Visibility.Visible;
                    break;
                case "TuyChon":
                    BtnTuyChon.Style = (Style)FindResource("SidebarItemActiveStyle");
                    GridTuyChon.Visibility = Visibility.Visible;
                    break;
            }
        }

        private void BtnDangXuatCaiDat_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MainWindow mainWindow)
            {
                mainWindow.ThucHienDangXuat();
            }
            else
            {
                bool confirm = Controls.CustomMessageBox.ShowConfirm(
                    "Bạn có chắc chắn muốn đăng xuất không?",
                    "Xác nhận đăng xuất",
                    confirmButtonText: "Đăng xuất",
                    owner: Window.GetWindow(this),
                    isDanger: true
                );

                if (confirm)
                {
                    DTO.UserSession.Logout();
                    var loginWindow = new Views.DangNhapWindow();
                    loginWindow.Show();
                    Window.GetWindow(this)?.Close();
                }
            }
        }
    }
}
