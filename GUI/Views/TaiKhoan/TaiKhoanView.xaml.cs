using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BUS;
using DTO;

namespace GUI.Views
{
    public partial class TaiKhoanView : UserControl
    {
        private readonly TaiKhoanBUS _taiKhoanBUS;
        private List<TaiKhoanDTO> _allAccounts = new List<TaiKhoanDTO>();
        private string _currentTab = "ALL";

        public TaiKhoanView()
        {
            InitializeComponent();
            _taiKhoanBUS = new TaiKhoanBUS();
            this.Loaded += TaiKhoanView_Loaded;
        }

        private void TaiKhoanView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        public void LoadData()
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                // Nếu chưa có session (ví dụ chạy trực tiếp), không crash
                _allAccounts = new List<TaiKhoanDTO>();
                UpdateUI(new TaiKhoanOverviewDTO());
                return;
            }

            try
            {
                // 1. Lấy danh sách tài khoản
                _allAccounts = _taiKhoanBUS.GetByUser(userId);

                // 2. Lấy số liệu tổng quan
                var overview = _taiKhoanBUS.GetTongSoDu(userId);

                // 3. Cập nhật giao diện
                UpdateUI(overview);
            }
            catch (Exception ex)
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                Controls.CustomMessageBox.ShowError("Lỗi khi tải dữ liệu tài khoản: " + ex.Message, "Lỗi kết nối", mainWindow);
            }
        }

        private void UpdateUI(TaiKhoanOverviewDTO overview)
        {
            // Cập nhật thẻ tổng số dư
            tbTongSoDuSub.Text = $"Tổng số dư — {overview.SoTaiKhoan} tài khoản";
            tbTongSoDu.Text = overview.TongSoDuFormatted;

            // Cập nhật 3 ô phân loại tài sản
            tbTienMatAmount.Text = overview.TienMatFormatted;
            tbTienMatPercent.Text = $"{overview.PhanTramTienMat}% tổng tài sản";

            tbNganHangAmount.Text = overview.NganHangFormatted;
            tbNganHangPercent.Text = $"{overview.PhanTramNganHang}% tổng tài sản";

            tbViDienTuAmount.Text = overview.ViDienTuFormatted;
            tbViDienTuPercent.Text = $"{overview.PhanTramViDienTu}% tổng tài sản";

            // Cập nhật Donut Chart & Legend
            tbDonutTongSoDu.Text = overview.TongSoDuShort;
            tbLegendNganHang.Text = overview.NganHangFormatted;
            tbLegendTienMat.Text = overview.TienMatFormatted;
            tbLegendViDienTu.Text = overview.ViDienTuFormatted;

            // Lọc và hiển thị danh sách
            ApplyFilterAndSearch();
        }

        private void ApplyFilterAndSearch()
        {
            var query = _allAccounts.AsEnumerable();

            // 1. Lọc theo tab loại tài khoản
            if (_currentTab == "TIEN_MAT")
            {
                query = query.Where(x => x.LoaiTaiKhoanFormatted == "Tiền mặt");
            }
            else if (_currentTab == "NGAN_HANG")
            {
                query = query.Where(x => x.LoaiTaiKhoanFormatted == "Ngân hàng");
            }
            else if (_currentTab == "VI_DIEN_TU")
            {
                query = query.Where(x => x.LoaiTaiKhoanFormatted == "Ví điện tử");
            }

            // 2. Lọc theo từ khóa tìm kiếm
            string keyword = txtSearch.Text?.Trim().ToLowerInvariant() ?? "";
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x =>
                    (x.TenTaiKhoan != null && x.TenTaiKhoan.ToLowerInvariant().Contains(keyword)) ||
                    (x.TenNganHang != null && x.TenNganHang.ToLowerInvariant().Contains(keyword)) ||
                    (x.SoTaiKhoan != null && x.SoTaiKhoan.ToLowerInvariant().Contains(keyword)));
            }

            var filteredList = query.ToList();

            if (filteredList.Count == 0)
            {
                borderEmptyState.Visibility = Visibility.Visible;
                icTaiKhoanList.Visibility = Visibility.Collapsed;
            }
            else
            {
                borderEmptyState.Visibility = Visibility.Collapsed;
                icTaiKhoanList.Visibility = Visibility.Visible;
                icTaiKhoanList.ItemsSource = filteredList;
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilterAndSearch();
        }

        private void btnTab_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                _currentTab = btn.Tag.ToString() ?? "ALL";

                // Đổi style active cho các nút tab
                var activeStyle = (Style)FindResource("FilterTabActiveStyle");
                var normalStyle = (Style)FindResource("FilterTabStyle");

                btnTabAll.Style = _currentTab == "ALL" ? activeStyle : normalStyle;
                btnTabTienMat.Style = _currentTab == "TIEN_MAT" ? activeStyle : normalStyle;
                btnTabNganHang.Style = _currentTab == "NGAN_HANG" ? activeStyle : normalStyle;
                btnTabViDienTu.Style = _currentTab == "VI_DIEN_TU" ? activeStyle : normalStyle;

                ApplyFilterAndSearch();
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.ShowOverlay();
            try
            {
                TaiKhoanAddWindow addWin = new TaiKhoanAddWindow();
                addWin.Owner = mainWindow;
                if (addWin.ShowDialog() == true)
                {
                    LoadData();
                }
            }
            finally
            {
                mainWindow?.HideOverlay();
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null && int.TryParse(btn.Tag.ToString(), out int maTaiKhoan))
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                mainWindow?.ShowOverlay();
                try
                {
                    TaiKhoanEditWindow editWin = new TaiKhoanEditWindow(maTaiKhoan);
                    editWin.Owner = mainWindow;
                    if (editWin.ShowDialog() == true)
                    {
                        LoadData();
                    }
                }
                finally
                {
                    mainWindow?.HideOverlay();
                }
            }
        }

        private void btnDetail_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null && int.TryParse(btn.Tag.ToString(), out int maTaiKhoan))
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                mainWindow?.ShowOverlay();
                try
                {
                    TaiKhoanDetailWindow detailWin = new TaiKhoanDetailWindow(maTaiKhoan);
                    detailWin.Owner = mainWindow;
                    detailWin.ShowDialog();
                }
                finally
                {
                    mainWindow?.HideOverlay();
                }
            }
        }

        private void btnNapTien_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null && int.TryParse(btn.Tag.ToString(), out int maTaiKhoan))
            {
                var tk = _allAccounts.FirstOrDefault(x => x.MaTaiKhoan == maTaiKhoan);
                if (tk == null) return;

                var mainWindow = Window.GetWindow(this) as MainWindow;
                mainWindow?.ShowOverlay();
                try
                {
                    NapTienWindow napTienWindow = new NapTienWindow(tk);
                    napTienWindow.Owner = mainWindow;
                    if (napTienWindow.ShowDialog() == true)
                    {
                        LoadData();
                    }
                }
                finally
                {
                    mainWindow?.HideOverlay();
                }
            }
        }

        private void btnRutTien_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null && int.TryParse(btn.Tag.ToString(), out int maTaiKhoan))
            {
                var tk = _allAccounts.FirstOrDefault(x => x.MaTaiKhoan == maTaiKhoan);
                if (tk == null) return;

                var mainWindow = Window.GetWindow(this) as MainWindow;
                mainWindow?.ShowOverlay();
                try
                {
                    RutTienWindow rutTienWindow = new RutTienWindow(tk);
                    rutTienWindow.Owner = mainWindow;
                    if (rutTienWindow.ShowDialog() == true)
                    {
                        LoadData();
                    }
                }
                finally
                {
                    mainWindow?.HideOverlay();
                }
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null && int.TryParse(btn.Tag.ToString(), out int maTaiKhoan))
            {
                var tk = _allAccounts.FirstOrDefault(x => x.MaTaiKhoan == maTaiKhoan);
                if (tk == null) return;

                var mainWindow = Window.GetWindow(this) as MainWindow;
                mainWindow?.ShowOverlay();
                try
                {
                    bool confirmed = Controls.CustomMessageBox.ShowConfirm(
                        $"Bạn có chắc chắn muốn xóa tài khoản '{tk.TenTaiKhoan}' không?",
                        "Xác nhận xóa tài khoản",
                        "Xóa tài khoản",
                        mainWindow,
                        isDanger: true);

                    if (confirmed)
                    {
                        int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                        try
                        {
                            _taiKhoanBUS.Delete(userId, maTaiKhoan);
                            Controls.CustomMessageBox.ShowSuccess("Đã xóa tài khoản thành công!", "Thông báo", mainWindow);
                            LoadData();
                        }
                        catch (Exception ex)
                        {
                            Controls.CustomMessageBox.ShowError(ex.Message, "Không thể xóa tài khoản", mainWindow);
                        }
                    }
                }
                finally
                {
                    mainWindow?.HideOverlay();
                }
            }
        }
    }
}
