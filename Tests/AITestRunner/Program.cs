using System;
using BUS.Services.AI;

namespace Tests.AITestRunner
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length > 0 && (args[0] == "--db-check" || args[0] == "-d"))
            {
                DatabaseMigrationHelper.CheckAndFixGiaoDichProcedures();
                return;
            }

            Console.WriteLine("=== BẮT ĐẦU CHẠY BỘ KIỂM THỬ ĐÁNH GIÁ CHẤT LƯỢNG FINOVA AI ===");
            string excelPath = @"d:\Project\TestCases_AI.xlsx";
            string generatedPath = AIEvaluationTestSuite.RunTestsAndExportExcel(excelPath);
            Console.WriteLine($"[THÀNH CÔNG] Đã xuất file báo cáo kiểm thử tại: {generatedPath}");

            var testCases = AIEvaluationTestSuite.GetStandardTestCases();
            Console.WriteLine($"Tổng số test cases đã đánh giá: {testCases.Count}");
            foreach (var tc in testCases)
            {
                Console.WriteLine($"[{tc.TrangThai}] {tc.Id}: {tc.TieuDe} -> {tc.KetQuaThucTe}");
            }
            // Chạy bộ kiểm thử định dạng tiền tệ tự động cho toàn bộ Finova
            CurrencyFormattingTestSuite.RunAllTests();

            // Chạy bộ kiểm thử toàn diện toàn bộ Finova và xuất Excel
            FinovaComprehensiveTestSuite.RunAll();

            // Chạy bộ kiểm thử toàn diện chuyên sâu cho module Ngân sách (18 trường hợp biên)
            NganSachComprehensiveTestSuite.RunAll();

            // Chạy bộ kiểm thử refactor module Danh mục (loại bỏ trường Thu/Chi, chỉ giữ Cố định/Khác)
            DanhMucTestSuite.RunAllTests();

            // Chạy bộ kiểm thử toàn diện chuyên sâu cho module Giao dịch (18 trường hợp biên)
            GiaoDichComprehensiveTestSuite.RunAll();

            Console.WriteLine("=== HOÀN TẤT TOÀN DIỆN TẤT CẢ BỘ KIỂM THỬ ===");
        }
    }
}
