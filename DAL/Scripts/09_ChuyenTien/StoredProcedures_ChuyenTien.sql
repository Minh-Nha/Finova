-- =========================================================================
-- MODULE: CHUYỂN TIỀN NỘI BỘ (ChuyenTien)
-- DỰ ÁN: FINOVA - Quản lý tài chính cá nhân
-- DATABASE: QuanLyTaiChinhAI
-- KIẾN TRÚC: 3 Lớp (GUI -> BUS -> DAL -> Stored Procedure -> SQL Server)
-- =========================================================================

USE [QuanLyTaiChinhAI]
GO

-- 1. SP: sp_ChuyenTien_GetAccounts
-- Lấy danh sách tài khoản tài chính đang hoạt động (loại trừ Tiền mặt)
IF OBJECT_ID('dbo.sp_ChuyenTien_GetAccounts', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_ChuyenTien_GetAccounts;
GO

CREATE PROCEDURE dbo.sp_ChuyenTien_GetAccounts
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
      AND TrangThai = 1
      AND LOWER(LoaiTaiKhoan) NOT LIKE '%tien mat%'
      AND LOWER(LoaiTaiKhoan) NOT LIKE N'%tiền mặt%'
    ORDER BY TenTaiKhoan ASC;
END
GO

-- 2. SP: sp_ChuyenTien_GetByUser
-- Lấy lịch sử chuyển tiền nội bộ
IF OBJECT_ID('dbo.sp_ChuyenTien_GetByUser', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_ChuyenTien_GetByUser;
GO

CREATE PROCEDURE dbo.sp_ChuyenTien_GetByUser
    @MaNguoiDung INT,
    @Top INT = 20
AS
BEGIN
    SET NOCOUNT ON;

    IF @Top IS NULL OR @Top <= 0 SET @Top = 20;

    SELECT TOP (@Top)
        c.MaChuyenTien,
        c.MaNguoiDung,
        c.TaiKhoanNguon,
        tNguon.TenTaiKhoan AS TenTaiKhoanNguon,
        tNguon.LoaiTaiKhoan AS LoaiTaiKhoanNguon,
        c.TaiKhoanDich,
        tDich.TenTaiKhoan AS TenTaiKhoanDich,
        tDich.LoaiTaiKhoan AS LoaiTaiKhoanDich,
        c.SoTien,
        c.NgayChuyen,
        c.NoiDung,
        c.NgayTao
    FROM dbo.ChuyenTien c
    INNER JOIN dbo.TaiKhoanTaiChinh tNguon ON c.TaiKhoanNguon = tNguon.MaTaiKhoan
    INNER JOIN dbo.TaiKhoanTaiChinh tDich ON c.TaiKhoanDich = tDich.MaTaiKhoan
    WHERE c.MaNguoiDung = @MaNguoiDung
    ORDER BY c.NgayChuyen DESC, c.MaChuyenTien DESC;
END
GO

-- 3. SP: sp_ChuyenTien_ThucHien
-- Thực hiện chuyển tiền nội bộ nguyên tử (Atomic Transaction)
IF OBJECT_ID('dbo.sp_ChuyenTien_ThucHien', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_ChuyenTien_ThucHien;
GO

CREATE PROCEDURE dbo.sp_ChuyenTien_ThucHien
    @MaNguoiDung INT,
    @TaiKhoanNguon INT,
    @TaiKhoanDich INT,
    @SoTien DECIMAL(18, 2),
    @NgayChuyen DATETIME = NULL,
    @NoiDung NVARCHAR(255) = NULL,
    @MaChuyenTienMoi BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @MaNguoiDung IS NULL OR @MaNguoiDung <= 0
    BEGIN
        RAISERROR(N'Mã người dùng không hợp lệ.', 16, 1);
        RETURN;
    END

    IF @TaiKhoanNguon IS NULL OR @TaiKhoanNguon <= 0
    BEGIN
        RAISERROR(N'Vui lòng chọn tài khoản nguồn.', 16, 1);
        RETURN;
    END

    IF @TaiKhoanDich IS NULL OR @TaiKhoanDich <= 0
    BEGIN
        RAISERROR(N'Vui lòng chọn tài khoản đích.', 16, 1);
        RETURN;
    END

    IF @TaiKhoanNguon = @TaiKhoanDich
    BEGIN
        RAISERROR(N'Tài khoản nguồn và tài khoản đích không được trùng nhau.', 16, 1);
        RETURN;
    END

    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        RAISERROR(N'Số tiền chuyển phải lớn hơn 0.', 16, 1);
        RETURN;
    END

    IF @NgayChuyen IS NULL
    BEGIN
        SET @NgayChuyen = GETDATE();
    END

    BEGIN TRANSACTION;

    BEGIN TRY
        DECLARE @SoDuNguonHienTai DECIMAL(18, 2);
        DECLARE @TrangThaiNguon BIT;
        DECLARE @LoaiNguon NVARCHAR(50);

        SELECT 
            @SoDuNguonHienTai = SoDu,
            @TrangThaiNguon = TrangThai,
            @LoaiNguon = LoaiTaiKhoan
        FROM dbo.TaiKhoanTaiChinh WITH (UPDLOCK, ROWLOCK)
        WHERE MaTaiKhoan = @TaiKhoanNguon
          AND MaNguoiDung = @MaNguoiDung;

        IF @SoDuNguonHienTai IS NULL
        BEGIN
            RAISERROR(N'Tài khoản nguồn không tồn tại hoặc bạn không có quyền thao tác.', 16, 1);
        END

        IF @TrangThaiNguon = 0
        BEGIN
            RAISERROR(N'Tài khoản nguồn hiện đang bị khóa.', 16, 1);
        END

        IF LOWER(@LoaiNguon) LIKE '%tien mat%' OR LOWER(@LoaiNguon) LIKE N'%tiền mặt%'
        BEGIN
            RAISERROR(N'Tài khoản Tiền mặt không hỗ trợ chuyển tiền nội bộ.', 16, 1);
        END

        DECLARE @SoDuDichHienTai DECIMAL(18, 2);
        DECLARE @TrangThaiDich BIT;
        DECLARE @LoaiDich NVARCHAR(50);

        SELECT 
            @SoDuDichHienTai = SoDu,
            @TrangThaiDich = TrangThai,
            @LoaiDich = LoaiTaiKhoan
        FROM dbo.TaiKhoanTaiChinh WITH (UPDLOCK, ROWLOCK)
        WHERE MaTaiKhoan = @TaiKhoanDich
          AND MaNguoiDung = @MaNguoiDung;

        IF @SoDuDichHienTai IS NULL
        BEGIN
            RAISERROR(N'Tài khoản đích không tồn tại hoặc bạn không có quyền thao tác.', 16, 1);
        END

        IF @TrangThaiDich = 0
        BEGIN
            RAISERROR(N'Tài khoản đích hiện đang bị khóa.', 16, 1);
        END

        IF LOWER(@LoaiDich) LIKE '%tien mat%' OR LOWER(@LoaiDich) LIKE N'%tiền mặt%'
        BEGIN
            RAISERROR(N'Tài khoản Tiền mặt không hỗ trợ chuyển tiền nội bộ.', 16, 1);
        END

        IF @SoDuNguonHienTai < @SoTien
        BEGIN
            RAISERROR(N'Số dư tài khoản nguồn không đủ để thực hiện chuyển tiền.', 16, 1);
        END

        UPDATE dbo.TaiKhoanTaiChinh
        SET SoDu = SoDu - @SoTien
        WHERE MaTaiKhoan = @TaiKhoanNguon
          AND MaNguoiDung = @MaNguoiDung;

        UPDATE dbo.TaiKhoanTaiChinh
        SET SoDu = SoDu + @SoTien
        WHERE MaTaiKhoan = @TaiKhoanDich
          AND MaNguoiDung = @MaNguoiDung;

        INSERT INTO dbo.ChuyenTien (
            MaNguoiDung,
            TaiKhoanNguon,
            TaiKhoanDich,
            SoTien,
            NgayChuyen,
            NoiDung,
            NgayTao
        )
        VALUES (
            @MaNguoiDung,
            @TaiKhoanNguon,
            @TaiKhoanDich,
            @SoTien,
            @NgayChuyen,
            @NoiDung,
            GETDATE()
        );

        SET @MaChuyenTienMoi = SCOPE_IDENTITY();

        COMMIT TRANSACTION;

        SELECT 
            @MaChuyenTienMoi AS MaChuyenTien,
            (@SoDuNguonHienTai - @SoTien) AS SoDuNguonMoi,
            (@SoDuDichHienTai + @SoTien) AS SoDuDichMoi;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrorState INT = ERROR_STATE();

        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END
GO
