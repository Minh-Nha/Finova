using System.Windows;
using System.Windows.Input;

namespace GUI.Views
{
    public partial class NapTienMucTieuWindow : Window
    {
        public NapTienMucTieuWindow()
        {
            InitializeComponent();
            Helpers.InputValidationHelper.AttachNumericOnly(txtSoTienNap);

            txtSoTienNap.TextChanged += (s, e) => { if (lblError != null) lblError.Visibility = Visibility.Collapsed; };
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (lblError != null) lblError.Visibility = Visibility.Collapsed;

            var valAmount = Helpers.InputValidationHelper.ValidatePositiveNumber(txtSoTienNap.Text, "Số tiền nạp");
            if (!valAmount.IsValid)
            {
                ShowError(valAmount.ErrorMessage);
                txtSoTienNap.Focus();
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
