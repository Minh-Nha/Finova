using System;
using System.Windows;
using System.Windows.Input;
using DTO;

namespace GUI.Views
{
    /// <summary>
    /// Modal xác nhận giao dịch chuyển tiền nội bộ:
    /// Hiển thị thông tin chi tiết trước khi thực hiện chuyển tiền (nguồn, đích, số tiền, biến động số dư, ghi chú, ngày chuyển)
    /// và thực thi chuyển tiền thông qua ChuyenTienBUS.
    /// </summary>
    public partial class XacNhanChuyenTienWindow : Window
    {
        public ChuyenTienDTO? TransferData { get; set; }
        public long CreatedTransferId { get; private set; }
        private bool _isProcessing;

        public XacNhanChuyenTienWindow()
        {
            InitializeComponent();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        /// <summary>
        /// Nạp các dữ liệu chi tiết của lệnh chuyển tiền vào giao diện modal xác nhận.
        /// </summary>
        public void SetTransferDetails(
            string amount,
            string fromName,
            string fromIcon,
            string fromBal,
            string toName,
            string toIcon,
            string toBal,
            string note,
            string date,
            bool isRecurring,
            ChuyenTienDTO? transferDto = null)
        {
            TransferData = transferDto;

            if (txtConfirmAmount != null) txtConfirmAmount.Text = amount;
            if (txtConfirmFromName != null) txtConfirmFromName.Text = fromName;
            if (iconConfirmFrom != null) iconConfirmFrom.Kind = NormalizeIconKind(fromIcon);
            if (txtConfirmFromBal != null) txtConfirmFromBal.Text = fromBal;
            if (txtConfirmToName != null) txtConfirmToName.Text = toName;
            if (iconConfirmTo != null) iconConfirmTo.Kind = NormalizeIconKind(toIcon);
            if (txtConfirmToBal != null) txtConfirmToBal.Text = toBal;
            if (txtConfirmNote != null) txtConfirmNote.Text = string.IsNullOrWhiteSpace(note) ? "Chuyển tiền nội bộ" : note;
            if (txtConfirmDate != null) txtConfirmDate.Text = string.IsNullOrWhiteSpace(date) ? "Hôm nay" : date;
            if (txtConfirmRecurring != null) txtConfirmRecurring.Text = isRecurring ? "Có (Định kỳ)" : "Không";
        }

        /// <summary>
        /// Chuẩn hóa biểu tượng tài khoản sang tên Lucide icon tương ứng.
        /// </summary>
        public static string NormalizeIconKind(string icon)
        {
            if (string.IsNullOrWhiteSpace(icon)) return "Landmark";
            if (icon.Contains("💵") || icon.Equals("Banknote", StringComparison.OrdinalIgnoreCase)) return "Banknote";
            if (icon.Contains("📱") || icon.Contains("💜") || icon.Equals("Wallet", StringComparison.OrdinalIgnoreCase)) return "Wallet";
            if (icon.Contains("🏦") || icon.Equals("Landmark", StringComparison.OrdinalIgnoreCase)) return "Landmark";
            return icon;
        }

        /// <summary>
        /// Thực thi giao dịch chuyển tiền: khóa nút bấm trong khi xử lý để chống click đúp,
        /// gọi tầng BUS và đóng modal với DialogResult = true khi thành công.
        /// </summary>
        private async void BtnConfirm_Click(object sender, RoutedEventArgs e)
        {
            if (_isProcessing)
                return;

            if (TransferData == null)
            {
                Controls.CustomMessageBox.ShowError(
                    "Không có dữ liệu chuyển tiền để xử lý. Vui lòng đóng cửa sổ và thử lại.",
                    "Thiếu dữ liệu",
                    this);
                return;
            }

            try
            {
                _isProcessing = true;
                btnConfirm.IsEnabled = false;
                btnBack.IsEnabled = false;
                txtBtnConfirm.Text = "Đang xử lý...";
                iconBtnConfirm.Visibility = Visibility.Collapsed;

                var bus = new BUS.ChuyenTienBUS();
                CreatedTransferId = await bus.ExecuteTransferAsync(TransferData);

                this.DialogResult = true;
            }
            catch (Exception ex)
            {
                _isProcessing = false;
                btnConfirm.IsEnabled = true;
                btnBack.IsEnabled = true;
                txtBtnConfirm.Text = "Xác nhận chuyển";
                iconBtnConfirm.Visibility = Visibility.Visible;
                Controls.CustomMessageBox.ShowError(ex.Message, "Lỗi chuyển tiền", this);
            }
        }
    }
}
