using System.Windows;
using System.Windows.Input;

namespace GUI.Views
{
    public partial class XuatBaoCaoWindow : Window
    {
        public XuatBaoCaoWindow()
        {
            InitializeComponent();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                this.DragMove();
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
