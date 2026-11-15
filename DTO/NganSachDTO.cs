using System;

namespace DTO
{
    public class NganSachDTO
    {
        public int MaNganSach { get; set; }
        public int MaChiTiet { get; set; }
        public int MaNguoiDung { get; set; }
        public string TenNganSach { get; set; } = string.Empty;
        public int MaDanhMuc { get; set; }
        public string TenDanhMuc { get; set; } = string.Empty;
        public string BieuTuong { get; set; } = "🎯";
        public string BieuTuongIcon => DanhMucIconHelper.ResolveIcon(BieuTuong, TenDanhMuc, "🎯");
        public string LucideIconKind => DanhMucIconHelper.ResolveLucideKind(BieuTuong, TenDanhMuc, "Wallet");
        public DateTime NgayBatDau { get; set; } = DateTime.Today;
        public DateTime NgayKetThuc { get; set; } = DateTime.Today.AddMonths(1);
        public string ChuKy { get; set; } = "TUY_CHON";
        public decimal TongNganSach { get; set; } = 0; // Hạn mức ngân sách
        public decimal DaChiTieu { get; set; } = 0;    // Chi tiêu thực tế tính từ các giao dịch CHI hợp lệ
        public bool TrangThai { get; set; } = true;
        public DateTime NgayTao { get; set; } = DateTime.Now;

        // Thuộc tính tính toán
        public decimal SoTienConLai => Math.Max(0, TongNganSach - DaChiTieu);
        public decimal SoTienVuot => DaChiTieu > TongNganSach ? (DaChiTieu - TongNganSach) : 0;

        public double TyLeSuDung => TongNganSach > 0 ? (double)(DaChiTieu / TongNganSach * 100) : 0;
        public double TyLeSuDungClamped
        {
            get => Math.Min(100.0, Math.Max(0.0, TyLeSuDung));
            set { }
        }
        public string TyLeSuDungFormatted => $"{TyLeSuDung:0.#}%";

        public int SoNgayConLai => Math.Max(0, (NgayKetThuc.Date - DateTime.Today).Days);
        public bool DaKetThuc => NgayKetThuc.Date < DateTime.Today;
        public bool ChuaBatDau => NgayBatDau.Date > DateTime.Today;

        public string ThoiGianFormatted => $"{NgayBatDau:dd/MM} - {NgayKetThuc:dd/MM/yyyy}";

        public string HanMucFormatted => $"{TongNganSach:N0} đ";
        public string DaChiFormatted => $"{DaChiTieu:N0} đ";
        public string ConLaiFormatted => $"{SoTienConLai:N0} đ";

        // Nhận diện trạng thái ngân sách
        public string TrangThaiText
        {
            get
            {
                if (DaKetThuc) return "Đã kết thúc";
                if (ChuaBatDau) return "Sắp diễn ra";
                if (DaChiTieu > TongNganSach) return "Đã vượt";
                if (TyLeSuDung >= 80) return "Sắp vượt";
                if (DaChiTieu == 0) return "Chưa chi tiêu";
                return "Bình thường";
            }
        }

        public string TrangThaiBadgeBg
        {
            get
            {
                if (DaKetThuc || ChuaBatDau) return "#F3F4F6";
                if (DaChiTieu > TongNganSach) return "#FFEAEA";
                if (TyLeSuDung >= 80) return "#FFF8E1";
                if (DaChiTieu == 0) return "#F3F4F6";
                return "#E2F2E9";
            }
        }

        public string TrangThaiBadgeColor
        {
            get
            {
                if (DaKetThuc || ChuaBatDau) return "#6B7280";
                if (DaChiTieu > TongNganSach) return "#E8472A";
                if (TyLeSuDung >= 80) return "#F59E0B";
                if (DaChiTieu == 0) return "#6B7280";
                return "#10B981";
            }
        }

        public string ProgressBarColor
        {
            get
            {
                if (DaKetThuc || ChuaBatDau) return "#9CA3AF";
                if (DaChiTieu > TongNganSach) return "#E8472A";
                if (TyLeSuDung >= 80) return "#F59E0B";
                return "#10B981";
            }
        }

        public string BorderAccentColor
        {
            get
            {
                if (DaKetThuc || ChuaBatDau) return "#D1D5DB";
                if (DaChiTieu > TongNganSach) return "#E8472A";
                if (TyLeSuDung >= 80) return "#F59E0B";
                return "Transparent";
            }
        }
    }

    public class NganSachThongKeDTO
    {
        public decimal TongNganSach { get; set; } = 0;
        public decimal TongDaChi { get; set; } = 0;
        public decimal TongConLai { get; set; } = 0;
        public int SoNganSachVuot { get; set; } = 0;
        public int SoNganSachSapVuot { get; set; } = 0;
        public int TongSoNganSach { get; set; } = 0;

        public double TyLeSuDungTong => TongNganSach > 0 ? (double)(TongDaChi / TongNganSach * 100) : 0;
        public string TongNganSachFormatted => $"{TongNganSach:N0} đ";
        public string TongDaChiFormatted => $"{TongDaChi:N0} đ";
        public string TongConLaiFormatted => $"{TongConLai:N0} đ";

        public string TongNganSachShort
        {
            get
            {
                if (TongNganSach >= 1_000_000_000) return $"{(TongNganSach / 1_000_000_000m):0.#} Tỷ";
                if (TongNganSach >= 1_000_000) return $"{(TongNganSach / 1_000_000m):0.#} Tr";
                return $"{TongNganSach:N0} đ";
            }
        }

        public string TongDaChiShort
        {
            get
            {
                if (TongDaChi >= 1_000_000_000) return $"{(TongDaChi / 1_000_000_000m):0.#} Tỷ";
                if (TongDaChi >= 1_000_000) return $"{(TongDaChi / 1_000_000m):0.#} Tr";
                return $"{TongDaChi:N0} đ";
            }
        }

        public string TongConLaiShort
        {
            get
            {
                if (TongConLai >= 1_000_000_000) return $"{(TongConLai / 1_000_000_000m):0.#} Tỷ";
                if (TongConLai >= 1_000_000) return $"{(TongConLai / 1_000_000m):0.#} Tr";
                return $"{TongConLai:N0} đ";
            }
        }
    }

    public class NganSachCategoryBreakdownDTO
    {
        public string TenDanhMuc { get; set; } = string.Empty;
        public string BieuTuong { get; set; } = "🎯";
        public string BieuTuongIcon => DanhMucIconHelper.ResolveIcon(BieuTuong, TenDanhMuc, "🎯");
        public string LucideIconKind => DanhMucIconHelper.ResolveLucideKind(BieuTuong, TenDanhMuc, "Wallet");
        public decimal HanMuc { get; set; } = 0;
        public decimal DaChi { get; set; } = 0;
        public double PhanTram { get; set; } = 0;
        public string MauSac { get; set; } = "#E8472A";

        public string PhanTramFormatted => $"{PhanTram:0.#}%";
        public string DaChiFormatted => $"{DaChi:N0} đ";
        public string HanMucFormatted => $"{HanMuc:N0} đ";
    }
}
