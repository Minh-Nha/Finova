using System.Windows;
using System.Windows.Controls;

namespace GUI.Views
{
    public partial class DinhKyView : UserControl
    {
        public DinhKyView()
        {
            InitializeComponent();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.ShowOverlay();

            var taoWindow = new TaoDinhKyWindow();
            taoWindow.Owner = mainWindow;
            taoWindow.ShowDialog();

            mainWindow.HideOverlay();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.ShowOverlay();

            var suaWindow = new SuaDinhKyWindow();
            suaWindow.Owner = mainWindow;
            suaWindow.ShowDialog();

            mainWindow.HideOverlay();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            bool confirmed = Controls.CustomMessageBox.ShowConfirm(
                "Bạn có chắc chắn muốn xóa giao dịch định kỳ này không? Hành động này không thể hoàn tác.",
                "Xác nhận xóa",
                "Xóa định kỳ",
                mainWindow);

            if (confirmed)
            {
                Controls.CustomMessageBox.ShowSuccess("Đã xóa giao dịch định kỳ thành công!", "Thông báo", mainWindow);
            }
        }
    }
}
