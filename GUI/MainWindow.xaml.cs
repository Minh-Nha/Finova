using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly BUS.ThongBaoBUS _thongBaoBUS = new BUS.ThongBaoBUS();
        private readonly Action<DTO.NguoiDungDTO> _userProfileHandler;
        private readonly EventHandler _notificationHandler;

        public MainWindow()
        {
            InitializeComponent();
            MainContent.Content = new GUI.Views.DashboardView();
            SetActiveMenu(BtnDashboard);

            // Cập nhật thông tin người dùng lên Header
            CapNhatThongTinHienThi();

            // Đăng ký lắng nghe sự kiện thay đổi hồ sơ & thông báo có thể hủy đăng ký tránh memory leak
            _userProfileHandler = (user) => Dispatcher.Invoke(CapNhatThongTinHienThi);
            _notificationHandler = (s, e) => Dispatcher.Invoke(UpdateNotificationBadge);

            BUS.NguoiDungBUS.UserProfileChanged += _userProfileHandler;
            BUS.ThongBaoBUS.NotificationStateChanged += _notificationHandler;
            this.Closed += MainWindow_Closed;

            // Kiểm tra và tự động sinh thông báo khi mở ứng dụng
            int currentUserId = DTO.UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (currentUserId > 0)
            {
                try
                {
                    _thongBaoBUS.KiemTraVaTaoThongBaoTuDong(currentUserId);
                }
                catch { /* Không làm gián đoạn UI nếu DB bận */ }
            }

            UpdateNotificationBadge();
        }

        private void MainWindow_Closed(object? sender, EventArgs e)
        {
            BUS.NguoiDungBUS.UserProfileChanged -= _userProfileHandler;
            BUS.ThongBaoBUS.NotificationStateChanged -= _notificationHandler;
        }

        public void CapNhatThongTinHienThi()
        {
            if (DTO.UserSession.CurrentUser != null)
            {
                tbProfileName.Text = string.IsNullOrWhiteSpace(DTO.UserSession.CurrentUser.HoTen) ? "Người dùng Finova" : DTO.UserSession.CurrentUser.HoTen;
                tbProfileEmail.Text = string.IsNullOrWhiteSpace(DTO.UserSession.CurrentUser.Email) ? "Tài khoản Finova" : DTO.UserSession.CurrentUser.Email;
                if (tbProfileAvatar != null)
                {
                    tbProfileAvatar.Text = LayChuCaiDau(DTO.UserSession.CurrentUser.HoTen);
                }
            }
        }

        public static string LayChuCaiDau(string? hoTen)
        {
            if (string.IsNullOrWhiteSpace(hoTen)) return "FN";
            var parts = hoTen.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1)
            {
                return parts[0].Length >= 2 ? parts[0].Substring(0, 2).ToUpperInvariant() : parts[0].ToUpperInvariant();
            }
            return (parts[0][0].ToString() + parts[^1][0].ToString()).ToUpperInvariant();
        }

        public void UpdateNotificationBadge()
        {
            int currentUserId = DTO.UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (currentUserId <= 0)
            {
                if (badgeSidebarThongBao != null) badgeSidebarThongBao.Visibility = Visibility.Collapsed;
                if (badgeHeaderThongBao != null) badgeHeaderThongBao.Visibility = Visibility.Collapsed;
                return;
            }

            int unreadCount = _thongBaoBUS.GetSoLuongChuaDoc(currentUserId);
            string badgeText = unreadCount > 99 ? "99+" : unreadCount.ToString();

            if (badgeSidebarThongBao != null && txtSidebarBadgeThongBao != null)
            {
                txtSidebarBadgeThongBao.Text = badgeText;
                badgeSidebarThongBao.Visibility = unreadCount > 0 ? Visibility.Visible : Visibility.Collapsed;
            }

            if (badgeHeaderThongBao != null && txtHeaderBadgeThongBao != null)
            {
                txtHeaderBadgeThongBao.Text = badgeText;
                badgeHeaderThongBao.Visibility = unreadCount > 0 ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void SetActiveMenu(Button? activeBtn)
        {
            if (activeBtn == null) return;
            
            // Reset all nav buttons to default style
            var defaultStyle = (Style)FindResource("NavItemStyle");
            BtnDashboard.Style = defaultStyle;
            BtnBaoCao.Style = defaultStyle;
            BtnTaiKhoan.Style = defaultStyle;
            BtnGiaoDich.Style = defaultStyle;
            BtnChuyenTien.Style = defaultStyle;
            BtnDanhMuc.Style = defaultStyle;
            BtnNganSach.Style = defaultStyle;
            BtnMucTieu.Style = defaultStyle;
            BtnDinhKy.Style = defaultStyle;
            BtnBaoCao.Style = defaultStyle;
            BtnAIChat.Style = defaultStyle;
            BtnAIReview.Style = defaultStyle;
            BtnThongBao.Style = defaultStyle;
            BtnCaiDat.Style = defaultStyle;

            // Set active style for clicked button
            activeBtn.Style = (Style)FindResource("NavItemActiveStyle");
        }

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.DashboardView();

            SetActiveMenu(sender as Button);
        }

        private void TaiKhoan_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.TaiKhoanView();

            SetActiveMenu(sender as Button);
        }

        private void GiaoDich_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.GiaoDichView();

            SetActiveMenu(sender as Button);
        }

        private void ChuyenTien_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.ChuyenTienView();

            SetActiveMenu(sender as Button);
        }

        private void DanhMuc_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.DanhMucView();

            SetActiveMenu(sender as Button);
        }

        private void NganSach_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.NganSachView();

            SetActiveMenu(sender as Button);
        }

        private void MucTieu_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.MucTieuView();

            SetActiveMenu(sender as Button);
        }

        private void DinhKy_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.DinhKyView();

            SetActiveMenu(sender as Button);
        }

        private void BaoCao_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.BaoCaoView();

            SetActiveMenu(sender as Button);
        }

        private void AIChat_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.AIChatView();

            SetActiveMenu(sender as Button);
        }

        private void AIReview_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.AIReviewCenterView();
            SetActiveMenu(sender as Button);
        }

        private void ThongBao_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.ThongBaoView();

            SetActiveMenu(sender as Button);
        }

        private void CaiDat_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.CaiDatView();

            SetActiveMenu(sender as Button);
        }

        public void NavigateTo(string viewName)
        {
            switch (viewName)
            {
                case "Dashboard":
                    MainContent.Content = new GUI.Views.DashboardView();
                    SetActiveMenu(BtnDashboard);
                    break;
                case "TaiKhoan":
                    MainContent.Content = new GUI.Views.TaiKhoanView();
                    SetActiveMenu(BtnTaiKhoan);
                    break;
                case "GiaoDich":
                    MainContent.Content = new GUI.Views.GiaoDichView();
                    SetActiveMenu(BtnGiaoDich);
                    break;
                case "ChuyenTien":
                    MainContent.Content = new GUI.Views.ChuyenTienView();
                    SetActiveMenu(BtnChuyenTien);
                    break;
                case "DanhMuc":
                    MainContent.Content = new GUI.Views.DanhMucView();
                    SetActiveMenu(BtnDanhMuc);
                    break;
                case "NganSach":
                    MainContent.Content = new GUI.Views.NganSachView();
                    SetActiveMenu(BtnNganSach);
                    break;
                case "MucTieu":
                    MainContent.Content = new GUI.Views.MucTieuView();
                    SetActiveMenu(BtnMucTieu);
                    break;
                case "DinhKy":
                    MainContent.Content = new GUI.Views.DinhKyView();
                    SetActiveMenu(BtnDinhKy);
                    break;
                case "BaoCao":
                    MainContent.Content = new GUI.Views.BaoCaoView();
                    SetActiveMenu(BtnBaoCao);
                    break;
                case "AIChat":
                    MainContent.Content = new GUI.Views.AIChatView();
                    SetActiveMenu(BtnAIChat);
                    break;
                case "AIReview":
                    MainContent.Content = new GUI.Views.AIReviewCenterView();
                    SetActiveMenu(BtnAIReview);
                    break;
                case "ThongBao":
                    MainContent.Content = new GUI.Views.ThongBaoView();
                    SetActiveMenu(BtnThongBao);
                    break;
                case "CaiDat":
                    MainContent.Content = new GUI.Views.CaiDatView();
                    SetActiveMenu(BtnCaiDat);
                    break;
            }
        }

        public void ShowOverlay()
        {
            DialogOverlay.Visibility = Visibility.Visible;
        }

        public void HideOverlay()
        {
            DialogOverlay.Visibility = Visibility.Collapsed;
        }

        private void BtnDangXuat_Click(object sender, RoutedEventArgs e)
        {
            ThucHienDangXuat();
        }

        public void ThucHienDangXuat()
        {
            // Hiển thị CustomMessageBox xác nhận đăng xuất
            bool confirm = Controls.CustomMessageBox.ShowConfirm(
                "Bạn có chắc chắn muốn đăng xuất không?",
                "Xác nhận đăng xuất",
                confirmButtonText: "Đăng xuất",
                owner: this,
                isDanger: true
            );

            if (!confirm)
            {
                return;
            }

            // 1. Kết thúc phiên đăng nhập, xóa thông tin user hiện tại
            DTO.UserSession.Logout();

            // 2. Mở lại DangNhapWindow
            var loginWindow = new Views.DangNhapWindow();
            loginWindow.Show();

            // 3. Đóng MainWindow hiện tại
            this.Close();
        }
    }
}
