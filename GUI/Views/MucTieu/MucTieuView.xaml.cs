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
    public partial class MucTieuView : UserControl
    {
        private readonly MucTieuBUS _mucTieuBUS;
        private List<MucTieuDTO> _allGoals = new List<MucTieuDTO>();
        private string _currentFilter = "ALL";
        private string _currentSearch = string.Empty;
        private string _currentSort = "DEADLINE";
        private int _loadVersion;

        public MucTieuView()
        {
            InitializeComponent();
            _mucTieuBUS = new MucTieuBUS();
            this.Loaded += MucTieuView_Loaded;
        }

        private void MucTieuView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        public async void LoadData()
        {
            int loadVersion = ++_loadVersion;
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                _allGoals = new List<MucTieuDTO>();
                UpdateThongKeUI(new MucTieuThongKeDTO());
                ApplyFilterAndSort();
                return;
            }

            if (borderLoading != null)
                borderLoading.Visibility = Visibility.Visible;

            try
            {
                // 1. Tải danh sách & số liệu thống kê trên background thread
                var (goals, thongKe) = await System.Threading.Tasks.Task.Run(() => 
                    (_mucTieuBUS.GetByUser(userId), _mucTieuBUS.GetThongKe(userId)));

                if (loadVersion != _loadVersion) return;

                _allGoals = goals;

                // 2. Cập nhật thẻ KPI thống kê trên UI thread
                UpdateThongKeUI(thongKe);

                // 3. Áp dụng bộ lọc, tìm kiếm và hiển thị
                ApplyFilterAndSort();
            }
            catch (Exception ex)
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                Controls.CustomMessageBox.ShowError("Lỗi khi tải dữ liệu mục tiêu tài chính: " + ex.Message, "Lỗi kết nối", mainWindow);
            }
            finally
            {
                if (loadVersion == _loadVersion && borderLoading != null)
                    borderLoading.Visibility = Visibility.Collapsed;
            }
        }

        private void UpdateThongKeUI(MucTieuThongKeDTO thongKe)
        {
            if (txtStatDangThucHien != null) txtStatDangThucHien.Text = thongKe.DangThucHien.ToString();
            if (txtStatDaHoanThanh != null) txtStatDaHoanThanh.Text = thongKe.DaHoanThanh.ToString();
            if (txtStatTongTietKiem != null) txtStatTongTietKiem.Text = thongKe.TongTienDaTichLuyShort;
            if (txtStatTienDoTong != null) txtStatTienDoTong.Text = thongKe.TienDoTongTheFormatted;

            if (txtTienDoChiTiet != null) txtTienDoChiTiet.Text = thongKe.TienDoChiTietText;
            if (pbTienDoTongThe != null) pbTienDoTongThe.Value = Math.Min(100.0, thongKe.TienDoTongThe);

            // Cập nhật số đếm trên các Tab lọc
            if (btnFilterAll != null) btnFilterAll.Content = $"Tất cả ({_allGoals.Count})";
            if (btnFilterDangThucHien != null) btnFilterDangThucHien.Content = $"Đang thực hiện ({_allGoals.Count(x => x.IsDangThucHien)})";
            if (btnFilterHoanThanh != null) btnFilterHoanThanh.Content = $"Hoàn thành ({_allGoals.Count(x => x.IsHoanThanh)})";
            if (btnFilterTamDung != null) btnFilterTamDung.Content = $"Tạm dừng ({_allGoals.Count(x => x.IsTamDung)})";
            if (btnFilterDaHuy != null) btnFilterDaHuy.Content = $"Đã hủy ({_allGoals.Count(x => x.IsDaHuy)})";
        }

        private void ApplyFilterAndSort()
        {
            IEnumerable<MucTieuDTO> query = _allGoals;

            // 1. Lọc theo trạng thái
            if (_currentFilter != "ALL")
            {
                query = query.Where(g => g.TrangThai.Equals(_currentFilter, StringComparison.OrdinalIgnoreCase));
            }

            // 2. Lọc theo từ khóa tìm kiếm
            if (!string.IsNullOrWhiteSpace(_currentSearch))
            {
                string searchLower = _currentSearch.Trim().ToLower();
                query = query.Where(g => g.TenMucTieu.ToLower().Contains(searchLower) ||
                                         (g.MoTa != null && g.MoTa.ToLower().Contains(searchLower)));
            }

            // 3. Sắp xếp danh sách
            query = _currentSort switch
            {
                "PROGRESS" => query.OrderByDescending(g => g.PhanTramHoanThanh),
                "SAVED" => query.OrderByDescending(g => g.SoTienHienTai),
                "NAME" => query.OrderBy(g => g.TenMucTieu),
                _ => query.OrderBy(g => g.IsDangThucHien ? 0 : 1).ThenBy(g => g.HanHoanThanh).ThenByDescending(g => g.MaMucTieu)
            };

            var displayList = query.ToList();

            if (displayList.Count == 0)
            {
                if (borderEmptyState != null) borderEmptyState.Visibility = Visibility.Visible;
                if (icGoalList != null) icGoalList.Visibility = Visibility.Collapsed;
            }
            else
            {
                if (borderEmptyState != null) borderEmptyState.Visibility = Visibility.Collapsed;
                if (icGoalList != null)
                {
                    icGoalList.Visibility = Visibility.Visible;
                    icGoalList.ItemsSource = displayList;
                }
            }
        }

        private void BtnFilter_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                _currentFilter = btn.Tag.ToString()!;

                // Update active tab styles
                btnFilterAll.Style = (Style)FindResource("GoalFilterBtnStyle");
                btnFilterDangThucHien.Style = (Style)FindResource("GoalFilterBtnStyle");
                btnFilterHoanThanh.Style = (Style)FindResource("GoalFilterBtnStyle");
                btnFilterTamDung.Style = (Style)FindResource("GoalFilterBtnStyle");
                btnFilterDaHuy.Style = (Style)FindResource("GoalFilterBtnStyle");

                btn.Style = (Style)FindResource("GoalFilterBtnActiveStyle");

                ApplyFilterAndSort();
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            _currentSearch = txtSearch.Text;
            ApplyFilterAndSort();
        }

        private void CboSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cboSort.SelectedItem is ComboBoxItem cbi && cbi.Tag != null)
            {
                _currentSort = cbi.Tag.ToString()!;
                ApplyFilterAndSort();
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.ShowOverlay();
            try
            {
                var taoWindow = new TaoMucTieuWindow();
                if (mainWindow != null) taoWindow.Owner = mainWindow;

                bool? res = taoWindow.ShowDialog();
                if (res == true)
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
            if (sender is Button btn && btn.Tag is MucTieuDTO goal)
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                mainWindow?.ShowOverlay();
                try
                {
                    var suaWindow = new SuaMucTieuWindow(goal);
                    if (mainWindow != null) suaWindow.Owner = mainWindow;

                    bool? res = suaWindow.ShowDialog();
                    if (res == true)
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

        private void GoalCard_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Do not trigger card opening if an interactive button was clicked
            if (e.OriginalSource is DependencyObject dep && FindVisualParent<Button>(dep) != null)
                return;

            if (sender is Border border && border.Tag is MucTieuDTO goal)
            {
                OpenGoalDetail(goal);
            }
        }

        private static T? FindVisualParent<T>(DependencyObject child) where T : DependencyObject
        {
            var parent = System.Windows.Media.VisualTreeHelper.GetParent(child);
            while (parent != null)
            {
                if (parent is T typedParent) return typedParent;
                parent = System.Windows.Media.VisualTreeHelper.GetParent(parent);
            }
            return null;
        }

        private void BtnDetail_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is MucTieuDTO goal)
            {
                OpenGoalDetail(goal);
            }
        }

        private void OpenGoalDetail(MucTieuDTO goal)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.ShowOverlay();
            try
            {
                var detailWindow = new ChiTietMucTieuWindow(goal);
                if (mainWindow != null) detailWindow.Owner = mainWindow;

                bool? res = detailWindow.ShowDialog();
                if (res == true || detailWindow.HasChanges)
                {
                    LoadData();
                }
            }
            finally
            {
                mainWindow?.HideOverlay();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is MucTieuDTO goal)
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                mainWindow?.ShowOverlay();
                try
                {
                    var xoaWindow = new XoaMucTieuWindow(goal);
                    if (mainWindow != null) xoaWindow.Owner = mainWindow;

                    bool? res = xoaWindow.ShowDialog();
                    if (res == true || xoaWindow.IsDeleted)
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

        private void BtnNapTien_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is MucTieuDTO goal)
            {
                if (!goal.CanNapTien)
                {
                    var mainWindow = Window.GetWindow(this) as MainWindow;
                    Controls.CustomMessageBox.ShowWarning("Mục tiêu này đang ở trạng thái không cho phép nạp thêm tiền.", "Cảnh báo", mainWindow);
                    return;
                }

                var win = Window.GetWindow(this) as MainWindow;
                win?.ShowOverlay();

                var napTienWindow = new NapTienMucTieuWindow(goal);
                if (win != null) napTienWindow.Owner = win;

                bool? res = napTienWindow.ShowDialog();
                win?.HideOverlay();

                if (res == true)
                {
                    LoadData();
                }
            }
        }

        private void BtnHistory_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is MucTieuDTO goal)
            {
                OpenGoalDetail(goal);
            }
        }
    }
}
