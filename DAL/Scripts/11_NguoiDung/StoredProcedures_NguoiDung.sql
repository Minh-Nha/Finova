-- ======================================================================================
-- DỰ ÁN: FINOVA - HỆ THỐNG QUẢN LÝ TÀI CHÍNH CÁ NHÂN
-- MODULE: NGƯỜI DÙNG & XÁC THỰC (NguoiDung & Auth)
-- Database: QuanLyTaiChinhAI
-- ======================================================================================

USE [QuanLyTaiChinhAI]
GO

-- 1. TẠO BẢNG [dbo].[PasswordResetToken]
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[PasswordResetToken]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[PasswordResetToken](
        [MaToken] [int] IDENTITY(1,1) NOT NULL,
        [MaNguoiDung] [int] NOT NULL,
        [OTPHash] [varchar](128) NOT NULL,
        [ThoiGianTao] [datetime] NOT NULL DEFAULT(GETDATE()),
        [ThoiGianHetHan] [datetime] NOT NULL,
        [DaSuDung] [bit] NOT NULL DEFAULT(0),
        [SoLanNhap] [int] NOT NULL DEFAULT(0),
        CONSTRAINT [PK_PasswordResetToken] PRIMARY KEY CLUSTERED ([MaToken] ASC),
        CONSTRAINT [FK_PasswordResetToken_NguoiDung] FOREIGN KEY([MaNguoiDung])
            REFERENCES [dbo].[NguoiDung] ([MaNguoiDung]) ON DELETE CASCADE
    );
END
GO

-- 2. STORED PROCEDURE: dbo.sp_NguoiDung_DangNhap
CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_DangNhap
    @Email VARCHAR(100),
    @MatKhau VARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE Email = @Email)
        BEGIN
            SELECT 
                0 AS Success,
                N'Email không tồn tại trong hệ thống.' AS Message,
                CAST(0 AS INT) AS MaNguoiDung,
                CAST('' AS NVARCHAR(100)) AS HoTen,
                CAST('' AS VARCHAR(100)) AS Email,
                CAST('' AS VARCHAR(255)) AS MatKhau,
                CAST('' AS VARCHAR(20)) AS SoDienThoai,
                CAST(0 AS BIT) AS TrangThai;
            RETURN;
        END

        SELECT 
            1 AS Success,
            N'Tìm thấy thông tin tài khoản.' AS Message,
            MaNguoiDung,
            HoTen,
            Email,
            MatKhau,
            SoDienThoai,
            NgayTao,
            TrangThai
        FROM dbo.NguoiDung
        WHERE Email = @Email;
    END TRY
    BEGIN CATCH
        SELECT 
            0 AS Success,
            ERROR_MESSAGE() AS Message,
            CAST(0 AS INT) AS MaNguoiDung,
            CAST('' AS NVARCHAR(100)) AS HoTen,
            CAST('' AS VARCHAR(100)) AS Email,
            CAST('' AS VARCHAR(255)) AS MatKhau,
            CAST('' AS VARCHAR(20)) AS SoDienThoai,
            GETDATE() AS NgayTao,
            CAST(0 AS BIT) AS TrangThai;
    END CATCH
END
GO

-- 3. STORED PROCEDURE: dbo.sp_NguoiDung_DangKy
CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_DangKy
    @HoTen NVARCHAR(100),
    @Email VARCHAR(100),
    @MatKhau VARCHAR(255),
    @SoDienThoai VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE Email = @Email)
        BEGIN
            SELECT 
                0 AS Success,
                N'Email đã được sử dụng bởi một tài khoản khác.' AS Message,
                CAST(0 AS INT) AS MaNguoiDung;
            RETURN;
        END

        INSERT INTO dbo.NguoiDung (HoTen, Email, MatKhau, SoDienThoai, NgayTao, TrangThai)
        VALUES (@HoTen, @Email, @MatKhau, @SoDienThoai, GETDATE(), 1);

        DECLARE @NewId INT = SCOPE_IDENTITY();

        SELECT 
            1 AS Success,
            N'Đăng ký tài khoản thành công.' AS Message,
            @NewId AS MaNguoiDung;
    END TRY
    BEGIN CATCH
        SELECT 
            0 AS Success,
            ERROR_MESSAGE() AS Message,
            CAST(0 AS INT) AS MaNguoiDung;
    END CATCH
END
GO

-- 4. STORED PROCEDURE: dbo.sp_NguoiDung_KiemTraEmail
CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_KiemTraEmail
    @Email VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE Email = @Email)
    BEGIN
        SELECT 
            1 AS ExistsUser,
            MaNguoiDung,
            HoTen,
            Email,
            TrangThai
        FROM dbo.NguoiDung
        WHERE Email = @Email;
    END
    ELSE
    BEGIN
        SELECT 
            0 AS ExistsUser,
            CAST(0 AS INT) AS MaNguoiDung,
            CAST('' AS NVARCHAR(100)) AS HoTen,
            CAST('' AS VARCHAR(100)) AS Email,
            CAST(0 AS BIT) AS TrangThai;
    END
END
GO

-- 5. STORED PROCEDURE: dbo.sp_NguoiDung_TaoMaDatLaiMatKhau
CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_TaoMaDatLaiMatKhau
    @MaNguoiDung INT,
    @OTPHash VARCHAR(128),
    @ThoiGianHetHan DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.PasswordResetToken
        SET DaSuDung = 1
        WHERE MaNguoiDung = @MaNguoiDung AND DaSuDung = 0;

        INSERT INTO dbo.PasswordResetToken (
            MaNguoiDung,
            OTPHash,
            ThoiGianTao,
            ThoiGianHetHan,
            DaSuDung,
            SoLanNhap
        )
        VALUES (
            @MaNguoiDung,
            @OTPHash,
            GETDATE(),
            @ThoiGianHetHan,
            0,
            0
        );

        COMMIT TRANSACTION;

        SELECT 1 AS Success, N'Tạo mã xác thực OTP thành công.' AS Message;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SELECT 0 AS Success, ERROR_MESSAGE() AS Message;
    END CATCH
END
GO

-- 6. STORED PROCEDURE: dbo.sp_NguoiDung_XacThucOTP
CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_XacThucOTP
    @Email VARCHAR(100),
    @OTPHash VARCHAR(128)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        DECLARE @MaNguoiDung INT;
        DECLARE @MaToken INT;
        DECLARE @DbOTPHash VARCHAR(128);
        DECLARE @ThoiGianHetHan DATETIME;
        DECLARE @DaSuDung BIT;
        DECLARE @SoLanNhap INT;

        SELECT @MaNguoiDung = MaNguoiDung 
        FROM dbo.NguoiDung 
        WHERE Email = @Email;

        IF @MaNguoiDung IS NULL
        BEGIN
            SELECT 0 AS Success, N'Email không tồn tại trong hệ thống.' AS Message;
            RETURN;
        END

        SELECT TOP 1 
            @MaToken = MaToken,
            @DbOTPHash = OTPHash,
            @ThoiGianHetHan = ThoiGianHetHan,
            @DaSuDung = DaSuDung,
            @SoLanNhap = SoLanNhap
        FROM dbo.PasswordResetToken
        WHERE MaNguoiDung = @MaNguoiDung
        ORDER BY ThoiGianTao DESC;

        IF @MaToken IS NULL
        BEGIN
            SELECT 0 AS Success, N'Chưa có yêu cầu mã OTP nào cho tài khoản này.' AS Message;
            RETURN;
        END

        IF @DaSuDung = 1
        BEGIN
            SELECT 0 AS Success, N'Mã OTP này đã được sử dụng. Vui lòng yêu cầu mã mới.' AS Message;
            RETURN;
        END

        IF @ThoiGianHetHan < GETDATE()
        BEGIN
            SELECT 0 AS Success, N'Mã OTP đã hết hạn. Vui lòng yêu cầu mã mới.' AS Message;
            RETURN;
        END

        IF @SoLanNhap >= 5
        BEGIN
            SELECT 0 AS Success, N'Mã OTP đã bị khóa do nhập sai quá 5 lần. Vui lòng yêu cầu mã mới.' AS Message;
            RETURN;
        END

        UPDATE dbo.PasswordResetToken
        SET SoLanNhap = SoLanNhap + 1
        WHERE MaToken = @MaToken;

        IF @DbOTPHash <> @OTPHash
        BEGIN
            SELECT 0 AS Success, N'Mã OTP không chính xác. Vui lòng kiểm tra lại.' AS Message;
            RETURN;
        END

        SELECT 1 AS Success, N'Xác thực mã OTP thành công.' AS Message;
    END TRY
    BEGIN CATCH
        SELECT 0 AS Success, ERROR_MESSAGE() AS Message;
    END CATCH
END
GO

-- 7. STORED PROCEDURE: dbo.sp_NguoiDung_DatLaiMatKhau
CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_DatLaiMatKhau
    @Email VARCHAR(100),
    @OTPHash VARCHAR(128),
    @MatKhauMoi VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        DECLARE @MaNguoiDung INT;
        DECLARE @MaToken INT;
        DECLARE @DbOTPHash VARCHAR(128);
        DECLARE @ThoiGianHetHan DATETIME;
        DECLARE @DaSuDung BIT;

        SELECT @MaNguoiDung = MaNguoiDung 
        FROM dbo.NguoiDung 
        WHERE Email = @Email;

        IF @MaNguoiDung IS NULL
        BEGIN
            SELECT 0 AS Success, N'Email không tồn tại trong hệ thống.' AS Message;
            RETURN;
        END

        SELECT TOP 1 
            @MaToken = MaToken,
            @DbOTPHash = OTPHash,
            @ThoiGianHetHan = ThoiGianHetHan,
            @DaSuDung = DaSuDung
        FROM dbo.PasswordResetToken
        WHERE MaNguoiDung = @MaNguoiDung
        ORDER BY ThoiGianTao DESC;

        IF @MaToken IS NULL OR @DaSuDung = 1 OR @DbOTPHash <> @OTPHash OR @ThoiGianHetHan < GETDATE()
        BEGIN
            SELECT 0 AS Success, N'Yêu cầu đặt lại mật khẩu không hợp lệ hoặc đã hết hạn.' AS Message;
            RETURN;
        END

        BEGIN TRANSACTION;

        UPDATE dbo.NguoiDung
        SET MatKhau = @MatKhauMoi
        WHERE MaNguoiDung = @MaNguoiDung;

        UPDATE dbo.PasswordResetToken
        SET DaSuDung = 1
        WHERE MaToken = @MaToken;

        COMMIT TRANSACTION;

        SELECT 1 AS Success, N'Đặt lại mật khẩu thành công.' AS Message;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SELECT 0 AS Success, ERROR_MESSAGE() AS Message;
    END CATCH
END
GO

-- 8. STORED PROCEDURE: dbo.sp_NguoiDung_LayThongTin
CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_LayThongTin
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
        BEGIN
            SELECT 
                0 AS Success,
                N'Người dùng không tồn tại trong hệ thống.' AS Message,
                CAST(0 AS INT) AS MaNguoiDung,
                CAST('' AS NVARCHAR(100)) AS HoTen,
                CAST('' AS VARCHAR(100)) AS Email,
                CAST('' AS VARCHAR(255)) AS MatKhau,
                CAST('' AS VARCHAR(20)) AS SoDienThoai,
                GETDATE() AS NgayTao,
                CAST(0 AS BIT) AS TrangThai;
            RETURN;
        END

        SELECT 
            1 AS Success,
            N'Lấy thông tin tài khoản thành công.' AS Message,
            MaNguoiDung,
            HoTen,
            Email,
            MatKhau,
            SoDienThoai,
            NgayTao,
            TrangThai
        FROM dbo.NguoiDung
        WHERE MaNguoiDung = @MaNguoiDung;
    END TRY
    BEGIN CATCH
        SELECT 
            0 AS Success,
            ERROR_MESSAGE() AS Message,
            CAST(0 AS INT) AS MaNguoiDung,
            CAST('' AS NVARCHAR(100)) AS HoTen,
            CAST('' AS VARCHAR(100)) AS Email,
            CAST('' AS VARCHAR(255)) AS MatKhau,
            CAST('' AS VARCHAR(20)) AS SoDienThoai,
            GETDATE() AS NgayTao,
            CAST(0 AS BIT) AS TrangThai;
    END CATCH
END
GO

-- 9. STORED PROCEDURE: dbo.sp_NguoiDung_CapNhatThongTin
CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_CapNhatThongTin
    @MaNguoiDung INT,
    @HoTen NVARCHAR(100),
    @Email VARCHAR(100),
    @SoDienThoai VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
        BEGIN
            SELECT 0 AS Success, N'Tài khoản không tồn tại trong hệ thống.' AS Message;
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE Email = @Email AND MaNguoiDung <> @MaNguoiDung)
        BEGIN
            SELECT 0 AS Success, N'Email đã được sử dụng bởi một tài khoản khác.' AS Message;
            RETURN;
        END

        UPDATE dbo.NguoiDung
        SET HoTen = @HoTen,
            Email = @Email,
            SoDienThoai = @SoDienThoai
        WHERE MaNguoiDung = @MaNguoiDung;

        SELECT 1 AS Success, N'Cập nhật thông tin cá nhân thành công.' AS Message;
    END TRY
    BEGIN CATCH
        SELECT 0 AS Success, ERROR_MESSAGE() AS Message;
    END CATCH
END
GO

-- 10. STORED PROCEDURE: dbo.sp_NguoiDung_DoiMatKhau
CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_DoiMatKhau
    @MaNguoiDung INT,
    @MatKhauMoi VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
        BEGIN
            SELECT 0 AS Success, N'Tài khoản không tồn tại trong hệ thống.' AS Message;
            RETURN;
        END

        UPDATE dbo.NguoiDung
        SET MatKhau = @MatKhauMoi
        WHERE MaNguoiDung = @MaNguoiDung;

        SELECT 1 AS Success, N'Đổi mật khẩu thành công.' AS Message;
    END TRY
    BEGIN CATCH
        SELECT 0 AS Success, ERROR_MESSAGE() AS Message;
    END CATCH
END
GO

-- 11. STORED PROCEDURE: dbo.sp_NguoiDung_XoaTaiKhoan
CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_XoaTaiKhoan
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
        BEGIN
            SELECT 0 AS Success, N'Tài khoản không tồn tại trong hệ thống.' AS Message;
            RETURN;
        END

        UPDATE dbo.NguoiDung
        SET TrangThai = 0
        WHERE MaNguoiDung = @MaNguoiDung;

        SELECT 1 AS Success, N'Vô hiệu hóa tài khoản thành công.' AS Message;
    END TRY
    BEGIN CATCH
        SELECT 0 AS Success, ERROR_MESSAGE() AS Message;
    END CATCH
END
GO
