using System.Windows;
using System.Windows.Input;

namespace GUI.Views
{
    public partial class ThemDanhMucWindow : Window
    {
        public ThemDanhMucWindow()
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
