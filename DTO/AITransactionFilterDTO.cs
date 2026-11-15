using System;

namespace DTO;

/// <summary>Bản nháp bộ lọc giao dịch được AI diễn giải từ câu tự nhiên.</summary>
public sealed class AITransactionFilterDTO
{
    public string Keyword { get; set; } = string.Empty;
    public string LoaiGiaoDich { get; set; } = string.Empty;
    public string TenTaiKhoan { get; set; } = string.Empty;
    public string TenDanhMuc { get; set; } = string.Empty;
    public DateTime? TuNgay { get; set; }
    public DateTime? DenNgay { get; set; }
}
