using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BUS;
using DTO;
using GUI.Helpers;

namespace GUI.Views
{
    /// <summary>
    /// Cửa sổ chỉnh sửa danh mục thu chi:
    /// - Đối với danh mục hệ thống mặc định: chỉ cho phép bật/tắt trạng thái hoạt động để bảo vệ cấu trúc chuẩn.
    /// - Đối với danh mục cá nhân do người dùng tạo: cho phép chỉnh sửa toàn diện tên, loại thu/chi, nhóm và biểu tượng.
    /// </summary>
    public partial class SuaDanhMucWindow : Window
    {
        private readonly DanhMucBUS _danhMucBUS;
        private DanhMucDTO? _danhMuc;

        public bool IsUpdated { get; private set; } = false;

        public SuaDanhMucWindow(DanhMucDTO? danhMuc = null)
        {
            InitializeComponent();
            _danhMucBUS = new DanhMucBUS();
            cboBieuTuong.ItemsSource = DanhMucIconHelper.PickerOptions;
            cboBieuTuong.SelectedIndex = 0;
            _danhMuc = danhMuc;

            // Gắn realtime validation: chặn ký tự đặc biệt, cho phép chữ cái, số và khoảng trắng
            InputValidationHelper.AttachEntityName(txtTenDanhMuc, 100);

            Loaded += SuaDanhMucWindow_Loaded;

            txtTenDanhMuc.TextChanged += (s, e) =>
            {
                if (lblError.Visibility == Visibility.Visible)
                {
                    lblError.Visibility = Visibility.Collapsed;
                    lblError.Text = string.Empty;
                }
            };

            this.KeyDown += (s, e) =>
            {
                if (e.Key == Key.Escape)
                {
                    BtnClose_Click(this, new RoutedEventArgs());
                }
            };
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

        /// <summary>
        /// Điền dữ liệu từ đối tượng DanhMucDTO vào các điều khiển trên form và kiểm soát quyền chỉnh sửa theo loại danh mục.
        /// </summary>
        private void BindData(DanhMucDTO dto)
        {
            txtTenDanhMuc.Text = dto.TenDanhMuc;
            chkTrangThai.IsChecked = dto.TrangThai;
            chkApDungNganSach.IsChecked = dto.ApDungNganSach;

            // 1. Nhóm danh mục (CỐ ĐỊNH / KHÁC)
            if (string.Equals(dto.NhomDanhMuc, "CO_DINH", StringComparison.OrdinalIgnoreCase))
            {
                rbNhomCoDinh.IsChecked = true;
                rbNhomKhac.IsChecked = false;
            }
            else
            {
                rbNhomKhac.IsChecked = true;
                rbNhomCoDinh.IsChecked = false;
            }

            // 2. Chọn Biểu tượng tương ứng trong ComboBox
            string tag = dto.BieuTuong ?? string.Empty;
            bool found = false;
            foreach (DanhMucIconOption item in cboBieuTuong.Items)
            {
                if (string.Equals(item.Value, tag, StringComparison.OrdinalIgnoreCase))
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

            // 3. Kiểm tra quyền hạn đối với Danh mục hệ thống
            if (dto.IsSystem)
            {
                borderSystemNotice.Visibility = Visibility.Visible;
                txtTenDanhMuc.IsEnabled = false;
                rbNhomCoDinh.IsEnabled = false;
                rbNhomKhac.IsEnabled = false;
                cboBieuTuong.IsEnabled = false;
                chkApDungNganSach.IsEnabled = false;
                btnSave.Content = "Lưu trạng thái";
                chkTrangThai.Focus();
            }
            else
            {
                borderSystemNotice.Visibility = Visibility.Collapsed;
                txtTenDanhMuc.IsEnabled = true;
                rbNhomCoDinh.IsEnabled = true;
                rbNhomKhac.IsEnabled = true;
                cboBieuTuong.IsEnabled = true;
                chkApDungNganSach.IsEnabled = true;
                btnSave.Content = "Lưu thay đổi";
                txtTenDanhMuc.Focus();
            }
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            lblError.Visibility = Visibility.Collapsed;
            lblError.Text = string.Empty;

            if (_danhMuc == null)
            {
                lblError.Text = "Không tìm thấy thông tin danh mục cần sửa.";
                lblError.Visibility = Visibility.Visible;
                Controls.CustomMessageBox.ShowError("Không tìm thấy thông tin danh mục cần sửa.", "Lỗi", this);
                return;
            }

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                lblError.Text = "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.";
                lblError.Visibility = Visibility.Visible;
                Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.", "Cảnh báo", this);
                return;
            }

            // Phân nhánh rõ ràng: Danh mục hệ thống vs Danh mục cá nhân
            if (_danhMuc.IsSystem)
            {
                SaveSystemCategoryStatus(userId);
            }
            else
            {
                SaveCustomCategory(userId);
            }
        }

        /// <summary>
        /// Xử lý cập nhật trạng thái bật/tắt đối với danh mục hệ thống.
        /// </summary>
        private void SaveSystemCategoryStatus(int userId)
        {
            bool newStatus = chkTrangThai.IsChecked == true;
            if (newStatus == _danhMuc!.TrangThai)
            {
                this.DialogResult = false;
                this.Close();
                return;
            }

            bool toggleOk = _danhMucBUS.ToggleStatus(_danhMuc.MaDanhMuc, userId, newStatus, out string toggleErr);
            if (!toggleOk)
            {
                lblError.Text = toggleErr;
                lblError.Visibility = Visibility.Visible;
                Controls.CustomMessageBox.ShowWarning(toggleErr, "Cảnh báo", this);
                return;
            }

            _danhMuc.TrangThai = newStatus;
            IsUpdated = true;
            Controls.CustomMessageBox.ShowSuccess("Cập nhật trạng thái danh mục thành công!", "Thông báo", this);
            this.DialogResult = true;
            this.Close();
        }

        /// <summary>
        /// Xử lý xác thực và cập nhật thông tin đối với danh mục người dùng tự tạo.
        /// </summary>
        private void SaveCustomCategory(int userId)
        {
            // Validate Tên danh mục (bắt buộc, không được chứa ký tự đặc biệt, 2-100 ký tự)
            string tenDanhMuc = txtTenDanhMuc.Text?.Trim() ?? string.Empty;
            if (!InputValidationHelper.ValidateEntityName(tenDanhMuc, out string err, "Tên danh mục") || tenDanhMuc.Length < 2)
            {
                if (tenDanhMuc.Length < 2) err = "Tên danh mục phải có ít nhất 2 ký tự.";
                lblError.Text = err;
                lblError.Visibility = Visibility.Visible;
                txtTenDanhMuc.Focus();
                return;
            }

            string nhom = (rbNhomCoDinh.IsChecked == true) ? "CO_DINH" : "KHAC";

            string bieuTuong = "KHAC";
            if (cboBieuTuong.SelectedItem is DanhMucIconOption item)
            {
                bieuTuong = item.Value;
            }

            var updated = new DanhMucDTO
            {
                MaDanhMuc = _danhMuc!.MaDanhMuc,
                MaNguoiDung = userId,
                TenDanhMuc = tenDanhMuc,
                NhomDanhMuc = nhom,
                BieuTuong = bieuTuong,
                ApDungNganSach = chkApDungNganSach.IsChecked == true,
                TrangThai = chkTrangThai.IsChecked == true
            };

            bool success = _danhMucBUS.Update(updated, out string busError);
            if (!success)
            {
                lblError.Text = busError;
                lblError.Visibility = Visibility.Visible;
                Controls.CustomMessageBox.ShowWarning(busError, "Cảnh báo", this);
                return;
            }

            _danhMuc.TenDanhMuc = updated.TenDanhMuc;
            _danhMuc.NhomDanhMuc = updated.NhomDanhMuc;
            _danhMuc.BieuTuong = updated.BieuTuong;
            _danhMuc.ApDungNganSach = updated.ApDungNganSach;
            _danhMuc.TrangThai = updated.TrangThai;

            IsUpdated = true;
            Controls.CustomMessageBox.ShowSuccess("Cập nhật danh mục thành công!", "Thông báo", this);
            this.DialogResult = true;
            this.Close();
        }
    }
}
