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
        public bool TrangThai { get; set; } = true;

        public string SoDuFormatted => SoDu.ToString("N0") + " đ";

        public string SoDuShort
        {
            get
            {
                if (SoDu >= 1_000_000_000)
                    return (SoDu / 1_000_000_000M).ToString("0.##") + "B";
                if (SoDu >= 1_000_000)
                    return (SoDu / 1_000_000M).ToString("0.##") + "M";
                if (SoDu >= 1_000)
                    return (SoDu / 1_000M).ToString("0.##") + "K";
                return SoDu.ToString("N0");
            }
        }

        public string SoTaiKhoanMasked
        {
            get
            {
                if (string.IsNullOrWhiteSpace(SoTaiKhoan))
                    return "";
                if (SoTaiKhoan.Length <= 4)
                    return SoTaiKhoan;
                return "****  ****  ****  " + SoTaiKhoan.Substring(SoTaiKhoan.Length - 4);
            }
        }

        public string IconLoai
        {
            get
            {
                string loai = (LoaiTaiKhoan ?? "").Trim().ToLowerInvariant();
                if (loai.Contains("tien mat") || loai.Contains("tiền mặt"))
                    return "💵";
                if (loai.Contains("vi dien tu") || loai.Contains("ví điện tử") || loai.Contains("momo") || loai.Contains("zalopay"))
                    return "📱";
                return "🏦";
            }
        }

        public string LucideIconKind
        {
            get
            {
                string loai = (LoaiTaiKhoan ?? "").Trim().ToLowerInvariant();
                if (loai.Contains("tien mat") || loai.Contains("tiền mặt"))
                    return "Banknote";
                if (loai.Contains("vi dien tu") || loai.Contains("ví điện tử") || loai.Contains("momo") || loai.Contains("zalopay"))
                    return "Wallet";
                return "Landmark";
            }
        }

        public string LoaiTaiKhoanFormatted
        {
            get
            {
                string loai = (LoaiTaiKhoan ?? "").Trim().ToLowerInvariant();
                if (loai.Contains("tien mat") || loai.Contains("tiền mặt"))
                    return "Tiền mặt";
                if (loai.Contains("vi dien tu") || loai.Contains("ví điện tử"))
                    return "Ví điện tử";
                return "Ngân hàng";
            }
        }

        public string TrangThaiText => TrangThai ? "Hoạt động" : "Khóa";
        public string TrangThaiColor => TrangThai ? "#168B5E" : "#8A827F";
        public string TrangThaiBg => TrangThai ? "#33FFFFFF" : "#20000000";

        public double PhanTram { get; set; }
        public double TangTruong { get; set; }

        public string CardTypeName
        {
            get
            {
                string loai = (LoaiTaiKhoan ?? "").Trim().ToLowerInvariant();
                if (loai.Contains("tien mat") || loai.Contains("tiền mặt"))
                    return "TIỀN MẶT / CASH";
                if (loai.Contains("vi dien tu") || loai.Contains("ví điện tử"))
                    return "VÍ ĐIỆN TỬ / WALLET";
                if (loai.Contains("tiet kiem") || loai.Contains("tiết kiệm"))
                    return "TIẾT KIỆM / SAVINGS";
                return "DEBIT CARD";
            }
        }

        public string CardNumberDisplay
        {
            get
            {
                string loai = (LoaiTaiKhoan ?? "").Trim().ToLowerInvariant();
                if (loai.Contains("tien mat") || loai.Contains("tiền mặt"))
                    return "TIỀN MẶT TẠI QUỸ";

                if (string.IsNullOrWhiteSpace(SoTaiKhoan))
                    return "••••  ••••  ••••  ••••";

                string raw = SoTaiKhoan.Trim();
                if (raw.Length <= 4)
                    return "••••  ••••  ••••  " + raw;

                return "••••  ••••  ••••  " + raw.Substring(raw.Length - 4);
            }
        }

        public string CardBrandDisplay
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(TenNganHang))
                    return TenNganHang.ToUpperInvariant();
                return TenTaiKhoan.ToUpperInvariant();
            }
        }

        public string CardGradStart
        {
            get
            {
                string loai = (LoaiTaiKhoan ?? "").Trim().ToLowerInvariant();
                if (loai.Contains("tien mat") || loai.Contains("tiền mặt"))
                    return "#064E3B";
                if (loai.Contains("vi dien tu") || loai.Contains("ví điện tử"))
                    return "#2E1065";
                if (loai.Contains("tiet kiem") || loai.Contains("tiết kiệm"))
                    return "#451A03";
                return "#0F172A";
            }
        }

        public string CardGradEnd
        {
            get
            {
                string loai = (LoaiTaiKhoan ?? "").Trim().ToLowerInvariant();
                if (loai.Contains("tien mat") || loai.Contains("tiền mặt"))
                    return "#022C22";
                if (loai.Contains("vi dien tu") || loai.Contains("ví điện tử"))
                    return "#4338CA";
                if (loai.Contains("tiet kiem") || loai.Contains("tiết kiệm"))
                    return "#78350F";
                return "#1E3A8A";
            }
        }

        public string CardAccentColor
        {
            get
            {
                string loai = (LoaiTaiKhoan ?? "").Trim().ToLowerInvariant();
                if (loai.Contains("tien mat") || loai.Contains("tiền mặt"))
                    return "#34D399";
                if (loai.Contains("vi dien tu") || loai.Contains("ví điện tử"))
                    return "#C084FC";
                if (loai.Contains("tiet kiem") || loai.Contains("tiết kiệm"))
                    return "#FBBF24";
                return "#38BDF8";
            }
        }

        public string CardShadowColor
        {
            get
            {
                string loai = (LoaiTaiKhoan ?? "").Trim().ToLowerInvariant();
                if (loai.Contains("tien mat") || loai.Contains("tiền mặt"))
                    return "#064E3B";
                if (loai.Contains("vi dien tu") || loai.Contains("ví điện tử"))
                    return "#4338CA";
                if (loai.Contains("tiet kiem") || loai.Contains("tiết kiệm"))
                    return "#78350F";
                return "#1E3A8A";
            }
        }

        public bool IsCash
        {
            get
            {
                string loai = (LoaiTaiKhoan ?? "").Trim().ToLowerInvariant();
                return loai.Contains("tien mat") || loai.Contains("tiền mặt");
            }
        }

        public override string ToString()
        {
            return TenTaiKhoan;
        }
    }

    public class TaiKhoanOverviewDTO
    {
        public decimal TongSoDu { get; set; }
        public int SoTaiKhoan { get; set; }
        public decimal SoDuTienMat { get; set; }
        public decimal SoDuNganHang { get; set; }
        public decimal SoDuViDienTu { get; set; }

        public string TongSoDuFormatted => TongSoDu.ToString("N0") + " đ";
        public string TongSoDuShort
        {
            get
            {
                if (TongSoDu >= 1_000_000_000)
                    return (TongSoDu / 1_000_000_000M).ToString("0.##") + "B";
                if (TongSoDu >= 1_000_000)
                    return (TongSoDu / 1_000_000M).ToString("0.##") + "M";
                if (TongSoDu >= 1_000)
                    return (TongSoDu / 1_000M).ToString("0.##") + "K";
                return TongSoDu.ToString("N0");
            }
        }

        public string TienMatFormatted => FormatShort(SoDuTienMat);
        public string NganHangFormatted => FormatShort(SoDuNganHang);
        public string ViDienTuFormatted => FormatShort(SoDuViDienTu);

        public double PhanTramTienMat => TongSoDu > 0 ? (double)Math.Round(SoDuTienMat / TongSoDu * 100M, 1) : 0;
        public double PhanTramNganHang => TongSoDu > 0 ? (double)Math.Round(SoDuNganHang / TongSoDu * 100M, 1) : 0;
        public double PhanTramViDienTu => TongSoDu > 0 ? (double)Math.Round(SoDuViDienTu / TongSoDu * 100M, 1) : 0;

        private static string FormatShort(decimal val)
        {
            if (val >= 1_000_000_000)
                return (val / 1_000_000_000M).ToString("0.##") + "B";
            if (val >= 1_000_000)
                return (val / 1_000_000M).ToString("0.##") + "M";
            if (val >= 1_000)
                return (val / 1_000M).ToString("0.##") + "K";
            return val.ToString("N0");
        }
    }
}
