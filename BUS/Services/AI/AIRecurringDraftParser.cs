using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using DTO;

namespace BUS.Services.AI;

public static class AIRecurringDraftParser
{
    public static string BuildSystemPrompt(IEnumerable<string> accounts, IEnumerable<string> categories)
    {
        string accountList = string.Join(" | ", accounts.Where(x => !string.IsNullOrWhiteSpace(x)));
        string categoryList = string.Join(" | ", categories.Where(x => !string.IsNullOrWhiteSpace(x)));
        return $$"""
            Bạn là bộ trích xuất lịch giao dịch định kỳ của Finova. Trả về DUY NHẤT một JSON hợp lệ, không Markdown, không giải thích.
            Schema: {"loai":"THU|CHI|CHUYEN_TIEN","tenGiaoDich":"...","soTien":0,"tanSuat":"HANG_NGAY|HANG_TUAN|HANG_THANG|HANG_NAM","taiKhoanNguon":"...","taiKhoanDich":"...","danhMuc":"...","ngayBatDau":"yyyy-MM-dd","ngayKetThuc":null,"tongSoLanLap":null,"ghiChu":"..."}
            Hôm nay là {{DateTime.Today:yyyy-MM-dd}}. Diễn giải ngày tiếng Việt theo ngày này. Nếu chỉ nói ngày trong tháng, chọn lần gần nhất không trước hôm nay.
            Số tiền là VND nguyên dương; 50k = 50000, 4tr = 4000000. Không tự bịa số tiền.
            Chỉ chọn tên tài khoản trong: {{accountList}}. Nếu không nói tài khoản nguồn, chọn tên đầu tiên.
            Với CHUYEN_TIEN, chọn hai tài khoản khác nhau và để danhMuc rỗng. Với THU hoặc CHI, để taiKhoanDich rỗng và chọn danh mục gần nghĩa nhất trong: {{categoryList}}.
            Nếu không nêu tần suất, suy ra từ cách nói; nếu vẫn không rõ dùng HANG_THANG.
            ngayKetThuc và tongSoLanLap là null khi người dùng không giới hạn. Ghi chú để rỗng nếu không có.
            """;
    }

    public static bool TryParse(string response, out AIRecurringDraftDTO draft, out string error)
    {
        draft = new AIRecurringDraftDTO();
        error = string.Empty;
        try
        {
            using var document = JsonDocument.Parse(ExtractJson(response));
            JsonElement root = document.RootElement;
            string type = ReadString(root, "loai").ToUpperInvariant();
            string name = ReadString(root, "tenGiaoDich").Trim();
            string frequency = ReadString(root, "tanSuat").ToUpperInvariant();
            decimal amount = ReadDecimal(root, "soTien");
            if (type is not ("THU" or "CHI" or "CHUYEN_TIEN") ||
                frequency is not ("HANG_NGAY" or "HANG_TUAN" or "HANG_THANG" or "HANG_NAM") ||
                name.Length == 0 || amount <= 0 || !TryReadDate(root, "ngayBatDau", out DateTime? start) || !start.HasValue)
            {
                error = "AI chưa nhận diện đủ loại, tên, số tiền, tần suất hoặc ngày bắt đầu.";
                return false;
            }

            TryReadDate(root, "ngayKetThuc", out DateTime? end);
            int? repeats = ReadNullableInt(root, "tongSoLanLap");
            draft = new AIRecurringDraftDTO
            {
                Loai = type,
                TenGiaoDich = name.Length <= 100 ? name : name[..100],
                SoTien = Math.Round(amount, 0),
                TanSuat = frequency,
                TaiKhoanNguon = ReadString(root, "taiKhoanNguon").Trim(),
                TaiKhoanDich = ReadString(root, "taiKhoanDich").Trim(),
                DanhMuc = ReadString(root, "danhMuc").Trim(),
                NgayBatDau = start.Value.Date < DateTime.Today ? DateTime.Today : start.Value.Date,
                NgayKetThuc = end?.Date,
                TongSoLanLap = repeats > 0 ? repeats : null,
                GhiChu = ReadString(root, "ghiChu").Trim()
            };
            if (draft.GhiChu.Length > 255) draft.GhiChu = draft.GhiChu[..255];
            if (draft.NgayKetThuc < draft.NgayBatDau) draft.NgayKetThuc = null;
            return true;
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException)
        {
            error = "AI trả về dữ liệu chưa đúng định dạng. Hãy mô tả rõ lịch định kỳ rồi thử lại.";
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

    private static int? ReadNullableInt(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null) return null;
        if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out int number)) return number;
        return value.ValueKind == JsonValueKind.String && int.TryParse(value.GetString(), out number) ? number : null;
    }

    private static bool TryReadDate(JsonElement root, string name, out DateTime? date)
    {
        date = null;
        if (!root.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null) return true;
        if (value.ValueKind != JsonValueKind.String) return false;
        if (!DateTime.TryParseExact(value.GetString(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime parsed)) return false;
        date = parsed;
        return true;
    }
}
