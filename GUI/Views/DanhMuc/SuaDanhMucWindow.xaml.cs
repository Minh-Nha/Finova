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
            _danhMuc = danhMuc;

            // Gắn realtime validation: chặn ký tự đặc biệt, cho phép chữ cái, số và khoảng trắng
            InputValidationHelper.AttachAlphaNumericWithSpace(txtTenDanhMuc, 100);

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

            // 1. Loại giao dịch (THU / CHI)
            if (dto.Loai == "THU")
            {
                rbLoaiThu.IsChecked = true;
                rbLoaiChi.IsChecked = false;
            }
            else
            {
                rbLoaiChi.IsChecked = true;
                rbLoaiThu.IsChecked = false;
            }

            // 2. Nhóm danh mục (CỐ ĐỊNH / KHÁC)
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

            // 3. Chọn Biểu tượng tương ứng trong ComboBox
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

            // 4. Kiểm tra quyền hạn đối với Danh mục hệ thống
            if (dto.IsSystem)
            {
                borderSystemNotice.Visibility = Visibility.Visible;
                txtTenDanhMuc.IsEnabled = false;
                rbLoaiChi.IsEnabled = false;
                rbLoaiThu.IsEnabled = false;
                rbNhomCoDinh.IsEnabled = false;
                rbNhomKhac.IsEnabled = false;
                cboBieuTuong.IsEnabled = false;
                btnSave.Content = "Lưu trạng thái";
                chkTrangThai.Focus();
            }
            else
            {
                borderSystemNotice.Visibility = Visibility.Collapsed;
                txtTenDanhMuc.IsEnabled = true;
                rbLoaiChi.IsEnabled = true;
                rbLoaiThu.IsEnabled = true;
                rbNhomCoDinh.IsEnabled = true;
                rbNhomKhac.IsEnabled = true;
                cboBieuTuong.IsEnabled = true;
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
            if (!InputValidationHelper.ValidateAlphaNumericText(tenDanhMuc, out string err, "Tên danh mục", minLength: 2, maxLength: 100))
            {
                lblError.Text = err;
                lblError.Visibility = Visibility.Visible;
                txtTenDanhMuc.Focus();
                return;
            }

            string loai = (rbLoaiThu.IsChecked == true) ? "THU" : "CHI";
            string nhom = (rbNhomCoDinh.IsChecked == true) ? "CO_DINH" : "KHAC";

            string bieuTuong = "KHAC";
            if (cboBieuTuong.SelectedItem is ComboBoxItem item && item.Tag != null)
            {
                bieuTuong = item.Tag.ToString()!;
            }

            _danhMuc!.TenDanhMuc = tenDanhMuc;
            _danhMuc.Loai = loai;
            _danhMuc.NhomDanhMuc = nhom;
            _danhMuc.BieuTuong = bieuTuong;
            _danhMuc.TrangThai = chkTrangThai.IsChecked == true;
            _danhMuc.MaNguoiDung = userId;

            bool success = _danhMucBUS.Update(_danhMuc, out string busError);
            if (!success)
            {
                lblError.Text = busError;
                lblError.Visibility = Visibility.Visible;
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
