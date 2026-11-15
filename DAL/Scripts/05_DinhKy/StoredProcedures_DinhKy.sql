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

-- Bảng có thể đã tồn tại từ bản cũ, vì vậy index phải được tạo độc lập.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.LichSuThucHienDinhKy') AND name = N'UX_LichSuDinhKy_ThanhCong')
    CREATE UNIQUE NONCLUSTERED INDEX UX_LichSuDinhKy_ThanhCong
        ON dbo.LichSuThucHienDinhKy(MaDinhKy, KyThucHien)
        WHERE TrangThai = 'THANH_CONG';
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.GiaoDichDinhKy') AND name = N'IX_DinhKy_User_Status_Next')
    CREATE INDEX IX_DinhKy_User_Status_Next
        ON dbo.GiaoDichDinhKy(MaNguoiDung, TrangThaiText, NgayTiepTheo)
        INCLUDE (Loai, SoTien, TanSuat, NgayKetThuc, SoLanDaThucHien, TongSoLanLap);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.LichSuThucHienDinhKy') AND name = N'IX_LichSuDinhKy_Goal_Date')
    CREATE INDEX IX_LichSuDinhKy_Goal_Date
        ON dbo.LichSuThucHienDinhKy(MaDinhKy, NgayThucHien DESC)
        INCLUDE (KyThucHien, SoTien, TrangThai, MaGiaoDich, MaChuyenTien);
GO

-- Một bản ghi cũ được đánh dấu thành công nhưng không liên kết giao dịch nào;
-- chuẩn hóa thành thất bại trước khi thêm ràng buộc toàn vẹn.
UPDATE dbo.LichSuThucHienDinhKy
SET TrangThai='THAT_BAI', GhiChuLoi=COALESCE(GhiChuLoi,N'Dữ liệu cũ không có giao dịch liên kết.')
WHERE TrangThai='THANH_CONG' AND MaGiaoDich IS NULL AND MaChuyenTien IS NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID(N'dbo.LichSuThucHienDinhKy') AND name=N'CK_LichSuDinhKy_TrangThaiLienKet')
    ALTER TABLE dbo.LichSuThucHienDinhKy WITH CHECK ADD CONSTRAINT CK_LichSuDinhKy_TrangThaiLienKet CHECK
    (
        (TrangThai='THANH_CONG' AND ((MaGiaoDich IS NOT NULL AND MaChuyenTien IS NULL) OR (MaGiaoDich IS NULL AND MaChuyenTien IS NOT NULL)))
        OR (TrangThai='THAT_BAI' AND MaGiaoDich IS NULL AND MaChuyenTien IS NULL)
    );
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID(N'dbo.GiaoDichDinhKy') AND name=N'CK_DinhKy_TrangThaiText')
    ALTER TABLE dbo.GiaoDichDinhKy WITH CHECK ADD CONSTRAINT CK_DinhKy_TrangThaiText
        CHECK (TrangThaiText IN ('HOAT_DONG','TAM_DUNG','DA_KET_THUC'));
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID(N'dbo.GiaoDichDinhKy') AND name=N'CK_DinhKy_Ngay')
    ALTER TABLE dbo.GiaoDichDinhKy WITH CHECK ADD CONSTRAINT CK_DinhKy_Ngay
        CHECK (NgayTiepTheo >= NgayBatDau AND (NgayKetThuc IS NULL OR NgayKetThuc >= NgayBatDau));
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID(N'dbo.GiaoDichDinhKy') AND name=N'CK_DinhKy_SoLan')
    ALTER TABLE dbo.GiaoDichDinhKy WITH CHECK ADD CONSTRAINT CK_DinhKy_SoLan
        CHECK (SoLanDaThucHien >= 0 AND (TongSoLanLap IS NULL OR TongSoLanLap > 0));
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
        IF @MaDanhMuc IS NULL OR @MaDanhMuc <= 0
            THROW 50115, N'Vui lòng chọn danh mục cho giao dịch thu/chi định kỳ.', 1;
        IF @MaDanhMuc IS NOT NULL AND NOT EXISTS
        (
            SELECT 1 FROM dbo.DanhMuc d
            LEFT JOIN dbo.NguoiDungDanhMuc nd ON nd.MaDanhMuc=d.MaDanhMuc AND nd.MaNguoiDung=@MaNguoiDung
            WHERE d.MaDanhMuc=@MaDanhMuc
              AND (d.MaNguoiDung=@MaNguoiDung OR d.MaNguoiDung IS NULL)
              AND CASE WHEN d.MaNguoiDung IS NULL THEN ISNULL(nd.TrangThai,d.TrangThai) ELSE d.TrangThai END=1
        )
        BEGIN
            THROW 50110, N'Danh mục được chọn không hợp lệ hoặc đã bị tắt.', 1;
            RETURN;
        END
    END

    IF @NgayBatDau IS NULL SET @NgayBatDau = CAST(GETDATE() AS DATE);
    IF @NgayTiepTheo IS NULL SET @NgayTiepTheo = @NgayBatDau;

    IF @NgayTiepTheo < @NgayBatDau
        THROW 50112, N'Ngày thực hiện tiếp theo không được trước ngày bắt đầu.', 1;
    IF @NgayKetThuc IS NOT NULL AND @NgayTiepTheo > @NgayKetThuc
        THROW 50113, N'Ngày thực hiện tiếp theo không được sau ngày kết thúc.', 1;
    IF @TongSoLanLap IS NOT NULL AND @TongSoLanLap <= 0
        THROW 50114, N'Tổng số lần lặp phải lớn hơn 0.', 1;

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

    IF @TanSuat NOT IN ('HANG_NGAY', 'HANG_TUAN', 'HANG_THANG', 'HANG_NAM')
        THROW 50105, N'Tần suất lặp lại không hợp lệ.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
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

        IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @TaiKhoanDich AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
        BEGIN
            THROW 50109, N'Tài khoản nhận tiền không hợp lệ.', 1;
            RETURN;
        END
    END
    ELSE IF @MaDanhMuc IS NULL OR @MaDanhMuc <= 0
        THROW 50115, N'Vui lòng chọn danh mục cho giao dịch thu/chi định kỳ.', 1;
    ELSE IF NOT EXISTS
    (
        SELECT 1 FROM dbo.DanhMuc d
        LEFT JOIN dbo.NguoiDungDanhMuc nd ON nd.MaDanhMuc=d.MaDanhMuc AND nd.MaNguoiDung=@MaNguoiDung
        WHERE d.MaDanhMuc=@MaDanhMuc
          AND (d.MaNguoiDung=@MaNguoiDung OR d.MaNguoiDung IS NULL)
          AND CASE WHEN d.MaNguoiDung IS NULL THEN ISNULL(nd.TrangThai,d.TrangThai) ELSE d.TrangThai END=1
    )
        THROW 50110, N'Danh mục được chọn không hợp lệ hoặc đã bị tắt.', 1;

    DECLARE @CurrentRuns INT;
    SELECT @CurrentRuns=SoLanDaThucHien FROM dbo.GiaoDichDinhKy WHERE MaDinhKy=@MaDinhKy AND MaNguoiDung=@MaNguoiDung;
    IF @NgayTiepTheo < @NgayBatDau
        THROW 50121, N'Ngày thực hiện tiếp theo không được trước ngày bắt đầu.', 1;
    IF @NgayKetThuc IS NOT NULL AND @NgayTiepTheo > @NgayKetThuc
        THROW 50122, N'Ngày thực hiện tiếp theo không được sau ngày kết thúc.', 1;
    IF @TongSoLanLap IS NOT NULL AND @TongSoLanLap < @CurrentRuns
        THROW 50123, N'Tổng số lần lặp không được nhỏ hơn số lần đã thực hiện.', 1;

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

    IF @TrangThaiText = 'HOAT_DONG' AND EXISTS
       (SELECT 1 FROM dbo.GiaoDichDinhKy WHERE MaDinhKy=@MaDinhKy AND MaNguoiDung=@MaNguoiDung AND TrangThaiText='DA_KET_THUC')
        THROW 50132, N'Lịch đã kết thúc không thể kích hoạt lại.', 1;

    IF @TrangThaiText = 'HOAT_DONG'
    BEGIN
        DECLARE @ResumeNext DATE, @ResumeStart DATE, @ResumeFrequency VARCHAR(30), @ResumeAnchorDay INT, @ResumeBase DATE;
        SELECT @ResumeNext=NgayTiepTheo,@ResumeStart=NgayBatDau,@ResumeFrequency=TanSuat
        FROM dbo.GiaoDichDinhKy WHERE MaDinhKy=@MaDinhKy AND MaNguoiDung=@MaNguoiDung;
        SET @ResumeAnchorDay=DAY(@ResumeStart);

        WHILE @ResumeNext < CAST(GETDATE() AS DATE)
        BEGIN
            IF @ResumeFrequency='HANG_NGAY' SET @ResumeNext=DATEADD(DAY,1,@ResumeNext);
            ELSE IF @ResumeFrequency='HANG_TUAN' SET @ResumeNext=DATEADD(DAY,7,@ResumeNext);
            ELSE IF @ResumeFrequency='HANG_THANG'
            BEGIN
                SET @ResumeBase=DATEADD(MONTH,1,DATEFROMPARTS(YEAR(@ResumeNext),MONTH(@ResumeNext),1));
                SET @ResumeNext=DATEFROMPARTS(YEAR(@ResumeBase),MONTH(@ResumeBase),CASE WHEN @ResumeAnchorDay>DAY(EOMONTH(@ResumeBase)) THEN DAY(EOMONTH(@ResumeBase)) ELSE @ResumeAnchorDay END);
            END
            ELSE
            BEGIN
                SET @ResumeBase=DATEFROMPARTS(YEAR(@ResumeNext)+1,MONTH(@ResumeStart),1);
                SET @ResumeNext=DATEFROMPARTS(YEAR(@ResumeBase),MONTH(@ResumeBase),CASE WHEN @ResumeAnchorDay>DAY(EOMONTH(@ResumeBase)) THEN DAY(EOMONTH(@ResumeBase)) ELSE @ResumeAnchorDay END);
            END
        END

        UPDATE dbo.GiaoDichDinhKy
        SET TrangThaiText = 'HOAT_DONG',
            TrangThai = 1,
            NgayTiepTheo = @ResumeNext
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

    IF EXISTS (SELECT 1 FROM dbo.LichSuThucHienDinhKy WHERE MaDinhKy=@MaDinhKy)
        UPDATE dbo.GiaoDichDinhKy SET TrangThaiText='DA_KET_THUC', TrangThai=0
        WHERE MaDinhKy=@MaDinhKy AND MaNguoiDung=@MaNguoiDung;
    ELSE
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
    SET XACT_ABORT OFF;

    DECLARE @Loai VARCHAR(20), @SoTien DECIMAL(18,2), @MaTaiKhoan INT, @TaiKhoanDich INT, @MaDanhMuc INT;
    DECLARE @TenGiaoDich NVARCHAR(100), @TanSuat VARCHAR(30), @NgayBatDau DATE, @NgayTiepTheo DATE, @NgayKetThuc DATE;
    DECLARE @SoLanDaThucHien INT, @TongSoLanLap INT, @TrangThaiText VARCHAR(20);
    DECLARE @SoDuHienTai DECIMAL(18,2), @SourceActive BIT, @DestActive BIT;
    DECLARE @InitialTranCount INT = @@TRANCOUNT;
    BEGIN TRY
        IF @InitialTranCount = 0 BEGIN TRANSACTION;
        ELSE SAVE TRANSACTION DinhKyExecuteSave;

        -- Khóa lịch xuyên suốt lần chạy để nhiều máy không thể cùng xử lý một kỳ.
        SELECT @Loai=g.Loai, @SoTien=g.SoTien, @MaTaiKhoan=g.MaTaiKhoan,
               @TaiKhoanDich=g.TaiKhoanDich, @MaDanhMuc=g.MaDanhMuc,
               @TenGiaoDich=g.TenGiaoDich, @TanSuat=g.TanSuat,
               @NgayBatDau=g.NgayBatDau, @NgayTiepTheo=g.NgayTiepTheo,
               @NgayKetThuc=g.NgayKetThuc, @SoLanDaThucHien=g.SoLanDaThucHien,
               @TongSoLanLap=g.TongSoLanLap, @TrangThaiText=g.TrangThaiText
        FROM dbo.GiaoDichDinhKy g WITH (UPDLOCK, HOLDLOCK)
        WHERE g.MaDinhKy=@MaDinhKy AND g.MaNguoiDung=@MaNguoiDung;

        IF @Loai IS NULL THROW 50201, N'Lịch định kỳ không tồn tại hoặc không thuộc người dùng.', 1;
        IF @TrangThaiText <> 'HOAT_DONG' THROW 50202, N'Lịch định kỳ không ở trạng thái hoạt động.', 1;
        IF @KyThucHien IS NULL SET @KyThucHien=@NgayTiepTheo;
        IF @KyThucHien <> @NgayTiepTheo THROW 50203, N'Kỳ yêu cầu không khớp kỳ tiếp theo của lịch.', 1;
        IF @KyThucHien > CAST(GETDATE() AS DATE) THROW 50204, N'Kỳ định kỳ chưa đến hạn thực thi.', 1;
        IF @KyThucHien < @NgayBatDau THROW 50205, N'Kỳ thực hiện nằm trước ngày bắt đầu.', 1;
        IF @NgayKetThuc IS NOT NULL AND @KyThucHien > @NgayKetThuc THROW 50206, N'Lịch đã vượt ngày kết thúc.', 1;
        IF @TongSoLanLap IS NOT NULL AND @SoLanDaThucHien >= @TongSoLanLap THROW 50207, N'Lịch đã đủ tổng số lần thực hiện.', 1;

        IF EXISTS (SELECT 1 FROM dbo.LichSuThucHienDinhKy WITH (UPDLOCK,HOLDLOCK)
                   WHERE MaDinhKy=@MaDinhKy AND KyThucHien=@KyThucHien AND TrangThai='THANH_CONG')
        BEGIN
            IF @InitialTranCount=0 COMMIT TRANSACTION;
            SET @TrangThaiKetQua='DA_THUC_HIEN';
            SET @ThongBaoKetQua=N'Kỳ này đã được thực thi thành công trước đó.';
            RETURN;
        END

        -- Khóa các tài khoản theo thứ tự ID cố định để tránh ghi đè số dư/deadlock.
        DECLARE @LockedAccountId INT;
        SELECT @LockedAccountId=MaTaiKhoan
        FROM dbo.TaiKhoanTaiChinh WITH (UPDLOCK,HOLDLOCK)
        WHERE MaTaiKhoan IN (@MaTaiKhoan,ISNULL(@TaiKhoanDich,@MaTaiKhoan))
        ORDER BY MaTaiKhoan;

        SELECT @SoDuHienTai=SoDu, @SourceActive=TrangThai
        FROM dbo.TaiKhoanTaiChinh WITH (UPDLOCK,HOLDLOCK)
        WHERE MaTaiKhoan=@MaTaiKhoan AND MaNguoiDung=@MaNguoiDung;
        IF @SourceActive IS NULL OR @SourceActive=0 THROW 50208, N'Tài khoản nguồn không tồn tại hoặc đã bị khóa.', 1;

        IF @Loai='CHUYEN_TIEN'
        BEGIN
            SELECT @DestActive=TrangThai FROM dbo.TaiKhoanTaiChinh WITH (UPDLOCK,HOLDLOCK)
            WHERE MaTaiKhoan=@TaiKhoanDich AND MaNguoiDung=@MaNguoiDung;
            IF @DestActive IS NULL OR @DestActive=0 THROW 50209, N'Tài khoản đích không tồn tại hoặc đã bị khóa.', 1;
        END

        IF @Loai IN ('CHI','CHUYEN_TIEN') AND @SoDuHienTai < @SoTien
        BEGIN
            INSERT dbo.LichSuThucHienDinhKy(MaDinhKy,NgayThucHien,KyThucHien,SoTien,TrangThai,GhiChuLoi)
            VALUES(@MaDinhKy,GETDATE(),@KyThucHien,@SoTien,'THAT_BAI',N'Số dư tài khoản nguồn không đủ.');
            SET @MaLichSuOutput=SCOPE_IDENTITY();
            IF @InitialTranCount=0 COMMIT TRANSACTION;
            SET @TrangThaiKetQua='THAT_BAI';
            SET @ThongBaoKetQua=N'Tài khoản nguồn không đủ số dư để thực hiện giao dịch.';
            RETURN;
        END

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
                N'[Định kỳ] ' + @TenGiaoDich, @KyThucHien, 'API', GETDATE(), 1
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
                @KyThucHien, N'[Định kỳ] ' + @TenGiaoDich, GETDATE()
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

        DECLARE @NgayKeTiep DATE, @BaseNext DATE, @AnchorDay INT=DAY(@NgayBatDau);
        IF @TanSuat = 'HANG_NGAY'
            SET @NgayKeTiep = DATEADD(DAY, 1, @KyThucHien);
        ELSE IF @TanSuat = 'HANG_TUAN'
            SET @NgayKeTiep = DATEADD(DAY, 7, @KyThucHien);
        ELSE IF @TanSuat = 'HANG_THANG'
        BEGIN
            SET @BaseNext=DATEADD(MONTH,1,DATEFROMPARTS(YEAR(@KyThucHien),MONTH(@KyThucHien),1));
            SET @NgayKeTiep=DATEFROMPARTS(YEAR(@BaseNext),MONTH(@BaseNext),
                CASE WHEN @AnchorDay>DAY(EOMONTH(@BaseNext)) THEN DAY(EOMONTH(@BaseNext)) ELSE @AnchorDay END);
        END
        ELSE IF @TanSuat = 'HANG_NAM'
        BEGIN
            SET @BaseNext=DATEFROMPARTS(YEAR(@KyThucHien)+1,MONTH(@NgayBatDau),1);
            SET @NgayKeTiep=DATEFROMPARTS(YEAR(@BaseNext),MONTH(@BaseNext),
                CASE WHEN @AnchorDay>DAY(EOMONTH(@BaseNext)) THEN DAY(EOMONTH(@BaseNext)) ELSE @AnchorDay END);
        END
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
        WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung=@MaNguoiDung;

        IF @InitialTranCount=0 COMMIT TRANSACTION;

        SET @TrangThaiKetQua = 'THANH_CONG';
        SET @ThongBaoKetQua = N'Thực thi lịch định kỳ thành công. Kỳ tiếp theo: ' + CONVERT(VARCHAR(10), @NgayKeTiep, 103);
    END TRY
    BEGIN CATCH
        DECLARE @ErrorMessage NVARCHAR(500)=ERROR_MESSAGE();
        IF XACT_STATE()<>0
        BEGIN
            IF @InitialTranCount=0 ROLLBACK TRANSACTION;
            ELSE IF XACT_STATE()=1 ROLLBACK TRANSACTION DinhKyExecuteSave;
        END
        SET @TrangThaiKetQua = 'THAT_BAI';
        SET @ThongBaoKetQua = @ErrorMessage;

        IF @InitialTranCount=0 AND @Loai IS NOT NULL AND @KyThucHien IS NOT NULL
        BEGIN TRY
            INSERT INTO dbo.LichSuThucHienDinhKy (MaDinhKy, NgayThucHien, KyThucHien, SoTien, TrangThai, GhiChuLoi)
            VALUES (@MaDinhKy, GETDATE(), @KyThucHien, @SoTien, 'THAT_BAI', @ErrorMessage);
        END TRY
        BEGIN CATCH
        END CATCH
    END CATCH
END;
GO
