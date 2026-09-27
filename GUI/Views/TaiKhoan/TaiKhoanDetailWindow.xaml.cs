using System.Windows;

namespace GUI.Views
{
    public partial class TaiKhoanDetailWindow : Window
    {
        public TaiKhoanDetailWindow()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
