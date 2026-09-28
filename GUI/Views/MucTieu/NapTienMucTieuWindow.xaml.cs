using System.Windows;
using System.Windows.Input;

namespace GUI.Views
{
    public partial class NapTienMucTieuWindow : Window
    {
        public NapTienMucTieuWindow()
        {
            InitializeComponent();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
