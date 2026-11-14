USE [QuanLyTaiChinhAI]
GO

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- =========================================================================
-- MODULE: GIAO DỊCH (GiaoDich)
-- MÔ HÌNH: 3 LỚP (GUI -> BUS -> DAL -> Stored Procedure -> SQL Server)
-- =========================================================================

-- 1. SP: sp_GiaoDich_GetByUser
-- Lấy danh sách giao dịch có phân trang, tìm kiếm, lọc theo loại, tài khoản, danh mục, ngày
IF OBJECT_ID('dbo.sp_GiaoDich_GetByUser', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GiaoDich_GetByUser;
GO

CREATE PROCEDURE dbo.sp_GiaoDich_GetByUser
    @MaNguoiDung INT,
    @Keyword NVARCHAR(100) = NULL,
    @LoaiGiaoDich VARCHAR(20) = NULL,        -- 'THU', 'CHI', hoặc NULL/ALL
    @MaTaiKhoan INT = NULL,
    @MaDanhMuc INT = NULL,
    @TuNgay DATETIME = NULL,
    @DenNgay DATETIME = NULL,
    @Page INT = 1,
    @PageSize INT = 10,
    @TotalRecords INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Page IS NULL OR @Page < 1 SET @Page = 1;
    IF @PageSize IS NULL OR @PageSize < 1 SET @PageSize = 10;
    IF @PageSize > 100 SET @PageSize = 100;
    IF @LoaiGiaoDich = 'ALL' OR @LoaiGiaoDich = '' SET @LoaiGiaoDich = NULL;
    IF @Keyword IS NOT NULL SET @Keyword = RTRIM(LTRIM(@Keyword));
    IF @Keyword = '' SET @Keyword = NULL;

    -- Đếm tổng số bản ghi phù hợp
    SELECT @TotalRecords = COUNT(1)
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    LEFT JOIN dbo.TaiKhoanTaiChinh t ON g.MaTaiKhoan = t.MaTaiKhoan
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND g.TrangThai = 1
      AND (@LoaiGiaoDich IS NULL OR g.LoaiGiaoDich = @LoaiGiaoDich)
      AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR g.MaTaiKhoan = @MaTaiKhoan)
      AND (@MaDanhMuc IS NULL OR @MaDanhMuc = 0 OR g.MaDanhMuc = @MaDanhMuc)
      AND (@TuNgay IS NULL OR g.NgayGiaoDich >= CAST(@TuNgay AS DATE))
      AND (@DenNgay IS NULL OR g.NgayGiaoDich < DATEADD(DAY, 1, CAST(@DenNgay AS DATE)))
      AND (@Keyword IS NULL OR (
            g.NoiDung LIKE N'%' + @Keyword + N'%' OR
            d.TenDanhMuc LIKE N'%' + @Keyword + N'%' OR
            t.TenTaiKhoan LIKE N'%' + @Keyword + N'%'
          ));

    -- Trả về dữ liệu trang hiện tại
    SELECT 
        g.MaGiaoDich,
        g.MaNguoiDung,
        g.MaTaiKhoan,
        g.MaDanhMuc,
        g.SoTien,
        g.LoaiGiaoDich,
        ISNULL(g.NoiDung, d.TenDanhMuc) AS NoiDung,
        g.NgayGiaoDich,
        g.Nguon,
        g.NgayTao,
        g.NgayCapNhat,
        g.TrangThai,
        ISNULL(d.TenDanhMuc, N'Chung') AS TenDanhMuc,
        ISNULL(d.BieuTuong, CASE WHEN g.LoaiGiaoDich = 'THU' THEN N'💰' ELSE N'💸' END) AS BieuTuongDanhMuc,
        ISNULL(t.TenTaiKhoan, N'Tài khoản') AS TenTaiKhoan
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    LEFT JOIN dbo.TaiKhoanTaiChinh t ON g.MaTaiKhoan = t.MaTaiKhoan
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND g.TrangThai = 1
      AND (@LoaiGiaoDich IS NULL OR g.LoaiGiaoDich = @LoaiGiaoDich)
      AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR g.MaTaiKhoan = @MaTaiKhoan)
      AND (@MaDanhMuc IS NULL OR @MaDanhMuc = 0 OR g.MaDanhMuc = @MaDanhMuc)
      AND (@TuNgay IS NULL OR g.NgayGiaoDich >= CAST(@TuNgay AS DATE))
      AND (@DenNgay IS NULL OR g.NgayGiaoDich < DATEADD(DAY, 1, CAST(@DenNgay AS DATE)))
      AND (@Keyword IS NULL OR (
            g.NoiDung LIKE N'%' + @Keyword + N'%' OR
            d.TenDanhMuc LIKE N'%' + @Keyword + N'%' OR
            t.TenTaiKhoan LIKE N'%' + @Keyword + N'%'
          ))
    ORDER BY g.NgayGiaoDich DESC, g.MaGiaoDich DESC
    OFFSET (@Page - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END;
GO

-- 2. SP: sp_GiaoDich_GetOverview
-- Lấy thống kê Tổng thu, Tổng chi, Chênh lệch và số lượng giao dịch của người dùng
IF OBJECT_ID('dbo.sp_GiaoDich_GetOverview', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GiaoDich_GetOverview;
GO

CREATE PROCEDURE dbo.sp_GiaoDich_GetOverview
    @MaNguoiDung INT,
    @Thang INT = NULL,
    @Nam INT = NULL,
    @Keyword NVARCHAR(100) = NULL,
    @LoaiGiaoDich VARCHAR(20) = NULL,
    @MaTaiKhoan INT = NULL,
    @MaDanhMuc INT = NULL,
    @TuNgay DATETIME = NULL,
    @DenNgay DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Thang IS NULL SET @Thang = MONTH(GETDATE());
    IF @Nam IS NULL SET @Nam = YEAR(GETDATE());
    IF @LoaiGiaoDich = 'ALL' OR @LoaiGiaoDich = '' SET @LoaiGiaoDich = NULL;
    IF @Keyword IS NOT NULL SET @Keyword = NULLIF(LTRIM(RTRIM(@Keyword)), '');

    DECLARE @TongThu DECIMAL(18, 2) = 0;
    DECLARE @SoGiaoDichThu INT = 0;
    DECLARE @TongChi DECIMAL(18, 2) = 0;
    DECLARE @SoGiaoDichChi INT = 0;

    SELECT 
        @TongThu = ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'THU' THEN SoTien ELSE 0 END), 0),
        @SoGiaoDichThu = COUNT(CASE WHEN LoaiGiaoDich = 'THU' THEN 1 END),
        @TongChi = ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'CHI' THEN SoTien ELSE 0 END), 0),
        @SoGiaoDichChi = COUNT(CASE WHEN LoaiGiaoDich = 'CHI' THEN 1 END)
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    LEFT JOIN dbo.TaiKhoanTaiChinh t ON g.MaTaiKhoan = t.MaTaiKhoan
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND g.TrangThai = 1
      AND (@Thang = 0 OR MONTH(g.NgayGiaoDich) = @Thang)
      AND (@Nam = 0 OR YEAR(g.NgayGiaoDich) = @Nam)
      AND (@LoaiGiaoDich IS NULL OR g.LoaiGiaoDich = @LoaiGiaoDich)
      AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR g.MaTaiKhoan = @MaTaiKhoan)
      AND (@MaDanhMuc IS NULL OR @MaDanhMuc = 0 OR g.MaDanhMuc = @MaDanhMuc)
      AND (@TuNgay IS NULL OR g.NgayGiaoDich >= CAST(@TuNgay AS DATE))
      AND (@DenNgay IS NULL OR g.NgayGiaoDich < DATEADD(DAY, 1, CAST(@DenNgay AS DATE)))
      AND (@Keyword IS NULL OR g.NoiDung LIKE N'%' + @Keyword + N'%'
           OR d.TenDanhMuc LIKE N'%' + @Keyword + N'%'
           OR t.TenTaiKhoan LIKE N'%' + @Keyword + N'%');

    SELECT 
        @TongThu AS TongThu,
        @SoGiaoDichThu AS SoGiaoDichThu,
        @TongChi AS TongChi,
        @SoGiaoDichChi AS SoGiaoDichChi,
        (@TongThu - @TongChi) AS ChenhLech;
END;
GO

-- 3. SP: sp_GiaoDich_GetById
-- Lấy chi tiết giao dịch (kiểm tra quyền sở hữu của MaNguoiDung)
IF OBJECT_ID('dbo.sp_GiaoDich_GetById', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GiaoDich_GetById;
GO

CREATE PROCEDURE dbo.sp_GiaoDich_GetById
    @MaNguoiDung INT,
    @MaGiaoDich BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        g.MaGiaoDich,
        g.MaNguoiDung,
        g.MaTaiKhoan,
        g.MaDanhMuc,
        g.SoTien,
        g.LoaiGiaoDich,
        ISNULL(g.NoiDung, d.TenDanhMuc) AS NoiDung,
        g.NgayGiaoDich,
        g.Nguon,
        g.NgayTao,
        g.NgayCapNhat,
        g.TrangThai,
        ISNULL(d.TenDanhMuc, N'Chung') AS TenDanhMuc,
        ISNULL(d.BieuTuong, CASE WHEN g.LoaiGiaoDich = 'THU' THEN N'💰' ELSE N'💸' END) AS BieuTuongDanhMuc,
        ISNULL(t.TenTaiKhoan, N'Tài khoản') AS TenTaiKhoan
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    LEFT JOIN dbo.TaiKhoanTaiChinh t ON g.MaTaiKhoan = t.MaTaiKhoan
    WHERE g.MaGiaoDich = @MaGiaoDich AND g.MaNguoiDung = @MaNguoiDung;
END;
GO

-- 4. SP: sp_GiaoDich_Insert
-- Thêm giao dịch mới và cập nhật số dư TaiKhoanTaiChinh trong Transaction nguyên tử
IF OBJECT_ID('dbo.sp_GiaoDich_Insert', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GiaoDich_Insert;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GiaoDich_Insert
    @MaNguoiDung INT,
    @MaTaiKhoan INT,
    @MaDanhMuc INT,
    @SoTien DECIMAL(18, 2),
    @LoaiGiaoDich VARCHAR(20),
    @NoiDung NVARCHAR(255) = NULL,
    @GhiChu NVARCHAR(255) = NULL,
    @NgayGiaoDich DATETIME = NULL,
    @Nguon VARCHAR(20) = 'NHAP_TAY'
AS
BEGIN
    SET NOCOUNT ON;

    -- Đồng bộ hai chiều giữa @NoiDung và @GhiChu để tương thích 100% mọi phiên bản gọi
    IF @NoiDung IS NULL AND @GhiChu IS NOT NULL SET @NoiDung = @GhiChu;
    IF @GhiChu IS NULL AND @NoiDung IS NOT NULL SET @GhiChu = @NoiDung;
    IF @NoiDung IS NULL OR LTRIM(RTRIM(@NoiDung)) = '' SET @NoiDung = N'Giao dịch ' + @LoaiGiaoDich;

    IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50001, N'Người dùng không tồn tại.', 1;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
    BEGIN
        THROW 50002, N'Tài khoản tài chính không hợp lệ hoặc đã bị khóa.', 1;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaDanhMuc = @MaDanhMuc AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL) AND TrangThai = 1)
    BEGIN
        THROW 50003, N'Danh mục không tồn tại hoặc không hợp lệ.', 1;
        RETURN;
    END

    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50004, N'Số tiền giao dịch phải lớn hơn 0.', 1;
        RETURN;
    END

    IF @LoaiGiaoDich NOT IN ('THU', 'CHI')
    BEGIN
        THROW 50005, N'Loại giao dịch không hợp lệ (chỉ chấp nhận THU hoặc CHI).', 1;
        RETURN;
    END

    IF @NgayGiaoDich IS NULL SET @NgayGiaoDich = GETDATE();
    IF CAST(@NgayGiaoDich AS DATE) > CAST(GETDATE() AS DATE)
        THROW 50017, N'Ngày giao dịch không được lớn hơn ngày hiện tại.', 1;
    IF @Nguon IS NULL OR @Nguon NOT IN ('API', 'NHAP_TAY') SET @Nguon = 'NHAP_TAY';

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Khóa và kiểm tra lại tài khoản bên trong transaction để tránh thay đổi trạng thái đồng thời.
        DECLARE @SoDuTaiKhoan DECIMAL(18,2), @TrangThaiTaiKhoan BIT;
        SELECT @SoDuTaiKhoan = SoDu, @TrangThaiTaiKhoan = TrangThai
        FROM dbo.TaiKhoanTaiChinh WITH (UPDLOCK, ROWLOCK)
        WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        IF @SoDuTaiKhoan IS NULL OR @TrangThaiTaiKhoan = 0
            THROW 50002, N'Tài khoản tài chính không hợp lệ hoặc đã bị khóa.', 1;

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
            @MaTaiKhoan,
            @MaDanhMuc,
            @SoTien,
            @LoaiGiaoDich,
            @NoiDung,
            @NgayGiaoDich,
            @Nguon,
            GETDATE(),
            1
        );

        DECLARE @NewMaGiaoDich BIGINT = SCOPE_IDENTITY();

        IF @LoaiGiaoDich = 'THU'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu + @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END
        ELSE IF @LoaiGiaoDich = 'CHI'
        BEGIN
            IF @SoDuTaiKhoan < @SoTien
            BEGIN
                THROW 50016, N'Số dư tài khoản không đủ để thực hiện giao dịch chi tiêu.', 1;
            END

            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu - @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END

        COMMIT TRANSACTION;

        EXEC dbo.sp_GiaoDich_GetById @MaNguoiDung = @MaNguoiDung, @MaGiaoDich = @NewMaGiaoDich;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- 5. SP: sp_GiaoDich_Update
-- Sửa giao dịch và đồng bộ điều chỉnh số dư tài khoản trong SQL Transaction nguyên tử
IF OBJECT_ID('dbo.sp_GiaoDich_Update', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GiaoDich_Update;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GiaoDich_Update
    @MaNguoiDung INT,
    @MaGiaoDich BIGINT,
    @MaTaiKhoan INT,
    @MaDanhMuc INT,
    @SoTien DECIMAL(18, 2),
    @LoaiGiaoDich VARCHAR(20),
    @NoiDung NVARCHAR(255) = NULL,
    @GhiChu NVARCHAR(255) = NULL,
    @NgayGiaoDich DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Đồng bộ hai chiều giữa @NoiDung và @GhiChu để tương thích 100% mọi phiên bản gọi
    IF @NoiDung IS NULL AND @GhiChu IS NOT NULL SET @NoiDung = @GhiChu;
    IF @GhiChu IS NULL AND @NoiDung IS NOT NULL SET @GhiChu = @NoiDung;
    IF @NoiDung IS NULL OR LTRIM(RTRIM(@NoiDung)) = '' SET @NoiDung = N'Giao dịch ' + @LoaiGiaoDich;

    BEGIN TRY
        BEGIN TRANSACTION;

    DECLARE @OldMaTaiKhoan INT;
    DECLARE @OldMaDanhMuc INT;
    DECLARE @OldSoTien DECIMAL(18, 2);
    DECLARE @OldLoai VARCHAR(20);

    SELECT 
        @OldMaTaiKhoan = MaTaiKhoan,
        @OldMaDanhMuc = MaDanhMuc,
        @OldSoTien = SoTien,
        @OldLoai = LoaiGiaoDich
    FROM dbo.GiaoDich WITH (UPDLOCK, ROWLOCK)
    WHERE MaGiaoDich = @MaGiaoDich AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1;

    IF @OldMaTaiKhoan IS NULL
    BEGIN
        THROW 50006, N'Giao dịch không tồn tại hoặc bạn không có quyền chỉnh sửa.', 1;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung AND (TrangThai = 1 OR MaTaiKhoan = @OldMaTaiKhoan))
    BEGIN
        THROW 50007, N'Tài khoản tài chính không hợp lệ.', 1;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaDanhMuc = @MaDanhMuc AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL) AND (TrangThai = 1 OR MaDanhMuc = @OldMaDanhMuc))
    BEGIN
        THROW 50008, N'Danh mục không hợp lệ.', 1;
        RETURN;
    END

    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50009, N'Số tiền giao dịch phải lớn hơn 0.', 1;
        RETURN;
    END

    IF @LoaiGiaoDich NOT IN ('THU', 'CHI')
    BEGIN
        THROW 50010, N'Loại giao dịch không hợp lệ.', 1;
        RETURN;
    END

    IF @NgayGiaoDich IS NULL SET @NgayGiaoDich = GETDATE();
    IF CAST(@NgayGiaoDich AS DATE) > CAST(GETDATE() AS DATE)
        THROW 50017, N'Ngày giao dịch không được lớn hơn ngày hiện tại.', 1;

        -- Khóa các tài khoản theo cùng thứ tự để tránh deadlock và chỉ cập nhật phần chênh lệch ròng.
        DECLARE @LockAccountId INT;
        SELECT @LockAccountId = MaTaiKhoan
        FROM dbo.TaiKhoanTaiChinh WITH (UPDLOCK, ROWLOCK)
        WHERE MaNguoiDung = @MaNguoiDung AND MaTaiKhoan IN (@OldMaTaiKhoan, @MaTaiKhoan)
        ORDER BY MaTaiKhoan;

        DECLARE @OldEffect DECIMAL(18,2) = CASE WHEN @OldLoai = 'THU' THEN @OldSoTien ELSE -@OldSoTien END;
        DECLARE @NewEffect DECIMAL(18,2) = CASE WHEN @LoaiGiaoDich = 'THU' THEN @SoTien ELSE -@SoTien END;

        IF @OldMaTaiKhoan = @MaTaiKhoan
        BEGIN
            DECLARE @CurrentBalance DECIMAL(18,2) = (SELECT SoDu FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan);
            IF @CurrentBalance - @OldEffect + @NewEffect < 0
                THROW 50016, N'Số dư tài khoản không đủ để cập nhật giao dịch.', 1;

            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu - @OldEffect + @NewEffect
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END
        ELSE
        BEGIN
            DECLARE @OldBalance DECIMAL(18,2) = (SELECT SoDu FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @OldMaTaiKhoan);
            DECLARE @NewBalance DECIMAL(18,2) = (SELECT SoDu FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan);
            IF @OldBalance - @OldEffect < 0 OR @NewBalance + @NewEffect < 0
                THROW 50016, N'Số dư tài khoản không đủ để chuyển giao dịch sang tài khoản đã chọn.', 1;

            UPDATE dbo.TaiKhoanTaiChinh SET SoDu = SoDu - @OldEffect
            WHERE MaTaiKhoan = @OldMaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
            UPDATE dbo.TaiKhoanTaiChinh SET SoDu = SoDu + @NewEffect
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END

        -- 3. Cập nhật thông tin giao dịch
        UPDATE dbo.GiaoDich
        SET 
            MaTaiKhoan = @MaTaiKhoan,
            MaDanhMuc = @MaDanhMuc,
            SoTien = @SoTien,
            LoaiGiaoDich = @LoaiGiaoDich,
            NoiDung = @NoiDung,
            NgayGiaoDich = @NgayGiaoDich,
            NgayCapNhat = GETDATE()
        WHERE MaGiaoDich = @MaGiaoDich AND MaNguoiDung = @MaNguoiDung;

        COMMIT TRANSACTION;

        EXEC dbo.sp_GiaoDich_GetById @MaNguoiDung = @MaNguoiDung, @MaGiaoDich = @MaGiaoDich;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- 6. SP: sp_GiaoDich_Delete
-- Hủy giao dịch và hoàn tác số dư tài khoản trong SQL Transaction nguyên tử
IF OBJECT_ID('dbo.sp_GiaoDich_Delete', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GiaoDich_Delete;
GO

CREATE PROCEDURE dbo.sp_GiaoDich_Delete
    @MaNguoiDung INT,
    @MaGiaoDich BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

    DECLARE @MaTaiKhoan INT;
    DECLARE @SoTien DECIMAL(18, 2);
    DECLARE @LoaiGiaoDich VARCHAR(20);
    DECLARE @TrangThai BIT;

    SELECT 
        @MaTaiKhoan = MaTaiKhoan,
        @SoTien = SoTien,
        @LoaiGiaoDich = LoaiGiaoDich,
        @TrangThai = TrangThai
    FROM dbo.GiaoDich WITH (UPDLOCK, ROWLOCK)
    WHERE MaGiaoDich = @MaGiaoDich AND MaNguoiDung = @MaNguoiDung;

    IF @MaTaiKhoan IS NULL
    BEGIN
        THROW 50011, N'Giao dịch không tồn tại hoặc bạn không có quyền xóa.', 1;
        RETURN;
    END

    IF @TrangThai = 0
    BEGIN
        THROW 50012, N'Giao dịch này đã được hủy trước đó.', 1;
        RETURN;
    END

        -- Hoàn tác số dư tài khoản
        IF @LoaiGiaoDich = 'THU'
        BEGIN
            DECLARE @SoDuHienTai DECIMAL(18,2);
            SELECT @SoDuHienTai = SoDu
            FROM dbo.TaiKhoanTaiChinh WITH (UPDLOCK, ROWLOCK)
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;

            IF @SoDuHienTai < @SoTien
                THROW 50016, N'Không thể hủy khoản thu vì số tiền này đã được sử dụng. Số dư hiện tại không đủ để hoàn tác.', 1;

            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu - @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END
        ELSE IF @LoaiGiaoDich = 'CHI'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu + @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END

        -- Chuyển trạng thái sang đã hủy (soft delete)
        UPDATE dbo.GiaoDich
        SET TrangThai = 0,
            NgayCapNhat = GETDATE()
        WHERE MaGiaoDich = @MaGiaoDich AND MaNguoiDung = @MaNguoiDung;

        COMMIT TRANSACTION;

        SELECT 1 AS Success;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
