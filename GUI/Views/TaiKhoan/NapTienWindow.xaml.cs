using System.Windows;
using GUI.Helpers;

namespace GUI.Views
{
    public partial class NapTienWindow : Window
    {
        public NapTienWindow()
        {
            InitializeComponent();

            // Gắn validation số và clipboard paste
            InputValidationHelper.AttachNumericOnly(txtSoTien);
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            if (!InputValidationHelper.ValidatePositiveNumber(txtSoTien.Text, "Số tiền nạp", out decimal soTien, out string err))
            {
                Controls.CustomMessageBox.ShowWarning(err, "Cảnh báo", this);
                txtSoTien.Focus();
                return;
            }

            Controls.CustomMessageBox.ShowSuccess($"Nạp tiền thành công: {soTien:N0} đ!", "Thông báo", this);
            this.Close();
        }
    }
}
