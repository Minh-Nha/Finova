using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using BUS;
using DTO;

namespace BUS.Services.AI
{
    /// <summary>
    /// Service cung cấp dữ liệu tài chính có kiểm soát cho AI.
    /// Tái sử dụng trực tiếp các nghiệp vụ đã có trong DashboardBUS, BaoCaoBUS, TaiKhoanBUS, NganSachBUS, MucTieuBUS.
    /// BẢO MẬT: Mọi truy vấn chỉ sử dụng mã người dùng của tài khoản đang đăng nhập (UserSession.CurrentUser.MaNguoiDung).
    /// Tuyệt đối không cho phép AI tự suy đoán hay truy cập dữ liệu của người dùng khác.
    /// </summary>
    public class AIFinancialContextService
    {
        private readonly DashboardBUS _dashboardBUS = new DashboardBUS();
        private readonly BaoCaoBUS _baoCaoBUS = new BaoCaoBUS();
        private readonly TaiKhoanBUS _taiKhoanBUS = new TaiKhoanBUS();
        private readonly NganSachBUS _nganSachBUS = new NganSachBUS();
        private readonly MucTieuBUS _mucTieuBUS = new MucTieuBUS();

        public int CurrentUserId => UserSession.CurrentUser?.MaNguoiDung ?? 0;
        public string CurrentUserName => UserSession.CurrentUser?.HoTen ?? "Người dùng";
        public bool IsUserLoggedIn => UserSession.CurrentUser != null && UserSession.CurrentUser.MaNguoiDung > 0;

        /// <summary>
        /// Lấy thống kê tổng quan tài chính tháng chỉ định (mặc định tháng hiện tại)
        /// </summary>
        public object GetFinancialSummary(int? thang = null, int? nam = null)
        {
            if (!IsUserLoggedIn)
                return new { success = false, message = "Người dùng chưa đăng nhập hệ thống Finova." };

            int targetMonth = thang ?? DateTime.Now.Month;
            int targetYear = nam ?? DateTime.Now.Year;

            var dashboardData = _dashboardBUS.GetDashboardData(CurrentUserId, targetMonth, targetYear, 6);
            var summary = dashboardData.Summary;

            decimal netCashFlow = FinancialCalculator.CalculateNetCashFlow(summary.TongThu, summary.TongChi);
            decimal savingsRate = FinancialCalculator.CalculateSavingsRate(summary.TongThu, summary.TongChi);

            return new
            {
                success = true,
                thang = targetMonth,
                nam = targetYear,
                tongThu = summary.TongThu,
                tongThuKyTruoc = summary.TongThuKyTruoc,
                tongChi = summary.TongChi,
                tongChiKyTruoc = summary.TongChiKyTruoc,
                dongTienRong = netCashFlow,
                tongSoDuHienTai = summary.TongSoDu,
                tongTietKiemThang = summary.TietKiem,
                tiLeTietKiem = savingsRate,
                trangThaiTaiChinh = dashboardData.HealthStatusText
            };
        }

        /// <summary>
        /// Lấy danh sách tài khoản và số dư thực tế
        /// </summary>
        public object GetAccountBalances()
        {
            if (!IsUserLoggedIn)
                return new { success = false, message = "Người dùng chưa đăng nhập hệ thống Finova." };

            var accounts = (_taiKhoanBUS.GetByUser(CurrentUserId) ?? new List<TaiKhoanDTO>())
                .Where(a => a.TrangThai)
                .ToList();
            decimal tongSoDu = accounts.Sum(a => a.SoDu);

            var items = accounts?.Select(a => new
            {
                maTaiKhoan = a.MaTaiKhoan,
                tenTaiKhoan = a.TenTaiKhoan,
                loaiTaiKhoan = a.LoaiTaiKhoan,
                soDu = a.SoDu,
                soTaiKhoan = a.SoTaiKhoan,
                nganHang = a.TenNganHang
            }).ToList();

            return new
            {
                success = true,
                tongSoDu = tongSoDu,
                soLuongTaiKhoan = accounts?.Count ?? 0,
                danhSachTaiKhoan = items
            };
        }

        /// <summary>
        /// Lấy cơ cấu chi tiêu theo danh mục
        /// </summary>
        public object GetCategoryExpenses(int? thang = null, int? nam = null)
        {
            if (!IsUserLoggedIn)
                return new { success = false, message = "Người dùng chưa đăng nhập hệ thống Finova." };

            int targetMonth = thang ?? DateTime.Now.Month;
            int targetYear = nam ?? DateTime.Now.Year;

            var dashboardData = _dashboardBUS.GetDashboardData(CurrentUserId, targetMonth, targetYear, 6);
            var categories = dashboardData.CategoryExpenses ?? new List<DashboardCategoryExpenseDTO>();

            var items = categories.Select(c => new
            {
                tenDanhMuc = c.TenDanhMuc,
                tongChi = c.TongChi,
                phanTram = c.PhanTram
            }).ToList();

            var topCategory = categories.OrderByDescending(c => c.TongChi).FirstOrDefault();

            return new
            {
                success = true,
                thang = targetMonth,
                nam = targetYear,
                tongChi = dashboardData.Summary.TongChi,
                danhMucChiNhieuNhat = topCategory?.TenDanhMuc ?? "Không có",
                soTienChiNhieuNhat = topCategory?.TongChi ?? 0m,
                danhSachDanhMuc = items
            };
        }

        /// <summary>
        /// Kiểm tra tình hình ngân sách và cảnh báo vượt ngân sách
        /// </summary>
        public object GetBudgetStatus(int? thang = null, int? nam = null)
        {
            if (!IsUserLoggedIn)
                return new { success = false, message = "Người dùng chưa đăng nhập hệ thống Finova." };

            int targetMonth = thang ?? DateTime.Now.Month;
            int targetYear = nam ?? DateTime.Now.Year;

            var dashboardData = _dashboardBUS.GetDashboardData(CurrentUserId, targetMonth, targetYear, 6);
            var budgets = dashboardData.Budgets ?? new List<DashboardBudgetDTO>();

            decimal tongNganSach = budgets.Sum(b => b.HanMuc);
            decimal tongDaChi = budgets.Sum(b => b.DaChi);
            decimal tongConLai = tongNganSach - tongDaChi;
            decimal tyLeTong = tongNganSach > 0 ? Math.Round((tongDaChi / tongNganSach) * 100m, 1) : 0m;

            var items = budgets.Select(b => new
            {
                tenDanhMuc = b.TenDanhMuc,
                hanMuc = b.HanMuc,
                daChi = b.DaChi,
                conLai = b.HanMuc - b.DaChi,
                phanTramDaChi = b.PhanTram,
                daVuot = b.DaChi > b.HanMuc
            }).ToList();

            var danhMucVuot = budgets.Where(b => b.DaChi > b.HanMuc).Select(b => b.TenDanhMuc).ToList();

            return new
            {
                success = true,
                thang = targetMonth,
                nam = targetYear,
                tongNganSach = tongNganSach,
                tongDaChi = tongDaChi,
                conLai = tongConLai > 0 ? tongConLai : 0m,
                phanTramDaChi = tyLeTong,
                coVuotNganSach = danhMucVuot.Count > 0,
                danhMucVuot = danhMucVuot,
                chiTietNganSach = items
            };
        }

        /// <summary>
        /// Lấy tiến độ các mục tiêu tài chính
        /// </summary>
        public object GetFinancialGoals()
        {
            if (!IsUserLoggedIn)
                return new { success = false, message = "Người dùng chưa đăng nhập hệ thống Finova." };

            var goals = (_mucTieuBUS.GetByUser(CurrentUserId) ?? new List<MucTieuDTO>())
                .Where(g => !g.IsDaHuy)
                .ToList();
            DateTime now = DateTime.Now.Date;

            var items = goals.Select(g =>
            {
                var (conThieu, months, canMoiThang) = FinancialCalculator.CalculateRequiredMonthlySavings(
                    g.SoTienMucTieu, g.SoTienHienTai, g.HanHoanThanh, now);

                return new
                {
                    maMucTieu = g.MaMucTieu,
                    tenMucTieu = g.TenMucTieu,
                    soTienMucTieu = g.SoTienMucTieu,
                    soTienHienTai = g.SoTienHienTai,
                    soTienConThieu = conThieu,
                    hanHoanThanh = g.HanHoanThanh.ToString("dd/MM/yyyy"),
                    soThangConLai = months,
                    soTienCanMoiThang = canMoiThang,
                    phanTramDatDuoc = g.PhanTramHoanThanh,
                    trangThai = g.TrangThai
                };
            }).ToList();

            return new
            {
                success = true,
                soLuongMucTieu = goals.Count,
                danhSachMucTieu = items
            };
        }

        /// <summary>
        /// Lấy xu hướng thu chi qua các tháng gần nhất
        /// </summary>
        public object GetMonthlyCashflowTrend(int soThang = 6)
        {
            if (!IsUserLoggedIn)
                return new { success = false, message = "Người dùng chưa đăng nhập hệ thống Finova." };

            if (soThang <= 0) soThang = 6;
            if (soThang > 12) soThang = 12;

            var dashboardData = _dashboardBUS.GetDashboardData(CurrentUserId, DateTime.Now.Month, DateTime.Now.Year, soThang);
            var series = dashboardData.MonthlySeries ?? new List<DashboardMonthlySeriesDTO>();

            var items = series.Select(s => new
            {
                thoiGian = s.NhanThang,
                tongThu = s.TongThu,
                tongChi = s.TongChi,
                dongTienRong = s.TongThu - s.TongChi
            }).ToList();

            return new
            {
                success = true,
                soThang = soThang,
                xuHuongTheoThang = items
            };
        }

        /// <summary>
        /// Lấy các giao dịch gần đây nhất của người dùng
        /// </summary>
        public object GetRecentTransactions(int top = 5)
        {
            if (!IsUserLoggedIn)
                return new { success = false, message = "Người dùng chưa đăng nhập hệ thống Finova." };

            if (top <= 0) top = 5;
            if (top > 20) top = 20;

            var txs = _dashboardBUS.GetRecentTransactions(CurrentUserId, top);

            var items = txs.Select(t => new
            {
                noiDung = t.NoiDung,
                tenDanhMuc = t.TenDanhMuc,
                loai = t.LoaiGiaoDich,
                soTien = t.SoTien,
                ngay = t.NgayGiaoDich.ToString("dd/MM/yyyy HH:mm")
            }).ToList();

            return new
            {
                success = true,
                soLuong = items.Count(),
                giaoDich = items
            };
        }

        /// <summary>
        /// Phát hiện các bất thường chi tiêu bằng logic C#
        /// </summary>
        public object DetectAnomalies(int? thang = null, int? nam = null)
        {
            if (!IsUserLoggedIn)
                return new { success = false, message = "Người dùng chưa đăng nhập hệ thống Finova." };

            int targetMonth = thang ?? DateTime.Now.Month;
            int targetYear = nam ?? DateTime.Now.Year;

            var dashboardData = _dashboardBUS.GetDashboardData(CurrentUserId, targetMonth, targetYear, 6);
            var anomalies = FinancialAnomalyDetector.DetectAllAnomalies(
                dashboardData.Summary,
                dashboardData.CategoryExpenses,
                dashboardData.Budgets,
                dashboardData.Goals);

            return new
            {
                success = true,
                thang = targetMonth,
                nam = targetYear,
                soLuongBatThuong = anomalies.Count,
                danhSachBatThuong = anomalies
            };
        }

        /// <summary>
        /// Tra cứu chi phí sinh hoạt chuẩn tại Việt Nam
        /// </summary>
        public object GetVietnamLivingCostBenchmark(string? regionName, string? situationName, decimal? monthlyIncome)
        {
            var region = VietnamLivingCostData.RegionCategory.Vung1_DacBiet;
            if (!string.IsNullOrWhiteSpace(regionName))
            {
                string r = regionName.ToLowerInvariant();
                if (r.Contains("đà nẵng") || r.Contains("hải phòng") || r.Contains("cần thơ") || r.Contains("bình dương") || r.Contains("vùng 2"))
                    region = VietnamLivingCostData.RegionCategory.Vung2_DoThi1;
                else if (r.Contains("tỉnh") || r.Contains("thị xã") || r.Contains("vùng 3"))
                    region = VietnamLivingCostData.RegionCategory.Vung3_DoThi23;
                else if (r.Contains("quê") || r.Contains("nông thôn") || r.Contains("vùng 4"))
                    region = VietnamLivingCostData.RegionCategory.Vung4_NongThon;
            }

            var situation = VietnamLivingCostData.LivingSituation.DocThanThueTro;
            if (!string.IsNullOrWhiteSpace(situationName))
            {
                string s = situationName.ToLowerInvariant();
                if (s.Contains("ở chung") || s.Contains("gia đình") || s.Contains("bố mẹ"))
                    situation = VietnamLivingCostData.LivingSituation.DocThanOChung;
                else if (s.Contains("cặp đôi") || s.Contains("vợ chồng") || s.Contains("hai người"))
                    situation = VietnamLivingCostData.LivingSituation.CapDoiChuaCon;
                else if (s.Contains("con") || s.Contains("con nhỏ"))
                    situation = VietnamLivingCostData.LivingSituation.GiaDinhCoCon;
            }

            decimal income = monthlyIncome ?? 10000000m;
            var evaluation = VietnamLivingCostData.EvaluateLivingWage(income, region, situation);

            return new
            {
                success = true,
                khuVuc = evaluation.RegionName,
                hoanCanh = evaluation.SituationName,
                thuNhapThang = evaluation.ThuNhapThang,
                phanLoaiMucSong = evaluation.TierTitle,
                danhGiaChiTiet = evaluation.DanhGiaChiTiet,
                tietKiemDuKienMoiThang = evaluation.UocTinhTietKiemMoiThang,
                tyLeTietKiemDuKien = evaluation.TyLeTietKiemDuKien,
                chiPhiGoiY = new
                {
                    nhaO = evaluation.ChiPhiGoiY.NhaO,
                    anUong = evaluation.ChiPhiGoiY.AnUong,
                    diLai = evaluation.ChiPhiGoiY.DiLai,
                    yTeCaNhan = evaluation.ChiPhiGoiY.YTeVaCaNhan,
                    phatSinhDuPhong = evaluation.ChiPhiGoiY.PhatSinhVaDuPhong,
                    tongChiPhiThietYeu = evaluation.ChiPhiGoiY.TongChiPhiThietYeu
                },
                loiKhuyen = evaluation.LoiKhuyenTaiChinh,
                nguonThamKhao = VietnamLivingCostData.Sources,
                thoiDiemCapNhat = VietnamLivingCostData.LastUpdated
            };
        }

        /// <summary>
        /// Tạo nhanh văn bản ngữ cảnh tài chính tóm tắt của người dùng để bổ sung vào Prompt
        /// </summary>
        public string BuildFinancialContextSnapshot()
        {
            if (!IsUserLoggedIn)
            {
                return "[DỮ LIỆU TÀI CHÍNH THỰC TẾ]: Chưa có người dùng đăng nhập hệ thống Finova.";
            }

            try
            {
                int curMonth = DateTime.Now.Month;
                int curYear = DateTime.Now.Year;

                var data = _dashboardBUS.GetDashboardData(CurrentUserId, curMonth, curYear, 3);
                var s = data.Summary;
                var sb = new StringBuilder();

                sb.AppendLine($"[DỮ LIỆU TÀI CHÍNH THỰC TẾ CỦA {CurrentUserName.ToUpper()} (Tháng {curMonth}/{curYear})]:");
                sb.AppendLine($"- Tổng số dư tài khoản hiện tại: {s.TongSoDu:N0} đ");
                sb.AppendLine($"- Tổng thu nhập tháng: {s.TongThu:N0} đ (Tháng trước: {s.TongThuKyTruoc:N0} đ)");
                sb.AppendLine($"- Tổng chi tiêu tháng: {s.TongChi:N0} đ (Tháng trước: {s.TongChiKyTruoc:N0} đ)");
                sb.AppendLine($"- Dòng tiền ròng (Net cash flow): {FinancialCalculator.CalculateNetCashFlow(s.TongThu, s.TongChi):N0} đ");
                sb.AppendLine($"- Tỷ lệ tiết kiệm tháng: {FinancialCalculator.CalculateSavingsRate(s.TongThu, s.TongChi):N1}%");

                if (data.CategoryExpenses != null && data.CategoryExpenses.Count > 0)
                {
                    sb.AppendLine("- Các danh mục chi tiêu chính:");
                    foreach (var c in data.CategoryExpenses.Take(5))
                    {
                        sb.AppendLine($"  * {c.TenDanhMuc}: {c.TongChi:N0} đ ({c.PhanTram:N1}%)");
                    }
                }
                else
                {
                    sb.AppendLine("- Danh mục chi tiêu: Chưa ghi nhận giao dịch chi tiêu trong tháng này.");
                }

                if (data.Budgets != null && data.Budgets.Count > 0)
                {
                    decimal tongNganSach = data.Budgets.Sum(b => b.HanMuc);
                    decimal tongDaChi = data.Budgets.Sum(b => b.DaChi);
                    sb.AppendLine($"- Ngân sách tháng: Đã chi {tongDaChi:N0} đ / Tổng ngân sách {tongNganSach:N0} đ");
                    var overBudgets = data.Budgets.Where(b => b.DaChi > b.HanMuc).ToList();
                    if (overBudgets.Count > 0)
                    {
                        sb.AppendLine($"  * CẢNH BÁO: Đã vượt ngân sách ở các danh mục: {string.Join(", ", overBudgets.Select(b => b.TenDanhMuc))}");
                    }
                }

                if (data.Goals != null && data.Goals.Count > 0)
                {
                    sb.AppendLine("- Mục tiêu tài chính đang theo dõi:");
                    foreach (var g in data.Goals.Take(3))
                    {
                        sb.AppendLine($"  * {g.TenMucTieu}: Đã tích lũy {g.SoTienHienTai:N0} đ / {g.SoTienMucTieu:N0} đ ({g.PhanTramHoanThanh:N1}%) - Hạn: {g.HanHoanThanh:dd/MM/yyyy}");
                    }
                }

                return sb.ToString().TrimEnd();
            }
            catch (Exception ex)
            {
                return $"[DỮ LIỆU TÀI CHÍNH THỰC TẾ]: Không thể tải dữ liệu tự động do lỗi: {ex.Message}";
            }
        }

        /// <summary>
        /// Thực thi tool được model gọi thông qua function calling
        /// </summary>
        public string ExecuteTool(string toolName, string argumentsJson)
        {
            try
            {
                using var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(argumentsJson) ? "{}" : argumentsJson);
                var root = doc.RootElement;

                switch (toolName)
                {
                    case "get_financial_summary":
                    {
                        int? thang = root.TryGetProperty("thang", out var pThang) && pThang.ValueKind == JsonValueKind.Number ? pThang.GetInt32() : null;
                        int? nam = root.TryGetProperty("nam", out var pNam) && pNam.ValueKind == JsonValueKind.Number ? pNam.GetInt32() : null;
                        return JsonSerializer.Serialize(GetFinancialSummary(thang, nam));
                    }

                    case "get_account_balances":
                    {
                        return JsonSerializer.Serialize(GetAccountBalances());
                    }

                    case "get_category_expenses":
                    {
                        int? thang = root.TryGetProperty("thang", out var pThang) && pThang.ValueKind == JsonValueKind.Number ? pThang.GetInt32() : null;
                        int? nam = root.TryGetProperty("nam", out var pNam) && pNam.ValueKind == JsonValueKind.Number ? pNam.GetInt32() : null;
                        return JsonSerializer.Serialize(GetCategoryExpenses(thang, nam));
                    }

                    case "get_budget_status":
                    {
                        int? thang = root.TryGetProperty("thang", out var pThang) && pThang.ValueKind == JsonValueKind.Number ? pThang.GetInt32() : null;
                        int? nam = root.TryGetProperty("nam", out var pNam) && pNam.ValueKind == JsonValueKind.Number ? pNam.GetInt32() : null;
                        return JsonSerializer.Serialize(GetBudgetStatus(thang, nam));
                    }

                    case "get_financial_goals":
                    {
                        return JsonSerializer.Serialize(GetFinancialGoals());
                    }

                    case "get_monthly_cashflow_trend":
                    {
                        int soThang = root.TryGetProperty("soThang", out var pSoThang) && pSoThang.ValueKind == JsonValueKind.Number ? pSoThang.GetInt32() : 6;
                        return JsonSerializer.Serialize(GetMonthlyCashflowTrend(soThang));
                    }

                    case "get_recent_transactions":
                    {
                        int top = root.TryGetProperty("top", out var pTop) && pTop.ValueKind == JsonValueKind.Number ? pTop.GetInt32() : 5;
                        return JsonSerializer.Serialize(GetRecentTransactions(top));
                    }

                    case "detect_spending_anomalies":
                    {
                        int? thang = root.TryGetProperty("thang", out var pThang) && pThang.ValueKind == JsonValueKind.Number ? pThang.GetInt32() : null;
                        int? nam = root.TryGetProperty("nam", out var pNam) && pNam.ValueKind == JsonValueKind.Number ? pNam.GetInt32() : null;
                        return JsonSerializer.Serialize(DetectAnomalies(thang, nam));
                    }

                    case "get_vietnam_living_cost":
                    {
                        string? region = root.TryGetProperty("region", out var pRegion) && pRegion.ValueKind == JsonValueKind.String ? pRegion.GetString() : null;
                        string? situation = root.TryGetProperty("situation", out var pSit) && pSit.ValueKind == JsonValueKind.String ? pSit.GetString() : null;
                        decimal? income = root.TryGetProperty("monthlyIncome", out var pInc) && pInc.ValueKind == JsonValueKind.Number ? pInc.GetDecimal() : null;
                        return JsonSerializer.Serialize(GetVietnamLivingCostBenchmark(region, situation, income));
                    }

                    case "simulate_savings_scenario":
                    {
                        decimal thuNhap = root.TryGetProperty("thuNhap", out var pThu) ? pThu.GetDecimal() : 0m;
                        decimal chiTieu = root.TryGetProperty("chiTieu", out var pChi) ? pChi.GetDecimal() : 0m;
                        decimal dieuChinh = root.TryGetProperty("dieuChinhChiTieu", out var pDc) ? pDc.GetDecimal() : 0m;
                        decimal mucTieu = root.TryGetProperty("mucTieuThang", out var pMt) ? pMt.GetDecimal() : 0m;
                        return JsonSerializer.Serialize(FinancialCalculator.SimulateScenario(thuNhap, chiTieu, dieuChinh, mucTieu));
                    }

                    default:
                        return JsonSerializer.Serialize(new { success = false, error = $"Không tìm thấy công cụ '{toolName}'." });
                }
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new { success = false, error = $"Lỗi khi thực thi công cụ '{toolName}': {ex.Message}" });
            }
        }
    }
}
