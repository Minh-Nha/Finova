-- =========================================================================================
-- FINOVA — FIX LỖI FONT TIẾNG VIỆT (MOJIBAKE) TRONG BẢNG GIAODICH & DANHMUC
-- =========================================================================================
-- Nguyên nhân: Script tạo Stored Procedure trước đó bị mở/chạy bằng bảng mã ANSI (Windows-1252)
-- thay vì UTF-8, dẫn đến các ký tự 'Số dư ban đầu...' bị lưu thành 'Sá»‘ dÆ° ban Ä‘áº§u...'.
--
-- Hướng dẫn: Mở file này trong SQL Server Management Studio (SSMS) và nhấn F5 (Execute).
-- =========================================================================================

USE [QuanLyTaiChinhAI];
GO

SET NOCOUNT ON;
PRINT N'==> ĐANG TIẾN HÀNH SỬA LỖI FONT TIẾNG VIỆT TRONG FINOVA...';
GO

-- 1. CẬP NHẬT LẠI STORED PROCEDURE sp_TaiKhoan_Insert VỚI UNICODE CHUẨN
PRINT N'1. Đang cập nhật lại sp_TaiKhoan_Insert...';
GO

CREATE OR ALTER PROCEDURE dbo.sp_TaiKhoan_Insert
    @MaNguoiDung INT,
    @TenTaiKhoan NVARCHAR(100),
    @LoaiTaiKhoan NVARCHAR(50),
    @TenNganHang NVARCHAR(100) = NULL,
    @SoTaiKhoan VARCHAR(30) = NULL,
    @SoDu DECIMAL(18, 2) = 0,
    @LoaiTien VARCHAR(10) = 'VND',
    @TrangThai BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
        THROW 50001, N'Người dùng không tồn tại.', 1;

    IF @TenTaiKhoan IS NULL OR LTRIM(RTRIM(@TenTaiKhoan)) = ''
        THROW 50002, N'Tên tài khoản không được để trống.', 1;

    IF @SoDu < 0
        THROW 50003, N'Số dư ban đầu không được nhỏ hơn 0.', 1;

    IF @LoaiTaiKhoan IN (N'Tien mat', N'Tiền mặt')
    BEGIN
        SET @TenNganHang = NULL;
        SET @SoTaiKhoan = NULL;
    END

    BEGIN TRANSACTION;

    BEGIN TRY
        INSERT INTO dbo.TaiKhoanTaiChinh
        (
            MaNguoiDung,
            TenTaiKhoan,
            LoaiTaiKhoan,
            TenNganHang,
            SoTaiKhoan,
            SoDu,
            LoaiTien,
            NgayTao,
            TrangThai
        )
        VALUES
        (
            @MaNguoiDung,
            LTRIM(RTRIM(@TenTaiKhoan)),
            @LoaiTaiKhoan,
            @TenNganHang,
            @SoTaiKhoan,
            @SoDu,
            ISNULL(@LoaiTien, 'VND'),
            GETDATE(),
            ISNULL(@TrangThai, 1)
        );

        DECLARE @NewMaTaiKhoan INT = SCOPE_IDENTITY();

        -- Nếu có số dư ban đầu > 0: tự động ghi nhận giao dịch THU
        IF @SoDu > 0
        BEGIN
            DECLARE @MaDanhMucThu INT = NULL;

            SELECT TOP 1 @MaDanhMucThu = MaDanhMuc
            FROM dbo.DanhMuc
            WHERE (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL)
              AND TenDanhMuc = N'Số dư ban đầu'
              AND TrangThai = 1
            ORDER BY CASE WHEN MaNguoiDung = @MaNguoiDung THEN 0 ELSE 1 END, MaDanhMuc ASC;

            IF @MaDanhMucThu IS NULL
            BEGIN
                INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai)
                VALUES (@MaNguoiDung, N'Số dư ban đầu', 'KHAC', 'so_du', 1);

                SET @MaDanhMucThu = SCOPE_IDENTITY();
            END

            INSERT INTO dbo.GiaoDich
            (
                MaNguoiDung,
                MaTaiKhoan,
                MaDanhMuc,
                SoTien,
                LoaiGiaoDich,
                NoiDung,
                NgayGiaoDich,
                Nguon,
                NgayTao,
                TrangThai
            )
            VALUES
            (
                @MaNguoiDung,
                @NewMaTaiKhoan,
                @MaDanhMucThu,
                @SoDu,
                'THU',
                N'Số dư ban đầu khi khởi tạo tài khoản ' + @TenTaiKhoan,
                GETDATE(),
                'NHAP_TAY',
                GETDATE(),
                1
            );
        END

        COMMIT TRANSACTION;

        SELECT 
            MaTaiKhoan,
            MaNguoiDung,
            TenTaiKhoan,
            LoaiTaiKhoan,
            TenNganHang,
            SoTaiKhoan,
            SoDu,
            LoaiTien,
            NgayTao,
            TrangThai
        FROM dbo.TaiKhoanTaiChinh
        WHERE MaTaiKhoan = @NewMaTaiKhoan;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- 2. SỬA DỮ LIỆU BẢNG DANHMUC BỊ LỖI FONT
PRINT N'2. Đang sửa tên danh mục bị lỗi font trong dbo.DanhMuc...';
GO

DECLARE @ChuanMaDanhMuc INT = NULL;
SELECT TOP 1 @ChuanMaDanhMuc = MaDanhMuc 
FROM dbo.DanhMuc 
WHERE TenDanhMuc = N'Số dư ban đầu' AND TrangThai = 1
ORDER BY MaDanhMuc ASC;

IF @ChuanMaDanhMuc IS NULL
BEGIN
    UPDATE TOP (1) dbo.DanhMuc
    SET TenDanhMuc = N'Số dư ban đầu', BieuTuong = 'so_du'
    WHERE TenDanhMuc LIKE N'%Sá»%dÆ°%' OR TenDanhMuc LIKE N'%dÆ° ban Ä‘áº§u%';

    SELECT TOP 1 @ChuanMaDanhMuc = MaDanhMuc 
    FROM dbo.DanhMuc 
    WHERE TenDanhMuc = N'Số dư ban đầu';
END

IF @ChuanMaDanhMuc IS NOT NULL
BEGIN
    UPDATE g
    SET g.MaDanhMuc = @ChuanMaDanhMuc
    FROM dbo.GiaoDich g
    INNER JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    WHERE d.TenDanhMuc LIKE N'%Sá»%dÆ°%' OR d.TenDanhMuc LIKE N'%dÆ° ban Ä‘áº§u%';

    UPDATE dbo.DanhMuc
    SET TenDanhMuc = N'Số dư ban đầu', BieuTuong = 'so_du'
    WHERE TenDanhMuc LIKE N'%Sá»%dÆ°%' OR TenDanhMuc LIKE N'%dÆ° ban Ä‘áº§u%';
END
GO

-- 3. SỬA DỮ LIỆU BẢNG GIAODICH BỊ LỖI FONT
PRINT N'3. Đang sửa nội dung giao dịch bị lỗi font trong dbo.GiaoDich...';
GO

UPDATE g
SET g.NoiDung = CASE 
    WHEN t.TenTaiKhoan IS NOT NULL AND LTRIM(RTRIM(t.TenTaiKhoan)) <> '' 
        THEN N'Số dư ban đầu khi khởi tạo tài khoản ' + LTRIM(RTRIM(t.TenTaiKhoan))
    ELSE N'Số dư ban đầu khi khởi tạo tài khoản'
END
FROM dbo.GiaoDich g
LEFT JOIN dbo.TaiKhoanTaiChinh t ON g.MaTaiKhoan = t.MaTaiKhoan
WHERE g.NoiDung LIKE N'%Sá»%dÆ°%' 
   OR g.NoiDung LIKE N'%dÆ° ban Ä‘áº§u%'
   OR g.NoiDung LIKE N'%khá»Ÿi táº¡o%';
GO

-- 4. HIỂN THỊ KẾT QUẢ ĐÃ SỬA
PRINT N'==> HOÀN TẤT SỬA LỖI! DƯỚI ĐÂY LÀ DANH SÁCH GIAO DỊCH SAU KHI SỬA:';
SELECT TOP 10
    g.MaGiaoDich,
    g.NoiDung,
    d.TenDanhMuc,
    d.BieuTuong,
    g.SoTien,
    g.NgayGiaoDich
FROM dbo.GiaoDich g
LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
ORDER BY g.MaGiaoDich DESC;
GO
