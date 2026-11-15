namespace DTO;

/// <summary>Bản nháp hạn mức ngân sách do AI đề xuất.</summary>
public sealed class AIBudgetDraftDTO
{
    public decimal HanMuc { get; set; }
    public string LyDo { get; set; } = string.Empty;
}
