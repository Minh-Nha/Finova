using System;
using System.Windows;
using System.Windows.Controls;
using BUS;
using DTO;
using GUI.Helpers;

namespace GUI.Views
{
    public partial class TaiKhoanEditWindow : Window
    {
        private readonly TaiKhoanBUS _taiKhoanBUS;
        private readonly int _maTaiKhoan;
        private TaiKhoanDTO? _currentAccount;

        public TaiKhoanEditWindow(int maTaiKhoan)
        {
            InitializeComponent();
            _taiKhoanBUS = new TaiKhoanBUS();
            _maTaiKhoan = maTaiKhoan;

            // Gắn realtime validation & paste handling
            InputValidationHelper.AttachNumericOnly(txtSoTaiKhoan, 20);

            LoadAccountData();
        }

        private void LoadAccountData()
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                Controls.CustomMessageBox.ShowError("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại!", "Lỗi xác thực", this);
                this.Close();
                return;
            }

            try
            {
                _currentAccount = _taiKhoanBUS.GetById(userId, _maTaiKhoan);
                if (_currentAccount == null)
                {
                    Controls.CustomMessageBox.ShowError("Không tìm thấy thông tin tài khoản hoặc bạn không có quyền truy cập.", "Lỗi", this);
                    this.Close();
                    return;
                }

                // Điền dữ liệu vào form
                txtTenTaiKhoan.Text = _currentAccount.TenTaiKhoan;
                txtTenNganHang.Text = _currentAccount.TenNganHang ?? "";
                txtSoTaiKhoan.Text = _currentAccount.SoTaiKhoan ?? "";
                txtSoDu.Text = CurrencyInputHelper.Format(_currentAccount.SoDu);

                // Chọn loại tài khoản
                string loai = (_currentAccount.LoaiTaiKhoan ?? "").ToLowerInvariant();
                if (loai.Contains("tien mat") || loai.Contains("tiền mặt"))
                    cboLoaiTaiKhoan.SelectedIndex = 1;
                else if (loai.Contains("vi dien tu") || loai.Contains("ví điện tử"))
                    cboLoaiTaiKhoan.SelectedIndex = 2;
                else
                    cboLoaiTaiKhoan.SelectedIndex = 0; // Ngân hàng

                // Chọn trạng thái
                cboTrangThai.SelectedIndex = _currentAccount.TrangThai ? 0 : 1;
            }
            catch (Exception ex)
            {
                Controls.CustomMessageBox.ShowError("Lỗi khi tải thông tin tài khoản: " + ex.Message, "Lỗi", this);
                this.Close();
            }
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
            if (userId <= 0 || _currentAccount == null)
            {
                Controls.CustomMessageBox.ShowError("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại!", "Lỗi xác thực", this);
                return;
            }

            // Kiểm tra tên tài khoản
            if (!InputValidationHelper.ValidateRequiredText(txtTenTaiKhoan.Text, "Tên tài khoản", out string errTen, minLength: 1, maxLength: 100))
            {
                Controls.CustomMessageBox.ShowWarning(errTen, "Cảnh báo", this);
                txtTenTaiKhoan.Focus();
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtTenNganHang.Text) && txtTenNganHang.Text.Trim().Length > 100)
            {
                Controls.CustomMessageBox.ShowWarning("Tên ngân hàng không được vượt quá 100 ký tự.", "Cảnh báo", this);
                txtTenNganHang.Focus();
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtSoTaiKhoan.Text) && txtSoTaiKhoan.Text.Trim().Length > 30)
            {
                Controls.CustomMessageBox.ShowWarning("Số tài khoản không được vượt quá 30 ký tự.", "Cảnh báo", this);
                txtSoTaiKhoan.Focus();
                return;
            }

            // Lấy loại tài khoản
            string loaiTaiKhoan = "Ngan hang";
            if (cboLoaiTaiKhoan.SelectedItem is ComboBoxItem itemLoai)
            {
                loaiTaiKhoan = itemLoai.Content?.ToString() ?? "Ngan hang";
            }

            // Lấy trạng thái
            bool trangThai = cboTrangThai.SelectedIndex == 0;

            _currentAccount.TenTaiKhoan = txtTenTaiKhoan.Text.Trim();
            _currentAccount.LoaiTaiKhoan = loaiTaiKhoan;
            _currentAccount.TenNganHang = string.IsNullOrWhiteSpace(txtTenNganHang.Text) ? null : txtTenNganHang.Text.Trim();
            _currentAccount.SoTaiKhoan = string.IsNullOrWhiteSpace(txtSoTaiKhoan.Text) ? null : txtSoTaiKhoan.Text.Trim();
            _currentAccount.TrangThai = trangThai;

            btnSave.IsEnabled = false;
            try
            {
                _taiKhoanBUS.Update(_currentAccount);
                Controls.CustomMessageBox.ShowSuccess("Cập nhật thông tin tài khoản thành công!", "Thông báo", this);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                Controls.CustomMessageBox.ShowError(ex.Message, "Không thể cập nhật", this);
            }
            finally
            {
                btnSave.IsEnabled = true;
            }
        }
    }
}
