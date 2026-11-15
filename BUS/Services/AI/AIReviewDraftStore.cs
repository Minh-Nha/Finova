using System.Text.Json;
using DTO;

namespace BUS.Services.AI;

/// <summary>Kho bản nháp AI trong phiên chạy hiện tại; không tự ghi dữ liệu nghiệp vụ.</summary>
public static class AIReviewDraftStore
{
    private static readonly object Sync = new();
    private static readonly List<AIReviewDraftDTO> Items = new();
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    public static event Action? Changed;

    public static AIReviewDraftDTO Add<T>(int userId, string type, string title, string summary,
        string provider, T payload)
    {
        var item = new AIReviewDraftDTO
        {
            MaNguoiDung = userId,
            Loai = type,
            TieuDe = title,
            TomTat = summary,
            Provider = provider,
            PayloadJson = JsonSerializer.Serialize(payload)
        };
        lock (Sync) Items.Insert(0, item);
        Changed?.Invoke();
        return item;
    }

    public static int CaptureFromAssistantResponse(int userId, string provider, string response)
    {
        if (userId <= 0 || string.IsNullOrWhiteSpace(response) ||
            !response.Contains("finovaDrafts", StringComparison.OrdinalIgnoreCase)) return 0;
        try
        {
            int start = response.IndexOf('{');
            int end = response.LastIndexOf('}');
            if (start < 0 || end <= start) return 0;
            using JsonDocument document = JsonDocument.Parse(response[start..(end + 1)]);
            if (!document.RootElement.TryGetProperty("finovaDrafts", out JsonElement drafts) ||
                drafts.ValueKind != JsonValueKind.Array) return 0;

            int count = 0;
            foreach (JsonElement entry in drafts.EnumerateArray())
            {
                string type = entry.TryGetProperty("type", out var typeNode) ? typeNode.GetString() ?? "" : "";
                string title = entry.TryGetProperty("title", out var titleNode) ? titleNode.GetString() ?? "Bản nháp AI" : "Bản nháp AI";
                string summary = entry.TryGetProperty("summary", out var summaryNode) ? summaryNode.GetString() ?? "" : "";
                if (!entry.TryGetProperty("data", out JsonElement data) || !IsValidPayload(type, data)) continue;
                AddRaw(userId, type, title, summary, provider, data.GetRawText());
                count++;
            }
            return count;
        }
        catch (JsonException) { return 0; }
    }

    private static bool IsValidPayload(string type, JsonElement data)
    {
        try
        {
            return type switch
            {
                "GIAO_DICH" => JsonSerializer.Deserialize<AITransactionDraftDTO>(data.GetRawText(), JsonOptions)?.SoTien > 0,
                "MUC_TIEU" => JsonSerializer.Deserialize<AIGoalDraftDTO>(data.GetRawText(), JsonOptions)?.SoTienMucTieu > 0,
                "DINH_KY" => JsonSerializer.Deserialize<AIRecurringDraftDTO>(data.GetRawText(), JsonOptions)?.SoTien > 0,
                "NGAN_SACH" => JsonSerializer.Deserialize<AIBudgetReviewDTO>(data.GetRawText(), JsonOptions)?.Draft.HanMuc > 0,
                _ => false
            };
        }
        catch (JsonException) { return false; }
    }

    public static string RemoveEmbeddedPayload(string response)
    {
        int marker = response.IndexOf("\"finovaDrafts\"", StringComparison.OrdinalIgnoreCase);
        if (marker < 0) return response;
        int start = response.LastIndexOf('{', marker);
        int end = response.LastIndexOf('}');
        return start >= 0 && end > start ? response.Remove(start, end - start + 1).TrimEnd() : response;
    }

    private static void AddRaw(int userId, string type, string title, string summary, string provider, string json)
    {
        var item = new AIReviewDraftDTO
        {
            MaNguoiDung = userId, Loai = type, TieuDe = title, TomTat = summary,
            Provider = provider, PayloadJson = json
        };
        lock (Sync) Items.Insert(0, item);
        Changed?.Invoke();
    }

    public static List<AIReviewDraftDTO> GetPending(int userId)
    {
        lock (Sync)
            return Items.Where(x => x.MaNguoiDung == userId && x.TrangThai == "CHO_XAC_NHAN")
                .OrderByDescending(x => x.NgayTao).ToList();
    }

    public static void Confirm(Guid id, int userId) => Update(id, userId, "DA_XAC_NHAN");
    public static void Discard(Guid id, int userId)
    {
        lock (Sync) Items.RemoveAll(x => x.Id == id && x.MaNguoiDung == userId);
        Changed?.Invoke();
    }

    private static void Update(Guid id, int userId, string status)
    {
        lock (Sync)
        {
            var item = Items.FirstOrDefault(x => x.Id == id && x.MaNguoiDung == userId);
            if (item != null) item.TrangThai = status;
        }
        Changed?.Invoke();
    }
}
