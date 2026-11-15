using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BUS;
using BUS.Services;
using BUS.Services.AI;
using DTO;
using GUI.Helpers;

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
        private readonly IGroqAIService _groqService = new GroqAIService();
        private readonly OllamaGatewaySettings _ollamaSettings = new();
        private CancellationTokenSource? _aiRequest;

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
            ResetAIAnalysis();
            LoadBaoCaoData();
        }

        private void FilterControl_RefreshRequested(object? sender, EventArgs e)
        {
            ResetAIAnalysis();
            LoadBaoCaoData();
        }

        private async void BtnAnalyzeReport_Click(object sender, RoutedEventArgs e)
        {
            await AnalyzeCurrentReportAsync();
        }

        private async void TxtAIQuestion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;
            e.Handled = true;
            await AnalyzeCurrentReportAsync();
        }

        private async Task AnalyzeCurrentReportAsync()
        {
            if (_currentData.TongQuan.TongSoGiaoDich == 0 &&
                _currentData.TongQuan.TongThu == 0 && _currentData.TongQuan.TongChi == 0)
            {
                txtAIStatus.Text = "Kỳ báo cáo này chưa có dữ liệu để AI phân tích.";
                panelAIResult.Visibility = Visibility.Collapsed;
                return;
            }

            string question = txtAIQuestion.Text?.Trim() ?? string.Empty;
            if (question.Length == 0)
                question = "Hãy phân tích tổng quan báo cáo này và ưu tiên những điểm người dùng cần chú ý nhất.";

            _aiRequest?.Cancel();
            _aiRequest?.Dispose();
            _aiRequest = new CancellationTokenSource(TimeSpan.FromSeconds(65));
            btnAnalyzeReport.IsEnabled = false;
            cboAIProvider.IsEnabled = false;
            txtAIStatus.Text = "AI đang phân tích số liệu của kỳ báo cáo...";
            panelAIResult.Visibility = Visibility.Collapsed;

            try
            {
                string prompt = AIReportPromptBuilder.BuildSystemPrompt(
                    _currentData, filterControl.SelectedAccountName);
                string provider = (cboAIProvider.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "GPT";
                GroqChatResult result = provider == "OLLAMA"
                    ? await _ollamaSettings.SendStructuredMessageAsync(prompt, question, _aiRequest.Token)
                    : await _groqService.SendMessageAsync(
                        new[] { new ChatMessageDTO("user", question) }, prompt, _aiRequest.Token);

                if (!result.Success)
                {
                    txtAIStatus.Text = result.ErrorMessage ?? "Không thể kết nối tới AI. Hãy thử lại.";
                    return;
                }

                aiResultContent.Content = RichMarkdownRenderer.RenderMarkdownToVisual(
                    result.Content, isError: false, scrollWideTables: provider == "OLLAMA");
                panelAIResult.Visibility = Visibility.Visible;
                txtAIStatus.Text = $"Phân tích bởi {(provider == "OLLAMA" ? "Ollama" : "GPT")} từ dữ liệu tổng hợp của kỳ hiện tại.";
            }
            catch (OperationCanceledException)
            {
                txtAIStatus.Text = "Yêu cầu AI đã hết thời gian chờ. Hãy thử lại.";
            }
            catch (Exception ex)
            {
                txtAIStatus.Text = "Không thể phân tích báo cáo: " + ex.Message;
            }
            finally
            {
                btnAnalyzeReport.IsEnabled = true;
                cboAIProvider.IsEnabled = true;
            }
        }

        private void ResetAIAnalysis()
        {
            _aiRequest?.Cancel();
            panelAIResult.Visibility = Visibility.Collapsed;
            aiResultContent.Content = null;
            txtAIStatus.Text = "Bộ lọc đã thay đổi. Hãy phân tích lại báo cáo mới.";
        }

        private void FilterControl_ExportRequested(object? sender, EventArgs e)
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.ShowOverlay();
            try
            {
                var source = filterControl.CurrentFilter;
                var range = _baoCaoBUS.GetDateRangeForFilter(source.LoaiBoLoc, source.TuNgay, source.DenNgay);
                var exportFilter = new BaoCaoFilterDTO
                {
                    MaNguoiDung = UserSession.CurrentUser?.MaNguoiDung ?? 0,
                    LoaiBoLoc = source.LoaiBoLoc,
                    TuNgay = range.TuNgay,
                    DenNgay = range.DenNgay,
                    MaTaiKhoan = source.MaTaiKhoan
                };
                var window = new XuatBaoCaoWindow(exportFilter, filterControl.SelectedAccountName);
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

            var sourceFilter = filterControl.CurrentFilter;
            var filter = new BaoCaoFilterDTO
            {
                MaNguoiDung = userId,
                LoaiBoLoc = sourceFilter.LoaiBoLoc,
                TuNgay = sourceFilter.TuNgay,
                DenNgay = sourceFilter.DenNgay,
                MaTaiKhoan = sourceFilter.MaTaiKhoan
            };

            try
            {
                // Tải dữ liệu báo cáo 5 nguồn trên background thread để không làm đơ giao diện
                var data = await System.Threading.Tasks.Task.Run(() => _baoCaoBUS.GetBaoCaoData(userId, filter));

                // Bỏ qua nếu có request mới hơn đã được phát đi trong lúc truy vấn
                if (currentSeq != _loadSequence) return;

                _currentData = data;
                var range = _baoCaoBUS.GetDateRangeForFilter(filter.LoaiBoLoc, filter.TuNgay, filter.DenNgay);

                // 1. Phân phối số liệu KPI cho SummaryControl
                summaryControl.BindData(_currentData.TongQuan);

                // 2. Phân phối chuỗi thời gian cho ThuChiChartControl
                thuChiChartControl.BindData(_currentData.ThuChiTheoThoiGian, range.TuNgay, range.DenNgay);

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
