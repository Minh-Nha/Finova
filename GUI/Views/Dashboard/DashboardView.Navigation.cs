using System.Windows;
using System.Windows.Input;

namespace GUI.Views
{
    public partial class DashboardView
    {
        private MainWindow? GetMainWindow()
        {
            return Window.GetWindow(this) as MainWindow;
        }

        private void btnCategoryDetail_Click(object sender, MouseButtonEventArgs e)
        {
            GetMainWindow()?.NavigateTo("DanhMuc");
        }

        private void btnTransactionsAll_Click(object sender, MouseButtonEventArgs e)
        {
            GetMainWindow()?.NavigateTo("GiaoDich");
        }

        private void btnAIChat_Click(object sender, RoutedEventArgs e)
        {
            GetMainWindow()?.NavigateTo("AIChat");
        }
    }
}
