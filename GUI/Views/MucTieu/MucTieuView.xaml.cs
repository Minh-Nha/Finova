using System.Windows;
using System.Windows.Controls;

namespace GUI.Views
{
    public partial class MucTieuView : UserControl
    {
        public MucTieuView()
        {
            InitializeComponent();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.ShowOverlay();

            var taoWindow = new TaoMucTieuWindow();
            taoWindow.Owner = mainWindow;
            taoWindow.ShowDialog();

            mainWindow.HideOverlay();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.ShowOverlay();

            var suaWindow = new SuaMucTieuWindow();
            suaWindow.Owner = mainWindow;
            suaWindow.ShowDialog();

            mainWindow.HideOverlay();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.ShowOverlay();

            var xoaWindow = new XoaMucTieuWindow();
            xoaWindow.Owner = mainWindow;
            xoaWindow.ShowDialog();

            mainWindow.HideOverlay();
        }

        private void BtnNapTien_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.ShowOverlay();

            var napTienWindow = new NapTienMucTieuWindow();
            napTienWindow.Owner = mainWindow;
            napTienWindow.ShowDialog();

            mainWindow.HideOverlay();
        }

        private void BtnToggleHistory_Click(object sender, RoutedEventArgs e)
        {
            if (HistoryPanel.Visibility == Visibility.Visible)
            {
                HistoryPanel.Visibility = Visibility.Collapsed;
                ToggleIcon.Text = "∨";
            }
            else
            {
                HistoryPanel.Visibility = Visibility.Visible;
                ToggleIcon.Text = "∧";
            }
        }
    }
}
