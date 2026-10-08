using System;

namespace DTO
{
    public class DanhMucDTO
    {
        public int MaDanhMuc { get; set; }
        public int? MaNguoiDung { get; set; }
        public string TenDanhMuc { get; set; } = string.Empty;
        public string Loai { get; set; } = "CHI"; // 'THU' hoặc 'CHI'
        public string NhomDanhMuc { get; set; } = "KHAC"; // 'CO_DINH' hoặc 'KHAC'
        public string? BieuTuong { get; set; }
        public bool TrangThai { get; set; } = true;

        // Thuộc tính thống kê từ database
        public int SoGiaoDich { get; set; } = 0;
        public decimal TongTien { get; set; } = 0;

        // Trạng thái hệ thống
        public bool IsSystem => !MaNguoiDung.HasValue;
        public bool IsCoDinh => string.Equals(NhomDanhMuc, "CO_DINH", StringComparison.OrdinalIgnoreCase);
        public bool IsChi => string.Equals(Loai, "CHI", StringComparison.OrdinalIgnoreCase);
        public bool IsThu => string.Equals(Loai, "THU", StringComparison.OrdinalIgnoreCase);

        public string BieuTuongIcon
        {
            get
            {
                string name = (TenDanhMuc ?? "").ToLowerInvariant();
                string b = (BieuTuong ?? "").Trim();
                if (b == "AN_UONG" || name.Contains("ăn uống") || name.Contains("an uong")) return "🍜";
                if (b == "MUA_SAM" || name.Contains("mua sắm") || name.Contains("mua sam")) return "🛒";
                if (b == "DI_LAI" || name.Contains("đi lại") || name.Contains("di lai")) return "🚗";
                if (name.Contains("tiền điện") || name.Contains("dien")) return "⚡";
                if (name.Contains("tiền nước") || name.Contains("nuoc")) return "💧";
                if (name.Contains("tiền nhà") || name.Contains("nha cua") || b == "NHA_CUA") return "🏠";
                if (name.Contains("mạng") || name.Contains("internet")) return "🌐";
                if (b == "HOA_DON" || name.Contains("hóa đơn") || name.Contains("hoa don")) return "💡";
                if (b == "GIAI_TRI" || name.Contains("giải trí") || name.Contains("giai tri")) return "🎮";
                if (b == "Y_TE" || name.Contains("y tế") || name.Contains("sức khỏe") || name.Contains("y te")) return "💊";
                if (b == "LUONG" || name.Contains("lương") || name.Contains("luong")) return "💼";
                if (b == "THUONG" || name.Contains("thưởng") || name.Contains("thuong")) return "🎁";
                if (b == "SO_DU" || name.Contains("số dư") || name.Contains("so du")) return "💰";
                if (b == "RUT_TIEN" || name.Contains("rút tiền") || name.Contains("rut tien")) return "💸";
                if (b == "PHU" || name.Contains("freelance") || name.Contains("phụ")) return "💰";
                if (b == "DAU_TU" || name.Contains("đầu tư") || name.Contains("dau tu")) return "📈";
                if (Loai == "THU") return "💵";
                return "🏷️";
            }
        }

        public string TenHienThi => $"{BieuTuongIcon} {TenDanhMuc}".Trim();

        public string SoGiaoDichText => $"{SoGiaoDich:N0} giao dịch";

        public string TongTienText
        {
            get
            {
                if (TongTien >= 1_000_000)
                    return $"{(TongTien / 1_000_000m):N1} Trđ";
                return $"{TongTien:N0} đ";
            }
        }

        public string MauSacHex
        {
            get
            {
                string name = (TenDanhMuc ?? "").ToLowerInvariant();
                if (name.Contains("ăn uống")) return "#E8472A";
                if (name.Contains("điện")) return "#F1C40F";
                if (name.Contains("nước")) return "#3498DB";
                if (name.Contains("nhà")) return "#9B59B6";
                if (name.Contains("mạng") || name.Contains("internet")) return "#1ABC9C";
                if (name.Contains("mua sắm")) return "#E056FD";
                if (name.Contains("giải trí")) return "#8A2BE2";
                if (name.Contains("đi lại")) return "#E67E22";
                if (name.Contains("y tế")) return "#E74C3C";
                if (name.Contains("lương")) return "#2ECC71";
                if (name.Contains("thưởng")) return "#F39C12";
                if (Loai == "THU") return "#27AE60";
                return "#95A5A6";
            }
        }

        public double TylePhanTram
        {
            get
            {
                if (SoGiaoDich <= 0) return 0;
                if (SoGiaoDich >= 20) return 100;
                return Math.Min(100, SoGiaoDich * 10);
            }
            set { }
        }

        public string StatusText
        {
            get => TrangThai ? "✓ Bật" : "✕ Tắt";
            set { }
        }

        public string StatusColor
        {
            get => TrangThai ? "#2ECC71" : "#888888";
            set { }
        }

        public string StatusBg
        {
            get => TrangThai ? "#E2F2E9" : "#F0F0F0";
            set { }
        }

        public override string ToString()
        {
            return TenHienThi;
        }
    }

    public class DanhMucThongKeDTO
    {
        public int TongDanhMuc { get; set; } = 0;
        public int DangHoatDong { get; set; } = 0;
        public int DanhMucCoDinh { get; set; } = 0;
        public int DanhMucKhac { get; set; } = 0;
    }
}
