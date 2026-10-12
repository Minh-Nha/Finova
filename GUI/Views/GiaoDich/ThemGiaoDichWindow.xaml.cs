using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using BUS;
using DTO;
using GUI.Helpers;

namespace GUI.Views
{
    /// <summary>
    /// Cửa sổ thêm mới hoặc chỉnh sửa giao dịch thu chi cá nhân:
    /// - Cho phép chuyển đổi linh hoạt giữa Thu nhập (màu xanh lá) và Chi tiêu (màu cam đỏ).
    /// - Hỗ trợ nhập số tiền nhanh qua các chip (50K, 100K, 200K, 500K) và định dạng tiền tệ realtime.
    /// - Lựa chọn tài khoản nguồn/đích và danh mục tương ứng.
    /// - Tự động cập nhật số dư sau khi lưu thành công.
    /// </summary>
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
                // Dự phòng nếu hệ điều hành không hỗ trợ locale
            }

            // Gắn realtime validation & paste handling cho ô số tiền và nội dung
            CurrencyInputHelper.Attach(txtSoTien);
            InputValidationHelper.AttachAlphaNumericWithSpace(txtNoiDung, 255);
            InputValidationHelper.AttachAlphaNumericWithSpace(txtGhiChu, 255);

            InitFormData();
        }

        /// <summary>
        /// Khởi tạo dữ liệu ban đầu cho form: nạp danh sách tài khoản, danh mục và điền thông tin nếu là chế độ Sửa.
        /// </summary>
        private void InitFormData()
        {
            int currentUserId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (currentUserId <= 0)
            {
                Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.", "Cảnh báo", this);
                this.Close();
                return;
            }

            // Nạp danh sách tài khoản đang hoạt động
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

                CurrencyInputHelper.SetAmount(txtSoTien, _editingItem.SoTien);
                dpNgayGiaoDich.SelectedDate = _editingItem.NgayGiaoDich;

                cboTaiKhoan.SelectedValue = _editingItem.MaTaiKhoan;
                cboDanhMuc.SelectedValue = _editingItem.MaDanhMuc;
            }
            else
            {
                // Chế độ THÊM GIAO DỊCH MỚI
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
                cboTaiKhoan.DisplayMemberPath = "TenTaiKhoan";
                cboTaiKhoan.SelectedValuePath = "MaTaiKhoan";
                cboTaiKhoan.ItemsSource = accounts;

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
                cboDanhMuc.DisplayMemberPath = "TenHienThi";
                cboDanhMuc.SelectedValuePath = "MaDanhMuc";
                cboDanhMuc.ItemsSource = categories;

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

        /// <summary>
        /// Cập nhật màu sắc giao diện tương ứng với loại giao dịch:
        /// - Thu nhập: Màu xanh lá hiện đại (#16A34A).
        /// - Chi tiêu: Màu cam đỏ Finova (#E8472A).
        /// </summary>
        private void UpdateTabUi(string loai)
        {
            if (loai == "THU")
            {
                // THU NHẬP: Theme Xanh Lá
                btnTabThu.Background = new SolidColorBrush(Color.FromRgb(22, 163, 74));
                btnTabThu.Foreground = Brushes.White;
                btnTabThu.FontWeight = FontWeights.Bold;

                btnTabChi.Background = Brushes.Transparent;
                btnTabChi.Foreground = new SolidColorBrush(Color.FromRgb(220, 38, 38));
                btnTabChi.FontWeight = FontWeights.SemiBold;

                borderHeaderIcon.Background = new SolidColorBrush(Color.FromRgb(235, 248, 240));
                iconHeader.Stroke = new SolidColorBrush(Color.FromRgb(22, 163, 74));
                iconHeader.Kind = "TrendingUp";
                borderAccentBar.Background = new SolidColorBrush(Color.FromRgb(22, 163, 74));
            }
            else
            {
                // CHI TIÊU: Theme Cam Đỏ Finova
                btnTabChi.Background = new SolidColorBrush(Color.FromRgb(232, 71, 42));
                btnTabChi.Foreground = Brushes.White;
                btnTabChi.FontWeight = FontWeights.Bold;

                btnTabThu.Background = Brushes.Transparent;
                btnTabThu.Foreground = new SolidColorBrush(Color.FromRgb(22, 163, 74));
                btnTabThu.FontWeight = FontWeights.SemiBold;

                borderHeaderIcon.Background = new SolidColorBrush(Color.FromRgb(255, 240, 237));
                iconHeader.Stroke = new SolidColorBrush(Color.FromRgb(232, 71, 42));
                iconHeader.Kind = "TrendingDown";
                borderAccentBar.Background = new SolidColorBrush(Color.FromRgb(232, 71, 42));
            }
        }

        private void BtnQuickAmount_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                if (decimal.TryParse(btn.Tag.ToString(), out decimal val))
                {
                    CurrencyInputHelper.SetAmount(txtSoTien, val);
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

        /// <summary>
        /// Xử lý lưu giao dịch: kiểm tra hợp lệ dữ liệu form và thực thi lưu dữ liệu vào cơ sở dữ liệu.
        /// Nút lưu được vô hiệu hóa tạm thời để ngăn ngừa tạo giao dịch trùng lặp khi nhấn liên tục.
        /// </summary>
        private void BtnSubmit_Click(object sender, RoutedEventArgs e)
        {
            int currentUserId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (currentUserId <= 0)
            {
                Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.", "Cảnh báo", this);
                return;
            }

            // 1. Kiểm tra toàn bộ dữ liệu nhập trên form
            if (!ValidateFormData(out int maTaiKhoan, out int maDanhMuc, out decimal soTien, out DateTime ngayGiaoDich, out string noiDungCombined))
            {
                return;
            }

            // 2. Thực thi lưu giao dịch (với khóa nút chống double-submit)
            btnSubmit.IsEnabled = false;
            try
            {
                ExecuteSaveTransaction(currentUserId, maTaiKhoan, maDanhMuc, soTien, ngayGiaoDich, noiDungCombined);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                Controls.CustomMessageBox.ShowError(ex.Message, "Lỗi thực hiện", this);
            }
            finally
            {
                btnSubmit.IsEnabled = true;
            }
        }

        /// <summary>
        /// Kiểm tra tính hợp lệ của các trường trên form: nội dung, số tiền, tài khoản, danh mục và ngày giao dịch.
        /// </summary>
        private bool ValidateFormData(out int maTaiKhoan, out int maDanhMuc, out decimal soTien, out DateTime ngayGiaoDich, out string noiDungCombined)
        {
            maTaiKhoan = 0;
            maDanhMuc = 0;
            soTien = 0;
            ngayGiaoDich = DateTime.Today;
            noiDungCombined = string.Empty;

            // Kiểm tra nội dung giao dịch: bắt buộc, chặn ký tự đặc biệt nhưng cho phép chữ, số và khoảng trắng
            if (!InputValidationHelper.ValidateAlphaNumericText(txtNoiDung.Text, out string errNoiDung, "Nội dung giao dịch", minLength: 1, maxLength: 255))
            {
                Controls.CustomMessageBox.ShowWarning(errNoiDung, "Cảnh báo", this);
                txtNoiDung.Focus();
                return false;
            }

            // Kiểm tra ghi chú (nếu có nhập): chặn ký tự đặc biệt
            if (!string.IsNullOrWhiteSpace(txtGhiChu.Text))
            {
                if (!ValidationRegex.IsAlphaNumericWithSpace(txtGhiChu.Text.Trim()))
                {
                    Controls.CustomMessageBox.ShowWarning("Ghi chú không được chứa ký tự đặc biệt (chỉ cho phép chữ cái, số và khoảng trắng).", "Cảnh báo", this);
                    txtGhiChu.Focus();
                    return false;
                }
            }

            // Kiểm tra số tiền phải lớn hơn 0
            if (!InputValidationHelper.ValidatePositiveNumber(txtSoTien.Text, "Số tiền", out decimal parsedSoTien, out string errSoTien))
            {
                Controls.CustomMessageBox.ShowWarning(errSoTien, "Cảnh báo", this);
                txtSoTien.Focus();
                return false;
            }
            soTien = parsedSoTien;

            // Kiểm tra tài khoản
            if (cboTaiKhoan.SelectedValue == null || !int.TryParse(cboTaiKhoan.SelectedValue.ToString(), out int parsedTk) || parsedTk <= 0)
            {
                Controls.CustomMessageBox.ShowWarning("Vui lòng chọn tài khoản giao dịch hợp lệ.", "Cảnh báo", this);
                cboTaiKhoan.Focus();
                return false;
            }
            maTaiKhoan = parsedTk;

            // Kiểm tra danh mục
            if (cboDanhMuc.SelectedValue == null || !int.TryParse(cboDanhMuc.SelectedValue.ToString(), out int parsedDm) || parsedDm <= 0)
            {
                Controls.CustomMessageBox.ShowWarning("Vui lòng chọn danh mục cho giao dịch.", "Cảnh báo", this);
                cboDanhMuc.Focus();
                return false;
            }
            maDanhMuc = parsedDm;

            // Kiểm tra ngày giao dịch
            ngayGiaoDich = dpNgayGiaoDich.SelectedDate ?? DateTime.Today;

            // Ghép nội dung kèm ghi chú nếu có
            string baseNoiDung = txtNoiDung.Text.Trim();
            string ghiChu = txtGhiChu.Text?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(ghiChu) && !baseNoiDung.Contains(ghiChu))
            {
                baseNoiDung = $"{baseNoiDung} ({ghiChu})";
            }
            if (baseNoiDung.Length > 255)
            {
                baseNoiDung = baseNoiDung.Substring(0, 255);
            }
            noiDungCombined = baseNoiDung;

            return true;
        }

        /// <summary>
        /// Thực thi cập nhật hoặc thêm mới đối tượng giao dịch thông qua GiaoDichBUS.
        /// </summary>
        private void ExecuteSaveTransaction(int currentUserId, int maTaiKhoan, int maDanhMuc, decimal soTien, DateTime ngayGiaoDich, string noiDung)
        {
            if (_editingItem != null)
            {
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
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }
    }
}
