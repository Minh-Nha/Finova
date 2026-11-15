using System;

namespace DTO
{
    public class DinhKyDTO
    {
        public int MaDinhKy { get; set; }
        public int MaNguoiDung { get; set; }

        // Tài khoản nguồn
        public int TaiKhoanNguon { get; set; }
        public string TenTaiKhoanNguon { get; set; } = string.Empty;
        public string LoaiTaiKhoanNguon { get; set; } = string.Empty;
        public decimal SoDuNguon { get; set; }

        // Tài khoản đích (áp dụng khi chuyển tiền)
        public int? TaiKhoanDich { get; set; }
        public string TenTaiKhoanDich { get; set; } = string.Empty;
        public string LoaiTaiKhoanDich { get; set; } = string.Empty;

        // Danh mục (áp dụng khi thu/chi)
        public int? MaDanhMuc { get; set; }
        public string TenDanhMuc { get; set; } = string.Empty;
        public string BieuTuongDanhMuc { get; set; } = "📅";
        public string LucideIconKind => Loai == "CHUYEN_TIEN"
            ? "ArrowLeftRight"
            : DanhMucIconHelper.ResolveLucideKind(BieuTuongDanhMuc, TenDanhMuc, Loai == "THU" ? "TrendingUp" : "CalendarSync");

        // Cấu hình giao dịch
        public string TenGiaoDich { get; set; } = string.Empty;
        public decimal SoTien { get; set; }
        public string Loai { get; set; } = "CHI"; // 'THU', 'CHI', 'CHUYEN_TIEN'
        public string TanSuat { get; set; } = "HANG_THANG"; // 'HANG_NGAY', 'HANG_TUAN', 'HANG_THANG', 'HANG_NAM'

        // Chu kỳ & thời gian
        public DateTime NgayBatDau { get; set; } = DateTime.Today;
        public DateTime NgayTiepTheo { get; set; } = DateTime.Today;
        public DateTime? NgayKetThuc { get; set; }
        public int SoLanDaThucHien { get; set; } = 0;
        public int? TongSoLanLap { get; set; }

        public string GhiChu { get; set; } = string.Empty;
        public string TrangThaiText { get; set; } = "HOAT_DONG"; // 'HOAT_DONG', 'TAM_DUNG', 'DA_KET_THUC'
        public bool TrangThai { get; set; } = true;

        public int SoNgayConLai { get; set; }
        public int SoLanThatBai { get; set; }

        // =========================================================================
        // UI Presentation Properties
        // =========================================================================
        public string SoTienFormatted
        {
            get
            {
                if (Loai == "THU") return $"+ {SoTien:N0} đ";
                if (Loai == "CHI") return $"- {SoTien:N0} đ";
                return $"{SoTien:N0} đ";
            }
        }

        public string SoTienColor
        {
            get
            {
                if (Loai == "THU") return "#16A34A";       // Green
                if (Loai == "CHUYEN_TIEN") return "#2563EB"; // Blue
                return "#E8472A";                            // Red/Orange for CHI
            }
        }

        public string LoaiText
        {
            get
            {
                return Loai switch
                {
                    "THU" => "Thu nhập",
                    "CHI" => "Chi tiêu",
                    "CHUYEN_TIEN" => "Chuyển tiền",
                    _ => Loai
                };
            }
        }

        public string TanSuatText
        {
            get
            {
                return TanSuat switch
                {
                    "HANG_NGAY" => "Hàng ngày",
                    "HANG_TUAN" => "Hàng tuần",
                    "HANG_THANG" => "Hàng tháng",
                    "HANG_NAM" => "Hàng năm",
                    _ => TanSuat
                };
            }
        }

        public string TrangThaiDisplay
        {
            get
            {
                return TrangThaiText switch
                {
                    "HOAT_DONG" => "Đang hoạt động",
                    "TAM_DUNG" => "Tạm dừng",
                    "DA_KET_THUC" => "Đã kết thúc",
                    _ => TrangThaiText
                };
            }
        }

        public string TrangThaiColor
        {
            get
            {
                return TrangThaiText switch
                {
                    "HOAT_DONG" => "#10B981", // Green
                    "TAM_DUNG" => "#F59E0B",  // Orange
                    _ => "#9CA3AF"           // Gray
                };
            }
        }

        public string TrangThaiBg
        {
            get
            {
                return TrangThaiText switch
                {
                    "HOAT_DONG" => "#E6F7ED",
                    "TAM_DUNG" => "#FEF3C7",
                    _ => "#F3F4F6"
                };
            }
        }

        public string RouteDisplay
        {
            get
            {
                if (Loai == "CHUYEN_TIEN")
                {
                    return $"{TenTaiKhoanNguon} ➔ {TenTaiKhoanDich}";
                }
                return string.IsNullOrWhiteSpace(TenDanhMuc)
                    ? TenTaiKhoanNguon
                    : $"{TenTaiKhoanNguon} · {TenDanhMuc}";
            }
        }

        public string NgayTiepTheoFormatted => NgayTiepTheo.ToString("dd/MM/yyyy");
        public string NgayBatDauFormatted => NgayBatDau.ToString("dd/MM/yyyy");
        public string NgayKetThucFormatted => NgayKetThuc.HasValue ? NgayKetThuc.Value.ToString("dd/MM/yyyy") : "Không giới hạn";

        public string DueBadgeText
        {
            get
            {
                if (TrangThaiText != "HOAT_DONG")
                    return TrangThaiDisplay;

                if (SoNgayConLai < 0) return $"Quá hạn {Math.Abs(SoNgayConLai)} ngày";
                if (SoNgayConLai == 0) return "Đến hạn hôm nay";
                if (SoNgayConLai == 1) return "Ngày mai";
                return $"Còn {SoNgayConLai} ngày";
            }
        }

        public string DueBadgeColor
        {
            get
            {
                if (TrangThaiText != "HOAT_DONG") return "#6B7280";
                if (SoNgayConLai <= 0) return "#DC2626"; // Đỏ đậm nếu đến hạn hoặc quá hạn
                if (SoNgayConLai <= 3) return "#EA580C"; // Cam
                return "#2563EB";                        // Xanh
            }
        }

        public string DueBadgeBg
        {
            get
            {
                if (TrangThaiText != "HOAT_DONG") return "#F3F4F6";
                if (SoNgayConLai <= 0) return "#FEE2E2";
                if (SoNgayConLai <= 3) return "#FFEDD5";
                return "#EFF6FF";
            }
        }

        public bool IsActive => TrangThaiText == "HOAT_DONG";
        public bool IsPaused => TrangThaiText == "TAM_DUNG";
        public bool IsFinished => TrangThaiText == "DA_KET_THUC";
        public bool CanExecuteNow => IsActive && NgayTiepTheo.Date <= DateTime.Today;

        public string TienDoLapText
        {
            get
            {
                if (TongSoLanLap.HasValue && TongSoLanLap.Value > 0)
                {
                    return $"{SoLanDaThucHien}/{TongSoLanLap.Value} lần";
                }
                return $"{SoLanDaThucHien} lần";
            }
        }
    }

    public class DinhKyThongKeDTO
    {
        public decimal TongChiThang { get; set; }
        public decimal TongThuThang { get; set; }
        public int SoLichHoatDong { get; set; }
        public int SoLichSapDenHan { get; set; }
        public int SoLichTamDung { get; set; }
        public int SoLichDaKetThuc { get; set; }

        public string TongChiThangFormatted => $"{TongChiThang:N0} đ";
        public string TongThuThangFormatted => $"{TongThuThang:N0} đ";
    }

    public class LichSuThucHienDinhKyDTO
    {
        public long MaLichSu { get; set; }
        public int MaDinhKy { get; set; }
        public long? MaGiaoDich { get; set; }
        public long? MaChuyenTien { get; set; }
        public DateTime NgayThucHien { get; set; }
        public DateTime KyThucHien { get; set; }
        public decimal SoTien { get; set; }
        public string TrangThai { get; set; } = "THANH_CONG"; // 'THANH_CONG', 'THAT_BAI'
        public string? GhiChuLoi { get; set; }

        public string NgayThucHienFormatted => NgayThucHien.ToString("dd/MM/yyyy HH:mm");
        public string KyThucHienFormatted => KyThucHien.ToString("dd/MM/yyyy");
        public string SoTienFormatted => $"{SoTien:N0} đ";

        public string TrangThaiText => TrangThai == "THANH_CONG" ? "Thành công" : "Thất bại";
        public string TrangThaiColor => TrangThai == "THANH_CONG" ? "#10B981" : "#EF4444";
        public string TrangThaiBg => TrangThai == "THANH_CONG" ? "#ECFDF5" : "#FEF2F2";
    }

    public class DinhKyFilterDTO
    {
        public string? Keyword { get; set; }
        public string? Loai { get; set; }            // "ALL", "THU", "CHI", "CHUYEN_TIEN"
        public string? TrangThaiText { get; set; }    // "ALL", "HOAT_DONG", "TAM_DUNG", "DA_KET_THUC"
        public string? TanSuat { get; set; }          // "ALL", "HANG_NGAY", "HANG_TUAN", "HANG_THANG", "HANG_NAM"
    }

    public class ThucThiDinhKyResultDTO
    {
        public int MaDinhKy { get; set; }
        public string TenGiaoDich { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty; // "THANH_CONG", "THAT_BAI", "DA_THUC_HIEN"
        public string ThongBao { get; set; } = string.Empty;
        public long MaLichSu { get; set; }
        public bool IsSuccess => TrangThai == "THANH_CONG" || TrangThai == "DA_THUC_HIEN";
    }
}
