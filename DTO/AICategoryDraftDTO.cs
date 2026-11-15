namespace DTO;

/// <summary>Bản nháp danh mục do AI đề xuất, chỉ dùng để điền form.</summary>
public sealed class AICategoryDraftDTO
{
    public string TenDanhMuc { get; set; } = string.Empty;
    public string NhomDanhMuc { get; set; } = "KHAC";
    public string BieuTuong { get; set; } = "ellipsis";
    public bool ApDungNganSach { get; set; } = true;
}
