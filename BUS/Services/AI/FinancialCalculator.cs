using System;
using System.Collections.Generic;

namespace BUS.Services.AI
{
    /// <summary>
    /// Động cơ tính toán tài chính chính xác sử dụng kiểu dữ liệu decimal (tránh sai số dấu phẩy động).
    /// Chịu trách nhiệm thực hiện toàn bộ các phép tính tài chính quan trọng thay vì để AI ước lượng ngôn ngữ.
    /// </summary>
    public static class FinancialCalculator
    {
        /// <summary>
        /// Tính dòng tiền ròng = Tổng thu - Tổng chi
        /// </summary>
        public static decimal CalculateNetCashFlow(decimal tongThu, decimal tongChi)
        {
            return tongThu - tongChi;
        }

        /// <summary>
        /// Tính tỷ lệ tiết kiệm = (Tổng thu - Tổng chi) / Tổng thu * 100%
        /// Trả về 0% nếu tổng thu <= 0.
        /// </summary>
        public static decimal CalculateSavingsRate(decimal tongThu, decimal tongChi)
        {
            if (tongThu <= 0)
                return 0m;

            decimal savings = tongThu - tongChi;
            if (savings <= 0)
                return 0m;

            return Math.Round((savings / tongThu) * 100m, 2);
        }

        /// <summary>
        /// Tính tỷ trọng một danh mục chi tiêu = (Chi danh mục / Tổng chi) * 100%
        /// </summary>
        public static decimal CalculateCategoryProportion(decimal categoryExpense, decimal totalExpense)
        {
            if (totalExpense <= 0)
                return 0m;

            return Math.Round((categoryExpense / totalExpense) * 100m, 2);
        }

        /// <summary>
        /// Đánh giá tình hình sử dụng ngân sách
        /// </summary>
        public static (decimal TyLeSuDung, decimal SoTienConLai, decimal SoTienVuot, bool DaVuotNganSach, bool NguyCoVuot)
            CalculateBudgetUsage(decimal daChi, decimal tongNganSach, int ngayHienTaiTrongThang = 0, int tongSoNgayTrongThang = 0)
        {
            if (tongNganSach <= 0)
            {
                return (daChi > 0 ? 100m : 0m, 0m, daChi, daChi > 0, daChi > 0);
            }

            decimal tyLe = Math.Round((daChi / tongNganSach) * 100m, 2);
            decimal conLai = tongNganSach - daChi;
            decimal vuot = daChi > tongNganSach ? (daChi - tongNganSach) : 0m;
            bool daVuot = daChi > tongNganSach;

            // Nguy cơ vượt: nếu chi >= 80% ngân sách khi chưa hết tháng,
            // hoặc tốc độ chi bình quân mỗi ngày vượt mức ngân sách cho phép mỗi ngày.
            bool nguyCoVuot = false;
            if (daVuot)
            {
                nguyCoVuot = true;
            }
            else if (tyLe >= 80m)
            {
                nguyCoVuot = true;
            }
            else if (ngayHienTaiTrongThang > 0 && tongSoNgayTrongThang > 0 && ngayHienTaiTrongThang < tongSoNgayTrongThang)
            {
                decimal chiBinhQuanMoiNgay = daChi / ngayHienTaiTrongThang;
                decimal duKienCaThang = chiBinhQuanMoiNgay * tongSoNgayTrongThang;
                if (duKienCaThang > tongNganSach)
                {
                    nguyCoVuot = true;
                }
            }

            return (tyLe, conLai > 0 ? conLai : 0m, vuot, daVuot, nguyCoVuot);
        }

        /// <summary>
        /// Tính số tiền cần tích lũy mỗi tháng để hoàn thành mục tiêu đúng hạn chót
        /// </summary>
        public static (decimal SoTienConThieu, int SoThangConLai, decimal SoTienCanTietKiemMoiThang)
            CalculateRequiredMonthlySavings(decimal soTienMucTieu, decimal soTienHienTai, DateTime hanChot, DateTime? tuNgay = null)
        {
            DateTime start = (tuNgay ?? DateTime.Now).Date;
            DateTime end = hanChot.Date;

            decimal conThieu = soTienMucTieu - soTienHienTai;
            if (conThieu <= 0)
                return (0m, 0, 0m);

            if (end <= start)
            {
                // Đã hết hạn hoặc hạn chót là hôm nay -> Cần gom đủ toàn bộ ngay
                return (conThieu, 0, conThieu);
            }

            int months = ((end.Year - start.Year) * 12) + end.Month - start.Month;
            if (end.Day > start.Day)
                months++;

            if (months <= 0)
                months = 1;

            decimal canMoiThang = Math.Round(conThieu / months, 0);
            return (conThieu, months, canMoiThang);
        }

        /// <summary>
        /// Tính thời gian dự kiến (tháng) để đạt mục tiêu dựa trên mức tiết kiệm mỗi tháng
        /// </summary>
        public static (int SoThangDuKien, decimal SoTienConThieu)
            CalculateEstimatedMonthsToGoal(decimal soTienMucTieu, decimal soTienHienTai, decimal mucTietKiemMoiThang)
        {
            decimal conThieu = soTienMucTieu - soTienHienTai;
            if (conThieu <= 0)
                return (0, 0m);

            if (mucTietKiemMoiThang <= 0)
                return (-1, conThieu); // Không thể đạt nếu không tiết kiệm hoặc tiết kiệm <= 0

            int months = (int)Math.Ceiling(conThieu / mucTietKiemMoiThang);
            return (months, conThieu);
        }

        /// <summary>
        /// Tính số tiền còn lại sau chi phí thiết yếu = Thu nhập - Chi phí thiết yếu
        /// </summary>
        public static (decimal KhoanDuThietYeu, decimal TyLeThietYeu)
            CalculateRemainingAfterEssentials(decimal tongThu, decimal chiPhiThietYeu)
        {
            decimal du = tongThu - chiPhiThietYeu;
            decimal tyLe = (tongThu > 0) ? Math.Round((chiPhiThietYeu / tongThu) * 100m, 2) : 0m;
            return (du, tyLe);
        }

        /// <summary>
        /// Mô phỏng kịch bản tài chính khi điều chỉnh chi tiêu (vd: cắt giảm ăn ngoài 500.000đ)
        /// </summary>
        public static ScenarioSimulationResult SimulateScenario(
            decimal thuNhapHienTai,
            decimal chiTieuHienTai,
            decimal dieuChinhChiTieu, // số dương = giảm chi; số âm = tăng chi
            decimal mucTieuTietKiemMoiThang = 0m)
        {
            decimal chiTieuMoi = chiTieuHienTai - dieuChinhChiTieu;
            if (chiTieuMoi < 0) chiTieuMoi = 0;

            decimal tietKiemHienTai = thuNhapHienTai - chiTieuHienTai;
            decimal tietKiemMoi = thuNhapHienTai - chiTieuMoi;

            decimal tyLeTietKiemCu = CalculateSavingsRate(thuNhapHienTai, chiTieuHienTai);
            decimal tyLeTietKiemMoi = CalculateSavingsRate(thuNhapHienTai, chiTieuMoi);

            decimal chenhLechTietKiem = tietKiemMoi - tietKiemHienTai;
            bool datMucTieu = mucTieuTietKiemMoiThang > 0 && tietKiemMoi >= mucTieuTietKiemMoiThang;

            return new ScenarioSimulationResult
            {
                ThuNhap = thuNhapHienTai,
                ChiTieuCu = chiTieuHienTai,
                ChiTieuMoi = chiTieuMoi,
                TietKiemCu = tietKiemHienTai,
                TietKiemMoi = tietKiemMoi,
                ChenhLechTietKiem = chenhLechTietKiem,
                TyLeTietKiemCu = tyLeTietKiemCu,
                TyLeTietKiemMoi = tyLeTietKiemMoi,
                MucTieuThang = mucTieuTietKiemMoiThang,
                DatMucTieu = datMucTieu
            };
        }
    }

    public class ScenarioSimulationResult
    {
        public decimal ThuNhap { get; set; }
        public decimal ChiTieuCu { get; set; }
        public decimal ChiTieuMoi { get; set; }
        public decimal TietKiemCu { get; set; }
        public decimal TietKiemMoi { get; set; }
        public decimal ChenhLechTietKiem { get; set; }
        public decimal TyLeTietKiemCu { get; set; }
        public decimal TyLeTietKiemMoi { get; set; }
        public decimal MucTieuThang { get; set; }
        public bool DatMucTieu { get; set; }
    }
}
