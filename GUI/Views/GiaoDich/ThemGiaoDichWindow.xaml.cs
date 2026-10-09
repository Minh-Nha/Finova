using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using BUS;
using DTO;
using GUI.Helpers;

namespace GUI.Views
{
    public partial class ThemGiaoDichWindow : Window
    {
        private readonly GiaoDichDTO? _editingItem;
        private string _currentLoai = "CHI"; // 'THU' hoặc 'CHI'
        private readonly TaiKhoanBUS _taiKhoanBUS;
        private readonly DanhMucBUS _danhMucBUS;
        private readonly GiaoDichBUS _giaoDichBUS;

        public ThemGiaoDichWindow(GiaoDichDTO? item = null)
        {
            InitializeComponent();
            _editingItem = item;

            _taiKhoanBUS = new TaiKhoanBUS();
            _danhMucBUS = new DanhMucBUS();
            _giaoDichBUS = new GiaoDichBUS();

            // Định dạng ngày theo chuẩn Việt Nam: dd/MM/yyyy
            try
            {
                dpNgayGiaoDich.Language = System.Windows.Markup.XmlLanguage.GetLanguage("vi-VN");
            }
            catch
            {
                // Dự phòng nếu locale không hỗ trợ
            }

            // Gắn realtime validation & paste handling cho ô số tiền
            InputValidationHelper.AttachNumericOnly(txtSoTien);

            InitFormData();
        }

        private void InitFormData()
        {
            int currentUserId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (currentUserId <= 0)
            {
                Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.", "Cảnh báo", this);
                this.Close();
                return;
            }

            // Nạp danh sách tài khoản
            LoadAccounts(currentUserId);

            if (_editingItem != null)
            {
                // Chế độ SỬA GIAO DỊCH
                txtHeader.Text = "✦ Sửa giao dịch";
                txtSubHeader.Text = "Cập nhật chi tiết giao dịch và đồng bộ số dư";
                txtSubmit.Text = "Cập nhật";
                iconSubmit.Kind = "Check";

                _currentLoai = _editingItem.LoaiGiaoDich == "THU" ? "THU" : "CHI";
                UpdateTabUi(_currentLoai);
                LoadCategories(currentUserId, _currentLoai);

                // Tách nội dung và ghi chú nếu có dạng "NoiDung (GhiChu)"
                string rawNoiDung = _editingItem.NoiDung ?? string.Empty;
                if (rawNoiDung.EndsWith(")") && rawNoiDung.Contains(" ("))
                {
                    int lastOpen = rawNoiDung.LastIndexOf(" (");
                    txtNoiDung.Text = rawNoiDung.Substring(0, lastOpen).Trim();
                    txtGhiChu.Text = rawNoiDung.Substring(lastOpen + 2, rawNoiDung.Length - lastOpen - 3).Trim();
                }
                else
                {
                    txtNoiDung.Text = rawNoiDung;
                    txtGhiChu.Text = string.Empty;
                }

                txtSoTien.Text = _editingItem.SoTien.ToString("N0");
                dpNgayGiaoDich.SelectedDate = _editingItem.NgayGiaoDich;

                // Chọn tài khoản và danh mục tương ứng
                cboTaiKhoan.SelectedValue = _editingItem.MaTaiKhoan;
                cboDanhMuc.SelectedValue = _editingItem.MaDanhMuc;
            }
            else
            {
                // Chế độ THÊM GIAO DỊCH
                txtHeader.Text = "Thêm giao dịch mới";
                txtSubHeader.Text = "Ghi nhận thu chi cá nhân chính xác và nhanh chóng";
                txtSubmit.Text = "Lưu giao dịch";
                iconSubmit.Kind = "Plus";

                _currentLoai = "CHI";
                UpdateTabUi(_currentLoai);
                LoadCategories(currentUserId, _currentLoai);

                dpNgayGiaoDich.SelectedDate = DateTime.Today;
                txtGhiChu.Text = string.Empty;
            }
        }

        private void LoadAccounts(int userId)
        {
            try
            {
                var accounts = _taiKhoanBUS.GetByUser(userId).Where(a => a.TrangThai).ToList();
                cboTaiKhoan.ItemsSource = accounts;
                cboTaiKhoan.DisplayMemberPath = "TenTaiKhoan";
                cboTaiKhoan.SelectedValuePath = "MaTaiKhoan";

                if (accounts.Count > 0)
                {
                    cboTaiKhoan.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                Controls.CustomMessageBox.ShowError("Lỗi khi tải danh sách tài khoản: " + ex.Message, "Lỗi", this);
            }
        }

        private void LoadCategories(int userId, string loai)
        {
            try
            {
                var categories = _danhMucBUS.GetByUser(userId, loai);
                cboDanhMuc.ItemsSource = categories;
                cboDanhMuc.DisplayMemberPath = "TenHienThi";
                cboDanhMuc.SelectedValuePath = "MaDanhMuc";

                if (categories.Count > 0)
                {
                    cboDanhMuc.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                Controls.CustomMessageBox.ShowError("Lỗi khi tải danh mục: " + ex.Message, "Lỗi", this);
            }
        }

        private void BtnTabThu_Click(object sender, RoutedEventArgs e)
        {
            _currentLoai = "THU";
            UpdateTabUi(_currentLoai);

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId > 0)
            {
                LoadCategories(userId, _currentLoai);
            }
        }

        private void BtnTabChi_Click(object sender, RoutedEventArgs e)
        {
            _currentLoai = "CHI";
            UpdateTabUi(_currentLoai);

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId > 0)
            {
                LoadCategories(userId, _currentLoai);
            }
        }

        private void UpdateTabUi(string loai)
        {
            if (loai == "THU")
            {
                // THU: Theme XANH LÁ
                btnTabThu.Background = new SolidColorBrush(Color.FromRgb(22, 163, 74)); // #16A34A
                btnTabThu.Foreground = Brushes.White;
                btnTabThu.FontWeight = FontWeights.Bold;
                btnTabThu.Effect = new DropShadowEffect
                {
                    Color = Color.FromRgb(22, 163, 74),
                    Opacity = 0.35,
                    BlurRadius = 10,
                    ShadowDepth = 2,
                    Direction = 270
                };

                btnTabChi.Background = Brushes.Transparent;
                btnTabChi.Foreground = new SolidColorBrush(Color.FromRgb(220, 38, 38)); // #DC2626
                btnTabChi.FontWeight = FontWeights.SemiBold;
                btnTabChi.Effect = null;

                // Cập nhật header icon & accent line sang xanh lá
                borderHeaderIcon.Background = new SolidColorBrush(Color.FromRgb(235, 248, 240));
                iconHeader.Stroke = new SolidColorBrush(Color.FromRgb(22, 163, 74));
                iconHeader.Kind = "TrendingUp";
                gradStop1.Color = Color.FromRgb(22, 163, 74);
                gradStop2.Color = Color.FromRgb(52, 211, 153);
            }
            else
            {
                // CHI: Theme ĐỎ / CAM ĐỎ Finova
                btnTabChi.Background = new SolidColorBrush(Color.FromRgb(232, 71, 42)); // #E8472A
                btnTabChi.Foreground = Brushes.White;
                btnTabChi.FontWeight = FontWeights.Bold;
                btnTabChi.Effect = new DropShadowEffect
                {
                    Color = Color.FromRgb(232, 71, 42),
                    Opacity = 0.35,
                    BlurRadius = 10,
                    ShadowDepth = 2,
                    Direction = 270
                };

                btnTabThu.Background = Brushes.Transparent;
                btnTabThu.Foreground = new SolidColorBrush(Color.FromRgb(22, 163, 74)); // #16A34A
                btnTabThu.FontWeight = FontWeights.SemiBold;
                btnTabThu.Effect = null;

                // Cập nhật header icon & accent line sang đỏ/cam Finova
                borderHeaderIcon.Background = new SolidColorBrush(Color.FromRgb(255, 240, 237));
                iconHeader.Stroke = new SolidColorBrush(Color.FromRgb(232, 71, 42));
                iconHeader.Kind = "TrendingDown";
                gradStop1.Color = Color.FromRgb(232, 71, 42);
                gradStop2.Color = Color.FromRgb(255, 122, 77);
            }
        }

        private void BtnQuickAmount_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                if (decimal.TryParse(btn.Tag.ToString(), out decimal val))
                {
                    txtSoTien.Text = val.ToString("N0");
                    txtSoTien.Focus();
                    txtSoTien.SelectAll();
                }
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            int currentUserId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (currentUserId <= 0)
            {
                Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.", "Cảnh báo", this);
                return;
            }

            // 1. Kiểm tra nội dung giao dịch bắt buộc
            if (!InputValidationHelper.ValidateRequiredText(txtNoiDung.Text, "Nội dung giao dịch", out string errNoiDung))
            {
                Controls.CustomMessageBox.ShowWarning(errNoiDung, "Cảnh báo", this);
                txtNoiDung.Focus();
                return;
            }

            // 2. Kiểm tra số tiền phải lớn hơn 0
            if (!InputValidationHelper.ValidatePositiveNumber(txtSoTien.Text, "Số tiền", out decimal soTien, out string errSoTien))
            {
                Controls.CustomMessageBox.ShowWarning(errSoTien, "Cảnh báo", this);
                txtSoTien.Focus();
                return;
            }

            // 3. Kiểm tra tài khoản
            if (cboTaiKhoan.SelectedValue == null || !int.TryParse(cboTaiKhoan.SelectedValue.ToString(), out int maTaiKhoan) || maTaiKhoan <= 0)
            {
                Controls.CustomMessageBox.ShowWarning("Vui lòng chọn tài khoản giao dịch hợp lệ.", "Cảnh báo", this);
                cboTaiKhoan.Focus();
                return;
            }

            // 4. Kiểm tra danh mục
            if (cboDanhMuc.SelectedValue == null || !int.TryParse(cboDanhMuc.SelectedValue.ToString(), out int maDanhMuc) || maDanhMuc <= 0)
            {
                Controls.CustomMessageBox.ShowWarning("Vui lòng chọn danh mục cho giao dịch.", "Cảnh báo", this);
                cboDanhMuc.Focus();
                return;
            }

            // 5. Kiểm tra ngày giao dịch
            DateTime ngayGiaoDich = dpNgayGiaoDich.SelectedDate ?? DateTime.Today;

            // Xử lý nội dung kèm ghi chú nếu có
            string noiDung = txtNoiDung.Text.Trim();
            string ghiChu = txtGhiChu.Text?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(ghiChu) && !noiDung.Contains(ghiChu))
            {
                noiDung = $"{noiDung} ({ghiChu})";
            }

            try
            {
                if (_editingItem != null)
                {
                    // Update
                    _editingItem.MaTaiKhoan = maTaiKhoan;
                    _editingItem.MaDanhMuc = maDanhMuc;
                    _editingItem.SoTien = soTien;
                    _editingItem.LoaiGiaoDich = _currentLoai;
                    _editingItem.NoiDung = noiDung;
                    _editingItem.NgayGiaoDich = ngayGiaoDich;

                    _giaoDichBUS.Update(_editingItem);
                    Controls.CustomMessageBox.ShowSuccess("Đã cập nhật giao dịch và đồng bộ số dư thành công!", "Thông báo", this);
                }
                else
                {
                    // Insert
                    var newGiaoDich = new GiaoDichDTO
                    {
                        MaNguoiDung = currentUserId,
                        MaTaiKhoan = maTaiKhoan,
                        MaDanhMuc = maDanhMuc,
                        SoTien = soTien,
                        LoaiGiaoDich = _currentLoai,
                        NoiDung = noiDung,
                        NgayGiaoDich = ngayGiaoDich,
                        Nguon = "NHAP_TAY"
                    };

                    _giaoDichBUS.Insert(newGiaoDich);
                    Controls.CustomMessageBox.ShowSuccess("Đã thêm giao dịch và cập nhật số dư thành công!", "Thông báo", this);
                }

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                Controls.CustomMessageBox.ShowError(ex.Message, "Lỗi thực hiện", this);
            }
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }
    }
}
