using System.Windows;
using System.Windows.Input;

namespace GUI.Views
{
    public partial class XoaNganSachWindow : Window
    {
        public XoaNganSachWindow()
        {
            InitializeComponent();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
