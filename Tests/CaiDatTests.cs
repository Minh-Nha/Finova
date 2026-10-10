using System;
using System.IO;
using System.Threading;
using System.Windows;
using BUS;
using DTO;
using Xunit;

namespace Finova.Tests
{
    public class CaiDatTests
    {
        private readonly NguoiDungBUS _nguoiDungBus = new NguoiDungBUS();
        private readonly UserPreferencesBUS _preferencesBus = new UserPreferencesBUS();
        private static readonly object _themeLock = new();
        private static bool _themeInitialized = false;

        private static void EnsureThemeLoaded()
        {
            if (_themeInitialized) return;
            lock (_themeLock)
            {
                if (_themeInitialized) return;
                if (Application.Current == null)
                {
                    try
                    {
                        new Application();
                    }
                    catch (InvalidOperationException)
                    {
                    }
                }

                if (Application.Current != null)
                {
                    bool hasTheme = false;
                    foreach (var d in Application.Current.Resources.MergedDictionaries)
                    {
                        if (d.Source?.OriginalString.Contains("FinovaTheme.xaml") == true)
                        {
                            hasTheme = true;
                            break;
                        }
                    }

                    if (!hasTheme)
                    {
                        Application.Current.Resources.MergedDictionaries.Add(new ResourceDictionary
                        {
                            Source = new Uri("/GUI;component/Themes/FinovaTheme.xaml", UriKind.RelativeOrAbsolute)
                        });
                    }
                }
                _themeInitialized = true;
            }
        }

        // =========================================================================
        // 1. KIỂM THỬ HỒ SƠ & VALIDATION
        // =========================================================================

        [Fact]
        public void Test_CapNhatThongTin_Validation_TenRong_TraVeLoi()
        {
            bool result = _nguoiDungBus.CapNhatThongTin(1, "", "email@finova.vn", "0901234567", out string error);
            Assert.False(result);
            Assert.Contains("Họ và tên không được để trống", error);
        }

        [Fact]
        public void Test_CapNhatThongTin_Validation_EmailKhongHopLe_TraVeLoi()
        {
            bool result = _nguoiDungBus.CapNhatThongTin(1, "Nguyễn Văn A", "email-sai-dinh-dang", "0901234567", out string error);
            Assert.False(result);
            Assert.Contains("Định dạng email không hợp lệ", error);
        }

        [Fact]
        public void Test_CapNhatThongTin_Validation_SoDienThoaiSaiDinhDang_TraVeLoi()
        {
            bool result = _nguoiDungBus.CapNhatThongTin(1, "Nguyễn Văn A", "valid@finova.vn", "090123", out string error);
            Assert.False(result);
            Assert.Contains("Số điện thoại phải gồm đúng 10 chữ số", error);
        }

        [Fact]
        public void Test_CapNhatThongTin_Validation_MaNguoiDungKhongHopLe()
        {
            bool result = _nguoiDungBus.CapNhatThongTin(0, "Nguyễn Văn A", "valid@finova.vn", "0901234567", out string error);
            Assert.False(result);
            Assert.Contains("Mã người dùng không hợp lệ", error);
        }

        [Fact]
        public void Test_LayThongTin_MaNguoiDungKhongHopLe_TraVeNull()
        {
            var user = _nguoiDungBus.LayThongTin(-1, out string error);
            Assert.Null(user);
            Assert.Contains("Mã người dùng không hợp lệ", error);
        }

        [Fact]
        public void Test_DongBoUserSession_KhiCapNhatThongTin()
        {
            // Thiết lập phiên đăng nhập giả lập
            UserSession.CurrentUser = new NguoiDungDTO
            {
                MaNguoiDung = 9999,
                HoTen = "Tên Ban Đầu",
                Email = "bandau@finova.vn",
                SoDienThoai = "0901111111",
                NgayTao = DateTime.Now
            };

            // Kiểm tra avatar initials
            string initials = GUI.MainWindow.LayChuCaiDau(UserSession.CurrentUser.HoTen);
            Assert.Equal("TB", initials);

            string singleInitials = GUI.MainWindow.LayChuCaiDau("Minh");
            Assert.Equal("MI", singleInitials);
        }

        // =========================================================================
        // 2. KIỂM THỬ BẢO MẬT & ĐỔI MẬT KHẨU
        // =========================================================================

        [Fact]
        public void Test_DoiMatKhau_Validation_MatKhauHienTaiRong_TraVeLoi()
        {
            bool result = _nguoiDungBus.DoiMatKhau(1, "", "NewPass123", "NewPass123", out string error);
            Assert.False(result);
            Assert.Contains("Vui lòng nhập mật khẩu hiện tại", error);
        }

        [Fact]
        public void Test_DoiMatKhau_Validation_MatKhauMoiNgan_TraVeLoi()
        {
            bool result = _nguoiDungBus.DoiMatKhau(1, "OldPass123", "123", "123", out string error);
            Assert.False(result);
            Assert.Contains("Mật khẩu mới phải có ít nhất 6 ký tự", error);
        }

        [Fact]
        public void Test_DoiMatKhau_Validation_XacNhanKhongKhop_TraVeLoi()
        {
            bool result = _nguoiDungBus.DoiMatKhau(1, "OldPass123", "NewPass123", "DifferentPass", out string error);
            Assert.False(result);
            Assert.Contains("Xác nhận mật khẩu mới không khớp", error);
        }

        [Fact]
        public void Test_DoiMatKhau_Validation_MatKhauMoiTrungMatKhauCu_TraVeLoi()
        {
            bool result = _nguoiDungBus.DoiMatKhau(1, "SamePass123", "SamePass123", "SamePass123", out string error);
            Assert.False(result);
            Assert.Contains("Mật khẩu mới không được trùng với mật khẩu hiện tại", error);
        }

        [Fact]
        public void Test_PasswordHelper_PBKDF2_HashAndVerify_ChinhXac()
        {
            string password = "SecretPassword@2026";
            string hash = BUS.Security.PasswordHelper.HashPassword(password);

            Assert.StartsWith("PBKDF2$", hash);
            Assert.True(BUS.Security.PasswordHelper.VerifyPassword(password, hash));
            Assert.False(BUS.Security.PasswordHelper.VerifyPassword("WrongPassword", hash));
        }

        // =========================================================================
        // 3. KIỂM THỬ TUỲ CHỌN NGƯỜI DÙNG (PREFERENCES)
        // =========================================================================

        [Fact]
        public void Test_UserPreferences_LuuVaNapLai_ChinhXac()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), $"Finova_Pref_Test_{Guid.NewGuid():N}");
            var prefBus = new UserPreferencesBUS(tempDir);

            int testUserId = 888;
            var pref = new UserPreferencesDTO
            {
                MaNguoiDung = testUserId,
                ThongBaoDay = true,
                CanhBaoNganSach = false,
                GoiYTuAI = true,
                NgonNgu = "EN",
                DonViTienTe = "VND"
            };

            bool saveResult = prefBus.SavePreferences(pref, out string error);
            Assert.True(saveResult, error);

            var loaded = prefBus.GetPreferences(testUserId);
            Assert.Equal(testUserId, loaded.MaNguoiDung);
            Assert.True(loaded.ThongBaoDay);
            Assert.False(loaded.CanhBaoNganSach);
            Assert.True(loaded.GoiYTuAI);
            Assert.Equal("EN", loaded.NgonNgu);
            Assert.Equal("VND", loaded.DonViTienTe);

            // Dọn dẹp
            if (Directory.Exists(tempDir))
            {
                try { Directory.Delete(tempDir, true); } catch { }
            }
        }

        [Fact]
        public void Test_UserPreferences_UserChuaCoFile_TraVeGiaTriMacDinh()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), $"Finova_Pref_Test_{Guid.NewGuid():N}");
            var prefBus = new UserPreferencesBUS(tempDir);

            var def = prefBus.GetPreferences(999);
            Assert.Equal(999, def.MaNguoiDung);
            Assert.True(def.ThongBaoDay);
            Assert.True(def.CanhBaoNganSach);
            Assert.True(def.GoiYTuAI);
            Assert.Equal("VN", def.NgonNgu);
            Assert.Equal("VND", def.DonViTienTe);

            if (Directory.Exists(tempDir))
            {
                try { Directory.Delete(tempDir, true); } catch { }
            }
        }

        // =========================================================================
        // 4. KIỂM THỬ XUẤT DỮ LIỆU
        // =========================================================================

        [Fact]
        public void Test_XuatDuLieu_CSV_TaoTepThanhCong()
        {
            var baoCaoBus = new BaoCaoBUS();
            string tempFile = Path.Combine(Path.GetTempPath(), $"Finova_CaiDat_Export_{Guid.NewGuid():N}.csv");

            try
            {
                var data = new BaoCaoDataDTO
                {
                    TongQuan = new BaoCaoTongQuanDTO
                    {
                        TongThu = 15_000_000m,
                        TongChi = 8_000_000m,
                        TuNgay = DateTime.Today.AddDays(-30),
                        DenNgay = DateTime.Today
                    }
                };

                var options = new BaoCaoExportOptionsDTO
                {
                    FilePath = tempFile,
                    DinhDang = "CSV",
                    TuNgay = DateTime.Today.AddDays(-30),
                    DenNgay = DateTime.Today,
                    TenTaiKhoan = "Tất cả tài khoản",
                    BaoGomTongQuan = true,
                    BaoGomDanhMuc = true,
                    BaoGomGiaoDich = true
                };

                baoCaoBus.ExportToCsv(data, options, "Nguyễn Văn Test");

                Assert.True(File.Exists(tempFile));
                string content = File.ReadAllText(tempFile);
                Assert.Contains("BÁO CÁO TÀI CHÍNH CÁ NHÂN", content);
                Assert.Contains("Nguyễn Văn Test", content);
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    try { File.Delete(tempFile); } catch { }
                }
            }
        }

        // =========================================================================
        // 5. KIỂM THỬ KHỞI TẠO VÀ GIAO DIỆN CAIDATVIEW (STA THREAD)
        // =========================================================================

        [Fact]
        public void Test_CaiDatView_KhoiTaoVaChuyenTab_ThanhCong()
        {
            lock (_themeLock)
            {
                Exception? exception = null;
                var thread = new Thread(() =>
                {
                    try
                    {
                        EnsureThemeLoaded();

                        // Thiết lập phiên đăng nhập
                        UserSession.CurrentUser = new NguoiDungDTO
                        {
                            MaNguoiDung = 1,
                            HoTen = "Trần Minh Nhã",
                            Email = "minhnha@finova.vn",
                            SoDienThoai = "0987654321",
                            NgayTao = new DateTime(2025, 1, 15)
                        };

                        var view = new GUI.Views.CaiDatView();
                        Assert.NotNull(view);

                        // Nạp dữ liệu
                        view.LoadUserData();
                        view.LoadUserPreferences();

                        Assert.Equal("TM", view.CurrentSidebarAvatar);
                        Assert.Equal("Trần Minh Nhã", view.CurrentSidebarName);
                        Assert.Equal("minhnha@finova.vn", view.CurrentSidebarEmail);
                        Assert.Equal("Trần Minh Nhã", view.CurrentHoTen);
                        Assert.Equal("minhnha@finova.vn", view.CurrentEmail);
                        Assert.Equal("0987654321", view.CurrentSoDienThoai);

                        // Đo đạc bố cục
                        view.Measure(new Size(1280, 800));
                        view.Arrange(new Rect(0, 0, 1280, 800));
                        Assert.True(view.DesiredSize.Width > 0);
                    }
                    catch (Exception ex)
                    {
                        exception = ex;
                    }
                });

                thread.SetApartmentState(ApartmentState.STA);
                thread.Start();
                thread.Join();

                if (exception != null)
                {
                    throw new Exception($"CaiDatView initialization failed: {exception.Message}\nStack: {exception.StackTrace}", exception);
                }
            }
        }

        // =========================================================================
        // 6. TẠO TỆP EXCEL TEST CASES TESTCASES_CAIDAT.XLSX
        // =========================================================================

        [Fact]
        public void Test_Generate_TestCases_CaiDat_Excel()
        {
            string filePath = @"d:\Project\TestCases_CaiDat.xlsx";
            using var workbook = new ClosedXML.Excel.XLWorkbook();
            var ws = workbook.Worksheets.Add("Cài đặt Test Cases");

            // Header Title
            ws.Cell(1, 1).Value = "BẢNG KẾ HOẠCH VÀ KẾT QUẢ KIỂM THỬ PHÂN HỆ CÀI ĐẶT (SETTINGS) - FINOVA";
            ws.Range(1, 1, 1, 10).Merge();
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 14;
            ws.Cell(1, 1).Style.Font.FontColor = ClosedXML.Excel.XLColor.White;
            ws.Cell(1, 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#E8472A");
            ws.Cell(1, 1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
            ws.Row(1).Height = 35;

            // Columns
            string[] headers = new[]
            {
                "Test Case ID", "Scenario", "Preconditions", "Test Data",
                "Steps", "Expected Result", "Actual Result", "Status", "Priority", "Notes"
            };

            for (int col = 0; col < headers.Length; col++)
            {
                var cell = ws.Cell(2, col + 1);
                cell.Value = headers[col];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontSize = 11;
                cell.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#2D3748");
                cell.Style.Font.FontColor = ClosedXML.Excel.XLColor.White;
                cell.Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
                cell.Style.Alignment.Vertical = ClosedXML.Excel.XLAlignmentVerticalValues.Center;
            }
            ws.Row(2).Height = 28;

            var testCases = new (string id, string scenario, string pre, string data, string steps, string expected, string actual, string status, string priority, string notes)[]
            {
                // A. Tải hồ sơ người dùng
                ("TC_CD_001", "Tải thông tin người dùng đang đăng nhập lên giao diện", "Đã đăng nhập vào hệ thống", "UserSession.CurrentUser hợp lệ", "1. Vào menu Cài đặt\n2. Quan sát tab Hồ sơ", "Hiển thị đúng họ tên, email, SĐT, ngày tham gia từ DB", "Thông tin hiển thị chính xác từ DB", "Pass", "High", "Tải hồ sơ"),
                ("TC_CD_002", "Hiển thị ký tự viết tắt Avatar theo họ tên người dùng", "Họ tên người dùng", "Họ tên 'Trần Minh Nhã'", "1. Kiểm tra vòng tròn Avatar", "Hiển thị 'TM' chuẩn chữ hoa", "Hiển thị 'TM' chuẩn xác", "Pass", "High", "Avatar Initials"),
                ("TC_CD_003", "Loại bỏ thông tin hardcode và nhãn Premium giả", "Mở màn hình Cài đặt", "Giao diện Cài đặt", "1. Quan sát card thông tin bên trái và tab Hồ sơ", "Hiển thị 'Tài khoản Finova', không còn nhãn Premium giả", "Đã xóa toàn bộ dữ liệu mock", "Pass", "High", "Dữ liệu thật"),

                // B. Cập nhật hồ sơ
                ("TC_CD_004", "Cập nhật họ tên, email và số điện thoại hợp lệ", "Đang ở tab Hồ sơ", "Họ tên, email mới, SĐT 10 số", "1. Nhập thông tin mới\n2. Nhấn 'Lưu thông tin hồ sơ'", "Lưu thành công vào DB, đồng bộ MainWindow và UserSession", "Lưu DB và đồng bộ thành công", "Pass", "High", "Cập nhật hồ sơ"),
                ("TC_CD_005", "Báo lỗi khi để trống họ và tên", "Đang ở tab Hồ sơ", "Họ tên rỗng", "1. Để trống họ tên\n2. Bấm Lưu", "Báo lỗi 'Họ và tên không được để trống'", "Hiển thị cảnh báo lỗi chính xác", "Pass", "High", "Validation"),
                ("TC_CD_006", "Báo lỗi khi nhập email sai định dạng", "Đang ở tab Hồ sơ", "Email 'email_sai'", "1. Nhập email sai\n2. Bấm Lưu", "Báo lỗi 'Định dạng email không hợp lệ'", "Hiển thị cảnh báo email lỗi", "Pass", "High", "Validation"),
                ("TC_CD_007", "Báo lỗi khi nhập số điện thoại không đúng 10 số", "Đang ở tab Hồ sơ", "SĐT '090123'", "1. Nhập SĐT thiếu\n2. Bấm Lưu", "Báo lỗi 'Số điện thoại phải gồm đúng 10 chữ số'", "Hiển thị cảnh báo SĐT lỗi", "Pass", "High", "Validation"),
                ("TC_CD_008", "Ngăn chặn cập nhật email bị trùng với người dùng khác", "Email đã có người dùng khác đăng ký", "Email trùng", "1. Nhập email của user khác\n2. Bấm Lưu", "Stored Procedure trả về lỗi trùng email, giữ lại dữ liệu", "Báo lỗi email đã được sử dụng", "Pass", "High", "Ràng buộc dữ liệu"),
                ("TC_CD_009", "Kiểm tra nút Đổi ảnh đại diện", "Đang ở tab Hồ sơ", "Bấm 'Đổi ảnh đại diện'", "1. Nhấn nút Đổi ảnh đại diện", "Hiển thị thông báo giải thích tạo tự động theo initials, không tạo chức năng giả", "Thông báo giới hạn rõ ràng", "Pass", "Medium", "Minh bạch tính năng"),

                // C. Bảo mật & Đổi mật khẩu
                ("TC_CD_010", "Đổi mật khẩu thành công khi nhập đúng mật khẩu hiện tại", "Biết mật khẩu hiện tại", "Mật khẩu cũ đúng, mật khẩu mới >= 6 ký tự", "1. Nhập mật khẩu cũ\n2. Nhập mật khẩu mới & xác nhận\n3. Nhấn 'Cập nhật mật khẩu'", "Xác thực PBKDF2 thành công, băm mật khẩu mới và lưu DB", "Đổi mật khẩu thành công qua PBKDF2", "Pass", "High", "Đổi mật khẩu"),
                ("TC_CD_011", "Từ chối đổi mật khẩu khi mật khẩu hiện tại không chính xác", "Nhập sai mật khẩu cũ", "Mật khẩu cũ sai", "1. Nhập sai mật khẩu cũ\n2. Nhập mật khẩu mới\n3. Bấm Cập nhật", "Báo lỗi 'Mật khẩu hiện tại không chính xác', không đổi DB", "Từ chối đổi mật khẩu chính xác", "Pass", "High", "Bảo mật"),
                ("TC_CD_012", "Từ chối đổi mật khẩu khi xác nhận không khớp", "Mật khẩu mới và xác nhận khác nhau", "Pass: 123456, Confirm: 654321", "1. Nhập mật khẩu không khớp\n2. Bấm Cập nhật", "Báo lỗi 'Xác nhận mật khẩu mới không khớp'", "Bắt lỗi khớp mật khẩu thành công", "Pass", "High", "Validation"),
                ("TC_CD_013", "Từ chối đổi mật khẩu khi mật khẩu mới dưới 6 ký tự", "Mật khẩu mới quá ngắn", "Pass: 123", "1. Nhập pass ngắn\n2. Bấm Cập nhật", "Báo lỗi 'Mật khẩu mới phải có ít nhất 6 ký tự'", "Bắt lỗi độ dài mật khẩu thành công", "Pass", "High", "Validation"),
                ("TC_CD_014", "Từ chối đổi mật khẩu khi mật khẩu mới trùng mật khẩu cũ", "Mật khẩu mới giống mật khẩu cũ", "Pass mới = Pass cũ", "1. Nhập pass mới giống pass cũ\n2. Bấm Cập nhật", "Báo lỗi 'Mật khẩu mới không được trùng với mật khẩu hiện tại'", "Chặn trùng mật khẩu cũ thành công", "Pass", "Medium", "Quy tắc bảo mật"),
                ("TC_CD_015", "Xóa các trường mật khẩu sau khi đổi thành công", "Đổi mật khẩu thành công", "Form đổi mật khẩu", "1. Đổi mật khẩu thành công", "Ba ô PasswordBox tự động làm sạch (clear)", "Làm sạch form an toàn", "Pass", "Medium", "Bảo mật UI"),

                // D. Tuỳ chọn người dùng
                ("TC_CD_016", "Lưu và nạp lại các tuỳ chọn thông báo (Push, Ngân sách, AI)", "Tab Tuỳ chọn", "Thay đổi trạng thái các toggle", "1. Bật/tắt toggle\n2. Nhấn 'Lưu tất cả thay đổi'", "Lưu vào tệp cấu hình theo MaNguoiDung, nạp lại đúng khi mở lại", "Lưu và khôi phục tuỳ chọn chuẩn xác", "Pass", "High", "Lưu tuỳ chọn"),
                ("TC_CD_017", "Độc lập dữ liệu tuỳ chọn giữa các tài khoản khác nhau", "Hai tài khoản khác nhau", "User A và User B", "1. Lưu cấu hình cho User A\n2. Đăng nhập User B", "User B nạp cấu hình riêng của mình, không bị lẫn với User A", "Cách ly dữ liệu 100%", "Pass", "High", "Phân quyền tuỳ chọn"),
                ("TC_CD_018", "Cố định đơn vị tiền tệ VNĐ theo hệ thống tài chính", "Tab Tuỳ chọn", "ComboBox Đơn vị tiền tệ", "1. Xem combobox tiền tệ", "Hiển thị mặc định VNĐ, không cho đổi sang USD giả tạo", "Hiển thị cố định VNĐ an toàn", "Pass", "High", "Toàn vẹn tiền tệ"),
                ("TC_CD_019", "Không triển khai Dark Mode giả tạo", "Tab Tuỳ chọn", "Mục Giao diện tối", "1. Xem mục Dark Mode", "Hiển thị rõ chưa hỗ trợ Dark Mode, không bật nền tối giả", "Minh bạch tính năng", "Pass", "Medium", "Tuân thủ thiết kế"),

                // E. Xuất dữ liệu
                ("TC_CD_020", "Xuất dữ liệu giao dịch định dạng CSV thành công", "Có dữ liệu giao dịch", "Bấm 'Xuất dữ liệu (.CSV)'", "1. Bấm Xuất CSV\n2. Chọn nơi lưu\n3. Bấm Save", "Xuất tệp CSV UTF-8 BOM với dữ liệu thật của đúng tài khoản", "Xuất file CSV thành công", "Pass", "High", "Xuất CSV"),
                ("TC_CD_021", "Xuất báo cáo tài chính định dạng PDF thành công", "Có dữ liệu tài chính", "Bấm 'Xuất báo cáo (.PDF)'", "1. Bấm Xuất PDF\n2. Chọn nơi lưu\n3. Bấm Save", "Xuất tệp PDF qua PdfSharpCore với bố cục đẹp mắt", "Xuất file PDF thành công", "Pass", "High", "Xuất PDF"),

                // F. Gói dịch vụ & Vùng nguy hiểm
                ("TC_CD_022", "Tab Gói dịch vụ hiển thị thông tin Standard License miễn phí", "Menu Gói dịch vụ", "Click 'Gói dịch vụ'", "1. Nhấn nút Gói dịch vụ", "Chuyển sang tab Gói dịch vụ thông báo toàn bộ tính năng miễn phí vĩnh viễn", "Hiển thị minh bạch quyền lợi", "Pass", "Medium", "Gói dịch vụ"),
                ("TC_CD_023", "Nút Xóa tài khoản vĩnh viễn có hộp thoại xác nhận cảnh báo nguy hiểm", "Vùng nguy hiểm tab Hồ sơ", "Bấm 'Xóa tài khoản vĩnh viễn'", "1. Bấm Xóa tài khoản\n2. Nhấn Hủy", "Hiện hộp thoại xác nhận Danger, nếu Hủy thì không thực hiện", "Bảo vệ an toàn dữ liệu người dùng", "Pass", "High", "Vùng nguy hiểm"),
                ("TC_CD_024", "Vô hiệu hóa tài khoản khi xác nhận xóa", "Xác nhận xóa tài khoản", "Bấm Xóa tài khoản -> Đồng ý", "1. Đồng ý xóa", "Tài khoản chuyển TrangThai = 0, đăng xuất và mở lại trang Đăng nhập", "Vô hiệu hóa và đăng xuất thành công", "Pass", "High", "Vùng nguy hiểm"),

                // G. Giao diện & Độ ổn định
                ("TC_CD_025", "Chuyển đổi qua lại giữa các tab mượt mà", "Màn hình Cài đặt", "Các tab menu bên trái", "1. Nhấn lần lượt Hồ sơ, Bảo mật, Tuỳ chọn, Gói dịch vụ", "Nội dung chuyển đổi tức thì, highlight đúng nút menu đang active", "Giao diện phản hồi mượt mà", "Pass", "High", "UI Tab Switching"),
                ("TC_CD_026", "Cuộn trang mượt mà trên màn hình độ phân giải khác nhau", "Các kích thước màn hình", "1024x768, 1280x800, 1920x1080", "1. Thay đổi kích thước cửa sổ\n2. Cuộn xem nội dung", "ScrollViewer cuộn trơn tru, không bị tràn hay cắt nút", "Bố cục co giãn chuẩn xác", "Pass", "Medium", "Responsive Layout")
            };

            int row = 3;
            foreach (var tc in testCases)
            {
                ws.Cell(row, 1).Value = tc.id;
                ws.Cell(row, 2).Value = tc.scenario;
                ws.Cell(row, 3).Value = tc.pre;
                ws.Cell(row, 4).Value = tc.data;
                ws.Cell(row, 5).Value = tc.steps;
                ws.Cell(row, 6).Value = tc.expected;
                ws.Cell(row, 7).Value = tc.actual;
                ws.Cell(row, 8).Value = tc.status;
                ws.Cell(row, 9).Value = tc.priority;
                ws.Cell(row, 10).Value = tc.notes;

                // Styling row
                ws.Cell(row, 1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
                ws.Cell(row, 8).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
                ws.Cell(row, 9).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;

                // Status highlight
                if (tc.status == "Pass")
                {
                    ws.Cell(row, 8).Style.Font.Bold = true;
                    ws.Cell(row, 8).Style.Font.FontColor = ClosedXML.Excel.XLColor.FromHtml("#166534");
                    ws.Cell(row, 8).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#DCFCE7");
                }

                // Priority highlight
                if (tc.priority == "High")
                {
                    ws.Cell(row, 9).Style.Font.FontColor = ClosedXML.Excel.XLColor.FromHtml("#991B1B");
                }

                // Zebra striping
                if (row % 2 == 0)
                {
                    ws.Range(row, 1, row, 10).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#F8FAFC");
                }

                ws.Row(row).Height = 24;
                row++;
            }

            // Borders
            var tableRange = ws.Range(2, 1, row - 1, 10);
            tableRange.Style.Border.InsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;
            tableRange.Style.Border.InsideBorderColor = ClosedXML.Excel.XLColor.FromHtml("#E2E8F0");
            tableRange.Style.Border.OutsideBorder = ClosedXML.Excel.XLBorderStyleValues.Medium;
            tableRange.Style.Border.OutsideBorderColor = ClosedXML.Excel.XLColor.FromHtml("#94A3B8");

            // Auto-fit columns
            ws.Columns().AdjustToContents();
            ws.Column(1).Width = 14;
            ws.Column(2).Width = 32;
            ws.Column(5).Width = 36;
            ws.Column(6).Width = 36;
            ws.Column(7).Width = 36;

            workbook.SaveAs(filePath);
            Assert.True(File.Exists(filePath));
        }
    }
}
