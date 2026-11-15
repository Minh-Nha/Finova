using System;
using System.Collections.Generic;
using System.Linq;
using DTO;

namespace BUS.Services.AI
{
    public class AnomalyItem
    {
        public string LoaiBatThuong { get; set; } = string.Empty;
        public string MucDo { get; set; } = "CanhBao"; // CanhBao, NghiemTrong, ThongTin
        public string TieuDe { get; set; } = string.Empty;
        public string ChiTiet { get; set; } = string.Empty;
        public string GoiYXuLy { get; set; } = string.Empty;
    }

    /// <summary>
    /// Module phát hiện các bất thường và thói quen tài chính bằng quy tắc logic C# kiểm chứng được.
    /// Tránh việc AI tùy tiện kết luận bất thường chỉ vì một con số lớn mà không có căn cứ đối chiếu.
    /// </summary>
    public static class FinancialAnomalyDetector
    {
        public static List<AnomalyItem> DetectAllAnomalies(
            DashboardSummaryDTO summary,
            List<DashboardCategoryExpenseDTO> categories,
            List<DashboardBudgetDTO> budgets,
            List<DashboardGoalDTO> goals,
            List<DashboardRecentTransactionDTO>? recentTransactions = null)
        {
            var list = new List<AnomalyItem>();

            // 1. Kiểm tra dòng tiền ròng âm (Chi tiêu > Thu nhập)
            if (summary.TongThu > 0 && summary.TongChi > summary.TongThu)
            {
                decimal thoiHut = summary.TongChi - summary.TongThu;
                list.Add(new AnomalyItem
                {
                    LoaiBatThuong = "DongTienAm",
                    MucDo = "NghiemTrong",
                    TieuDe = "Dòng tiền ròng đang bị thâm hụt",
                    ChiTiet = $"Tổng chi tiêu ({summary.TongChi:N0} đ) đã vượt quá thu nhập ({summary.TongThu:N0} đ) một khoản {thoiHut:N0} đ. " +
                              $"Bạn đang phải dùng vào tiền tiết kiệm tích lũy hoặc thâm hụt số dư.",
                    GoiYXuLy = "Hãy rà soát ngay các khoản chi không thiết yếu trong tháng để chặn đà suy giảm số dư tài khoản."
                });
            }

            // 2. Kiểm tra tỷ lệ tiết kiệm thấp hoặc bằng 0
            decimal tiLeTietKiem = FinancialCalculator.CalculateSavingsRate(summary.TongThu, summary.TongChi);
            if (summary.TongThu > 0 && tiLeTietKiem < 10m && summary.TongChi <= summary.TongThu)
            {
                list.Add(new AnomalyItem
                {
                    LoaiBatThuong = "TiLeTietKiemThap",
                    MucDo = "CanhBao",
                    TieuDe = "Tỷ lệ tích lũy tháng này dưới mức an toàn",
                    ChiTiet = $"Tỷ lệ tiết kiệm hiện tại chỉ đạt {tiLeTietKiem:N1}% (dưới mức khuyến nghị 15 - 20%).",
                    GoiYXuLy = "Áp dụng phương pháp 'Trả cho bản thân trước' bằng cách tự động trích lập 15% ngay khi nhận lương."
                });
            }

            // 3. Kiểm tra chi tiêu đột biến so với kỳ trước
            if (summary.TongChiKyTruoc > 0 && summary.TongChi > summary.TongChiKyTruoc * 1.3m)
            {
                decimal tang = summary.TongChi - summary.TongChiKyTruoc;
                decimal ptTang = Math.Round((tang / summary.TongChiKyTruoc) * 100m, 1);
                list.Add(new AnomalyItem
                {
                    LoaiBatThuong = "TangChiTieuDotBien",
                    MucDo = "CanhBao",
                    TieuDe = "Tổng chi tiêu tăng mạnh so với tháng trước",
                    ChiTiet = $"Chi tiêu tháng này tăng thêm {tang:N0} đ (+{ptTang}%) so với kỳ trước ({summary.TongChiKyTruoc:N0} đ).",
                    GoiYXuLy = "Kiểm tra xem mức tăng này do phát sinh khoản chi lớn bất thường một lần (mua sắm đồ gia dụng, hiếu hỉ) hay do thói quen chi tiêu hàng ngày bị nới lỏng."
                });
            }

            // 4. Kiểm tra danh mục chiếm tỷ trọng quá lớn (> 45% tổng chi)
            if (categories != null && summary.TongChi > 0)
            {
                foreach (var cat in categories)
                {
                    if (cat.PhanTram >= 45.0)
                    {
                        list.Add(new AnomalyItem
                        {
                            LoaiBatThuong = "TyTrongChiQuaLon",
                            MucDo = "CanhBao",
                            TieuDe = $"Danh mục '{cat.TenDanhMuc}' chiếm tỷ trọng áp đảo",
                            ChiTiet = $"Khoản chi '{cat.TenDanhMuc}' chiếm {cat.PhanTram:N1}% ({cat.TongChi:N0} đ) trên tổng chi tiêu. " +
                                      $"Mức độ tập trung chi tiêu vào một nhóm quá cao có thể làm mất cân đối ngân sách.",
                            GoiYXuLy = $"Đánh giá lại xem danh mục '{cat.TenDanhMuc}' có thể tối ưu các khoản thành phần hay không."
                        });
                    }
                }
            }

            // 5. Kiểm tra nguy cơ hoặc tình trạng vượt ngân sách
            if (budgets != null)
            {
                foreach (var b in budgets)
                {
                    decimal conLai = b.HanMuc - b.DaChi;
                    if (b.DaChi > b.HanMuc && b.HanMuc > 0)
                    {
                        decimal vuot = b.DaChi - b.HanMuc;
                        list.Add(new AnomalyItem
                        {
                            LoaiBatThuong = "VuotNganSach",
                            MucDo = "NghiemTrong",
                            TieuDe = $"Vượt ngân sách danh mục '{b.TenDanhMuc}'",
                            ChiTiet = $"Đã chi {b.DaChi:N0} đ / hạn mức {b.HanMuc:N0} đ (vượt {vuot:N0} đ, tương đương {b.PhanTram:N1}%).",
                            GoiYXuLy = "Ngừng các khoản chi tiêu mới cho danh mục này trong phần còn lại của tháng hoặc điều chuyển ngân sách từ danh mục còn dư."
                        });
                    }
                    else if (b.PhanTram >= 85.0 && b.PhanTram <= 100.0)
                    {
                        list.Add(new AnomalyItem
                        {
                            LoaiBatThuong = "CanhBaoCanHanNganSach",
                            MucDo = "CanhBao",
                            TieuDe = $"Sắp chạm trần ngân sách '{b.TenDanhMuc}'",
                            ChiTiet = $"Đã sử dụng {b.PhanTram:N1}% ngân sách, chỉ còn lại {conLai:N0} đ cho những ngày còn lại của tháng.",
                            GoiYXuLy = "Hãy tiết chế mức chi trong những ngày tới để không bị vỡ kế hoạch ngân sách đã đặt ra."
                        });
                    }
                }
            }

            // 6. Kiểm tra mục tiêu bị chậm tiến độ
            if (goals != null)
            {
                DateTime now = DateTime.Now.Date;
                foreach (var g in goals)
                {
                    if (!string.Equals(g.TrangThai, "DANG_THUC_HIEN", StringComparison.OrdinalIgnoreCase)) continue;
                    decimal conThieu = g.SoTienMucTieu - g.SoTienHienTai;
                    if (conThieu > 0 && g.HanHoanThanh.Date > now)
                    {
                        var (_, months, canMoiThang) = FinancialCalculator.CalculateRequiredMonthlySavings(
                            g.SoTienMucTieu, g.SoTienHienTai, g.HanHoanThanh, now);

                        // Nếu số tiền cần mỗi tháng vượt quá 50% thu nhập hàng tháng của người dùng
                        if (summary.TongThu > 0 && canMoiThang > summary.TongThu * 0.5m)
                        {
                            list.Add(new AnomalyItem
                            {
                                LoaiBatThuong = "MucTieuQuaTai",
                                MucDo = "CanhBao",
                                TieuDe = $"Mục tiêu '{g.TenMucTieu}' có áp lực tích lũy quá lớn",
                                ChiTiet = $"Để về đích trước {g.HanHoanThanh:dd/MM/yyyy} ({months} tháng tới), bạn cần tiết kiệm {canMoiThang:N0} đ/tháng, " +
                                          $"vượt quá 50% thu nhập hiện tại ({summary.TongThu:N0} đ).",
                                GoiYXuLy = "Cân nhắc kéo dài thời hạn mục tiêu hoặc giảm quy mô số tiền mục tiêu để phù hợp với năng lực tài chính thực tế."
                            });
                        }
                    }
                }
            }

            // 7. Kiểm tra giao dịch chi trùng và khoản chi lệch đáng kể so với lịch sử gần đây.
            var expenses = (recentTransactions ?? new List<DashboardRecentTransactionDTO>())
                .Where(x => !x.IsThu && x.SoTien > 0).ToList();
            foreach (var group in expenses.GroupBy(x => new
            {
                Day = x.NgayGiaoDich.Date,
                x.SoTien,
                Content = (x.NoiDung ?? string.Empty).Trim().ToLowerInvariant()
            }).Where(x => x.Count() > 1))
            {
                var first = group.First();
                list.Add(new AnomalyItem
                {
                    LoaiBatThuong = "GiaoDichCoTheTrung",
                    MucDo = "CanhBao",
                    TieuDe = "Có giao dịch chi tiêu có thể bị ghi nhận trùng",
                    ChiTiet = $"Phát hiện {group.Count()} giao dịch '{first.NoiDung}' cùng ngày, cùng số tiền {first.SoTien:N0} đ.",
                    GoiYXuLy = "Mở lịch sử giao dịch để đối chiếu trước khi xóa; hệ thống không tự xóa dữ liệu."
                });
            }

            if (expenses.Count >= 4)
            {
                decimal average = expenses.Average(x => x.SoTien);
                var unusuallyLarge = expenses.OrderByDescending(x => x.SoTien)
                    .FirstOrDefault(x => x.SoTien >= average * 3 && x.SoTien - average >= 500_000m);
                if (unusuallyLarge != null)
                {
                    list.Add(new AnomalyItem
                    {
                        LoaiBatThuong = "KhoanChiLechLichSu",
                        MucDo = "ThongTin",
                        TieuDe = "Một khoản chi cao hơn đáng kể so với lịch sử gần đây",
                        ChiTiet = $"'{unusuallyLarge.NoiDung}' có giá trị {unusuallyLarge.SoTien:N0} đ, cao hơn khoảng 3 lần mức trung bình các khoản chi gần đây ({average:N0} đ).",
                        GoiYXuLy = "Kiểm tra lại nội dung và số tiền nếu đây không phải khoản chi chủ động."
                    });
                }
            }

            return list;
        }
    }
}
