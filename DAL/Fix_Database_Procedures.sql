USE [QuanLyTaiChinhAI]
GO

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- =========================================================================
-- PHẦN 1: SỬA TOÀN BỘ STORED PROCEDURES CHO MODULE GIAO DỊCH (GiaoDich)
-- =========================================================================

-- 1.1. SP: sp_GiaoDich_GetById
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
        g.NoiDung,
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

-- 1.2. SP: sp_GiaoDich_Insert (Sửa tham số @NoiDung và trả về chi tiết DTO)
IF OBJECT_ID('dbo.sp_GiaoDich_Insert', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GiaoDich_Insert;
GO

CREATE PROCEDURE dbo.sp_GiaoDich_Insert
    @MaNguoiDung INT,
    @MaTaiKhoan INT,
    @MaDanhMuc INT,
    @SoTien DECIMAL(18, 2),
    @LoaiGiaoDich VARCHAR(20),
    @NoiDung NVARCHAR(255) = NULL,
    @NgayGiaoDich DATETIME = NULL,
    @Nguon VARCHAR(20) = 'NHAP_TAY'
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra người dùng tồn tại
    IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50001, N'Người dùng không tồn tại.', 1;
        RETURN;
    END

    -- Kiểm tra tài khoản thuộc người dùng và đang hoạt động
    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
    BEGIN
        THROW 50002, N'Tài khoản tài chính không hợp lệ hoặc đã bị khóa.', 1;
        RETURN;
    END

    -- Kiểm tra danh mục
    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaDanhMuc = @MaDanhMuc AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL) AND TrangThai = 1)
    BEGIN
        THROW 50003, N'Danh mục không tồn tại hoặc không hợp lệ.', 1;
        RETURN;
    END

    -- Kiểm tra số tiền
    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50004, N'Số tiền giao dịch phải lớn hơn 0.', 1;
        RETURN;
    END

    -- Kiểm tra loại giao dịch
    IF @LoaiGiaoDich NOT IN ('THU', 'CHI')
    BEGIN
        THROW 50005, N'Loại giao dịch không hợp lệ (chỉ chấp nhận THU hoặc CHI).', 1;
        RETURN;
    END

    IF @NgayGiaoDich IS NULL SET @NgayGiaoDich = GETDATE();
    IF @Nguon IS NULL OR @Nguon NOT IN ('API', 'NHAP_TAY', 'DINH_KY') SET @Nguon = 'NHAP_TAY';

    BEGIN TRY
        BEGIN TRANSACTION;

        -- 1. Thêm bản ghi GiaoDich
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

        -- 2. Cập nhật số dư tài khoản
        IF @LoaiGiaoDich = 'THU'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu + @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END
        ELSE IF @LoaiGiaoDich = 'CHI'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu - @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END

        COMMIT TRANSACTION;

        -- Trả về giao dịch vừa tạo
        EXEC dbo.sp_GiaoDich_GetById @MaNguoiDung = @MaNguoiDung, @MaGiaoDich = @NewMaGiaoDich;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- 1.3. SP: sp_GiaoDich_Update (Sửa tham số @NoiDung và trả về chi tiết DTO)
IF OBJECT_ID('dbo.sp_GiaoDich_Update', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GiaoDich_Update;
GO

CREATE PROCEDURE dbo.sp_GiaoDich_Update
    @MaNguoiDung INT,
    @MaGiaoDich BIGINT,
    @MaTaiKhoan INT,
    @MaDanhMuc INT,
    @SoTien DECIMAL(18, 2),
    @LoaiGiaoDich VARCHAR(20),
    @NoiDung NVARCHAR(255) = NULL,
    @NgayGiaoDich DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra giao dịch tồn tại và thuộc về user
    DECLARE @OldMaTaiKhoan INT;
    DECLARE @OldSoTien DECIMAL(18, 2);
    DECLARE @OldLoai VARCHAR(20);

    SELECT 
        @OldMaTaiKhoan = MaTaiKhoan,
        @OldSoTien = SoTien,
        @OldLoai = LoaiGiaoDich
    FROM dbo.GiaoDich
    WHERE MaGiaoDich = @MaGiaoDich AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1;

    IF @OldMaTaiKhoan IS NULL
    BEGIN
        THROW 50006, N'Giao dịch không tồn tại hoặc bạn không có quyền chỉnh sửa.', 1;
        RETURN;
    END

    -- Kiểm tra tài khoản mới
    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
    BEGIN
        THROW 50007, N'Tài khoản tài chính không hợp lệ.', 1;
        RETURN;
    END

    -- Kiểm tra danh mục mới
    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaDanhMuc = @MaDanhMuc AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL) AND TrangThai = 1)
    BEGIN
        THROW 50008, N'Danh mục không hợp lệ.', 1;
        RETURN;
    END

    -- Kiểm tra số tiền
    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50009, N'Số tiền giao dịch phải lớn hơn 0.', 1;
        RETURN;
    END

    -- Kiểm tra loại
    IF @LoaiGiaoDich NOT IN ('THU', 'CHI')
    BEGIN
        THROW 50010, N'Loại giao dịch không hợp lệ.', 1;
        RETURN;
    END

    IF @NgayGiaoDich IS NULL SET @NgayGiaoDich = GETDATE();

    BEGIN TRY
        BEGIN TRANSACTION;

        -- 1. Hoàn tác tác động của giao dịch cũ lên tài khoản cũ
        IF @OldLoai = 'THU'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu - @OldSoTien
            WHERE MaTaiKhoan = @OldMaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END
        ELSE IF @OldLoai = 'CHI'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu + @OldSoTien
            WHERE MaTaiKhoan = @OldMaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END

        -- 2. Cập nhật bản ghi GiaoDich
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

        -- 3. Áp dụng tác động mới lên tài khoản mới
        IF @LoaiGiaoDich = 'THU'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu + @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END
        ELSE IF @LoaiGiaoDich = 'CHI'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu - @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END

        COMMIT TRANSACTION;

        -- Trả về giao dịch sau khi cập nhật
        EXEC dbo.sp_GiaoDich_GetById @MaNguoiDung = @MaNguoiDung, @MaGiaoDich = @MaGiaoDich;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- 1.4. SP: sp_GiaoDich_Delete
IF OBJECT_ID('dbo.sp_GiaoDich_Delete', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GiaoDich_Delete;
GO

CREATE PROCEDURE dbo.sp_GiaoDich_Delete
    @MaNguoiDung INT,
    @MaGiaoDich BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaTaiKhoan INT;
    DECLARE @SoTien DECIMAL(18, 2);
    DECLARE @LoaiGiaoDich VARCHAR(20);

    SELECT 
        @MaTaiKhoan = MaTaiKhoan,
        @SoTien = SoTien,
        @LoaiGiaoDich = LoaiGiaoDich
    FROM dbo.GiaoDich
    WHERE MaGiaoDich = @MaGiaoDich AND MaNguoiDung = @MaNguoiDung;

    IF @MaTaiKhoan IS NULL
    BEGIN
        THROW 50011, N'Giao dịch không tồn tại hoặc bạn không có quyền xóa.', 1;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        -- 1. Hoàn tác số dư
        IF @LoaiGiaoDich = 'THU'
        BEGIN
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

        -- 2. Đổi trạng thái sang HỦY (TrangThai = 0), không xóa hẳn khỏi cơ sở dữ liệu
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


-- =========================================================================
-- PHẦN 2: SỬA TOÀN BỘ STORED PROCEDURES CHO MODULE ĐỊNH KỲ (DinhKy)
-- =========================================================================

-- 2.1. SP: sp_DinhKy_GetByUser (Đầy đủ 5 tham số và đầy đủ cột alias)
CREATE OR ALTER PROCEDURE dbo.sp_DinhKy_GetByUser
    @MaNguoiDung INT,
    @Keyword NVARCHAR(100) = NULL,
    @Loai VARCHAR(20) = NULL,             -- 'THU', 'CHI', 'CHUYEN_TIEN', hoặc 'ALL'/NULL
    @TrangThaiText VARCHAR(20) = NULL,     -- 'HOAT_DONG', 'TAM_DUNG', 'DA_KET_THUC', hoặc 'ALL'/NULL
    @TanSuat VARCHAR(30) = NULL            -- 'HANG_NGAY', 'HANG_TUAN', 'HANG_THANG', 'HANG_NAM', hoặc 'ALL'/NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Loai = 'ALL' OR @Loai = '' SET @Loai = NULL;
    IF @TrangThaiText = 'ALL' OR @TrangThaiText = '' SET @TrangThaiText = NULL;
    IF @TanSuat = 'ALL' OR @TanSuat = '' SET @TanSuat = NULL;
    IF @Keyword IS NOT NULL SET @Keyword = RTRIM(LTRIM(@Keyword));
    IF @Keyword = '' SET @Keyword = NULL;

    SELECT 
        g.MaDinhKy,
        g.MaNguoiDung,
        g.MaTaiKhoan AS TaiKhoanNguon,
        ISNULL(tNguon.TenTaiKhoan, N'Tài khoản nguồn') AS TenTaiKhoanNguon,
        ISNULL(tNguon.LoaiTaiKhoan, N'TIEN_MAT') AS LoaiTaiKhoanNguon,
        tNguon.SoDu AS SoDuNguon,
        g.TaiKhoanDich,
        ISNULL(tDich.TenTaiKhoan, N'') AS TenTaiKhoanDich,
        ISNULL(tDich.LoaiTaiKhoan, N'') AS LoaiTaiKhoanDich,
        g.MaDanhMuc,
        ISNULL(d.TenDanhMuc, CASE WHEN g.Loai = 'CHUYEN_TIEN' THEN N'Chuyển tiền nội bộ' ELSE N'Chung' END) AS TenDanhMuc,
        ISNULL(d.BieuTuong, CASE 
            WHEN g.Loai = 'CHUYEN_TIEN' THEN '🔁'
            WHEN g.Loai = 'THU' THEN '💰'
            ELSE '💸' END) AS BieuTuongDanhMuc,
        g.TenGiaoDich,
        g.SoTien,
        g.Loai,
        g.TanSuat,
        g.NgayBatDau,
        g.NgayTiepTheo,
        g.NgayKetThuc,
        g.SoLanDaThucHien,
        g.TongSoLanLap,
        ISNULL(g.GhiChu, '') AS GhiChu,
        g.TrangThaiText,
        g.TrangThai,
        DATEDIFF(DAY, CAST(GETDATE() AS DATE), g.NgayTiepTheo) AS SoNgayConLai,
        (SELECT COUNT(1) FROM dbo.LichSuThucHienDinhKy ls 
         WHERE ls.MaDinhKy = g.MaDinhKy AND ls.TrangThai = 'THAT_BAI') AS SoLanThatBai
    FROM dbo.GiaoDichDinhKy g
    LEFT JOIN dbo.TaiKhoanTaiChinh tNguon ON g.MaTaiKhoan = tNguon.MaTaiKhoan
    LEFT JOIN dbo.TaiKhoanTaiChinh tDich ON g.TaiKhoanDich = tDich.MaTaiKhoan
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND (@Loai IS NULL OR g.Loai = @Loai)
      AND (@TrangThaiText IS NULL OR g.TrangThaiText = @TrangThaiText)
      AND (@TanSuat IS NULL OR g.TanSuat = @TanSuat)
      AND (@Keyword IS NULL OR (
            g.TenGiaoDich LIKE N'%' + @Keyword + N'%' OR
            ISNULL(g.GhiChu, '') LIKE N'%' + @Keyword + N'%' OR
            tNguon.TenTaiKhoan LIKE N'%' + @Keyword + N'%' OR
            ISNULL(tDich.TenTaiKhoan, '') LIKE N'%' + @Keyword + N'%' OR
            ISNULL(d.TenDanhMuc, '') LIKE N'%' + @Keyword + N'%'
          ))
    ORDER BY 
        CASE g.TrangThaiText 
            WHEN 'HOAT_DONG' THEN 1 
            WHEN 'TAM_DUNG' THEN 2 
            ELSE 3 
        END ASC,
        g.NgayTiepTheo ASC,
        g.MaDinhKy DESC;
END;
GO

-- 2.2. SP: sp_DinhKy_GetById
CREATE OR ALTER PROCEDURE dbo.sp_DinhKy_GetById
    @MaNguoiDung INT,
    @MaDinhKy INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        g.MaDinhKy,
        g.MaNguoiDung,
        g.MaTaiKhoan AS TaiKhoanNguon,
        ISNULL(tNguon.TenTaiKhoan, N'Tài khoản nguồn') AS TenTaiKhoanNguon,
        ISNULL(tNguon.LoaiTaiKhoan, N'TIEN_MAT') AS LoaiTaiKhoanNguon,
        tNguon.SoDu AS SoDuNguon,
        g.TaiKhoanDich,
        ISNULL(tDich.TenTaiKhoan, N'') AS TenTaiKhoanDich,
        ISNULL(tDich.LoaiTaiKhoan, N'') AS LoaiTaiKhoanDich,
        g.MaDanhMuc,
        ISNULL(d.TenDanhMuc, CASE WHEN g.Loai = 'CHUYEN_TIEN' THEN N'Chuyển tiền nội bộ' ELSE N'Chung' END) AS TenDanhMuc,
        ISNULL(d.BieuTuong, CASE 
            WHEN g.Loai = 'CHUYEN_TIEN' THEN '🔁'
            WHEN g.Loai = 'THU' THEN '💰'
            ELSE '💸' END) AS BieuTuongDanhMuc,
        g.TenGiaoDich,
        g.SoTien,
        g.Loai,
        g.TanSuat,
        g.NgayBatDau,
        g.NgayTiepTheo,
        g.NgayKetThuc,
        g.SoLanDaThucHien,
        g.TongSoLanLap,
        ISNULL(g.GhiChu, '') AS GhiChu,
        g.TrangThaiText,
        g.TrangThai,
        DATEDIFF(DAY, CAST(GETDATE() AS DATE), g.NgayTiepTheo) AS SoNgayConLai,
        (SELECT COUNT(1) FROM dbo.LichSuThucHienDinhKy ls 
         WHERE ls.MaDinhKy = g.MaDinhKy AND ls.TrangThai = 'THAT_BAI') AS SoLanThatBai
    FROM dbo.GiaoDichDinhKy g
    LEFT JOIN dbo.TaiKhoanTaiChinh tNguon ON g.MaTaiKhoan = tNguon.MaTaiKhoan
    LEFT JOIN dbo.TaiKhoanTaiChinh tDich ON g.TaiKhoanDich = tDich.MaTaiKhoan
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    WHERE g.MaDinhKy = @MaDinhKy AND g.MaNguoiDung = @MaNguoiDung;
END;
GO

-- 2.3. SP: sp_DinhKy_GetThongKe
CREATE OR ALTER PROCEDURE dbo.sp_DinhKy_GetThongKe
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TongChiThang DECIMAL(18,2) = 0;
    DECLARE @TongThuThang DECIMAL(18,2) = 0;
    DECLARE @SoLichHoatDong INT = 0;
    DECLARE @SoLichSapDenHan INT = 0;
    DECLARE @SoLichTamDung INT = 0;
    DECLARE @SoLichDaKetThuc INT = 0;

    SELECT @TongChiThang = ISNULL(SUM(
        CASE g.TanSuat
            WHEN 'HANG_NGAY' THEN g.SoTien * 30.0
            WHEN 'HANG_TUAN' THEN g.SoTien * 4.33
            WHEN 'HANG_THANG' THEN g.SoTien
            WHEN 'HANG_NAM' THEN g.SoTien / 12.0
            ELSE g.SoTien
        END
    ), 0)
    FROM dbo.GiaoDichDinhKy g
    WHERE g.MaNguoiDung = @MaNguoiDung 
      AND g.Loai = 'CHI' 
      AND g.TrangThaiText = 'HOAT_DONG';

    SELECT @TongThuThang = ISNULL(SUM(
        CASE g.TanSuat
            WHEN 'HANG_NGAY' THEN g.SoTien * 30.0
            WHEN 'HANG_TUAN' THEN g.SoTien * 4.33
            WHEN 'HANG_THANG' THEN g.SoTien
            WHEN 'HANG_NAM' THEN g.SoTien / 12.0
            ELSE g.SoTien
        END
    ), 0)
    FROM dbo.GiaoDichDinhKy g
    WHERE g.MaNguoiDung = @MaNguoiDung 
      AND g.Loai = 'THU' 
      AND g.TrangThaiText = 'HOAT_DONG';

    SELECT 
        @SoLichHoatDong = COUNT(CASE WHEN TrangThaiText = 'HOAT_DONG' THEN 1 END),
        @SoLichTamDung = COUNT(CASE WHEN TrangThaiText = 'TAM_DUNG' THEN 1 END),
        @SoLichDaKetThuc = COUNT(CASE WHEN TrangThaiText = 'DA_KET_THUC' THEN 1 END),
        @SoLichSapDenHan = COUNT(CASE WHEN TrangThaiText = 'HOAT_DONG' AND NgayTiepTheo <= DATEADD(DAY, 7, CAST(GETDATE() AS DATE)) THEN 1 END)
    FROM dbo.GiaoDichDinhKy
    WHERE MaNguoiDung = @MaNguoiDung;

    SELECT 
        @TongChiThang AS TongChiThang,
        @TongThuThang AS TongThuThang,
        @SoLichHoatDong AS SoLichHoatDong,
        @SoLichSapDenHan AS SoLichSapDenHan,
        @SoLichTamDung AS SoLichTamDung,
        @SoLichDaKetThuc AS SoLichDaKetThuc;
END;
GO
