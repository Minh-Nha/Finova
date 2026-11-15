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

        public string BieuTuongIcon => DanhMucIconHelper.ResolveIcon(BieuTuongDanhMuc, TenDanhMuc, LoaiGiaoDich == "THU" ? "💰" : "💸");

        public string LucideIconKind => DanhMucIconHelper.ResolveLucideKind(
            BieuTuongDanhMuc,
            TenDanhMuc,
            LoaiGiaoDich == "THU" ? "TrendingUp" : "TrendingDown");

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
