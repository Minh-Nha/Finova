using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using DTO;

namespace BUS.Services.AI;

public static class AITransferDraftParser
{
    public static string BuildSystemPrompt(IEnumerable<TaiKhoanDTO> accounts)
    {
        string accountList = string.Join("\n", accounts.Select(a =>
            $"- id={a.MaTaiKhoan}; tên={a.TenTaiKhoan}; ngân hàng={a.TenNganHang}; số dư={a.SoDu:0} VND"));
        return $$"""
            Bạn là bộ tạo bản nháp chuyển tiền nội bộ của Finova. Trả về DUY NHẤT JSON hợp lệ, không Markdown.
            Schema: {"taiKhoanNguonId":0,"taiKhoanDichId":0,"soTien":0,"noiDung":"..."}
            Chỉ được chọn hai tài khoản khác nhau trong danh sách sau:
            {{accountList}}
            Quy tắc: số tiền VND nguyên dương, không vượt số dư tài khoản nguồn. Không tự thực hiện giao dịch. Nội dung tối đa 255 ký tự.
            Nếu mô tả mơ hồ, chọn tài khoản khớp tên/ngân hàng rõ nhất; không bịa ID ngoài danh sách.
            """;
    }

    public static bool TryParse(string response, IReadOnlyCollection<TaiKhoanDTO> accounts,
        out AITransferDraftDTO draft, out string error)
    {
        draft = new AITransferDraftDTO();
        error = string.Empty;
        try
        {
            string clean = Regex.Replace(response ?? string.Empty, @"<think>[\s\S]*?</think>", string.Empty,
                RegexOptions.IgnoreCase).Trim();
            int start = clean.IndexOf('{');
            int end = clean.LastIndexOf('}');
            if (start < 0 || end <= start) throw new JsonException();
            using var document = JsonDocument.Parse(clean[start..(end + 1)]);
            JsonElement root = document.RootElement;
            int sourceId = ReadInt(root, "taiKhoanNguonId");
            int destinationId = ReadInt(root, "taiKhoanDichId");
            decimal amount = ReadDecimal(root, "soTien");
            string content = root.TryGetProperty("noiDung", out JsonElement contentValue) &&
                             contentValue.ValueKind == JsonValueKind.String
                ? contentValue.GetString()?.Trim() ?? string.Empty : string.Empty;
            TaiKhoanDTO? source = accounts.FirstOrDefault(x => x.MaTaiKhoan == sourceId);
            TaiKhoanDTO? destination = accounts.FirstOrDefault(x => x.MaTaiKhoan == destinationId);
            if (source == null || destination == null || sourceId == destinationId)
            {
                error = "AI chưa xác định được hai tài khoản hợp lệ.";
                return false;
            }
            if (amount <= 0 || amount > source.SoDu)
            {
                error = "Số tiền AI đề xuất không hợp lệ hoặc vượt số dư tài khoản nguồn.";
                return false;
            }
            draft = new AITransferDraftDTO
            {
                TaiKhoanNguonId = sourceId,
                TaiKhoanDichId = destinationId,
                SoTien = Math.Round(amount, 0),
                NoiDung = content.Length <= 255 ? content : content[..255]
            };
            return true;
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException)
        {
            error = "AI trả về bản nháp chưa đúng định dạng. Hãy thử lại.";
            return false;
        }
    }

    private static int ReadInt(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out JsonElement value)) return 0;
        if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out int number)) return number;
        return value.ValueKind == JsonValueKind.String && int.TryParse(value.GetString(), out number) ? number : 0;
    }

    private static decimal ReadDecimal(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out JsonElement value)) return 0;
        if (value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out decimal number)) return number;
        return value.ValueKind == JsonValueKind.String && decimal.TryParse(value.GetString(),
            NumberStyles.Number, CultureInfo.InvariantCulture, out number) ? number : 0;
    }
}
