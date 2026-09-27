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
            var mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.ShowOverlay();

            var xoaWindow = new XoaDinhKyWindow();
            xoaWindow.Owner = mainWindow;
            xoaWindow.ShowDialog();

            mainWindow.HideOverlay();
        }
    }
}
