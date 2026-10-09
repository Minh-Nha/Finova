using System;
using System.Windows;
using System.Windows.Input;
using DTO;

namespace GUI.Views
{
    public partial class XacNhanChuyenTienWindow : Window
    {
        public ChuyenTienDTO? TransferData { get; set; }
        public long CreatedTransferId { get; private set; }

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

        private static string NormalizeIconKind(string icon)
        {
            if (string.IsNullOrWhiteSpace(icon)) return "Landmark";
            if (icon.Contains("💵") || icon.Equals("Banknote", StringComparison.OrdinalIgnoreCase)) return "Banknote";
            if (icon.Contains("📱") || icon.Contains("💜") || icon.Equals("Wallet", StringComparison.OrdinalIgnoreCase)) return "Wallet";
            if (icon.Contains("🏦") || icon.Equals("Landmark", StringComparison.OrdinalIgnoreCase)) return "Landmark";
            return icon;
        }

        private void BtnConfirm_Click(object sender, RoutedEventArgs e)
        {
            if (TransferData == null)
            {
                this.DialogResult = true;
                return;
            }

            try
            {
                btnConfirm.IsEnabled = false;
                btnBack.IsEnabled = false;
                txtBtnConfirm.Text = "Đang xử lý...";
                iconBtnConfirm.Visibility = Visibility.Collapsed;

                var bus = new BUS.ChuyenTienBUS();
                CreatedTransferId = bus.ExecuteTransfer(TransferData);

                this.DialogResult = true;
            }
            catch (Exception ex)
            {
                btnConfirm.IsEnabled = true;
                btnBack.IsEnabled = true;
                txtBtnConfirm.Text = "Xác nhận chuyển";
                iconBtnConfirm.Visibility = Visibility.Visible;
                Controls.CustomMessageBox.ShowError(ex.Message, "Lỗi chuyển tiền", this);
            }
        }
    }
}
