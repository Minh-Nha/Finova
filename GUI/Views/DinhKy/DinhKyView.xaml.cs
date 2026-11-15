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
    public partial class DinhKyView : UserControl
    {
        private readonly DinhKyBUS _dinhKyBUS;
        private List<DinhKyDTO> _currentList = new();
        private bool _isLoaded = false;
        private int _loadVersion;
        private CancellationTokenSource? _searchDebounce;

        public DinhKyView()
        {
            InitializeComponent();
            _dinhKyBUS = new DinhKyBUS();

            Loaded += DinhKyView_Loaded;
        }

        private async void DinhKyView_Loaded(object sender, RoutedEventArgs e)
        {
            if (!_isLoaded)
            {
                _isLoaded = true;
                // Kiểm tra và thực thi ngầm các lịch đã đến hạn hôm nay
                int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                if (userId > 0)
                {
                    await _dinhKyBUS.KiemTraVaThucThiLichDenHanAsync(userId);
                }
            }

            LoadData();
        }

        public async void LoadData()
        {
            int loadVersion = ++_loadVersion;
            try
            {
                loadingOverlay.Visibility = Visibility.Visible;

                int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                if (userId <= 0)
                {
                    txtTongChi.Text = "0 ₫";
                    txtTongThu.Text = "0 ₫";
                    txtSoHoatDong.Text = "0 lịch";
                    txtSapDenHan.Text = "0 lịch";
                    icRecurringList.ItemsSource = null;
                    pnlEmptyState.Visibility = Visibility.Visible;
                    return;
                }

                var filter = BuildFilter();

                // Tải số liệu & danh sách trên background thread
                var (thongKe, list) = await System.Threading.Tasks.Task.Run(() => 
                    (_dinhKyBUS.GetThongKe(userId), _dinhKyBUS.GetByUser(userId, filter)));

                if (loadVersion != _loadVersion) return;

                _currentList = list;

                txtTongChi.Text = thongKe.TongChiThangFormatted;
                txtTongThu.Text = thongKe.TongThuThangFormatted;
                txtSoHoatDong.Text = $"{thongKe.SoLichHoatDong} lịch";
                txtSapDenHan.Text = $"{thongKe.SoLichSapDenHan} lịch";

                icRecurringList.ItemsSource = _currentList;
                pnlEmptyState.Visibility = _currentList.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                var mainWindow = Window.GetWindow(this);
                Controls.CustomMessageBox.ShowError(
                    "Không thể tải dữ liệu định kỳ: " + ex.Message,
                    "Lỗi dữ liệu",
                    mainWindow);
            }
            finally
            {
                if (loadVersion == _loadVersion)
                    loadingOverlay.Visibility = Visibility.Collapsed;
            }
        }

        private DinhKyFilterDTO BuildFilter()
        {
            var filter = new DinhKyFilterDTO();

            string keyword = txtSearch?.Text?.Trim() ?? string.Empty;
            if (!string.IsNullOrEmpty(keyword))
                filter.Keyword = keyword;

            if (cbFilterLoai?.SelectedItem is ComboBoxItem itemLoai && itemLoai.Tag != null)
            {
                string tag = itemLoai.Tag.ToString()!;
                if (tag != "ALL") filter.Loai = tag;
            }

            if (cbFilterTrangThai?.SelectedItem is ComboBoxItem itemTT && itemTT.Tag != null)
            {
                string tag = itemTT.Tag.ToString()!;
                if (tag != "ALL") filter.TrangThaiText = tag;
            }

            if (cbFilterTanSuat?.SelectedItem is ComboBoxItem itemTS && itemTS.Tag != null)
            {
                string tag = itemTS.Tag.ToString()!;
                if (tag != "ALL") filter.TanSuat = tag;
            }

            return filter;
        }

        private async void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            _searchDebounce?.Cancel();
            _searchDebounce = new CancellationTokenSource();
            try
            {
                await Task.Delay(300, _searchDebounce.Token);
            }
            catch (TaskCanceledException)
            {
                return;
            }
            LoadData();
        }

        private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isLoaded)
            {
                LoadData();
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private async void BtnRunDue_Click(object sender, RoutedEventArgs e)
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0) return;
            loadingOverlay.Visibility = Visibility.Visible;

            try
            {
                var results = await _dinhKyBUS.KiemTraVaThucThiLichDenHanAsync(userId);
                LoadData();

                var mainWindow = Window.GetWindow(this);
                if (results.Count == 0)
                {
                    Controls.CustomMessageBox.ShowSuccess(
                        "Không có lịch định kỳ nào đến hạn cần thực thi hôm nay.",
                        "Quét định kỳ",
                        mainWindow);
                }
                else
                {
                    int successCount = results.Count(r => r.IsSuccess);
                    int failCount = results.Count - successCount;
                    string msg = $"Đã xử lý {results.Count} lịch định kỳ:\n• Thành công: {successCount}\n• Thất bại (thiếu số dư): {failCount}";
                    
                    if (failCount > 0)
                    {
                        Controls.CustomMessageBox.ShowError(msg, "Kết quả quét định kỳ", mainWindow);
                    }
                    else
                    {
                        Controls.CustomMessageBox.ShowSuccess(msg, "Kết quả quét định kỳ", mainWindow);
                    }
                }
            }
            finally
            {
                loadingOverlay.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.ShowOverlay();

            var taoWindow = new TaoDinhKyWindow();
            taoWindow.Owner = mainWindow;
            if (taoWindow.ShowDialog() == true)
            {
                LoadData();
                Controls.CustomMessageBox.ShowSuccess("Đã tạo lịch định kỳ thành công!", "Thông báo", mainWindow);
            }

            mainWindow?.HideOverlay();
        }

        private void BtnViewDetail_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is DinhKyDTO item)
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                mainWindow?.ShowOverlay();

                var detailWindow = new ChiTietDinhKyWindow(item);
                detailWindow.Owner = mainWindow;
                detailWindow.ShowDialog();

                if (detailWindow.HasChanges)
                {
                    LoadData();
                }

                mainWindow?.HideOverlay();
            }
        }

        private void BtnExecuteRow_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is DinhKyDTO item)
            {
                int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                if (userId <= 0) return;
                var mainWindow = Window.GetWindow(this);

                bool confirm = Controls.CustomMessageBox.ShowConfirm(
                    $"Bạn có chắc chắn muốn thực thi ngay kỳ giao dịch '{item.TenGiaoDich}' với số tiền {item.SoTienFormatted} không?",
                    "Xác nhận thực thi",
                    "Thực thi",
                    mainWindow);

                if (confirm)
                {
                    var result = _dinhKyBUS.ThucThiLichThuCong(userId, item.MaDinhKy);
                    LoadData();

                    if (result.IsSuccess)
                    {
                        Controls.CustomMessageBox.ShowSuccess(result.ThongBao, "Thực thi thành công", mainWindow);
                    }
                    else
                    {
                        Controls.CustomMessageBox.ShowError(result.ThongBao, "Không thể thực thi", mainWindow);
                    }
                }
            }
        }

        private void BtnToggleRow_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is DinhKyDTO item)
            {
                int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                if (userId <= 0) return;
                var mainWindow = Window.GetWindow(this);
                bool success;
                string error;

                if (item.IsActive)
                {
                    success = _dinhKyBUS.TamDungDinhKy(userId, item.MaDinhKy, out error);
                    if (success)
                    {
                        Controls.CustomMessageBox.ShowSuccess($"Đã tạm dừng lịch '{item.TenGiaoDich}'.", "Thông báo", mainWindow);
                    }
                }
                else
                {
                    success = _dinhKyBUS.TiepTucDinhKy(userId, item.MaDinhKy, out error);
                    if (success)
                    {
                        Controls.CustomMessageBox.ShowSuccess($"Đã tiếp tục kích hoạt lịch '{item.TenGiaoDich}'.", "Thông báo", mainWindow);
                    }
                }

                if (!success)
                {
                    string msg = string.IsNullOrWhiteSpace(error) ? "Không thể cập nhật trạng thái lịch định kỳ. Vui lòng thử lại." : error;
                    Controls.CustomMessageBox.ShowError(msg, "Lỗi cập nhật trạng thái", mainWindow);
                }

                LoadData();
            }
        }

        private void BtnEditRow_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is DinhKyDTO item)
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                mainWindow?.ShowOverlay();

                var suaWindow = new SuaDinhKyWindow(item);
                suaWindow.Owner = mainWindow;
                if (suaWindow.ShowDialog() == true)
                {
                    LoadData();
                    Controls.CustomMessageBox.ShowSuccess("Đã cập nhật lịch định kỳ thành công!", "Thông báo", mainWindow);
                }

                mainWindow?.HideOverlay();
            }
        }

        private void BtnDeleteRow_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is DinhKyDTO item)
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                mainWindow?.ShowOverlay();

                var xoaWindow = new XoaDinhKyWindow(item);
                xoaWindow.Owner = mainWindow;
                if (xoaWindow.ShowDialog() == true)
                {
                    LoadData();
                    Controls.CustomMessageBox.ShowSuccess("Đã xóa lịch định kỳ thành công!", "Thông báo", mainWindow);
                }

                mainWindow?.HideOverlay();
            }
        }
    }
}
