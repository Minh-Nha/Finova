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
            if (txtSuccessFromIcon != null) txtSuccessFromIcon.Text = fromIcon;
            if (txtSuccessToName != null) txtSuccessToName.Text = toName;
            if (txtSuccessToIcon != null) txtSuccessToIcon.Text = toIcon;
            if (txtSuccessTransId != null && !string.IsNullOrWhiteSpace(transId)) txtSuccessTransId.Text = transId;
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
