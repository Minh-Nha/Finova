using System.Windows;
using System.Windows.Input;

namespace GUI.Views
{
    public partial class SuaMucTieuWindow : Window
    {
        public SuaMucTieuWindow()
        {
            InitializeComponent();
            Helpers.InputValidationHelper.AttachNumericOnly(txtSoTienMucTieu);
            Helpers.InputValidationHelper.AttachNumericOnly(txtDaTietKiem);
            Helpers.InputValidationHelper.AttachNumericOnly(txtDuKienNap);

            txtTenMucTieu.TextChanged += (s, e) => { if (lblError != null) lblError.Visibility = Visibility.Collapsed; };
            txtSoTienMucTieu.TextChanged += (s, e) => { if (lblError != null) lblError.Visibility = Visibility.Collapsed; };
            txtDaTietKiem.TextChanged += (s, e) => { if (lblError != null) lblError.Visibility = Visibility.Collapsed; };
            txtDuKienNap.TextChanged += (s, e) => { if (lblError != null) lblError.Visibility = Visibility.Collapsed; };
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

            var valName = Helpers.InputValidationHelper.ValidateRequiredText(txtTenMucTieu.Text, "Tên mục tiêu");
            if (!valName.IsValid)
            {
                ShowError(valName.ErrorMessage);
                txtTenMucTieu.Focus();
                return;
            }

            var valTarget = Helpers.InputValidationHelper.ValidatePositiveNumber(txtSoTienMucTieu.Text, "Số tiền mục tiêu");
            if (!valTarget.IsValid)
            {
                ShowError(valTarget.ErrorMessage);
                txtSoTienMucTieu.Focus();
                return;
            }

            decimal targetAmount = decimal.Parse(txtSoTienMucTieu.Text);

            if (!string.IsNullOrWhiteSpace(txtDaTietKiem.Text))
            {
                var valSaved = Helpers.InputValidationHelper.ValidateNonNegativeNumber(txtDaTietKiem.Text, "Số tiền đã tiết kiệm");
                if (!valSaved.IsValid)
                {
                    ShowError(valSaved.ErrorMessage);
                    txtDaTietKiem.Focus();
                    return;
                }

                decimal savedAmount = decimal.Parse(txtDaTietKiem.Text);
                if (savedAmount > targetAmount)
                {
                    ShowError("Số tiền đã tiết kiệm không được vượt quá số tiền mục tiêu.");
                    txtDaTietKiem.Focus();
                    return;
                }
            }

            if (!string.IsNullOrWhiteSpace(txtDuKienNap.Text))
            {
                var valMonthly = Helpers.InputValidationHelper.ValidateNonNegativeNumber(txtDuKienNap.Text, "Số tiền dự kiến nạp");
                if (!valMonthly.IsValid)
                {
                    ShowError(valMonthly.ErrorMessage);
                    txtDuKienNap.Focus();
                    return;
                }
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
