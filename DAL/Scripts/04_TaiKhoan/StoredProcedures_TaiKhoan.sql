USE [QuanLyTaiChinhAI]
GO

-- =========================================================================

-- Nhật ký biến động số dư độc lập với bảng GiaoDich.
-- Nạp/rút/số dư ban đầu không phải là thu nhập hoặc chi tiêu.
IF OBJECT_ID('dbo.LichSuSoDuTaiKhoan', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.LichSuSoDuTaiKhoan
    (
        MaBienDong BIGINT IDENTITY(1,1) PRIMARY KEY,
        MaNguoiDung INT NOT NULL,
        MaTaiKhoan INT NOT NULL,
        LoaiBienDong VARCHAR(20) NOT NULL,
        SoTien DECIMAL(18,2) NOT NULL,
        SoDuTruoc DECIMAL(18,2) NOT NULL,
        SoDuSau DECIMAL(18,2) NOT NULL,
        GhiChu NVARCHAR(255) NULL,
        NgayTao DATETIME2 NOT NULL CONSTRAINT DF_LichSuSoDu_NgayTao DEFAULT SYSDATETIME(),
        CONSTRAINT FK_LichSuSoDu_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES dbo.NguoiDung(MaNguoiDung),
        CONSTRAINT FK_LichSuSoDu_TaiKhoan FOREIGN KEY (MaTaiKhoan) REFERENCES dbo.TaiKhoanTaiChinh(MaTaiKhoan),
        CONSTRAINT CK_LichSuSoDu_Loai CHECK (LoaiBienDong IN ('SO_DU_BAN_DAU', 'NAP_TIEN', 'RUT_TIEN')),
        CONSTRAINT CK_LichSuSoDu_SoTien CHECK (SoTien > 0)
    );
END;
GO
-- MODULE: TÀI KHOẢN (TaiKhoanTaiChinh)
-- MÔ HÌNH: 3 LỚP (GUI -> BUS -> DAL -> Stored Procedure -> SQL Server)
-- =========================================================================

-- 1. SP: sp_TaiKhoan_GetByUser
-- Lấy danh sách toàn bộ tài khoản của một người dùng
IF OBJECT_ID('dbo.sp_TaiKhoan_GetByUser', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaiKhoan_GetByUser;
GO

CREATE PROCEDURE dbo.sp_TaiKhoan_GetByUser
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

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
    WHERE MaNguoiDung = @MaNguoiDung
    ORDER BY TrangThai DESC, NgayTao DESC;
END;
GO

-- 2. SP: sp_TaiKhoan_GetById
-- Lấy chi tiết tài khoản theo mã (có kiểm tra quyền sở hữu của người dùng)
IF OBJECT_ID('dbo.sp_TaiKhoan_GetById', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaiKhoan_GetById;
GO

CREATE PROCEDURE dbo.sp_TaiKhoan_GetById
    @MaNguoiDung INT,
    @MaTaiKhoan INT
AS
BEGIN
    SET NOCOUNT ON;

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
    WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
END;
GO

-- 3. SP: sp_TaiKhoan_GetTongSoDu
-- Lấy tổng số dư và phân loại tài sản theo loại tài khoản cho người dùng
IF OBJECT_ID('dbo.sp_TaiKhoan_GetTongSoDu', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaiKhoan_GetTongSoDu;
GO

CREATE PROCEDURE dbo.sp_TaiKhoan_GetTongSoDu
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        ISNULL(SUM(CASE WHEN TrangThai = 1 THEN SoDu ELSE 0 END), 0) AS TongSoDu,
        COUNT(CASE WHEN TrangThai = 1 THEN 1 END) AS SoTaiKhoan,
        ISNULL(SUM(CASE WHEN TrangThai = 1 AND (LoaiTaiKhoan = N'Tien mat' OR LoaiTaiKhoan = N'Tiền mặt') THEN SoDu ELSE 0 END), 0) AS SoDuTienMat,
        ISNULL(SUM(CASE WHEN TrangThai = 1 AND (LoaiTaiKhoan = N'Ngan hang' OR LoaiTaiKhoan = N'Ngân hàng') THEN SoDu ELSE 0 END), 0) AS SoDuNganHang,
        ISNULL(SUM(CASE WHEN TrangThai = 1 AND (LoaiTaiKhoan = N'Vi dien tu' OR LoaiTaiKhoan = N'Ví điện tử') THEN SoDu ELSE 0 END), 0) AS SoDuViDienTu
    FROM dbo.TaiKhoanTaiChinh
    WHERE MaNguoiDung = @MaNguoiDung;
END;
GO

-- 4. SP: sp_TaiKhoan_Insert
-- Thêm tài khoản mới, nếu có số dư ban đầu > 0 thì tự động ghi nhận giao dịch THU
IF OBJECT_ID('dbo.sp_TaiKhoan_Insert', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaiKhoan_Insert;
GO

CREATE PROCEDURE dbo.sp_TaiKhoan_Insert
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

    IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50001, N'Người dùng không tồn tại.', 1;
        RETURN;
    END

    IF @TenTaiKhoan IS NULL OR RTRIM(LTRIM(@TenTaiKhoan)) = ''
    BEGIN
        THROW 50002, N'Tên tài khoản không được để trống.', 1;
        RETURN;
    END

    IF @SoDu < 0
    BEGIN
        THROW 50003, N'Số dư ban đầu không được nhỏ hơn 0.', 1;
        RETURN;
    END

    IF NULLIF(LTRIM(RTRIM(@SoTaiKhoan)), '') IS NOT NULL
       AND EXISTS
       (
           SELECT 1 FROM dbo.TaiKhoanTaiChinh
           WHERE MaNguoiDung = @MaNguoiDung
             AND LTRIM(RTRIM(SoTaiKhoan)) = LTRIM(RTRIM(@SoTaiKhoan))
       )
    BEGIN
        THROW 50017, N'Số tài khoản đã tồn tại trong danh sách tài khoản của bạn.', 1;
    END

    IF @LoaiTaiKhoan IN (N'Tien mat', N'Tiền mặt')
    BEGIN
        SET @TenNganHang = NULL;
        SET @SoTaiKhoan = NULL;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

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

        -- Số dư ban đầu là biến động số dư, không phải giao dịch thu nhập.
        IF @SoDu > 0
        BEGIN
            INSERT dbo.LichSuSoDuTaiKhoan
                (MaNguoiDung, MaTaiKhoan, LoaiBienDong, SoTien, SoDuTruoc, SoDuSau, GhiChu)
            VALUES
                (@MaNguoiDung, @NewMaTaiKhoan, 'SO_DU_BAN_DAU', @SoDu, 0, @SoDu,
                 N'Số dư ban đầu khi khởi tạo tài khoản ' + @TenTaiKhoan);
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
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- 5. SP: sp_TaiKhoan_Update
-- Cập nhật thông tin tài khoản (không sửa trực tiếp số dư để đảm bảo toàn vẹn giao dịch)
IF OBJECT_ID('dbo.sp_TaiKhoan_Update', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaiKhoan_Update;
GO

CREATE PROCEDURE dbo.sp_TaiKhoan_Update
    @MaNguoiDung INT,
    @MaTaiKhoan INT,
    @TenTaiKhoan NVARCHAR(100),
    @LoaiTaiKhoan NVARCHAR(50),
    @TenNganHang NVARCHAR(100) = NULL,
    @SoTaiKhoan VARCHAR(30) = NULL,
    @TrangThai BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50004, N'Tài khoản không tồn tại hoặc bạn không có quyền cập nhật.', 1;
        RETURN;
    END

    IF @TenTaiKhoan IS NULL OR RTRIM(LTRIM(@TenTaiKhoan)) = ''
    BEGIN
        THROW 50005, N'Tên tài khoản không được để trống.', 1;
        RETURN;
    END

    IF @LoaiTaiKhoan IN (N'Tien mat', N'Tiền mặt')
    BEGIN
        SET @TenNganHang = NULL;
        SET @SoTaiKhoan = NULL;
    END

    IF NULLIF(LTRIM(RTRIM(@SoTaiKhoan)), '') IS NOT NULL
       AND EXISTS
       (
           SELECT 1 FROM dbo.TaiKhoanTaiChinh
           WHERE MaNguoiDung = @MaNguoiDung
             AND MaTaiKhoan <> @MaTaiKhoan
             AND LTRIM(RTRIM(SoTaiKhoan)) = LTRIM(RTRIM(@SoTaiKhoan))
       )
    BEGIN
        THROW 50018, N'Số tài khoản đã tồn tại trong danh sách tài khoản của bạn.', 1;
    END

    IF ISNULL(@TrangThai, 1) = 0
       AND EXISTS
       (
           SELECT 1 FROM dbo.GiaoDichDinhKy
           WHERE (MaTaiKhoan = @MaTaiKhoan OR TaiKhoanDich = @MaTaiKhoan)
             AND TrangThai = 1
             AND ISNULL(TrangThaiText, 'HOAT_DONG') = 'HOAT_DONG'
       )
    BEGIN
        THROW 50019, N'Không thể khóa tài khoản đang được sử dụng trong giao dịch định kỳ hoạt động.', 1;
    END

    UPDATE dbo.TaiKhoanTaiChinh
    SET 
        TenTaiKhoan = LTRIM(RTRIM(@TenTaiKhoan)),
        LoaiTaiKhoan = @LoaiTaiKhoan,
        TenNganHang = @TenNganHang,
        SoTaiKhoan = @SoTaiKhoan,
        TrangThai = ISNULL(@TrangThai, 1)
    WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;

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
    WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
END;
GO

-- 6. SP: sp_TaiKhoan_Delete
-- Xóa tài khoản có kiểm tra quyền sở hữu và ràng buộc khóa ngoại
IF OBJECT_ID('dbo.sp_TaiKhoan_Delete', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaiKhoan_Delete;
GO

CREATE PROCEDURE dbo.sp_TaiKhoan_Delete
    @MaNguoiDung INT,
    @MaTaiKhoan INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50006, N'Tài khoản không tồn tại hoặc bạn không có quyền xóa.', 1;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.GiaoDich WHERE MaTaiKhoan = @MaTaiKhoan)
    BEGIN
        THROW 50007, N'Không thể xóa tài khoản đã có lịch sử giao dịch. Bạn có thể chọn khóa tài khoản thay thế.', 1;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.ChuyenTien WHERE TaiKhoanNguon = @MaTaiKhoan OR TaiKhoanDich = @MaTaiKhoan)
    BEGIN
        THROW 50008, N'Không thể xóa tài khoản đã có dữ liệu chuyển tiền liên quan.', 1;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.GiaoDichDinhKy WHERE MaTaiKhoan = @MaTaiKhoan OR TaiKhoanDich = @MaTaiKhoan)
    BEGIN
        THROW 50009, N'Không thể xóa tài khoản đang được sử dụng trong giao dịch định kỳ.', 1;
        RETURN;
    END


    IF EXISTS (SELECT 1 FROM dbo.LichSuSoDuTaiKhoan WHERE MaTaiKhoan = @MaTaiKhoan)
    BEGIN
        THROW 50020, N'Không thể xóa tài khoản đã có lịch sử biến động số dư. Bạn có thể khóa tài khoản thay thế.', 1;
    END

    DELETE FROM dbo.TaiKhoanTaiChinh
    WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;

    SELECT 1 AS KetQua;
END;
GO

-- 7. SP: sp_TaiKhoan_NapTien
-- Nạp tiền vào tài khoản: chỉ tăng số dư và ghi nhật ký biến động, không tính là thu nhập
IF OBJECT_ID('dbo.sp_TaiKhoan_NapTien', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaiKhoan_NapTien;
GO

CREATE PROCEDURE dbo.sp_TaiKhoan_NapTien
    @MaNguoiDung INT,
    @MaTaiKhoan INT,
    @SoTien DECIMAL(18, 2),
    @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50010, N'Số tiền nạp phải lớn hơn 0.', 1;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @SoDuTruocNap DECIMAL(18,2), @TrangThaiNap BIT;
        SELECT @SoDuTruocNap = SoDu, @TrangThaiNap = TrangThai
        FROM dbo.TaiKhoanTaiChinh WITH (UPDLOCK, ROWLOCK)
        WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;

        IF @SoDuTruocNap IS NULL
            THROW 50011, N'Tài khoản không tồn tại hoặc bạn không có quyền nạp tiền vào tài khoản này.', 1;
        IF @TrangThaiNap = 0
            THROW 50012, N'Tài khoản hiện đang bị khóa, không thể thực hiện giao dịch nạp tiền.', 1;

        UPDATE dbo.TaiKhoanTaiChinh
        SET SoDu = SoDu + @SoTien
        WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;

        INSERT dbo.LichSuSoDuTaiKhoan
            (MaNguoiDung, MaTaiKhoan, LoaiBienDong, SoTien, SoDuTruoc, SoDuSau, GhiChu)
        VALUES
            (@MaNguoiDung, @MaTaiKhoan, 'NAP_TIEN', @SoTien, @SoDuTruocNap,
             @SoDuTruocNap + @SoTien, ISNULL(@GhiChu, N'Nạp tiền vào tài khoản'));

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
        WHERE MaTaiKhoan = @MaTaiKhoan;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- 8. SP: sp_TaiKhoan_RutTien
-- Rút tiền từ tài khoản: khóa dòng, giảm số dư và ghi nhật ký; không tính là chi tiêu
IF OBJECT_ID('dbo.sp_TaiKhoan_RutTien', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaiKhoan_RutTien;
GO

CREATE PROCEDURE dbo.sp_TaiKhoan_RutTien
    @MaNguoiDung INT,
    @MaTaiKhoan INT,
    @SoTien DECIMAL(18, 2),
    @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50013, N'Số tiền rút phải lớn hơn 0.', 1;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @SoDuHienTai DECIMAL(18,2), @TrangThaiRut BIT;
        SELECT @SoDuHienTai = SoDu, @TrangThaiRut = TrangThai
        FROM dbo.TaiKhoanTaiChinh WITH (UPDLOCK, ROWLOCK)
        WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;

        IF @SoDuHienTai IS NULL
            THROW 50014, N'Tài khoản không tồn tại hoặc bạn không có quyền rút tiền từ tài khoản này.', 1;
        IF @TrangThaiRut = 0
            THROW 50015, N'Tài khoản hiện đang bị khóa, không thể thực hiện giao dịch rút tiền.', 1;
        IF @SoDuHienTai < @SoTien
            THROW 50016, N'Số dư tài khoản không đủ.', 1;

        UPDATE dbo.TaiKhoanTaiChinh
        SET SoDu = SoDu - @SoTien
        WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;

        INSERT dbo.LichSuSoDuTaiKhoan
            (MaNguoiDung, MaTaiKhoan, LoaiBienDong, SoTien, SoDuTruoc, SoDuSau, GhiChu)
        VALUES
            (@MaNguoiDung, @MaTaiKhoan, 'RUT_TIEN', @SoTien, @SoDuHienTai,
             @SoDuHienTai - @SoTien, ISNULL(@GhiChu, N'Rút tiền từ tài khoản'));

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
        WHERE MaTaiKhoan = @MaTaiKhoan;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
