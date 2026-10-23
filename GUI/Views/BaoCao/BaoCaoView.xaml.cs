using System;
using System.Windows;
using System.Windows.Controls;
using BUS;
using DTO;

namespace GUI.Views
{
    /// <summary>
    /// UserControl điều phối phân hệ Báo cáo Finova
    /// </summary>
    public partial class BaoCaoView : UserControl
    {
        private readonly BaoCaoBUS _baoCaoBUS;
        private BaoCaoDataDTO _currentData;
        private bool _isLoaded = false;

        public BaoCaoView()
        {
            InitializeComponent();
            _baoCaoBUS = new BaoCaoBUS();
            _currentData = new BaoCaoDataDTO();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (_isLoaded) return;

            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId > 0)
            {
                filterControl.InitializeControl(userId);
            }

            _isLoaded = true;
            LoadBaoCaoData();
        }

        private void FilterControl_FilterChanged(object? sender, BaoCaoFilterDTO filter)
        {
            LoadBaoCaoData();
        }

        private void FilterControl_RefreshRequested(object? sender, EventArgs e)
        {
            LoadBaoCaoData();
        }

        private void FilterControl_ExportRequested(object? sender, EventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.ShowOverlay();
            try
            {
                var window = new XuatBaoCaoWindow(filterControl.CurrentFilter, filterControl.SelectedAccountName);
                window.Owner = mainWindow ?? Window.GetWindow(this);
                window.ShowDialog();
            }
            finally
            {
                mainWindow?.HideOverlay();
            }
        }

        private int _loadSequence = 0;

        private async void LoadBaoCaoData()
        {
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0) return;

            int currentSeq = System.Threading.Interlocked.Increment(ref _loadSequence);

            var filter = filterControl.CurrentFilter;
            filter.MaNguoiDung = userId;

            try
            {
                // Tải dữ liệu báo cáo 5 nguồn trên background thread để không làm đơ giao diện
                var data = await System.Threading.Tasks.Task.Run(() => _baoCaoBUS.GetBaoCaoData(userId, filter));

                // Bỏ qua nếu có request mới hơn đã được phát đi trong lúc truy vấn
                if (currentSeq != _loadSequence) return;

                _currentData = data;

                // 1. Phân phối số liệu KPI cho SummaryControl
                summaryControl.BindData(_currentData.TongQuan);

                // 2. Phân phối chuỗi thời gian cho ThuChiChartControl
                thuChiChartControl.BindData(_currentData.ThuChiTheoThoiGian, filter.TuNgay, filter.DenNgay);

                // 3. Phân phối danh mục cho DanhMucChartControl
                danhMucChartControl.BindData(_currentData.DanhMucList);

                // 4. Phân phối xu hướng tiết kiệm và chi tiêu tuần cho TrendControl
                trendControl.BindData(_currentData.ThuChiTheoThoiGian, _currentData.ChiTieuTheoTuan);

                // 5. Phân phối bảng danh mục & danh sách giao dịch chi tiết cho TransactionControl
                transactionControl.BindData(_currentData.DanhMucList, _currentData.GiaoDichChiTiet);
            }
            catch (Exception ex)
            {
                if (currentSeq != _loadSequence) return;
                MessageBox.Show($"Không thể tải dữ liệu báo cáo: {ex.Message}", "Lỗi tải dữ liệu", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
