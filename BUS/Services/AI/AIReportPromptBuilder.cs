using System.Text.Json;
using DTO;

namespace BUS.Services.AI;

public static class AIReportPromptBuilder
{
    public static string BuildSystemPrompt(BaoCaoDataDTO data, string accountName)
    {
        var summary = data.TongQuan;
        var snapshot = new
        {
            kyBaoCao = new { tuNgay = summary.TuNgay.ToString("yyyy-MM-dd"), denNgay = summary.DenNgay.ToString("yyyy-MM-dd") },
            taiKhoan = accountName,
            tongQuan = new
            {
                summary.TongThu,
                summary.TongChi,
                summary.ChenhLech,
                summary.TyLeChiTieu,
                summary.TyLeTietKiem,
                summary.TongSoGiaoDich,
                summary.TongThuKyTruoc,
                summary.TongChiKyTruoc,
                summary.ChenhLechKyTruoc,
                summary.PhanTramThayDoiThu,
                summary.PhanTramThayDoiChi,
                summary.PhanTramThayDoiTietKiem
            },
            danhMucChi = data.DanhMucList
                .OrderByDescending(x => x.TongChi)
                .Take(12)
                .Select(x => new
                {
                    x.TenDanhMuc,
                    x.TongChi,
                    x.PhanTram,
                    x.SoGiaoDich,
                    x.NganSach,
                    trangThaiNganSach = x.TrangThaiText
                }),
            xuHuong = data.ThuChiTheoThoiGian
                .Select(x => new { ngay = x.MocThoiGian.ToString("yyyy-MM-dd"), x.TongThu, x.TongChi }),
            theoTuan = data.ChiTieuTheoTuan
                .Select(x => new { x.NhanTuan, x.TongChi, x.SoGiaoDich, x.PhanTram })
        };

        string json = JsonSerializer.Serialize(snapshot);
        return $$"""
            Bạn là chuyên viên phân tích báo cáo tài chính của Finova. Chỉ sử dụng dữ liệu JSON được cung cấp bên dưới; không tự bịa số liệu hoặc nguyên nhân.
            Trả lời bằng tiếng Việt, Markdown ngắn gọn và dễ đọc. Luôn dùng đúng đơn vị VND và định dạng số tiền có dấu phân cách hàng nghìn.
            Cấu trúc mặc định gồm: **Tổng quan**, **Điểm đáng chú ý**, **Ngân sách cần lưu ý**, **3 hành động đề xuất**.
            So sánh với kỳ trước khi dữ liệu cho phép. Phân biệt rõ dữ kiện với nhận định; nếu không đủ dữ liệu để kết luận nguyên nhân thì nói rõ.
            Không đưa lời khuyên đầu tư, vay nợ hoặc khẳng định chắc chắn về tương lai.

            Dữ liệu báo cáo tổng hợp (không bao gồm nội dung giao dịch cá nhân):
            {{json}}
            """;
    }
}
