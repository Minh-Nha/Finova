using System.Windows;
using System.Windows.Controls;

namespace GUI.Views
{
    public partial class BaoCaoView : UserControl
    {
        public BaoCaoView()
        {
            InitializeComponent();
        }

        private void BtnXuatBaoCao_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.ShowOverlay();
            try
            {
                var window = new XuatBaoCaoWindow();
                window.Owner = mainWindow ?? Window.GetWindow(this);
                window.ShowDialog();
            }
            finally
            {
                mainWindow?.HideOverlay();
            }
        }
    }
}
