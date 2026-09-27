using System.Windows.Controls;

namespace GUI.Views
{
    public partial class ChuyenTienView : UserControl
    {
        public ChuyenTienView()
        {
            InitializeComponent();
        }

        private void BtnXacNhan_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)System.Windows.Window.GetWindow(this);
            mainWindow.ShowOverlay();

            var confirmWindow = new XacNhanChuyenTienWindow();
            confirmWindow.Owner = mainWindow;
            if (confirmWindow.ShowDialog() == true)
            {
                var successWindow = new ThanhCongWindow();
                successWindow.Owner = mainWindow;
                successWindow.ShowDialog();
            }

            mainWindow.HideOverlay();
        }
    }
}
