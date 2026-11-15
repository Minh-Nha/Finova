namespace DTO;

/// <summary>Bản nháp lịch giao dịch định kỳ do AI trích xuất.</summary>
public sealed class AIRecurringDraftDTO
{
    public string Loai { get; set; } = "CHI";
    public string TenGiaoDich { get; set; } = string.Empty;
    public decimal SoTien { get; set; }
    public string TanSuat { get; set; } = "HANG_THANG";
    public string TaiKhoanNguon { get; set; } = string.Empty;
    public string TaiKhoanDich { get; set; } = string.Empty;
    public string DanhMuc { get; set; } = string.Empty;
    public DateTime NgayBatDau { get; set; } = DateTime.Today;
    public DateTime? NgayKetThuc { get; set; }
    public int? TongSoLanLap { get; set; }
    public string GhiChu { get; set; } = string.Empty;
}
