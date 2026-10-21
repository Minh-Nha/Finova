using System;
using System.Collections.Generic;

namespace DTO
{
    public class GiaoDichDTO
    {
        public long MaGiaoDich { get; set; }
        public int MaNguoiDung { get; set; }
        public int MaTaiKhoan { get; set; }
        public int MaDanhMuc { get; set; }
        public decimal SoTien { get; set; }
        public string LoaiGiaoDich { get; set; } = "CHI"; // 'THU' hoặc 'CHI'
        public string? NoiDung { get; set; }
        public DateTime NgayGiaoDich { get; set; } = DateTime.Now;
        public string Nguon { get; set; } = "NHAP_TAY";
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public DateTime? NgayCapNhat { get; set; }
        public bool TrangThai { get; set; } = true;

        // Joined fields for display
        public string TenDanhMuc { get; set; } = string.Empty;
        public string BieuTuongDanhMuc { get; set; } = "📦";
        public string TenTaiKhoan { get; set; } = string.Empty;

        public string BieuTuongIcon
        {
            get
            {
                string name = (TenDanhMuc ?? "").ToLowerInvariant();

                // Cố định
                if (name.Contains("nhà") || name.Contains("nha")) return "🏠";
                if (name.Contains("điện") || name.Contains("dien")) return "⚡";
                if (name.Contains("nước") || name.Contains("nuoc")) return "💧";
                if (name.Contains("mạng") || name.Contains("internet")) return "🌐";
                if (name.Contains("thoại") || name.Contains("phone")) return "📱";
                if (name.Contains("học") || name.Contains("hoc phi")) return "🎓";
                if (name.Contains("bảo hiểm") || name.Contains("bao hiem")) return "🛡️";
                if (name.Contains("trả góp") || name.Contains("tra gop")) return "📆";
                if (name.Contains("xe") || name.Contains("gửi xe")) return "🅿️";
                if (name.Contains("dịch vụ") || name.Contains("hóa đơn") || name.Contains("hoa don")) return "🧾";

                // Khác
                if (name.Contains("ăn uống") || name.Contains("an uong")) return "🍜";
                if (name.Contains("cà phê") || name.Contains("ca phe")) return "☕";
                if (name.Contains("chợ") || name.Contains("cho")) return "🧺";
                if (name.Contains("mua sắm") || name.Contains("mua sam")) return "🛍️";
                if (name.Contains("xăng") || name.Contains("fuel")) return "⛽";
                if (name.Contains("đi lại") || name.Contains("di lai")) return "🚗";
                if (name.Contains("sức khỏe") || name.Contains("suc khoe")) return "❤️‍🩹";
                if (name.Contains("thuốc") || name.Contains("y tế") || name.Contains("y te")) return "💊";
                if (name.Contains("giải trí") || name.Contains("giai tri")) return "🎮";
                if (name.Contains("du lịch") || name.Contains("du lich")) return "✈️";
                if (name.Contains("làm đẹp") || name.Contains("lam dep")) return "✨";
                if (name.Contains("quần áo") || name.Contains("quan ao")) return "👕";
                if (name.Contains("quà") || name.Contains("hiếu hỉ")) return "🎁";
                if (name.Contains("thú cưng") || name.Contains("thu cung")) return "🐾";

                // Thu nhập & Tiện ích
                if (name.Contains("lương") || name.Contains("luong")) return "💼";
                if (name.Contains("thưởng") || name.Contains("thuong")) return "🎁";
                if (name.Contains("số dư") || name.Contains("so du")) return "💰";
                if (name.Contains("rút tiền") || name.Contains("rut tien")) return "💸";
                if (name.Contains("freelance") || name.Contains("phụ")) return "💰";
                if (name.Contains("đầu tư") || name.Contains("dau tu")) return "📈";
                if (LoaiGiaoDich == "THU") return "💰";
                return "💸";
            }
        }

        // Presentation helpers for DataGrid
        public string NgayFormatted => NgayGiaoDich.ToString("dd/MM/yyyy");
        
        public string SoTienFormatted => LoaiGiaoDich == "THU"
            ? $"+ {SoTien:N0} đ"
            : $"- {SoTien:N0} đ";

        public string SoTienColor => LoaiGiaoDich == "THU"
            ? "#16A34A"   // Green for income
            : "#E8472A";  // Primary red/orange for expense

        public string LoaiGiaoDichText => LoaiGiaoDich == "THU" ? "Thu nhập" : "Chi tiêu";

        public string GhiChuDisplay => TenTaiKhoan;
    }

    public class GiaoDichFilterDTO
    {
        public string? Keyword { get; set; }
        public string? LoaiGiaoDich { get; set; } // "ALL", "THU", "CHI"
        public int? MaTaiKhoan { get; set; }
        public int? MaDanhMuc { get; set; }
        public DateTime? TuNgay { get; set; }
        public DateTime? DenNgay { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class GiaoDichPagingResultDTO
    {
        public List<GiaoDichDTO> Items { get; set; } = new List<GiaoDichDTO>();
        public int TotalRecords { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalRecords / PageSize) : 1;
    }

    public class GiaoDichOverviewDTO
    {
        public decimal TongThu { get; set; }
        public int SoGiaoDichThu { get; set; }
        public decimal TongChi { get; set; }
        public int SoGiaoDichChi { get; set; }
        public decimal ChenhLech => TongThu - TongChi;
    }
}
