using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using BUS;
using DTO;

namespace GUI.Views
{
    /// <summary>
    /// Giao diện quản lý danh mục thu chi cá nhân:
    /// Cho phép xem thống kê, tìm kiếm, lọc theo nhóm (Cố định/Khác),
    /// sắp xếp, thêm mới, sửa, xóa và bật/tắt trạng thái hoạt động.
    /// </summary>
    public partial class DanhMucView : UserControl
    {
        private readonly DanhMucBUS _danhMucBUS;
        private string _currentSortBy = "NHIEU_DUNG_NHAT";
        private bool? _currentStatus;
        private CancellationTokenSource? _searchDebounce;
        private int _loadVersion;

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

        /// <summary>
        /// Nạp toàn bộ dữ liệu danh mục và thẻ thống kê trên background thread để giữ độ mượt mà của giao diện.
        /// </summary>
        public async void LoadData()
        {
            int loadVersion = Interlocked.Increment(ref _loadVersion);
            try
            {
                int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                if (userId <= 0)
                {
                    ResetEmptyView();
                    return;
                }

                // 1. Xác định tiêu chí lọc & từ khóa tìm kiếm
                ApplyFilterCriteria(out string? nhom, out string? keyword);

                // 2. Truy vấn dữ liệu danh mục và thống kê bất đồng bộ
                var (list, stats) = await Task.Run(() => 
                    (_danhMucBUS.GetList(userId, nhom, _currentStatus, keyword, _currentSortBy),
                     _danhMucBUS.GetStatistics(userId)));

                if (loadVersion != _loadVersion)
                    return;

                // 3. Cập nhật thẻ thống kê
                UpdateStatCards(stats);

                // 4. Phân nhóm danh mục và hiển thị
                UpdateCategoryListsAndVisibility(list, nhom);
            }
            catch (Exception ex)
            {
                if (loadVersion != _loadVersion)
                    return;

                var mainWindow = Window.GetWindow(this) as MainWindow;
                Controls.CustomMessageBox.ShowError("Lỗi khi tải dữ liệu danh mục: " + ex.Message, "Lỗi", mainWindow);
            }
        }

        /// <summary>
        /// Lấy thông tin nhóm danh mục (Cố định / Khác / Tất cả) và từ khóa tìm kiếm.
        /// </summary>
        private void ApplyFilterCriteria(out string? nhom, out string? keyword)
        {
            nhom = null;
            if (rbFilterCoDinh.IsChecked == true)
            {
                nhom = "CO_DINH";
            }
            else if (rbFilterKhac.IsChecked == true)
            {
                nhom = "KHAC";
            }

            keyword = txtSearch?.Text?.Trim();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                keyword = null;
            }
        }

        /// <summary>
        /// Cập nhật số liệu hiển thị trên 4 thẻ thống kê tổng quan.
        /// </summary>
        private void UpdateStatCards(DanhMucThongKeDTO stats)
        {
            tbTongDanhMuc.Text = stats.TongDanhMuc.ToString();
            tbDangHoatDong.Text = stats.DangHoatDong.ToString();
            tbDanhMucCoDinh.Text = stats.DanhMucCoDinh.ToString();
            tbDanhMucKhac.Text = stats.DanhMucKhac.ToString();
        }

        /// <summary>
        /// Tách danh mục thành 2 danh sách Cố định và Khác, sau đó cập nhật ItemsSource và điều khiển vùng hiển thị.
        /// </summary>
        private void UpdateCategoryListsAndVisibility(List<DanhMucDTO> list, string? nhom)
        {
            var coDinhList = list.Where(c => c.IsCoDinh).ToList();
            var khacList = list.Where(c => !c.IsCoDinh).ToList();

            icDanhMucCoDinh.ItemsSource = coDinhList;
            icDanhMucKhac.ItemsSource = khacList;

            tbBadgeCoDinh.Text = coDinhList.Count.ToString();
            tbBadgeKhac.Text = khacList.Count.ToString();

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

        private void ResetEmptyView()
        {
            icDanhMucCoDinh.ItemsSource = null;
            icDanhMucKhac.ItemsSource = null;
            tbTongDanhMuc.Text = "0";
            tbDangHoatDong.Text = "0";
            tbDanhMucCoDinh.Text = "0";
            tbDanhMucKhac.Text = "0";
            pnlEmptyState.Visibility = Visibility.Visible;
        }

        private void Filter_Checked(object sender, RoutedEventArgs e)
        {
            if (IsLoaded)
            {
                LoadData();
            }
        }

        private async void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (tbSearchPlaceholder != null)
            {
                tbSearchPlaceholder.Visibility = string.IsNullOrEmpty(txtSearch.Text) ? Visibility.Visible : Visibility.Collapsed;
            }

            if (!IsLoaded) return;

            _searchDebounce?.Cancel();
            _searchDebounce?.Dispose();
            _searchDebounce = new CancellationTokenSource();

            try
            {
                await Task.Delay(300, _searchDebounce.Token);
                LoadData();
            }
            catch (TaskCanceledException)
            {
                // Người dùng tiếp tục nhập; bỏ truy vấn cũ.
            }
        }

        private void StatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is not ComboBox combo || combo.SelectedItem is not ComboBoxItem item)
                return;

            _currentStatus = item.Tag?.ToString() switch
            {
                "ACTIVE" => true,
                "INACTIVE" => false,
                _ => null
            };

            if (IsLoaded)
                LoadData();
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
            if (sender is not FrameworkElement element || element.Tag is not DanhMucDTO dto)
                return;

            var mainWindow = Window.GetWindow(this) as MainWindow;

            // Kiểm tra danh mục hệ thống mặc định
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

        private void BtnToggleStatus_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not FrameworkElement element || element.Tag is not DanhMucDTO dto)
                return;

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
