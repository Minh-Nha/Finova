using System.Windows;
using System.Windows.Input;
using GUI.Helpers;

namespace GUI.Views
{
    public partial class ThemGiaoDichWindow : Window
    {
        private TransactionItem _editingItem;

        public ThemGiaoDichWindow(TransactionItem item = null)
        {
            InitializeComponent();
            _editingItem = item;

            // Gắn realtime validation & paste handling cho ô số tiền
            InputValidationHelper.AttachNumericOnly(txtSoTien);

            if (_editingItem != null)
            {
                txtHeader.Text = "✦ Sửa giao dịch";
                txtNoiDung.Text = _editingItem.NoiDung;
                // Remove "-" or "+" from SoTien for simple display
                txtSoTien.Text = _editingItem.SoTien.Replace("-", "").Replace("+", "").Replace(" đ", "").Trim();
                txtGhiChu.Text = _editingItem.GhiChu;
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            // Kiểm tra nội dung giao dịch bắt buộc
            if (!InputValidationHelper.ValidateRequiredText(txtNoiDung.Text, "Nội dung giao dịch", out string errNoiDung))
            {
                Controls.CustomMessageBox.ShowWarning(errNoiDung, "Cảnh báo", this);
                txtNoiDung.Focus();
                return;
            }

            // Kiểm tra số tiền phải lớn hơn 0
            if (!InputValidationHelper.ValidatePositiveNumber(txtSoTien.Text, "Số tiền", out decimal soTien, out string errSoTien))
            {
                Controls.CustomMessageBox.ShowWarning(errSoTien, "Cảnh báo", this);
                txtSoTien.Focus();
                return;
            }

            if (_editingItem != null)
            {
                _editingItem.NoiDung = txtNoiDung.Text.Trim();
                _editingItem.GhiChu = txtGhiChu.Text?.Trim() ?? string.Empty;
                if (_editingItem.Loai == "CHI")
                    _editingItem.SoTien = $"-{soTien:N0} đ";
                else
                    _editingItem.SoTien = $"+{soTien:N0} đ";

                Controls.CustomMessageBox.ShowSuccess("Đã lưu thay đổi giao dịch!", "Thông báo", this);
            }
            else
            {
                Controls.CustomMessageBox.ShowSuccess("Đã thêm giao dịch thành công!", "Thông báo", this);
            }
            this.DialogResult = true;
            this.Close();
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }
    }
}
