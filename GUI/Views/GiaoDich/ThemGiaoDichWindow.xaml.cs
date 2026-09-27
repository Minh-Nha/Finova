using System.Windows;
using System.Windows.Input;

namespace GUI.Views
{
    public partial class ThemGiaoDichWindow : Window
    {
        private TransactionItem _editingItem;

        public ThemGiaoDichWindow(TransactionItem item = null)
        {
            InitializeComponent();
            _editingItem = item;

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
            if (_editingItem != null)
            {
                _editingItem.NoiDung = txtNoiDung.Text;
                _editingItem.GhiChu = txtGhiChu.Text;
                // For mock, just re-append the format based on type
                if (_editingItem.Loai == "CHI")
                    _editingItem.SoTien = $"-{txtSoTien.Text} đ";
                else
                    _editingItem.SoTien = $"+{txtSoTien.Text} đ";

                MessageBox.Show("Đã lưu thay đổi giao dịch!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Đã thêm giao dịch thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            this.DialogResult = true;
            this.Close();
        }

        // Allow dragging the window by clicking on the modal container
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }
    }
}
