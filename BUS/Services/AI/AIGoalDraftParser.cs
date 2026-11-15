using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using DTO;

namespace BUS.Services.AI;

public static class AIGoalDraftParser
{
    public static string BuildSystemPrompt(DateTime today)
    {
        return $$"""
            Bạn là trợ lý lập mục tiêu tài chính của Finova. Trả về DUY NHẤT một JSON hợp lệ, không Markdown và không giải thích ngoài JSON.
            Schema: {"tenMucTieu":"...","soTienMucTieu":0,"soTienBanDau":0,"soTienMoiThang":0,"hanHoanThanh":"yyyy-MM-dd","mucDoUuTien":"Cao|Trung bình|Thấp","moTa":"..."}
            Hôm nay là {{today:yyyy-MM-dd}}.
            Quy tắc:
            - Các số tiền là VND nguyên, không âm; soTienMucTieu phải dương và soTienBanDau không vượt mục tiêu.
            - Hạn hoàn thành phải sau hôm nay. Nếu người dùng không nêu hạn, chọn mốc thực tế từ 3 đến 24 tháng.
            - Nếu không nêu số tiền mỗi tháng, tính từ phần còn thiếu chia cho số tháng còn lại.
            - Không bịa thu nhập hay số dư của người dùng.
            - Tên tối đa 100 ký tự, mô tả tối đa 255 ký tự.
            """;
    }

    public static bool TryParse(string response, DateTime today, out AIGoalDraftDTO draft, out string error)
    {
        draft = new AIGoalDraftDTO();
        error = string.Empty;
        try
        {
            string json = ExtractJson(response);
            using var document = JsonDocument.Parse(json);
            JsonElement root = document.RootElement;

            string name = ReadString(root, "tenMucTieu");
            decimal target = ReadDecimal(root, "soTienMucTieu");
            decimal saved = Math.Max(0, ReadDecimal(root, "soTienBanDau"));
            decimal monthly = Math.Max(0, ReadDecimal(root, "soTienMoiThang"));
            string priority = ReadString(root, "mucDoUuTien");
            string description = ReadString(root, "moTa");
            string deadlineRaw = ReadString(root, "hanHoanThanh");

            if (string.IsNullOrWhiteSpace(name) || target <= 0 || target > 1_000_000_000_000m)
            {
                error = "AI chưa tạo được mục tiêu hợp lệ.";
                return false;
            }
            if (!DateTime.TryParseExact(deadlineRaw, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime deadline) || deadline.Date <= today.Date)
            {
                error = "AI trả về thời hạn chưa hợp lệ. Hãy mô tả rõ thời gian mong muốn.";
                return false;
            }

            saved = Math.Min(saved, target);
            priority = priority is "Cao" or "Trung bình" or "Thấp" ? priority : "Trung bình";
            if (monthly <= 0)
            {
                int months = Math.Max(1, (int)Math.Ceiling((deadline.Date - today.Date).TotalDays / 30d));
                monthly = Math.Ceiling((target - saved) / months);
            }
            priority = priority is "Cao" or "Thấp" ? priority : "Trung bình";

            draft = new AIGoalDraftDTO
            {
                TenMucTieu = name.Length <= 100 ? name : name[..100],
                SoTienMucTieu = Math.Round(target, 0),
                SoTienBanDau = Math.Round(saved, 0),
                SoTienMoiThang = Math.Round(monthly, 0),
                HanHoanThanh = deadline.Date,
                MucDoUuTien = priority,
                MoTa = description.Length <= 255 ? description : description[..255]
            };
            return true;
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException)
        {
            error = "AI trả về dữ liệu chưa đúng định dạng. Hãy thử mô tả lại ngắn gọn hơn.";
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

    private static string ReadString(JsonElement root, string name) =>
        root.TryGetProperty(name, out JsonElement value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()?.Trim() ?? string.Empty
            : string.Empty;

    private static decimal ReadDecimal(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out JsonElement value)) return 0;
        if (value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out decimal number)) return number;
        return value.ValueKind == JsonValueKind.String && decimal.TryParse(value.GetString(),
            NumberStyles.Number, CultureInfo.InvariantCulture, out number) ? number : 0;
    }
}
