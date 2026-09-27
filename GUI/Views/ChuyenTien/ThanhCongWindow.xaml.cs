using System.Windows;
using System.Windows.Input;

namespace GUI.Views
{
    public partial class ThanhCongWindow : Window
    {
        public ThanhCongWindow()
        {
            InitializeComponent();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private void BtnNewTransfer_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
