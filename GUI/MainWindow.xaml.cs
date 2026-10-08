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
            SetActiveMenu(BtnDashboard);

            if (DTO.UserSession.CurrentUser != null)
            {
                tbProfileName.Text = DTO.UserSession.CurrentUser.HoTen;
                tbProfileEmail.Text = DTO.UserSession.CurrentUser.Email;
            }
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
            BtnBaoCao.Style = defaultStyle;
            BtnAIChat.Style = defaultStyle;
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

