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
                string b = (BieuTuong ?? "").Trim().ToLowerInvariant();

                // 1. Nhóm CỐ ĐỊNH (CO_DINH)
                if (b == "house" || name.Contains("tiền nhà") || name.Contains("nha cua") || b == "nha_cua") return "🏠";
                if (b == "zap" || name.Contains("tiền điện") || name.Contains("dien")) return "⚡";
                if (b == "droplets" || name.Contains("tiền nước") || name.Contains("nuoc")) return "💧";
                if (b == "wifi" || name.Contains("internet") || name.Contains("mạng")) return "🌐";
                if (b == "smartphone" || name.Contains("điện thoại") || name.Contains("dien thoai")) return "📱";
                if (b == "graduation-cap" || name.Contains("học phí") || name.Contains("hoc phi")) return "🎓";
                if (b == "shield-check" || name.Contains("bảo hiểm") || name.Contains("bao hiem")) return "🛡️";
                if (b == "calendar-clock" || name.Contains("trả góp") || name.Contains("tra gop")) return "📆";
                if (b == "parking-circle" || name.Contains("gửi xe") || name.Contains("gui xe")) return "🅿️";
                if (b == "receipt" || name.Contains("phí dịch vụ") || name.Contains("phi dich vu") || b == "hoa_don" || name.Contains("hóa đơn")) return "🧾";

                // 2. Nhóm KHÁC (KHAC)
                if (b == "utensils" || b == "an_uong" || name.Contains("ăn uống") || name.Contains("an uong")) return "🍜";
                if (b == "coffee" || name.Contains("cà phê") || name.Contains("ca phe")) return "☕";
                if (b == "shopping-basket" || name.Contains("đi chợ") || name.Contains("di cho")) return "🧺";
                if (b == "shopping-bag" || b == "mua_sam" || name.Contains("mua sắm") || name.Contains("mua sam")) return "🛍️";
                if (b == "car" || b == "di_lai" || name.Contains("đi lại") || name.Contains("di lai")) return "🚗";
                if (b == "fuel" || name.Contains("xăng xe") || name.Contains("xang xe")) return "⛽";
                if (b == "heart-pulse" || name.Contains("sức khỏe") || name.Contains("suc khoe")) return "❤️‍🩹";
                if (b == "pill" || b == "y_te" || name.Contains("thuốc men") || name.Contains("thuoc men") || name.Contains("y tế")) return "💊";
                if (b == "gamepad-2" || b == "giai_tri" || name.Contains("giải trí") || name.Contains("giai tri")) return "🎮";
                if (b == "plane" || name.Contains("du lịch") || name.Contains("du lich")) return "✈️";
                if (b == "sparkles" || name.Contains("làm đẹp") || name.Contains("lam dep")) return "✨";
                if (b == "shirt" || name.Contains("quần áo") || name.Contains("quan ao")) return "👕";
                if (b == "gift" || b == "thuong" || name.Contains("hiếu hỉ") || name.Contains("quà tặng") || name.Contains("thưởng")) return "🎁";
                if (b == "paw-print" || name.Contains("thú cưng") || name.Contains("thu cung")) return "🐾";

                // 3. Danh mục Thu nhập & Tiện ích hệ thống
                if (b == "luong" || name.Contains("lương") || name.Contains("luong")) return "💼";
                if (b == "so_du" || name.Contains("số dư") || name.Contains("so du")) return "💰";
                if (b == "rut_tien" || name.Contains("rút tiền") || name.Contains("rut tien")) return "💸";
                if (b == "phu" || name.Contains("freelance") || name.Contains("phụ")) return "💰";
                if (b == "dau_tu" || name.Contains("đầu tư") || name.Contains("dau tu")) return "📈";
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
                if (b == "luong" || name.Contains("lương")) return "#2ECC71";
                if (b == "thuong" || name.Contains("thưởng")) return "#F39C12";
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
