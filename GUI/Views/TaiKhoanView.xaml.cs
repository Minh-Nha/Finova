using System.Windows;
using System.Windows.Controls;

namespace GUI.Views
{
    public partial class TaiKhoanView : UserControl
    {
        public TaiKhoanView()
        {
            InitializeComponent();
        }

        private void btnNapTien_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.ShowOverlay();
            NapTienWindow napTienWindow = new NapTienWindow();
            napTienWindow.Owner = mainWindow;
            napTienWindow.ShowDialog();
            mainWindow?.HideOverlay();
        }

        private void btnRutTien_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.ShowOverlay();
            RutTienWindow rutTienWindow = new RutTienWindow();
            rutTienWindow.Owner = mainWindow;
            rutTienWindow.ShowDialog();
            mainWindow?.HideOverlay();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.ShowOverlay();
            TaiKhoanAddWindow addWin = new TaiKhoanAddWindow();
            addWin.Owner = mainWindow;
            addWin.ShowDialog();
            mainWindow?.HideOverlay();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.ShowOverlay();
            TaiKhoanEditWindow editWin = new TaiKhoanEditWindow();
            editWin.Owner = mainWindow;
            editWin.ShowDialog();
            mainWindow?.HideOverlay();
        }

        private void btnDetail_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.ShowOverlay();
            TaiKhoanDetailWindow detailWin = new TaiKhoanDetailWindow();
            detailWin.Owner = mainWindow;
            detailWin.ShowDialog();
            mainWindow?.HideOverlay();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.ShowOverlay();
            MessageBoxResult result = MessageBox.Show(mainWindow ?? Window.GetWindow(this), "Bạn có chắc chắn muốn xóa tài khoản này không? Toàn bộ giao dịch liên quan sẽ bị xóa theo.", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                MessageBox.Show(mainWindow ?? Window.GetWindow(this), "Đã xóa tài khoản thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            mainWindow?.HideOverlay();
        }
    }
}
