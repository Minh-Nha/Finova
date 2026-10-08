using System;

namespace DTO
{
    public class ChuyenTienDTO
    {
        public long MaChuyenTien { get; set; }
        public int MaNguoiDung { get; set; }
        public int TaiKhoanNguon { get; set; }
        public int TaiKhoanDich { get; set; }
        public decimal SoTien { get; set; }
        public DateTime NgayChuyen { get; set; } = DateTime.Now;
        public string? NoiDung { get; set; }
        public DateTime NgayTao { get; set; } = DateTime.Now;

        // Thuộc tính hiển thị mở rộng
        public string TenTaiKhoanNguon { get; set; } = string.Empty;
        public string LoaiTaiKhoanNguon { get; set; } = string.Empty;
        public string TenTaiKhoanDich { get; set; } = string.Empty;
        public string LoaiTaiKhoanDich { get; set; } = string.Empty;

        public string SoTienFormatted => SoTien.ToString("N0") + " ₫";
        public string NgayChuyenFormatted => NgayChuyen.ToString("dd/MM/yyyy HH:mm");
        public string RouteDisplay => $"{TenTaiKhoanNguon} → {TenTaiKhoanDich}";

        public string IconNguon
        {
            get
            {
                string loai = (LoaiTaiKhoanNguon ?? "").ToLowerInvariant();
                if (loai.Contains("tien mat") || loai.Contains("tiền mặt")) return "💵";
                if (loai.Contains("vi") || loai.Contains("ví")) return "💜";
                return "🏦";
            }
        }

        public string IconDich
        {
            get
            {
                string loai = (LoaiTaiKhoanDich ?? "").ToLowerInvariant();
                if (loai.Contains("tien mat") || loai.Contains("tiền mặt")) return "💵";
                if (loai.Contains("vi") || loai.Contains("ví")) return "💜";
                return "🏦";
            }
        }
    }

    public class ChuyenTienPreviewDTO
    {
        public int MaTaiKhoanNguon { get; set; }
        public string TenTaiKhoanNguon { get; set; } = string.Empty;
        public string IconNguon { get; set; } = "🏦";
        public decimal SoDuNguonTruoc { get; set; }
        public decimal SoDuNguonSau => SoDuNguonTruoc - SoTien;

        public int MaTaiKhoanDich { get; set; }
        public string TenTaiKhoanDich { get; set; } = string.Empty;
        public string IconDich { get; set; } = "🏦";
        public decimal SoDuDichTruoc { get; set; }
        public decimal SoDuDichSau => SoDuDichTruoc + SoTien;

        public decimal SoTien { get; set; }

        public string SoTienFormatted => SoTien.ToString("N0") + " ₫";
        public string SoDuNguonTruocFormatted => SoDuNguonTruoc.ToString("N0") + " ₫";
        public string SoDuNguonSauFormatted => (SoDuNguonSau >= 0 ? SoDuNguonSau.ToString("N0") : "0") + " ₫";
        public string SoDuDichTruocFormatted => SoDuDichTruoc.ToString("N0") + " ₫";
        public string SoDuDichSauFormatted => SoDuDichSau.ToString("N0") + " ₫";

        public bool IsValid => SoTien > 0 && SoDuNguonTruoc >= SoTien && MaTaiKhoanNguon != MaTaiKhoanDich;
    }
}
