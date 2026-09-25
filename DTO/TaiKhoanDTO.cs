using System;

namespace DTO
{
    public class TaiKhoanDTO
    {
        public int MaTaiKhoan { get; set; }
        public int MaNguoiDung { get; set; }
        public string TenTaiKhoan { get; set; } = string.Empty;
        public string LoaiTaiKhoan { get; set; } = string.Empty;
        public string? TenNganHang { get; set; }
        public string? SoTaiKhoan { get; set; }
        public decimal SoDu { get; set; }
        public string LoaiTien { get; set; } = "VND";
        public DateTime NgayTao { get; set; }
        public bool TrangThai { get; set; }

        public string SoDuFormatted => SoDu.ToString("N0") + " đ";

        public string SoDuShort
        {
            get
            {
                if (SoDu >= 1_000_000)
                    return (SoDu / 1_000_000M).ToString("0.##") + "MM";
                if (SoDu >= 1_000)
                    return (SoDu / 1_000M).ToString("0.##") + "K";
                return SoDu.ToString("N0");
            }
        }

        public string SoTaiKhoanMasked
        {
            get
            {
                if (string.IsNullOrWhiteSpace(SoTaiKhoan) || SoTaiKhoan.Length < 4)
                    return SoTaiKhoan ?? "";
                return "****" + SoTaiKhoan.Substring(SoTaiKhoan.Length - 4);
            }
        }

        public string IconLoai
        {
            get
            {
                return LoaiTaiKhoan switch
                {
                    "Tien mat" => "💵",
                    "Ngan hang" => "🏦",
                    "Vi dien tu" => "💳",
                    _ => "💰"
                };
            }
        }

        public double PhanTram { get; set; }
        public double TangTruong { get; set; }
    }
}
