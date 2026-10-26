USE [QuanLyTaiChinhAI]
GO

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- =========================================================================
-- MODULE: ĐỊNH KỲ (Recurring Schedules - Thu, Chi, Chuyển tiền)
-- KIẾN TRÚC: 3 LỚP (GUI -> BUS -> DAL -> Stored Procedure -> SQL Server)
-- =========================================================================

-- 1. DATABASE SCHEMA MIGRATION / UPGRADES (IDEMPOTENT)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.GiaoDichDinhKy') AND name = 'TaiKhoanDich')
BEGIN
    ALTER TABLE dbo.GiaoDichDinhKy ADD TaiKhoanDich INT NULL;
    ALTER TABLE dbo.GiaoDichDinhKy ADD CONSTRAINT FK_DinhKy_TaiKhoanDich 
        FOREIGN KEY (TaiKhoanDich) REFERENCES dbo.TaiKhoanTaiChinh(MaTaiKhoan);
END
GO

ALTER TABLE dbo.GiaoDichDinhKy ALTER COLUMN MaDanhMuc INT NULL;
GO

IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_DinhKy_Loai')
BEGIN
    ALTER TABLE dbo.GiaoDichDinhKy DROP CONSTRAINT CK_DinhKy_Loai;
END
GO
ALTER TABLE dbo.GiaoDichDinhKy ADD CONSTRAINT CK_DinhKy_Loai 
    CHECK (Loai IN ('THU', 'CHI', 'CHUYEN_TIEN'));
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.GiaoDichDinhKy') AND name = 'GhiChu')
BEGIN
    ALTER TABLE dbo.GiaoDichDinhKy ADD GhiChu NVARCHAR(255) NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.GiaoDichDinhKy') AND name = 'SoLanDaThucHien')
BEGIN
    ALTER TABLE dbo.GiaoDichDinhKy ADD SoLanDaThucHien INT NOT NULL CONSTRAINT DF_DinhKy_SoLanDaThucHien DEFAULT 0;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.GiaoDichDinhKy') AND name = 'TongSoLanLap')
BEGIN
    ALTER TABLE dbo.GiaoDichDinhKy ADD TongSoLanLap INT NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.GiaoDichDinhKy') AND name = 'TrangThaiText')
BEGIN
    ALTER TABLE dbo.GiaoDichDinhKy ADD TrangThaiText VARCHAR(20) NOT NULL CONSTRAINT DF_DinhKy_TrangThaiText DEFAULT 'HOAT_DONG';
END
GO

IF OBJECT_ID(N'dbo.LichSuThucHienDinhKy', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.LichSuThucHienDinhKy (
        MaLichSu BIGINT IDENTITY(1,1) PRIMARY KEY,
        MaDinhKy INT NOT NULL CONSTRAINT FK_LichSu_DinhKy REFERENCES dbo.GiaoDichDinhKy(MaDinhKy) ON DELETE CASCADE,
        MaGiaoDich BIGINT NULL,
        MaChuyenTien BIGINT NULL,
        NgayThucHien DATETIME NOT NULL DEFAULT GETDATE(),
        KyThucHien DATE NOT NULL,
        SoTien DECIMAL(18, 2) NOT NULL,
        TrangThai VARCHAR(20) NOT NULL,
        GhiChuLoi NVARCHAR(500) NULL
    );

    CREATE UNIQUE NONCLUSTERED INDEX UX_LichSuDinhKy_ThanhCong 
    ON dbo.LichSuThucHienDinhKy (MaDinhKy, KyThucHien)
    WHERE TrangThai = 'THANH_CONG';
END
GO

-- 2. STORED PROCEDURE: sp_DinhKy_GetByUser
CREATE OR ALTER PROCEDURE dbo.sp_DinhKy_GetByUser
    @MaNguoiDung INT,
    @Keyword NVARCHAR(100) = NULL,
    @Loai VARCHAR(20) = NULL,
    @TrangThaiText VARCHAR(20) = NULL,
    @TanSuat VARCHAR(30) = NULL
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
            WHEN g.Loai = 'CHUYEN_TIEN' THEN N'🔁'
            WHEN g.Loai = 'THU' THEN N'💰'
            ELSE N'💸' END) AS BieuTuongDanhMuc,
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

-- 3. STORED PROCEDURE: sp_DinhKy_GetById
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

-- 4. STORED PROCEDURE: sp_DinhKy_GetThongKe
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

-- 5. STORED PROCEDURE: sp_DinhKy_Insert
CREATE OR ALTER PROCEDURE dbo.sp_DinhKy_Insert
    @MaNguoiDung INT,
    @TenGiaoDich NVARCHAR(100),
    @Loai VARCHAR(20),
    @SoTien DECIMAL(18, 2),
    @MaTaiKhoan INT,
    @TaiKhoanDich INT = NULL,
    @MaDanhMuc INT = NULL,
    @TanSuat VARCHAR(30),
    @NgayBatDau DATE,
    @NgayTiepTheo DATE = NULL,
    @NgayKetThuc DATE = NULL,
    @TongSoLanLap INT = NULL,
    @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @MaNguoiDung IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50101, N'Người dùng không tồn tại hoặc không hợp lệ.', 1;
        RETURN;
    END

    IF @TenGiaoDich IS NULL OR LTRIM(RTRIM(@TenGiaoDich)) = ''
    BEGIN
        THROW 50102, N'Tên lịch định kỳ không được để trống.', 1;
        RETURN;
    END

    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50103, N'Số tiền định kỳ phải lớn hơn 0.', 1;
        RETURN;
    END

    IF @Loai NOT IN ('THU', 'CHI', 'CHUYEN_TIEN')
    BEGIN
        THROW 50104, N'Loại giao dịch không hợp lệ (THU, CHI, hoặc CHUYEN_TIEN).', 1;
        RETURN;
    END

    IF @TanSuat NOT IN ('HANG_NGAY', 'HANG_TUAN', 'HANG_THANG', 'HANG_NAM')
    BEGIN
        THROW 50105, N'Tần suất lặp lại không hợp lệ.', 1;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
    BEGIN
        THROW 50106, N'Tài khoản thanh toán không tồn tại hoặc không thuộc người dùng.', 1;
        RETURN;
    END

    IF @Loai = 'CHUYEN_TIEN'
    BEGIN
        IF @TaiKhoanDich IS NULL OR @TaiKhoanDich <= 0
        BEGIN
            THROW 50107, N'Vui lòng chọn tài khoản nhận tiền.', 1;
            RETURN;
        END

        IF @TaiKhoanDich = @MaTaiKhoan
        BEGIN
            THROW 50108, N'Tài khoản nguồn và tài khoản nhận không được trùng nhau.', 1;
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @TaiKhoanDich AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
        BEGIN
            THROW 50109, N'Tài khoản nhận tiền không hợp lệ hoặc đã bị khóa.', 1;
            RETURN;
        END
    END
    ELSE
    BEGIN
        IF @MaDanhMuc IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaDanhMuc = @MaDanhMuc AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL))
        BEGIN
            THROW 50110, N'Danh mục được chọn không hợp lệ.', 1;
            RETURN;
        END
    END

    IF @NgayBatDau IS NULL SET @NgayBatDau = CAST(GETDATE() AS DATE);
    IF @NgayTiepTheo IS NULL SET @NgayTiepTheo = @NgayBatDau;

    IF @NgayKetThuc IS NOT NULL AND @NgayKetThuc < @NgayBatDau
    BEGIN
        THROW 50111, N'Ngày kết thúc không được sớm hơn ngày bắt đầu.', 1;
        RETURN;
    END

    INSERT INTO dbo.GiaoDichDinhKy
    (
        MaNguoiDung,
        MaTaiKhoan,
        TaiKhoanDich,
        MaDanhMuc,
        TenGiaoDich,
        SoTien,
        Loai,
        TanSuat,
        NgayBatDau,
        NgayTiepTheo,
        NgayKetThuc,
        TongSoLanLap,
        SoLanDaThucHien,
        GhiChu,
        TrangThaiText,
        TrangThai
    )
    VALUES
    (
        @MaNguoiDung,
        @MaTaiKhoan,
        CASE WHEN @Loai = 'CHUYEN_TIEN' THEN @TaiKhoanDich ELSE NULL END,
        CASE WHEN @Loai = 'CHUYEN_TIEN' THEN NULL ELSE @MaDanhMuc END,
        LTRIM(RTRIM(@TenGiaoDich)),
        @SoTien,
        @Loai,
        @TanSuat,
        @NgayBatDau,
        @NgayTiepTheo,
        @NgayKetThuc,
        @TongSoLanLap,
        0,
        @GhiChu,
        'HOAT_DONG',
        1
    );

    DECLARE @NewMaDinhKy INT = SCOPE_IDENTITY();
    EXEC dbo.sp_DinhKy_GetById @MaNguoiDung = @MaNguoiDung, @MaDinhKy = @NewMaDinhKy;
END;
GO

-- 6. STORED PROCEDURE: sp_DinhKy_Update
CREATE OR ALTER PROCEDURE dbo.sp_DinhKy_Update
    @MaNguoiDung INT,
    @MaDinhKy INT,
    @TenGiaoDich NVARCHAR(100),
    @Loai VARCHAR(20),
    @SoTien DECIMAL(18, 2),
    @MaTaiKhoan INT,
    @TaiKhoanDich INT = NULL,
    @MaDanhMuc INT = NULL,
    @TanSuat VARCHAR(30),
    @NgayBatDau DATE,
    @NgayTiepTheo DATE,
    @NgayKetThuc DATE = NULL,
    @TongSoLanLap INT = NULL,
    @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.GiaoDichDinhKy WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50120, N'Lịch định kỳ không tồn tại hoặc bạn không có quyền chỉnh sửa.', 1;
        RETURN;
    END

    IF @TenGiaoDich IS NULL OR LTRIM(RTRIM(@TenGiaoDich)) = ''
    BEGIN
        THROW 50102, N'Tên lịch định kỳ không được để trống.', 1;
        RETURN;
    END

    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50103, N'Số tiền định kỳ phải lớn hơn 0.', 1;
        RETURN;
    END

    IF @Loai NOT IN ('THU', 'CHI', 'CHUYEN_TIEN')
    BEGIN
        THROW 50104, N'Loại giao dịch không hợp lệ.', 1;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50106, N'Tài khoản nguồn không hợp lệ.', 1;
        RETURN;
    END

    IF @Loai = 'CHUYEN_TIEN'
    BEGIN
        IF @TaiKhoanDich IS NULL OR @TaiKhoanDich <= 0 OR @TaiKhoanDich = @MaTaiKhoan
        BEGIN
            THROW 50108, N'Tài khoản nhận tiền không được trùng tài khoản nguồn.', 1;
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @TaiKhoanDich AND MaNguoiDung = @MaNguoiDung)
        BEGIN
            THROW 50109, N'Tài khoản nhận tiền không hợp lệ.', 1;
            RETURN;
        END
    END

    IF @NgayKetThuc IS NOT NULL AND @NgayKetThuc < @NgayBatDau
    BEGIN
        THROW 50111, N'Ngày kết thúc không được trước ngày bắt đầu.', 1;
        RETURN;
    END

    UPDATE dbo.GiaoDichDinhKy
    SET TenGiaoDich = LTRIM(RTRIM(@TenGiaoDich)),
        Loai = @Loai,
        SoTien = @SoTien,
        MaTaiKhoan = @MaTaiKhoan,
        TaiKhoanDich = CASE WHEN @Loai = 'CHUYEN_TIEN' THEN @TaiKhoanDich ELSE NULL END,
        MaDanhMuc = CASE WHEN @Loai = 'CHUYEN_TIEN' THEN NULL ELSE @MaDanhMuc END,
        TanSuat = @TanSuat,
        NgayBatDau = @NgayBatDau,
        NgayTiepTheo = @NgayTiepTheo,
        NgayKetThuc = @NgayKetThuc,
        TongSoLanLap = @TongSoLanLap,
        GhiChu = @GhiChu
    WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung;

    EXEC dbo.sp_DinhKy_GetById @MaNguoiDung = @MaNguoiDung, @MaDinhKy = @MaDinhKy;
END;
GO

-- 7. STORED PROCEDURE: sp_DinhKy_CapNhatTrangThai
CREATE OR ALTER PROCEDURE dbo.sp_DinhKy_CapNhatTrangThai
    @MaNguoiDung INT,
    @MaDinhKy INT,
    @TrangThaiText VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.GiaoDichDinhKy WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50130, N'Lịch định kỳ không tồn tại hoặc không thuộc người dùng.', 1;
        RETURN;
    END

    IF @TrangThaiText NOT IN ('HOAT_DONG', 'TAM_DUNG', 'DA_KET_THUC')
    BEGIN
        THROW 50131, N'Trạng thái không hợp lệ.', 1;
        RETURN;
    END

    DECLARE @BitTrangThai BIT = CASE WHEN @TrangThaiText = 'HOAT_DONG' THEN 1 ELSE 0 END;

    IF @TrangThaiText = 'HOAT_DONG'
    BEGIN
        UPDATE dbo.GiaoDichDinhKy
        SET TrangThaiText = 'HOAT_DONG',
            TrangThai = 1,
            NgayTiepTheo = CASE 
                WHEN NgayTiepTheo < CAST(GETDATE() AS DATE) THEN CAST(GETDATE() AS DATE)
                ELSE NgayTiepTheo
            END
        WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung;
    END
    ELSE
    BEGIN
        UPDATE dbo.GiaoDichDinhKy
        SET TrangThaiText = @TrangThaiText,
            TrangThai = @BitTrangThai
        WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung;
    END

    SELECT 1 AS KetQua;
END;
GO

-- 8. STORED PROCEDURE: sp_DinhKy_Delete
CREATE OR ALTER PROCEDURE dbo.sp_DinhKy_Delete
    @MaNguoiDung INT,
    @MaDinhKy INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.GiaoDichDinhKy WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50140, N'Lịch định kỳ không tồn tại hoặc đã bị xóa.', 1;
        RETURN;
    END

    DELETE FROM dbo.GiaoDichDinhKy
    WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung;

    SELECT 1 AS KetQua;
END;
GO

-- 9. STORED PROCEDURE: sp_DinhKy_GetLichSuThucHien
CREATE OR ALTER PROCEDURE dbo.sp_DinhKy_GetLichSuThucHien
    @MaNguoiDung INT,
    @MaDinhKy INT,
    @Top INT = 50
AS
BEGIN
    SET NOCOUNT ON;

    IF @Top IS NULL OR @Top <= 0 SET @Top = 50;

    SELECT TOP (@Top)
        ls.MaLichSu,
        ls.MaDinhKy,
        ls.MaGiaoDich,
        ls.MaChuyenTien,
        ls.NgayThucHien,
        ls.KyThucHien,
        ls.SoTien,
        ls.TrangThai,
        ls.GhiChuLoi
    FROM dbo.LichSuThucHienDinhKy ls
    INNER JOIN dbo.GiaoDichDinhKy g ON ls.MaDinhKy = g.MaDinhKy
    WHERE ls.MaDinhKy = @MaDinhKy AND g.MaNguoiDung = @MaNguoiDung
    ORDER BY ls.NgayThucHien DESC, ls.MaLichSu DESC;
END;
GO

-- 10. STORED PROCEDURE: sp_DinhKy_GetDanhSachDenHan
CREATE OR ALTER PROCEDURE dbo.sp_DinhKy_GetDanhSachDenHan
    @MaNguoiDung INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        g.MaDinhKy,
        g.MaNguoiDung,
        g.MaTaiKhoan AS TaiKhoanNguon,
        g.TaiKhoanDich,
        g.MaDanhMuc,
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
        g.TrangThaiText
    FROM dbo.GiaoDichDinhKy g
    WHERE (@MaNguoiDung IS NULL OR g.MaNguoiDung = @MaNguoiDung)
      AND g.TrangThaiText = 'HOAT_DONG'
      AND g.NgayTiepTheo <= CAST(GETDATE() AS DATE)
    ORDER BY g.NgayTiepTheo ASC, g.MaDinhKy ASC;
END;
GO

-- 11. STORED PROCEDURE: sp_DinhKy_ThucThiLich
CREATE OR ALTER PROCEDURE dbo.sp_DinhKy_ThucThiLich
    @MaNguoiDung INT,
    @MaDinhKy INT,
    @KyThucHien DATE = NULL,
    @MaLichSuOutput BIGINT OUTPUT,
    @TrangThaiKetQua VARCHAR(30) OUTPUT,
    @ThongBaoKetQua NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Loai VARCHAR(20), @SoTien DECIMAL(18,2), @MaTaiKhoan INT, @TaiKhoanDich INT, @MaDanhMuc INT;
    DECLARE @TenGiaoDich NVARCHAR(100), @TanSuat VARCHAR(30), @NgayTiepTheo DATE, @NgayKetThuc DATE;
    DECLARE @SoLanDaThucHien INT, @TongSoLanLap INT, @TrangThaiText VARCHAR(20);

    SELECT 
        @Loai = g.Loai,
        @SoTien = g.SoTien,
        @MaTaiKhoan = g.MaTaiKhoan,
        @TaiKhoanDich = g.TaiKhoanDich,
        @MaDanhMuc = g.MaDanhMuc,
        @TenGiaoDich = g.TenGiaoDich,
        @TanSuat = g.TanSuat,
        @NgayTiepTheo = g.NgayTiepTheo,
        @NgayKetThuc = g.NgayKetThuc,
        @SoLanDaThucHien = g.SoLanDaThucHien,
        @TongSoLanLap = g.TongSoLanLap,
        @TrangThaiText = g.TrangThaiText
    FROM dbo.GiaoDichDinhKy g
    WHERE g.MaDinhKy = @MaDinhKy AND g.MaNguoiDung = @MaNguoiDung;

    IF @Loai IS NULL
    BEGIN
        SET @TrangThaiKetQua = 'THAT_BAI';
        SET @ThongBaoKetQua = N'Lịch định kỳ không tồn tại hoặc không thuộc người dùng.';
        RETURN;
    END

    IF @TrangThaiText <> 'HOAT_DONG'
    BEGIN
        SET @TrangThaiKetQua = 'THAT_BAI';
        SET @ThongBaoKetQua = N'Lịch định kỳ đang ở trạng thái ' + @TrangThaiText + N', không thể thực thi.';
        RETURN;
    END

    IF @KyThucHien IS NULL
        SET @KyThucHien = @NgayTiepTheo;

    IF EXISTS (
        SELECT 1 FROM dbo.LichSuThucHienDinhKy 
        WHERE MaDinhKy = @MaDinhKy AND KyThucHien = @KyThucHien AND TrangThai = 'THANH_CONG'
    )
    BEGIN
        SET @TrangThaiKetQua = 'DA_THUC_HIEN';
        SET @ThongBaoKetQua = N'Kỳ ' + CONVERT(VARCHAR(10), @KyThucHien, 103) + N' của lịch này đã được thực thi thành công trước đó.';
        RETURN;
    END

    DECLARE @SoDuHienTai DECIMAL(18,2) = 0;
    SELECT @SoDuHienTai = SoDu FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan;

    IF (@Loai = 'CHI' OR @Loai = 'CHUYEN_TIEN') AND (@SoDuHienTai < @SoTien)
    BEGIN
        INSERT INTO dbo.LichSuThucHienDinhKy (MaDinhKy, NgayThucHien, KyThucHien, SoTien, TrangThai, GhiChuLoi)
        VALUES (@MaDinhKy, GETDATE(), @KyThucHien, @SoTien, 'THAT_BAI', 
                N'Số dư không đủ. Cần: ' + FORMAT(@SoTien, 'N0') + N' đ, Hiện có: ' + FORMAT(@SoDuHienTai, 'N0') + N' đ');

        SET @MaLichSuOutput = SCOPE_IDENTITY();
        SET @TrangThaiKetQua = 'THAT_BAI';
        SET @ThongBaoKetQua = N'Tài khoản nguồn không đủ số dư để thực hiện giao dịch (Thiếu ' + FORMAT(@SoTien - @SoDuHienTai, 'N0') + N' đ).';
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @MaGiaoDichMoi BIGINT = NULL;
        DECLARE @MaChuyenTienMoi BIGINT = NULL;

        IF @Loai = 'CHI' OR @Loai = 'THU'
        BEGIN
            INSERT INTO dbo.GiaoDich
            (
                MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, 
                NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai
            )
            VALUES
            (
                @MaNguoiDung, @MaTaiKhoan, @MaDanhMuc, @SoTien, @Loai,
                N'[Định kỳ] ' + @TenGiaoDich, GETDATE(), 'API', GETDATE(), 1
            );
            SET @MaGiaoDichMoi = SCOPE_IDENTITY();

            IF @Loai = 'THU'
                UPDATE dbo.TaiKhoanTaiChinh SET SoDu = SoDu + @SoTien WHERE MaTaiKhoan = @MaTaiKhoan;
            ELSE
                UPDATE dbo.TaiKhoanTaiChinh SET SoDu = SoDu - @SoTien WHERE MaTaiKhoan = @MaTaiKhoan;
        END
        ELSE IF @Loai = 'CHUYEN_TIEN'
        BEGIN
            INSERT INTO dbo.ChuyenTien
            (
                MaNguoiDung, TaiKhoanNguon, TaiKhoanDich, SoTien, 
                NgayChuyen, NoiDung, NgayTao
            )
            VALUES
            (
                @MaNguoiDung, @MaTaiKhoan, @TaiKhoanDich, @SoTien,
                GETDATE(), N'[Định kỳ] ' + @TenGiaoDich, GETDATE()
            );
            SET @MaChuyenTienMoi = SCOPE_IDENTITY();

            UPDATE dbo.TaiKhoanTaiChinh SET SoDu = SoDu - @SoTien WHERE MaTaiKhoan = @MaTaiKhoan;
            UPDATE dbo.TaiKhoanTaiChinh SET SoDu = SoDu + @SoTien WHERE MaTaiKhoan = @TaiKhoanDich;
        END

        INSERT INTO dbo.LichSuThucHienDinhKy
        (
            MaDinhKy, MaGiaoDich, MaChuyenTien, NgayThucHien, KyThucHien, SoTien, TrangThai, GhiChuLoi
        )
        VALUES
        (
            @MaDinhKy, @MaGiaoDichMoi, @MaChuyenTienMoi, GETDATE(), @KyThucHien, @SoTien, 'THANH_CONG', NULL
        );
        SET @MaLichSuOutput = SCOPE_IDENTITY();

        DECLARE @NgayKeTiep DATE;
        IF @TanSuat = 'HANG_NGAY'
            SET @NgayKeTiep = DATEADD(DAY, 1, @KyThucHien);
        ELSE IF @TanSuat = 'HANG_TUAN'
            SET @NgayKeTiep = DATEADD(DAY, 7, @KyThucHien);
        ELSE IF @TanSuat = 'HANG_THANG'
            SET @NgayKeTiep = DATEADD(MONTH, 1, @KyThucHien);
        ELSE IF @TanSuat = 'HANG_NAM'
            SET @NgayKeTiep = DATEADD(YEAR, 1, @KyThucHien);
        ELSE
            SET @NgayKeTiep = DATEADD(MONTH, 1, @KyThucHien);

        DECLARE @SoLanMoi INT = @SoLanDaThucHien + 1;
        DECLARE @NewTrangThaiText VARCHAR(20) = 'HOAT_DONG';
        DECLARE @NewTrangThaiBit BIT = 1;

        IF (@TongSoLanLap IS NOT NULL AND @SoLanMoi >= @TongSoLanLap)
           OR (@NgayKetThuc IS NOT NULL AND @NgayKeTiep > @NgayKetThuc)
        BEGIN
            SET @NewTrangThaiText = 'DA_KET_THUC';
            SET @NewTrangThaiBit = 0;
        END

        UPDATE dbo.GiaoDichDinhKy
        SET NgayTiepTheo = @NgayKeTiep,
            SoLanDaThucHien = @SoLanMoi,
            TrangThaiText = @NewTrangThaiText,
            TrangThai = @NewTrangThaiBit
        WHERE MaDinhKy = @MaDinhKy;

        COMMIT TRANSACTION;

        SET @TrangThaiKetQua = 'THANH_CONG';
        SET @ThongBaoKetQua = N'Thực thi lịch định kỳ thành công. Kỳ tiếp theo: ' + CONVERT(VARCHAR(10), @NgayKeTiep, 103);
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        SET @TrangThaiKetQua = 'THAT_BAI';
        SET @ThongBaoKetQua = ERROR_MESSAGE();

        BEGIN TRY
            INSERT INTO dbo.LichSuThucHienDinhKy (MaDinhKy, NgayThucHien, KyThucHien, SoTien, TrangThai, GhiChuLoi)
            VALUES (@MaDinhKy, GETDATE(), @KyThucHien, @SoTien, 'THAT_BAI', ERROR_MESSAGE());
        END TRY
        BEGIN CATCH
        END CATCH
    END CATCH
END;
GO
