using System.Windows;
using GUI.Helpers;

namespace GUI.Views
{
    public partial class TaiKhoanEditWindow : Window
    {
        public TaiKhoanEditWindow()
        {
            InitializeComponent();

            // Gắn realtime validation & paste handling
            InputValidationHelper.AttachNumericOnly(txtSoTaiKhoan, 20);
            InputValidationHelper.AttachNumericOnly(txtSoDu);
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Kiểm tra tên tài khoản
            if (!InputValidationHelper.ValidateRequiredText(txtTenTaiKhoan.Text, "Tên tài khoản", out string errTen))
            {
                Controls.CustomMessageBox.ShowWarning(errTen, "Cảnh báo", this);
                txtTenTaiKhoan.Focus();
                return;
            }

            // Kiểm tra số dư (nếu có nhập thì phải >= 0)
            if (!string.IsNullOrWhiteSpace(txtSoDu.Text) &&
                !InputValidationHelper.ValidateNonNegativeNumber(txtSoDu.Text, "Số dư", out _, out string errSoDu))
            {
                Controls.CustomMessageBox.ShowWarning(errSoDu, "Cảnh báo", this);
                txtSoDu.Focus();
                return;
            }

            Controls.CustomMessageBox.ShowSuccess("Cập nhật thông tin tài khoản thành công!", "Thông báo", this);
            this.Close();
        }
    }
}
