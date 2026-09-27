using System.Windows;
using System.Windows.Controls;

namespace GUI.Views
{
    public partial class DanhMucView : UserControl
    {
        public DanhMucView()
        {
            InitializeComponent();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.ShowOverlay();

            var addWindow = new ThemDanhMucWindow();
            addWindow.Owner = mainWindow;
            addWindow.ShowDialog();

            mainWindow.HideOverlay();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.ShowOverlay();

            var editWindow = new SuaDanhMucWindow();
            editWindow.Owner = mainWindow;
            editWindow.ShowDialog();

            mainWindow.HideOverlay();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Bạn có chắc chắn muốn xóa danh mục này?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        }

        private void BtnSortItem_Click(object sender, RoutedEventArgs e)
        {
            if (btnSort != null)
            {
                btnSort.IsChecked = false;
            }
        }
    }
}
