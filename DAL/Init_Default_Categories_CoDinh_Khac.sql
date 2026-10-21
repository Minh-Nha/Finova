-- =========================================================================================
-- FINOVA — KHỞI TẠO BỘ DANH MỤC MẶC ĐỊNH THEO 2 NHÓM: CỐ ĐỊNH (CO_DINH) VÀ KHÁC (KHAC)
-- Cơ chế an toàn & Idempotent:
--   - Danh mục mặc định hệ thống có MaNguoiDung IS NULL (tất cả người dùng đều tự động thấy).
--   - Phân chia chính xác 2 nhóm: Cố định (CO_DINH) và Khác (KHAC).
--   - Giữ nguyên Loai = 'CHI' cho toàn bộ các danh mục chi tiêu này.
--   - Không tạo bản sao trùng lặp, chạy lại bao nhiêu lần cũng không sinh thêm dữ liệu trùng.
--   - Tự động map và chuẩn hóa nếu đã có danh mục hệ thống tương đương (VD: 'Nhà cửa' -> 'Tiền nhà').
--   - TUYỆT ĐỐI KHÔNG ghi đè, xóa hoặc sửa danh mục của người dùng (MaNguoiDung IS NOT NULL).
--   - TUYỆT ĐỐI KHÔNG xóa giao dịch, ngân sách hay dữ liệu lịch sử.
-- =========================================================================================

USE [QuanLyTaiChinhAI];
GO

SET NOCOUNT ON;
PRINT N'==> BẮT ĐẦU KHỞI TẠO / ĐỒNG BỘ DANH MỤC MẶC ĐỊNH FINOVA...';

-- Bảng tạm lưu định nghĩa chuẩn 25 danh mục mặc định
IF OBJECT_ID('tempdb..#DanhMucChuan') IS NOT NULL DROP TABLE #DanhMucChuan;
CREATE TABLE #DanhMucChuan (
    TenDanhMuc NVARCHAR(100) NOT NULL,
    NhomDanhMuc VARCHAR(20) NOT NULL,
    BieuTuong VARCHAR(100) NOT NULL,
    TenTuongDuong NVARCHAR(200) NULL
);

-- =========================================================================================
-- 1. NHÓM CỐ ĐỊNH (CO_DINH) - Chi tiêu thiết yếu hoặc thường xuyên
-- =========================================================================================
INSERT INTO #DanhMucChuan (TenDanhMuc, NhomDanhMuc, BieuTuong, TenTuongDuong) VALUES
(N'Tiền nhà',       'CO_DINH', 'house',          N'Nhà cửa|Tiền thuê nhà|Thuê nhà|Nha cua'),
(N'Tiền điện',      'CO_DINH', 'zap',            N'Điện|Tien dien|Dien sinh hoat'),
(N'Tiền nước',      'CO_DINH', 'droplets',       N'Nước|Tien nuoc|Nuoc sinh hoat'),
(N'Internet',       'CO_DINH', 'wifi',           N'Tiền mạng|Mạng|Wifi|Cap quang'),
(N'Điện thoại',     'CO_DINH', 'smartphone',     N'Cước điện thoại|Viễn thông|Dien thoai'),
(N'Học phí',        'CO_DINH', 'graduation-cap', N'Giáo dục|Tien hoc|Hoc phi'),
(N'Bảo hiểm',       'CO_DINH', 'shield-check',   N'Bảo hiểm y tế|Bảo hiểm nhân thọ|Bao hiem'),
(N'Trả góp',        'CO_DINH', 'calendar-clock', N'Vay nợ|Khoản vay|Tra gop'),
(N'Gửi xe',         'CO_DINH', 'parking-circle', N'Vé xe|Bãi xe|Gui xe'),
(N'Phí dịch vụ',    'CO_DINH', 'receipt',        N'Hóa đơn & Dịch vụ|Dịch vụ chung cư|Phi dich vu|Hoa don');

-- =========================================================================================
-- 2. NHÓM KHÁC (KHAC) - Chi tiêu linh hoạt
-- =========================================================================================
INSERT INTO #DanhMucChuan (TenDanhMuc, NhomDanhMuc, BieuTuong, TenTuongDuong) VALUES
(N'Ăn uống',           'KHAC', 'utensils',        N'Nhà hàng|Ăn tiệm|An uong|Com trua'),
(N'Cà phê',            'KHAC', 'coffee',          N'Trà sữa|Đồ uống|Ca phe|Cafe'),
(N'Đi chợ',            'KHAC', 'shopping-basket', N'Siêu thị|Thực phẩm|Di cho|Sieu thi'),
(N'Mua sắm',           'KHAC', 'shopping-bag',    N'Shopping|Tiêu dùng|Mua sam'),
(N'Đi lại',            'KHAC', 'car',             N'Xe buýt|Taxi|Grab|Di lai|Phuong tien'),
(N'Xăng xe',           'KHAC', 'fuel',            N'Nhiên liệu|Do xang|Xang xe'),
(N'Sức khỏe',          'KHAC', 'heart-pulse',     N'Khám bệnh|Bác sĩ|Y tế|Suc khoe'),
(N'Thuốc men',         'KHAC', 'pill',            N'Nhà thuốc|Dược phẩm|Thuoc men|Thuoc'),
(N'Giải trí',          'KHAC', 'gamepad-2',       N'Xem phim|Game|Giai tri|Rap phim'),
(N'Du lịch',           'KHAC', 'plane',           N'Khách sạn|Vé máy bay|Du lich|Nghi duong'),
(N'Làm đẹp',           'KHAC', 'sparkles',        N'Cắt tóc|Spa|Mỹ phẩm|Lam dep|Cham soc'),
(N'Quần áo',           'KHAC', 'shirt',           N'Thời trang|Giày dép|Quan ao|Trang phuc'),
(N'Hiếu hỉ, quà tặng', 'KHAC', 'gift',            N'Quà tặng|Đám cưới|Sinh nhật|Mừng tuổi|Hieu hi'),
(N'Thú cưng',          'KHAC', 'paw-print',       N'Chó mèo|Thú nuôi|Thu cung|Pet'),
(N'Khác',              'KHAC', 'ellipsis',        N'Chi tiêu khác|Linh tinh|Chi khac');

-- =========================================================================================
-- THỰC THI ĐỒNG BỘ VÀ KHỞI TẠO IDEMPOTENT CHO TỪNG DANH MỤC HỆ THỐNG (MaNguoiDung IS NULL)
-- =========================================================================================
DECLARE @Ten NVARCHAR(100);
DECLARE @Nhom VARCHAR(20);
DECLARE @Icon VARCHAR(100);
DECLARE @TuongDuong NVARCHAR(200);

DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
SELECT TenDanhMuc, NhomDanhMuc, BieuTuong, TenTuongDuong FROM #DanhMucChuan;

OPEN cur;
FETCH NEXT FROM cur INTO @Ten, @Nhom, @Icon, @TuongDuong;

WHILE @@FETCH_STATUS = 0
BEGIN
    -- Tìm xem đã có danh mục hệ thống (MaNguoiDung IS NULL) nào tương đương chưa
    DECLARE @ExistingMaDanhMuc INT = NULL;

    SELECT TOP 1 @ExistingMaDanhMuc = MaDanhMuc
    FROM dbo.DanhMuc
    WHERE MaNguoiDung IS NULL
      AND (
          LOWER(LTRIM(RTRIM(TenDanhMuc))) = LOWER(LTRIM(RTRIM(@Ten)))
          OR (@TuongDuong IS NOT NULL AND CHARINDEX(LOWER(LTRIM(RTRIM(TenDanhMuc))), LOWER(@TuongDuong)) > 0)
      )
    ORDER BY CASE WHEN LOWER(LTRIM(RTRIM(TenDanhMuc))) = LOWER(LTRIM(RTRIM(@Ten))) THEN 1 ELSE 2 END, MaDanhMuc ASC;

    IF @ExistingMaDanhMuc IS NOT NULL
    BEGIN
        -- Cập nhật danh mục hệ thống hiện có theo đúng chuẩn mới
        UPDATE dbo.DanhMuc
        SET TenDanhMuc = @Ten,
            NhomDanhMuc = @Nhom,
            Loai = 'CHI',
            BieuTuong = @Icon,
            TrangThai = 1
        WHERE MaDanhMuc = @ExistingMaDanhMuc;

        PRINT N'  [CẬP NHẬT] Đã đồng bộ danh mục hệ thống ID: ' + CAST(@ExistingMaDanhMuc AS NVARCHAR) + N' -> ' + @Ten + N' (Nhóm: ' + @Nhom + N', Icon: ' + @Icon + N')';
    END
    ELSE
    BEGIN
        -- Thêm mới danh mục hệ thống nếu chưa từng tồn tại
        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai)
        VALUES (NULL, @Ten, 'CHI', @Nhom, @Icon, 1);

        PRINT N'  [TẠO MỚI] Đã thêm danh mục hệ thống: ' + @Ten + N' (Nhóm: ' + @Nhom + N', Icon: ' + @Icon + N')';
    END

    FETCH NEXT FROM cur INTO @Ten, @Nhom, @Icon, @TuongDuong;
END

CLOSE cur;
DEALLOCATE cur;

DROP TABLE #DanhMucChuan;

PRINT N'==> HOÀN TẤT ĐỒNG BỘ BỘ DANH MỤC MẶC ĐỊNH FINOVA!';
GO

-- Kiểm tra lại danh sách danh mục hệ thống sau khi khởi tạo
SELECT 
    MaDanhMuc,
    TenDanhMuc,
    Loai,
    NhomDanhMuc,
    BieuTuong,
    TrangThai,
    CASE WHEN MaNguoiDung IS NULL THEN N'Hệ thống (Mặc định)' ELSE N'Cá nhân' END AS PhanLoai
FROM dbo.DanhMuc
WHERE MaNguoiDung IS NULL
ORDER BY NhomDanhMuc ASC, MaDanhMuc ASC;
GO
