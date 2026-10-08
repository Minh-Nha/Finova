using System.Windows;
using System.Windows.Controls;

namespace GUI.Views
{
    public partial class NganSachView : UserControl
    {
        public NganSachView()
        {
            InitializeComponent();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.ShowOverlay();

            var taoWindow = new TaoNganSachWindow();
            taoWindow.Owner = mainWindow;
            taoWindow.ShowDialog();

            mainWindow.HideOverlay();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.ShowOverlay();

            var suaWindow = new SuaNganSachWindow();
            suaWindow.Owner = mainWindow;
            suaWindow.ShowDialog();

            mainWindow.HideOverlay();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            bool confirmed = Controls.CustomMessageBox.ShowConfirm(
                "Bạn có chắc chắn muốn xóa ngân sách này không? Hành động này không thể hoàn tác.",
                "Xác nhận xóa",
                "Xóa ngân sách",
                mainWindow);

            if (confirmed)
            {
                Controls.CustomMessageBox.ShowSuccess("Đã xóa ngân sách thành công!", "Thông báo", mainWindow);
            }
        }
    }
}
