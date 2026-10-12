using System;
using System.Windows;
using System.Windows.Controls;
using BUS;
using DTO;
using GUI.Helpers;

namespace GUI.Views
{
    public partial class TaiKhoanAddWindow : Window
    {
        private readonly TaiKhoanBUS _taiKhoanBUS;

        public TaiKhoanAddWindow()
        {
            InitializeComponent();
            _taiKhoanBUS = new TaiKhoanBUS();

            // Gắn realtime validation & paste handling (ràng buộc giống kiểu họ tên & số)
            InputValidationHelper.AttachVietnameseName(txtTenTaiKhoan, 100);
            InputValidationHelper.AttachVietnameseName(txtTenNganHang, 100);
            InputValidationHelper.AttachNumericOnly(txtSoTaiKhoan, 30);
            CurrencyInputHelper.Attach(txtSoDu);
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void cboLoaiTaiKhoan_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (txtTenNganHang == null || txtSoTaiKhoan == null) return;

            bool isTienMat = cboLoaiTaiKhoan.SelectedIndex == 1; // Tiền mặt
            if (isTienMat)
            {
                txtTenNganHang.Text = "";
                txtTenNganHang.IsEnabled = false;
                txtTenNganHang.Opacity = 0.5;

                txtSoTaiKhoan.Text = "";
                txtSoTaiKhoan.IsEnabled = false;
                txtSoTaiKhoan.Opacity = 0.5;
            }
            else
            {
                txtTenNganHang.IsEnabled = true;
                txtTenNganHang.Opacity = 1.0;

                txtSoTaiKhoan.IsEnabled = true;
                txtSoTaiKhoan.Opacity = 1.0;
            }
        }
        
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                Controls.CustomMessageBox.ShowError("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại!", "Lỗi xác thực", this);
                return;
            }

            // 1. Kiểm tra Tên tài khoản (bắt buộc, chỉ chữ cái và khoảng trắng - giống quy tắc họ tên)
            if (!InputValidationHelper.ValidateVietnameseName(txtTenTaiKhoan.Text, out string errTen, "Tên tài khoản"))
            {
                Controls.CustomMessageBox.ShowWarning(errTen, "Cảnh báo", this);
                txtTenTaiKhoan.Focus();
                return;
            }

            // 2. Kiểm tra Tên ngân hàng và Số tài khoản (bắt buộc với Ngân hàng / Ví điện tử)
            bool isTienMat = cboLoaiTaiKhoan.SelectedIndex == 1; // Tiền mặt
            if (!isTienMat)
            {
                // Tên ngân hàng / ví: bắt buộc, chỉ chữ cái và khoảng trắng (giống quy tắc họ tên)
                if (!InputValidationHelper.ValidateVietnameseName(txtTenNganHang.Text, out string errNganHang, "Tên ngân hàng / ví"))
                {
                    Controls.CustomMessageBox.ShowWarning(errNganHang, "Cảnh báo", this);
                    txtTenNganHang.Focus();
                    return;
                }

                // Số tài khoản: bắt buộc, chỉ gồm chữ số (0-9)
                if (!InputValidationHelper.ValidateAccountNumber(txtSoTaiKhoan.Text, out string errSTK, isRequired: true))
                {
                    Controls.CustomMessageBox.ShowWarning(errSTK, "Cảnh báo", this);
                    txtSoTaiKhoan.Focus();
                    return;
                }
            }

            // Kiểm tra số dư (nếu có nhập thì phải >= 0)
            decimal soDu = 0;
            if (!string.IsNullOrWhiteSpace(txtSoDu.Text))
            {
                if (!InputValidationHelper.ValidateNonNegativeNumber(txtSoDu.Text, "Số dư", out soDu, out string errSoDu))
                {
                    Controls.CustomMessageBox.ShowWarning(errSoDu, "Cảnh báo", this);
                    txtSoDu.Focus();
                    return;
                }
            }

            // Lấy loại tài khoản
            string loaiTaiKhoan = "Ngan hang";
            if (cboLoaiTaiKhoan.SelectedItem is ComboBoxItem itemLoai)
            {
                loaiTaiKhoan = itemLoai.Content?.ToString() ?? "Ngan hang";
            }

            // Lấy trạng thái
            bool trangThai = cboTrangThai.SelectedIndex == 0;

            var newAccount = new TaiKhoanDTO
            {
                MaNguoiDung = userId,
                TenTaiKhoan = txtTenTaiKhoan.Text.Trim(),
                LoaiTaiKhoan = loaiTaiKhoan,
                TenNganHang = string.IsNullOrWhiteSpace(txtTenNganHang.Text) ? null : txtTenNganHang.Text.Trim(),
                SoTaiKhoan = string.IsNullOrWhiteSpace(txtSoTaiKhoan.Text) ? null : txtSoTaiKhoan.Text.Trim(),
                SoDu = soDu,
                LoaiTien = "VND",
                TrangThai = trangThai
            };

            btnSave.IsEnabled = false;
            try
            {
                _taiKhoanBUS.Insert(newAccount);
                Controls.CustomMessageBox.ShowSuccess("Thêm tài khoản thành công!", "Thông báo", this);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                Controls.CustomMessageBox.ShowError(ex.Message, "Không thể thêm tài khoản", this);
            }
            finally
            {
                btnSave.IsEnabled = true;
            }
        }
    }
}
