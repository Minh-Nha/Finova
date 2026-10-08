using System.Windows;

namespace GUI.Views
{
    public partial class DashboardView
    {
        private void btnQuickChuyenTien_Click(object sender, RoutedEventArgs e)
        {
            GetMainWindow()?.NavigateTo("ChuyenTien");
        }

        private void btnQuickTaiKhoan_Click(object sender, RoutedEventArgs e)
        {
            GetMainWindow()?.NavigateTo("TaiKhoan");
        }

        private void btnQuickMucTieu_Click(object sender, RoutedEventArgs e)
        {
            GetMainWindow()?.NavigateTo("MucTieu");
        }

        private void btnQuickDinhKy_Click(object sender, RoutedEventArgs e)
        {
            GetMainWindow()?.NavigateTo("DinhKy");
        }
    }
}
