/*
    FINOVA - RESET VA SEED DU LIEU KIEM THU DAY DU
    Database : QuanLyTaiChinhAI
    SQL Server

    CANH BAO: Script nay XOA TOAN BO DU LIEU trong tat ca bang nguoi dung
              cua database hien tai, sau do tao lai bo du lieu test.

    Tai khoan test chinh:
      Email    : test@finova.vn
      Mat khau : Finova@123

    Tai khoan test phu (kiem tra cach ly du lieu):
      Email    : demo2@finova.vn
      Mat khau : Finova@123

    Mat khau duoc luu bang SHA-256 legacy ma PasswordHelper cua app ho tro.
*/

USE [QuanLyTaiChinhAI];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

-- Dừng trước khi xóa nếu database chưa được chạy đủ migration hiện tại.
IF DB_NAME() <> N'QuanLyTaiChinhAI'
    THROW 51000, N'Script chỉ được phép chạy trên database QuanLyTaiChinhAI.', 1;

IF OBJECT_ID(N'dbo.NguoiDung', N'U') IS NULL
 OR OBJECT_ID(N'dbo.TaiKhoanTaiChinh', N'U') IS NULL
 OR OBJECT_ID(N'dbo.LichSuSoDuTaiKhoan', N'U') IS NULL
 OR OBJECT_ID(N'dbo.DanhMuc', N'U') IS NULL
 OR OBJECT_ID(N'dbo.NguoiDungDanhMuc', N'U') IS NULL
 OR OBJECT_ID(N'dbo.GiaoDich', N'U') IS NULL
 OR OBJECT_ID(N'dbo.ChuyenTien', N'U') IS NULL
 OR OBJECT_ID(N'dbo.NganSach', N'U') IS NULL
 OR OBJECT_ID(N'dbo.ChiTietNganSach', N'U') IS NULL
 OR OBJECT_ID(N'dbo.MucTieuTaiChinh', N'U') IS NULL
 OR OBJECT_ID(N'dbo.LichSuNapTienMucTieu', N'U') IS NULL
 OR OBJECT_ID(N'dbo.GiaoDichDinhKy', N'U') IS NULL
 OR OBJECT_ID(N'dbo.LichSuThucHienDinhKy', N'U') IS NULL
 OR OBJECT_ID(N'dbo.ThongBao', N'U') IS NULL
 OR OBJECT_ID(N'dbo.AIChatSession', N'U') IS NULL
 OR OBJECT_ID(N'dbo.AIChatMessage', N'U') IS NULL
 OR OBJECT_ID(N'dbo.CaiDatNguoiDung', N'U') IS NULL
    THROW 51001, N'Database chưa có đủ schema Finova hiện tại. Hãy chạy các script migration trước.', 1;
GO

-- IDENTITY_INSERT là trạng thái theo connection và có thể còn ON sau một lần
-- chạy trước bị dừng giữa chừng. Chủ động OFF toàn bộ bảng identity để script
-- luôn chạy lại được ngay trên cùng cửa sổ SSMS.
DECLARE @IdentityCleanupSql NVARCHAR(MAX) = N'';
SELECT @IdentityCleanupSql = STRING_AGG(CAST(
    N'SET IDENTITY_INSERT '
    + QUOTENAME(SCHEMA_NAME(t.schema_id)) + N'.' + QUOTENAME(t.name)
    + N' OFF;' AS NVARCHAR(MAX)), CHAR(13) + CHAR(10))
FROM sys.tables AS t
WHERE t.is_ms_shipped = 0
  AND EXISTS (SELECT 1 FROM sys.identity_columns AS ic WHERE ic.object_id = t.object_id);

IF NULLIF(@IdentityCleanupSql, N'') IS NOT NULL
    EXEC sys.sp_executesql @IdentityCleanupSql;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    PRINT N'1/4 - Vô hiệu hóa khóa ngoại và xóa toàn bộ dữ liệu...';

    DECLARE @Sql NVARCHAR(MAX) = N'';

    SELECT @Sql = STRING_AGG(CAST(
        N'ALTER TABLE ' + QUOTENAME(SCHEMA_NAME(t.schema_id)) + N'.' + QUOTENAME(t.name)
        + N' NOCHECK CONSTRAINT ALL;' AS NVARCHAR(MAX)), CHAR(13) + CHAR(10))
    FROM sys.tables AS t
    WHERE t.is_ms_shipped = 0;
    EXEC sys.sp_executesql @Sql;

    SET @Sql = N'';
    SELECT @Sql = STRING_AGG(CAST(
        N'DELETE FROM ' + QUOTENAME(SCHEMA_NAME(t.schema_id)) + N'.' + QUOTENAME(t.name) + N';' AS NVARCHAR(MAX)),
        CHAR(13) + CHAR(10))
    FROM sys.tables AS t
    WHERE t.is_ms_shipped = 0;
    EXEC sys.sp_executesql @Sql;

    SET @Sql = N'';
    SELECT @Sql = STRING_AGG(CAST(
        N'DBCC CHECKIDENT (''' + QUOTENAME(SCHEMA_NAME(t.schema_id)) + N'.' + QUOTENAME(t.name)
        + N''', RESEED, 0) WITH NO_INFOMSGS;' AS NVARCHAR(MAX)), CHAR(13) + CHAR(10))
    FROM sys.tables AS t
    WHERE t.is_ms_shipped = 0
      AND EXISTS (SELECT 1 FROM sys.identity_columns ic WHERE ic.object_id = t.object_id);
    EXEC sys.sp_executesql @Sql;

    PRINT N'2/4 - Tạo người dùng, tài khoản và danh mục...';

    -- Chốt an toàn cho trường hợp connection SSMS giữ trạng thái này từ một
    -- batch cũ. Đây là bảng được SQL Server báo đang ON trong thực tế.
    SET IDENTITY_INSERT dbo.TaiKhoanTaiChinh OFF;
    SET IDENTITY_INSERT dbo.NguoiDung ON;
    INSERT dbo.NguoiDung
        (MaNguoiDung, HoTen, Email, MatKhau, SoDienThoai, NgayTao, TrangThai)
    VALUES
        (1, N'Finova Test User', 'test@finova.vn',
         '22ddfda51934e226b8113b18382d43849dfdf4d5aea844dfe45c08f28f65ca4a',
         '0901234567', DATEADD(DAY, -400, GETDATE()), 1),
        (2, N'Người dùng kiểm tra 2', 'demo2@finova.vn',
         '22ddfda51934e226b8113b18382d43849dfdf4d5aea844dfe45c08f28f65ca4a',
         '0912345678', DATEADD(DAY, -60, GETDATE()), 1),
        (3, N'Tài khoản đã khóa', 'locked@finova.vn',
         '22ddfda51934e226b8113b18382d43849dfdf4d5aea844dfe45c08f28f65ca4a',
         NULL, DATEADD(DAY, -30, GETDATE()), 0);
    SET IDENTITY_INSERT dbo.NguoiDung OFF;

    SET IDENTITY_INSERT dbo.TaiKhoanTaiChinh ON;
    INSERT dbo.TaiKhoanTaiChinh
        (MaTaiKhoan, MaNguoiDung, TenTaiKhoan, LoaiTaiKhoan, TenNganHang,
         SoTaiKhoan, SoDu, LoaiTien, NgayTao, TrangThai)
    VALUES
        (1, 1, N'Tiền mặt tại ví', N'Tiền mặt', NULL, NULL,
         2850000, 'VND', DATEADD(DAY, -365, GETDATE()), 1),
        (2, 1, N'Vietcombank Visa Platinum', N'Ngân hàng', N'Vietcombank', '0123456789',
         42750000, 'VND', DATEADD(DAY, -340, GETDATE()), 1),
        (3, 1, N'MB Bank Priority', N'Ngân hàng', N'MB Bank', '6868988888',
         21500000, 'VND', DATEADD(DAY, -280, GETDATE()), 1),
        (4, 1, N'Ví điện tử MoMo', N'Ví điện tử', N'MoMo', '0901234567',
         2435000, 'VND', DATEADD(DAY, -210, GETDATE()), 1),
        (5, 1, N'Ví ZaloPay PayLater', N'Ví điện tử', N'ZaloPay', '0901234568',
         7410000, 'VND', DATEADD(DAY, -170, GETDATE()), 1),
        (6, 1, N'Tài khoản tiết kiệm cũ', N'Ngân hàng', N'ACB', '9988776655',
         0, 'VND', DATEADD(DAY, -500, GETDATE()), 0),
        (7, 2, N'Tài khoản Demo 2', N'Ngân hàng', N'Techcombank', '1900112233',
         9000000, 'VND', DATEADD(DAY, -50, GETDATE()), 1);
    SET IDENTITY_INSERT dbo.TaiKhoanTaiChinh OFF;

    INSERT dbo.LichSuSoDuTaiKhoan
        (MaNguoiDung, MaTaiKhoan, LoaiBienDong, SoTien, SoDuTruoc, SoDuSau, GhiChu, NgayTao)
    VALUES
        (1,1,'SO_DU_BAN_DAU',2850000,0,2850000,N'Số dư tiền mặt ban đầu',DATEADD(DAY,-365,SYSDATETIME())),
        (1,2,'SO_DU_BAN_DAU',42750000,0,42750000,N'Số dư Vietcombank ban đầu',DATEADD(DAY,-340,SYSDATETIME())),
        (1,3,'SO_DU_BAN_DAU',21500000,0,21500000,N'Số dư MB Bank ban đầu',DATEADD(DAY,-280,SYSDATETIME())),
        (1,4,'SO_DU_BAN_DAU',2435000,0,2435000,N'Số dư MoMo ban đầu',DATEADD(DAY,-210,SYSDATETIME())),
        (1,5,'SO_DU_BAN_DAU',7410000,0,7410000,N'Số dư ZaloPay ban đầu',DATEADD(DAY,-170,SYSDATETIME())),
        (1,2,'NAP_TIEN',5000000,37750000,42750000,N'Nạp tiền kiểm thử',DATEADD(DAY,-8,SYSDATETIME())),
        (1,1,'RUT_TIEN',500000,3350000,2850000,N'Rút tiền kiểm thử',DATEADD(DAY,-3,SYSDATETIME())),
        (2,7,'SO_DU_BAN_DAU',9000000,0,9000000,N'Số dư người dùng Demo 2',DATEADD(DAY,-50,SYSDATETIME()));

    SET IDENTITY_INSERT dbo.DanhMuc ON;
    INSERT dbo.DanhMuc
        (MaDanhMuc, MaNguoiDung, TenDanhMuc, BieuTuong, TrangThai, NhomDanhMuc)
    VALUES
        (1,  NULL, N'Lương & Thưởng',       'badge-dollar-sign', 1, 'CO_DINH'),
        (2,  NULL, N'Ăn uống',              'utensils',          1, 'KHAC'),
        (3,  NULL, N'Mua sắm',              'shopping-bag',      1, 'KHAC'),
        (4,  NULL, N'Di chuyển',             'car-front',         1, 'KHAC'),
        (5,  NULL, N'Tiền nhà',              'house',             1, 'CO_DINH'),
        (6,  NULL, N'Tiền điện',             'zap',               1, 'CO_DINH'),
        (7,  NULL, N'Tiền nước',             'droplets',          1, 'CO_DINH'),
        (8,  NULL, N'Internet',              'wifi',              1, 'CO_DINH'),
        (9,  NULL, N'Giải trí',              'gamepad-2',         1, 'KHAC'),
        (10, NULL, N'Sức khỏe',              'heart-pulse',       1, 'KHAC'),
        (11, NULL, N'Giáo dục',              'graduation-cap',    1, 'KHAC'),
        (12, NULL, N'Bảo hiểm',              'shield-check',      1, 'CO_DINH'),
        (13, 1,    N'Cà phê cùng bạn',       'coffee',            1, 'KHAC'),
        (14, 1,    N'Nuôi thú cưng',         'paw-print',         1, 'KHAC'),
        (15, 1,    N'Freelance',             'briefcase-business',1, 'KHAC'),
        (16, 1,    N'Quà tặng gia đình',     'gift',              1, 'KHAC'),
        (17, 1,    N'Danh mục đã ẩn',        'archive',           0, 'KHAC'),
        (18, 2,    N'Chi tiêu riêng Demo 2', 'wallet-cards',      1, 'KHAC');
    SET IDENTITY_INSERT dbo.DanhMuc OFF;

    UPDATE dbo.DanhMuc
    SET ApDungNganSach = CASE WHEN MaDanhMuc IN (1,15) THEN 0 ELSE 1 END;

    INSERT dbo.NguoiDungDanhMuc (MaNguoiDung, MaDanhMuc, TrangThai, NgayCapNhat)
    VALUES
        (1,1,1,SYSDATETIME()), (1,2,1,SYSDATETIME()), (1,3,1,SYSDATETIME()),
        (1,4,1,SYSDATETIME()), (1,5,1,SYSDATETIME()), (1,6,1,SYSDATETIME()),
        (1,7,1,SYSDATETIME()), (1,8,1,SYSDATETIME()), (1,9,1,SYSDATETIME()),
        (1,10,1,SYSDATETIME()), (1,11,1,SYSDATETIME()), (1,12,0,SYSDATETIME()),
        (2,1,1,SYSDATETIME()), (2,2,1,SYSDATETIME()), (2,3,1,SYSDATETIME());

    PRINT N'3/4 - Tạo giao dịch, ngân sách, mục tiêu, định kỳ và lịch sử...';

    SET IDENTITY_INSERT dbo.GiaoDich ON;
    INSERT dbo.GiaoDich
        (MaGiaoDich, MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich,
         NoiDung, NgayGiaoDich, Nguon, NgayTao, NgayCapNhat, TrangThai)
    VALUES
        (1,  1, 2, 1,  35000000, 'THU', N'Lương tháng hiện tại',          DATEADD(DAY,-14,GETDATE()), 'NHAP_TAY', DATEADD(DAY,-14,GETDATE()), NULL, 1),
        (2,  1, 1, 2,    85000, 'CHI', N'Ăn sáng và cà phê',             DATEADD(DAY,-13,GETDATE()), 'NHAP_TAY', DATEADD(DAY,-13,GETDATE()), NULL, 1),
        (3,  1, 2, 5,  9500000, 'CHI', N'Thanh toán tiền thuê căn hộ',   DATEADD(DAY,-12,GETDATE()), 'NHAP_TAY', DATEADD(DAY,-12,GETDATE()), NULL, 1),
        (4,  1, 2, 6,   820000, 'CHI', N'Hóa đơn điện',                  DATEADD(DAY,-11,GETDATE()), 'NHAP_TAY', DATEADD(DAY,-11,GETDATE()), NULL, 1),
        (5,  1, 2, 7,   310000, 'CHI', N'Hóa đơn nước',                  DATEADD(DAY,-11,GETDATE()), 'NHAP_TAY', DATEADD(DAY,-11,GETDATE()), NULL, 1),
        (6,  1, 4, 8,   260000, 'CHI', N'Gói Internet gia đình',         DATEADD(DAY,-10,GETDATE()), 'NHAP_TAY', DATEADD(DAY,-10,GETDATE()), NULL, 1),
        (7,  1, 5, 3,  1250000, 'CHI', N'Mua quần áo',                   DATEADD(DAY,-9,GETDATE()),  'NHAP_TAY', DATEADD(DAY,-9,GETDATE()),  NULL, 1),
        (8,  1, 1, 4,   180000, 'CHI', N'Đổ xăng',                       DATEADD(DAY,-8,GETDATE()),  'NHAP_TAY', DATEADD(DAY,-8,GETDATE()),  NULL, 1),
        (9,  1, 4, 9,   199000, 'CHI', N'Netflix',                       DATEADD(DAY,-7,GETDATE()),  'API',      DATEADD(DAY,-7,GETDATE()),  NULL, 1),
        (10, 1, 2, 10,  650000, 'CHI', N'Khám sức khỏe định kỳ',         DATEADD(DAY,-6,GETDATE()),  'NHAP_TAY', DATEADD(DAY,-6,GETDATE()),  NULL, 1),
        (11, 1, 3, 11, 1200000, 'CHI', N'Mua khóa học lập trình',        DATEADD(DAY,-5,GETDATE()),  'NHAP_TAY', DATEADD(DAY,-5,GETDATE()),  NULL, 1),
        (12, 1, 1, 13,  145000, 'CHI', N'Cà phê cuối tuần',              DATEADD(DAY,-4,GETDATE()),  'NHAP_TAY', DATEADD(DAY,-4,GETDATE()),  NULL, 1),
        (13, 1, 2, 15, 6500000, 'THU', N'Thu nhập dự án freelance',      DATEADD(DAY,-3,GETDATE()),  'NHAP_TAY', DATEADD(DAY,-3,GETDATE()),  NULL, 1),
        (14, 1, 4, 14,  420000, 'CHI', N'Mua thức ăn cho mèo',           DATEADD(DAY,-2,GETDATE()),  'NHAP_TAY', DATEADD(DAY,-2,GETDATE()),  NULL, 1),
        (15, 1, 1, 2,   120000, 'CHI', N'Ăn trưa văn phòng',             DATEADD(HOUR,-6,GETDATE()), 'NHAP_TAY', DATEADD(HOUR,-6,GETDATE()), NULL, 1),
        (16, 1, 2, 1, 35000000, 'THU', N'Lương tháng trước',             DATEADD(MONTH,-1,DATEADD(DAY,-14,GETDATE())), 'NHAP_TAY', DATEADD(MONTH,-1,GETDATE()), NULL, 1),
        (17, 1, 2, 5,  9500000, 'CHI', N'Tiền thuê nhà tháng trước',     DATEADD(MONTH,-1,DATEADD(DAY,-12,GETDATE())), 'NHAP_TAY', DATEADD(MONTH,-1,GETDATE()), NULL, 1),
        (18, 1, 1, 2,  2350000, 'CHI', N'Chi phí ăn uống tháng trước',   DATEADD(MONTH,-1,DATEADD(DAY,-5,GETDATE())),  'NHAP_TAY', DATEADD(MONTH,-1,GETDATE()), NULL, 1),
        (19, 1, 3, 12,  500000, 'CHI', N'Đóng tiền bảo hiểm',            DATEADD(MONTH,-1,DATEADD(DAY,-3,GETDATE())),  'NHAP_TAY', DATEADD(MONTH,-1,GETDATE()), NULL, 1),
        (20, 1, 2, 1, 33000000, 'THU', N'Lương hai tháng trước',         DATEADD(MONTH,-2,DATEADD(DAY,-14,GETDATE())), 'NHAP_TAY', DATEADD(MONTH,-2,GETDATE()), NULL, 1),
        (21, 1, 2, 3,  4800000, 'CHI', N'Mua điện thoại',                DATEADD(MONTH,-2,DATEADD(DAY,-7,GETDATE())),  'NHAP_TAY', DATEADD(MONTH,-2,GETDATE()), NULL, 1),
        (22, 1, 1, 17,   50000, 'CHI', N'Giao dịch đã xóa mềm',          DATEADD(DAY,-1,GETDATE()), 'NHAP_TAY', DATEADD(DAY,-1,GETDATE()), NULL, 0),
        (23, 2, 7, 1,  9000000, 'THU', N'Lương người dùng Demo 2',       DATEADD(DAY,-10,GETDATE()), 'NHAP_TAY', DATEADD(DAY,-10,GETDATE()), NULL, 1),
        (24, 2, 7,18,   350000, 'CHI', N'Chi tiêu riêng Demo 2',         DATEADD(DAY,-3,GETDATE()),  'NHAP_TAY', DATEADD(DAY,-3,GETDATE()),  NULL, 1);
    SET IDENTITY_INSERT dbo.GiaoDich OFF;

    SET IDENTITY_INSERT dbo.ChuyenTien ON;
    INSERT dbo.ChuyenTien
        (MaChuyenTien, MaNguoiDung, TaiKhoanNguon, TaiKhoanDich, SoTien, NgayChuyen, NoiDung, NgayTao)
    VALUES
        (1, 1, 2, 4, 2000000, DATEADD(DAY,-9,GETDATE()), N'Nạp tiền vào ví MoMo', DATEADD(DAY,-9,GETDATE())),
        (2, 1, 3, 5, 3000000, DATEADD(DAY,-5,GETDATE()), N'Bổ sung số dư ZaloPay', DATEADD(DAY,-5,GETDATE())),
        (3, 1, 2, 3, 5000000, DATEADD(DAY,-2,GETDATE()), N'Chuyển sang tài khoản chi tiêu', DATEADD(DAY,-2,GETDATE()));
    SET IDENTITY_INSERT dbo.ChuyenTien OFF;

    SET IDENTITY_INSERT dbo.NganSach ON;
    INSERT dbo.NganSach
        (MaNganSach, MaNguoiDung, TenNganSach, NgayBatDau, NgayKetThuc, TongNganSach, NgayTao, TrangThai, ChuKy)
    VALUES
        (1, 1, N'Ăn uống tháng hiện tại', DATEFROMPARTS(YEAR(GETDATE()),MONTH(GETDATE()),1), EOMONTH(GETDATE()), 3500000, DATEFROMPARTS(YEAR(GETDATE()),MONTH(GETDATE()),1), 1, 'THANG'),
        (2, 1, N'Mua sắm tháng hiện tại', DATEFROMPARTS(YEAR(GETDATE()),MONTH(GETDATE()),1), EOMONTH(GETDATE()), 2500000, DATEFROMPARTS(YEAR(GETDATE()),MONTH(GETDATE()),1), 1, 'THANG'),
        (3, 1, N'Tiền nhà tháng hiện tại', DATEFROMPARTS(YEAR(GETDATE()),MONTH(GETDATE()),1), EOMONTH(GETDATE()), 8000000, DATEFROMPARTS(YEAR(GETDATE()),MONTH(GETDATE()),1), 1, 'THANG'),
        (4, 1, N'Ăn uống tháng trước', DATEADD(MONTH,-1,DATEFROMPARTS(YEAR(GETDATE()),MONTH(GETDATE()),1)), EOMONTH(GETDATE(),-1), 3000000, DATEADD(MONTH,-1,GETDATE()), 1, 'THANG'),
        (5, 1, N'Giải trí tháng tới', DATEADD(MONTH,1,DATEFROMPARTS(YEAR(GETDATE()),MONTH(GETDATE()),1)), EOMONTH(GETDATE(),1), 2000000, GETDATE(), 1, 'THANG'),
        (6, 1, N'Ngân sách đã ngưng', DATEADD(MONTH,-3,DATEFROMPARTS(YEAR(GETDATE()),MONTH(GETDATE()),1)), EOMONTH(GETDATE(),-3), 1500000, DATEADD(MONTH,-3,GETDATE()), 0, 'THANG'),
        (7, 2, N'Ngân sách Demo 2', DATEFROMPARTS(YEAR(GETDATE()),MONTH(GETDATE()),1), EOMONTH(GETDATE()), 5000000, GETDATE(), 1, 'THANG');
    SET IDENTITY_INSERT dbo.NganSach OFF;

    SET IDENTITY_INSERT dbo.ChiTietNganSach ON;
    INSERT dbo.ChiTietNganSach (MaChiTiet, MaNganSach, MaDanhMuc, HanMuc)
    VALUES
        (1,1,2,3500000),
        (2,2,3,2500000),
        (3,3,5,8000000),
        (4,4,2,3000000),
        (5,5,9,2000000),
        (6,6,13,1500000),
        (7,7,18,5000000);
    SET IDENTITY_INSERT dbo.ChiTietNganSach OFF;

    SET IDENTITY_INSERT dbo.MucTieuTaiChinh ON;
    INSERT dbo.MucTieuTaiChinh
        (MaMucTieu, MaNguoiDung, TenMucTieu, MoTa, SoTienMucTieu, SoTienHienTai,
         NgayBatDau, HanHoanThanh, TrangThai, NgayTao, MauSac, MucDoUuTien, SoTienMoiThang)
    VALUES
        (1,1,N'Quỹ khẩn cấp',N'Dự phòng sáu tháng chi tiêu',120000000,42000000,DATEADD(MONTH,-6,CAST(GETDATE() AS date)),DATEADD(MONTH,12,CAST(GETDATE() AS date)),'DANG_THUC_HIEN',DATEADD(MONTH,-6,GETDATE()),'#E8472A',N'Cao',6500000),
        (2,1,N'Mua MacBook',N'Phục vụ công việc và học tập',45000000,18000000,DATEADD(MONTH,-3,CAST(GETDATE() AS date)),DATEADD(MONTH,6,CAST(GETDATE() AS date)),'DANG_THUC_HIEN',DATEADD(MONTH,-3,GETDATE()),'#7C3AED',N'Trung bình',4500000),
        (3,1,N'Chuyến đi Đà Lạt',N'Mục tiêu ngắn hạn đã hoàn thành',8000000,8000000,DATEADD(MONTH,-5,CAST(GETDATE() AS date)),DATEADD(MONTH,-1,CAST(GETDATE() AS date)),'HOAN_THANH',DATEADD(MONTH,-5,GETDATE()),'#10B981',N'Thấp',2000000),
        (4,1,N'Học chứng chỉ quốc tế',N'Đang tạm dừng để ưu tiên quỹ khẩn cấp',30000000,6000000,DATEADD(MONTH,-2,CAST(GETDATE() AS date)),DATEADD(MONTH,10,CAST(GETDATE() AS date)),'TAM_DUNG',DATEADD(MONTH,-2,GETDATE()),'#0EA5E9',N'Trung bình',2500000),
        (5,1,N'Mua xe máy mới',N'Mục tiêu đã hủy',60000000,5000000,DATEADD(MONTH,-8,CAST(GETDATE() AS date)),DATEADD(MONTH,8,CAST(GETDATE() AS date)),'DA_HUY',DATEADD(MONTH,-8,GETDATE()),'#64748B',N'Thấp',3500000),
        (6,2,N'Quỹ Demo 2',N'Dữ liệu thuộc người dùng khác',20000000,2000000,DATEADD(MONTH,-1,CAST(GETDATE() AS date)),DATEADD(MONTH,8,CAST(GETDATE() AS date)),'DANG_THUC_HIEN',DATEADD(MONTH,-1,GETDATE()),'#F59E0B',N'Cao',2000000);
    SET IDENTITY_INSERT dbo.MucTieuTaiChinh OFF;

    SET IDENTITY_INSERT dbo.LichSuNapTienMucTieu ON;
    INSERT dbo.LichSuNapTienMucTieu (MaLichSu, MaMucTieu, MaNguoiDung, SoTienNap, NgayNap, GhiChu)
    VALUES
        (1,1,1,15000000,DATEADD(MONTH,-5,GETDATE()),N'Khởi tạo quỹ'),
        (2,1,1,12000000,DATEADD(MONTH,-3,GETDATE()),N'Trích từ lương'),
        (3,1,1,15000000,DATEADD(MONTH,-1,GETDATE()),N'Trích từ thưởng'),
        (4,2,1,10000000,DATEADD(MONTH,-2,GETDATE()),N'Tiết kiệm tháng đầu'),
        (5,2,1, 8000000,DATEADD(DAY,-10,GETDATE()),N'Bổ sung mục tiêu'),
        (6,3,1, 8000000,DATEADD(MONTH,-2,GETDATE()),N'Hoàn thành mục tiêu'),
        (7,4,1, 6000000,DATEADD(MONTH,-1,GETDATE()),N'Đợt nạp đầu tiên'),
        (8,5,1, 5000000,DATEADD(MONTH,-6,GETDATE()),N'Khoản cũ'),
        (9,6,2, 2000000,DATEADD(DAY,-7,GETDATE()),N'Dữ liệu người dùng 2');
    SET IDENTITY_INSERT dbo.LichSuNapTienMucTieu OFF;

    SET IDENTITY_INSERT dbo.GiaoDichDinhKy ON;
    INSERT dbo.GiaoDichDinhKy
        (MaDinhKy, MaNguoiDung, MaTaiKhoan, MaDanhMuc, TenGiaoDich, SoTien, Loai, TanSuat,
         NgayBatDau, NgayTiepTheo, NgayKetThuc, TrangThai, TaiKhoanDich, GhiChu,
         SoLanDaThucHien, TongSoLanLap, TrangThaiText)
    VALUES
        (1,1,2,1,N'Lương hàng tháng',35000000,'THU','HANG_THANG',DATEADD(MONTH,-5,CAST(GETDATE() AS date)),DATEADD(MONTH,1,CAST(GETDATE() AS date)),NULL,1,NULL,N'Tự động ghi nhận lương',5,NULL,'HOAT_DONG'),
        (2,1,2,5,N'Thanh toán tiền thuê căn hộ',9500000,'CHI','HANG_THANG',DATEADD(MONTH,-5,CAST(GETDATE() AS date)),DATEADD(MONTH,1,CAST(GETDATE() AS date)),NULL,1,NULL,N'Thanh toán ngày đầu tháng',5,NULL,'HOAT_DONG'),
        (3,1,4,9,N'Gói giải trí trực tuyến Netflix',199000,'CHI','HANG_THANG',DATEADD(MONTH,-3,CAST(GETDATE() AS date)),DATEADD(MONTH,1,CAST(GETDATE() AS date)),NULL,1,NULL,N'Thanh toán qua MoMo',3,12,'HOAT_DONG'),
        (4,1,3,12,N'Đóng tiền bảo hiểm',500000,'CHI','HANG_THANG',DATEADD(MONTH,-4,CAST(GETDATE() AS date)),DATEADD(MONTH,1,CAST(GETDATE() AS date)),NULL,0,NULL,N'Tạm dừng theo yêu cầu',4,12,'TAM_DUNG'),
        (5,1,2,NULL,N'Chuyển tiền tiết kiệm',3000000,'CHUYEN_TIEN','HANG_THANG',DATEADD(MONTH,-2,CAST(GETDATE() AS date)),DATEADD(MONTH,1,CAST(GETDATE() AS date)),NULL,1,3,N'Chuyển nội bộ mỗi tháng',2,NULL,'HOAT_DONG'),
        (6,1,1,13,N'Ngân sách cà phê tuần',250000,'CHI','HANG_TUAN',DATEADD(MONTH,-2,CAST(GETDATE() AS date)),DATEADD(DAY,7,CAST(GETDATE() AS date)),DATEADD(DAY,-1,CAST(GETDATE() AS date)),0,NULL,N'Lịch đã kết thúc',8,8,'DA_KET_THUC'),
        (7,1,1,2,N'Ăn trưa hằng ngày',80000,'CHI','HANG_NGAY',DATEADD(DAY,-5,CAST(GETDATE() AS date)),DATEADD(DAY,1,CAST(GETDATE() AS date)),DATEADD(DAY,20,CAST(GETDATE() AS date)),1,NULL,N'Test tần suất hằng ngày',5,25,'HOAT_DONG'),
        (8,1,2,12,N'Gia hạn bảo hiểm năm',6000000,'CHI','HANG_NAM',DATEADD(YEAR,-1,CAST(GETDATE() AS date)),DATEADD(YEAR,1,CAST(GETDATE() AS date)),DATEADD(YEAR,3,CAST(GETDATE() AS date)),1,NULL,N'Test tần suất hằng năm',1,4,'HOAT_DONG');
    SET IDENTITY_INSERT dbo.GiaoDichDinhKy OFF;

    SET IDENTITY_INSERT dbo.LichSuThucHienDinhKy ON;
    INSERT dbo.LichSuThucHienDinhKy
        (MaLichSu, MaDinhKy, MaGiaoDich, MaChuyenTien, NgayThucHien, KyThucHien, SoTien, TrangThai, GhiChuLoi)
    VALUES
        (1,1,16,NULL,DATEADD(MONTH,-1,GETDATE()),DATEADD(MONTH,-1,CAST(GETDATE() AS date)),35000000,'THANH_CONG',NULL),
        (2,2,17,NULL,DATEADD(MONTH,-1,GETDATE()),DATEADD(MONTH,-1,CAST(GETDATE() AS date)), 9500000,'THANH_CONG',NULL),
        (3,3, 9,NULL,DATEADD(DAY,-7,GETDATE()),DATEADD(DAY,-7,CAST(GETDATE() AS date)), 199000,'THANH_CONG',NULL),
        (4,5,NULL,3,DATEADD(DAY,-2,GETDATE()),DATEADD(DAY,-2,CAST(GETDATE() AS date)),3000000,'THANH_CONG',NULL),
        (5,4,NULL,NULL,DATEADD(MONTH,-1,GETDATE()),DATEADD(MONTH,-1,CAST(GETDATE() AS date)),500000,'THAT_BAI',N'Tài khoản không đủ số dư tại thời điểm xử lý');
    SET IDENTITY_INSERT dbo.LichSuThucHienDinhKy OFF;

    PRINT N'4/4 - Tạo thông báo, dữ liệu AI, token và bật lại ràng buộc...';

    SET IDENTITY_INSERT dbo.ThongBao ON;
    INSERT dbo.ThongBao
        (MaThongBao, MaNguoiDung, TieuDe, NoiDung, LoaiThongBao, DaDoc, NgayTao, DaXoa,
         LienKetLoai, LienKetId, MaSuKien, MucDoUuTien)
    VALUES
        (1,1,N'Ngân sách ăn uống sắp chạm ngưỡng',N'Bạn đã sử dụng phần lớn ngân sách ăn uống tháng này.','NGAN_SACH',0,DATEADD(HOUR,-2,GETDATE()),0,'NganSach',1,'SEED-BUDGET-1','CANH_BAO'),
        (2,1,N'Mục tiêu đang tiến triển tốt',N'Quỹ khẩn cấp đã đạt 35% kế hoạch.','MUC_TIEU',0,DATEADD(DAY,-1,GETDATE()),0,'MucTieu',1,'SEED-GOAL-1','THUONG'),
        (3,1,N'Sắp đến lịch thanh toán',N'Netflix sẽ được thanh toán trong kỳ tiếp theo.','DINH_KY',1,DATEADD(DAY,-2,GETDATE()),0,'DinhKy',3,'SEED-RECUR-3','THUONG'),
        (4,1,N'Gợi ý từ Finova AI',N'Bạn có thể giảm chi mua sắm để tăng tốc quỹ khẩn cấp.','GOI_Y_AI',0,DATEADD(DAY,-3,GETDATE()),0,NULL,NULL,'SEED-AI-1','THUONG'),
        (5,1,N'Giao dịch giá trị lớn',N'Phát hiện giao dịch tiền thuê nhà 9.500.000 đ.','GIAO_DICH',1,DATEADD(DAY,-12,GETDATE()),0,'GiaoDich',3,'SEED-TX-3','CANH_BAO'),
        (6,1,N'Cảnh báo bảo mật',N'Đây là thông báo khẩn cấp mẫu để kiểm thử giao diện.','CANH_BAO',0,DATEADD(MINUTE,-30,GETDATE()),0,NULL,NULL,'SEED-WARN-1','KHAN_CAP'),
        (7,1,N'Chào mừng trở lại Finova',N'Dữ liệu thử nghiệm đã sẵn sàng.','HE_THONG',1,DATEADD(DAY,-5,GETDATE()),0,NULL,NULL,'SEED-SYSTEM-1','THUONG'),
        (8,1,N'Thông báo đã xóa',N'Bản ghi này dùng để kiểm tra xóa mềm.','HE_THONG',1,DATEADD(DAY,-20,GETDATE()),1,NULL,NULL,'SEED-DELETED-1','THUONG'),
        (9,2,N'Thông báo Demo 2',N'Dữ liệu thông báo thuộc người dùng khác.','HE_THONG',0,GETDATE(),0,NULL,NULL,'SEED-USER2-1','THUONG');
    SET IDENTITY_INSERT dbo.ThongBao OFF;

    SET IDENTITY_INSERT dbo.CuocTroChuyenAI ON;
    INSERT dbo.CuocTroChuyenAI (MaCuocTroChuyen, MaNguoiDung, TieuDe, NgayTao, NgayCapNhat)
    VALUES
        (1,1,N'Phân tích chi tiêu tháng này',DATEADD(DAY,-4,GETDATE()),DATEADD(DAY,-4,GETDATE())),
        (2,1,N'Lập kế hoạch quỹ khẩn cấp',DATEADD(DAY,-2,GETDATE()),DATEADD(DAY,-2,GETDATE())),
        (3,2,N'Cuộc trò chuyện Demo 2',DATEADD(DAY,-1,GETDATE()),DATEADD(DAY,-1,GETDATE()));
    SET IDENTITY_INSERT dbo.CuocTroChuyenAI OFF;

    SET IDENTITY_INSERT dbo.TinNhanAI ON;
    INSERT dbo.TinNhanAI (MaTinNhan, MaCuocTroChuyen, VaiTro, NoiDung, NgayTao)
    VALUES
        (1,1,'NGUOI_DUNG',N'Hãy phân tích chi tiêu tháng này của tôi.',DATEADD(DAY,-4,GETDATE())),
        (2,1,'AI',N'Chi phí lớn nhất hiện tại là tiền nhà, tiếp theo là mua sắm và giáo dục. Bạn nên theo dõi ngân sách ăn uống trong phần còn lại của tháng.',DATEADD(MINUTE,2,DATEADD(DAY,-4,GETDATE()))),
        (3,2,'NGUOI_DUNG',N'Tôi cần bao lâu để hoàn thành quỹ khẩn cấp?',DATEADD(DAY,-2,GETDATE())),
        (4,2,'AI',N'Với mức đóng góp 6.500.000 đ mỗi tháng, bạn cần khoảng 12 tháng nữa để đạt mục tiêu hiện tại.',DATEADD(MINUTE,2,DATEADD(DAY,-2,GETDATE()))),
        (5,3,'NGUOI_DUNG',N'Đây là dữ liệu kiểm tra cách ly người dùng.',DATEADD(DAY,-1,GETDATE())),
        (6,3,'AI',N'Tôi chỉ sử dụng dữ liệu tài chính thuộc tài khoản Demo 2.',DATEADD(MINUTE,1,DATEADD(DAY,-1,GETDATE())));
    SET IDENTITY_INSERT dbo.TinNhanAI OFF;

    -- Lịch sử chat mới, gồm đủ hai provider GPT và OLLAMA.
    INSERT dbo.AIChatSession
        (MaPhien, MaNguoiDung, TieuDe, Provider, Model, NgayTao, NgayCapNhat, DaXoa)
    VALUES
        ('11111111111111111111111111111111',1,N'Phân tích bằng GPT','GPT','gpt-4o-mini',DATEADD(DAY,-3,SYSDATETIME()),DATEADD(DAY,-3,SYSDATETIME()),0),
        ('22222222222222222222222222222222',1,N'Tư vấn bằng Ollama','OLLAMA','llama3.2',DATEADD(DAY,-1,SYSDATETIME()),DATEADD(DAY,-1,SYSDATETIME()),0),
        ('33333333333333333333333333333333',2,N'Chat của Demo 2','GPT','gpt-4o-mini',DATEADD(HOUR,-5,SYSDATETIME()),DATEADD(HOUR,-5,SYSDATETIME()),0);

    SET IDENTITY_INSERT dbo.AIChatMessage ON;
    INSERT dbo.AIChatMessage (MaTinNhan, MaPhien, VaiTro, NoiDung, LaLoi, NgayTao)
    VALUES
        (1,'11111111111111111111111111111111','assistant',N'Xin chào, tôi là trợ lý tài chính Finova.',0,DATEADD(DAY,-3,SYSDATETIME())),
        (2,'11111111111111111111111111111111','user',N'Phân tích ngân sách tháng này giúp tôi.',0,DATEADD(MINUTE,1,DATEADD(DAY,-3,SYSDATETIME()))),
        (3,'11111111111111111111111111111111','assistant',N'Ngân sách tiền nhà đang vượt ngưỡng, trong khi ăn uống vẫn còn an toàn.',0,DATEADD(MINUTE,2,DATEADD(DAY,-3,SYSDATETIME()))),
        (4,'22222222222222222222222222222222','assistant',N'Ollama đã sẵn sàng hỗ trợ trên máy cục bộ.',0,DATEADD(DAY,-1,SYSDATETIME())),
        (5,'22222222222222222222222222222222','user',N'Gợi ý cho tôi một kế hoạch tiết kiệm.',0,DATEADD(MINUTE,1,DATEADD(DAY,-1,SYSDATETIME()))),
        (6,'33333333333333333333333333333333','assistant',N'Phiên chat riêng của người dùng Demo 2.',0,DATEADD(HOUR,-5,SYSDATETIME()));
    SET IDENTITY_INSERT dbo.AIChatMessage OFF;

    INSERT dbo.CaiDatNguoiDung
        (MaNguoiDung, ThongBaoDay, CanhBaoNganSach, GoiYTuAI, DonViTienTe, NgayCapNhat)
    VALUES
        (1,1,1,1,'VND',SYSDATETIME()),
        (2,0,1,0,'VND',SYSDATETIME()),
        (3,0,0,0,'VND',SYSDATETIME());

    SET IDENTITY_INSERT dbo.PasswordResetToken ON;
    INSERT dbo.PasswordResetToken
        (MaToken, MaNguoiDung, OTPHash, ThoiGianTao, ThoiGianHetHan, DaSuDung, SoLanNhap)
    VALUES
        (1,1,'8d969eef6ecad3c29a3a629280e686cff8cae978a5b2c3a5f31c2f4352b5c38c',DATEADD(DAY,-2,GETDATE()),DATEADD(DAY,-2,DATEADD(MINUTE,10,GETDATE())),1,1);
    SET IDENTITY_INSERT dbo.PasswordResetToken OFF;

    SET @Sql = N'';
    SELECT @Sql = STRING_AGG(CAST(
        N'ALTER TABLE ' + QUOTENAME(SCHEMA_NAME(t.schema_id)) + N'.' + QUOTENAME(t.name)
        + N' WITH CHECK CHECK CONSTRAINT ALL;' AS NVARCHAR(MAX)), CHAR(13) + CHAR(10))
    FROM sys.tables AS t
    WHERE t.is_ms_shipped = 0;
    EXEC sys.sp_executesql @Sql;

    COMMIT TRANSACTION;

    PRINT N'============================================================';
    PRINT N'HOÀN TẤT RESET + SEED DỮ LIỆU FINOVA';
    PRINT N'Tài khoản chính : test@finova.vn / Finova@123';
    PRINT N'Tài khoản phụ   : demo2@finova.vn / Finova@123';
    PRINT N'============================================================';

    SELECT MaNguoiDung, HoTen, Email, TrangThai FROM dbo.NguoiDung ORDER BY MaNguoiDung;
    SELECT
        (SELECT COUNT(*) FROM dbo.TaiKhoanTaiChinh WHERE MaNguoiDung = 1) AS SoTaiKhoan,
        (SELECT COUNT(*) FROM dbo.GiaoDich WHERE MaNguoiDung = 1) AS SoGiaoDich,
        (SELECT COUNT(*) FROM dbo.NganSach WHERE MaNguoiDung = 1) AS SoNganSach,
        (SELECT COUNT(*) FROM dbo.MucTieuTaiChinh WHERE MaNguoiDung = 1) AS SoMucTieu,
        (SELECT COUNT(*) FROM dbo.GiaoDichDinhKy WHERE MaNguoiDung = 1) AS SoDinhKy,
        (SELECT COUNT(*) FROM dbo.ThongBao WHERE MaNguoiDung = 1) AS SoThongBao;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;

    -- Bảo đảm lần chạy lại không bị kẹt IDENTITY_INSERT trên connection này.
    DECLARE @CatchCleanupSql NVARCHAR(MAX) = N'';
    SELECT @CatchCleanupSql = STRING_AGG(CAST(
        N'SET IDENTITY_INSERT '
        + QUOTENAME(SCHEMA_NAME(t.schema_id)) + N'.' + QUOTENAME(t.name)
        + N' OFF;' AS NVARCHAR(MAX)), CHAR(13) + CHAR(10))
    FROM sys.tables AS t
    WHERE t.is_ms_shipped = 0
      AND EXISTS (SELECT 1 FROM sys.identity_columns AS ic WHERE ic.object_id = t.object_id);

    IF NULLIF(@CatchCleanupSql, N'') IS NOT NULL
        EXEC sys.sp_executesql @CatchCleanupSql;

    DECLARE @ErrorMessage NVARCHAR(2048) = ERROR_MESSAGE();
    DECLARE @ErrorLine INT = ERROR_LINE();
    RAISERROR(N'Reset/seed thất bại tại dòng %d: %s', 16, 1, @ErrorLine, @ErrorMessage);
END CATCH;
GO
