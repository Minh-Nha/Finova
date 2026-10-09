using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BUS;
using DTO;
using GUI.Helpers;

namespace GUI.Views
{
    public partial class ThemDanhMucWindow : Window
    {
        private readonly DanhMucBUS _danhMucBUS;

        public bool IsAdded { get; private set; } = false;

        public ThemDanhMucWindow()
        {
            InitializeComponent();
            _danhMucBUS = new DanhMucBUS();

            Loaded += (s, e) =>
            {
                txtTenDanhMuc.Focus();
            };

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

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                lblError.Text = "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.";
                lblError.Visibility = Visibility.Visible;
                Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.", "Cảnh báo", this);
                return;
            }

            // 1. Validate Tên danh mục
            string tenDanhMuc = txtTenDanhMuc.Text?.Trim() ?? string.Empty;
            if (!InputValidationHelper.ValidateRequiredText(tenDanhMuc, "Tên danh mục", out string err, minLength: 2, maxLength: 100))
            {
                lblError.Text = err;
                lblError.Visibility = Visibility.Visible;
                txtTenDanhMuc.Focus();
                return;
            }

            // 2. Lấy Loại giao dịch (THU / CHI)
            string loai = (rbLoaiThu.IsChecked == true) ? "THU" : "CHI";

            // 3. Lấy Nhóm danh mục (CỐ ĐỊNH / KHÁC)
            string nhom = (rbNhomCoDinh.IsChecked == true) ? "CO_DINH" : "KHAC";

            // 4. Lấy Biểu tượng
            string bieuTuong = "KHAC";
            if (cboBieuTuong.SelectedItem is ComboBoxItem item && item.Tag != null)
            {
                bieuTuong = item.Tag.ToString()!;
            }

            var dto = new DanhMucDTO
            {
                MaNguoiDung = userId,
                TenDanhMuc = tenDanhMuc,
                Loai = loai,
                NhomDanhMuc = nhom,
                BieuTuong = bieuTuong,
                TrangThai = true
            };

            bool success = _danhMucBUS.Insert(dto, out string busError);
            if (!success)
            {
                lblError.Text = busError;
                lblError.Visibility = Visibility.Visible;
                Controls.CustomMessageBox.ShowWarning(busError, "Cảnh báo", this);
                return;
            }

            IsAdded = true;
            Controls.CustomMessageBox.ShowSuccess("Thêm danh mục mới thành công!", "Thông báo", this);
            this.DialogResult = true;
            this.Close();
        }
    }
}
