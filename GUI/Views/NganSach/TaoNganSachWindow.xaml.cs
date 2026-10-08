using System.Windows;
using System.Windows.Input;

namespace GUI.Views
{
    public partial class TaoNganSachWindow : Window
    {
        public TaoNganSachWindow()
        {
            InitializeComponent();
            Helpers.InputValidationHelper.AttachNumericOnly(txtHanMuc);
            Helpers.InputValidationHelper.AttachNumericOnly(txtDaChiTieu);

            txtTenNganSach.TextChanged += (s, e) => { if (lblError != null) lblError.Visibility = Visibility.Collapsed; };
            txtHanMuc.TextChanged += (s, e) => { if (lblError != null) lblError.Visibility = Visibility.Collapsed; };
            txtDaChiTieu.TextChanged += (s, e) => { if (lblError != null) lblError.Visibility = Visibility.Collapsed; };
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

            var valName = Helpers.InputValidationHelper.ValidateRequiredText(txtTenNganSach.Text, "Tên ngân sách");
            if (!valName.IsValid)
            {
                ShowError(valName.ErrorMessage);
                txtTenNganSach.Focus();
                return;
            }

            var valLimit = Helpers.InputValidationHelper.ValidatePositiveNumber(txtHanMuc.Text, "Hạn mức");
            if (!valLimit.IsValid)
            {
                ShowError(valLimit.ErrorMessage);
                txtHanMuc.Focus();
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtDaChiTieu.Text))
            {
                var valSpent = Helpers.InputValidationHelper.ValidateNonNegativeNumber(txtDaChiTieu.Text, "Số tiền đã chi tiêu");
                if (!valSpent.IsValid)
                {
                    ShowError(valSpent.ErrorMessage);
                    txtDaChiTieu.Focus();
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
