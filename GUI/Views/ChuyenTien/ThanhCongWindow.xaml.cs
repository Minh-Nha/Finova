using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace GUI.Views
{
    /// <summary>
    /// Modal thông báo chuyển tiền nội bộ thành công:
    /// Hiển thị mã giao dịch, số tiền, tài khoản nguồn/đích và hỗ trợ sao chép mã giao dịch vào clipboard.
    /// </summary>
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

        /// <summary>
        /// Nạp thông tin kết quả chuyển tiền thành công vào giao diện modal.
        /// </summary>
        public void SetSuccessDetails(string amount, string fromName, string fromIcon, string toName, string toIcon, string transId = "")
        {
            if (txtSuccessAmount != null) txtSuccessAmount.Text = amount;
            if (txtSuccessFromName != null) txtSuccessFromName.Text = fromName;
            if (iconSuccessFrom != null) iconSuccessFrom.Kind = XacNhanChuyenTienWindow.NormalizeIconKind(fromIcon);
            if (txtSuccessToName != null) txtSuccessToName.Text = toName;
            if (iconSuccessTo != null) iconSuccessTo.Kind = XacNhanChuyenTienWindow.NormalizeIconKind(toIcon);
            if (txtSuccessTransId != null && !string.IsNullOrWhiteSpace(transId)) txtSuccessTransId.Text = transId;
        }

        /// <summary>
        /// Sao chép mã giao dịch vào Clipboard của hệ thống.
        /// </summary>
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
