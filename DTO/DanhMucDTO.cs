using System;

namespace DTO
{
    public class DanhMucDTO
    {
        public int MaDanhMuc { get; set; }
        public int? MaNguoiDung { get; set; }
        public string TenDanhMuc { get; set; } = string.Empty;
        public string NhomDanhMuc { get; set; } = "KHAC"; // 'CO_DINH' hoặc 'KHAC'
        public string? BieuTuong { get; set; }
        public bool TrangThai { get; set; } = true;
        public bool ApDungNganSach { get; set; } = true;

        // Thuộc tính thống kê từ database
        public int SoGiaoDich { get; set; } = 0;
        public decimal TongTien { get; set; } = 0;

        // Trạng thái hệ thống
        public bool IsSystem => !MaNguoiDung.HasValue;
        public bool IsCoDinh => string.Equals(NhomDanhMuc, "CO_DINH", StringComparison.OrdinalIgnoreCase);

        public string BieuTuongIcon => DanhMucIconHelper.ResolveIcon(BieuTuong, TenDanhMuc, "🏷️");

        public string LucideIconKind => DanhMucIconHelper.ResolveLucideKind(BieuTuong, TenDanhMuc);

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
                string b = (BieuTuong ?? "").Trim().ToLowerInvariant();

                // Cố định
                if (b == "house" || name.Contains("nhà")) return "#9B59B6";
                if (b == "zap" || name.Contains("điện")) return "#F1C40F";
                if (b == "droplets" || name.Contains("nước")) return "#3498DB";
                if (b == "wifi" || name.Contains("mạng") || name.Contains("internet")) return "#1ABC9C";
                if (b == "smartphone" || name.Contains("thoại")) return "#3B82F6";
                if (b == "graduation-cap" || name.Contains("học")) return "#8B5CF6";
                if (b == "shield-check" || name.Contains("bảo hiểm")) return "#10B981";
                if (b == "calendar-clock" || name.Contains("trả góp")) return "#F59E0B";
                if (b == "parking-circle" || name.Contains("xe")) return "#6366F1";
                if (b == "receipt" || name.Contains("dịch vụ") || name.Contains("hóa đơn")) return "#64748B";

                // Khác
                if (b == "utensils" || name.Contains("ăn uống")) return "#E8472A";
                if (b == "coffee" || name.Contains("cà phê")) return "#8D6E63";
                if (b == "shopping-basket" || name.Contains("chợ")) return "#2ECC71";
                if (b == "shopping-bag" || name.Contains("mua sắm")) return "#E056FD";
                if (b == "car" || name.Contains("đi lại")) return "#E67E22";
                if (b == "fuel" || name.Contains("xăng")) return "#D35400";
                if (b == "heart-pulse" || name.Contains("sức khỏe")) return "#E74C3C";
                if (b == "pill" || name.Contains("thuốc") || name.Contains("y tế")) return "#FF6B81";
                if (b == "gamepad-2" || name.Contains("giải trí")) return "#8A2BE2";
                if (b == "plane" || name.Contains("du lịch")) return "#00B894";
                if (b == "sparkles" || name.Contains("làm đẹp")) return "#F368E0";
                if (b == "shirt" || name.Contains("quần áo")) return "#48DBFB";
                if (b == "gift" || name.Contains("quà") || name.Contains("hiếu hỉ")) return "#F39C12";
                if (b == "paw-print" || name.Contains("thú cưng")) return "#FF9F43";

                // Thu nhập
                if (b == "luong" || name.Contains("lương")) return "#27AE60";
                if (b == "thuong" || name.Contains("thưởng")) return "#F39C12";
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
            get => TrangThai ? "Bật" : "Tắt";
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
