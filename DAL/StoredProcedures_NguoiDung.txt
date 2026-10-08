-- ======================================================================================
-- DỰ ÁN: FINOVA - HỆ THỐNG QUẢN LÝ TÀI CHÍNH CÁ NHÂN
-- MỤC ĐÍCH: TỔNG HỢP SCRIPT STORED PROCEDURES & BẢNG CHO XÁC THỰC NGƯỜI DÙNG (AUTH)
-- THỨ TỰ THỰC HIỆN:
--   1. Sử dụng Database QuanLyTaiChinhAI
--   2. Tạo bảng PasswordResetToken (nếu chưa có)
--   3. Tạo/Cập nhật các Stored Procedure:
--      - dbo.sp_NguoiDung_DangNhap
--      - dbo.sp_NguoiDung_DangKy
--      - dbo.sp_NguoiDung_KiemTraEmail
--      - dbo.sp_NguoiDung_TaoMaDatLaiMatKhau
--      - dbo.sp_NguoiDung_XacThucOTP
--      - dbo.sp_NguoiDung_DatLaiMatKhau
--   4. Các câu lệnh TEST mẫu (Sample EXEC)
-- ======================================================================================

USE [QuanLyTaiChinhAI]
GO

-- ======================================================================================
-- 1. TẠO BẢNG [dbo].[PasswordResetToken] (Lưu token OTP đặt lại mật khẩu)
-- ======================================================================================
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
    PRINT N'-> Đã tạo bảng [dbo].[PasswordResetToken] thành công.';
END
ELSE
BEGIN
    PRINT N'-> Bảng [dbo].[PasswordResetToken] đã tồn tại.';
END
GO

-- ======================================================================================
-- 2. STORED PROCEDURE: dbo.sp_NguoiDung_DangNhap
-- Nghiệp vụ: Kiểm tra email, trạng thái tài khoản và trả về thông tin người dùng
-- ======================================================================================
CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_DangNhap
    @Email VARCHAR(100),
    @MatKhau VARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        -- 1. Kiểm tra email có tồn tại không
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

        -- 2. Trả về thông tin người dùng để tầng BUS xác thực hash mật khẩu an toàn
        SELECT 
            1 AS Success,
            N'Tìm thấy thông tin tài khoản.' AS Message,
            MaNguoiDung,
            HoTen,
            Email,
            MatKhau,
            SoDienThoai,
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
            CAST(0 AS BIT) AS TrangThai;
    END CATCH
END
GO

-- ======================================================================================
-- 3. STORED PROCEDURE: dbo.sp_NguoiDung_DangKy
-- Nghiệp vụ: Kiểm tra trùng email, tạo tài khoản mới với IDENTITY tự tăng
-- ======================================================================================
CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_DangKy
    @HoTen NVARCHAR(100),
    @Email VARCHAR(100),
    @MatKhau VARCHAR(255),
    @SoDienThoai VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        -- Kiểm tra email đã được đăng ký chưa
        IF EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE Email = @Email)
        BEGIN
            SELECT 
                0 AS Success,
                N'Email đã được sử dụng bởi một tài khoản khác.' AS Message,
                CAST(0 AS INT) AS MaNguoiDung;
            RETURN;
        END

        -- Chèn người dùng mới với TrangThai = 1 và NgayTao = GETDATE()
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

-- ======================================================================================
-- 4. STORED PROCEDURE: dbo.sp_NguoiDung_KiemTraEmail
-- Nghiệp vụ: Kiểm tra email có tồn tại và đang hoạt động hay không
-- ======================================================================================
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

-- ======================================================================================
-- 5. STORED PROCEDURE: dbo.sp_NguoiDung_TaoMaDatLaiMatKhau
-- Nghiệp vụ: Vô hiệu hóa OTP cũ và lưu mã băm OTP mới cùng thời gian hết hạn
-- ======================================================================================
CREATE OR ALTER PROCEDURE dbo.sp_NguoiDung_TaoMaDatLaiMatKhau
    @MaNguoiDung INT,
    @OTPHash VARCHAR(128),
    @ThoiGianHetHan DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Hủy các OTP chưa dùng trước đó của người dùng
        UPDATE dbo.PasswordResetToken
        SET DaSuDung = 1
        WHERE MaNguoiDung = @MaNguoiDung AND DaSuDung = 0;

        -- Tạo bản ghi token mới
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

-- ======================================================================================
-- 6. STORED PROCEDURE: dbo.sp_NguoiDung_XacThucOTP
-- Nghiệp vụ: So khớp mã OTP băm, kiểm tra thời hạn và số lần thử
-- ======================================================================================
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

        -- Lấy mã OTP mới nhất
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

        -- Tăng số lần thử
        UPDATE dbo.PasswordResetToken
        SET SoLanNhap = SoLanNhap + 1
        WHERE MaToken = @MaToken;

        -- So khớp mã băm
        IF @DbOTPHash <> @OTPHash
        BEGIN
            SELECT 0 AS Success, N'Mã OTP không chính xác. Vui lòng kiểm tra lại.' AS Message;
            RETURN;
        END

        -- Hợp lệ
        SELECT 1 AS Success, N'Xác thực mã OTP thành công.' AS Message;
    END TRY
    BEGIN CATCH
        SELECT 0 AS Success, ERROR_MESSAGE() AS Message;
    END CATCH
END
GO

-- ======================================================================================
-- 7. STORED PROCEDURE: dbo.sp_NguoiDung_DatLaiMatKhau
-- Nghiệp vụ: Kiểm tra OTP hợp lệ và đổi mật khẩu trong Transaction
-- ======================================================================================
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

        -- Cập nhật mật khẩu mới
        UPDATE dbo.NguoiDung
        SET MatKhau = @MatKhauMoi
        WHERE MaNguoiDung = @MaNguoiDung;

        -- Đánh dấu OTP đã sử dụng để không cho phép dùng lại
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

-- ======================================================================================
-- 8. CÁC CÂU LỆNH KIỂM THỬ MẪU TRÊN SQL SERVER (SAMPLE EXEC)
-- ======================================================================================

-- Test 1: Kiểm tra đăng ký người dùng mới
EXEC dbo.sp_NguoiDung_DangKy 
    @HoTen = N'Nguyễn Văn A', 
    @Email = 'test@finova.vn', 
    @MatKhau = 'PBKDF2$100000$SampleSalt$SampleHash', 
    @SoDienThoai = '0901234567';
GO

-- Test 2: Thử đăng ký trùng email (kỳ vọng trả về Success = 0)
EXEC dbo.sp_NguoiDung_DangKy 
    @HoTen = N'Nguyễn Văn A Trùng', 
    @Email = 'test@finova.vn', 
    @MatKhau = 'SampleHash', 
    @SoDienThoai = '0901234567';
GO

-- Test 3: Đăng nhập
EXEC dbo.sp_NguoiDung_DangNhap 
    @Email = 'test@finova.vn';
GO

-- Test 4: Kiểm tra Email tồn tại
EXEC dbo.sp_NguoiDung_KiemTraEmail 
    @Email = 'test@finova.vn';
GO

-- Test 5: Tạo mã OTP đặt lại mật khẩu (OTP giả lập '123456' hash SHA256)
DECLARE @TestUserId INT;
SELECT @TestUserId = MaNguoiDung FROM dbo.NguoiDung WHERE Email = 'test@finova.vn';

DECLARE @ExpiryTime DATETIME = DATEADD(minute, 2, GETDATE());
-- SHA256 của '123456' = 8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92
EXEC dbo.sp_NguoiDung_TaoMaDatLaiMatKhau
    @MaNguoiDung = @TestUserId,
    @OTPHash = '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92',
    @ThoiGianHetHan = @ExpiryTime;
GO

-- Test 6: Xác thực OTP (với hash đúng)
EXEC dbo.sp_NguoiDung_XacThucOTP
    @Email = 'test@finova.vn',
    @OTPHash = '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92';
GO

-- Test 7: Đặt lại mật khẩu mới
EXEC dbo.sp_NguoiDung_DatLaiMatKhau
    @Email = 'test@finova.vn',
    @OTPHash = '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92',
    @MatKhauMoi = 'PBKDF2$100000$NewSalt$NewHash';
GO

-- Test 8: Thử dùng lại OTP cũ sau khi đã đổi mật khẩu (kỳ vọng trả về Success = 0)
EXEC dbo.sp_NguoiDung_XacThucOTP
    @Email = 'test@finova.vn',
    @OTPHash = '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92';
GO
