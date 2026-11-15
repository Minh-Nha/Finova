using System;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Windows;
using BUS.Services;
using BUS.Services.AI;
using DTO;

namespace GUI.Views;

public partial class DashboardView
{
    private readonly IGroqAIService _briefingGroqService = new GroqAIService();
    private readonly OllamaGatewaySettings _briefingOllamaSettings = new();
    private CancellationTokenSource? _briefingRequest;

    private async void AIDailyBriefing_AnalyzeRequested(object sender, RoutedEventArgs e)
    {
        if (_currentData == null)
        {
            aiDailyBriefing.Status = "Dữ liệu Dashboard chưa sẵn sàng.";
            return;
        }

        _briefingRequest?.Cancel();
        _briefingRequest?.Dispose();
        _briefingRequest = new CancellationTokenSource(TimeSpan.FromSeconds(45));
        aiDailyBriefing.SetBusy(true);
        aiDailyBriefing.Status = "Finova AI đang lập bản tin từ dữ liệu thực...";

        try
        {
            var anomalies = FinancialAnomalyDetector.DetectAllAnomalies(
                _currentData.Summary, _currentData.CategoryExpenses, _currentData.Budgets, _currentData.Goals,
                _currentData.RecentTransactions);
            int daysInMonth = DateTime.DaysInMonth(DateTime.Today.Year, DateTime.Today.Month);
            int elapsedDays = Math.Max(1, DateTime.Today.Day);
            decimal projectedExpense = Math.Round(_currentData.Summary.TongChi / elapsedDays * daysInMonth, 0);
            decimal projectedBalance = _currentData.Summary.TongSoDu
                + Math.Max(0, _currentData.Summary.TongThu - _currentData.Summary.TongChi)
                - Math.Max(0, projectedExpense - _currentData.Summary.TongChi);

            string context = JsonSerializer.Serialize(new
            {
                homNay = DateTime.Today.ToString("yyyy-MM-dd"),
                tongQuan = _currentData.Summary,
                duBao = new { chiCuoiThang = projectedExpense, soDuCuoiThang = projectedBalance },
                batThuong = anomalies.Take(6).Select(x => new { x.MucDo, x.TieuDe, x.ChiTiet, x.GoiYXuLy }),
                nganSach = _currentData.Budgets.Select(x => new { x.TenDanhMuc, x.HanMuc, x.DaChi, x.PhanTram }),
                hoaDonSapToi = _currentData.RecurringBills.Select(x => new { x.TenGiaoDich, x.SoTien, x.NgayTiepTheo }),
                mucTieu = _currentData.Goals.Select(x => new { x.TenMucTieu, x.SoTienMucTieu, x.SoTienHienTai, x.HanHoanThanh })
            });
            string systemPrompt = $$"""
                Bạn là biên tập viên bản tin tài chính cá nhân của Finova. Chỉ dùng JSON được cung cấp.
                Viết tiếng Việt ngắn gọn gồm: Dự báo cuối tháng; tối đa 3 việc ưu tiên hôm nay; một điểm tích cực.
                Nêu rõ dự báo là ước tính tuyến tính, không khẳng định chắc chắn. Không bịa số liệu, lãi suất hay thu nhập.
                Không tự thực hiện giao dịch. Tối đa 900 ký tự.
                JSON: {{context}}
                """;
            string request = string.IsNullOrWhiteSpace(aiDailyBriefing.Prompt)
                ? "Tạo bản tin tài chính hôm nay cho tôi." : aiDailyBriefing.Prompt;
            string provider = aiDailyBriefing.SelectedProvider;
            GroqChatResult result = provider == "OLLAMA"
                ? await _briefingOllamaSettings.SendStructuredMessageAsync(systemPrompt, request, _briefingRequest.Token)
                : await _briefingGroqService.SendMessageAsync(
                    new[] { new ChatMessageDTO("user", request) }, systemPrompt, _briefingRequest.Token);

            aiDailyBriefing.Status = result.Success
                ? $"{(provider == "OLLAMA" ? "Ollama" : "GPT")}: {result.Content.Trim()}"
                : result.ErrorMessage ?? "Không thể kết nối tới AI.";
        }
        catch (OperationCanceledException)
        {
            aiDailyBriefing.Status = "Yêu cầu AI đã hết thời gian chờ.";
        }
        catch (Exception ex)
        {
            aiDailyBriefing.Status = "Không thể tạo bản tin: " + ex.Message;
        }
        finally
        {
            aiDailyBriefing.SetBusy(false);
        }
    }
}
