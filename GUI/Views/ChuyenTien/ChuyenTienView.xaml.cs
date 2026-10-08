using System.Windows.Controls;

namespace GUI.Views
{
    public partial class ChuyenTienView : UserControl
    {
        public ChuyenTienView()
        {
            InitializeComponent();
            Helpers.InputValidationHelper.AttachNumericOnly(txtSoTien);

            txtSoTien.TextChanged += (s, e) => { if (lblError != null) lblError.Visibility = System.Windows.Visibility.Collapsed; };
            txtNoiDung.TextChanged += (s, e) => { if (lblError != null) lblError.Visibility = System.Windows.Visibility.Collapsed; };
        }

        private void BtnXacNhan_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            if (lblError != null) lblError.Visibility = System.Windows.Visibility.Collapsed;

            var valAmount = Helpers.InputValidationHelper.ValidatePositiveNumber(txtSoTien.Text, "Số tiền chuyển");
            if (!valAmount.IsValid)
            {
                ShowError(valAmount.ErrorMessage);
                txtSoTien.Focus();
                return;
            }

            var valContent = Helpers.InputValidationHelper.ValidateRequiredText(txtNoiDung.Text, "Nội dung chuyển tiền");
            if (!valContent.IsValid)
            {
                ShowError(valContent.ErrorMessage);
                txtNoiDung.Focus();
                return;
            }

            var mainWindow = (MainWindow)System.Windows.Window.GetWindow(this);
            mainWindow.ShowOverlay();

            var confirmWindow = new XacNhanChuyenTienWindow();
            confirmWindow.Owner = mainWindow;
            if (confirmWindow.ShowDialog() == true)
            {
                var successWindow = new ThanhCongWindow();
                successWindow.Owner = mainWindow;
                successWindow.ShowDialog();
            }

            mainWindow.HideOverlay();
        }

        private void ShowError(string message)
        {
            if (lblError != null)
            {
                lblError.Text = message;
                lblError.Visibility = System.Windows.Visibility.Visible;
            }
        }
    }
}
