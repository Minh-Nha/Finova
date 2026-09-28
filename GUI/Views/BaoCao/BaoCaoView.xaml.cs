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
            var window = new XuatBaoCaoWindow();
            window.Owner = System.Windows.Window.GetWindow(this);
            window.ShowDialog();
        }
    }
}
