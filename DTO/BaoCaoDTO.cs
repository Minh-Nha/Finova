using System;
using System.Collections.Generic;

namespace DTO
{
    /// <summary>
    /// Chứa các chỉ số KPI thống kê tổng quan của kỳ báo cáo
    /// </summary>
    public class BaoCaoTongQuanDTO
    {
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public decimal TongThu { get; set; }
        public decimal TongChi { get; set; }
        public decimal ChenhLech => TongThu - TongChi;

        public int SoGiaoDichThu { get; set; }
        public int SoGiaoDichChi { get; set; }
        public int TongSoGiaoDich => SoGiaoDichThu + SoGiaoDichChi;

        /// <summary>
        /// Tỷ lệ chi tiêu trên thu nhập (%). Nếu thu = 0 thì xử lý an toàn: chi > 0 => 100%, chi = 0 => 0%
        /// </summary>
        public double TyLeChiTieu
        {
            get
            {
                if (TongThu > 0)
                {
                    return (double)Math.Round(TongChi / TongThu * 100m, 1);
                }
                return TongChi > 0 ? 100.0 : 0.0;
            }
        }

        /// <summary>
        /// Tỷ lệ tiết kiệm trên thu nhập (%). Nếu thu = 0 thì 0%
        /// </summary>
        public double TyLeTietKiem
        {
            get
            {
                if (TongThu > 0)
                {
                    decimal tietKiem = TongThu - TongChi;
                    return (double)Math.Round(tietKiem / TongThu * 100m, 1);
                }
                return 0.0;
            }
        }

        public string DanhMucChiNhieuNhat { get; set; } = string.Empty;
        public decimal SoTienChiNhieuNhat { get; set; }

        // Kỳ trước để so sánh xu hướng
        public decimal TongThuKyTruoc { get; set; }
        public decimal TongChiKyTruoc { get; set; }
        public decimal ChenhLechKyTruoc => TongThuKyTruoc - TongChiKyTruoc;

        public double? PhanTramThayDoiThu
        {
            get
            {
                if (TongThuKyTruoc > 0)
                    return (double)Math.Round((TongThu - TongThuKyTruoc) / TongThuKyTruoc * 100m, 1);
                if (TongThu > 0)
                    return 100.0;
                return 0.0;
            }
        }

        public double? PhanTramThayDoiChi
        {
            get
            {
                if (TongChiKyTruoc > 0)
                    return (double)Math.Round((TongChi - TongChiKyTruoc) / TongChiKyTruoc * 100m, 1);
                if (TongChi > 0)
                    return 100.0;
                return 0.0;
            }
        }

        public double? PhanTramThayDoiTietKiem
        {
            get
            {
                if (Math.Abs(ChenhLechKyTruoc) > 0)
                    return (double)Math.Round((ChenhLech - ChenhLechKyTruoc) / Math.Abs(ChenhLechKyTruoc) * 100m, 1);
                if (ChenhLech != 0)
                    return 100.0;
                return 0.0;
            }
        }

        // Định dạng hiển thị
        public string TongThuFormatted => $"{TongThu:N0} đ";
        public string TongChiFormatted => $"{TongChi:N0} đ";
        public string ChenhLechFormatted => $"{ChenhLech:N0} đ";
        public string TyLeChiTieuFormatted => $"{TyLeChiTieu:0.#}%";
        public string TyLeTietKiemFormatted => $"{TyLeTietKiem:0.#}%";

        public string ThayDoiThuText => FormatThayDoi(PhanTramThayDoiThu);
        public string ThayDoiChiText => FormatThayDoi(PhanTramThayDoiChi);
        public string ThayDoiTietKiemText => FormatThayDoi(PhanTramThayDoiTietKiem);

        private static string FormatThayDoi(double? val)
        {
            if (!val.HasValue || Math.Abs(val.Value) < 0.05) return "― 0% so với kỳ trước";
            if (val.Value > 0) return $"▲ +{val.Value:0.#}% so với kỳ trước";
            return $"▼ {val.Value:0.#}% so với kỳ trước";
        }
    }

    /// <summary>
    /// Dữ liệu chi tiêu theo từng danh mục
    /// </summary>
    public class BaoCaoDanhMucDTO
    {
        public int MaDanhMuc { get; set; }
        public string TenDanhMuc { get; set; } = string.Empty;
        public string BieuTuong { get; set; } = "🏷️";
        public string Loai { get; set; } = "CHI";
        public decimal TongChi { get; set; }
        public int SoGiaoDich { get; set; }
        public double PhanTram { get; set; } // % trên tổng chi
        public decimal NganSach { get; set; } // Hạn mức ngân sách nếu có
        public decimal ConLai => Math.Max(0, NganSach - TongChi);
        public string MauSacHex { get; set; } = "#E8472A";
        public string BieuTuongIcon => DanhMucIconHelper.ResolveIcon(BieuTuong, TenDanhMuc, "🏷️");
        public string LucideIconKind => DanhMucIconHelper.ResolveLucideKind(BieuTuong, TenDanhMuc, "Tag");

        public string TongChiFormatted => $"{TongChi:N0} đ";
        public string NganSachFormatted => NganSach > 0 ? $"{NganSach:N0} đ" : "Chưa đặt";
        public string ConLaiFormatted
        {
            get
            {
                if (NganSach <= 0) return "―";
                if (TongChi > NganSach) return $"-{TongChi - NganSach:N0} đ";
                return $"+{ConLai:N0} đ";
            }
        }

        public string ConLaiColor
        {
            get
            {
                if (NganSach <= 0) return "#888888";
                if (TongChi > NganSach) return "#E6513A";
                return "#2ECC71";
            }
        }

        public string PhanTramFormatted => $"{PhanTram:0.#}%";

        public string TrangThaiText
        {
            get
            {
                if (NganSach <= 0) return "Chưa đặt";
                if (TongChi > NganSach) return "Đã vượt";
                if (NganSach > 0 && (TongChi / NganSach) >= 0.8m) return "Sắp vượt";
                return "Bình thường";
            }
        }

        public string TrangThaiBadgeBg
        {
            get
            {
                if (NganSach <= 0) return "#F3F4F6";
                if (TongChi > NganSach) return "#FFEAEA";
                if (NganSach > 0 && (TongChi / NganSach) >= 0.8m) return "#FFF8E1";
                return "#E2F2E9";
            }
        }

        public string TrangThaiBadgeColor
        {
            get
            {
                if (NganSach <= 0) return "#6B7280";
                if (TongChi > NganSach) return "#DC2626";
                if (NganSach > 0 && (TongChi / NganSach) >= 0.8m) return "#F59E0B";
                return "#2ECC71";
            }
        }
    }

    /// <summary>
    /// Điểm dữ liệu theo mốc thời gian (ngày, tháng) cho biểu đồ đường thu & chi
    /// </summary>
    public class BaoCaoMocThoiGianDTO
    {
        public DateTime MocThoiGian { get; set; }
        public string NhanThoiGian { get; set; } = string.Empty; // vd: "01/10" hoặc "T10"
        public decimal TongThu { get; set; }
        public decimal TongChi { get; set; }
        public decimal TietKiem => TongThu - TongChi;
        public string ThuTrongTuan { get; set; } = string.Empty; // vd: "T2", "T3"
    }

    /// <summary>
    /// Dữ liệu chi tiêu theo tuần cho biểu đồ cột
    /// </summary>
    public class BaoCaoTuanDTO
    {
        public int Tuan { get; set; }
        public string NhanTuan { get; set; } = string.Empty; // "Tuần 1", "Tuần 2"...
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public decimal TongChi { get; set; }
        public double PhanTram { get; set; }
        public int SoGiaoDich { get; set; }
        public bool IsHighest { get; set; }
        public string TongChiFormatted => $"{TongChi:N0} đ";
    }

    /// <summary>
    /// Bộ lọc dữ liệu báo cáo
    /// </summary>
    public class BaoCaoFilterDTO
    {
        public int MaNguoiDung { get; set; }
        public string LoaiBoLoc { get; set; } = "THANG_NAY"; // HOM_NAY, TUAN_NAY, THANG_NAY, THANG_TRUOC, QUY_NAY, NAM_NAY, TUY_CHON
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public int? MaTaiKhoan { get; set; }
    }

    /// <summary>
    /// Cấu hình tùy chọn khi xuất file báo cáo
    /// </summary>
    public class BaoCaoExportOptionsDTO
    {
        public string DinhDang { get; set; } = "XLSX"; // XLSX, PDF, CSV
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public int? MaTaiKhoan { get; set; }
        public string TenTaiKhoan { get; set; } = "Tất cả tài khoản";
        public bool BaoGomTongQuan { get; set; } = true;
        public bool BaoGomDanhMuc { get; set; } = true;
        public bool BaoGomGiaoDich { get; set; } = true;
        public bool BaoGomNganSach { get; set; } = true;
        public string FilePath { get; set; } = string.Empty;
    }

    /// <summary>
    /// Gói dữ liệu tổng hợp hoàn chỉnh trả về từ tầng BUS cho GUI
    /// </summary>
    public class BaoCaoDataDTO
    {
        public BaoCaoTongQuanDTO TongQuan { get; set; } = new BaoCaoTongQuanDTO();
        public List<BaoCaoDanhMucDTO> DanhMucList { get; set; } = new List<BaoCaoDanhMucDTO>();
        public List<BaoCaoMocThoiGianDTO> ThuChiTheoThoiGian { get; set; } = new List<BaoCaoMocThoiGianDTO>();
        public List<BaoCaoTuanDTO> ChiTieuTheoTuan { get; set; } = new List<BaoCaoTuanDTO>();
        public List<GiaoDichDTO> GiaoDichChiTiet { get; set; } = new List<GiaoDichDTO>();
    }
}
