using System;

namespace DTO
{
    public class DanhMucDTO
    {
        public int MaDanhMuc { get; set; }
        public int? MaNguoiDung { get; set; }
        public string TenDanhMuc { get; set; } = string.Empty;
        public string Loai { get; set; } = "CHI"; // 'THU' hoặc 'CHI'
        public string? BieuTuong { get; set; }
        public bool TrangThai { get; set; } = true;

        public string BieuTuongIcon
        {
            get
            {
                string name = (TenDanhMuc ?? "").ToLowerInvariant();
                string b = (BieuTuong ?? "").Trim();
                if (b == "AN_UONG" || name.Contains("ăn uống") || name.Contains("an uong")) return "🍜";
                if (b == "MUA_SAM" || name.Contains("mua sắm") || name.Contains("mua sam")) return "🛒";
                if (b == "DI_LAI" || name.Contains("đi lại") || name.Contains("di lai")) return "🚗";
                if (b == "HOA_DON" || name.Contains("hóa đơn") || name.Contains("hoa don")) return "💡";
                if (b == "GIAI_TRI" || name.Contains("giải trí") || name.Contains("giai tri")) return "🎬";
                if (b == "NHA_CUA" || name.Contains("nhà cửa") || name.Contains("nha cua")) return "🏠";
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

        public override string ToString()
        {
            return TenHienThi;
        }
    }
}
