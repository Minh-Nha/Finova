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
        }

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.DashboardView();
            if (txtPageTitle != null) txtPageTitle.Text = "Tổng quan";
        }

        private void TaiKhoan_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.TaiKhoanView();
            if (txtPageTitle != null) txtPageTitle.Text = "Tài khoản";
        }

        private void GiaoDich_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.GiaoDichView();
            if (txtPageTitle != null) txtPageTitle.Text = "Giao dịch";
        }

        private void ChuyenTien_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.ChuyenTienView();
            if (txtPageTitle != null) txtPageTitle.Text = "Chuyển tiền";
        }

        private void DanhMuc_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.DanhMucView();
            if (txtPageTitle != null) txtPageTitle.Text = "Danh mục";
        }

        private void NganSach_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.NganSachView();
            if (txtPageTitle != null) txtPageTitle.Text = "Ngân sách";
        }

        private void MucTieu_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.MucTieuView();
            if (txtPageTitle != null) txtPageTitle.Text = "Mục tiêu";
        }

        private void DinhKy_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.DinhKyView();
            if (txtPageTitle != null) txtPageTitle.Text = "Giao dịch định kỳ";
        }

        private void BaoCao_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.BaoCaoView();
            if (txtPageTitle != null) txtPageTitle.Text = "Báo cáo";
        }

        private void AIChat_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.AIChatView();
            if (txtPageTitle != null) txtPageTitle.Text = "AI Assistant";
        }

        private void ThongBao_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.ThongBaoView();
            if (txtPageTitle != null) txtPageTitle.Text = "Thông báo";
        }

        private void CaiDat_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new GUI.Views.CaiDatView();
            if (txtPageTitle != null) txtPageTitle.Text = "Cài đặt";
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