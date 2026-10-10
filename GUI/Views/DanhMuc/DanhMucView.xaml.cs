using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BUS;
using DTO;

namespace GUI.Views
{
    public partial class DanhMucView : UserControl
    {
        private readonly DanhMucBUS _danhMucBUS;
        private string _currentSortBy = "NHIEU_DUNG_NHAT";

        public DanhMucView()
        {
            InitializeComponent();
            _danhMucBUS = new DanhMucBUS();

            Loaded += DanhMucView_Loaded;
        }

        private void DanhMucView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        public async void LoadData()
        {
            try
            {
                int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                if (userId <= 0)
                {
                    icDanhMucCoDinh.ItemsSource = null;
                    icDanhMucKhac.ItemsSource = null;
                    tbTongDanhMuc.Text = "0";
                    tbDangHoatDong.Text = "0";
                    tbDanhMucCoDinh.Text = "0";
                    tbDanhMucKhac.Text = "0";
                    return;
                }

                // 1. Xác định nhóm cần lọc: Tất cả | Cố định | Khác
                string? nhom = null;
                if (rbFilterCoDinh.IsChecked == true)
                {
                    nhom = "CO_DINH";
                }
                else if (rbFilterKhac.IsChecked == true)
                {
                    nhom = "KHAC";
                }

                // 2. Từ khóa tìm kiếm
                string? keyword = txtSearch?.Text?.Trim();
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    keyword = null;
                }

                // 3. Tải danh mục & thống kê trên background thread
                var (list, stats) = await System.Threading.Tasks.Task.Run(() => 
                    (_danhMucBUS.GetList(userId, nhom, null, null, keyword, _currentSortBy),
                     _danhMucBUS.GetStatistics(userId)));

                // 4. Cập nhật Thống kê thẻ (Stat Cards)
                tbTongDanhMuc.Text = stats.TongDanhMuc.ToString();
                tbDangHoatDong.Text = stats.DangHoatDong.ToString();
                tbDanhMucCoDinh.Text = stats.DanhMucCoDinh.ToString();
                tbDanhMucKhac.Text = stats.DanhMucKhac.ToString();

                // 5. Phân tách danh mục theo Nhóm
                var coDinhList = list.Where(c => c.IsCoDinh).ToList();
                var khacList = list.Where(c => !c.IsCoDinh).ToList();

                icDanhMucCoDinh.ItemsSource = coDinhList;
                icDanhMucKhac.ItemsSource = khacList;

                tbBadgeCoDinh.Text = coDinhList.Count.ToString();
                tbBadgeKhac.Text = khacList.Count.ToString();

                // 6. Quản lý hiển thị các vùng và Empty State
                if (nhom == "CO_DINH")
                {
                    secCoDinh.Visibility = Visibility.Visible;
                    secKhac.Visibility = Visibility.Collapsed;
                    pnlEmptyState.Visibility = coDinhList.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
                }
                else if (nhom == "KHAC")
                {
                    secCoDinh.Visibility = Visibility.Collapsed;
                    secKhac.Visibility = Visibility.Visible;
                    pnlEmptyState.Visibility = khacList.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
                }
                else
                {
                    secCoDinh.Visibility = coDinhList.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
                    secKhac.Visibility = khacList.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
                    pnlEmptyState.Visibility = (coDinhList.Count == 0 && khacList.Count == 0) ? Visibility.Visible : Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                Controls.CustomMessageBox.ShowError("Lỗi khi tải dữ liệu danh mục: " + ex.Message, "Lỗi", mainWindow);
            }
        }

        private void Filter_Checked(object sender, RoutedEventArgs e)
        {
            if (IsLoaded)
            {
                LoadData();
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (tbSearchPlaceholder != null)
            {
                tbSearchPlaceholder.Visibility = string.IsNullOrEmpty(txtSearch.Text) ? Visibility.Visible : Visibility.Collapsed;
            }

            if (IsLoaded)
            {
                LoadData();
            }
        }

        private void BtnSortItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                _currentSortBy = btn.Tag?.ToString() ?? "NHIEU_DUNG_NHAT";

                if (btnSort != null)
                {
                    btnSort.IsChecked = false;
                }

                LoadData();
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.ShowOverlay();

            try
            {
                var addWindow = new ThemDanhMucWindow();
                if (mainWindow != null)
                {
                    addWindow.Owner = mainWindow;
                }

                bool? result = addWindow.ShowDialog();
                if (result == true || addWindow.IsAdded)
                {
                    LoadData();
                }
            }
            finally
            {
                mainWindow?.HideOverlay();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.Tag is DanhMucDTO dto)
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                mainWindow?.ShowOverlay();

                try
                {
                    var editWindow = new SuaDanhMucWindow(dto);
                    if (mainWindow != null)
                    {
                        editWindow.Owner = mainWindow;
                    }

                    bool? result = editWindow.ShowDialog();
                    if (result == true || editWindow.IsUpdated)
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

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.Tag is DanhMucDTO dto)
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;

                if (dto.IsSystem)
                {
                    Controls.CustomMessageBox.ShowWarning(
                        $"Danh mục \"{dto.TenDanhMuc}\" là danh mục mặc định của hệ thống.\n\nĐể đảm bảo tính toàn vẹn của cấu trúc thu chi chuẩn, bạn không thể xóa danh mục này. Bạn có thể tắt trạng thái hoạt động nếu không muốn sử dụng.",
                        "Danh mục hệ thống",
                        mainWindow);
                    return;
                }

                int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                if (userId <= 0)
                {
                    Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.", "Cảnh báo", mainWindow);
                    return;
                }

                bool confirmed = Controls.CustomMessageBox.ShowConfirm(
                    $"Bạn có chắc chắn muốn xóa danh mục \"{dto.TenDanhMuc}\"?\n\nLưu ý: Nếu danh mục đã có giao dịch phát sinh, hệ thống sẽ từ chối xóa để bảo vệ tính toàn vẹn của sổ sách tài chính.",
                    "Xác nhận xóa danh mục",
                    "Xóa danh mục",
                    mainWindow,
                    isDanger: true);

                if (confirmed)
                {
                    bool success = _danhMucBUS.Delete(dto.MaDanhMuc, userId, out string err);
                    if (success)
                    {
                        Controls.CustomMessageBox.ShowSuccess($"Đã xóa danh mục \"{dto.TenDanhMuc}\" thành công!", "Thông báo", mainWindow);
                        LoadData();
                    }
                    else
                    {
                        Controls.CustomMessageBox.ShowWarning(err, "Không thể xóa danh mục", mainWindow);
                    }
                }
            }
        }

        private void BtnToggleStatus_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.Tag is DanhMucDTO dto)
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                if (userId <= 0)
                {
                    Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.", "Cảnh báo", mainWindow);
                    return;
                }

                bool newStatus = !dto.TrangThai;
                bool success = _danhMucBUS.ToggleStatus(dto.MaDanhMuc, userId, newStatus, out string err);

                if (success)
                {
                    string statusMsg = newStatus 
                        ? $"Đã bật hoạt động cho danh mục \"{dto.TenDanhMuc}\"!" 
                        : $"Đã tắt hoạt động cho danh mục \"{dto.TenDanhMuc}\"!";
                    Controls.CustomMessageBox.ShowSuccess(statusMsg, "Thông báo", mainWindow);
                    LoadData();
                }
                else
                {
                    Controls.CustomMessageBox.ShowWarning(err, "Cảnh báo", mainWindow);
                }
            }
        }
    }
}
