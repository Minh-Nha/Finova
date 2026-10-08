using System.Windows;
using System.Windows.Input;

namespace GUI.Views
{
    public partial class TaoDinhKyWindow : Window
    {
        public TaoDinhKyWindow()
        {
            InitializeComponent();
            Helpers.InputValidationHelper.AttachNumericOnly(txtSoTien);

            txtTenGiaoDich.TextChanged += (s, e) => { if (lblError != null) lblError.Visibility = Visibility.Collapsed; };
            txtSoTien.TextChanged += (s, e) => { if (lblError != null) lblError.Visibility = Visibility.Collapsed; };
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
            if (lblError != null) lblError.Visibility = Visibility.Collapsed;

            var valName = Helpers.InputValidationHelper.ValidateRequiredText(txtTenGiaoDich.Text, "Tên giao dịch");
            if (!valName.IsValid)
            {
                ShowError(valName.ErrorMessage);
                txtTenGiaoDich.Focus();
                return;
            }

            var valAmount = Helpers.InputValidationHelper.ValidatePositiveNumber(txtSoTien.Text, "Số tiền");
            if (!valAmount.IsValid)
            {
                ShowError(valAmount.ErrorMessage);
                txtSoTien.Focus();
                return;
            }

            this.DialogResult = true;
            this.Close();
        }

        private void ShowError(string message)
        {
            if (lblError != null)
            {
                lblError.Text = message;
                lblError.Visibility = Visibility.Visible;
            }
        }
    }
}
