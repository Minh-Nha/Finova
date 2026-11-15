using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using DTO;

namespace BUS.Services.AI;

public static class AIBudgetDraftParser
{
    public static string BuildSystemPrompt(
        string categoryName, DateTime startDate, DateTime endDate,
        decimal historicalSpend, int transactionCount, int historyDays)
    {
        int targetDays = Math.Max(1, (endDate.Date - startDate.Date).Days + 1);
        decimal dailyAverage = historyDays > 0 ? historicalSpend / historyDays : 0;
        decimal projected = Math.Round(dailyAverage * targetDays, 0);
        return $$"""
            Bạn là bộ đề xuất hạn mức ngân sách của Finova. Trả về DUY NHẤT một JSON hợp lệ, không Markdown, không giải thích ngoài JSON.
            Schema: {"hanMuc":0,"lyDo":"..."}
            Danh mục: {{categoryName}}.
            Kỳ ngân sách: {{startDate:yyyy-MM-dd}} đến {{endDate:yyyy-MM-dd}} ({{targetDays}} ngày).
            Dữ liệu tổng hợp {{historyDays}} ngày gần đây: tổng chi {{historicalSpend:0}} VND, {{transactionCount}} giao dịch, trung bình {{dailyAverage:0}} VND/ngày.
            Mức dự phóng theo trung bình ngày là {{projected:0}} VND.
            Hãy đề xuất hạn mức VND nguyên dương, thực tế và có tính kiểm soát. Khi có lịch sử, ưu tiên mức gần dự phóng nhưng có thể giảm hợp lý tối đa 15% cho danh mục linh hoạt hoặc thêm vùng đệm tối đa 10% cho khoản thiết yếu.
            Khi chưa có lịch sử, nêu rõ đây là mức khởi điểm thận trọng; không bịa rằng người dùng đã từng chi số tiền nào.
            lyDo viết tiếng Việt, tối đa 180 ký tự, nêu căn cứ bằng số liệu.
            """;
    }

    public static bool TryParse(string response, out AIBudgetDraftDTO draft, out string error)
    {
        draft = new AIBudgetDraftDTO();
        error = string.Empty;
        try
        {
            string json = ExtractJson(response);
            using var document = JsonDocument.Parse(json);
            JsonElement root = document.RootElement;
            decimal amount = ReadDecimal(root, "hanMuc");
            string reason = root.TryGetProperty("lyDo", out var reasonElement) &&
                            reasonElement.ValueKind == JsonValueKind.String
                ? reasonElement.GetString()?.Trim() ?? string.Empty : string.Empty;
            if (amount <= 0 || amount > 1_000_000_000_000m)
            {
                error = "AI chưa đề xuất được hạn mức hợp lệ.";
                return false;
            }

            draft = new AIBudgetDraftDTO
            {
                HanMuc = Math.Round(amount, 0),
                LyDo = reason.Length <= 180 ? reason : reason[..180]
            };
            return true;
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException)
        {
            error = "AI trả về dữ liệu chưa đúng định dạng. Hãy thử lại.";
            return false;
        }
    }

    private static string ExtractJson(string value)
    {
        value = Regex.Replace(value ?? string.Empty, @"<think>[\s\S]*?</think>", string.Empty,
            RegexOptions.IgnoreCase).Trim();
        int start = value.IndexOf('{');
        int end = value.LastIndexOf('}');
        if (start < 0 || end <= start) throw new JsonException();
        return value[start..(end + 1)];
    }

    private static decimal ReadDecimal(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out var value)) return 0;
        if (value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out decimal number)) return number;
        return value.ValueKind == JsonValueKind.String && decimal.TryParse(value.GetString(),
            NumberStyles.Number, CultureInfo.InvariantCulture, out number) ? number : 0;
    }
}
