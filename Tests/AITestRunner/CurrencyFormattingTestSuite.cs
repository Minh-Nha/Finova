using System;
using System.Threading;
using System.Windows.Controls;
using GUI.Helpers;

namespace Tests.AITestRunner
{
    public static class CurrencyFormattingTestSuite
    {
        public static void RunAllTests()
        {
            Console.WriteLine("\n=======================================================");
            Console.WriteLine(" BẮT ĐẦU CHẠY KIỂM THỬ ĐỊNH DẠNG TIỀN TỆ FINOVA");
            Console.WriteLine("=======================================================");

            int passed = 0;
            int total = 0;

            void AssertTest(string testName, bool condition, string detail = "")
            {
                total++;
                if (condition)
                {
                    passed++;
                    Console.WriteLine($"[PASS] {testName} {(string.IsNullOrEmpty(detail) ? "" : "-> " + detail)}");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[FAIL] {testName} {(string.IsNullOrEmpty(detail) ? "" : "-> " + detail)}");
                    Console.ResetColor();
                }
            }

            // Test Case 1: Định dạng số 1000 -> "1,000 đ"
            string f1000 = CurrencyInputHelper.Format(1000m);
            AssertTest("TC01: Format 1,000", f1000 == "1,000 đ", $"Thực tế: {f1000}");

            // Test Case 2: Định dạng số 1000000 -> "1,000,000 đ"
            string f1m = CurrencyInputHelper.Format(1000000m);
            AssertTest("TC02: Format 1,000,000", f1m == "1,000,000 đ", $"Thực tế: {f1m}");

            // Test Case 3: Định dạng số 25000000 -> "25,000,000 đ"
            string f25m = CurrencyInputHelper.Format(25000000m);
            AssertTest("TC03: Format 25,000,000", f25m == "25,000,000 đ", $"Thực tế: {f25m}");

            // Test Case 4: Định dạng số 1500000 -> "1,500,000 đ"
            string f15m = CurrencyInputHelper.Format(1500000m);
            AssertTest("TC04: Format 1,500,000", f15m == "1,500,000 đ", $"Thực tế: {f15m}");

            // Test Case 5: Parse chuỗi có "đ" và dấu phẩy
            bool p1 = CurrencyInputHelper.TryParse("1,000 đ", out decimal v1);
            AssertTest("TC05: Parse '1,000 đ'", p1 && v1 == 1000m, $"Giá trị: {v1}");

            // Test Case 6: Parse chuỗi "1,000,000 đ"
            bool p2 = CurrencyInputHelper.TryParse("1,000,000 đ", out decimal v2);
            AssertTest("TC06: Parse '1,000,000 đ'", p2 && v2 == 1000000m, $"Giá trị: {v2}");

            // Test Case 7: Parse chuỗi dán không định dạng "25000000"
            bool p3 = CurrencyInputHelper.TryParse("25000000", out decimal v3);
            AssertTest("TC07: Parse '25000000'", p3 && v3 == 25000000m, $"Giá trị: {v3}");

            // Test Case 8: Parse chuỗi có dấu chấm phân cách từ nguồn khác "1.000.000 đ"
            bool p4 = CurrencyInputHelper.TryParse("1.000.000 đ", out decimal v4);
            AssertTest("TC08: Parse '1.000.000 đ'", p4 && v4 == 1000000m, $"Giá trị: {v4}");

            // Test Case 9: Parse chuỗi rỗng -> false
            bool pEmpty = CurrencyInputHelper.TryParse("", out decimal vEmpty);
            AssertTest("TC09: Parse chuỗi rỗng", !pEmpty && vEmpty == 0m, $"Kết quả: {pEmpty}");

            // Test Case 10: Parse chuỗi ký tự không hợp lệ -> false
            bool pInvalid = CurrencyInputHelper.TryParse("abcxyz", out decimal vInvalid);
            AssertTest("TC10: Parse ký tự không hợp lệ", !pInvalid && vInvalid == 0m, $"Kết quả: {pInvalid}");

            // Test Case 11: ValidatePositiveNumber với chuỗi tiền tệ "1,000,000 đ"
            bool valPos = InputValidationHelper.ValidatePositiveNumber("1,000,000 đ", "Số tiền", out decimal valPosNum, out string errPos);
            AssertTest("TC11: ValidatePositiveNumber '1,000,000 đ'", valPos && valPosNum == 1000000m, $"Err: '{errPos}'");

            // Test Case 12: ValidatePositiveNumber với 0 đ -> Phải báo lỗi không hợp lệ
            bool valZero = InputValidationHelper.ValidatePositiveNumber("0 đ", "Số tiền", out decimal _, out string errZero);
            AssertTest("TC12: ValidatePositiveNumber '0 đ' (phải fail)", !valZero && !string.IsNullOrEmpty(errZero), $"Err: '{errZero}'");

            // Test Case 13: ValidateNonNegativeNumber với 0 đ -> Hợp lệ (số dư ban đầu = 0)
            bool valNonNeg = InputValidationHelper.ValidateNonNegativeNumber("0 đ", "Số dư", out decimal valNonNegNum, out string errNonNeg);
            AssertTest("TC13: ValidateNonNegativeNumber '0 đ'", valNonNeg && valNonNegNum == 0m, $"Err: '{errNonNeg}'");

            // Test Case 14: ValidateNonNegativeNumber với số âm -> Phải báo lỗi
            bool valNeg = InputValidationHelper.ValidateNonNegativeNumber("-50,000 đ", "Số dư", out decimal _, out string errNeg);
            AssertTest("TC14: ValidateNonNegativeNumber '-50,000 đ' (phải fail)", !valNeg && !string.IsNullOrEmpty(errNeg), $"Err: '{errNeg}'");

            // Test Case 15-20: Kiểm thử tương tác trực tiếp trên STA Thread của WPF TextBox
            var thread = new Thread(() =>
            {
                var tb = new TextBox();
                CurrencyInputHelper.Attach(tb);

                // TC15: Gõ "1000" vào TextBox -> tự format thành "1,000 đ"
                tb.Text = "1000";
                AssertTest("TC15: TextBox.Text = '1000' -> '1,000 đ'", tb.Text == "1,000 đ", $"Thực tế: {tb.Text}");

                // TC16: Gõ "1000000" vào TextBox -> tự format thành "1,000,000 đ"
                tb.Text = "1000000";
                AssertTest("TC16: TextBox.Text = '1000000' -> '1,000,000 đ'", tb.Text == "1,000,000 đ", $"Thực tế: {tb.Text}");

                // TC17: Lấy giá trị số thuần qua GetCurrencyValue()
                decimal extracted = tb.GetCurrencyValue();
                AssertTest("TC17: tb.GetCurrencyValue()", extracted == 1000000m, $"Thực tế: {extracted}");

                // TC18: Gán giá trị số thuần qua SetCurrencyValue(25000000)
                tb.SetCurrencyValue(25000000m);
                AssertTest("TC18: tb.SetCurrencyValue(25000000)", tb.Text == "25,000,000 đ", $"Thực tế: {tb.Text}");

                // TC19: Xóa hết nội dung -> chuỗi rỗng
                tb.Text = "";
                AssertTest("TC19: Xóa hết nội dung tb.Text = ''", tb.Text == "", $"Thực tế: '{tb.Text}'");

                // TC20: Kiểm tra vị trí con trỏ không bao giờ vượt qua hậu tố " đ"
                tb.Text = "5000";
                int caretLimit = tb.Text.Length - 2; // trước " đ"
                AssertTest("TC20: Con trỏ nằm trước hậu tố ' đ'", tb.CaretIndex <= caretLimit, $"Caret: {tb.CaretIndex}, Giới hạn: {caretLimit}");
            });

            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            Console.WriteLine("-------------------------------------------------------");
            Console.WriteLine($"KẾT QUẢ: ĐÃ VƯỢT QUA {passed} / {total} TEST CASES ({(passed == total ? "100% THÀNH CÔNG" : "CÓ TEST THẤT BẠI")})");
            Console.WriteLine("=======================================================\n");
        }
    }
}
