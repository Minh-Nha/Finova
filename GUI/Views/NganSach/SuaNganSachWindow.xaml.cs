using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using BUS;
using DTO;
using GUI.Helpers;

namespace GUI.Views
{
    public partial class SuaNganSachWindow : Window
    {
        private readonly NganSachBUS _nganSachBUS;
        private readonly DanhMucBUS _danhMucBUS;
        private NganSachDTO? _nganSach;

        public bool IsUpdated { get; private set; } = false;

        public SuaNganSachWindow(NganSachDTO? nganSach = null)
        {
            InitializeComponent();
            _nganSachBUS = new NganSachBUS();
            _danhMucBUS = new DanhMucBUS();
            _nganSach = nganSach;

            CurrencyInputHelper.Attach(txtHanMuc);

            Loaded += SuaNganSachWindow_Loaded;

            txtTenNganSach.TextChanged += (s, e) => ClearError();
            txtHanMuc.TextChanged += (s, e) => ClearError();

            this.KeyDown += (s, e) =>
            {
                if (e.Key == Key.Escape)
                {
                    BtnClose_Click(this, new RoutedEventArgs());
                }
            };
        }

        private void SuaNganSachWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCategories();

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (_nganSach != null && userId > 0)
            {
                var fresh = _nganSachBUS.GetById(_nganSach.MaNganSach, userId);
                if (fresh != null)
                {
                    _nganSach = fresh;
                    BindData(_nganSach);
                }
                else
                {
                    ShowError("Không tìm thấy thông tin ngân sách hoặc đã bị xóa.");
                    Controls.CustomMessageBox.ShowError("Không tìm thấy thông tin ngân sách hoặc đã bị xóa.", "Lỗi", this);
                    this.DialogResult = false;
                    this.Close();
                }
            }
        }

        public void SetNganSach(NganSachDTO dto)
        {
            _nganSach = dto;
            if (IsLoaded)
            {
                BindData(dto);
            }
        }

        private void LoadCategories()
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            var categories = _danhMucBUS.GetList(userId, null, true, null, null)
                .FindAll(c => c.ApDungNganSach || (_nganSach != null && c.MaDanhMuc == _nganSach.MaDanhMuc));

            cboDanhMuc.ItemsSource = categories;
            cboDanhMuc.DisplayMemberPath = "TenHienThi";
            cboDanhMuc.SelectedValuePath = "MaDanhMuc";
        }

        private void BindData(NganSachDTO dto)
        {
            txtTenNganSach.Text = dto.TenNganSach;
            cboDanhMuc.SelectedValue = dto.MaDanhMuc;
            dpNgayBatDau.SelectedDate = dto.NgayBatDau;
            dpNgayKetThuc.SelectedDate = dto.NgayKetThuc;
            CurrencyInputHelper.SetAmount(txtHanMuc, dto.TongNganSach);

            tbDaChi.Text = dto.DaChiFormatted;
            tbTyLe.Text = dto.TyLeSuDungFormatted;

            try
            {
                tbTyLe.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(dto.TrangThaiBadgeColor));
            }
            catch
            {
                tbTyLe.Foreground = Brushes.ForestGreen;
            }
        }

        private void CboDanhMuc_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ClearError();
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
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

        private bool _isSaving = false;

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (_isSaving) return;
            _isSaving = true;
            btnSave.IsEnabled = false;

            try
            {
                ClearError();

                if (_nganSach == null)
                {
                    ShowError("Không tìm thấy thông tin ngân sách cần chỉnh sửa.");
                    Controls.CustomMessageBox.ShowError("Không tìm thấy thông tin ngân sách cần chỉnh sửa.", "Lỗi", this);
                    return;
                }

                int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                if (userId <= 0)
                {
                    ShowError("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.");
                    Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.", "Cảnh báo", this);
                    return;
                }

                // 1. Kiểm tra danh mục
                if (cboDanhMuc.SelectedValue == null || !(cboDanhMuc.SelectedValue is int catId) || catId <= 0)
                {
                    ShowError("Vui lòng chọn danh mục chi tiêu cho ngân sách.");
                    cboDanhMuc.Focus();
                    return;
                }

                // 2. Validate Tên ngân sách
                string name = txtTenNganSach.Text?.Trim() ?? string.Empty;
                if (!InputValidationHelper.ValidateRequiredText(name, "Tên ngân sách", out string errName, minLength: 2, maxLength: 100))
                {
                    ShowError(errName);
                    txtTenNganSach.Focus();
                    return;
                }

                // 3. Validate Ngày
                if (!dpNgayBatDau.SelectedDate.HasValue)
                {
                    ShowError("Vui lòng chọn ngày bắt đầu ngân sách.");
                    dpNgayBatDau.Focus();
                    return;
                }

                if (!dpNgayKetThuc.SelectedDate.HasValue)
                {
                    ShowError("Vui lòng chọn ngày kết thúc ngân sách.");
                    dpNgayKetThuc.Focus();
                    return;
                }

                DateTime startDate = dpNgayBatDau.SelectedDate.Value.Date;
                DateTime endDate = dpNgayKetThuc.SelectedDate.Value.Date;

                if (startDate > endDate)
                {
                    ShowError("Ngày bắt đầu không được sau ngày kết thúc.");
                    return;
                }

                // 4. Validate Hạn mức
                string limitStr = txtHanMuc.Text?.Trim() ?? string.Empty;
                if (!InputValidationHelper.ValidatePositiveNumber(limitStr, "Hạn mức ngân sách", out decimal limit, out string errLimit))
                {
                    ShowError(errLimit);
                    txtHanMuc.Focus();
                    return;
                }

                var updateDto = new NganSachDTO
                {
                    MaNganSach = _nganSach.MaNganSach,
                    MaChiTiet = _nganSach.MaChiTiet,
                    MaNguoiDung = userId,
                    TenNganSach = name,
                    MaDanhMuc = catId,
                    NgayBatDau = startDate,
                    NgayKetThuc = endDate,
                    TongNganSach = limit,
                    TrangThai = true
                };

                bool success = _nganSachBUS.Update(updateDto, out string busError);
                if (!success)
                {
                    ShowError(busError);
                    Controls.CustomMessageBox.ShowWarning(busError, "Không thể cập nhật ngân sách", this);
                    return;
                }

                _nganSach.TenNganSach = name;
                _nganSach.MaDanhMuc = catId;
                _nganSach.NgayBatDau = startDate;
                _nganSach.NgayKetThuc = endDate;
                _nganSach.TongNganSach = limit;

                IsUpdated = true;
                Controls.CustomMessageBox.ShowSuccess("Cập nhật ngân sách thành công!", "Thông báo", this);
                this.DialogResult = true;
                this.Close();
            }
            finally
            {
                _isSaving = false;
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
            if (lblError != null && lblError.Visibility == Visibility.Visible)
            {
                lblError.Text = string.Empty;
                lblError.Visibility = Visibility.Collapsed;
            }
        }
    }
}
