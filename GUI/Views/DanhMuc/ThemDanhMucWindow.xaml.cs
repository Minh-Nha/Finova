using System.Windows;
using System.Windows.Input;
using GUI.Helpers;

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

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!InputValidationHelper.ValidateRequiredText(txtTenDanhMuc.Text, "Tên danh mục", out string err))
            {
                Controls.CustomMessageBox.ShowWarning(err, "Cảnh báo", this);
                txtTenDanhMuc.Focus();
                return;
            }

            Controls.CustomMessageBox.ShowSuccess("Thêm danh mục mới thành công!", "Thông báo", this);
            this.Close();
        }
    }
}
