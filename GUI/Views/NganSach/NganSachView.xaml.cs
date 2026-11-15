using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using GUI.Controls;
using System.Windows.Shapes;
using System.Threading;
using System.Threading.Tasks;
using BUS;
using DTO;

namespace GUI.Views
{
    public partial class NganSachView : UserControl
    {
        private readonly NganSachBUS _nganSachBUS;
        private CancellationTokenSource? _searchDebounce;
        private int _loadVersion;

        public NganSachView()
        {
            InitializeComponent();
            _nganSachBUS = new NganSachBUS();

            Loaded += NganSachView_Loaded;
        }

        private void NganSachView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        public async void LoadData()
        {
            int loadVersion = Interlocked.Increment(ref _loadVersion);
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0) return;

            try
            {
                // 1. Lấy bộ lọc Trạng thái
                string statusFilter = "TAT_CA";
                if (rbStatusNormal.IsChecked == true) statusFilter = "BINH_THUONG";
                else if (rbStatusWarning.IsChecked == true) statusFilter = "SAP_VUOT";
                else if (rbStatusExceeded.IsChecked == true) statusFilter = "DA_VUOT";
                else if (rbStatusEnded.IsChecked == true) statusFilter = "DA_KET_THUC";

                // 2. Lấy bộ lọc Chu kỳ
                string cycleFilter = "TAT_CA";
                if (rbCycleMonth.IsChecked == true) cycleFilter = "THANG";
                else if (rbCycleQuarter.IsChecked == true) cycleFilter = "QUY";
                else if (rbCycleYear.IsChecked == true) cycleFilter = "NAM";

                // 3. Từ khóa tìm kiếm
                string? keyword = txtSearch?.Text?.Trim();
                if (string.IsNullOrWhiteSpace(keyword)) keyword = null;

                DateTime now = DateTime.Today;

                // 4. Lấy dữ liệu trên background thread để tối ưu hiệu năng
                var (list, stats, monthStats, breakdownList) = await System.Threading.Tasks.Task.Run(() =>
                {
                    var l = _nganSachBUS.GetList(userId, keyword, statusFilter, cycleFilter);
                    var s = _nganSachBUS.GetStatistics(userId);
                    var ms = _nganSachBUS.GetStatistics(userId, now.Month, now.Year);
                    var b = _nganSachBUS.GetCategoryBreakdown(userId, now.Month, now.Year);
                    return (l, s, ms, b);
                });

                if (loadVersion != _loadVersion) return;

                icNganSachList.ItemsSource = list;

                // 5. Cập nhật Empty State
                pnlEmptyState.Visibility = list.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
                icNganSachList.Visibility = list.Count > 0 ? Visibility.Visible : Visibility.Collapsed;

                // 6. Cập nhật Thống kê thẻ (Stat Cards)
                tbTongNganSach.Text = stats.TongNganSachFormatted;
                tbDaSuDung.Text = stats.TongDaChiFormatted;
                tbConLai.Text = stats.TongConLaiFormatted;
                tbVuotNganSach.Text = $"{stats.SoNganSachVuot} mục";

                // 7. Cập nhật Băng thông báo cảnh báo (Alert Banners)
                if (stats.SoNganSachVuot > 0)
                {
                    pnlAlertVuot.Visibility = Visibility.Visible;
                    tbAlertVuotText.Text = $"{stats.SoNganSachVuot} ngân sách đã vượt hạn mức — hãy kiểm tra và điều chỉnh chi tiêu!";
                }
                else
                {
                    pnlAlertVuot.Visibility = Visibility.Collapsed;
                }

                if (stats.SoNganSachSapVuot > 0)
                {
                    pnlAlertSapVuot.Visibility = Visibility.Visible;
                    tbAlertSapVuotText.Text = $"{stats.SoNganSachSapVuot} ngân sách sắp chạm ngưỡng hạn mức (>80%) — cần chú ý chi tiêu.";
                }
                else
                {
                    pnlAlertSapVuot.Visibility = Visibility.Collapsed;
                }

                // 8. Cập nhật Khối tổng quan (Overview Box) theo đúng chu kỳ tháng hiện tại
                UpdateOverviewBox(userId, monthStats, breakdownList);
            }
            catch (Exception ex)
            {
                if (loadVersion != _loadVersion) return;
                var mainWindow = Window.GetWindow(this) as MainWindow;
                Controls.CustomMessageBox.ShowError("Lỗi khi tải dữ liệu ngân sách: " + ex.Message, "Lỗi", mainWindow);
            }
        }

        private void UpdateOverviewBox(int userId, NganSachThongKeDTO monthStats, List<NganSachCategoryBreakdownDTO> breakdownList)
        {
            DateTime now = DateTime.Today;
            int daysInMonth = DateTime.DaysInMonth(now.Year, now.Month);
            int remainingDays = Math.Max(0, daysInMonth - now.Day);

            tbOverviewTitle.Text = $"Tổng quan tháng {now.Month} / {now.Year}";
            tbOverviewDays.Text = $"Ngày {now.Day}/{daysInMonth} — còn {remainingDays} ngày trong tháng";
            tbOverviewSpent.Text = monthStats.TongDaChiFormatted;
            tbOverviewTotal.Text = $"/ {monthStats.TongNganSachFormatted}";

            pnlBreakdownWrap.Children.Clear();
            pnlOverviewBar.Children.Clear();
            pnlOverviewBar.ColumnDefinitions.Clear();

            if (breakdownList.Count == 0 || monthStats.TongDaChi <= 0)
            {
                var emptyNotice = new TextBlock
                {
                    Text = "Chưa có phát sinh chi tiêu thực tế trong kỳ này",
                    Foreground = (Brush)FindResource("TextSecondaryBrush"),
                    FontSize = 11.5,
                    Margin = new Thickness(0, 4, 0, 4)
                };
                pnlBreakdownWrap.Children.Add(emptyNotice);
            }
            else
            {
                int col = 0;
                foreach (var item in breakdownList)
                {
                    if (item.PhanTram > 0)
                    {
                        pnlOverviewBar.ColumnDefinitions.Add(new ColumnDefinition
                        {
                            Width = new GridLength(item.PhanTram, GridUnitType.Star)
                        });

                        Color segColor;
                        try { segColor = (Color)ColorConverter.ConvertFromString(item.MauSac); }
                        catch { segColor = Color.FromRgb(232, 71, 42); }

                        var segment = new Border
                        {
                            Background = new SolidColorBrush(segColor),
                            ToolTip = $"{item.TenDanhMuc}: {item.PhanTram:0.#}% ({item.DaChi:N0} đ)"
                        };
                        Grid.SetColumn(segment, col);
                        pnlOverviewBar.Children.Add(segment);
                        col++;
                    }
                }

                foreach (var item in breakdownList.Take(6))
                {
                    var pill = new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        Margin = new Thickness(0, 0, 16, 6)
                    };

                    Color dotColor;
                    try
                    {
                        dotColor = (Color)ColorConverter.ConvertFromString(item.MauSac);
                    }
                    catch
                    {
                        dotColor = Color.FromRgb(232, 71, 42);
                    }

                    var dot = new Ellipse
                    {
                        Width = 8,
                        Height = 8,
                        Fill = new SolidColorBrush(dotColor),
                        Margin = new Thickness(0, 0, 6, 0),
                        VerticalAlignment = VerticalAlignment.Center
                    };

                    var icon = new LucideIcon
                    {
                        Kind = item.LucideIconKind,
                        Size = 12,
                        Stroke = new SolidColorBrush(dotColor),
                        Margin = new Thickness(0, 0, 5, 0),
                        VerticalAlignment = VerticalAlignment.Center
                    };

                    var text = new TextBlock
                    {
                        Text = $"{item.TenDanhMuc} {item.PhanTram:0.#}%",
                        FontSize = 11.5,
                        FontWeight = FontWeights.SemiBold,
                        Foreground = (Brush)FindResource("TextSecondaryBrush"),
                        VerticalAlignment = VerticalAlignment.Center
                    };

                    pill.Children.Add(dot);
                    pill.Children.Add(icon);
                    pill.Children.Add(text);
                    pnlBreakdownWrap.Children.Add(pill);
                }
            }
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
                // Tiếp tục nhập: bỏ lượt tìm kiếm cũ.
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.ShowOverlay();

            try
            {
                var taoWindow = new TaoNganSachWindow();
                if (mainWindow != null)
                {
                    taoWindow.Owner = mainWindow;
                }

                bool? result = taoWindow.ShowDialog();
                if (result == true || taoWindow.IsCreated)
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
            if (sender is FrameworkElement element && element.Tag is NganSachDTO dto)
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                mainWindow?.ShowOverlay();

                try
                {
                    var suaWindow = new SuaNganSachWindow(dto);
                    if (mainWindow != null)
                    {
                        suaWindow.Owner = mainWindow;
                    }

                    bool? result = suaWindow.ShowDialog();
                    if (result == true || suaWindow.IsUpdated)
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

        private bool _isDeleting = false;

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_isDeleting) return;

            if (sender is FrameworkElement element && element.Tag is NganSachDTO dto)
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
                if (userId <= 0)
                {
                    Controls.CustomMessageBox.ShowWarning("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.", "Cảnh báo", mainWindow);
                    return;
                }

                bool confirmed = Controls.CustomMessageBox.ShowConfirm(
                    $"Bạn có chắc chắn muốn xóa ngân sách \"{dto.TenNganSach}\" ({dto.TenDanhMuc})?\n\nLưu ý: Thao tác này chỉ xóa hạn mức ngân sách đã đặt, không làm ảnh hưởng hay mất bất kỳ giao dịch thu chi nào của bạn.",
                    "Xác nhận xóa ngân sách",
                    "Xóa ngân sách",
                    mainWindow,
                    isDanger: true);

                if (confirmed)
                {
                    _isDeleting = true;
                    try
                    {
                        bool success = _nganSachBUS.Delete(dto.MaNganSach, userId, out string err);
                        if (success)
                        {
                            Controls.CustomMessageBox.ShowSuccess($"Đã xóa ngân sách \"{dto.TenNganSach}\" thành công!", "Thông báo", mainWindow);
                            LoadData();
                        }
                        else
                        {
                            Controls.CustomMessageBox.ShowWarning(err, "Không thể xóa ngân sách", mainWindow);
                        }
                    }
                    finally
                    {
                        _isDeleting = false;
                    }
                }
            }
        }
    }
}
