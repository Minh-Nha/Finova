using System;
using System.Collections.Generic;
using System.Linq;

namespace BUS.Services.AI
{
    /// <summary>
    /// Bộ dữ liệu tham khảo về chi phí sinh hoạt và mức thu nhập đủ sống tại Việt Nam.
    /// Dữ liệu tổng hợp từ Tổng cục Thống kê (GSO - Khảo sát mức sống dân cư), Báo cáo chi phí sinh hoạt Numbeo Vietnam,
    /// và thực tế mặt bằng giá cả tiêu dùng tại các đô thị Việt Nam (cập nhật Quý 3/2026).
    /// </summary>
    public static class VietnamLivingCostData
    {
        public const string LastUpdated = "2026-Q3";
        public const string Sources = "Tổng cục Thống kê (GSO), Niêm giám thống kê mức sống dân cư Việt Nam, Khảo sát Numbeo Cost of Living Index Vietnam 2026";

        public enum RegionCategory
        {
            Vung1_DacBiet,      // TP. Hồ Chí Minh, Hà Nội
            Vung2_DoThi1,       // Đà Nẵng, Hải Phòng, Cần Thơ, Bình Dương, Đồng Nai, Nha Trang
            Vung3_DoThi23,      // Thành phố, thị xã tỉnh lỵ loại 2 và 3
            Vung4_NongThon      // Khu vực nông thôn, thị trấn vùng ven
        }

        public enum LivingSituation
        {
            DocThanThueTro,     // Sống 1 mình, thuê trọ/căn hộ studio
            DocThanOChung,      // Sống cùng gia đình (không tốn tiền thuê nhà hoặc chia sẻ)
            CapDoiChuaCon,      // Cặp đôi / vợ chồng trẻ mới cưới chưa có con
            GiaDinhCoCon        // Gia đình có 1 con nhỏ / người phụ thuộc
        }

        public enum LivingTier
        {
            CoBan,              // 1. Đủ trang trải cơ bản (Sinh tồn / tối thiểu)
            OnDinh,             // 2. Tương đối ổn định và có khả năng dự phòng (10-15% tiết kiệm)
            DuDa                // 3. Có dư địa cho nhu cầu cá nhân, tiết kiệm và mục tiêu dài hạn (>= 20-30%)
        }

        public class CostBreakdown
        {
            public decimal NhaO { get; set; }          // Thuê nhà, điện, nước, internet, rác
            public decimal AnUong { get; set; }        // Đi chợ, tự nấu, ăn trưa đi làm, nước uống
            public decimal DiLai { get; set; }         // Xăng xe, bảo dưỡng, gửi xe hoặc xe bus/công nghệ
            public decimal YTeVaCaNhan { get; set; }   // Thuốc men cơ bản, đồ vệ sinh, cắt tóc, giặt ủi
            public decimal PhatSinhVaDuPhong { get; set; } // Hiếu hỉ, quan hệ xã hội, quỹ khẩn cấp nhỏ
            public decimal TongChiPhiThietYeu => NhaO + AnUong + DiLai + YTeVaCaNhan + PhatSinhVaDuPhong;
        }

        public class LivingBenchmark
        {
            public RegionCategory Region { get; set; }
            public string RegionName { get; set; } = string.Empty;
            public LivingSituation Situation { get; set; }
            public string SituationName { get; set; } = string.Empty;

            // 3 mốc thu nhập hàng tháng (VNĐ)
            public decimal MucCoBan { get; set; }      // Tối thiểu để đủ sống
            public decimal MucOnDinh { get; set; }     // Ổn định + có dự phòng
            public decimal MucDuDa { get; set; }       // Dư dả + tích lũy đầu tư

            public CostBreakdown ChiPhiCoBan { get; set; } = new CostBreakdown();
            public CostBreakdown ChiPhiOnDinh { get; set; } = new CostBreakdown();
        }

        private static readonly List<LivingBenchmark> _benchmarks = new List<LivingBenchmark>
        {
            // ===== VÙNG 1: TP.HCM & HÀ NỘI =====
            new LivingBenchmark
            {
                Region = RegionCategory.Vung1_DacBiet,
                RegionName = "TP. Hồ Chí Minh & Hà Nội",
                Situation = LivingSituation.DocThanThueTro,
                SituationName = "Độc thân, thuê trọ",
                MucCoBan = 7500000m,
                MucOnDinh = 12000000m,
                MucDuDa = 18000000m,
                ChiPhiCoBan = new CostBreakdown
                {
                    NhaO = 3000000m,       // Phòng trọ 2tr5 + điện nước net 500k
                    AnUong = 3000000m,     // 100k/ngày (tự nấu kết hợp ăn ngoài bình dân)
                    DiLai = 600000m,       // Xăng + gửi xe
                    YTeVaCaNhan = 500000m,
                    PhatSinhVaDuPhong = 400000m
                },
                ChiPhiOnDinh = new CostBreakdown
                {
                    NhaO = 4500000m,       // Phòng thoáng sạch / chung cư mini + dịch vụ
                    AnUong = 4500000m,     // Ăn uống đủ chất, cafe bạn bè
                    DiLai = 800000m,
                    YTeVaCaNhan = 900000m,
                    PhatSinhVaDuPhong = 1300000m // Trích lập dự phòng
                }
            },
            new LivingBenchmark
            {
                Region = RegionCategory.Vung1_DacBiet,
                RegionName = "TP. Hồ Chí Minh & Hà Nội",
                Situation = LivingSituation.DocThanOChung,
                SituationName = "Độc thân, ở cùng gia đình",
                MucCoBan = 4500000m,
                MucOnDinh = 8000000m,
                MucDuDa = 14000000m,
                ChiPhiCoBan = new CostBreakdown
                {
                    NhaO = 1000000m,       // Đóng góp điện nước gia đình
                    AnUong = 2200000m,     // Ăn sáng trưa đi làm + phụ gia đình
                    DiLai = 600000m,
                    YTeVaCaNhan = 400000m,
                    PhatSinhVaDuPhong = 300000m
                },
                ChiPhiOnDinh = new CostBreakdown
                {
                    NhaO = 2000000m,
                    AnUong = 3200000m,
                    DiLai = 800000m,
                    YTeVaCaNhan = 800000m,
                    PhatSinhVaDuPhong = 1200000m
                }
            },
            new LivingBenchmark
            {
                Region = RegionCategory.Vung1_DacBiet,
                RegionName = "TP. Hồ Chí Minh & Hà Nội",
                Situation = LivingSituation.CapDoiChuaCon,
                SituationName = "Cặp đôi / Vợ chồng trẻ (chưa có con)",
                MucCoBan = 14000000m,
                MucOnDinh = 22000000m,
                MucDuDa = 35000000m,
                ChiPhiCoBan = new CostBreakdown
                {
                    NhaO = 5000000m,
                    AnUong = 6000000m,
                    DiLai = 1200000m,
                    YTeVaCaNhan = 1000000m,
                    PhatSinhVaDuPhong = 800000m
                },
                ChiPhiOnDinh = new CostBreakdown
                {
                    NhaO = 7500000m,
                    AnUong = 8000000m,
                    DiLai = 1600000m,
                    YTeVaCaNhan = 1800000m,
                    PhatSinhVaDuPhong = 3100000m
                }
            },
            new LivingBenchmark
            {
                Region = RegionCategory.Vung1_DacBiet,
                RegionName = "TP. Hồ Chí Minh & Hà Nội",
                Situation = LivingSituation.GiaDinhCoCon,
                SituationName = "Gia đình có 1 con nhỏ",
                MucCoBan = 18000000m,
                MucOnDinh = 28000000m,
                MucDuDa = 45000000m,
                ChiPhiCoBan = new CostBreakdown
                {
                    NhaO = 5500000m,
                    AnUong = 7000000m,
                    DiLai = 1300000m,
                    YTeVaCaNhan = 1500000m,
                    PhatSinhVaDuPhong = 2700000m // Bỉm sữa, học phí mầm non công
                },
                ChiPhiOnDinh = new CostBreakdown
                {
                    NhaO = 8500000m,
                    AnUong = 9500000m,
                    DiLai = 1800000m,
                    YTeVaCaNhan = 2500000m,
                    PhatSinhVaDuPhong = 5700000m // Học tư thục/song ngữ, bảo hiểm, dã ngoại
                }
            },

            // ===== VÙNG 2: ĐÀ NẴNG, HẢI PHÒNG, CẦN THƠ, BÌNH DƯƠNG =====
            new LivingBenchmark
            {
                Region = RegionCategory.Vung2_DoThi1,
                RegionName = "Đà Nẵng, Hải Phòng, Cần Thơ, Bình Dương",
                Situation = LivingSituation.DocThanThueTro,
                SituationName = "Độc thân, thuê trọ",
                MucCoBan = 5500000m,
                MucOnDinh = 9000000m,
                MucDuDa = 14000000m,
                ChiPhiCoBan = new CostBreakdown
                {
                    NhaO = 2000000m,
                    AnUong = 2300000m,
                    DiLai = 500000m,
                    YTeVaCaNhan = 400000m,
                    PhatSinhVaDuPhong = 300000m
                },
                ChiPhiOnDinh = new CostBreakdown
                {
                    NhaO = 3200000m,
                    AnUong = 3300000m,
                    DiLai = 700000m,
                    YTeVaCaNhan = 800000m,
                    PhatSinhVaDuPhong = 1000000m
                }
            },

            // ===== VÙNG 3 & 4: ĐÔ THỊ TỈNH LỴ & NÔNG THÔN =====
            new LivingBenchmark
            {
                Region = RegionCategory.Vung3_DoThi23,
                RegionName = "Thị xã, Thành phố trực thuộc tỉnh (Loại 2, 3)",
                Situation = LivingSituation.DocThanThueTro,
                SituationName = "Độc thân, thuê trọ",
                MucCoBan = 4500000m,
                MucOnDinh = 7500000m,
                MucDuDa = 11000000m,
                ChiPhiCoBan = new CostBreakdown
                {
                    NhaO = 1500000m,
                    AnUong = 2000000m,
                    DiLai = 400000m,
                    YTeVaCaNhan = 350000m,
                    PhatSinhVaDuPhong = 250000m
                },
                ChiPhiOnDinh = new CostBreakdown
                {
                    NhaO = 2300000m,
                    AnUong = 2800000m,
                    DiLai = 600000m,
                    YTeVaCaNhan = 600000m,
                    PhatSinhVaDuPhong = 1200000m
                }
            },
            new LivingBenchmark
            {
                Region = RegionCategory.Vung4_NongThon,
                RegionName = "Khu vực nông thôn, thị trấn",
                Situation = LivingSituation.DocThanThueTro,
                SituationName = "Độc thân (hoặc có nhà ở quê)",
                MucCoBan = 3500000m,
                MucOnDinh = 6000000m,
                MucDuDa = 9000000m,
                ChiPhiCoBan = new CostBreakdown
                {
                    NhaO = 800000m,
                    AnUong = 1800000m,
                    DiLai = 350000m,
                    YTeVaCaNhan = 300000m,
                    PhatSinhVaDuPhong = 250000m
                },
                ChiPhiOnDinh = new CostBreakdown
                {
                    NhaO = 1500000m,
                    AnUong = 2400000m,
                    DiLai = 500000m,
                    YTeVaCaNhan = 500000m,
                    PhatSinhVaDuPhong = 1100000m
                }
            }
        };

        public class EvaluationResult
        {
            public RegionCategory Region { get; set; }
            public string RegionName { get; set; } = string.Empty;
            public LivingSituation Situation { get; set; }
            public string SituationName { get; set; } = string.Empty;
            public decimal ThuNhapThang { get; set; }
            public LivingTier Tier { get; set; }
            public string TierTitle { get; set; } = string.Empty;
            public string DanhGiaChiTiet { get; set; } = string.Empty;
            public decimal UocTinhTietKiemMoiThang { get; set; }
            public decimal TyLeTietKiemDuKien { get; set; }
            public CostBreakdown ChiPhiGoiY { get; set; } = new CostBreakdown();
            public List<string> LoiKhuyenTaiChinh { get; set; } = new List<string>();
        }

        /// <summary>
        /// Phân tích mức thu nhập của người dùng so với giỏ chi phí sinh hoạt chuẩn tại Việt Nam
        /// </summary>
        public static EvaluationResult EvaluateLivingWage(
            decimal monthlyIncome,
            RegionCategory region = RegionCategory.Vung1_DacBiet,
            LivingSituation situation = LivingSituation.DocThanThueTro)
        {
            var bm = _benchmarks.FirstOrDefault(b => b.Region == region && b.Situation == situation)
                     ?? _benchmarks.First();

            var result = new EvaluationResult
            {
                Region = bm.Region,
                RegionName = bm.RegionName,
                Situation = bm.Situation,
                SituationName = bm.SituationName,
                ThuNhapThang = monthlyIncome
            };

            if (monthlyIncome < bm.MucCoBan)
            {
                result.Tier = LivingTier.CoBan;
                result.TierTitle = "1. Dưới mức cơ bản (Có nguy cơ thiếu hụt sinh hoạt)";
                result.ChiPhiGoiY = bm.ChiPhiCoBan;
                result.UocTinhTietKiemMoiThang = 0;
                result.TyLeTietKiemDuKien = 0;
                result.DanhGiaChiTiet = $"Mức thu nhập {monthlyIncome:N0} đ/tháng tại {bm.RegionName} ({bm.SituationName}) " +
                    $"thấp hơn mức chuẩn cơ bản ({bm.MucCoBan:N0} đ/tháng). Người dùng đối mặt với áp lực lớn về nhà ở và sinh hoạt, khó có khả năng đối phó với rủi ro sức khỏe hoặc phát sinh đột xuất.";
                result.LoiKhuyenTaiChinh.Add("Ưu tiên tìm phòng trọ ở ghép hoặc ở cùng người thân để cắt giảm chi phí nhà ở (chiếm tỷ trọng lớn nhất).");
                result.LoiKhuyenTaiChinh.Add("Tự nấu ăn tại nhà để giữ ngân sách ăn uống dưới 80.000 - 100.000 đ/ngày.");
                result.LoiKhuyenTaiChinh.Add("Tập trung nâng cao chuyên môn, làm thêm hoặc tìm kiếm cơ hội gia tăng nguồn thu nhập chính.");
            }
            else if (monthlyIncome < bm.MucOnDinh)
            {
                decimal du = monthlyIncome - bm.ChiPhiCoBan.TongChiPhiThietYeu;
                if (du < 0) du = 0;

                result.Tier = LivingTier.CoBan;
                result.TierTitle = "1. Đủ trang trải cơ bản (Sinh tồn ổn định, dư địa tiết kiệm thấp)";
                result.ChiPhiGoiY = bm.ChiPhiCoBan;
                result.UocTinhTietKiemMoiThang = du;
                result.TyLeTietKiemDuKien = (monthlyIncome > 0) ? Math.Round((du / monthlyIncome) * 100m, 1) : 0;
                result.DanhGiaChiTiet = $"Mức thu nhập {monthlyIncome:N0} đ/tháng đủ để chi trả các nhu cầu sinh hoạt thiết yếu tại {bm.RegionName}. " +
                    $"Tuy nhiên, khả năng trích lập quỹ dự phòng còn hạn chế (ước tính dư khoảng {du:N0} đ/tháng, tương đương {result.TyLeTietKiemDuKien}%).";
                result.LoiKhuyenTaiChinh.Add("Duy trì kiểm soát chặt chẽ các khoản chi tiêu ngoài kế hoạch (trà sữa, mua sắm tùy hứng, ăn ngoài đắt tiền).");
                result.LoiKhuyenTaiChinh.Add($"Ưu tiên gom đủ quỹ khẩn cấp tối thiểu 10 - 15 triệu đồng gửi vào tài khoản tiết kiệm linh hoạt.");
                result.LoiKhuyenTaiChinh.Add("Không khuyến khích vay tiêu dùng hoặc mua trả góp lãi suất cao trong giai đoạn này.");
            }
            else if (monthlyIncome < bm.MucDuDa)
            {
                decimal du = monthlyIncome - bm.ChiPhiOnDinh.TongChiPhiThietYeu;
                result.Tier = LivingTier.OnDinh;
                result.TierTitle = "2. Tương đối ổn định và có khả năng dự phòng";
                result.ChiPhiGoiY = bm.ChiPhiOnDinh;
                result.UocTinhTietKiemMoiThang = du;
                result.TyLeTietKiemDuKien = Math.Round((du / monthlyIncome) * 100m, 1);
                result.DanhGiaChiTiet = $"Mức thu nhập {monthlyIncome:N0} đ/tháng mang lại cuộc sống tương đối thoải mái tại {bm.RegionName}. " +
                    $"Bạn có thể sống ở môi trường tốt hơn và duy trì tỷ lệ tích lũy tốt (khoảng {du:N0} đ/tháng, đạt {result.TyLeTietKiemDuKien}%).";
                result.LoiKhuyenTaiChinh.Add("Áp dụng quy tắc quản lý tài chính 50/30/20 (50% Thiết yếu, 30% Cá nhân & Phát triển, 20% Tiết kiệm).");
                result.LoiKhuyenTaiChinh.Add("Xây dựng quỹ dự phòng khẩn cấp 3 - 6 tháng chi phí sinh hoạt (khoảng 30 - 50 triệu đồng).");
                result.LoiKhuyenTaiChinh.Add("Thiết lập mục tiêu tài chính cụ thể trên Finova (mua sắm tài sản lớn, học tập nâng cao bằng cấp).");
            }
            else
            {
                decimal du = monthlyIncome - (bm.ChiPhiOnDinh.TongChiPhiThietYeu * 1.2m);
                result.Tier = LivingTier.DuDa;
                result.TierTitle = "3. Dư dả, có dư địa cho nhu cầu cá nhân, tiết kiệm và mục tiêu dài hạn";
                result.ChiPhiGoiY = bm.ChiPhiOnDinh;
                result.UocTinhTietKiemMoiThang = du;
                result.TyLeTietKiemDuKien = Math.Round((du / monthlyIncome) * 100m, 1);
                result.DanhGiaChiTiet = $"Mức thu nhập {monthlyIncome:N0} đ/tháng thuộc nhóm tài chính vững vàng tại {bm.RegionName}. " +
                    $"Bạn có khả năng tích lũy mạnh mẽ (ước tính trích lập {du:N0} đ/tháng, đạt {result.TyLeTietKiemDuKien}% thu nhập).";
                result.LoiKhuyenTaiChinh.Add("Tập trung vào gia tăng tài sản dài hạn (chứng chỉ tiền gửi, bảo hiểm bảo vệ, đầu tư tích sản).");
                result.LoiKhuyenTaiChinh.Add("Cảnh giác với hội chứng lạm phát lối sống (Lifestyle Creep) - không để chi phí sinh hoạt tăng bằng tốc độ tăng thu nhập.");
                result.LoiKhuyenTaiChinh.Add("Đa dạng hóa danh mục tài sản và đặt các mục tiêu tài chính lớn hơn trên Finova.");
            }

            return result;
        }

        public static string GetDatasetSummaryForAI()
        {
            return "THÔNG TIN THAM KHẢO CHI PHÍ SINH HOẠT VIỆT NAM (Cập nhật: " + LastUpdated + ", Nguồn: " + Sources + "):\n" +
                   "- TP.HCM & Hà Nội (Độc thân thuê trọ): Cơ bản: 7.5 - 8.5 triệu/tháng; Ổn định + dự phòng: 12 - 15 triệu/tháng; Thoải mái tích lũy: >= 18 triệu/tháng.\n" +
                   "- TP.HCM & Hà Nội (Ở cùng gia đình): Cơ bản: 4.5 - 5.5 triệu/tháng; Ổn định: 8 - 10 triệu/tháng; Tích lũy tốt: >= 14 triệu/tháng.\n" +
                   "- Đô thị loại 1 (Đà Nẵng, Hải Phòng, Cần Thơ, Bình Dương): Cơ bản: 5.5 - 6.5 triệu/tháng; Ổn định: 9 - 11 triệu/tháng.\n" +
                   "- Đô thị loại 2-3 & Nông thôn: Cơ bản: 3.5 - 4.5 triệu/tháng; Ổn định: 6 - 8 triệu/tháng.\n" +
                   "Nguyên tắc đánh giá: 1. Đủ trang trải cơ bản; 2. Tương đối ổn định và có dự phòng; 3. Có dư địa cho tiết kiệm và mục tiêu dài hạn. Luôn nêu rõ giả định về địa bàn và hoàn cảnh gia đình.";
        }
    }
}
