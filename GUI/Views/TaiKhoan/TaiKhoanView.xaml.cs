using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using BUS;
using BUS.Services;
using BUS.Services.AI;
using DTO;

namespace GUI.Views
{
    public partial class TaiKhoanView : UserControl
    {
        private readonly TaiKhoanBUS _taiKhoanBUS;
        private readonly IGroqAIService _groqService = new GroqAIService();
        private readonly OllamaGatewaySettings _ollamaSettings = new();
        private readonly AIFinancialContextService _financialContext = new();
        private CancellationTokenSource? _aiRequest;
        private List<TaiKhoanDTO> _allAccounts = new List<TaiKhoanDTO>();
        private string _currentTab = "ALL";
        private int _loadVersion;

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

        private async void AIAccountAdvisor_AnalyzeRequested(object sender, RoutedEventArgs e)
        {
            if (_allAccounts.Count == 0)
            {
                aiAccountAdvisor.Status = "Chưa có tài khoản hoạt động để AI phân tích.";
                return;
            }

            _aiRequest?.Cancel();
            _aiRequest?.Dispose();
            _aiRequest = new CancellationTokenSource(TimeSpan.FromSeconds(45));
            aiAccountAdvisor.SetBusy(true);
            aiAccountAdvisor.Status = "Finova AI đang đánh giá cơ cấu tài sản...";

            try
            {
                string accountContext = JsonSerializer.Serialize(_financialContext.GetAccountBalances());
                string systemPrompt = $$"""
                    Bạn là cố vấn phân bổ tài sản của Finova. Dựa DUY NHẤT vào JSON tài khoản dưới đây để đưa ra 2-4 nhận xét ngắn bằng tiếng Việt.
                    Không bịa lãi suất, thu nhập hoặc dữ liệu không có. Không yêu cầu người dùng cung cấp số tài khoản. Không tự thực hiện giao dịch.
                    Ưu tiên: tỷ trọng tiền mặt/ngân hàng/ví, tài khoản có số dư thấp hoặc tập trung quá mức, và một hành động an toàn có thể cân nhắc.
                    Trả lời văn bản thuần, tối đa 550 ký tự.
                    Dữ liệu: {{accountContext}}
                    """;
                string request = string.IsNullOrWhiteSpace(aiAccountAdvisor.Prompt)
                    ? "Hãy đánh giá nhanh cách tôi đang phân bổ tiền giữa các tài khoản."
                    : aiAccountAdvisor.Prompt;
                string provider = aiAccountAdvisor.SelectedProvider;
                GroqChatResult result = provider == "OLLAMA"
                    ? await _ollamaSettings.SendStructuredMessageAsync(systemPrompt, request, _aiRequest.Token)
                    : await _groqService.SendMessageAsync(
                        new[] { new ChatMessageDTO("user", request) }, systemPrompt, _aiRequest.Token);

                aiAccountAdvisor.Status = result.Success
                    ? $"{(provider == "OLLAMA" ? "Ollama" : "GPT")}: {result.Content.Trim()}"
                    : result.ErrorMessage ?? "Không thể kết nối tới AI. Hãy thử lại.";
            }
            catch (OperationCanceledException)
            {
                aiAccountAdvisor.Status = "Yêu cầu AI đã hết thời gian chờ. Hãy thử lại.";
            }
            catch (Exception ex)
            {
                aiAccountAdvisor.Status = "Không thể phân tích tài khoản: " + ex.Message;
            }
            finally
            {
                aiAccountAdvisor.SetBusy(false);
            }
        }

        public async void LoadData()
        {
            int loadVersion = ++_loadVersion;
            int userId = UserSession.CurrentUser?.MaNguoiDung ?? 0;
            if (userId <= 0)
            {
                _allAccounts = new List<TaiKhoanDTO>();
                UpdateUI(new TaiKhoanOverviewDTO());
                return;
            }

            if (borderLoading != null)
                borderLoading.Visibility = Visibility.Visible;

            try
            {
                // 1. Lấy danh sách tài khoản & tổng quan từ database trên background thread
                var (accounts, overview) = await System.Threading.Tasks.Task.Run(() => 
                    (_taiKhoanBUS.GetByUser(userId), _taiKhoanBUS.GetTongSoDu(userId)));

                if (loadVersion != _loadVersion)
                    return;

                _allAccounts = accounts;

                // 2. Cập nhật giao diện trên UI thread
                UpdateUI(overview);
            }
            catch (Exception ex)
            {
                var mainWindow = Window.GetWindow(this) as MainWindow;
                Controls.CustomMessageBox.ShowError("Lỗi khi tải dữ liệu tài khoản: " + ex.Message, "Lỗi kết nối", mainWindow);
            }
            finally
            {
                if (loadVersion == _loadVersion && borderLoading != null)
                    borderLoading.Visibility = Visibility.Collapsed;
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

            UpdateDonutChart(overview.PhanTramNganHang, overview.PhanTramTienMat, overview.PhanTramViDienTu);

            // Lọc và hiển thị danh sách
            ApplyFilterAndSearch();
        }

        private void UpdateDonutChart(double pctNganHang, double pctTienMat, double pctViDienTu)
        {
            double total = pctNganHang + pctTienMat + pctViDienTu;
            if (total <= 0)
            {
                pathDonutNganHang.Data = null;
                pathDonutTienMat.Data = null;
                pathDonutViDienTu.Data = null;
                return;
            }

            double currentAngle = -90; // Bắt đầu ở vị trí 12 giờ

            // 1. Ngân hàng
            double sweepNganHang = pctNganHang / 100.0 * 360.0;
            pathDonutNganHang.Data = CreateArcGeometry(currentAngle, sweepNganHang);
            currentAngle += sweepNganHang;

            // 2. Tiền mặt
            double sweepTienMat = pctTienMat / 100.0 * 360.0;
            pathDonutTienMat.Data = CreateArcGeometry(currentAngle, sweepTienMat);
            currentAngle += sweepTienMat;

            // 3. Ví điện tử
            double sweepViDienTu = pctViDienTu / 100.0 * 360.0;
            pathDonutViDienTu.Data = CreateArcGeometry(currentAngle, sweepViDienTu);
        }

        private Geometry? CreateArcGeometry(double startAngle, double sweepAngle)
        {
            if (sweepAngle <= 0.1) return null;
            if (sweepAngle >= 359.99)
            {
                return new EllipseGeometry(new Point(50, 50), 40, 40);
            }

            double endAngle = startAngle + sweepAngle;
            double startRad = startAngle * Math.PI / 180.0;
            double endRad = endAngle * Math.PI / 180.0;

            Point startPoint = new Point(50 + 40 * Math.Cos(startRad), 50 + 40 * Math.Sin(startRad));
            Point endPoint = new Point(50 + 40 * Math.Cos(endRad), 50 + 40 * Math.Sin(endRad));

            bool isLargeArc = sweepAngle > 180.0;

            PathFigure figure = new PathFigure
            {
                StartPoint = startPoint,
                IsClosed = false,
                Segments = new PathSegmentCollection
                {
                    new ArcSegment(endPoint, new Size(40, 40), 0, isLargeArc, SweepDirection.Clockwise, true)
                }
            };

            PathGeometry geom = new PathGeometry();
            geom.Figures.Add(figure);
            return geom;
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

            // 2. Lọc theo từ khóa tìm kiếm (Tên, Ngân hàng, Số tài khoản, Loại)
            string keyword = txtSearch.Text?.Trim().ToLowerInvariant() ?? "";
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x =>
                    (x.TenTaiKhoan != null && x.TenTaiKhoan.ToLowerInvariant().Contains(keyword)) ||
                    (x.TenNganHang != null && x.TenNganHang.ToLowerInvariant().Contains(keyword)) ||
                    (x.SoTaiKhoan != null && x.SoTaiKhoan.ToLowerInvariant().Contains(keyword)) ||
                    (x.LoaiTaiKhoan != null && x.LoaiTaiKhoan.ToLowerInvariant().Contains(keyword)));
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

        private void Card_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement fe && fe.Tag != null && int.TryParse(fe.Tag.ToString(), out int maTaiKhoan))
            {
                OpenDetailWindow(maTaiKhoan);
            }
        }

        private void OpenDetailWindow(int maTaiKhoan)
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
                OpenDetailWindow(maTaiKhoan);
            }
        }

        private void btnNapTien_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null && int.TryParse(btn.Tag.ToString(), out int maTaiKhoan))
            {
                var tk = _allAccounts.FirstOrDefault(x => x.MaTaiKhoan == maTaiKhoan);
                if (tk == null) return;
                if (!tk.TrangThai)
                {
                    Controls.CustomMessageBox.ShowWarning("Tài khoản đang bị khóa, không thể nạp tiền.", "Tài khoản bị khóa", Window.GetWindow(this));
                    return;
                }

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
                if (!tk.TrangThai)
                {
                    Controls.CustomMessageBox.ShowWarning("Tài khoản đang bị khóa, không thể rút tiền.", "Tài khoản bị khóa", Window.GetWindow(this));
                    return;
                }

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
