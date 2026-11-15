namespace DTO;

/// <summary>Bản nháp chuyển tiền nội bộ do AI tạo, luôn cần người dùng xác nhận.</summary>
public sealed class AITransferDraftDTO
{
    public int TaiKhoanNguonId { get; set; }
    public int TaiKhoanDichId { get; set; }
    public decimal SoTien { get; set; }
    public string NoiDung { get; set; } = string.Empty;
}
