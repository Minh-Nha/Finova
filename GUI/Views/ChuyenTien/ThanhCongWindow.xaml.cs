using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace GUI.Views
{
    public partial class ThanhCongWindow : Window
    {
        public ThanhCongWindow()
        {
            InitializeComponent();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        public void SetSuccessDetails(string amount, string fromName, string fromIcon, string toName, string toIcon, string transId = "")
        {
            if (txtSuccessAmount != null) txtSuccessAmount.Text = amount;
            if (txtSuccessFromName != null) txtSuccessFromName.Text = fromName;
            if (iconSuccessFrom != null) iconSuccessFrom.Kind = NormalizeIconKind(fromIcon);
            if (txtSuccessToName != null) txtSuccessToName.Text = toName;
            if (iconSuccessTo != null) iconSuccessTo.Kind = NormalizeIconKind(toIcon);
            if (txtSuccessTransId != null && !string.IsNullOrWhiteSpace(transId)) txtSuccessTransId.Text = transId;
        }

        private static string NormalizeIconKind(string icon)
        {
            if (string.IsNullOrWhiteSpace(icon)) return "Landmark";
            if (icon.Contains("💵") || icon.Equals("Banknote", StringComparison.OrdinalIgnoreCase)) return "Banknote";
            if (icon.Contains("📱") || icon.Contains("💜") || icon.Equals("Wallet", StringComparison.OrdinalIgnoreCase)) return "Wallet";
            if (icon.Contains("🏦") || icon.Equals("Landmark", StringComparison.OrdinalIgnoreCase)) return "Landmark";
            return icon;
        }

        private void BtnCopy_Click(object sender, RoutedEventArgs e)
        {
            if (txtSuccessTransId != null)
            {
                Clipboard.SetText(txtSuccessTransId.Text);
                if (sender is Button btn)
                {
                    btn.Content = "Đã chép!";
                }
            }
        }

        private void BtnNewTransfer_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
