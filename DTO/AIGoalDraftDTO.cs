namespace DTO;

/// <summary>Bản nháp mục tiêu tài chính do AI đề xuất để người dùng duyệt.</summary>
public sealed class AIGoalDraftDTO
{
    public string TenMucTieu { get; set; } = string.Empty;
    public decimal SoTienMucTieu { get; set; }
    public decimal SoTienBanDau { get; set; }
    public decimal SoTienMoiThang { get; set; }
    public DateTime HanHoanThanh { get; set; }
    public string MucDoUuTien { get; set; } = "Trung bình";
    public string MoTa { get; set; } = string.Empty;
}
