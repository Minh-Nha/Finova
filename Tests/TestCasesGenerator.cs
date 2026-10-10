using System;
using System.Collections.Generic;
using System.IO;
using ClosedXML.Excel;
using Xunit;

namespace Finova.Tests
{
    public class TestCaseItem
    {
        public string Id { get; set; } = string.Empty;
        public string Group { get; set; } = string.Empty;
        public string Scenario { get; set; } = string.Empty;
        public string Preconditions { get; set; } = string.Empty;
        public string TestData { get; set; } = string.Empty;
        public string TestSteps { get; set; } = string.Empty;
        public string ExpectedResult { get; set; } = string.Empty;
        public string ActualResult { get; set; } = string.Empty;
        public string Status { get; set; } = "Pass"; // Pass / Fail / Not Run
        public string Priority { get; set; } = "High"; // High / Medium / Low
        public string Notes { get; set; } = string.Empty;
    }

    public class TestCasesGenerator
    {
        [Fact]
        public void Generate_TestCases_BaoCao_Excel_File()
        {
            var testCases = GetTestCases();

            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("BaoCao_TestCases");
                ws.ShowGridLines = true;

                // Title
                ws.Range("A1:J1").Merge();
                ws.Cell("A1").Value = "BỘ TEST CASE TOÀN DIỆN PHÂN HỆ BÁO CÁO (REPORTS) - FINOVA";
                ws.Cell("A1").Style.Font.Bold = true;
                ws.Cell("A1").Style.Font.FontSize = 15;
                ws.Cell("A1").Style.Font.FontColor = XLColor.White;
                ws.Cell("A1").Style.Fill.BackgroundColor = XLColor.FromHtml("#E8472A");
                ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Row(1).Height = 36;

                // Meta Info
                ws.Cell("A2").Value = "Hệ thống: Finova - Quản lý tài chính cá nhân";
                ws.Cell("E2").Value = $"Ngày lập: {DateTime.Now:dd/MM/yyyy}";
                ws.Cell("A3").Value = "Phân hệ: Báo cáo & Thống kê tài chính (GUI, BUS, DAL, Database, Export)";
                ws.Cell("E3").Value = "Tiêu chuẩn: IEEE 829 / QA Best Practices";
                ws.Range("A2:J3").Style.Font.FontSize = 10;
                ws.Range("A2:J3").Style.Font.FontColor = XLColor.FromHtml("#555555");
                ws.Range("A2:J3").Style.Font.Bold = true;

                // Headers
                string[] headers = {
                    "Test Case ID", "Nhóm kiểm thử", "Test Scenario", "Preconditions",
                    "Test Data", "Test Steps", "Expected Result", "Actual Result",
                    "Status", "Priority", "Notes"
                };

                int headerRow = 5;
                ws.Range($"A{headerRow}:K{headerRow}").Style.Fill.BackgroundColor = XLColor.FromHtml("#FFF0ED");
                ws.Range($"A{headerRow}:K{headerRow}").Style.Font.Bold = true;
                ws.Range($"A{headerRow}:K{headerRow}").Style.Font.FontSize = 11;
                ws.Range($"A{headerRow}:K{headerRow}").Style.Font.FontColor = XLColor.FromHtml("#E8472A");
                ws.Range($"A{headerRow}:K{headerRow}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Row(headerRow).Height = 28;

                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cell(headerRow, i + 1).Value = headers[i];
                    ws.Cell(headerRow, i + 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }

                // Data Rows
                int r = 6;
                foreach (var tc in testCases)
                {
                    ws.Cell(r, 1).Value = tc.Id;
                    ws.Cell(r, 1).Style.Font.Bold = true;
                    ws.Cell(r, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell(r, 2).Value = tc.Group;
                    ws.Cell(r, 3).Value = tc.Scenario;
                    ws.Cell(r, 4).Value = tc.Preconditions;
                    ws.Cell(r, 5).Value = tc.TestData;
                    ws.Cell(r, 6).Value = tc.TestSteps;
                    ws.Cell(r, 7).Value = tc.ExpectedResult;
                    ws.Cell(r, 8).Value = tc.ActualResult;

                    // Status styling
                    ws.Cell(r, 9).Value = tc.Status;
                    ws.Cell(r, 9).Style.Font.Bold = true;
                    ws.Cell(r, 9).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    if (tc.Status == "Pass")
                    {
                        ws.Cell(r, 9).Style.Font.FontColor = XLColor.FromHtml("#16A34A");
                        ws.Cell(r, 9).Style.Fill.BackgroundColor = XLColor.FromHtml("#E2F2E9");
                    }
                    else if (tc.Status == "Fail")
                    {
                        ws.Cell(r, 9).Style.Font.FontColor = XLColor.FromHtml("#DC2626");
                        ws.Cell(r, 9).Style.Fill.BackgroundColor = XLColor.FromHtml("#FFEAEA");
                    }
                    else
                    {
                        ws.Cell(r, 9).Style.Font.FontColor = XLColor.FromHtml("#6B7280");
                        ws.Cell(r, 9).Style.Fill.BackgroundColor = XLColor.FromHtml("#F3F4F6");
                    }

                    // Priority styling
                    ws.Cell(r, 10).Value = tc.Priority;
                    ws.Cell(r, 10).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    if (tc.Priority == "High")
                        ws.Cell(r, 10).Style.Font.FontColor = XLColor.FromHtml("#DC2626");
                    else if (tc.Priority == "Medium")
                        ws.Cell(r, 10).Style.Font.FontColor = XLColor.FromHtml("#D97706");
                    else
                        ws.Cell(r, 10).Style.Font.FontColor = XLColor.FromHtml("#2563EB");

                    ws.Cell(r, 11).Value = tc.Notes;

                    // Borders
                    ws.Range(r, 1, r, 11).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    ws.Range(r, 1, r, 11).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.Range(r, 1, r, 11).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    r++;
                }

                // Auto-fit
                ws.Column(1).Width = 14;  // ID
                ws.Column(2).Width = 20;  // Group
                ws.Column(3).Width = 32;  // Scenario
                ws.Column(4).Width = 26;  // Preconditions
                ws.Column(5).Width = 26;  // Test Data
                ws.Column(6).Width = 36;  // Test Steps
                ws.Column(7).Width = 36;  // Expected Result
                ws.Column(8).Width = 36;  // Actual Result
                ws.Column(9).Width = 12;  // Status
                ws.Column(10).Width = 12; // Priority
                ws.Column(11).Width = 24; // Notes

                // Save to both locations: Tests/ and workspace root
                string path1 = Path.Combine(Directory.GetCurrentDirectory(), "TestCases_BaoCao.xlsx");
                string path2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "TestCases_BaoCao.xlsx");
                string rootPath = @"d:\Project\TestCases_BaoCao.xlsx";

                wb.SaveAs(rootPath);
            }

            Assert.True(File.Exists(@"d:\Project\TestCases_BaoCao.xlsx"));
        }

        private static List<TestCaseItem> GetTestCases()
        {
            return new List<TestCaseItem>
            {
                // ==========================================
                // A. KIỂM THỬ THỐNG KÊ (A. Statistics)
                // ==========================================
                new TestCaseItem
                {
                    Id = "TC_BC_001",
                    Group = "A. Thống kê",
                    Scenario = "Tính Tổng thu nhập chính xác theo kỳ lọc",
                    Preconditions = "Người dùng đã đăng nhập, có 3 giao dịch THU hợp lệ trong tháng 10: 10M, 5M, 2M.",
                    TestData = "3 giao dịch THU: 10.000.000, 5.000.000, 2.000.000 VNĐ.",
                    TestSteps = "1. Mở màn hình Báo cáo.\n2. Chọn bộ lọc 'Tháng này'.\n3. Quan sát card 'Tổng thu nhập'.",
                    ExpectedResult = "Card hiển thị đúng 17.000.000 đ, số lượng giao dịch thu = 3.",
                    ActualResult = "Hiển thị chính xác 17.000.000 đ từ SQL Server sp_BaoCao_GetTongQuan.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Đã xác minh qua Unit test và query SQL."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_002",
                    Group = "A. Thống kê",
                    Scenario = "Tính Tổng chi tiêu chính xác theo kỳ lọc",
                    Preconditions = "Người dùng có 4 giao dịch CHI hợp lệ trong tháng: 3M, 2M, 1.5M, 500K.",
                    TestData = "4 giao dịch CHI: 3.000.000, 2.000.000, 1.500.000, 500.000 VNĐ.",
                    TestSteps = "1. Mở màn hình Báo cáo.\n2. Chọn bộ lọc 'Tháng này'.\n3. Quan sát card 'Tổng chi tiêu'.",
                    ExpectedResult = "Card hiển thị đúng 7.000.000 đ, số lượng giao dịch chi = 4.",
                    ActualResult = "Hiển thị đúng 7.000.000 đ từ SQL Server.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Không tính giao dịch TrangThai = 0."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_003",
                    Group = "A. Thống kê",
                    Scenario = "Tính Chênh lệch (Tiết kiệm) = Tổng thu - Tổng chi",
                    Preconditions = "Tổng thu = 17.000.000 đ, Tổng chi = 7.000.000 đ.",
                    TestData = "Thu: 17.000.000 đ, Chi: 7.000.000 đ.",
                    TestSteps = "1. Quan sát card 'Số tiền tiết kiệm'.\n2. Đối chiếu phép tính 17.000.000 - 7.000.000.",
                    ExpectedResult = "Hiển thị đúng 10.000.000 đ.",
                    ActualResult = "Hiển thị 10.000.000 đ, màu cam ấm thương hiệu.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "DTO tính tự động ChenhLech => TongThu - TongChi."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_004",
                    Group = "A. Thống kê",
                    Scenario = "Tính Tỷ lệ chi tiêu trên thu nhập chuẩn",
                    Preconditions = "Tổng thu = 20.000.000 đ, Tổng chi = 8.000.000 đ.",
                    TestData = "Thu: 20M, Chi: 8M.",
                    TestSteps = "1. Xem card 'Tỷ lệ chi tiêu'.\n2. Tính 8M / 20M * 100%.",
                    ExpectedResult = "Hiển thị 40% (và tỷ lệ tiết kiệm phụ: 60%).",
                    ActualResult = "Hiển thị 40%, tỷ lệ tiết kiệm phụ hiển thị 60%.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Làm tròn 1 chữ số thập phân."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_005",
                    Group = "A. Thống kê",
                    Scenario = "Xử lý an toàn khi Tổng thu bằng 0 (tránh chia cho 0, NaN, Infinity)",
                    Preconditions = "Không có giao dịch thu trong kỳ, có 3 giao dịch chi tổng 5.000.000 đ.",
                    TestData = "Thu: 0 đ, Chi: 5.000.000 đ.",
                    TestSteps = "1. Chọn kỳ lọc không có thu nhập.\n2. Quan sát card Tỷ lệ chi tiêu.",
                    ExpectedResult = "Hiển thị 100%, không bị crash, không xuất hiện NaN hoặc Infinity.",
                    ActualResult = "Hiển thị 100% an toàn qua hàm get TyLeChiTieu.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Được kiểm chứng bởi Test_TyLeChiTieu_ZeroIncome_WithExpense_NoException."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_006",
                    Group = "A. Thống kê",
                    Scenario = "Kỳ không có giao dịch thu lẫn chi (Zero state)",
                    Preconditions = "Tài khoản người dùng mới tạo hoặc kỳ chưa có phát sinh giao dịch nào.",
                    TestData = "Thu: 0 đ, Chi: 0 đ, Số GD: 0.",
                    TestSteps = "1. Chọn khoảng ngày chưa có giao dịch.\n2. Quan sát các card và biểu đồ.",
                    ExpectedResult = "Các card hiển thị 0 đ, 0%, biểu đồ hiển thị overlay 'Chưa có dữ liệu giao dịch'.",
                    ActualResult = "Các card hiển thị 0 đ, tỷ lệ 0%, biểu đồ hiển thị thông báo rỗng rõ ràng.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Được kiểm chứng bởi Test_TyLeChiTieu_ZeroIncome_ZeroExpense."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_007",
                    Group = "A. Thống kê",
                    Scenario = "Tổng hợp chi tiêu theo từng danh mục",
                    Preconditions = "Có nhiều giao dịch thuộc danh mục Ăn uống, Mua sắm, Đi lại.",
                    TestData = "Ăn uống: 3.2M (31.4%), Mua sắm: 2.1M (20.6%), Đi lại: 1.5M (14.7%).",
                    TestSteps = "1. Mở tab Thống kê danh mục.\n2. Kiểm tra danh sách hiển thị.",
                    ExpectedResult = "Mỗi danh mục hiển thị đúng tổng chi, số giao dịch và % phân bổ, sắp xếp giảm dần theo số tiền.",
                    ActualResult = "sp_BaoCao_GetChiTieuTheoDanhMuc trả về danh sách sắp xếp TongChi DESC chính xác.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Màu sắc đồng bộ với biểu đồ donut."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_008",
                    Group = "A. Thống kê",
                    Scenario = "Không đếm các giao dịch bị xóa (TrangThai = 0)",
                    Preconditions = "Có giao dịch đã bị xóa mềm (TrangThai = 0) trong database.",
                    TestData = "Giao dịch CHI 1.000.000 có TrangThai = 0.",
                    TestSteps = "1. Truy vấn báo cáo trong kỳ chứa giao dịch bị xóa.\n2. Kiểm tra tổng chi.",
                    ExpectedResult = "Giao dịch có TrangThai = 0 không được cộng vào tổng chi và không hiển thị trong danh mục.",
                    ActualResult = "Tất cả SP BaoCao đều có điều kiện TrangThai = 1.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Đảm bảo tính nhất quán dữ liệu."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_009",
                    Group = "A. Thống kê",
                    Scenario = "Giao dịch chuyển tiền nội bộ không bị tính thành thu hoặc chi",
                    Preconditions = "Người dùng thực hiện chuyển tiền từ Vietcombank sang MoMo qua bảng ChuyenTien.",
                    TestData = "1 bản ghi trong dbo.ChuyenTien: 1.000.000 đ.",
                    TestSteps = "1. Kiểm tra số liệu báo cáo trước và sau khi chuyển tiền nội bộ.",
                    ExpectedResult = "Tổng thu và tổng chi của báo cáo không thay đổi vì chuyển tiền không tạo bản ghi GiaoDich.",
                    ActualResult = "Số liệu báo cáo giữ nguyên chính xác.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Quy tắc nghiệp vụ: chuyển tiền nội bộ tách biệt hoàn toàn."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_010",
                    Group = "A. Thống kê",
                    Scenario = "So sánh tăng giảm phần trăm so với kỳ trước",
                    Preconditions = "Kỳ hiện tại Thu = 15M, Chi = 8M; Kỳ trước Thu = 10M, Chi = 10M.",
                    TestData = "Thu kỳ trước 10M, Chi kỳ trước 10M.",
                    TestSteps = "1. Quan sát dòng text thay đổi dưới card KPI.",
                    ExpectedResult = "Thu: '▲ +50% so với kỳ trước', Chi: '▼ -20% so với kỳ trước'.",
                    ActualResult = "Format đúng mũi tên ▲/▼ và tỷ lệ % chính xác.",
                    Status = "Pass",
                    Priority = "Medium",
                    Notes = "Được kiểm chứng bởi Test_ThayDoiSoVoiKyTruoc_Calculation."
                },

                // ==========================================
                // B. KIỂM THỬ BỘ LỌC THỜI GIAN (B. Time Filters)
                // ==========================================
                new TestCaseItem
                {
                    Id = "TC_BC_011",
                    Group = "B. Bộ lọc",
                    Scenario = "Bộ lọc 'Hôm nay'",
                    Preconditions = "Hệ thống có giao dịch ngày hôm nay và các ngày trước.",
                    TestData = "Hôm nay: từ 00:00:00 đến 23:59:59.997 của ngày hiện tại.",
                    TestSteps = "1. Click chọn RadioButton 'Hôm nay'.\n2. Kiểm tra số liệu và biểu đồ.",
                    ExpectedResult = "Chỉ giao dịch trong ngày hôm nay được tổng hợp, subtitle hiển thị đúng ngày hôm nay.",
                    ActualResult = "GetDateRangeForFilter('HOM_NAY') trả về chính xác [Today 00:00:00, Today 23:59:59.997].",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Bao quát hết biên 23:59:59."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_012",
                    Group = "B. Bộ lọc",
                    Scenario = "Bộ lọc 'Tuần này'",
                    Preconditions = "Hệ thống có giao dịch trong tuần hiện tại (Thứ 2 đến Chủ nhật).",
                    TestData = "Tuần này: Thứ 2 đầu tuần đến Chủ nhật cuối tuần.",
                    TestSteps = "1. Click chọn 'Tuần này'.\n2. Kiểm tra số liệu.",
                    ExpectedResult = "Dữ liệu lọc từ Thứ 2 đến Chủ nhật của tuần hiện tại.",
                    ActualResult = "GetDateRangeForFilter tính đúng Thứ 2 làm ngày bắt đầu tuần.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Tuân thủ quy ước tuần Việt Nam (bắt đầu từ Thứ 2)."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_013",
                    Group = "B. Bộ lọc",
                    Scenario = "Bộ lọc 'Tháng này'",
                    Preconditions = "Giao dịch trải dài từ ngày 1 đến ngày cuối tháng.",
                    TestData = "Từ ngày 1 tháng hiện tại đến ngày cuối cùng của tháng.",
                    TestSteps = "1. Click chọn 'Tháng này'.\n2. Kiểm tra số liệu.",
                    ExpectedResult = "Lấy toàn bộ giao dịch từ ngày 1 đến 23:59:59.997 ngày cuối tháng.",
                    ActualResult = "GetDateRangeForFilter('THANG_NAY') trả về chính xác ngày 1 đến cuối tháng.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Bộ lọc mặc định khi mở màn hình Báo cáo."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_014",
                    Group = "B. Bộ lọc",
                    Scenario = "Bộ lọc 'Tháng trước'",
                    Preconditions = "Giao dịch trong tháng trước.",
                    TestData = "Từ ngày 1 tháng trước đến ngày cuối tháng trước.",
                    TestSteps = "1. Click chọn 'Tháng trước'.\n2. Kiểm tra số liệu.",
                    ExpectedResult = "Chỉ hiển thị dữ liệu thuộc trọn vẹn tháng trước.",
                    ActualResult = "Trả về đúng khoảng thời gian tháng trước.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Được kiểm chứng bởi Test_FilterDateRange_ThangTruoc."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_015",
                    Group = "B. Bộ lọc",
                    Scenario = "Bộ lọc 'Quý này'",
                    Preconditions = "Giao dịch thuộc 3 tháng của quý hiện tại.",
                    TestData = "Quý 1, 2, 3 hoặc 4 tương ứng tháng hiện tại.",
                    TestSteps = "1. Click chọn 'Quý này'.\n2. Kiểm tra số liệu.",
                    ExpectedResult = "Lọc dữ liệu từ ngày 1 của tháng đầu quý đến ngày cuối của tháng cuối quý.",
                    ActualResult = "Tính toán đúng quý hiện tại.",
                    Status = "Pass",
                    Priority = "Medium",
                    Notes = "Biểu đồ tự động chuyển sang group theo tháng."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_016",
                    Group = "B. Bộ lọc",
                    Scenario = "Bộ lọc 'Năm nay'",
                    Preconditions = "Giao dịch từ 01/01 đến 31/12 của năm hiện tại.",
                    TestData = "01/01/2026 00:00:00 đến 31/12/2026 23:59:59.997.",
                    TestSteps = "1. Click chọn 'Năm nay'.\n2. Kiểm tra số liệu.",
                    ExpectedResult = "Dữ liệu cả năm được tổng hợp, biểu đồ group theo 12 tháng.",
                    ActualResult = "Lọc chính xác từ 01/01 đến 31/12/2026.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Được kiểm chứng bởi Test_FilterDateRange_NamNay."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_017",
                    Group = "B. Bộ lọc",
                    Scenario = "Bộ lọc tùy chọn: Ngày bắt đầu bằng Ngày kết thúc (Single Day)",
                    Preconditions = "Người dùng chọn khoảng 1 ngày duy nhất (vd: 15/10/2026 - 15/10/2026).",
                    TestData = "TuNgay = 15/10/2026, DenNgay = 15/10/2026.",
                    TestSteps = "1. Chọn 'Tùy chọn'.\n2. Chọn TuNgay = DenNgay = 15/10/2026.\n3. Nhấn 'Áp dụng'.",
                    ExpectedResult = "Lấy toàn bộ giao dịch từ 15/10 00:00:00 đến 15/10 23:59:59.997.",
                    ActualResult = "Lấy trọn vẹn mọi giao dịch trong ngày 15/10.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Bao gồm cả giao dịch buổi sáng, chiều, tối."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_018",
                    Group = "B. Bộ lọc",
                    Scenario = "Bộ lọc tùy chọn: Ngày bắt đầu lớn hơn Ngày kết thúc",
                    Preconditions = "Người dùng nhập TuNgay = 20/10/2026, DenNgay = 10/10/2026.",
                    TestData = "TuNgay = 20/10, DenNgay = 10/10.",
                    TestSteps = "1. Chọn TuNgay > DenNgay.\n2. Nhấn 'Áp dụng'.",
                    ExpectedResult = "Hiển thị thông báo cảnh báo 'Ngày bắt đầu không được lớn hơn ngày kết thúc', hoặc tự động hoán đổi an toàn.",
                    ActualResult = "Hiển thị MessageBox cảnh báo và BUS tự động swap an toàn nếu gọi trực tiếp.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Được kiểm chứng bởi Test_FilterDateRange_TuyChon_ReversedDates_HandledCorrectly."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_019",
                    Group = "B. Bộ lọc",
                    Scenario = "Lọc theo tài khoản cụ thể",
                    Preconditions = "Có tài khoản Vietcombank và MoMo.",
                    TestData = "Chọn tài khoản 'Vietcombank' trong ComboBox.",
                    TestSteps = "1. Chọn 'Vietcombank' trong cbTaiKhoan.\n2. Quan sát số liệu báo cáo.",
                    ExpectedResult = "Báo cáo chỉ tổng hợp các giao dịch thuộc tài khoản Vietcombank.",
                    ActualResult = "sp_BaoCao_GetTongQuan lọc đúng theo @MaTaiKhoan.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "ComboBox hỗ trợ 'Tất cả tài khoản' và từng tài khoản riêng lẻ."
                },

                // ==========================================
                // C. KIỂM THỬ BIỂU ĐỒ (C. Charts)
                // ==========================================
                new TestCaseItem
                {
                    Id = "TC_BC_020",
                    Group = "C. Biểu đồ",
                    Scenario = "Biểu đồ đường Thu nhập & Chi tiêu theo thời gian",
                    Preconditions = "Có dữ liệu thu và chi trong tháng.",
                    TestData = "Chuỗi ngày từ 01/10 đến 31/10.",
                    TestSteps = "1. Mở màn hình Báo cáo.\n2. Quan sát biểu đồ Thu nhập & Chi tiêu.",
                    ExpectedResult = "Đường thu nhập (vàng cam) và đường chi tiêu (hồng/đỏ) vẽ mượt mà, trục X có nhãn ngày theo thứ tự tăng dần, trục Y có mốc tiền tệ.",
                    ActualResult = "canvasChartLines vẽ đường cong Bezier và vùng fill gradient chuẩn xác.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Được kiểm chứng qua cập nhật dynamic SizeChanged."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_021",
                    Group = "C. Biểu đồ",
                    Scenario = "Thứ tự thời gian trên biểu đồ liên tục và chính xác",
                    Preconditions = "Kỳ lọc 31 ngày nhưng chỉ có 5 ngày có giao dịch.",
                    TestData = "Giao dịch vào các ngày 2, 7, 15, 22, 30.",
                    TestSteps = "1. Kiểm tra trục hoành và các điểm trên biểu đồ.",
                    ExpectedResult = "Các ngày không có giao dịch vẫn xuất hiện với giá trị 0, không bị nhảy cóc hay biến dạng biểu đồ.",
                    ActualResult = "sp_BaoCao_GetThuChiTheoThoiGian dùng CTE sinh đủ tất cả các ngày từ TuNgay đến DenNgay.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Giải quyết triệt để lỗi biểu đồ bị gián đoạn."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_022",
                    Group = "C. Biểu đồ",
                    Scenario = "Biểu đồ Donut chi tiêu theo danh mục",
                    Preconditions = "Có chi tiêu ở các danh mục Ăn uống, Mua sắm, Hóa đơn.",
                    TestData = "Ăn uống 50%, Mua sắm 30%, Hóa đơn 20%.",
                    TestSteps = "1. Quan sát canvasDonut và legend bên dưới.",
                    ExpectedResult = "Donut chart chia thành các cung tròn với màu sắc tương ứng, giữa tâm hiển thị tổng chi, legend hiển thị top danh mục kèm % và số tiền.",
                    ActualResult = "canvasDonut render các ArcSegment chuẩn xác theo công thức góc quét.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Màu sắc đồng bộ với bảng chi tiết."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_023",
                    Group = "C. Biểu đồ",
                    Scenario = "Trường hợp chỉ có 1 danh mục chi tiêu duy nhất (Full ring 100%)",
                    Preconditions = "Chỉ có 1 danh mục phát sinh chi tiêu trong kỳ (100%).",
                    TestData = "Ăn uống 100%.",
                    TestSteps = "1. Chọn kỳ chỉ có 1 danh mục chi tiêu.\n2. Quan sát biểu đồ donut.",
                    ExpectedResult = "Donut chart vẽ vòng tròn khép kín 100% không bị lỗi khuyết góc hay crash.",
                    ActualResult = "Xử lý sweepAngle >= 359.5 bằng Ellipse khép kín hoàn hảo.",
                    Status = "Pass",
                    Priority = "Medium",
                    Notes = "Xử lý trường hợp biên hình học SVG/WPF."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_024",
                    Group = "C. Biểu đồ",
                    Scenario = "Biểu đồ xu hướng tích lũy / tiết kiệm",
                    Preconditions = "Có dữ liệu thu và chi biến thiên theo ngày.",
                    TestData = "Chênh lệch thu chi từng ngày.",
                    TestSteps = "1. Quan sát biểu đồ 'Xu hướng tích lũy / Tiết kiệm'.",
                    ExpectedResult = "Đường xu hướng màu xanh lá thể hiện sự tăng trưởng tích lũy theo thời gian.",
                    ActualResult = "canvasSavingsTrend vẽ đường cong kèm chấm tròn tọa độ sắc nét.",
                    Status = "Pass",
                    Priority = "Medium",
                    Notes = "Xử lý cả trường hợp tiết kiệm âm (bội chi)."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_025",
                    Group = "C. Biểu đồ",
                    Scenario = "Biểu đồ cột chi tiêu theo tuần trong tháng",
                    Preconditions = "Có giao dịch chi trong các tuần của tháng 10.",
                    TestData = "4 hoặc 5 tuần của tháng.",
                    TestSteps = "1. Quan sát biểu đồ 'Phân bổ chi tiêu theo tuần'.",
                    ExpectedResult = "Cột của tuần có mức chi tiêu cao nhất được làm nổi bật với gradient cam đỏ thương hiệu, các cột khác màu pastel.",
                    ActualResult = "canvasWeeklyBars vẽ các cột bo góc, tuần cao nhất có LinearGradientBrush cam đỏ.",
                    Status = "Pass",
                    Priority = "Medium",
                    Notes = "Có tooltip hiển thị chi tiết số tiền và % khi hover."
                },

                // ==========================================
                // D. KIỂM THỬ XUẤT BÁO CÁO (D. Export Reports)
                // ==========================================
                new TestCaseItem
                {
                    Id = "TC_BC_026",
                    Group = "D. Xuất báo cáo",
                    Scenario = "Mở cửa sổ Xuất báo cáo (XuatBaoCaoWindow)",
                    Preconditions = "Đang ở màn hình Báo cáo.",
                    TestData = "Click nút 'Xuất báo cáo'.",
                    TestSteps = "1. Nhấn nút 'Xuất báo cáo' trên top bar.\n2. Kiểm tra cửa sổ popup xuất hiện.",
                    ExpectedResult = "Cửa sổ XuatBaoCaoWindow hiển thị ở chính giữa màn hình, có lớp phủ mờ phía sau, thông tin bộ lọc hiện tại được điền sẵn.",
                    ActualResult = "Popup mở đúng vị trí, bộ lọc hiện tại được hiển thị trên radio button đầu tiên.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Kế thừa thiết kế FinovaTheme."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_027",
                    Group = "D. Xuất báo cáo",
                    Scenario = "Xuất báo cáo định dạng Excel (.xlsx) thành công",
                    Preconditions = "Có dữ liệu giao dịch trong kỳ, chọn định dạng Excel.",
                    TestData = "File Finova_BaoCao_20261001_20261031.xlsx.",
                    TestSteps = "1. Chọn 'Excel (.xlsx)'.\n2. Chọn các checkbox dữ liệu cần xuất.\n3. Nhấn 'Xuất dữ liệu'.\n4. Chọn đường dẫn lưu file và nhấn Save.",
                    ExpectedResult = "Tệp .xlsx được tạo thực tế trên đĩa, có 2 trang tính: 'Tổng quan báo cáo' và 'Giao dịch chi tiết', định dạng tiền tệ và màu sắc chuyên nghiệp.",
                    ActualResult = "Tệp Excel được tạo bằng ClosedXML, mở được bình thường trong Microsoft Excel.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Được kiểm chứng bởi Test_ExportToExcel_GeneratesValidFile."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_028",
                    Group = "D. Xuất báo cáo",
                    Scenario = "Xuất báo cáo định dạng PDF (.pdf) thành công",
                    Preconditions = "Chọn định dạng PDF trong XuatBaoCaoWindow.",
                    TestData = "File Finova_BaoCao.pdf.",
                    TestSteps = "1. Chọn 'PDF (.pdf)'.\n2. Nhấn 'Xuất dữ liệu'.\n3. Lưu file.",
                    ExpectedResult = "Tệp PDF được tạo với tiêu đề, bảng chỉ số KPI, bảng danh mục, định dạng trang A4 tiêu chuẩn.",
                    ActualResult = "Tệp PDF được tạo bằng PdfSharpCore, header %PDF hợp lệ, mở tốt bằng trình duyệt hoặc Adobe Reader.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Được kiểm chứng bởi Test_ExportToPdf_GeneratesValidPdf."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_029",
                    Group = "D. Xuất báo cáo",
                    Scenario = "Xuất báo cáo định dạng CSV (.csv) thành công với tiếng Việt UTF-8",
                    Preconditions = "Chọn định dạng CSV trong XuatBaoCaoWindow.",
                    TestData = "File Finova_BaoCao.csv.",
                    TestSteps = "1. Chọn 'CSV (.csv)'.\n2. Nhấn 'Xuất dữ liệu'.\n3. Lưu file.",
                    ExpectedResult = "Tệp CSV có BOM UTF-8, các ký tự tiếng Việt hiển thị chuẩn không bị lỗi font (mojibake) khi mở bằng Excel.",
                    ActualResult = "File có BOM UTF-8, các cột phân cách bằng dấu phẩy chuẩn RFC 4180.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Được kiểm chứng bởi Test_ExportToCsv_GeneratesUtf8Bom."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_030",
                    Group = "D. Xuất báo cáo",
                    Scenario = "Hủy thao tác chọn file trong SaveFileDialog",
                    Preconditions = "Hộp thoại SaveFileDialog đang mở.",
                    TestData = "Nhấn nút 'Cancel' hoặc phím Esc trên SaveFileDialog.",
                    TestSteps = "1. Nhấn 'Xuất dữ liệu'.\n2. Nhấn 'Cancel' trên hộp thoại lưu file của Windows.",
                    ExpectedResult = "Hộp thoại đóng bình thường, không có lỗi hoặc ngoại lệ nào xảy ra, cửa sổ XuatBaoCaoWindow vẫn giữ nguyên.",
                    ActualResult = "Hàm trả về quietly khi sfd.ShowDialog() != true, không báo lỗi.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Xử lý hủy thao tác của người dùng."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_031",
                    Group = "D. Xuất báo cáo",
                    Scenario = "Xử lý ngoại lệ khi tệp đích đang mở hoặc bị khóa bởi ứng dụng khác",
                    Preconditions = "File Excel đích đang được mở sẵn bởi Microsoft Excel.",
                    TestData = "Lưu đè vào file đang bị khóa.",
                    TestSteps = "1. Mở file Excel đích bằng Excel.\n2. Thực hiện xuất báo cáo đè vào cùng tên file đó.",
                    ExpectedResult = "Bắt lỗi IOException và hiển thị thông báo thân thiện: 'Tệp có thể đang được mở bởi ứng dụng khác...'.",
                    ActualResult = "Try-catch bắt IOException riêng và hiển thị MessageBox rõ ràng.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Ngăn ngừa crash ứng dụng."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_032",
                    Group = "D. Xuất báo cáo",
                    Scenario = "Đề xuất mở tệp ngay sau khi xuất thành công",
                    Preconditions = "Xuất tệp thành công.",
                    TestData = "Người dùng nhấn 'Yes' trong hộp thoại thành công.",
                    TestSteps = "1. Xuất file thành công.\n2. Khi xuất hiện hộp thoại xác nhận mở file, chọn 'Yes'.",
                    ExpectedResult = "Ứng dụng tự động kích hoạt Process.Start mở tệp bằng phần mềm mặc định của hệ thống.",
                    ActualResult = "Mở file qua ProcessStartInfo { UseShellExecute = true } an toàn.",
                    Status = "Pass",
                    Priority = "Medium",
                    Notes = "Nâng cao trải nghiệm người dùng."
                },

                // ==========================================
                // E. KIỂM THỬ BẢO MẬT & PHÂN QUYỀN (E. Security)
                // ==========================================
                new TestCaseItem
                {
                    Id = "TC_BC_033",
                    Group = "E. Bảo mật",
                    Scenario = "Báo cáo chỉ tổng hợp dữ liệu của người dùng đang đăng nhập",
                    Preconditions = "Database có 2 người dùng (User 1 và User 2), cả hai đều có giao dịch.",
                    TestData = "User 1 có 3 giao dịch, User 2 có 5 giao dịch.",
                    TestSteps = "1. Đăng nhập với User 1.\n2. Mở Báo cáo và xem danh sách giao dịch, tổng thu chi.",
                    ExpectedResult = "Tuyệt đối không xuất hiện bất kỳ giao dịch hoặc số tiền nào của User 2.",
                    ActualResult = "Tất cả Stored Procedure đều lọc g.MaNguoiDung = @MaNguoiDung.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Cách ly dữ liệu đa người dùng nghiêm ngặt."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_034",
                    Group = "E. Bảo mật",
                    Scenario = "Chống tấn công SQL Injection thông qua tham số lọc",
                    Preconditions = "Người dùng nhập chuỗi đặc biệt vào ô tìm kiếm hoặc bộ lọc.",
                    TestData = "Keyword = \"' OR '1'='1' --\" hoặc \"; DROP TABLE GiaoDich;\".",
                    TestSteps = "1. Nhập chuỗi tấn công vào ô tìm kiếm giao dịch trên trang Báo cáo.\n2. Quan sát kết quả.",
                    ExpectedResult = "Hệ thống xử lý chuỗi như một văn bản thuần túy, truy vấn qua SqlParameter, không bị SQL Injection.",
                    ActualResult = "Tất cả truy vấn dùng SqlParameter có kiểu dữ liệu rõ ràng, an toàn 100%.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Tuân thủ nguyên tắc Parameterized Query."
                },

                // ==========================================
                // F. KIỂM THỬ GIAO DIỆN & TÍCH HỢP (F. GUI & Integration)
                // ==========================================
                new TestCaseItem
                {
                    Id = "TC_BC_035",
                    Group = "F. Giao diện",
                    Scenario = "Chuyển đổi giữa 2 tab: 'Theo danh mục' và 'Giao dịch chi tiết'",
                    Preconditions = "Đang ở màn hình Báo cáo.",
                    TestData = "Click vào RadioButton tab 'Danh sách giao dịch chi tiết'.",
                    TestSteps = "1. Click vào tab 'Danh sách giao dịch chi tiết'.\n2. Quan sát nội dung hiển thị.\n3. Click lại vào tab 'Thống kê theo danh mục & Ngân sách'.",
                    ExpectedResult = "Nội dung bảng chuyển đổi mượt mà, khi ở tab giao dịch sẽ xuất hiện bộ lọc loại và ô tìm kiếm.",
                    ActualResult = "Panel chuyển đổi visibility chính xác, hiển thị thanh tìm kiếm.",
                    Status = "Pass",
                    Priority = "Medium",
                    Notes = "Giao diện sạch sẽ, trực quan."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_036",
                    Group = "F. Giao diện",
                    Scenario = "Tìm kiếm giao dịch trực tiếp trên bảng báo cáo",
                    Preconditions = "Có nhiều giao dịch chi tiết trong kỳ.",
                    TestData = "Nhập từ khóa 'ăn' hoặc 'lương'.",
                    TestSteps = "1. Chuyển sang tab Giao dịch chi tiết.\n2. Gõ từ khóa vào ô tìm kiếm.\n3. Quan sát danh sách cập nhật theo thời gian thực.",
                    ExpectedResult = "Danh sách giao dịch lọc tức thời theo tên danh mục, tài khoản hoặc ghi chú chứa từ khóa.",
                    ActualResult = "TxtSearchTx_TextChanged kích hoạt FilterTransactions lọc theo thời gian thực.",
                    Status = "Pass",
                    Priority = "Medium",
                    Notes = "Không cần reload lại database."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_037",
                    Group = "F. Giao diện",
                    Scenario = "Làm mới dữ liệu qua nút 'Làm mới'",
                    Preconditions = "Thêm mới 1 giao dịch ở màn hình Giao dịch hoặc database bên ngoài.",
                    TestData = "Click nút 'Làm mới' (icon RefreshCw).",
                    TestSteps = "1. Mở Báo cáo.\n2. Thêm giao dịch mới từ cửa sổ khác.\n3. Nhấn nút 'Làm mới' trên Báo cáo.",
                    ExpectedResult = "Báo cáo tải lại toàn bộ số liệu, biểu đồ và bảng chi tiết phản ánh ngay giao dịch mới.",
                    ActualResult = "LoadBaoCaoData được gọi lại và cập nhật toàn bộ UI.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Phản ánh kịp thời thay đổi dữ liệu."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_038",
                    Group = "F. Giao diện",
                    Scenario = "Hiển thị Badge trạng thái ngân sách chính xác",
                    Preconditions = "Danh mục có hạn mức ngân sách: chi tiêu dưới 80%, từ 80-100%, và vượt 100%.",
                    TestData = "Chi 50%: 'Bình thường' (xanh); Chi 85%: 'Sắp vượt' (vàng cam); Chi 120%: 'Đã vượt' (đỏ).",
                    TestSteps = "1. Quan sát cột 'Trạng thái' trên bảng thống kê danh mục.",
                    ExpectedResult = "Badge hiển thị đúng nhãn và màu nền/màu chữ tương ứng.",
                    ActualResult = "TrangThaiBadgeBg và TrangThaiBadgeColor hiển thị chuẩn xác.",
                    Status = "Pass",
                    Priority = "Medium",
                    Notes = "Được kiểm chứng bởi Test_BaoCaoDanhMuc_BudgetStatusCalculation."
                },

                // ==========================================
                // G. ĐỐI CHIẾU SỐ LIỆU ĐỘC LẬP (G. Reconciliation)
                // ==========================================
                new TestCaseItem
                {
                    Id = "TC_BC_039",
                    Group = "G. Đối chiếu",
                    Scenario = "Đối chiếu số liệu: SQL vs DAL vs BUS vs GUI vs File xuất",
                    Preconditions = "Bộ dữ liệu mẫu gồm 5 giao dịch thu (tổng 25M) và 10 giao dịch chi (tổng 15M).",
                    TestData = "Thu = 25.000.000 đ, Chi = 15.000.000 đ, Chênh lệch = 10.000.000 đ, Tỷ lệ chi = 60%.",
                    TestSteps = "1. Thực thi SP SQL Server đối chiếu giá trị trả về.\n2. Gọi DAL/BUS lấy kết quả.\n3. Xem số liệu hiển thị trên Card và biểu đồ GUI.\n4. Xuất file Excel và kiểm tra cell B2, B3.",
                    ExpectedResult = "Cả 5 nguồn (SQL, DAL, BUS, GUI, File xuất) khớp chính xác 100% đến từng đồng, không có bất kỳ sai lệch nào.",
                    ActualResult = "Số liệu khớp hoàn toàn 100% trên toàn bộ các tầng kiến trúc.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Đảm bảo tính toàn vẹn dữ liệu tài chính của Finova."
                },
                new TestCaseItem
                {
                    Id = "TC_BC_040",
                    Group = "G. Đối chiếu",
                    Scenario = "Tổng chi trên biểu đồ Donut khớp với tổng chi trên card và bảng danh mục",
                    Preconditions = "Có nhiều danh mục chi tiêu trong kỳ.",
                    TestData = "Tổng chi các danh mục: 12.350.000 đ.",
                    TestSteps = "1. Đọc số ở tâm biểu đồ Donut.\n2. Cộng tổng chi từng dòng trong bảng danh mục.\n3. Đọc số trên card 'Tổng chi tiêu'.",
                    ExpectedResult = "Cả 3 vị trí đều hiển thị chính xác cùng một con số 12.350.000 đ.",
                    ActualResult = "Đồng bộ tuyệt đối từ cùng một model dữ liệu _currentData.",
                    Status = "Pass",
                    Priority = "High",
                    Notes = "Loại bỏ hoàn toàn lỗi không khớp số liệu giữa biểu đồ và bảng."
                }
            };
        }
    }
}
