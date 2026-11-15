using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using BUS;
using BUS.Services;
using DTO;
using GUI.Helpers;

namespace GUI.Views
{
    public partial class CaiDatView : UserControl
    {
        private readonly NguoiDungBUS _nguoiDungBus = new NguoiDungBUS();
        private readonly UserPreferencesBUS _preferencesBus = new UserPreferencesBUS();
        private readonly BaoCaoBUS _baoCaoBus = new BaoCaoBUS();
        private bool _hasLoaded;

        public CaiDatView()
        {
            InitializeComponent();

            // Mặc định chọn tab Hồ sơ
            SwitchTab("HoSo");

            InputValidationHelper.AttachVietnameseName(txtHoTen);
            InputValidationHelper.AttachPhone(txtSoDienThoai);

            txtHoTen.TextChanged += (s, e) => { if (lblErrorHoSo != null) lblErrorHoSo.Visibility = Visibility.Collapsed; };
            txtEmail.TextChanged += (s, e) => { if (lblErrorHoSo != null) lblErrorHoSo.Visibility = Visibility.Collapsed; };
            txtSoDienThoai.TextChanged += (s, e) => { if (lblErrorHoSo != null) lblErrorHoSo.Visibility = Visibility.Collapsed; };

            txtMatKhauHienTai.PasswordChanged += (s, e) => { if (lblErrorBaoMat != null) lblErrorBaoMat.Visibility = Visibility.Collapsed; };
            txtMatKhauMoi.PasswordChanged += (s, e) => { if (lblErrorBaoMat != null) lblErrorBaoMat.Visibility = Visibility.Collapsed; };
            txtXacNhanMatKhauMoi.PasswordChanged += (s, e) => { if (lblErrorBaoMat != null) lblErrorBaoMat.Visibility = Visibility.Collapsed; };

            this.Loaded += CaiDatView_Loaded;
        }

        private void CaiDatView_Loaded(object sender, RoutedEventArgs e)
        {
            if (_hasLoaded) return;
            _hasLoaded = true;
            LoadUserData();
            LoadUserPreferences();
            LoadGroqApiKeyStatus();
        }

        /// <summary>
        /// Nạp thông tin người dùng từ cơ sở dữ liệu và phiên đăng nhập hiện tại
        /// </summary>
        public void LoadUserData()
        {
            NguoiDungDTO? currentUser = UserSession.CurrentUser;

            if (currentUser != null && currentUser.MaNguoiDung > 0)
            {
                // Thử làm mới thông tin từ database
                var dbUser = _nguoiDungBus.LayThongTin(currentUser.MaNguoiDung, out _);
                if (dbUser != null)
                {
                    currentUser = dbUser;
                    UserSession.CurrentUser = dbUser;
                }
            }

            if (currentUser != null)
            {
                string initials = MainWindow.LayChuCaiDau(currentUser.HoTen);

                txtSidebarAvatar.Text = initials;
                txtProfileAvatar.Text = initials;

                txtSidebarName.Text = string.IsNullOrWhiteSpace(currentUser.HoTen) ? "Tài khoản Finova" : currentUser.HoTen;
                txtProfileDisplayName.Text = txtSidebarName.Text;

                txtSidebarEmail.Text = string.IsNullOrWhiteSpace(currentUser.Email) ? "Chưa có email" : currentUser.Email;
                txtProfileJoinDate.Text = $"Tài khoản Finova · Tham gia {currentUser.NgayTao:MM/yyyy}";

                txtHoTen.Text = currentUser.HoTen;
                txtEmail.Text = currentUser.Email;
                txtSoDienThoai.Text = currentUser.SoDienThoai ?? string.Empty;
            }
            else
            {
                txtSidebarAvatar.Text = "FN";
                txtProfileAvatar.Text = "FN";
                txtSidebarName.Text = "Tài khoản Finova";
                txtProfileDisplayName.Text = "Tài khoản Finova";
                txtSidebarEmail.Text = "Chưa đăng nhập";
                txtProfileJoinDate.Text = "Không có thông tin tài khoản";

                txtHoTen.Text = string.Empty;
                txtEmail.Text = string.Empty;
                txtSoDienThoai.Text = string.Empty;
            }
        }

        // Public getters phục vụ kiểm thử và đồng bộ ngoài
        public string CurrentSidebarName => txtSidebarName?.Text ?? string.Empty;
        public string CurrentSidebarEmail => txtSidebarEmail?.Text ?? string.Empty;
        public string CurrentSidebarAvatar => txtSidebarAvatar?.Text ?? string.Empty;
        public string CurrentHoTen => txtHoTen?.Text ?? string.Empty;
        public string CurrentEmail => txtEmail?.Text ?? string.Empty;
        public string CurrentSoDienThoai => txtSoDienThoai?.Text ?? string.Empty;

        /// <summary>
        /// Nạp các tuỳ chọn cá nhân của người dùng
        /// </summary>
        public void LoadUserPreferences()
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0) return;
            var pref = _preferencesBus.GetPreferences(userId);

            chkThongBaoDay.IsChecked = pref.ThongBaoDay;
            chkCanhBaoNganSach.IsChecked = pref.CanhBaoNganSach;
            chkGoiYAI.IsChecked = pref.GoiYTuAI;

        }

        private void LoadGroqApiKeyStatus()
        {
            bool hasApiKey = !string.IsNullOrWhiteSpace(GroqAIService.GetApiKey());
            txtGroqKeyStatus.Text = hasApiKey
                ? "Đã có API key. Nhập key mới bên dưới nếu bạn muốn thay thế."
                : "Chưa có API key. Hãy nhập key để sử dụng các tính năng AI.";
            txtGroqKeyStatus.Foreground = (System.Windows.Media.Brush)FindResource(
                hasApiKey ? "TextSecondaryBrush" : "PrimaryAccentBrush");
        }

        private void BtnSaveHoSo_Click(object sender, RoutedEventArgs e)
        {
            if (lblErrorHoSo != null) lblErrorHoSo.Visibility = Visibility.Collapsed;

            var valName = InputValidationHelper.ValidateVietnameseName(txtHoTen.Text);
            if (!valName.IsValid)
            {
                ShowHoSoError(valName.ErrorMessage);
                txtHoTen.Focus();
                return;
            }

            var valEmail = InputValidationHelper.ValidateEmail(txtEmail.Text);
            if (!valEmail.IsValid)
            {
                ShowHoSoError(valEmail.ErrorMessage);
                txtEmail.Focus();
                return;
            }

            var valPhone = InputValidationHelper.ValidatePhoneNumber(txtSoDienThoai.Text);
            if (!valPhone.IsValid)
            {
                ShowHoSoError(valPhone.ErrorMessage);
                txtSoDienThoai.Focus();
                return;
            }

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                ShowHoSoError("Không tìm thấy phiên đăng nhập người dùng hợp lệ.");
                return;
            }

            bool success = _nguoiDungBus.CapNhatThongTin(
                userId,
                txtHoTen.Text.Trim(),
                txtEmail.Text.Trim(),
                txtSoDienThoai.Text.Trim(),
                out string errorMessage
            );

            if (!success)
            {
                ShowHoSoError(errorMessage);
                return;
            }

            // Cập nhật lại UI sau khi lưu thành công
            LoadUserData();

            // Đồng bộ MainWindow nếu đang mở
            if (Window.GetWindow(this) is MainWindow mainWindow)
            {
                mainWindow.CapNhatThongTinHienThi();
            }

            Controls.CustomMessageBox.ShowSuccess("Cập nhật thông tin cá nhân thành công!", "Thông báo", Window.GetWindow(this));
        }

        private void BtnSaveBaoMat_Click(object sender, RoutedEventArgs e)
        {
            if (lblErrorBaoMat != null) lblErrorBaoMat.Visibility = Visibility.Collapsed;

            string oldPass = txtMatKhauHienTai.Password;
            string newPass = txtMatKhauMoi.Password;
            string confirmPass = txtXacNhanMatKhauMoi.Password;

            if (string.IsNullOrWhiteSpace(oldPass))
            {
                ShowBaoMatError("Vui lòng nhập mật khẩu hiện tại.");
                txtMatKhauHienTai.Focus();
                return;
            }

            var valPass = InputValidationHelper.ValidatePassword(newPass, "Mật khẩu mới", 6);
            if (!valPass.IsValid)
            {
                ShowBaoMatError(valPass.ErrorMessage);
                txtMatKhauMoi.Focus();
                return;
            }

            if (newPass != confirmPass)
            {
                ShowBaoMatError("Xác nhận mật khẩu mới không khớp.");
                txtXacNhanMatKhauMoi.Focus();
                return;
            }

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                ShowBaoMatError("Không tìm thấy phiên đăng nhập người dùng hợp lệ.");
                return;
            }

            bool success = _nguoiDungBus.DoiMatKhau(userId, oldPass, newPass, confirmPass, out string errorMessage);
            if (!success)
            {
                ShowBaoMatError(errorMessage);
                return;
            }

            Controls.CustomMessageBox.ShowSuccess("Đổi mật khẩu tài khoản thành công!", "Thông báo", Window.GetWindow(this));
            txtMatKhauHienTai.Password = string.Empty;
            txtMatKhauMoi.Password = string.Empty;
            txtXacNhanMatKhauMoi.Password = string.Empty;
        }

        private void BtnSaveTuyChon_Click(object sender, RoutedEventArgs e)
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.", "Cảnh báo", Window.GetWindow(this));
                return;
            }

            var pref = _preferencesBus.GetPreferences(userId);
            pref.ThongBaoDay = chkThongBaoDay.IsChecked == true;
            pref.CanhBaoNganSach = chkCanhBaoNganSach.IsChecked == true;
            pref.GoiYTuAI = chkGoiYAI.IsChecked == true;
            pref.DonViTienTe = "VND";

            bool success = _preferencesBus.SavePreferences(pref, out string errorMessage);
            if (!success)
            {
                Controls.CustomMessageBox.ShowError(errorMessage, "Lỗi lưu tuỳ chọn", Window.GetWindow(this));
                return;
            }

            string groqApiKey = txtGroqApiKey.Password.Trim();
            if (!string.IsNullOrWhiteSpace(groqApiKey))
            {
                if (!groqApiKey.StartsWith("gsk_", StringComparison.Ordinal))
                {
                    Controls.CustomMessageBox.ShowWarning(
                        "Groq API key thường bắt đầu bằng 'gsk_'. Vui lòng kiểm tra lại key.",
                        "API key chưa hợp lệ",
                        Window.GetWindow(this));
                    txtGroqApiKey.Focus();
                    return;
                }

                try
                {
                    GroqAIService.SaveApiKey(userId, groqApiKey);
                    txtGroqApiKey.Clear();
                    LoadGroqApiKeyStatus();
                }
                catch (Exception ex)
                {
                    Controls.CustomMessageBox.ShowError(
                        "Không thể lưu Groq API key: " + ex.Message,
                        "Lỗi lưu API key",
                        Window.GetWindow(this));
                    return;
                }
            }

            Controls.CustomMessageBox.ShowSuccess("Lưu cấu hình tuỳ chọn thành công!", "Thông báo", Window.GetWindow(this));
        }

        private async void BtnExportCsv_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                if (userId <= 0)
                {
                    Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.", "Cảnh báo", Window.GetWindow(this));
                    return;
                }
                string fullName = UserSession.CurrentUser?.HoTen ?? "Người dùng Finova";

                var filter = new BaoCaoFilterDTO
                {
                    MaNguoiDung = userId,
                    TuNgay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1),
                    DenNgay = DateTime.Now,
                    LoaiBoLoc = "THANG_NAY"
                };

                var saveDlg = new SaveFileDialog
                {
                    Title = "Xuất dữ liệu giao dịch (.CSV)",
                    Filter = "Tệp CSV (Comma-separated values) (*.csv)|*.csv",
                    FileName = $"Finova_DuLieu_{DateTime.Now:yyyyMMdd_HHmm}.csv"
                };

                if (saveDlg.ShowDialog() == true)
                {
                    btnExportCsv.IsEnabled = false;
                    var options = new BaoCaoExportOptionsDTO
                    {
                        FilePath = saveDlg.FileName,
                        DinhDang = "CSV",
                        TuNgay = filter.TuNgay,
                        DenNgay = filter.DenNgay,
                        TenTaiKhoan = "Tất cả tài khoản",
                        BaoGomTongQuan = true,
                        BaoGomDanhMuc = true,
                        BaoGomGiaoDich = true
                    };

                    await Task.Run(() =>
                    {
                        var data = _baoCaoBus.GetBaoCaoData(userId, filter);
                        _baoCaoBus.ExportToCsv(data, options, fullName);
                    });
                    Controls.CustomMessageBox.ShowSuccess($"Xuất dữ liệu CSV thành công!\nĐường dẫn: {saveDlg.FileName}", "Thông báo", Window.GetWindow(this));
                }
            }
            catch (Exception ex)
            {
                Controls.CustomMessageBox.ShowError("Lỗi khi xuất dữ liệu CSV: " + ex.Message, "Lỗi xuất file", Window.GetWindow(this));
            }
            finally { btnExportCsv.IsEnabled = true; }
        }

        private async void BtnExportPdf_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                if (userId <= 0)
                {
                    Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.", "Cảnh báo", Window.GetWindow(this));
                    return;
                }
                string fullName = UserSession.CurrentUser?.HoTen ?? "Người dùng Finova";

                var filter = new BaoCaoFilterDTO
                {
                    MaNguoiDung = userId,
                    TuNgay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1),
                    DenNgay = DateTime.Now,
                    LoaiBoLoc = "THANG_NAY"
                };

                var saveDlg = new SaveFileDialog
                {
                    Title = "Xuất báo cáo tài chính (.PDF)",
                    Filter = "Tệp Adobe PDF (*.pdf)|*.pdf",
                    FileName = $"Finova_BaoCao_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
                };

                if (saveDlg.ShowDialog() == true)
                {
                    btnExportPdf.IsEnabled = false;
                    var options = new BaoCaoExportOptionsDTO
                    {
                        FilePath = saveDlg.FileName,
                        DinhDang = "PDF",
                        TuNgay = filter.TuNgay,
                        DenNgay = filter.DenNgay,
                        TenTaiKhoan = "Tất cả tài khoản",
                        BaoGomTongQuan = true,
                        BaoGomDanhMuc = true,
                        BaoGomGiaoDich = true
                    };

                    await Task.Run(() =>
                    {
                        var data = _baoCaoBus.GetBaoCaoData(userId, filter);
                        _baoCaoBus.ExportToPdf(data, options, fullName);
                    });
                    Controls.CustomMessageBox.ShowSuccess($"Xuất báo cáo PDF thành công!\nĐường dẫn: {saveDlg.FileName}", "Thông báo", Window.GetWindow(this));
                }
            }
            catch (Exception ex)
            {
                Controls.CustomMessageBox.ShowError("Lỗi khi xuất báo cáo PDF: " + ex.Message, "Lỗi xuất file", Window.GetWindow(this));
            }
            finally { btnExportPdf.IsEnabled = true; }
        }

        private void BtnDoiAvatar_Click(object sender, RoutedEventArgs e)
        {
            Controls.CustomMessageBox.ShowInfo(
                "Ảnh đại diện được tạo tự động từ các chữ cái đầu của họ và tên bạn.\nĐể thay đổi ký tự hiển thị, bạn vui lòng cập nhật lại Họ và tên.",
                "Ảnh đại diện",
                Window.GetWindow(this)
            );
        }

        private void BtnXoaTaiKhoan_Click(object sender, RoutedEventArgs e)
        {
            bool confirm = Controls.CustomMessageBox.ShowConfirm(
                "Hành động này sẽ vô hiệu hóa tài khoản của bạn trên Finova và đăng xuất khỏi ứng dụng ngay lập tức.\nBạn có chắc chắn muốn tiếp tục không?",
                "Xác nhận xóa tài khoản",
                confirmButtonText: "Xóa tài khoản",
                owner: Window.GetWindow(this),
                isDanger: true
            );

            if (!confirm) return;

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                Controls.CustomMessageBox.ShowError("Không tìm thấy thông tin phiên đăng nhập.", "Lỗi", Window.GetWindow(this));
                return;
            }

            bool success = _nguoiDungBus.XoaTaiKhoan(userId, out string errorMessage);
            if (!success)
            {
                Controls.CustomMessageBox.ShowError(errorMessage, "Lỗi xóa tài khoản", Window.GetWindow(this));
                return;
            }

            Controls.CustomMessageBox.ShowSuccess("Tài khoản đã được vô hiệu hóa thành công.", "Thông báo", Window.GetWindow(this));

            var loginWindow = new Views.DangNhapWindow();
            loginWindow.Show();
            Window.GetWindow(this)?.Close();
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

        private void BtnGoiDichVu_Click(object sender, RoutedEventArgs e)
        {
            SwitchTab("GoiDichVu");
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
            GridGoiDichVu.Visibility = Visibility.Collapsed;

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
                case "GoiDichVu":
                    BtnGoiDichVu.Style = (Style)FindResource("SidebarItemActiveStyle");
                    GridGoiDichVu.Visibility = Visibility.Visible;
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
                    UserSession.Logout();
                    var loginWindow = new Views.DangNhapWindow();
                    loginWindow.Show();
                    Window.GetWindow(this)?.Close();
                }
            }
        }
    }
}
