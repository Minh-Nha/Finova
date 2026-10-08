using System.Windows;
using GUI.Helpers;

namespace GUI.Views
{
    public partial class RutTienWindow : Window
    {
        public RutTienWindow()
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
            if (!InputValidationHelper.ValidatePositiveNumber(txtSoTien.Text, "Số tiền rút", out decimal soTien, out string err))
            {
                Controls.CustomMessageBox.ShowWarning(err, "Cảnh báo", this);
                txtSoTien.Focus();
                return;
            }

            Controls.CustomMessageBox.ShowSuccess($"Rút tiền thành công: {soTien:N0} đ!", "Thông báo", this);
            this.Close();
        }
    }
}
