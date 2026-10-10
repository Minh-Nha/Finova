using System;
using System.Windows;
using System.Windows.Controls;
using BUS;
using DTO;
using GUI.Helpers;

namespace GUI.Views
{
    public partial class NapTienWindow : Window
    {
        private readonly TaiKhoanBUS _taiKhoanBUS;
        private readonly TaiKhoanDTO _taiKhoan;

        public NapTienWindow(TaiKhoanDTO taiKhoan)
        {
            InitializeComponent();
            _taiKhoanBUS = new TaiKhoanBUS();
            _taiKhoan = taiKhoan;

            tbTenTaiKhoan.Text = _taiKhoan.TenTaiKhoan;
            txtSoTien.Text = "";

            // Gắn validation tiền tệ và clipboard paste
            CurrencyInputHelper.Attach(txtSoTien);
        }

        public NapTienWindow() : this(new TaiKhoanDTO { MaTaiKhoan = 0, TenTaiKhoan = "Tài khoản" })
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

            if (!InputValidationHelper.ValidatePositiveNumber(txtSoTien.Text, "Số tiền nạp", out decimal soTien, out string err))
            {
                Controls.CustomMessageBox.ShowWarning(err, "Cảnh báo", this);
                txtSoTien.Focus();
                return;
            }

            btnSubmit.IsEnabled = false;
            try
            {
                _taiKhoanBUS.NapTien(userId, _taiKhoan.MaTaiKhoan, soTien, $"Nạp tiền vào tài khoản {_taiKhoan.TenTaiKhoan}");
                Controls.CustomMessageBox.ShowSuccess($"Nạp thành công {soTien:N0} đ vào tài khoản {_taiKhoan.TenTaiKhoan}!", "Nạp tiền thành công", this);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                Controls.CustomMessageBox.ShowError(ex.Message, "Lỗi nạp tiền", this);
            }
            finally
            {
                btnSubmit.IsEnabled = true;
            }
        }
    }
}
