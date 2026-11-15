using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using DTO;

namespace BUS.Services.AI;

public static class AITransactionFilterParser
{
    public static string BuildSystemPrompt(DateTime today, IEnumerable<string> accounts, IEnumerable<string> categories)
    {
        string accountList = string.Join(" | ", accounts.Where(x => !string.IsNullOrWhiteSpace(x)));
        string categoryList = string.Join(" | ", categories.Where(x => !string.IsNullOrWhiteSpace(x)));
        return $$"""
            Bạn là bộ phân tích tìm kiếm giao dịch của Finova. Trả về DUY NHẤT JSON hợp lệ, không Markdown.
            Schema: {"keyword":"","loaiGiaoDich":"THU|CHI|","tenTaiKhoan":"","tenDanhMuc":"","tuNgay":"yyyy-MM-dd|","denNgay":"yyyy-MM-dd|"}
            Hôm nay: {{today:yyyy-MM-dd}}.
            Tài khoản hợp lệ: {{accountList}}.
            Danh mục hợp lệ: {{categoryList}}.
            Quy tắc: chỉ điền trường được người dùng nhắc đến; hiểu các cụm như hôm nay, tuần này, tháng này,
            tháng trước và quý này. Tên tài khoản/danh mục phải chọn gần nhất từ danh sách, không tự bịa.
            "thu/nhận/lương" là THU; "chi/mua/trả/thanh toán" là CHI. keyword chỉ chứa nội dung cần tìm,
            không lặp tên tài khoản, danh mục hoặc thời gian.
            """;
    }

    public static bool TryParse(string response, out AITransactionFilterDTO filter, out string error)
    {
        filter = new AITransactionFilterDTO();
        error = string.Empty;
        try
        {
            string value = Regex.Replace(response ?? string.Empty, @"<think>[\s\S]*?</think>", string.Empty,
                RegexOptions.IgnoreCase).Trim();
            int start = value.IndexOf('{');
            int end = value.LastIndexOf('}');
            if (start < 0 || end <= start) throw new JsonException();

            using JsonDocument document = JsonDocument.Parse(value[start..(end + 1)]);
            JsonElement root = document.RootElement;
            string type = ReadString(root, "loaiGiaoDich").ToUpperInvariant();
            if (type is not ("THU" or "CHI")) type = string.Empty;

            filter = new AITransactionFilterDTO
            {
                Keyword = ReadString(root, "keyword"),
                LoaiGiaoDich = type,
                TenTaiKhoan = ReadString(root, "tenTaiKhoan"),
                TenDanhMuc = ReadString(root, "tenDanhMuc"),
                TuNgay = ReadDate(root, "tuNgay"),
                DenNgay = ReadDate(root, "denNgay")
            };
            if (string.IsNullOrWhiteSpace(filter.Keyword) && string.IsNullOrWhiteSpace(filter.LoaiGiaoDich) &&
                string.IsNullOrWhiteSpace(filter.TenTaiKhoan) && string.IsNullOrWhiteSpace(filter.TenDanhMuc) &&
                !filter.TuNgay.HasValue && !filter.DenNgay.HasValue)
            {
                error = "AI chưa nhận ra điều kiện lọc nào. Hãy nêu loại thu/chi, danh mục, tài khoản hoặc thời gian.";
                return false;
            }
            if (filter.TuNgay.HasValue && filter.DenNgay.HasValue && filter.TuNgay > filter.DenNgay)
                (filter.TuNgay, filter.DenNgay) = (filter.DenNgay, filter.TuNgay);
            return true;
        }
        catch (Exception ex) when (ex is JsonException or FormatException or InvalidOperationException)
        {
            error = "AI chưa hiểu được bộ lọc. Hãy thử câu ngắn hơn, ví dụ: chi ăn uống tháng này.";
            return false;
        }
    }

    private static string ReadString(JsonElement root, string name) =>
        root.TryGetProperty(name, out JsonElement value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()?.Trim() ?? string.Empty : string.Empty;

    private static DateTime? ReadDate(JsonElement root, string name)
    {
        string value = ReadString(root, name);
        return DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out DateTime date) ? date.Date : null;
    }
}
