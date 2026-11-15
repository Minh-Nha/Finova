using System;

namespace DTO
{
    public class MucTieuDTO
    {
        public int MaMucTieu { get; set; }
        public int MaNguoiDung { get; set; }
        public string TenMucTieu { get; set; } = string.Empty;
        public string? MoTa { get; set; }
        public decimal SoTienMucTieu { get; set; }
        public decimal SoTienHienTai { get; set; }
        public DateTime NgayBatDau { get; set; } = DateTime.Today;
        public DateTime HanHoanThanh { get; set; } = DateTime.Today.AddMonths(6);
        public string TrangThai { get; set; } = "DANG_THUC_HIEN";
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public string MauSac { get; set; } = "#E8472A";
        public string MucDoUuTien { get; set; } = "Trung bình";
        public decimal SoTienMoiThang { get; set; }

        public double PhanTramHoanThanh { get; set; }
        public decimal SoTienConThieu { get; set; }
        public int SoNgayConLai { get; set; }
        public int SoLanNapTien { get; set; }

        // UI Helpers
        public bool IsHoanThanh => TrangThai.Equals("HOAN_THANH", StringComparison.OrdinalIgnoreCase)
            || TrangThai.Equals("DA_HOAN_THANH", StringComparison.OrdinalIgnoreCase);
        public bool IsDangThucHien => TrangThai.Equals("DANG_THUC_HIEN", StringComparison.OrdinalIgnoreCase);
        public bool IsTamDung => TrangThai.Equals("TAM_DUNG", StringComparison.OrdinalIgnoreCase);
        public bool IsDaHuy => TrangThai.Equals("DA_HUY", StringComparison.OrdinalIgnoreCase);
        public bool CanNapTien => IsDangThucHien && !IsHoanThanh && SoTienHienTai < SoTienMucTieu;

        public string PhanTramFormatted => $"{PhanTramHoanThanh:0.#}%";
        public string SoTienHienTaiFormatted => SoTienHienTai.ToString("N0") + " ₫";
        public string SoTienMucTieuFormatted => SoTienMucTieu.ToString("N0") + " ₫";
        public string SoTienConThieuFormatted => SoTienConThieu.ToString("N0") + " ₫";

        public string TienHienTaiShort => FormatShortMoney(SoTienHienTai);
        public string TienMucTieuShort => FormatShortMoney(SoTienMucTieu);
        public string TienConThieuShort => FormatShortMoney(SoTienConThieu);

        public string TrangThaiText => TrangThai switch
        {
            "DANG_THUC_HIEN" => "Đang thực hiện",
            "HOAN_THANH" => "Đã hoàn thành",
            "DA_HOAN_THANH" => "Đã hoàn thành",
            "TAM_DUNG" => "Tạm dừng",
            "DA_HUY" => "Đã hủy",
            _ => TrangThai
        };

        public string TrangThaiBadgeBg => TrangThai switch
        {
            "DANG_THUC_HIEN" => "#FFF0ED",
            "HOAN_THANH" => "#E6FBF2",
            "DA_HOAN_THANH" => "#E6FBF2",
            "TAM_DUNG" => "#FFF8E5",
            "DA_HUY" => "#F4F4F5",
            _ => "#FFF0ED"
        };

        public string TrangThaiBadgeColor => TrangThai switch
        {
            "DANG_THUC_HIEN" => "#E8472A",
            "HOAN_THANH" => "#00C48C",
            "DA_HOAN_THANH" => "#00C48C",
            "TAM_DUNG" => "#F59E0B",
            "DA_HUY" => "#71717A",
            _ => "#E8472A"
        };

        public string MucDoUuTienText => MucDoUuTien switch
        {
            "Cao" => "Cao",
            "Trung bình" => "Trung bình",
            "Thấp" => "Thấp",
            _ => MucDoUuTien
        };

        public string MucDoUuTienColor => MucDoUuTien switch
        {
            "Cao" => "#E8472A",
            "Trung bình" => "#F59E0B",
            "Thấp" => "#3B82F6",
            _ => "#71717A"
        };

        public string BieuTuong => MauSac switch
        {
            "#E8472A" => "🎯",
            "#00C48C" => "💰",
            "#3B82F6" => "💻",
            "#F1C40F" => "🏠",
            "#7C6AF7" => "✈️",
            "#E84393" => "🎁",
            _ => "🎯"
        };

        public string LucideIconKind => MauSac switch
        {
            "#00C48C" => "Coins",
            "#3B82F6" => "Laptop",
            "#F1C40F" => "House",
            "#7C6AF7" => "Plane",
            "#E84393" => "Gift",
            _ => "Target"
        };

        public string PriorityIconKind => MucDoUuTien switch
        {
            "Cao" => "Zap",
            "Thấp" => "Coffee",
            _ => "Pin"
        };

        public string HanHoanThanhText => $"Hạn hoàn thành: {HanHoanThanh:dd/MM/yyyy}";
        public string SoNgayConLaiText => IsHoanThanh
            ? "Đã đạt mục tiêu" 
            : (HanHoanThanh.Date == DateTime.Today ? "Đến hạn hôm nay"
            : (HanHoanThanh.Date > DateTime.Today ? $"Còn {SoNgayConLai} ngày" : "Đã quá hạn"));

        // Tính số tiền cần tích lũy mỗi ngày để về đích đúng hạn
        public decimal SoTienMoiNgay
        {
            get
            {
                if (IsHoanThanh || SoTienConThieu <= 0 || SoNgayConLai <= 0)
                    return 0;
                return Math.Ceiling(SoTienConThieu / SoNgayConLai);
            }
        }

        public string SoTienMoiNgayFormatted => SoTienMoiNgay > 0 ? $"~{SoTienMoiNgay:N0} ₫/ngày" : "0 ₫";

        public string SoTienMoiNgayHighlightText
        {
            get
            {
                if (IsHoanThanh || SoTienConThieu <= 0)
                    return "Đã hoàn thành 100% 🏆";
                if (IsDaHuy)
                    return "Đã hủy mục tiêu";
                if (IsTamDung)
                    return "Đang tạm dừng";
                if (SoNgayConLai > 0)
                    return $"~{SoTienMoiNgay:N0} ₫/ngày ({SoNgayConLai} ngày)";
                return $"Đã đến hạn ({SoTienConThieu:N0} ₫)";
            }
        }

        public static string FormatShortMoney(decimal amount)
        {
            if (amount >= 1_000_000_000M)
                return (amount / 1_000_000_000M).ToString("0.##") + " Tỷ đ";
            if (amount >= 1_000_000M)
                return (amount / 1_000_000M).ToString("0.##") + " Tr đ";
            if (amount >= 1_000M)
                return (amount / 1_000M).ToString("0.#") + " K đ";
            return amount.ToString("N0") + " đ";
        }
    }

    public class MucTieuThongKeDTO
    {
        public int TongMucTieu { get; set; }
        public int DangThucHien { get; set; }
        public int DaHoanThanh { get; set; }
        public int TamDung { get; set; }
        public int DaHuy { get; set; }
        public decimal TongTienDaTichLuy { get; set; }
        public decimal TongTienMucTieu { get; set; }
        public double TienDoTongThe { get; set; }

        public string TongTienDaTichLuyShort => MucTieuDTO.FormatShortMoney(TongTienDaTichLuy);
        public string TongTienMucTieuShort => MucTieuDTO.FormatShortMoney(TongTienMucTieu);
        public string TienDoTongTheFormatted => $"{TienDoTongThe:0.#}%";

        public string TienDoChiTietText => TongTienMucTieu > 0
            ? $"{TongTienDaTichLuyShort} / {TongTienMucTieuShort} — {TienDoTongTheFormatted} các mục tiêu"
            : "Chưa có mục tiêu tài chính nào";
    }

    public class LichSuNapTienMucTieuDTO
    {
        public int MaLichSu { get; set; }
        public int MaMucTieu { get; set; }
        public int MaNguoiDung { get; set; }
        public decimal SoTienNap { get; set; }
        public DateTime NgayNap { get; set; }
        public string? GhiChu { get; set; }

        public string SoTienNapFormatted => $"+{SoTienNap:N0} đ";
        public string NgayNapFormatted => NgayNap.ToString("dd/MM/yyyy HH:mm");
        public string GhiChuDisplay => string.IsNullOrWhiteSpace(GhiChu) ? "Nạp tiền vào mục tiêu" : GhiChu;
    }
}
