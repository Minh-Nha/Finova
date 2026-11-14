using System;
using System.Collections.Generic;
using System.Data;
using DAL;
using DTO;

namespace BUS
{
    public class DashboardBUS
    {
        private readonly DashboardDAL _dashboardDAL = new DashboardDAL();

        private static readonly string[] CategoryColors = new[]
        {
            "#E8472A", // Primary Red/Orange
            "#FF9ABF", // Pink
            "#FFB347", // Orange
            "#7C6AF7", // Purple
            "#00C48C", // Green
            "#4BAEE8", // Cyan
            "#FF7A4D", // Coral
            "#A06AF7"  // Violet
        };

        public DashboardDataDTO GetDashboardData(int maNguoiDung, int? thang = null, int? nam = null, int soThangChart = 6)
        {
            var data = new DashboardDataDTO();

            if (maNguoiDung <= 0)
            {
                return data;
            }

            int currentMonth = thang ?? DateTime.Now.Month;
            int currentYear = nam ?? DateTime.Now.Year;

            // 1. Thống kê tổng quan (4 stat cards)
            LoadSummary(maNguoiDung, currentMonth, currentYear, data);

            // 2. Thu chi theo tháng (Chart 3T/6T/1N)
            LoadMonthlySeries(maNguoiDung, soThangChart, data);

            // 3. Chi tiêu theo danh mục (Donut chart & Legend)
            LoadCategoryExpenses(maNguoiDung, currentMonth, currentYear, data);

            // 4. Giao dịch gần đây (Top 5)
            LoadRecentTransactions(maNguoiDung, data);

            // 5. Chi tiêu tuần này (Bar chart T2 -> CN)
            LoadWeeklyExpenses(maNguoiDung, data);

            // 6. Mục tiêu tiêu biểu (Banner) & Danh sách mục tiêu
            LoadGoals(maNguoiDung, data);

            // 7. Ngân sách tháng này
            LoadBudgets(maNguoiDung, currentMonth, currentYear, data);

            // 8. Hóa đơn sắp đến hạn
            LoadRecurringBills(maNguoiDung, data);

            // 9. AI Advisor insights
            GenerateAIInsights(data);

            // 10. Health Status Text
            if (data.Summary.TongSoDu > 0 && data.Summary.TongThu >= data.Summary.TongChi)
            {
                data.HealthStatusText = "đang rất Ổn định!";
            }
            else if (data.Summary.TongChi > data.Summary.TongThu && data.Summary.TongChi > 0)
            {
                data.HealthStatusText = "cần chú ý chi tiêu!";
            }
            else if (data.Summary.TongSoDu == 0 && data.Summary.TongThu == 0 && data.Summary.TongChi == 0)
            {
                data.HealthStatusText = "chưa có phát sinh!";
            }
            else
            {
                data.HealthStatusText = "đang ở mức Cân bằng.";
            }

            return data;
        }

        private void LoadSummary(int maNguoiDung, int thang, int nam, DashboardDataDTO data)
        {
            try
            {
                DataTable dt = _dashboardDAL.GetThongKeTongQuan(maNguoiDung, thang, nam);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    var s = data.Summary;

                    s.TongSoDu = row["TongSoDu"] != DBNull.Value ? Convert.ToDecimal(row["TongSoDu"]) : 0;
                    s.TongSoDuKyTruoc = row["TongSoDuKyTruoc"] != DBNull.Value ? Convert.ToDecimal(row["TongSoDuKyTruoc"]) : 0;
                    s.TongThu = row["TongThu"] != DBNull.Value ? Convert.ToDecimal(row["TongThu"]) : 0;
                    s.TongThuKyTruoc = row["TongThuKyTruoc"] != DBNull.Value ? Convert.ToDecimal(row["TongThuKyTruoc"]) : 0;
                    s.TongChi = row["TongChi"] != DBNull.Value ? Convert.ToDecimal(row["TongChi"]) : 0;
                    s.TongChiKyTruoc = row["TongChiKyTruoc"] != DBNull.Value ? Convert.ToDecimal(row["TongChiKyTruoc"]) : 0;
                    s.TietKiem = row["TietKiem"] != DBNull.Value ? Convert.ToDecimal(row["TietKiem"]) : 0;
                    s.TietKiemKyTruoc = row["TietKiemKyTruoc"] != DBNull.Value ? Convert.ToDecimal(row["TietKiemKyTruoc"]) : 0;

                    // Tính % thay đổi an toàn
                    var (pSoDu, txtSoDu) = CalculateChangePercent(s.TongSoDu, s.TongSoDuKyTruoc);
                    s.PhanTramThayDoiSoDu = pSoDu;
                    s.ThayDoiSoDuText = txtSoDu;

                    var (pThu, txtThu) = CalculateChangePercent(s.TongThu, s.TongThuKyTruoc);
                    s.PhanTramThayDoiThu = pThu;
                    s.ThayDoiThuText = txtThu;

                    var (pChi, txtChi) = CalculateChangePercent(s.TongChi, s.TongChiKyTruoc);
                    s.PhanTramThayDoiChi = pChi;
                    s.ThayDoiChiText = txtChi;

                    var (pTietKiem, txtTietKiem) = CalculateChangePercent(s.TietKiem, s.TietKiemKyTruoc);
                    s.PhanTramThayDoiTietKiem = pTietKiem;
                    s.ThayDoiTietKiemText = txtTietKiem;
                }
            }
            catch (Exception)
            {
                // Giữ summary mặc định 0 nếu lỗi
            }
        }

        public List<DashboardMonthlySeriesDTO> GetMonthlySeries(int maNguoiDung, int soThang)
        {
            var list = new List<DashboardMonthlySeriesDTO>();
            try
            {
                DataTable dt = _dashboardDAL.GetThuChiTheoThang(maNguoiDung, soThang);
                if (dt != null)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        list.Add(new DashboardMonthlySeriesDTO
                        {
                            Nam = row["Nam"] != DBNull.Value ? Convert.ToInt32(row["Nam"]) : 0,
                            Thang = row["Thang"] != DBNull.Value ? Convert.ToInt32(row["Thang"]) : 0,
                            NhanThang = row["NhanThang"]?.ToString() ?? string.Empty,
                            TongThu = row["TongThu"] != DBNull.Value ? Convert.ToDecimal(row["TongThu"]) : 0,
                            TongChi = row["TongChi"] != DBNull.Value ? Convert.ToDecimal(row["TongChi"]) : 0
                        });
                    }
                }
            }
            catch (Exception)
            {
                // Trả danh sách rỗng nếu lỗi
            }
            return list;
        }

        private void LoadMonthlySeries(int maNguoiDung, int soThang, DashboardDataDTO data)
        {
            data.MonthlySeries = GetMonthlySeries(maNguoiDung, soThang);
        }

        private void LoadCategoryExpenses(int maNguoiDung, int thang, int nam, DashboardDataDTO data)
        {
            try
            {
                DataTable dt = _dashboardDAL.GetChiTieuTheoDanhMuc(maNguoiDung, thang, nam);
                if (dt != null)
                {
                    decimal totalExpense = 0;
                    var tempList = new List<DashboardCategoryExpenseDTO>();

                    int colorIndex = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        decimal chi = row["TongChi"] != DBNull.Value ? Convert.ToDecimal(row["TongChi"]) : 0;
                        totalExpense += chi;

                        string color = CategoryColors[colorIndex % CategoryColors.Length];
                        colorIndex++;

                        tempList.Add(new DashboardCategoryExpenseDTO
                        {
                            TenDanhMuc = row["TenDanhMuc"]?.ToString() ?? "Khác",
                            BieuTuong = row["BieuTuong"]?.ToString() ?? "📦",
                            TongChi = chi,
                            MauSacHex = color
                        });
                    }

                    // Tính tỷ lệ %
                    foreach (var item in tempList)
                    {
                        item.PhanTram = totalExpense > 0 ? (double)(item.TongChi / totalExpense * 100) : 0;
                    }

                    data.CategoryExpenses = tempList;
                }
            }
            catch (Exception)
            {
                // Danh sách rỗng nếu lỗi
            }
        }

        private void LoadRecentTransactions(int maNguoiDung, DashboardDataDTO data)
        {
            try
            {
                var transactions = GetRecentTransactions(maNguoiDung, 5);
                foreach (var tx in transactions)
                {
                    if (tx.IsThu)
                        data.RecentTotalThu += tx.SoTien;
                    else
                        data.RecentTotalChi += tx.SoTien;
                }

                data.RecentTransactions = transactions;
            }
            catch (Exception)
            {
                // Bỏ qua nếu lỗi
            }
        }

        /// <summary>
        /// Lấy đúng số lượng giao dịch gần đây được yêu cầu.
        /// Phương thức công khai này được AI sử dụng để không bị giới hạn bởi 5 dòng của Dashboard.
        /// </summary>
        public List<DashboardRecentTransactionDTO> GetRecentTransactions(int maNguoiDung, int soLuong)
        {
            var result = new List<DashboardRecentTransactionDTO>();
            if (maNguoiDung <= 0)
                return result;

            if (soLuong <= 0) soLuong = 5;
            if (soLuong > 100) soLuong = 100;

            DataTable dt = _dashboardDAL.GetGiaoDichGanDay(maNguoiDung, soLuong);
            foreach (DataRow row in dt.Rows)
            {
                result.Add(new DashboardRecentTransactionDTO
                {
                    MaGiaoDich = row["MaGiaoDich"] != DBNull.Value ? Convert.ToInt64(row["MaGiaoDich"]) : 0,
                    NgayGiaoDich = row["NgayGiaoDich"] != DBNull.Value ? Convert.ToDateTime(row["NgayGiaoDich"]) : DateTime.Now,
                    NoiDung = row["NoiDung"]?.ToString() ?? string.Empty,
                    TenDanhMuc = row["TenDanhMuc"]?.ToString() ?? string.Empty,
                    BieuTuong = row["BieuTuong"]?.ToString() ?? "💸",
                    TenTaiKhoan = row["TenTaiKhoan"]?.ToString() ?? string.Empty,
                    LoaiGiaoDich = row["LoaiGiaoDich"]?.ToString() ?? "CHI",
                    SoTien = row["SoTien"] != DBNull.Value ? Convert.ToDecimal(row["SoTien"]) : 0
                });
            }

            return result;
        }

        private void LoadWeeklyExpenses(int maNguoiDung, DashboardDataDTO data)
        {
            try
            {
                DateTime today = DateTime.Today;
                int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
                DateTime monday = today.AddDays(-1 * diff).Date;
                DateTime sunday = monday.AddDays(6).Date;

                DataTable dt = _dashboardDAL.GetChiTieuTheoNgay(maNguoiDung, monday, sunday);
                if (dt != null)
                {
                    decimal totalWeek = 0;
                    decimal maxDay = 0;
                    DashboardDailyExpenseDTO? highestDay = null;

                    foreach (DataRow row in dt.Rows)
                    {
                        var day = new DashboardDailyExpenseDTO
                        {
                            Ngay = row["Ngay"] != DBNull.Value ? Convert.ToDateTime(row["Ngay"]) : monday,
                            ThuTrongTuan = row["ThuTrongTuan"]?.ToString() ?? "T2",
                            TongChi = row["TongChi"] != DBNull.Value ? Convert.ToDecimal(row["TongChi"]) : 0
                        };

                        totalWeek += day.TongChi;
                        if (day.TongChi > maxDay)
                        {
                            maxDay = day.TongChi;
                            highestDay = day;
                        }

                        data.DailyExpenses.Add(day);
                    }

                    data.WeeklyTotalExpense = totalWeek;

                    if (highestDay != null && maxDay > 0)
                    {
                        highestDay.IsHighest = true;
                        string tenThu = highestDay.ThuTrongTuan switch
                        {
                            "T2" => "Thứ Hai",
                            "T3" => "Thứ Ba",
                            "T4" => "Thứ Tư",
                            "T5" => "Thứ Năm",
                            "T6" => "Thứ Sáu",
                            "T7" => "Thứ Bảy",
                            "CN" => "Chủ Nhật",
                            _ => highestDay.ThuTrongTuan
                        };
                        data.HighestSpendingDayText = $"{tenThu} là ngày chi tiêu cao nhất";
                    }
                    else
                    {
                        data.HighestSpendingDayText = "Chưa phát sinh chi tiêu trong tuần này";
                    }

                    // Tính % chiều cao cột biểu đồ
                    foreach (var d in data.DailyExpenses)
                    {
                        d.BarHeightPercentage = maxDay > 0 ? (double)(d.TongChi / maxDay) : 0;
                    }
                }
            }
            catch (Exception)
            {
                // Bỏ qua nếu lỗi
            }
        }

        private void LoadGoals(int maNguoiDung, DashboardDataDTO data)
        {
            try
            {
                // 1. Featured Goal
                DataTable dtFeatured = _dashboardDAL.GetMucTieuTieuBieu(maNguoiDung);
                if (dtFeatured != null && dtFeatured.Rows.Count > 0)
                {
                    DataRow r = dtFeatured.Rows[0];
                    data.FeaturedGoal = new DashboardGoalDTO
                    {
                        MaMucTieu = r["MaMucTieu"] != DBNull.Value ? Convert.ToInt32(r["MaMucTieu"]) : 0,
                        TenMucTieu = r["TenMucTieu"]?.ToString() ?? string.Empty,
                        SoTienMucTieu = r["SoTienMucTieu"] != DBNull.Value ? Convert.ToDecimal(r["SoTienMucTieu"]) : 0,
                        SoTienHienTai = r["SoTienHienTai"] != DBNull.Value ? Convert.ToDecimal(r["SoTienHienTai"]) : 0,
                        HanHoanThanh = r["HanHoanThanh"] != DBNull.Value ? Convert.ToDateTime(r["HanHoanThanh"]) : DateTime.Today,
                        TrangThai = r["TrangThai"]?.ToString() ?? string.Empty
                    };
                }

                // 2. Danh sách mục tiêu (Top 3)
                DataTable dtList = _dashboardDAL.GetDanhSachMucTieu(maNguoiDung, 3);
                if (dtList != null)
                {
                    int i = 0;
                    string[] icons = new[] { "🛡", "✈", "🛵", "💻", "🏠" };
                    string[] colors = new[] { "#00C48C", "#7C6AF7", "#E8472A" };

                    foreach (DataRow r in dtList.Rows)
                    {
                        var goal = new DashboardGoalDTO
                        {
                            MaMucTieu = r["MaMucTieu"] != DBNull.Value ? Convert.ToInt32(r["MaMucTieu"]) : 0,
                            TenMucTieu = r["TenMucTieu"]?.ToString() ?? string.Empty,
                            SoTienMucTieu = r["SoTienMucTieu"] != DBNull.Value ? Convert.ToDecimal(r["SoTienMucTieu"]) : 0,
                            SoTienHienTai = r["SoTienHienTai"] != DBNull.Value ? Convert.ToDecimal(r["SoTienHienTai"]) : 0,
                            HanHoanThanh = r["HanHoanThanh"] != DBNull.Value ? Convert.ToDateTime(r["HanHoanThanh"]) : DateTime.Today,
                            TrangThai = r["TrangThai"]?.ToString() ?? string.Empty,
                            BieuTuong = icons[i % icons.Length],
                            MauSac = colors[i % colors.Length]
                        };
                        data.Goals.Add(goal);
                        i++;
                    }
                }
            }
            catch (Exception)
            {
                // Bỏ qua nếu lỗi
            }
        }

        private void LoadBudgets(int maNguoiDung, int thang, int nam, DashboardDataDTO data)
        {
            try
            {
                DataTable dt = _dashboardDAL.GetNganSachHienTai(maNguoiDung, thang, nam);
                if (dt != null)
                {
                    foreach (DataRow r in dt.Rows)
                    {
                        var b = new DashboardBudgetDTO
                        {
                            MaChiTiet = r["MaChiTiet"] != DBNull.Value ? Convert.ToInt32(r["MaChiTiet"]) : 0,
                            TenDanhMuc = r["TenDanhMuc"]?.ToString() ?? string.Empty,
                            BieuTuong = r["BieuTuong"]?.ToString() ?? "🎯",
                            HanMuc = r["HanMuc"] != DBNull.Value ? Convert.ToDecimal(r["HanMuc"]) : 0,
                            DaChi = r["DaChi"] != DBNull.Value ? Convert.ToDecimal(r["DaChi"]) : 0
                        };
                        data.Budgets.Add(b);
                    }
                }
            }
            catch (Exception)
            {
                // Bỏ qua nếu lỗi
            }
        }

        private void LoadRecurringBills(int maNguoiDung, DashboardDataDTO data)
        {
            try
            {
                DataTable dt = _dashboardDAL.GetDinhKySapDenHan(maNguoiDung, 4);
                if (dt != null)
                {
                    int i = 0;
                    string[] cardColors = new[] { "#E8472A", "#7C6AF7", "#FF4B6E", "#4BAEE8" };
                    string[] badgeBg = new[] { "#FFEAE4", "#EEF0FF", "#FFF0F3", "#EEF0FF" };

                    foreach (DataRow r in dt.Rows)
                    {
                        var bill = new DashboardRecurringBillDTO
                        {
                            MaDinhKy = r["MaDinhKy"] != DBNull.Value ? Convert.ToInt32(r["MaDinhKy"]) : 0,
                            TenGiaoDich = r["TenGiaoDich"]?.ToString() ?? string.Empty,
                            SoTien = r["SoTien"] != DBNull.Value ? Convert.ToDecimal(r["SoTien"]) : 0,
                            NgayTiepTheo = r["NgayTiepTheo"] != DBNull.Value ? Convert.ToDateTime(r["NgayTiepTheo"]) : DateTime.Today,
                            SoNgayConLai = r["SoNgayConLai"] != DBNull.Value ? Convert.ToInt32(r["SoNgayConLai"]) : 0,
                            BieuTuong = r["BieuTuong"]?.ToString() ?? "📅",
                            TenDanhMuc = r["TenDanhMuc"]?.ToString() ?? string.Empty,
                            MauSac = cardColors[i % cardColors.Length],
                            NenBadge = badgeBg[i % badgeBg.Length]
                        };
                        data.RecurringBills.Add(bill);
                        i++;
                    }
                }
            }
            catch (Exception)
            {
                // Bỏ qua nếu lỗi
            }
        }

        private void GenerateAIInsights(DashboardDataDTO data)
        {
            var insights = new List<DashboardAIInsightDTO>();

            // Rule 1: Chi tiêu theo danh mục
            if (data.CategoryExpenses.Count > 0)
            {
                var topCategory = data.CategoryExpenses[0];
                if (topCategory.PhanTram >= 30)
                {
                    insights.Add(new DashboardAIInsightDTO
                    {
                        Icon = "💡",
                        NoiDung = $"Chi {topCategory.TenDanhMuc} chiếm {topCategory.PhanTram:0.#}% — tỷ trọng khá cao trong tổng chi tiêu.",
                        MauNenHex = "#FFFBEC",
                        MauChuHex = "#8B7A3A"
                    });
                }
                else
                {
                    insights.Add(new DashboardAIInsightDTO
                    {
                        Icon = "💡",
                        NoiDung = $"Chi tiêu phân bổ tương đối đồng đều, danh mục lớn nhất là {topCategory.TenDanhMuc} ({topCategory.PhanTram:0.#}%).",
                        MauNenHex = "#FFFBEC",
                        MauChuHex = "#8B7A3A"
                    });
                }
            }
            else
            {
                insights.Add(new DashboardAIInsightDTO
                {
                    Icon = "💡",
                    NoiDung = "Chưa có phát sinh chi tiêu trong kỳ này để phân tích danh mục.",
                    MauNenHex = "#FFFBEC",
                    MauChuHex = "#8B7A3A"
                });
            }

            // Rule 2: Tỷ lệ tiết kiệm
            if (data.Summary.TongThu > 0)
            {
                double savingsRate = (double)(data.Summary.TietKiem / data.Summary.TongThu * 100);
                if (savingsRate >= 20)
                {
                    insights.Add(new DashboardAIInsightDTO
                    {
                        Icon = "📈",
                        NoiDung = $"Tỷ lệ tiết kiệm tháng này đạt {savingsRate:0.#}% — xuất sắc!",
                        MauNenHex = "#E8F9F3",
                        MauChuHex = "#1A7A55"
                    });
                }
                else if (savingsRate > 0)
                {
                    insights.Add(new DashboardAIInsightDTO
                    {
                        Icon = "📈",
                        NoiDung = $"Tỷ lệ tiết kiệm tháng này đạt {savingsRate:0.#}%. Hãy cố gắng nâng lên mức lý tưởng 20%.",
                        MauNenHex = "#E8F9F3",
                        MauChuHex = "#1A7A55"
                    });
                }
                else
                {
                    insights.Add(new DashboardAIInsightDTO
                    {
                        Icon = "⚠",
                        NoiDung = "Chi tiêu tháng này đang vượt thu nhập. Hãy cân nhắc cắt giảm chi phí không thiết yếu.",
                        MauNenHex = "#FFF0F3",
                        MauChuHex = "#B03050"
                    });
                }
            }
            else
            {
                insights.Add(new DashboardAIInsightDTO
                {
                    Icon = "📈",
                    NoiDung = "Chưa ghi nhận thu nhập tháng này để tính toán tỷ lệ tiết kiệm.",
                    MauNenHex = "#E8F9F3",
                    MauChuHex = "#1A7A55"
                });
            }

            // Rule 3: Cảnh báo ngân sách
            DashboardBudgetDTO? warningBudget = data.Budgets.Find(b => b.PhanTram >= 80);
            if (warningBudget != null)
            {
                insights.Add(new DashboardAIInsightDTO
                {
                    Icon = "⚠",
                    NoiDung = $"Ngân sách {warningBudget.TenDanhMuc} đã chạm {warningBudget.PhanTram:0.#}% hạn mức — cẩn thận nhé.",
                    MauNenHex = "#FFF0F3",
                    MauChuHex = "#B03050"
                });
            }
            else if (data.Budgets.Count > 0)
            {
                insights.Add(new DashboardAIInsightDTO
                {
                    Icon = "🛡",
                    NoiDung = "Tất cả ngân sách các danh mục đều đang nằm trong giới hạn an toàn.",
                    MauNenHex = "#E8F9F3",
                    MauChuHex = "#1A7A55"
                });
            }
            else
            {
                insights.Add(new DashboardAIInsightDTO
                {
                    Icon = "🎯",
                    NoiDung = "Bạn chưa thiết lập ngân sách tháng này. Hãy tạo ngân sách để kiểm soát chi tiêu tốt hơn.",
                    MauNenHex = "#FFFBEC",
                    MauChuHex = "#8B7A3A"
                });
            }

            data.AIInsights = insights;
        }

        public static (double? percent, string text) CalculateChangePercent(decimal current, decimal previous)
        {
            if (previous == 0)
            {
                if (current == 0)
                    return (0, "0.0%");
                return (null, "—");
            }

            double pct = (double)((current - previous) / Math.Abs(previous) * 100);
            string arrow = pct >= 0 ? "▲ " : "▼ ";
            return (pct, arrow + Math.Abs(pct).ToString("0.#") + "%");
        }
    }
}
