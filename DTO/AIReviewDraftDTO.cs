namespace DTO;

public sealed class AIReviewDraftDTO
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int MaNguoiDung { get; set; }
    public string Loai { get; set; } = string.Empty;
    public string TieuDe { get; set; } = string.Empty;
    public string TomTat { get; set; } = string.Empty;
    public string Provider { get; set; } = "GPT";
    public string PayloadJson { get; set; } = "{}";
    public string TrangThai { get; set; } = "CHO_XAC_NHAN";
    public DateTime NgayTao { get; set; } = DateTime.Now;

    public string LoaiText => Loai switch
    {
        "GIAO_DICH" => "Giao dịch",
        "NGAN_SACH" => "Ngân sách",
        "MUC_TIEU" => "Mục tiêu",
        "DINH_KY" => "Định kỳ",
        _ => "Đề xuất AI"
    };
    public string ProviderText => Provider == "OLLAMA" ? "Ollama" : "GPT";
    public string NgayTaoText => NgayTao.ToString("dd/MM/yyyy HH:mm");
    public string TrangThaiText => TrangThai == "DA_XAC_NHAN" ? "Đã xác nhận" : "Chờ xác nhận";
}

public sealed class AIBudgetReviewDTO
{
    public AIBudgetDraftDTO Draft { get; set; } = new();
    public string TenDanhMuc { get; set; } = string.Empty;
    public string TenNganSach { get; set; } = string.Empty;
    public DateTime NgayBatDau { get; set; }
    public DateTime NgayKetThuc { get; set; }
}
