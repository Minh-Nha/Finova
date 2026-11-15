using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BUS;
using DTO;

namespace GUI.Views
{
    public partial class TaoDinhKyWindow : Window
    {
        private readonly DinhKyBUS _dinhKyBUS;
        private readonly TaiKhoanBUS _taiKhoanBUS;
        private readonly DanhMucBUS _danhMucBUS;
        private List<TaiKhoanDTO> _taiKhoanList = new();
        private List<DanhMucDTO> _danhMucList = new();

        public TaoDinhKyWindow()
        {
            InitializeComponent();
            _dinhKyBUS = new DinhKyBUS();
            _taiKhoanBUS = new TaiKhoanBUS();
            _danhMucBUS = new DanhMucBUS();

            Helpers.CurrencyInputHelper.Attach(txtSoTien);
            Helpers.InputValidationHelper.AttachNumericOnly(txtTongSoLanLap);

            dpNgayBatDau.SelectedDate = DateTime.Today;

            Loaded += TaoDinhKyWindow_Loaded;

            txtTenGiaoDich.TextChanged += (s, e) => ClearError();
            txtSoTien.TextChanged += (s, e) => ClearError();
        }

        private void TaoDinhKyWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0) return;

            _taiKhoanList = _taiKhoanBUS.GetByUser(userId).Where(t => t.TrangThai).ToList();
            cbTaiKhoanNguon.ItemsSource = _taiKhoanList;
            cbTaiKhoanDich.ItemsSource = _taiKhoanList;

            if (_taiKhoanList.Count > 0)
            {
                cbTaiKhoanNguon.SelectedIndex = 0;
                if (_taiKhoanList.Count > 1)
                    cbTaiKhoanDich.SelectedIndex = 1;
                else
                    cbTaiKhoanDich.SelectedIndex = 0;
            }

            ReloadCategories();
        }

        private void ReloadCategories()
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0) return;

            _danhMucList = _danhMucBUS.GetByUser(userId).Where(d => d.TrangThai).ToList();
            cbDanhMuc.ItemsSource = _danhMucList;
            if (_danhMucList.Count > 0 && cbDanhMuc.SelectedIndex < 0)
            {
                cbDanhMuc.SelectedIndex = 0;
            }
        }

        private void Loai_Checked(object sender, RoutedEventArgs e)
        {
            if (panelTaiKhoanDich == null || panelDanhMuc == null) return;

            if (rbChuyenTien.IsChecked == true)
            {
                lblTaiKhoanNguon.Text = "Tài khoản nguồn (Trừ tiền) *";
                panelTaiKhoanDich.Visibility = Visibility.Visible;
                panelDanhMuc.Visibility = Visibility.Collapsed;
            }
            else
            {
                lblTaiKhoanNguon.Text = "Tài khoản thanh toán *";
                panelTaiKhoanDich.Visibility = Visibility.Collapsed;
                panelDanhMuc.Visibility = Visibility.Visible;
                ReloadCategories();
            }
            ClearError();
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
            ClearError();

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                ShowError("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.");
                return;
            }

            string ten = txtTenGiaoDich.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(ten))
            {
                ShowError("Vui lòng nhập tên giao dịch định kỳ.");
                txtTenGiaoDich.Focus();
                return;
            }

            if (ten.Length > 100)
            {
                ShowError("Tên giao dịch định kỳ không được vượt quá 100 ký tự.");
                txtTenGiaoDich.Focus();
                return;
            }

            if (!Helpers.CurrencyInputHelper.TryParse(txtSoTien.Text, out decimal soTien) || soTien <= 0)
            {
                ShowError("Số tiền phải lớn hơn 0.");
                txtSoTien.Focus();
                return;
            }

            if (cbTaiKhoanNguon.SelectedValue == null)
            {
                ShowError("Vui lòng chọn tài khoản thanh toán.");
                cbTaiKhoanNguon.Focus();
                return;
            }
            int maTaiKhoanNguon = Convert.ToInt32(cbTaiKhoanNguon.SelectedValue);

            string loai = "CHI";
            int? maTaiKhoanDich = null;
            int? maDanhMuc = null;

            if (rbThuNhap.IsChecked == true)
            {
                loai = "THU";
            }
            else if (rbChuyenTien.IsChecked == true)
            {
                loai = "CHUYEN_TIEN";
            }

            if (loai == "CHUYEN_TIEN")
            {
                if (cbTaiKhoanDich.SelectedValue == null)
                {
                    ShowError("Vui lòng chọn tài khoản nhận tiền.");
                    cbTaiKhoanDich.Focus();
                    return;
                }
                maTaiKhoanDich = Convert.ToInt32(cbTaiKhoanDich.SelectedValue);

                if (maTaiKhoanNguon == maTaiKhoanDich)
                {
                    ShowError("Tài khoản nguồn và tài khoản nhận không được trùng nhau.");
                    cbTaiKhoanDich.Focus();
                    return;
                }
            }
            else
            {
                if (cbDanhMuc.SelectedValue == null)
                {
                    ShowError("Vui lòng chọn danh mục cho giao dịch định kỳ.");
                    cbDanhMuc.Focus();
                    return;
                }
                maDanhMuc = Convert.ToInt32(cbDanhMuc.SelectedValue);
            }

            string tanSuat = "HANG_THANG";
            if (cbTanSuat.SelectedItem is ComboBoxItem item && item.Tag != null)
            {
                tanSuat = item.Tag.ToString()!;
            }

            DateTime ngayBatDau = dpNgayBatDau.SelectedDate ?? DateTime.Today;
            DateTime? ngayKetThuc = dpNgayKetThuc.SelectedDate;

            if (ngayKetThuc.HasValue && ngayKetThuc.Value.Date < ngayBatDau.Date)
            {
                ShowError("Ngày kết thúc không được sớm hơn ngày bắt đầu.");
                dpNgayKetThuc.Focus();
                return;
            }

            int? tongSoLan = null;
            if (!string.IsNullOrWhiteSpace(txtTongSoLanLap.Text))
            {
                if (int.TryParse(txtTongSoLanLap.Text.Trim(), out int lap) && lap > 0)
                {
                    tongSoLan = lap;
                }
                else
                {
                    ShowError("Số lần lặp tối đa phải là số nguyên dương.");
                    txtTongSoLanLap.Focus();
                    return;
                }
            }

            string ghiChu = txtGhiChu.Text?.Trim() ?? string.Empty;
            if (ghiChu.Length > 255)
            {
                ShowError("Ghi chú không được vượt quá 255 ký tự.");
                txtGhiChu.Focus();
                return;
            }

            var dto = new DinhKyDTO
            {
                MaNguoiDung = userId,
                TenGiaoDich = ten,
                Loai = loai,
                SoTien = soTien,
                TaiKhoanNguon = maTaiKhoanNguon,
                TaiKhoanDich = maTaiKhoanDich,
                MaDanhMuc = maDanhMuc,
                TanSuat = tanSuat,
                NgayBatDau = ngayBatDau,
                NgayTiepTheo = ngayBatDau,
                NgayKetThuc = ngayKetThuc,
                TongSoLanLap = tongSoLan,
                GhiChu = ghiChu,
                TrangThaiText = "HOAT_DONG",
                TrangThai = true
            };

            btnSave.IsEnabled = false;
            try
            {
                bool success = _dinhKyBUS.ThemDinhKy(dto, out string error);
                if (!success)
                {
                    ShowError(error);
                    return;
                }

                this.DialogResult = true;
                this.Close();
            }
            finally
            {
                btnSave.IsEnabled = true;
            }
        }

        private void ShowError(string message)
        {
            if (lblError != null)
            {
                lblError.Text = message;
                lblError.Visibility = Visibility.Visible;
            }
        }

        private void ClearError()
        {
            if (lblError != null)
            {
                lblError.Visibility = Visibility.Collapsed;
            }
        }
    }
}
