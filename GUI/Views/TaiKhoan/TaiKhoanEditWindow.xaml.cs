using System.Windows;

namespace GUI.Views
{
    public partial class TaiKhoanEditWindow : Window
    {
        public TaiKhoanEditWindow()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Cập nhật thông tin tài khoản thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }
    }
}
