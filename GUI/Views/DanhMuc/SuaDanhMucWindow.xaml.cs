using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BUS;
using DTO;
using GUI.Helpers;

namespace GUI.Views
{
    public partial class SuaDanhMucWindow : Window
    {
        private readonly DanhMucBUS _danhMucBUS;
        private DanhMucDTO? _danhMuc;

        public bool IsUpdated { get; private set; } = false;

        public SuaDanhMucWindow(DanhMucDTO? danhMuc = null)
        {
            InitializeComponent();
            _danhMucBUS = new DanhMucBUS();
            _danhMuc = danhMuc;

            Loaded += SuaDanhMucWindow_Loaded;
        }

        private void SuaDanhMucWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (_danhMuc != null)
            {
                BindData(_danhMuc);
            }
        }

        public void SetDanhMuc(DanhMucDTO danhMuc)
        {
            _danhMuc = danhMuc;
            BindData(danhMuc);
        }

        private void BindData(DanhMucDTO dto)
        {
            txtTenDanhMuc.Text = dto.TenDanhMuc;
            chkTrangThai.IsChecked = dto.TrangThai;

            // Loại giao dịch
            if (dto.Loai == "THU")
            {
                rbLoaiThu.IsChecked = true;
            }
            else
            {
                rbLoaiChi.IsChecked = true;
            }

            // Nhóm danh mục
            if (string.Equals(dto.NhomDanhMuc, "CO_DINH", StringComparison.OrdinalIgnoreCase))
            {
                rbNhomCoDinh.IsChecked = true;
            }
            else
            {
                rbNhomKhac.IsChecked = true;
            }

            // Chọn Biểu tượng tương ứng trong ComboBox
            string tag = dto.BieuTuong ?? string.Empty;
            bool found = false;
            foreach (ComboBoxItem item in cboBieuTuong.Items)
            {
                if (item.Tag != null && string.Equals(item.Tag.ToString(), tag, StringComparison.OrdinalIgnoreCase))
                {
                    cboBieuTuong.SelectedItem = item;
                    found = true;
                    break;
                }
            }
            if (!found && cboBieuTuong.Items.Count > 0)
            {
                cboBieuTuong.SelectedIndex = 0;
            }

            // Nếu là danh mục hệ thống thì khóa sửa các trường cốt lõi
            if (dto.IsSystem)
            {
                txtTenDanhMuc.IsEnabled = false;
                rbLoaiChi.IsEnabled = false;
                rbLoaiThu.IsEnabled = false;
                rbNhomCoDinh.IsEnabled = false;
                rbNhomKhac.IsEnabled = false;
                cboBieuTuong.IsEnabled = false;
            }
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (_danhMuc == null)
            {
                Controls.CustomMessageBox.ShowError("Không tìm thấy thông tin danh mục cần sửa.", "Lỗi", this);
                return;
            }

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.", "Cảnh báo", this);
                return;
            }

            // Nếu là danh mục hệ thống
            if (_danhMuc.IsSystem)
            {
                // Chỉ cho phép cập nhật trạng thái bật/tắt
                bool newStatus = chkTrangThai.IsChecked == true;
                bool toggleOk = _danhMucBUS.ToggleStatus(_danhMuc.MaDanhMuc, userId, newStatus, out string toggleErr);
                if (!toggleOk)
                {
                    Controls.CustomMessageBox.ShowWarning(toggleErr, "Cảnh báo", this);
                    return;
                }

                _danhMuc.TrangThai = newStatus;
                IsUpdated = true;
                Controls.CustomMessageBox.ShowSuccess("Cập nhật trạng thái danh mục thành công!", "Thông báo", this);
                this.DialogResult = true;
                this.Close();
                return;
            }

            // 1. Validate Tên danh mục
            string tenDanhMuc = txtTenDanhMuc.Text?.Trim() ?? string.Empty;
            if (!InputValidationHelper.ValidateRequiredText(tenDanhMuc, "Tên danh mục", out string err, minLength: 2, maxLength: 100))
            {
                Controls.CustomMessageBox.ShowWarning(err, "Cảnh báo", this);
                txtTenDanhMuc.Focus();
                return;
            }

            // 2. Lấy Loại giao dịch
            string loai = (rbLoaiThu.IsChecked == true) ? "THU" : "CHI";

            // 3. Lấy Nhóm danh mục
            string nhom = (rbNhomCoDinh.IsChecked == true) ? "CO_DINH" : "KHAC";

            // 4. Lấy Biểu tượng
            string bieuTuong = "KHAC";
            if (cboBieuTuong.SelectedItem is ComboBoxItem item && item.Tag != null)
            {
                bieuTuong = item.Tag.ToString()!;
            }

            _danhMuc.TenDanhMuc = tenDanhMuc;
            _danhMuc.Loai = loai;
            _danhMuc.NhomDanhMuc = nhom;
            _danhMuc.BieuTuong = bieuTuong;
            _danhMuc.TrangThai = chkTrangThai.IsChecked == true;
            _danhMuc.MaNguoiDung = userId;

            bool success = _danhMucBUS.Update(_danhMuc, out string busError);
            if (!success)
            {
                Controls.CustomMessageBox.ShowWarning(busError, "Cảnh báo", this);
                return;
            }

            IsUpdated = true;
            Controls.CustomMessageBox.ShowSuccess("Cập nhật danh mục thành công!", "Thông báo", this);
            this.DialogResult = true;
            this.Close();
        }
    }
}
