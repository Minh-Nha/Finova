using System.Text.Json;
using System.Text.RegularExpressions;
using DTO;

namespace BUS.Services.AI;

public static class AICategoryDraftParser
{
    public static string BuildSystemPrompt(
        IEnumerable<string> existingCategories,
        IEnumerable<(string Tag, string Label)> availableIcons)
    {
        string existing = string.Join(" | ", existingCategories.Where(x => !string.IsNullOrWhiteSpace(x)));
        string icons = string.Join(" | ", availableIcons.Select(x => $"{x.Tag}: {x.Label}"));
        return $$"""
            Bạn là bộ đề xuất danh mục tài chính cho Finova. Đọc nhu cầu tiếng Việt của người dùng và trả về DUY NHẤT một JSON hợp lệ, không Markdown, không giải thích.
            Schema: {"tenDanhMuc":"...","nhomDanhMuc":"CO_DINH|KHAC","bieuTuong":"tag","apDungNganSach":true}
            Tên danh mục dài 2-100 ký tự, rõ nghĩa, không có emoji hoặc ký tự trang trí.
            CO_DINH dành cho khoản thiết yếu hoặc lặp lại tương đối ổn định; KHAC dành cho khoản linh hoạt, không thiết yếu hoặc thu nhập.
            apDungNganSach=true cho danh mục chi tiêu cần kiểm soát; false cho thu nhập hoặc khoản không phù hợp lập ngân sách.
            bieuTuong bắt buộc chọn đúng một tag trong danh sách: {{icons}}.
            Các danh mục đang có: {{existing}}. Hạn chế tạo tên trùng hoặc gần như trùng; nếu nhu cầu đã có danh mục tương đương, vẫn đề xuất tên ngắn gọn sát nhu cầu nhất để người dùng quyết định.
            """;
    }

    public static bool TryParse(string response, ISet<string> allowedIcons,
        out AICategoryDraftDTO draft, out string error)
    {
        draft = new AICategoryDraftDTO();
        error = string.Empty;
        try
        {
            string json = ExtractJson(response);
            using var document = JsonDocument.Parse(json);
            JsonElement root = document.RootElement;
            string name = ReadString(root, "tenDanhMuc").Trim();
            string group = ReadString(root, "nhomDanhMuc").Trim().ToUpperInvariant();
            string icon = ReadString(root, "bieuTuong").Trim();
            bool budget = root.TryGetProperty("apDungNganSach", out var budgetElement) &&
                          budgetElement.ValueKind is JsonValueKind.True or JsonValueKind.False
                ? budgetElement.GetBoolean() : group != "KHAC";

            if (name.Length is < 2 or > 100 || group is not ("CO_DINH" or "KHAC"))
            {
                error = "AI chưa xác định được tên hoặc nhóm danh mục hợp lệ.";
                return false;
            }

            if (!allowedIcons.Contains(icon)) icon = "ellipsis";
            draft = new AICategoryDraftDTO
            {
                TenDanhMuc = name,
                NhomDanhMuc = group,
                BieuTuong = icon,
                ApDungNganSach = budget
            };
            return true;
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException)
        {
            error = "AI trả về dữ liệu chưa đúng định dạng. Hãy mô tả nhu cầu rõ hơn rồi thử lại.";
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
        root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? string.Empty : string.Empty;
}
