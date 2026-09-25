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