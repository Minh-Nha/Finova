using System;
using BUS.Services.AI;

namespace Tests.AITestRunner
{
    class Program
    {
        static void Main(string[] args)
        {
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

            Console.WriteLine("=== HOÀN TẤT KIỂM THỬ ===");
        }
    }
}
