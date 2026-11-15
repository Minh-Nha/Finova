using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using DTO;

namespace BUS.Services.AI;

public static class AITransactionDraftParser
{
    public static string BuildSystemPrompt(IEnumerable<string> accounts, IEnumerable<string> categories)
    {
        string accountList = string.Join(" | ", accounts.Where(x => !string.IsNullOrWhiteSpace(x)));
        string categoryList = string.Join(" | ", categories.Where(x => !string.IsNullOrWhiteSpace(x)));
        return $$"""
            Bạn là bộ trích xuất giao dịch của Finova. Hãy đọc câu tiếng Việt của người dùng và trả về DUY NHẤT một JSON hợp lệ, không Markdown, không giải thích.
            Schema: {"loaiGiaoDich":"THU|CHI","noiDung":"...","soTien":0,"tenTaiKhoan":"...","tenDanhMuc":"...","ngayGiaoDich":"yyyy-MM-dd","ghiChu":"..."}
            Ngày hiện tại là {{DateTime.Today:yyyy-MM-dd}}. Hiểu các từ hôm nay, hôm qua và ngày/tháng tiếng Việt theo ngày này.
            Số tiền phải là số VND nguyên dương; 50k = 50000, 2tr = 2000000. Không tự bịa số tiền.
            Chỉ chọn tên tài khoản trong danh sách: {{accountList}}.
            Chỉ chọn tên danh mục trong danh sách: {{categoryList}}.
            Nếu người dùng không nói tài khoản, dùng tên tài khoản đầu tiên. Chọn danh mục gần nghĩa nhất.
            noiDung ngắn gọn, tự nhiên. ghiChu để rỗng nếu không có thông tin bổ sung.
            """;
    }

    public static bool TryParse(string response, out AITransactionDraftDTO draft, out string error)
    {
        draft = new AITransactionDraftDTO();
        error = string.Empty;
        try
        {
            string json = ExtractJson(response);
            using var document = JsonDocument.Parse(json);
            JsonElement root = document.RootElement;
            string type = ReadString(root, "loaiGiaoDich").ToUpperInvariant();
            string content = ReadString(root, "noiDung").Trim();
            decimal amount = ReadDecimal(root, "soTien");
            string dateText = ReadString(root, "ngayGiaoDich");

            if (type is not ("THU" or "CHI") || content.Length == 0 || amount <= 0 ||
                !DateTime.TryParseExact(dateText, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime date))
            {
                error = "AI chưa nhận diện đủ loại giao dịch, nội dung, số tiền hoặc ngày.";
                return false;
            }

            draft = new AITransactionDraftDTO
            {
                LoaiGiaoDich = type,
                NoiDung = content.Length <= 255 ? content : content[..255],
                SoTien = amount,
                TenTaiKhoan = ReadString(root, "tenTaiKhoan").Trim(),
                TenDanhMuc = ReadString(root, "tenDanhMuc").Trim(),
                NgayGiaoDich = date.Date,
                GhiChu = ReadString(root, "ghiChu").Trim()
            };
            if (draft.GhiChu.Length > 255) draft.GhiChu = draft.GhiChu[..255];
            return true;
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException)
        {
            error = "AI trả về dữ liệu chưa đúng định dạng. Hãy mô tả rõ số tiền và nội dung rồi thử lại.";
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

    private static decimal ReadDecimal(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out var value)) return 0;
        if (value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out decimal number)) return number;
        return value.ValueKind == JsonValueKind.String && decimal.TryParse(value.GetString(),
            NumberStyles.Number, CultureInfo.InvariantCulture, out number) ? number : 0;
    }
}
