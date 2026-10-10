using System;
using System.Windows;
using System.Windows.Controls;
using BUS;
using DTO;
using GUI.Helpers;

namespace GUI.Views
{
    public partial class RutTienWindow : Window
    {
        private readonly TaiKhoanBUS _taiKhoanBUS;
        private readonly TaiKhoanDTO _taiKhoan;

        public RutTienWindow(TaiKhoanDTO taiKhoan)
        {
            InitializeComponent();
            _taiKhoanBUS = new TaiKhoanBUS();
            _taiKhoan = taiKhoan;

            tbTenTaiKhoan.Text = _taiKhoan.TenTaiKhoan;
            tbSoDuHienTai.Text = _taiKhoan.SoDuFormatted;
            txtSoTien.Text = "";

            // Gắn validation tiền tệ và clipboard paste
            CurrencyInputHelper.Attach(txtSoTien);
        }

        public RutTienWindow() : this(new TaiKhoanDTO { MaTaiKhoan = 0, TenTaiKhoan = "Tài khoản", SoDu = 0 })
        {
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void btnQuickSelect_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                txtSoTien.Text = btn.Tag.ToString();
            }
        }

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                Controls.CustomMessageBox.ShowError("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại!", "Lỗi xác thực", this);
                return;
            }

            if (_taiKhoan.MaTaiKhoan <= 0)
            {
                Controls.CustomMessageBox.ShowError("Tài khoản không hợp lệ.", "Lỗi", this);
                return;
            }

            if (!InputValidationHelper.ValidatePositiveNumber(txtSoTien.Text, "Số tiền rút", out decimal soTien, out string err))
            {
                Controls.CustomMessageBox.ShowWarning(err, "Cảnh báo", this);
                txtSoTien.Focus();
                return;
            }

            // Kiểm tra số dư khả dụng ở client trước
            if (soTien > _taiKhoan.SoDu)
            {
                Controls.CustomMessageBox.ShowWarning("Số dư tài khoản không đủ để thực hiện rút tiền.", "Số dư không đủ", this);
                txtSoTien.Focus();
                return;
            }

            btnSubmit.IsEnabled = false;
            try
            {
                _taiKhoanBUS.RutTien(userId, _taiKhoan.MaTaiKhoan, soTien, $"Rút tiền từ tài khoản {_taiKhoan.TenTaiKhoan}");
                Controls.CustomMessageBox.ShowSuccess($"Rút thành công {soTien:N0} đ từ tài khoản {_taiKhoan.TenTaiKhoan}!", "Rút tiền thành công", this);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                Controls.CustomMessageBox.ShowError(ex.Message, "Lỗi rút tiền", this);
            }
            finally
            {
                btnSubmit.IsEnabled = true;
            }
        }
    }
}
