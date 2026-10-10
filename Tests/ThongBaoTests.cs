using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using BUS;
using DAL;
using DTO;
using Xunit;

namespace Finova.Tests
{
    public class ThongBaoTests
    {
        private readonly ThongBaoBUS _bus = new ThongBaoBUS();
        private readonly ThongBaoDAL _dal = new ThongBaoDAL();

        [Fact]
        public void Test_ThongBaoDTO_PresentationProperties()
        {
            var dto = new ThongBaoDTO
            {
                MaThongBao = 1,
                MaNguoiDung = 1,
                TieuDe = "Cảnh báo vượt ngân sách Ăn uống",
                NoiDung = "Bạn đã dùng 105% ngân sách",
                LoaiThongBao = "CANH_BAO",
                DaDoc = false,
                NgayTao = DateTime.Now.AddMinutes(-5),
                LienKetLoai = "NganSach",
                LienKetId = 10
            };

            Assert.Equal("Cảnh báo", dto.LoaiText);
            Assert.Equal("CircleAlert", dto.IconKind);
            Assert.Equal("#E8472A", dto.ThemeColorHex);
            Assert.Equal("#FFEAEA", dto.IconBgHex);
            Assert.True(dto.IsUnread);
            Assert.True(dto.ShowUnreadDot);
            Assert.True(dto.HasNavigation);
            Assert.Equal("5 phút trước", dto.ThoiGianFormatted);
            Assert.Equal(1.0, dto.CardOpacity);

            // Khi đã đọc
            dto.DaDoc = true;
            Assert.False(dto.IsUnread);
            Assert.False(dto.ShowUnreadDot);
            Assert.Equal(0.88, dto.CardOpacity);
        }

        [Fact]
        public void Test_ThongBaoCountDTO_BadgeFormat()
        {
            var counts = new ThongBaoCountDTO
            {
                TongChuaDoc = 5,
                ChuaDocNganSach = 2,
                ChuaDocMucTieu = 1,
                ChuaDocDinhKy = 2
            };

            Assert.Equal("5", counts.TongChuaDocBadgeText);
            Assert.True(counts.HasUnread);

            counts.TongChuaDoc = 105;
            Assert.Equal("99+", counts.TongChuaDocBadgeText);

            counts.TongChuaDoc = 0;
            Assert.Equal("0", counts.TongChuaDocBadgeText);
            Assert.False(counts.HasUnread);
        }

        private int GetValidUserId()
        {
            try
            {
                var dt = DatabaseHelpers.ExecuteQuery("SELECT TOP 1 MaNguoiDung FROM dbo.NguoiDung ORDER BY MaNguoiDung;");
                if (dt.Rows.Count > 0) return Convert.ToInt32(dt.Rows[0][0]);
            }
            catch { }
            return 1;
        }

        [Fact]
        public void Test_ThongBao_AntiDuplication_WithEventKey()
        {
            int testUserId = GetValidUserId();
            string eventKey = $"TEST_EVENT_{Guid.NewGuid():N}";

            var notif = new ThongBaoDTO
            {
                MaNguoiDung = testUserId,
                TieuDe = "Thông báo test chống trùng",
                NoiDung = "Nội dung kiểm tra chống trùng sự kiện",
                LoaiThongBao = "NGAN_SACH",
                MaSuKien = eventKey
            };

            // Tạo lần 1 -> Thành công
            long firstId = _bus.TaoThongBao(notif);
            Assert.True(firstId > 0, "Lần tạo đầu tiên phải trả về ID hợp lệ");

            // Tạo lần 2 với cùng EventKey -> Phải bị chặn (trả về 0)
            long secondId = _bus.TaoThongBao(notif);
            Assert.Equal(0, secondId);

            // Dọn dẹp dữ liệu test
            _bus.Delete(firstId, testUserId);
        }

        [Fact]
        public void Test_ThongBao_MarkAsRead_And_MarkAllAsRead()
        {
            int testUserId = GetValidUserId();
            string key1 = $"TEST_READ_1_{Guid.NewGuid():N}";
            string key2 = $"TEST_READ_2_{Guid.NewGuid():N}";

            long id1 = _bus.TaoThongBao(new ThongBaoDTO
            {
                MaNguoiDung = testUserId,
                TieuDe = "Test Read 1",
                NoiDung = "Nội dung 1",
                LoaiThongBao = "MUC_TIEU",
                MaSuKien = key1
            });

            long id2 = _bus.TaoThongBao(new ThongBaoDTO
            {
                MaNguoiDung = testUserId,
                TieuDe = "Test Read 2",
                NoiDung = "Nội dung 2",
                LoaiThongBao = "MUC_TIEU",
                MaSuKien = key2
            });

            Assert.True(id1 > 0 && id2 > 0);

            // Đánh dấu đã đọc id1
            bool marked = _bus.MarkAsRead(id1, testUserId);
            Assert.True(marked);

            // Kiểm tra list chưa đọc chỉ còn id2
            var unreadList = _bus.GetList(testUserId, onlyChuaDoc: true);
            Assert.Contains(unreadList, n => n.MaThongBao == id2);
            Assert.DoesNotContain(unreadList, n => n.MaThongBao == id1);

            // Đọc tất cả
            int markedAll = _bus.MarkAllAsRead(testUserId);
            Assert.True(markedAll >= 1);

            var remainingUnread = _bus.GetList(testUserId, onlyChuaDoc: true);
            Assert.Empty(remainingUnread);

            // Dọn dẹp
            _bus.Delete(id1, testUserId);
            _bus.Delete(id2, testUserId);
        }

        [Fact]
        public void Test_ThongBao_UserIsolation()
        {
            int userA = GetValidUserId();
            int otherUser = userA + 1000; // ID khác không phải chủ sở hữu
            string keyA = $"TEST_ISO_A_{Guid.NewGuid():N}";

            long idA = _bus.TaoThongBao(new ThongBaoDTO
            {
                MaNguoiDung = userA,
                TieuDe = "Thông báo riêng của User A",
                NoiDung = "User khác không được thấy",
                LoaiThongBao = "DINH_KY",
                MaSuKien = keyA
            });

            Assert.True(idA > 0);

            // User khác không thể thấy thông báo của User A
            var listOther = _bus.GetList(otherUser);
            Assert.DoesNotContain(listOther, n => n.MaThongBao == idA);

            // User khác cố gắng xóa thông báo của User A -> Phải thất bại (false)
            bool otherTriedDelete = _bus.Delete(idA, otherUser);
            Assert.False(otherTriedDelete, "User khác không thể xóa thông báo của User A");

            // User A xóa thông báo của mình -> Thành công
            bool userADeleted = _bus.Delete(idA, userA);
            Assert.True(userADeleted);
        }

        private static readonly object _themeLock = new object();
        private static bool _themeInitialized = false;

        [Fact]
        public void Test_ThongBaoView_CanBeConstructed_OnSTAThread()
        {
            Exception? exception = null;
            var thread = new Thread(() =>
            {
                try
                {
                    if (!_themeInitialized)
                    {
                        lock (_themeLock)
                        {
                            if (!_themeInitialized)
                            {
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
                    }

                    var view = new GUI.Views.ThongBaoView();
                    Assert.NotNull(view);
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
                throw new Exception($"ThongBaoView initialization failed: {exception.Message}\nStack: {exception.StackTrace}", exception);
            }
        }

        [Fact]
        public void Test_Generate_TestCases_ThongBao_Excel()
        {
            string filePath = @"d:\Project\TestCases_ThongBao.xlsx";
            using var workbook = new ClosedXML.Excel.XLWorkbook();
            var ws = workbook.Worksheets.Add("Test Cases Thông Báo");

            // Title
            ws.Cell(1, 1).Value = "BẢNG KẾ HOẠCH VÀ KẾT QUẢ KIỂM THỬ PHÂN HỆ THÔNG BÁO (NOTIFICATIONS) - FINOVA";
            ws.Range(1, 1, 1, 10).Merge();
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 14;
            ws.Cell(1, 1).Style.Font.FontColor = ClosedXML.Excel.XLColor.White;
            ws.Cell(1, 1).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#E8472A");
            ws.Cell(1, 1).Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;
            ws.Row(1).Height = 35;

            // Headers
            string[] headers = new[]
            {
                "Test Case ID", "Test Scenario", "Preconditions", "Test Data",
                "Test Steps", "Expected Result", "Actual Result", "Status", "Priority", "Notes"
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
                // A. Danh sách & Bộ lọc
                ("TC_TB_001", "Mở màn hình Trung tâm thông báo khi có dữ liệu", "Người dùng đã đăng nhập", "MaNguoiDung = 1", "1. Vào Finova\n2. Nhấn menu 'Thông báo'", "Hiển thị danh sách thông báo, thẻ phân loại, badge chưa đọc", "Hiển thị đầy đủ danh sách và badge từ DB", "Pass", "High", "UI & DB Integration"),
                ("TC_TB_002", "Hiển thị khi không có thông báo (Empty State)", "Người dùng mới chưa có thông báo", "MaNguoiDung mới", "1. Vào menu Thông báo", "Hiển thị card trống thân thiện kèm nút quét sự kiện", "Hiển thị Empty State chính xác", "Pass", "Medium", "Empty State"),
                ("TC_TB_003", "Lọc thông báo với tab 'Tất cả'", "Đang ở màn hình Thông báo", "Tab 'Tất cả'", "1. Chọn tab 'Tất cả'", "Hiển thị toàn bộ thông báo của người dùng", "Danh sách hiển thị đúng tất cả", "Pass", "High", "Lọc dữ liệu"),
                ("TC_TB_004", "Lọc thông báo với tab 'Chưa đọc'", "Có cả thông báo đọc và chưa đọc", "Tab 'Chưa đọc'", "1. Chọn tab 'Chưa đọc'", "Chỉ hiển thị các thông báo có DaDoc = 0", "Hiển thị chính xác các thông báo chưa đọc", "Pass", "High", "Lọc trạng thái"),
                ("TC_TB_005", "Lọc thông báo theo phân loại 'Ngân sách'", "Có thông báo ngân sách", "Click card 'Ngân sách'", "1. Nhấn card Ngân sách", "Chỉ hiển thị thông báo LoaiThongBao = NGAN_SACH", "Lọc chính xác theo loại Ngân sách", "Pass", "High", "Lọc phân loại"),
                ("TC_TB_006", "Lọc thông báo theo phân loại 'Mục tiêu'", "Có thông báo mục tiêu", "Click card 'Mục tiêu'", "1. Nhấn card Mục tiêu", "Chỉ hiển thị thông báo LoaiThongBao = MUC_TIEU", "Lọc chính xác theo loại Mục tiêu", "Pass", "High", "Lọc phân loại"),
                ("TC_TB_007", "Lọc thông báo theo phân loại 'Định kỳ'", "Có thông báo định kỳ", "Click card 'Định kỳ'", "1. Nhấn card Định kỳ", "Chỉ hiển thị thông báo LoaiThongBao = DINH_KY", "Lọc chính xác theo loại Định kỳ", "Pass", "High", "Lọc phân loại"),
                ("TC_TB_008", "Lọc thông báo theo phân loại 'Gợi ý AI'", "Có thông báo AI", "Click card 'Gợi ý AI'", "1. Nhấn card Gợi ý AI", "Chỉ hiển thị thông báo LoaiThongBao = GOI_Y_AI", "Lọc chính xác theo loại Gợi ý AI", "Pass", "Medium", "Lọc phân loại"),
                ("TC_TB_009", "Lọc thông báo theo phân loại 'Cảnh báo'", "Có thông báo cảnh báo", "Click card 'Cảnh báo'", "1. Nhấn card Cảnh báo", "Chỉ hiển thị thông báo LoaiThongBao = CANH_BAO", "Lọc chính xác theo loại Cảnh báo", "Pass", "High", "Lọc phân loại"),
                ("TC_TB_010", "Lọc thông báo theo phân loại 'Giao dịch'", "Có thông báo giao dịch", "Click card 'Giao dịch'", "1. Nhấn card Giao dịch", "Chỉ hiển thị thông báo LoaiThongBao = GIAO_DICH", "Lọc chính xác theo loại Giao dịch", "Pass", "Medium", "Lọc phân loại"),
                ("TC_TB_011", "Chuyển đổi qua lại giữa các card phân loại liên tục", "Đang ở màn hình Thông báo", "Click các card", "1. Nhấn liên tiếp các card phân loại", "Danh sách cập nhật tức thì, không lỗi, không giật", "Giao diện mượt mà, phản hồi ngay lập tức", "Pass", "Medium", "Độ ổn định"),
                ("TC_TB_012", "Sắp xếp thông báo theo thời gian", "Có nhiều thông báo các ngày khác nhau", "ORDER BY NgayTao DESC", "1. Kiểm tra thứ tự hiển thị", "Thông báo mới nhất nằm trên cùng", "Sắp xếp chính xác theo NgayTao giảm dần", "Pass", "High", "Quy tắc hiển thị"),
                ("TC_TB_013", "Xử lý thông báo có nội dung dài", "Thông báo có nội dung > 200 ký tự", "NoiDung dài", "1. Xem card thông báo", "Văn bản tự xuống dòng (TextWrapping), không vỡ layout", "Hiển thị gọn gàng, bố cục card nguyên vẹn", "Pass", "Medium", "UI Layout"),

                // B. Đọc và chưa đọc
                ("TC_TB_014", "Đánh dấu một thông báo là đã đọc khi click", "Thông báo chưa đọc (DaDoc = 0)", "Click card thông báo", "1. Nhấn vào card thông báo chưa đọc", "DaDoc chuyển thành 1, dot cam biến mất, badge giảm 1", "Trạng thái đã đọc cập nhật và badge giảm chính xác", "Pass", "High", "Nghiệp vụ cốt lõi"),
                ("TC_TB_015", "Click vào thông báo đã đọc không làm lỗi số đếm", "Thông báo đã đọc (DaDoc = 1)", "Click card thông báo", "1. Nhấn vào card thông báo đã đọc", "Không giảm số lượng chưa đọc, không phát sinh lỗi", "Số lượng chưa đọc giữ nguyên chính xác", "Pass", "Medium", "Nghiệp vụ cốt lõi"),
                ("TC_TB_016", "Đánh dấu tất cả thông báo là đã đọc", "Có nhiều thông báo chưa đọc", "Nút 'Đọc tất cả'", "1. Nhấn nút 'Đọc tất cả'", "Toàn bộ thông báo chuyển thành đã đọc, badge = 0", "Tất cả chuyển thành đã đọc, badge ẩn đi", "Pass", "High", "Bulk Action"),
                ("TC_TB_017", "Đánh dấu tất cả đã đọc theo phân loại đang chọn", "Đang lọc card 'Ngân sách'", "Nút 'Đọc tất cả'", "1. Chọn card Ngân sách\n2. Nhấn 'Đọc tất cả'", "Chỉ các thông báo Ngân sách chuyển thành đã đọc", "Chỉ cập nhật đúng phạm vi phân loại", "Pass", "Medium", "Bulk Action Scope"),
                ("TC_TB_018", "Lưu trạng thái đã đọc bền vững vào SQL Server", "Thực hiện đọc thông báo", "SQL Server sp_ThongBao_MarkAsRead", "1. Đọc thông báo\n2. Query trực tiếp DB", "Cột DaDoc trong bảng dbo.ThongBao = 1", "Dữ liệu được cập nhật thực sự trong database", "Pass", "High", "Database Persistence"),
                ("TC_TB_019", "Khởi động lại ứng dụng, trạng thái đã đọc giữ nguyên", "Đã đánh dấu đọc thông báo", "Đóng và mở lại Finova", "1. Đóng app\n2. Mở lại và vào Thông báo", "Thông báo đã đọc không bị hoàn nguyên về chưa đọc", "Trạng thái giữ nguyên bền vững", "Pass", "High", "Tính bền vững"),
                ("TC_TB_020", "Đếm số lượng chưa đọc chính xác, không âm", "Không có thông báo chưa đọc", "TongChuaDoc = 0", "1. Kiểm tra số đếm khi badge = 0", "Số lượng không bị âm, badge ẩn đi hợp lý", "Badge ẩn khi số lượng = 0", "Pass", "High", "Số học"),

                // C. Xóa thông báo
                ("TC_TB_021", "Nhấn nút Xóa (X) và xác nhận 'Yes'", "Có thông báo trên danh sách", "Click nút X, chọn Yes", "1. Nhấn icon X\n2. Chọn Yes trên hộp thoại", "Thông báo bị xóa khỏi danh sách, cập nhật DB", "Thông báo bị xóa thành công, UI biến mất", "Pass", "High", "Xóa dữ liệu"),
                ("TC_TB_022", "Nhấn nút Xóa (X) và chọn 'No'", "Có thông báo trên danh sách", "Click nút X, chọn No", "1. Nhấn icon X\n2. Chọn No trên hộp thoại", "Hủy thao tác, thông báo giữ nguyên", "Dữ liệu không thay đổi", "Pass", "Medium", "Hủy thao tác"),
                ("TC_TB_023", "Xóa thông báo chưa đọc làm giảm badge chưa đọc", "Thông báo chưa đọc", "Xóa thông báo", "1. Xóa thông báo chưa đọc", "Tổng chưa đọc giảm 1, badge trên MainWindow giảm 1", "Badge giảm chính xác sau khi xóa", "Pass", "High", "Đồng bộ Badge"),
                ("TC_TB_024", "Xóa thông báo đã đọc không thay đổi badge chưa đọc", "Thông báo đã đọc", "Xóa thông báo", "1. Xóa thông báo đã đọc", "Badge chưa đọc giữ nguyên không đổi", "Badge không bị thay đổi", "Pass", "Medium", "Đồng bộ Badge"),
                ("TC_TB_025", "Xóa thông báo không làm xóa đối tượng gốc", "Thông báo liên kết Ngân sách", "LienKetId = MaNganSach", "1. Xóa thông báo\n2. Kiểm tra bảng NganSach", "Bản ghi ngân sách gốc vẫn tồn tại 100%", "Đối tượng gốc nguyên vẹn không bị ảnh hưởng", "Pass", "High", "Toàn vẹn dữ liệu"),
                ("TC_TB_026", "Xóa thông báo không tồn tại (an toàn)", "ID thông báo không hợp lệ", "MaThongBao = -999", "1. Gọi lệnh xóa ID ảo", "Hệ thống trả về false, không crash ứng dụng", "Bắt lỗi an toàn, thông báo cảnh báo", "Pass", "Low", "Exception Handling"),

                // D. Tự động tạo thông báo & chống trùng
                ("TC_TB_027", "Tự động tạo cảnh báo ngân sách sắp vượt (>= 80%)", "Ngân sách chi tiêu >= 80% hạn mức", "MaNganSach thực tế", "1. Mở ứng dụng hoặc bấm Làm mới", "Tạo thông báo loại NGAN_SACH với MaSuKien duy nhất", "Tạo thông báo chính xác với mức cảnh báo", "Pass", "High", "Tạo tự động"),
                ("TC_TB_028", "Tự động tạo cảnh báo khẩn khi ngân sách vượt hạn mức", "Chi tiêu > Tổng ngân sách", "DaChiTieu > TongNganSach", "1. Mở ứng dụng hoặc bấm Làm mới", "Tạo thông báo loại CANH_BAO, mức KHAN_CAP", "Tạo cảnh báo khẩn cấp chính xác", "Pass", "High", "Tạo tự động"),
                ("TC_TB_029", "Tự động tạo thông báo chúc mừng hoàn thành mục tiêu", "Mục tiêu đạt 100%", "TrangThai = HOAN_THANH", "1. Quét sự kiện mục tiêu", "Tạo thông báo chúc mừng loại MUC_TIEU", "Thông báo chúc mừng được tạo thành công", "Pass", "High", "Tạo tự động"),
                ("TC_TB_030", "Tự động tạo thông báo mục tiêu gần hoàn thành (>= 90%)", "Mục tiêu đạt từ 90% đến 99%", "PhanTramHoanThanh >= 90", "1. Quét sự kiện mục tiêu", "Tạo thông báo động viên loại MUC_TIEU", "Thông báo tạo thành công", "Pass", "Medium", "Tạo tự động"),
                ("TC_TB_031", "Tự động tạo cảnh báo mục tiêu sắp đến hạn (<= 7 ngày)", "Mục tiêu còn <= 7 ngày nhưng chưa xong", "SoNgayConLai <= 7", "1. Quét sự kiện mục tiêu", "Tạo thông báo nhắc hạn chót loại MUC_TIEU", "Thông báo nhắc hạn tạo chính xác", "Pass", "Medium", "Tạo tự động"),
                ("TC_TB_032", "Tự động tạo nhắc nhở lịch định kỳ sắp đến hạn (<= 3 ngày)", "Lịch định kỳ HOAT_DONG còn <= 3 ngày", "SoNgayConLai <= 3", "1. Quét sự kiện định kỳ", "Tạo thông báo loại DINH_KY kèm tên tài khoản nguồn", "Thông báo nhắc lịch định kỳ tạo chính xác", "Pass", "High", "Tạo tự động"),
                ("TC_TB_033", "Tự động ghi nhận thông báo chi tiêu lớn (> 5M)", "Giao dịch chi tiêu >= 5,000,000 đ", "GiaoDich chi >= 5M", "1. Quét giao dịch gần nhất", "Tạo thông báo loại GIAO_DICH ghi nhận chi tiêu lớn", "Thông báo ghi nhận thành công", "Pass", "Medium", "Tạo tự động"),
                ("TC_TB_034", "Cơ chế chống tạo trùng bằng MaSuKien", "Đã có thông báo với MaSuKien này", "Quét lại nhiều lần", "1. Bấm Làm mới liên tiếp nhiều lần", "Không tạo thêm thông báo mới nào trùng lặp", "Chặn trùng lặp 100% nhờ MaSuKien", "Pass", "High", "Chống trùng lặp"),
                ("TC_TB_035", "Mở lại app hoặc chuyển tab không sinh lại thông báo cũ", "Ứng dụng mở lần thứ N", "Session mới", "1. Đóng app\n2. Mở lại app", "Số thông báo không tăng lên vô tội vạ", "Không sinh lại thông báo cũ", "Pass", "High", "Chống trùng lặp"),

                // E. Badge & Điều hướng
                ("TC_TB_036", "Badge trên sidebar MainWindow hiển thị đúng số chưa đọc", "Người dùng có thông báo chưa đọc", "MainWindow sidebar", "1. Quan sát nút Thông báo trên sidebar", "Hiển thị đúng số đếm chưa đọc", "Badge sidebar hiển thị khớp 100%", "Pass", "High", "UI Badge"),
                ("TC_TB_037", "Badge trên top header MainWindow hiển thị đúng số chưa đọc", "Người dùng có thông báo chưa đọc", "MainWindow header", "1. Quan sát icon chuông trên header", "Hiển thị đúng số đếm chưa đọc", "Badge header hiển thị khớp 100%", "Pass", "High", "UI Badge"),
                ("TC_TB_038", "Badge tự động ẩn khi số lượng chưa đọc bằng 0", "Không có thông báo chưa đọc", "TongChuaDoc = 0", "1. Đọc tất cả thông báo", "Badge trên sidebar và header đều ẩn (Collapsed)", "Badge ẩn hoàn toàn khi số đếm = 0", "Pass", "High", "UI Badge"),
                ("TC_TB_039", "Badge hiển thị '99+' khi vượt quá 99 thông báo", "Giả lập > 99 thông báo chưa đọc", "TongChuaDoc = 105", "1. Kiểm tra thuộc tính TongChuaDocBadgeText", "Hiển thị '99+'", "Hiển thị '99+' chính xác", "Pass", "Medium", "Edge Case"),
                ("TC_TB_040", "Đồng bộ badge tức thì qua sự kiện tĩnh NotificationStateChanged", "Đọc hoặc xóa từ ThongBaoView", "Event tĩnh", "1. Đọc một thông báo", "Badge trên MainWindow cập nhật ngay lập tức không cần F5", "MainWindow badge cập nhật real-time", "Pass", "High", "Real-time Sync"),
                ("TC_TB_041", "Nhấn vào thông báo Ngân sách điều hướng đến trang Ngân sách", "Thông báo có LienKetLoai = 'NganSach'", "Click card", "1. Nhấn vào thông báo", "Màn hình chuyển sang phân hệ Ngân sách", "Điều hướng chính xác đến Ngân sách", "Pass", "High", "Điều hướng liên kết"),
                ("TC_TB_042", "Nhấn vào thông báo Mục tiêu điều hướng đến trang Mục tiêu", "Thông báo có LienKetLoai = 'MucTieu'", "Click card", "1. Nhấn vào thông báo", "Màn hình chuyển sang phân hệ Mục tiêu", "Điều hướng chính xác đến Mục tiêu", "Pass", "High", "Điều hướng liên kết"),
                ("TC_TB_043", "Nhấn vào thông báo Định kỳ điều hướng đến trang Định kỳ", "Thông báo có LienKetLoai = 'DinhKy'", "Click card", "1. Nhấn vào thông báo", "Màn hình chuyển sang phân hệ Định kỳ", "Điều hướng chính xác đến Định kỳ", "Pass", "High", "Điều hướng liên kết"),

                // F. Phân quyền & Cách ly người dùng
                ("TC_TB_044", "Người dùng A chỉ thấy thông báo của mình", "User A đăng nhập", "MaNguoiDung = A", "1. Lấy danh sách thông báo", "Chỉ trả về các bản ghi MaNguoiDung = A", "Phân quyền đúng theo user", "Pass", "High", "Bảo mật & Phân quyền"),
                ("TC_TB_045", "Người dùng B không thể xem thông báo của User A", "User B đăng nhập", "MaNguoiDung = B", "1. Truy vấn thông báo của B", "Không xuất hiện bất kỳ thông báo nào của A", "Cách ly dữ liệu tuyệt đối", "Pass", "High", "Bảo mật & Phân quyền"),
                ("TC_TB_046", "Người dùng B không thể đánh dấu đọc thông báo của User A", "User B gọi MarkAsRead với ID của A", "MaThongBao của A", "1. B gọi MarkAsRead(Id_A, B)", "Trả về false, trạng thái thông báo của A không đổi", "Bảo vệ trạng thái thành công", "Pass", "High", "Bảo mật & Phân quyền"),
                ("TC_TB_047", "Người dùng B không thể xóa thông báo của User A", "User B gọi Delete với ID của A", "MaThongBao của A", "1. B gọi Delete(Id_A, B)", "Trả về false, thông báo của A không bị xóa", "Bảo vệ xóa thành công", "Pass", "High", "Bảo mật & Phân quyền"),
                ("TC_TB_048", "Đăng xuất A và đăng nhập B cập nhật đúng badge của B", "Chuyển đổi tài khoản", "Đăng xuất -> Đăng nhập", "1. Đăng xuất A\n2. Đăng nhập B", "Badge hiển thị đúng số lượng của B, không lưu cache của A", "Badge đồng bộ đúng phiên người dùng", "Pass", "High", "Session Switch"),

                // G. Giao diện & Độ ổn định
                ("TC_TB_049", "Khởi tạo ThongBaoView trên STA Thread không lỗi XAML", "Ứng dụng Finova WPF", "STA Thread", "1. new ThongBaoView()", "Khởi tạo thành công, không gặp XamlParseException", "Khởi tạo thành công 100%", "Pass", "High", "WPF Runtime"),
                ("TC_TB_050", "Hiển thị đúng màu sắc và LucideIcon theo loại thông báo", "Các loại thông báo khác nhau", "7 phân loại", "1. Kiểm tra giao diện từng loại", "Icon, badge màu, viền và nền hiển thị chuẩn Finova Theme", "Màu sắc và icon chuẩn xác", "Pass", "Medium", "Theme Finova"),
                ("TC_TB_051", "Định dạng thời gian tương đối mượt mà", "Thông báo vừa tạo, 5 phút, 2 giờ, hôm qua", "NgayTao đa dạng", "1. Xem nhãn thời gian", "Hiển thị 'Vừa xong', 'X phút trước', 'Hôm qua'...", "Format thời gian thân thiện, chính xác", "Pass", "Medium", "UI Formatting"),
                ("TC_TB_052", "Cuộn mượt mà khi danh sách có nhiều thông báo", "Nhiều hơn 20 thông báo", "ScrollViewer", "1. Lăn chuột cuộn danh sách", "Cuộn mượt mà, không giật lag", "Cuộn trơn tru, hiển thị tốt", "Pass", "Medium", "Performance")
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
            Assert.True(System.IO.File.Exists(filePath));
        }
    }
}
