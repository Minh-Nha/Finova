using System.Text.Json;
using System.Windows;
using DTO;

namespace GUI.Views;

public partial class AIReviewPreviewWindow : Window
{
    private sealed record PreviewField(string Label, string Value);

    public AIReviewPreviewWindow(AIReviewDraftDTO item)
    {
        InitializeComponent();
        txtType.Text = item.LoaiText;
        txtProvider.Text = item.ProviderText;
        txtTitle.Text = item.TieuDe;
        txtSummary.Text = item.TomTat;
        txtCreatedAt.Text = item.NgayTaoText;
        headerIcon.Kind = item.Loai switch
        {
            "GIAO_DICH" => "ReceiptText",
            "NGAN_SACH" => "ChartPie",
            "MUC_TIEU" => "Target",
            "DINH_KY" => "CalendarSync",
            _ => "ClipboardCheck"
        };
        fieldItems.ItemsSource = BuildFields(item);
    }

    private static List<PreviewField> BuildFields(AIReviewDraftDTO item)
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        try
        {
            return item.Loai switch
            {
                "GIAO_DICH" => TransactionFields(JsonSerializer.Deserialize<AITransactionDraftDTO>(item.PayloadJson, options)!),
                "MUC_TIEU" => GoalFields(JsonSerializer.Deserialize<AIGoalDraftDTO>(item.PayloadJson, options)!),
                "DINH_KY" => RecurringFields(JsonSerializer.Deserialize<AIRecurringDraftDTO>(item.PayloadJson, options)!),
                "NGAN_SACH" => BudgetFields(JsonSerializer.Deserialize<AIBudgetReviewDTO>(item.PayloadJson, options)!),
                _ => new() { new("Chi tiết", item.TomTat) }
            };
        }
        catch (Exception)
        {
            return new() { new("Chi tiết", item.TomTat) };
        }
    }

    private static List<PreviewField> TransactionFields(AITransactionDraftDTO x) => new()
    {
        new("Loại giao dịch", x.LoaiGiaoDich == "THU" ? "Thu nhập" : "Chi tiêu"),
        new("Nội dung", x.NoiDung), new("Số tiền", Money(x.SoTien)),
        new("Tài khoản", Empty(x.TenTaiKhoan)), new("Danh mục", Empty(x.TenDanhMuc)),
        new("Ngày giao dịch", x.NgayGiaoDich.ToString("dd/MM/yyyy")), new("Ghi chú", Empty(x.GhiChu))
    };

    private static List<PreviewField> GoalFields(AIGoalDraftDTO x) => new()
    {
        new("Tên mục tiêu", x.TenMucTieu), new("Số tiền mục tiêu", Money(x.SoTienMucTieu)),
        new("Đã có ban đầu", Money(x.SoTienBanDau)), new("Dự kiến nạp mỗi tháng", Money(x.SoTienMoiThang)),
        new("Hạn hoàn thành", x.HanHoanThanh.ToString("dd/MM/yyyy")), new("Mức độ ưu tiên", x.MucDoUuTien),
        new("Mô tả", Empty(x.MoTa))
    };

    private static List<PreviewField> RecurringFields(AIRecurringDraftDTO x) => new()
    {
        new("Tên giao dịch", x.TenGiaoDich), new("Loại", TypeText(x.Loai)), new("Số tiền", Money(x.SoTien)),
        new("Tần suất", FrequencyText(x.TanSuat)), new("Tài khoản nguồn", Empty(x.TaiKhoanNguon)),
        new("Tài khoản đích", Empty(x.TaiKhoanDich)), new("Danh mục", Empty(x.DanhMuc)),
        new("Ngày bắt đầu", x.NgayBatDau.ToString("dd/MM/yyyy")),
        new("Ngày kết thúc", x.NgayKetThuc?.ToString("dd/MM/yyyy") ?? "Không giới hạn"),
        new("Số lần lặp", x.TongSoLanLap?.ToString() ?? "Không giới hạn"), new("Ghi chú", Empty(x.GhiChu))
    };

    private static List<PreviewField> BudgetFields(AIBudgetReviewDTO x) => new()
    {
        new("Tên ngân sách", x.TenNganSach), new("Danh mục", x.TenDanhMuc),
        new("Hạn mức", Money(x.Draft.HanMuc)), new("Ngày bắt đầu", x.NgayBatDau.ToString("dd/MM/yyyy")),
        new("Ngày kết thúc", x.NgayKetThuc.ToString("dd/MM/yyyy")), new("Lý do AI đề xuất", Empty(x.Draft.LyDo))
    };

    private static string Money(decimal value) => $"{value:N0} đ";
    private static string Empty(string? value) => string.IsNullOrWhiteSpace(value) ? "Chưa thiết lập" : value;
    private static string TypeText(string value) => value switch { "THU" => "Thu nhập", "CHUYEN_TIEN" => "Chuyển tiền", _ => "Chi tiêu" };
    private static string FrequencyText(string value) => value switch
    {
        "HANG_NGAY" => "Hàng ngày", "HANG_TUAN" => "Hàng tuần", "HANG_NAM" => "Hàng năm", _ => "Hàng tháng"
    };

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
