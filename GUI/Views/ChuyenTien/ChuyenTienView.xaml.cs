using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace GUI.Views
{
    public partial class ChuyenTienView : UserControl
    {
        public ChuyenTienView()
        {
            InitializeComponent();
            Helpers.InputValidationHelper.AttachNumericOnly(txtSoTien);

            txtSoTien.TextChanged += (s, e) => { 
                if (lblError != null) lblError.Visibility = Visibility.Collapsed; 
            };
            txtNoiDung.TextChanged += (s, e) => { 
                if (lblError != null) lblError.Visibility = Visibility.Collapsed; 
            };

            if (dpNgayChuyen != null)
            {
                dpNgayChuyen.SelectedDate = DateTime.Today;
            }

            this.Loaded += (s, e) => UpdatePreview();
        }

        private (string Name, string Icon, long Balance) GetSourceAccount()
        {
            if (rbFromVcb?.IsChecked == true) return ("Vietcombank", "🏦", 38520000);
            if (rbFromMomo?.IsChecked == true) return ("Ví MoMo", "💜", 1850000);
            if (rbFromTpb?.IsChecked == true) return ("TPBank", "🏧", 2450000);
            return ("Ví MoMo", "💜", 1850000);
        }

        private (string Name, string Icon, long Balance) GetDestinationAccount()
        {
            if (rbToVcb?.IsChecked == true) return ("Vietcombank", "🏦", 38520000);
            if (rbToMomo?.IsChecked == true) return ("Ví MoMo", "💜", 1850000);
            if (rbToTpb?.IsChecked == true) return ("TPBank", "🏧", 2450000);
            return ("Vietcombank", "🏦", 38520000);
        }

        private void Account_SelectionChanged(object sender, RoutedEventArgs e)
        {
            UpdatePreview();
        }

        private void UpdatePreview()
        {
            if (lblPreviewFromName == null || lblPreviewToName == null) return;

            var from = GetSourceAccount();
            var to = GetDestinationAccount();

            if (lblPreviewFromIcon != null) lblPreviewFromIcon.Text = from.Icon;
            lblPreviewFromName.Text = from.Name;
            if (lblPreviewFromBal != null) lblPreviewFromBal.Text = $"{from.Balance / 1000000.0:0.##}M";

            if (lblPreviewToIcon != null) lblPreviewToIcon.Text = to.Icon;
            lblPreviewToName.Text = to.Name;
            if (lblPreviewToBal != null) lblPreviewToBal.Text = $"{to.Balance / 1000000.0:0.##}M";

            if (from.Name == to.Name)
            {
                ShowError("Cảnh báo: Tài khoản nguồn và tài khoản đích đang trùng nhau!");
            }
            else if (lblError != null && lblError.Visibility == Visibility.Visible && lblError.Text.Contains("trùng"))
            {
                lblError.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnQuickAmount_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                string tag = btn.Tag.ToString() ?? "";
                if (tag == "ALL")
                {
                    long balance = GetSourceAccount().Balance;
                    txtSoTien.Text = balance.ToString("N0", new CultureInfo("vi-VN"));
                }
                else if (long.TryParse(tag, out long val))
                {
                    txtSoTien.Text = val.ToString("N0", new CultureInfo("vi-VN"));
                }
            }
        }

        private void BtnContentTag_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                txtNoiDung.Text = btn.Tag?.ToString() ?? btn.Content?.ToString() ?? "";
            }
        }

        private void BtnXacNhan_Click(object sender, RoutedEventArgs e)
        {
            if (lblError != null) lblError.Visibility = Visibility.Collapsed;

            var fromAcc = GetSourceAccount();
            var toAcc = GetDestinationAccount();

            // Validate source != destination
            if (fromAcc.Name == toAcc.Name)
            {
                ShowError("Tài khoản nguồn và tài khoản đích không được trùng nhau.");
                return;
            }

            // Validate amount
            var valAmount = Helpers.InputValidationHelper.ValidatePositiveNumber(txtSoTien.Text, "Số tiền chuyển");
            if (!valAmount.IsValid)
            {
                ShowError(valAmount.ErrorMessage);
                txtSoTien.Focus();
                return;
            }

            // Validate balance
            string rawAmount = txtSoTien.Text.Replace(",", "").Replace(".", "").Trim();
            if (long.TryParse(rawAmount, out long amountNum))
            {
                if (amountNum > fromAcc.Balance)
                {
                    ShowError($"Số dư khả dụng của {fromAcc.Name} không đủ để chuyển {amountNum:N0} ₫ (Khả dụng: {fromAcc.Balance:N0} ₫).");
                    txtSoTien.Focus();
                    return;
                }
            }

            // Validate content
            var valContent = Helpers.InputValidationHelper.ValidateRequiredText(txtNoiDung.Text, "Nội dung chuyển tiền");
            if (!valContent.IsValid)
            {
                ShowError(valContent.ErrorMessage);
                txtNoiDung.Focus();
                return;
            }

            var mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow?.ShowOverlay();

            var confirmWindow = new XacNhanChuyenTienWindow();
            confirmWindow.Owner = mainWindow;

            string formattedAmount = amountNum.ToString("N0", new CultureInfo("vi-VN"));
            string transDate = dpNgayChuyen.SelectedDate?.ToString("dd/MM/yyyy") ?? DateTime.Today.ToString("dd/MM/yyyy");
            bool isRecurring = tglDinhKy.IsChecked == true;
            long sourceRemaining = fromAcc.Balance - amountNum;
            long destAfter = toAcc.Balance + amountNum;

            confirmWindow.SetTransferDetails(
                formattedAmount,
                fromAcc.Name,
                fromAcc.Icon,
                $"Số dư sau: {sourceRemaining:N0} đ",
                toAcc.Name,
                toAcc.Icon,
                $"Sau: {destAfter:N0} đ",
                txtNoiDung.Text.Trim(),
                transDate,
                isRecurring
            );

            if (confirmWindow.ShowDialog() == true)
            {
                var successWindow = new ThanhCongWindow();
                successWindow.Owner = mainWindow;
                string transId = "TX" + DateTime.Now.ToString("yyMMddHHmmss");
                successWindow.SetSuccessDetails(
                    formattedAmount,
                    fromAcc.Name,
                    fromAcc.Icon,
                    toAcc.Name,
                    toAcc.Icon,
                    transId
                );
                successWindow.ShowDialog();

                // Reset inputs for clean state
                txtSoTien.Text = "0";
                txtNoiDung.Text = "";
            }

            mainWindow?.HideOverlay();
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
