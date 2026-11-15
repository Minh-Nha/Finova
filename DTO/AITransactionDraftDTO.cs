namespace DTO;

/// <summary>
/// Bản nháp giao dịch do AI trích xuất. Bản nháp chỉ được dùng để điền form,
/// không bao giờ được lưu thẳng xuống cơ sở dữ liệu.
/// </summary>
public sealed class AITransactionDraftDTO
{
    public string LoaiGiaoDich { get; set; } = "CHI";
    public string NoiDung { get; set; } = string.Empty;
    public decimal SoTien { get; set; }
    public string TenTaiKhoan { get; set; } = string.Empty;
    public string TenDanhMuc { get; set; } = string.Empty;
    public DateTime NgayGiaoDich { get; set; } = DateTime.Today;
    public string GhiChu { get; set; } = string.Empty;
}
