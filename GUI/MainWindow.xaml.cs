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
        public MainWindow()
        {
            InitializeComponent();
            MainContent.Content = new GUI.Views.DashboardView();
            if (txtPageTitle != null) txtPageTitle.Text = "Tổng quan";
            SetActiveMenu(BtnDashboard);
        }

        private void SetActiveMenu(Button activeBtn)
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
            BtnAIChat.Style = defaultStyle;
            BtnThongBao.Style = defaultStyle;
            BtnCaiDat.Style = defaultStyle;

            // Set active style for clicked button
            activeBtn.Style = (Style)FindResource("NavItemActiveStyle");
        }

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.DashboardView();
            if (txtPageTitle != null) txtPageTitle.Text = "Tổng quan";
            SetActiveMenu(sender as Button);
        }

        private void TaiKhoan_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.TaiKhoanView();
            if (txtPageTitle != null) txtPageTitle.Text = "Tài khoản";
            SetActiveMenu(sender as Button);
        }

        private void GiaoDich_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.GiaoDichView();
            if (txtPageTitle != null) txtPageTitle.Text = "Giao dịch";
            SetActiveMenu(sender as Button);
        }

        private void ChuyenTien_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.ChuyenTienView();
            if (txtPageTitle != null) txtPageTitle.Text = "Chuyển tiền";
            SetActiveMenu(sender as Button);
        }

        private void DanhMuc_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.DanhMucView();
            if (txtPageTitle != null) txtPageTitle.Text = "Danh mục";
            SetActiveMenu(sender as Button);
        }

        private void NganSach_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.NganSachView();
            if (txtPageTitle != null) txtPageTitle.Text = "Ngân sách";
            SetActiveMenu(sender as Button);
        }

        private void MucTieu_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.MucTieuView();
            if (txtPageTitle != null) txtPageTitle.Text = "Mục tiêu";
            SetActiveMenu(sender as Button);
        }

        private void DinhKy_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.DinhKyView();
            if (txtPageTitle != null) txtPageTitle.Text = "Giao dịch định kỳ";
            SetActiveMenu(sender as Button);
        }

        private void BaoCao_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.BaoCaoView();
            if (txtPageTitle != null) txtPageTitle.Text = "Báo cáo";
            SetActiveMenu(sender as Button);
        }

        private void AIChat_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.AIChatView();
            if (txtPageTitle != null) txtPageTitle.Text = "AI Assistant";
            SetActiveMenu(sender as Button);
        }

        private void ThongBao_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.ThongBaoView();
            if (txtPageTitle != null) txtPageTitle.Text = "Thông báo";
            SetActiveMenu(sender as Button);
        }

        private void CaiDat_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.CaiDatView();
            if (txtPageTitle != null) txtPageTitle.Text = "Cài đặt";
            SetActiveMenu(sender as Button);
        }

        public void ShowOverlay()
        {
            DialogOverlay.Visibility = Visibility.Visible;
        }

        public void HideOverlay()
        {
            DialogOverlay.Visibility = Visibility.Collapsed;
        }
    }
}