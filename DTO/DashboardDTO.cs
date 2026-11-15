using System;
using System.Collections.Generic;

namespace DTO
{
    public class DashboardSummaryDTO
    {
        public decimal TongSoDu { get; set; }
        public decimal TongSoDuKyTruoc { get; set; }
        public decimal TongThu { get; set; }
        public decimal TongThuKyTruoc { get; set; }
        public decimal TongChi { get; set; }
        public decimal TongChiKyTruoc { get; set; }
        public decimal TietKiem { get; set; }
        public decimal TietKiemKyTruoc { get; set; }

        public string TongSoDuFormatted => TongSoDu.ToString("N0") + " ₫";
        public string TongThuFormatted => TongThu.ToString("N0") + " ₫";
        public string TongChiFormatted => TongChi.ToString("N0") + " ₫";
        public string TietKiemFormatted => TietKiem.ToString("N0") + " ₫";

        public double? PhanTramThayDoiSoDu { get; set; }
        public double? PhanTramThayDoiThu { get; set; }
        public double? PhanTramThayDoiChi { get; set; }
        public double? PhanTramThayDoiTietKiem { get; set; }

        public string ThayDoiSoDuText { get; set; } = "—";
        public string ThayDoiThuText { get; set; } = "—";
        public string ThayDoiChiText { get; set; } = "—";
        public string ThayDoiTietKiemText { get; set; } = "—";

        public bool SoDuTang => (PhanTramThayDoiSoDu ?? 0) >= 0;
        public bool ThuTang => (PhanTramThayDoiThu ?? 0) >= 0;
        public bool ChiGiam => (PhanTramThayDoiChi ?? 0) <= 0; // Chi tiêu giảm là tốt
        public bool TietKiemTang => (PhanTramThayDoiTietKiem ?? 0) >= 0;
    }

    public class DashboardMonthlySeriesDTO
    {
        public int Nam { get; set; }
        public int Thang { get; set; }
        public string NhanThang { get; set; } = string.Empty;
        public decimal TongThu { get; set; }
        public decimal TongChi { get; set; }

        public string TongThuShort => FormatShortMoney(TongThu);
        public string TongChiShort => FormatShortMoney(TongChi);

        public static string FormatShortMoney(decimal amount)
        {
            if (amount >= 1_000_000_000M)
                return (amount / 1_000_000_000M).ToString("0.#") + "B";
            if (amount >= 1_000_000M)
                return (amount / 1_000_000M).ToString("0.#") + "M";
            if (amount >= 1_000M)
                return (amount / 1_000M).ToString("0.#") + "K";
            return amount.ToString("N0");
        }
    }

    public class DashboardCategoryExpenseDTO
    {
        public string TenDanhMuc { get; set; } = string.Empty;
        public string BieuTuong { get; set; } = "📦";
        public decimal TongChi { get; set; }
        public double PhanTram { get; set; }
        public string MauSacHex { get; set; } = "#E8472A";

        public string TongChiFormatted => TongChi.ToString("N0") + " đ";
        public string TongChiShort => DashboardMonthlySeriesDTO.FormatShortMoney(TongChi);
        public string PhanTramFormatted => PhanTram.ToString("0.#") + "%";
        public string LucideIconKind => DanhMucIconHelper.ResolveLucideKind(BieuTuong, TenDanhMuc, "Tag");
    }

    public class DashboardRecentTransactionDTO
    {
        public long MaGiaoDich { get; set; }
        public DateTime NgayGiaoDich { get; set; }
        public string NoiDung { get; set; } = string.Empty;
        public string TenDanhMuc { get; set; } = string.Empty;
        public string BieuTuong { get; set; } = "💸";
        public string TenTaiKhoan { get; set; } = string.Empty;
        public string LoaiGiaoDich { get; set; } = "CHI";
        public decimal SoTien { get; set; }

        public bool IsThu => LoaiGiaoDich.Equals("THU", StringComparison.OrdinalIgnoreCase);

        public string SoTienFormatted => (IsThu ? "+" : "-") + SoTien.ToString("N0") + " đ";
        public string NgayTaiKhoanText => $"{NgayGiaoDich:dd/MM} · {TenTaiKhoan}";
        public string BackgroundIcon => IsThu ? "#E8F9F3" : "#FFF0ED";
        public string TextColor => IsThu ? "#00C48C" : "#FF4B6E";
        public string LucideIconKind => DanhMucIconHelper.ResolveLucideKind(BieuTuong, TenDanhMuc, IsThu ? "TrendingUp" : "TrendingDown");
    }

    public class DashboardDailyExpenseDTO
    {
        public DateTime Ngay { get; set; }
        public string ThuTrongTuan { get; set; } = string.Empty; // T2, T3, ...
        public decimal TongChi { get; set; }
        public bool IsHighest { get; set; }
        public double BarHeightPercentage { get; set; }
    }

    public class DashboardGoalDTO
    {
        public int MaMucTieu { get; set; }
        public string TenMucTieu { get; set; } = string.Empty;
        public decimal SoTienMucTieu { get; set; }
        public decimal SoTienHienTai { get; set; }
        public DateTime HanHoanThanh { get; set; }
        public string TrangThai { get; set; } = string.Empty;

        public decimal TienConThieu => Math.Max(0, SoTienMucTieu - SoTienHienTai);
        public double PhanTramHoanThanh => SoTienMucTieu > 0 ? Math.Min(100.0, (double)(SoTienHienTai / SoTienMucTieu * 100)) : 0;
        public int SoNgayConLai => Math.Max(0, (HanHoanThanh.Date - DateTime.Today).Days);

        public string TienHienTaiShort => DashboardMonthlySeriesDTO.FormatShortMoney(SoTienHienTai);
        public string TienMucTieuShort => DashboardMonthlySeriesDTO.FormatShortMoney(SoTienMucTieu);
        public string TienConThieuShort => DashboardMonthlySeriesDTO.FormatShortMoney(TienConThieu);
        public string BieuTuong { get; set; } = "🎯";
        public string MauSac { get; set; } = "#E8472A";
        public string LucideIconKind => DanhMucIconHelper.ResolveLucideKind(BieuTuong, TenMucTieu, "Target");
    }

    public class DashboardBudgetDTO
    {
        public int MaChiTiet { get; set; }
        public string TenDanhMuc { get; set; } = string.Empty;
        public string BieuTuong { get; set; } = "🎯";
        public decimal HanMuc { get; set; }
        public decimal DaChi { get; set; }

        public double PhanTram => HanMuc > 0 ? (double)(DaChi / HanMuc * 100) : 0;
        public string PhanTramFormatted => PhanTram.ToString("0.#") + "%";
        public string DaChiShort => DashboardMonthlySeriesDTO.FormatShortMoney(DaChi);
        public string HanMucShort => DashboardMonthlySeriesDTO.FormatShortMoney(HanMuc);
        public string MauSac => PhanTram >= 90 ? "#E8472A" : (PhanTram >= 70 ? "#FFB347" : "#00C48C");
        public string LucideIconKind => DanhMucIconHelper.ResolveLucideKind(BieuTuong, TenDanhMuc, "PiggyBank");
    }

    public class DashboardRecurringBillDTO
    {
        public int MaDinhKy { get; set; }
        public string TenGiaoDich { get; set; } = string.Empty;
        public decimal SoTien { get; set; }
        public DateTime NgayTiepTheo { get; set; }
        public int SoNgayConLai { get; set; }
        public string BieuTuong { get; set; } = "📅";
        public string TenDanhMuc { get; set; } = string.Empty;

        public string SoTienShort => DashboardMonthlySeriesDTO.FormatShortMoney(SoTien) + " đ";
        public string HanFormatted => "Hạn " + NgayTiepTheo.ToString("dd/MM");
        public string DaysBadge => (SoNgayConLai >= 0 ? SoNgayConLai : 0) + "d";
        public string MauSac { get; set; } = "#E8472A";
        public string NenBadge { get; set; } = "#FFEAE4";
        public string LucideIconKind => DanhMucIconHelper.ResolveLucideKind(BieuTuong, TenDanhMuc, "CalendarClock");
    }

    public class DashboardAIInsightDTO
    {
        public string Icon { get; set; } = "💡";
        public string NoiDung { get; set; } = string.Empty;
        public string MauNenHex { get; set; } = "#FFFBEC";
        public string MauChuHex { get; set; } = "#8B7A3A";
        public string LucideIconKind => DanhMucIconHelper.ResolveLucideKind(Icon, NoiDung, "Lightbulb");
    }

    public class DashboardDataDTO
    {
        public DashboardSummaryDTO Summary { get; set; } = new DashboardSummaryDTO();
        public List<DashboardMonthlySeriesDTO> MonthlySeries { get; set; } = new List<DashboardMonthlySeriesDTO>();
        public List<DashboardCategoryExpenseDTO> CategoryExpenses { get; set; } = new List<DashboardCategoryExpenseDTO>();
        public List<DashboardRecentTransactionDTO> RecentTransactions { get; set; } = new List<DashboardRecentTransactionDTO>();
        public List<DashboardDailyExpenseDTO> DailyExpenses { get; set; } = new List<DashboardDailyExpenseDTO>();
        public DashboardGoalDTO? FeaturedGoal { get; set; }
        public List<DashboardGoalDTO> Goals { get; set; } = new List<DashboardGoalDTO>();
        public List<DashboardBudgetDTO> Budgets { get; set; } = new List<DashboardBudgetDTO>();
        public List<DashboardRecurringBillDTO> RecurringBills { get; set; } = new List<DashboardRecurringBillDTO>();
        public List<DashboardAIInsightDTO> AIInsights { get; set; } = new List<DashboardAIInsightDTO>();

        public decimal WeeklyTotalExpense { get; set; }
        public string WeeklyExpenseChangeText { get; set; } = "—";
        public bool WeeklyExpenseDecreased { get; set; } = true;
        public string HighestSpendingDayText { get; set; } = string.Empty;
        public string HealthStatusText { get; set; } = "đang rất Ổn định!";

        public decimal RecentTotalThu { get; set; }
        public decimal RecentTotalChi { get; set; }
    }
}
