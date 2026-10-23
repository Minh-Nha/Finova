using System;
using System.Collections.Generic;
using System.Reflection;
using BUS;
using DTO;

namespace Tests.AITestRunner
{
    /// <summary>
    /// Bộ kiểm thử xác minh loại bỏ trường Loai (THU/CHI) khỏi DanhMuc
    /// và xác thực chỉ phân loại nhóm danh mục bằng NhomDanhMuc (CO_DINH / KHAC).
    /// </summary>
    public static class DanhMucTestSuite
    {
        public static void RunAllTests()
        {
            Console.WriteLine("================================================================================");
            Console.WriteLine(" BẮT ĐẦU KIỂM THỬ: REFACTOR DANH MỤC - LOẠI BỎ TRƯỜNG THU/CHI (CHỈ GIỮ CO_DINH/KHAC)");
            Console.WriteLine("================================================================================");

            int passed = 0;
            int failed = 0;

            // 1. Kiểm tra Schema DTO: DanhMucDTO không còn thuộc tính Loai, IsThu, IsChi
            RunTest("TC-DM-001: Xác minh DanhMucDTO không còn property 'Loai'", () =>
            {
                PropertyInfo? prop = typeof(DanhMucDTO).GetProperty("Loai");
                if (prop != null) throw new Exception("Thuộc tính 'Loai' vẫn còn tồn tại trong DanhMucDTO!");
            }, ref passed, ref failed);

            RunTest("TC-DM-002: Xác minh DanhMucDTO không còn property 'IsThu' và 'IsChi'", () =>
            {
                PropertyInfo? propThu = typeof(DanhMucDTO).GetProperty("IsThu");
                PropertyInfo? propChi = typeof(DanhMucDTO).GetProperty("IsChi");
                if (propThu != null || propChi != null) 
                    throw new Exception("Thuộc tính 'IsThu' hoặc 'IsChi' vẫn còn tồn tại trong DanhMucDTO!");
            }, ref passed, ref failed);

            RunTest("TC-DM-003: Xác minh DanhMucDTO có property 'NhomDanhMuc' và 'IsCoDinh'", () =>
            {
                PropertyInfo? propNhom = typeof(DanhMucDTO).GetProperty("NhomDanhMuc");
                PropertyInfo? propCoDinh = typeof(DanhMucDTO).GetProperty("IsCoDinh");
                if (propNhom == null || propCoDinh == null)
                    throw new Exception("Thiếu thuộc tính 'NhomDanhMuc' hoặc 'IsCoDinh' trong DanhMucDTO!");
            }, ref passed, ref failed);

            // 2. Kiểm tra tính toán IsCoDinh
            RunTest("TC-DM-004: Xác minh logic IsCoDinh của DanhMucDTO", () =>
            {
                var d1 = new DanhMucDTO { NhomDanhMuc = "CO_DINH" };
                var d2 = new DanhMucDTO { NhomDanhMuc = "KHAC" };
                var d3 = new DanhMucDTO { NhomDanhMuc = "co_dinh" };
                if (!d1.IsCoDinh) throw new Exception("IsCoDinh phải là true khi NhomDanhMuc = 'CO_DINH'");
                if (d2.IsCoDinh) throw new Exception("IsCoDinh phải là false khi NhomDanhMuc = 'KHAC'");
                if (!d3.IsCoDinh) throw new Exception("IsCoDinh phải phân biệt không phân biệt hoa thường với 'co_dinh'");
            }, ref passed, ref failed);

            // 3. Kiểm tra Validation BUS: Không cho phép NhomDanhMuc không hợp lệ
            RunTest("TC-DM-005: BUS từ chối NhomDanhMuc không thuộc CO_DINH hoặc KHAC", () =>
            {
                var bus = new DanhMucBUS();
                var dto = new DanhMucDTO
                {
                    MaNguoiDung = 1,
                    TenDanhMuc = "Danh mục thử nghiệm",
                    NhomDanhMuc = "BAT_KY_KHAC"
                };
                bool ok = bus.Insert(dto, out string err);
                if (ok || !err.Contains("CO_DINH") && !err.Contains("KHAC"))
                    throw new Exception("BUS phải chặn NhomDanhMuc không hợp lệ. Lỗi nhận được: " + err);
            }, ref passed, ref failed);

            // 4. Kiểm tra Validation BUS: Tên rỗng
            RunTest("TC-DM-006: BUS từ chối Tên danh mục rỗng", () =>
            {
                var bus = new DanhMucBUS();
                var dto = new DanhMucDTO
                {
                    MaNguoiDung = 1,
                    TenDanhMuc = "   ",
                    NhomDanhMuc = "CO_DINH"
                };
                bool ok = bus.Insert(dto, out string err);
                if (ok || !err.Contains("Tên danh mục không được để trống"))
                    throw new Exception("BUS phải chặn tên danh mục rỗng. Lỗi nhận được: " + err);
            }, ref passed, ref failed);

            // 5. Kiểm tra Validation BUS: Tên vượt quá 100 ký tự
            RunTest("TC-DM-007: BUS từ chối Tên danh mục vượt quá 100 ký tự", () =>
            {
                var bus = new DanhMucBUS();
                var dto = new DanhMucDTO
                {
                    MaNguoiDung = 1,
                    TenDanhMuc = new string('A', 101),
                    NhomDanhMuc = "KHAC"
                };
                bool ok = bus.Insert(dto, out string err);
                if (ok || !err.Contains("100"))
                    throw new Exception("BUS phải chặn tên danh mục > 100 ký tự. Lỗi nhận được: " + err);
            }, ref passed, ref failed);

            // 6. Kiểm tra Validation BUS: Không còn yêu cầu trường Loai
            RunTest("TC-DM-008: BUS chấp nhận dữ liệu danh mục chỉ có NhomDanhMuc hợp lệ (không cần Loai)", () =>
            {
                var bus = new DanhMucBUS();
                var dto = new DanhMucDTO
                {
                    MaNguoiDung = 1,
                    TenDanhMuc = "Học phí đại học",
                    NhomDanhMuc = "CO_DINH",
                    BieuTuong = "graduation-cap"
                };
                // Method signature và internal validation không còn check dto.Loai
                // Gọi Insert: nếu DB offline sẽ ném lỗi kết nối SQL chứ không fail validation logic
                bool ok = bus.Insert(dto, out string err);
                if (!ok && (err.Contains("THU") || err.Contains("CHI") || err.Contains("Loại giao dịch")))
                {
                    throw new Exception("BUS vẫn còn kiểm tra ràng buộc Loai THU/CHI: " + err);
                }
            }, ref passed, ref failed);

            // 7. Kiểm tra method signatures của DanhMucBUS
            RunTest("TC-DM-009: Xác minh chữ ký phương thức GetByUser và GetList không yêu cầu tham số 'loai'", () =>
            {
                MethodInfo? getByUser = typeof(DanhMucBUS).GetMethod("GetByUser", new[] { typeof(int), typeof(string) });
                MethodInfo? getList = typeof(DanhMucBUS).GetMethod("GetList", new[] { typeof(int), typeof(string), typeof(bool?), typeof(string), typeof(string) });

                if (getByUser == null)
                    throw new Exception("Chữ ký GetByUser(int, string? nhomDanhMuc = null) không khớp!");
                if (getList == null)
                    throw new Exception("Chữ ký GetList(int, string?, bool?, string?, string?) không khớp!");

                ParameterInfo[] p = getList.GetParameters();
                if (p[1].Name != "nhomDanhMuc")
                    throw new Exception($"Tham số thứ 2 của GetList phải là 'nhomDanhMuc', hiện tại là: '{p[1].Name}'");
            }, ref passed, ref failed);

            // 8. Kiểm tra Icon Fallback
            RunTest("TC-DM-010: Biểu tượng mặc định (Icon Fallback) hoạt động chuẩn xác", () =>
            {
                var dHouse = new DanhMucDTO { TenDanhMuc = "Tiền nhà trọ", BieuTuong = "house", NhomDanhMuc = "CO_DINH" };
                var dFood = new DanhMucDTO { TenDanhMuc = "Ăn uống hàng ngày", BieuTuong = "utensils", NhomDanhMuc = "KHAC" };
                var dSalary = new DanhMucDTO { TenDanhMuc = "Lương công ty", BieuTuong = "luong", NhomDanhMuc = "KHAC" };

                if (dHouse.BieuTuongIcon != "🏠") throw new Exception($"Icon tiền nhà sai: {dHouse.BieuTuongIcon}");
                if (dFood.BieuTuongIcon != "🍜") throw new Exception($"Icon ăn uống sai: {dFood.BieuTuongIcon}");
                if (dSalary.BieuTuongIcon != "💼") throw new Exception($"Icon lương sai: {dSalary.BieuTuongIcon}");
            }, ref passed, ref failed);

            // 9. Kiểm tra tính độc lập giữa GiaoDich.LoaiGiaoDich và DanhMuc
            RunTest("TC-DM-011: Giao dịch THU và CHI có thể sử dụng cùng một danh mục độc lập", () =>
            {
                var cat = new DanhMucDTO { MaDanhMuc = 10, TenDanhMuc = "Quà tặng", NhomDanhMuc = "KHAC" };
                var gdThu = new GiaoDichDTO { MaDanhMuc = cat.MaDanhMuc, SoTien = 1000000m, LoaiGiaoDich = "THU", NoiDung = "Nhận quà mừng" };
                var gdChi = new GiaoDichDTO { MaDanhMuc = cat.MaDanhMuc, SoTien = 500000m, LoaiGiaoDich = "CHI", NoiDung = "Tặng quà sinh nhật" };

                if (gdThu.MaDanhMuc != gdChi.MaDanhMuc) throw new Exception("Không dùng chung được danh mục!");
                if (gdThu.LoaiGiaoDich != "THU" || gdChi.LoaiGiaoDich != "CHI") throw new Exception("Loại giao dịch bị sai lệch!");
            }, ref passed, ref failed);

            // 10. Kiểm tra chuẩn hóa tên icon Lucide (utensils, shopping-bag, house, coffee)
            RunTest("TC-DM-012: Chuẩn hóa biểu tượng từ tên icon Lucide (utensils, shopping-bag, house, coffee)", () =>
            {
                if (DanhMucIconHelper.ResolveIcon("utensils", "Ăn uống") != "🍜") throw new Exception("utensils không ra 🍜");
                if (DanhMucIconHelper.ResolveIcon("shopping-bag", "Mua sắm") != "🛍️") throw new Exception("shopping-bag không ra 🛍️");
                if (DanhMucIconHelper.ResolveIcon("house", "Tiền nhà") != "🏠") throw new Exception("house không ra 🏠");
                if (DanhMucIconHelper.ResolveIcon("coffee", "Cà phê") != "☕") throw new Exception("coffee không ra ☕");
                // Case-insensitive
                if (DanhMucIconHelper.ResolveIcon("UTENSILS", "") != "🍜") throw new Exception("UTENSILS hoa không ra 🍜");
                if (DanhMucIconHelper.ResolveIcon(" Shopping-Bag ", "") != "🛍️") throw new Exception("Shopping-Bag hoa/khoảng trắng không ra 🛍️");
            }, ref passed, ref failed);

            // 11. Kiểm tra fallback và binding trên BaoCaoDanhMucDTO, NganSachDTO, NganSachCategoryBreakdownDTO
            RunTest("TC-DM-013: Xử lý fallback cho null, rỗng, icon không hỗ trợ trong BaoCao và NganSach DTO", () =>
            {
                // Fallback khi null/rỗng
                if (DanhMucIconHelper.ResolveIcon(null, null, "🏷️") != "🏷️") throw new Exception("Null không ra fallback 🏷️");
                if (DanhMucIconHelper.ResolveIcon("", "", "🎯") != "🎯") throw new Exception("Rỗng không ra fallback 🎯");
                
                // Icon không được hỗ trợ -> ra fallback, không hiển thị tên icon gốc
                string unsupported = DanhMucIconHelper.ResolveIcon("unknown_icon_xyz", "Tên tùy ý", "🏷️");
                if (unsupported == "unknown_icon_xyz") throw new Exception("Icon không hỗ trợ bị trả về nguyên chuỗi!");
                if (unsupported != "🏷️") throw new Exception("Icon không hỗ trợ không trả về fallback hợp lý!");

                // BaoCaoDanhMucDTO
                var bc = new BaoCaoDanhMucDTO { TenDanhMuc = "Ăn uống", BieuTuong = "utensils" };
                if (bc.BieuTuongIcon != "🍜") throw new Exception($"BaoCaoDanhMucDTO.BieuTuongIcon sai: {bc.BieuTuongIcon}");

                // NganSachDTO
                var ns = new NganSachDTO { TenDanhMuc = "Mua sắm", BieuTuong = "shopping-bag" };
                if (ns.BieuTuongIcon != "🛍️") throw new Exception($"NganSachDTO.BieuTuongIcon sai: {ns.BieuTuongIcon}");

                // NganSachCategoryBreakdownDTO
                var bk = new NganSachCategoryBreakdownDTO { TenDanhMuc = "Cà phê", BieuTuong = "coffee" };
                if (bk.BieuTuongIcon != "☕") throw new Exception($"NganSachCategoryBreakdownDTO.BieuTuongIcon sai: {bk.BieuTuongIcon}");
            }, ref passed, ref failed);

            Console.WriteLine("--------------------------------------------------------------------------------");
            Console.WriteLine($" TỔNG KẾT KIỂM THỬ REFACTOR DANH MỤC: {passed} PASS, {failed} FAIL / {passed + failed} CASES");
            Console.WriteLine("================================================================================");
        }

        private static void RunTest(string testName, Action testAction, ref int passed, ref int failed)
        {
            try
            {
                testAction();
                Console.WriteLine($"  [PASS] {testName}");
                passed++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  [FAIL] {testName} -> Lỗi: {ex.Message}");
                failed++;
            }
        }
    }
}
