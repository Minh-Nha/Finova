-- =====================================================================
-- HỆ THỐNG STORED PROCEDURES VÀ SCHEMA CHO MODULE MỤC TIÊU TÀI CHÍNH
-- Database: QuanLyTaiChinhAI
-- Kiến trúc: 3 lớp chuẩn mực (GUI -> BUS -> DAL -> Stored Procedure)
-- =====================================================================

USE [QuanLyTaiChinhAI]
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- 1. MIGRATION SCHEMA: BỔ SUNG CÁC CỘT CẦN THIẾT CHO MucTieuTaiChinh
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.MucTieuTaiChinh') AND name = 'MauSac')
BEGIN
    ALTER TABLE dbo.MucTieuTaiChinh ADD MauSac VARCHAR(20) NOT NULL CONSTRAINT DF_MucTieu_MauSac DEFAULT '#E8472A';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.MucTieuTaiChinh') AND name = 'MucDoUuTien')
BEGIN
    ALTER TABLE dbo.MucTieuTaiChinh ADD MucDoUuTien NVARCHAR(30) NOT NULL CONSTRAINT DF_MucTieu_MucDoUuTien DEFAULT N'Trung bình';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.MucTieuTaiChinh') AND name = 'SoTienMoiThang')
BEGIN
    ALTER TABLE dbo.MucTieuTaiChinh ADD SoTienMoiThang DECIMAL(18,2) NOT NULL CONSTRAINT DF_MucTieu_SoTienMoiThang DEFAULT 0;
END
GO

-- Chuẩn hóa tên trạng thái cũ trước khi siết lại constraint.
UPDATE dbo.MucTieuTaiChinh
SET TrangThai = 'HOAN_THANH'
WHERE TrangThai = 'DA_HOAN_THANH';
GO

IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_MucTieu_TrangThai' AND parent_object_id = OBJECT_ID('dbo.MucTieuTaiChinh'))
BEGIN
    ALTER TABLE dbo.MucTieuTaiChinh DROP CONSTRAINT CK_MucTieu_TrangThai;
END
GO
ALTER TABLE dbo.MucTieuTaiChinh ADD CONSTRAINT CK_MucTieu_TrangThai 
CHECK (TrangThai IN ('DANG_THUC_HIEN', 'HOAN_THANH', 'TAM_DUNG', 'DA_HUY'));
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_MucTieu_MucDoUuTien' AND parent_object_id = OBJECT_ID('dbo.MucTieuTaiChinh'))
    ALTER TABLE dbo.MucTieuTaiChinh WITH CHECK ADD CONSTRAINT CK_MucTieu_MucDoUuTien
        CHECK (MucDoUuTien IN (N'Cao', N'Trung bình', N'Thấp'));
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_MucTieu_SoTienMoiThang' AND parent_object_id = OBJECT_ID('dbo.MucTieuTaiChinh'))
    ALTER TABLE dbo.MucTieuTaiChinh WITH CHECK ADD CONSTRAINT CK_MucTieu_SoTienMoiThang
        CHECK (SoTienMoiThang >= 0);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.MucTieuTaiChinh') AND name = 'IX_MucTieu_User_Status_Deadline')
    CREATE INDEX IX_MucTieu_User_Status_Deadline
        ON dbo.MucTieuTaiChinh(MaNguoiDung, TrangThai, HanHoanThanh)
        INCLUDE (TenMucTieu, SoTienMucTieu, SoTienHienTai, MucDoUuTien);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.LichSuNapTienMucTieu') AND name = 'IX_LichSuNapTienMucTieu_Goal_Date')
    CREATE INDEX IX_LichSuNapTienMucTieu_Goal_Date
        ON dbo.LichSuNapTienMucTieu(MaMucTieu, NgayNap DESC)
        INCLUDE (MaNguoiDung, SoTienNap, GhiChu);
GO

-- 2. TẠO BẢNG LỊCH SỬ NẠP TIỀN MỤC TIÊU (LichSuNapTienMucTieu)
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'LichSuNapTienMucTieu')
BEGIN
    CREATE TABLE dbo.LichSuNapTienMucTieu (
        MaLichSu INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        MaMucTieu INT NOT NULL,
        MaNguoiDung INT NOT NULL,
        SoTienNap DECIMAL(18,2) NOT NULL,
        NgayNap DATETIME NOT NULL CONSTRAINT DF_LichSuNapTien_NgayNap DEFAULT GETDATE(),
        GhiChu NVARCHAR(255) NULL,
        CONSTRAINT FK_LichSuNapTien_MucTieu FOREIGN KEY (MaMucTieu) REFERENCES dbo.MucTieuTaiChinh(MaMucTieu),
        CONSTRAINT FK_LichSuNapTien_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES dbo.NguoiDung(MaNguoiDung)
    );
END
GO

-- 3. SP: sp_MucTieu_GetByUser
CREATE OR ALTER PROCEDURE dbo.sp_MucTieu_GetByUser
    @MaNguoiDung INT,
    @TrangThai VARCHAR(30) = NULL,
    @TuKhoa NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        m.MaMucTieu,
        m.MaNguoiDung,
        m.TenMucTieu,
        m.MoTa,
        m.SoTienMucTieu,
        m.SoTienHienTai,
        m.NgayBatDau,
        m.HanHoanThanh,
        m.TrangThai,
        m.NgayTao,
        m.MauSac,
        m.MucDoUuTien,
        m.SoTienMoiThang,
        CASE 
            WHEN m.SoTienMucTieu > 0 THEN ROUND((m.SoTienHienTai / m.SoTienMucTieu) * 100.0, 1)
            ELSE 0.0 
        END AS PhanTramHoanThanh,
        CASE 
            WHEN m.SoTienMucTieu > m.SoTienHienTai THEN m.SoTienMucTieu - m.SoTienHienTai
            ELSE 0.0 
        END AS SoTienConThieu,
        CASE 
            WHEN m.HanHoanThanh >= CAST(GETDATE() AS DATE) THEN DATEDIFF(DAY, CAST(GETDATE() AS DATE), m.HanHoanThanh)
            ELSE 0 
        END AS SoNgayConLai,
        (SELECT COUNT(1) FROM dbo.LichSuNapTienMucTieu ls WHERE ls.MaMucTieu = m.MaMucTieu) AS SoLanNapTien
    FROM dbo.MucTieuTaiChinh m
    WHERE m.MaNguoiDung = @MaNguoiDung
      AND (@TrangThai IS NULL OR @TrangThai = 'ALL' OR m.TrangThai = @TrangThai)
      AND (@TuKhoa IS NULL OR LTRIM(RTRIM(@TuKhoa)) = '' OR m.TenMucTieu LIKE N'%' + LTRIM(RTRIM(@TuKhoa)) + N'%')
    ORDER BY 
        CASE 
            WHEN m.TrangThai = 'DANG_THUC_HIEN' THEN 0 
            WHEN m.TrangThai = 'TAM_DUNG' THEN 1 
            WHEN m.TrangThai = 'HOAN_THANH' THEN 2 
            ELSE 3 
        END,
        m.HanHoanThanh ASC,
        m.MaMucTieu DESC;
END
GO

-- 4. SP: sp_MucTieu_GetById
CREATE OR ALTER PROCEDURE dbo.sp_MucTieu_GetById
    @MaNguoiDung INT,
    @MaMucTieu INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        m.MaMucTieu,
        m.MaNguoiDung,
        m.TenMucTieu,
        m.MoTa,
        m.SoTienMucTieu,
        m.SoTienHienTai,
        m.NgayBatDau,
        m.HanHoanThanh,
        m.TrangThai,
        m.NgayTao,
        m.MauSac,
        m.MucDoUuTien,
        m.SoTienMoiThang,
        CASE 
            WHEN m.SoTienMucTieu > 0 THEN ROUND((m.SoTienHienTai / m.SoTienMucTieu) * 100.0, 1)
            ELSE 0.0 
        END AS PhanTramHoanThanh,
        CASE 
            WHEN m.SoTienMucTieu > m.SoTienHienTai THEN m.SoTienMucTieu - m.SoTienHienTai
            ELSE 0.0 
        END AS SoTienConThieu,
        CASE 
            WHEN m.HanHoanThanh >= CAST(GETDATE() AS DATE) THEN DATEDIFF(DAY, CAST(GETDATE() AS DATE), m.HanHoanThanh)
            ELSE 0 
        END AS SoNgayConLai,
        (SELECT COUNT(1) FROM dbo.LichSuNapTienMucTieu ls WHERE ls.MaMucTieu = m.MaMucTieu) AS SoLanNapTien
    FROM dbo.MucTieuTaiChinh m
    WHERE m.MaMucTieu = @MaMucTieu AND m.MaNguoiDung = @MaNguoiDung;
END
GO

-- 5. SP: sp_MucTieu_GetThongKe
CREATE OR ALTER PROCEDURE dbo.sp_MucTieu_GetThongKe
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TongMucTieu INT = 0;
    DECLARE @DangThucHien INT = 0;
    DECLARE @DaHoanThanh INT = 0;
    DECLARE @TamDung INT = 0;
    DECLARE @DaHuy INT = 0;
    DECLARE @TongTienDaTichLuy DECIMAL(18,2) = 0;
    DECLARE @TongTienMucTieu DECIMAL(18,2) = 0;
    DECLARE @TienDoTongThe FLOAT = 0;

    SELECT 
        @TongMucTieu = COUNT(1),
        @DangThucHien = SUM(CASE WHEN TrangThai = 'DANG_THUC_HIEN' THEN 1 ELSE 0 END),
        @DaHoanThanh = SUM(CASE WHEN TrangThai = 'HOAN_THANH' THEN 1 ELSE 0 END),
        @TamDung = SUM(CASE WHEN TrangThai = 'TAM_DUNG' THEN 1 ELSE 0 END),
        @DaHuy = SUM(CASE WHEN TrangThai = 'DA_HUY' THEN 1 ELSE 0 END),
        @TongTienDaTichLuy = ISNULL(SUM(CASE WHEN TrangThai <> 'DA_HUY' THEN SoTienHienTai ELSE 0 END), 0),
        @TongTienMucTieu = ISNULL(SUM(CASE WHEN TrangThai <> 'DA_HUY' THEN SoTienMucTieu ELSE 0 END), 0)
    FROM dbo.MucTieuTaiChinh
    WHERE MaNguoiDung = @MaNguoiDung;

    IF @TongTienMucTieu > 0
    BEGIN
        SET @TienDoTongThe = ROUND((CAST(@TongTienDaTichLuy AS FLOAT) / CAST(@TongTienMucTieu AS FLOAT)) * 100.0, 1);
        IF @TienDoTongThe > 100.0 SET @TienDoTongThe = 100.0;
    END

    SELECT 
        ISNULL(@TongMucTieu, 0) AS TongMucTieu,
        ISNULL(@DangThucHien, 0) AS DangThucHien,
        ISNULL(@DaHoanThanh, 0) AS DaHoanThanh,
        ISNULL(@TamDung, 0) AS TamDung,
        ISNULL(@DaHuy, 0) AS DaHuy,
        ISNULL(@TongTienDaTichLuy, 0) AS TongTienDaTichLuy,
        ISNULL(@TongTienMucTieu, 0) AS TongTienMucTieu,
        ISNULL(@TienDoTongThe, 0) AS TienDoTongThe;
END
GO

-- 6. SP: sp_MucTieu_Insert
CREATE OR ALTER PROCEDURE dbo.sp_MucTieu_Insert
    @MaNguoiDung INT,
    @TenMucTieu NVARCHAR(100),
    @MoTa NVARCHAR(255) = NULL,
    @SoTienMucTieu DECIMAL(18,2),
    @SoTienHienTai DECIMAL(18,2) = 0,
    @NgayBatDau DATE = NULL,
    @HanHoanThanh DATE = NULL,
    @MauSac VARCHAR(20) = '#E8472A',
    @MucDoUuTien NVARCHAR(30) = N'Trung bình',
    @SoTienMoiThang DECIMAL(18,2) = 0
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
    BEGIN
        RAISERROR(N'Người dùng không tồn tại.', 16, 1);
        RETURN;
    END

    IF @TenMucTieu IS NULL OR LTRIM(RTRIM(@TenMucTieu)) = ''
    BEGIN
        RAISERROR(N'Tên mục tiêu không được để trống.', 16, 1);
        RETURN;
    END

    IF @SoTienMucTieu <= 0
    BEGIN
        RAISERROR(N'Số tiền mục tiêu phải lớn hơn 0.', 16, 1);
        RETURN;
    END

    IF @SoTienHienTai < 0
    BEGIN
        RAISERROR(N'Số tiền đã tích lũy không được âm.', 16, 1);
        RETURN;
    END

    IF @SoTienHienTai > @SoTienMucTieu
    BEGIN
        RAISERROR(N'Số tiền đã tích lũy ban đầu không được vượt quá số tiền mục tiêu.', 16, 1);
        RETURN;
    END

    IF @NgayBatDau IS NULL SET @NgayBatDau = CAST(GETDATE() AS DATE);
    IF @HanHoanThanh IS NULL SET @HanHoanThanh = DATEADD(MONTH, 6, @NgayBatDau);
    IF @MauSac IS NULL OR LTRIM(RTRIM(@MauSac)) = '' SET @MauSac = '#E8472A';
    IF @MucDoUuTien IS NULL OR LTRIM(RTRIM(@MucDoUuTien)) = '' SET @MucDoUuTien = N'Trung bình';
    IF @HanHoanThanh < @NgayBatDau
        THROW 51001, N'Hạn hoàn thành không được trước ngày bắt đầu mục tiêu.', 1;
    IF @MucDoUuTien NOT IN (N'Cao', N'Trung bình', N'Thấp')
        THROW 51002, N'Mức độ ưu tiên không hợp lệ.', 1;
    IF LEN(@MauSac) <> 7 OR LEFT(@MauSac, 1) <> '#' OR SUBSTRING(@MauSac, 2, 6) LIKE '%[^0-9A-Fa-f]%'
        THROW 51004, N'Màu sắc mục tiêu không hợp lệ.', 1;
    IF @SoTienMoiThang < 0
        THROW 51003, N'Số tiền dự kiến nạp mỗi tháng không được âm.', 1;

    DECLARE @TrangThai VARCHAR(30) = 'DANG_THUC_HIEN';
    IF @SoTienHienTai >= @SoTienMucTieu
    BEGIN
        SET @TrangThai = 'HOAN_THANH';
    END

    DECLARE @InitialTranCount INT = @@TRANCOUNT;
    SET XACT_ABORT OFF;
    BEGIN TRY
        IF @InitialTranCount = 0
            BEGIN TRANSACTION;
        ELSE
            SAVE TRANSACTION MucTieuInsertSave;

        INSERT INTO dbo.MucTieuTaiChinh (
            MaNguoiDung, TenMucTieu, MoTa, SoTienMucTieu, SoTienHienTai,
            NgayBatDau, HanHoanThanh, TrangThai, NgayTao, MauSac, MucDoUuTien, SoTienMoiThang
        )
        VALUES (
            @MaNguoiDung, LTRIM(RTRIM(@TenMucTieu)), @MoTa, @SoTienMucTieu, @SoTienHienTai,
            @NgayBatDau, @HanHoanThanh, @TrangThai, GETDATE(), @MauSac, @MucDoUuTien, @SoTienMoiThang
        );

        DECLARE @NewId INT = SCOPE_IDENTITY();

        IF @SoTienHienTai > 0
        BEGIN
            INSERT INTO dbo.LichSuNapTienMucTieu (MaMucTieu, MaNguoiDung, SoTienNap, NgayNap, GhiChu)
            VALUES (@NewId, @MaNguoiDung, @SoTienHienTai, GETDATE(), N'Khoản tiết kiệm tích lũy ban đầu');
        END

        IF @InitialTranCount = 0
            COMMIT TRANSACTION;

        SELECT @NewId AS MaMucTieu;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
        BEGIN
            IF @InitialTranCount = 0
                ROLLBACK TRANSACTION;
            ELSE IF XACT_STATE() = 1
                ROLLBACK TRANSACTION MucTieuInsertSave;
        END
        ;THROW;
    END CATCH
END
GO

-- 7. SP: sp_MucTieu_Update
CREATE OR ALTER PROCEDURE dbo.sp_MucTieu_Update
    @MaNguoiDung INT,
    @MaMucTieu INT,
    @TenMucTieu NVARCHAR(100),
    @MoTa NVARCHAR(255) = NULL,
    @SoTienMucTieu DECIMAL(18,2),
    @HanHoanThanh DATE = NULL,
    @MauSac VARCHAR(20) = '#E8472A',
    @MucDoUuTien NVARCHAR(30) = N'Trung bình',
    @SoTienMoiThang DECIMAL(18,2) = 0,
    @TrangThai VARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT OFF;

    IF @TenMucTieu IS NULL OR LTRIM(RTRIM(@TenMucTieu)) = ''
        THROW 51010, N'Tên mục tiêu không được để trống.', 1;
    IF @SoTienMucTieu <= 0
        THROW 51011, N'Số tiền mục tiêu phải lớn hơn 0.', 1;
    IF @SoTienMoiThang < 0
        THROW 51012, N'Số tiền dự kiến nạp mỗi tháng không được âm.', 1;
    IF @MucDoUuTien NOT IN (N'Cao', N'Trung bình', N'Thấp')
        THROW 51013, N'Mức độ ưu tiên không hợp lệ.', 1;
    IF @MauSac IS NOT NULL AND (LEN(@MauSac) <> 7 OR LEFT(@MauSac, 1) <> '#' OR SUBSTRING(@MauSac, 2, 6) LIKE '%[^0-9A-Fa-f]%')
        THROW 51020, N'Màu sắc mục tiêu không hợp lệ.', 1;
    IF @TrangThai IS NOT NULL AND @TrangThai NOT IN ('DANG_THUC_HIEN', 'HOAN_THANH', 'TAM_DUNG', 'DA_HUY')
        THROW 51014, N'Trạng thái mục tiêu không hợp lệ.', 1;

    DECLARE @InitialTranCount INT = @@TRANCOUNT;
    DECLARE @CurrentSaved DECIMAL(18,2), @CurrentStatus VARCHAR(30), @StartDate DATE;
    DECLARE @NewTrangThai VARCHAR(30), @RowsAffected INT;

    BEGIN TRY
        IF @InitialTranCount = 0
            BEGIN TRANSACTION;
        ELSE
            SAVE TRANSACTION MucTieuUpdateSave;

        SELECT @CurrentSaved = SoTienHienTai, @CurrentStatus = TrangThai, @StartDate = NgayBatDau
        FROM dbo.MucTieuTaiChinh WITH (UPDLOCK, HOLDLOCK)
        WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung;

        IF @CurrentSaved IS NULL
            THROW 51015, N'Mục tiêu không tồn tại hoặc không thuộc quyền sở hữu của bạn.', 1;
        IF @SoTienMucTieu < @CurrentSaved
            THROW 51016, N'Số tiền mục tiêu mới không được nhỏ hơn số tiền đã tích lũy hiện tại.', 1;
        IF @HanHoanThanh IS NOT NULL AND @HanHoanThanh < @StartDate
            THROW 51017, N'Hạn hoàn thành không được trước ngày bắt đầu mục tiêu.', 1;

        SET @NewTrangThai = COALESCE(NULLIF(LTRIM(RTRIM(@TrangThai)), ''), @CurrentStatus);
        IF @CurrentStatus = 'DA_HUY' AND @NewTrangThai <> 'DA_HUY'
            THROW 51018, N'Mục tiêu đã hủy để bảo lưu lịch sử nên không thể kích hoạt lại.', 1;
        IF @NewTrangThai = 'HOAN_THANH' AND @CurrentSaved < @SoTienMucTieu
            THROW 51019, N'Chỉ có thể hoàn thành khi số tiền tích lũy đã đạt mục tiêu.', 1;
        IF @CurrentSaved >= @SoTienMucTieu AND @NewTrangThai <> 'DA_HUY'
            SET @NewTrangThai = 'HOAN_THANH';

        UPDATE dbo.MucTieuTaiChinh
        SET TenMucTieu = LTRIM(RTRIM(@TenMucTieu)),
            MoTa = NULLIF(LTRIM(RTRIM(@MoTa)), N''),
            SoTienMucTieu = @SoTienMucTieu,
            HanHoanThanh = ISNULL(@HanHoanThanh, HanHoanThanh),
            MauSac = COALESCE(NULLIF(LTRIM(RTRIM(@MauSac)), ''), MauSac),
            MucDoUuTien = @MucDoUuTien,
            SoTienMoiThang = @SoTienMoiThang,
            TrangThai = @NewTrangThai
        WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung;

        SET @RowsAffected = @@ROWCOUNT;
        IF @InitialTranCount = 0 COMMIT TRANSACTION;
        SELECT @RowsAffected AS RowsAffected;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
        BEGIN
            IF @InitialTranCount = 0 ROLLBACK TRANSACTION;
            ELSE IF XACT_STATE() = 1 ROLLBACK TRANSACTION MucTieuUpdateSave;
        END
        ;THROW;
    END CATCH
END
GO

-- 8. SP: sp_MucTieu_Delete
CREATE OR ALTER PROCEDURE dbo.sp_MucTieu_Delete
    @MaNguoiDung INT,
    @MaMucTieu INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.MucTieuTaiChinh WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        RAISERROR(N'Mục tiêu không tồn tại hoặc không thuộc quyền sở hữu của bạn.', 16, 1);
        RETURN;
    END

    DECLARE @LichSuCount INT = 0;
    SELECT @LichSuCount = COUNT(1) FROM dbo.LichSuNapTienMucTieu WHERE MaMucTieu = @MaMucTieu;

    IF @LichSuCount > 0
    BEGIN
        UPDATE dbo.MucTieuTaiChinh
        SET TrangThai = 'DA_HUY'
        WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung;

        SELECT 'ARCHIVED_DA_HUY' AS KetQua, N'Mục tiêu đã có lịch sử nạp tiền nên đã được chuyển sang trạng thái Đã hủy để bảo lưu số liệu.' AS ThongBao;
    END
    ELSE
    BEGIN
        DELETE FROM dbo.MucTieuTaiChinh
        WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung;

        SELECT 'DELETED' AS KetQua, N'Đã xóa mục tiêu thành công.' AS ThongBao;
    END
END
GO

-- 9. SP: sp_MucTieu_NapTien
CREATE OR ALTER PROCEDURE dbo.sp_MucTieu_NapTien
    @MaNguoiDung INT,
    @MaMucTieu INT,
    @SoTienNap DECIMAL(18,2),
    @NgayNap DATETIME2 = NULL,
    @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT OFF;

    IF @SoTienNap <= 0 THROW 51040, N'Số tiền nạp phải lớn hơn 0.', 1;
    IF @NgayNap IS NULL SET @NgayNap = SYSDATETIME();
    IF CAST(@NgayNap AS DATE) > CAST(GETDATE() AS DATE)
        THROW 51041, N'Ngày nạp tiền không được ở tương lai.', 1;

    DECLARE @TrangThaiHienTai VARCHAR(30);
    DECLARE @SoTienHienTai DECIMAL(18,2);
    DECLARE @SoTienMucTieu DECIMAL(18,2);

    DECLARE @NgayBatDau DATE;
    DECLARE @SoTienMoi DECIMAL(18,2), @TrangThaiMoi VARCHAR(30);
    DECLARE @InitialTranCount INT = @@TRANCOUNT;

    BEGIN TRY
        IF @InitialTranCount = 0
            BEGIN TRANSACTION;
        ELSE
            SAVE TRANSACTION MucTieuDepositSave;

        SELECT @TrangThaiHienTai = TrangThai,
               @SoTienHienTai = SoTienHienTai,
               @SoTienMucTieu = SoTienMucTieu,
               @NgayBatDau = NgayBatDau
        FROM dbo.MucTieuTaiChinh WITH (UPDLOCK, HOLDLOCK)
        WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung;

        IF @TrangThaiHienTai IS NULL
            THROW 51042, N'Mục tiêu không tồn tại hoặc không thuộc quyền sở hữu của bạn.', 1;
        IF @TrangThaiHienTai <> 'DANG_THUC_HIEN'
            THROW 51043, N'Mục tiêu hiện không ở trạng thái cho phép nạp tiền.', 1;
        IF CAST(@NgayNap AS DATE) < @NgayBatDau
            THROW 51044, N'Ngày nạp tiền không được trước ngày bắt đầu mục tiêu.', 1;

        SET @SoTienMoi = @SoTienHienTai + @SoTienNap;
        IF @SoTienMoi > @SoTienMucTieu
            THROW 51045, N'Số tiền nạp vượt quá số tiền còn thiếu để hoàn thành mục tiêu.', 1;

        SET @TrangThaiMoi = CASE WHEN @SoTienMoi >= @SoTienMucTieu THEN 'HOAN_THANH' ELSE 'DANG_THUC_HIEN' END;

        UPDATE dbo.MucTieuTaiChinh
        SET 
            SoTienHienTai = @SoTienMoi,
            TrangThai = @TrangThaiMoi
        WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung;

        INSERT INTO dbo.LichSuNapTienMucTieu (MaMucTieu, MaNguoiDung, SoTienNap, NgayNap, GhiChu)
        VALUES (@MaMucTieu, @MaNguoiDung, @SoTienNap, @NgayNap, NULLIF(LTRIM(RTRIM(@GhiChu)), N''));

        IF @InitialTranCount = 0 COMMIT TRANSACTION;

        EXEC dbo.sp_MucTieu_GetById @MaNguoiDung = @MaNguoiDung, @MaMucTieu = @MaMucTieu;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
        BEGIN
            IF @InitialTranCount = 0 ROLLBACK TRANSACTION;
            ELSE IF XACT_STATE() = 1 ROLLBACK TRANSACTION MucTieuDepositSave;
        END
        ;THROW;
    END CATCH
END
GO

-- 10. SP: sp_MucTieu_GetLichSuNapTien
CREATE OR ALTER PROCEDURE dbo.sp_MucTieu_GetLichSuNapTien
    @MaNguoiDung INT,
    @MaMucTieu INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.MucTieuTaiChinh WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        RAISERROR(N'Mục tiêu không tồn tại hoặc không thuộc quyền sở hữu của bạn.', 16, 1);
        RETURN;
    END

    SELECT 
        ls.MaLichSu,
        ls.MaMucTieu,
        ls.MaNguoiDung,
        ls.SoTienNap,
        ls.NgayNap,
        ls.GhiChu
    FROM dbo.LichSuNapTienMucTieu ls
    WHERE ls.MaMucTieu = @MaMucTieu AND ls.MaNguoiDung = @MaNguoiDung
    ORDER BY ls.NgayNap DESC, ls.MaLichSu DESC;
END
GO

-- 11. SP: sp_MucTieu_CapNhatTrangThai
CREATE OR ALTER PROCEDURE dbo.sp_MucTieu_CapNhatTrangThai
    @MaNguoiDung INT,
    @MaMucTieu INT,
    @TrangThaiMoi VARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;

    IF @TrangThaiMoi NOT IN ('DANG_THUC_HIEN', 'HOAN_THANH', 'TAM_DUNG', 'DA_HUY')
        THROW 51030, N'Trạng thái mục tiêu không hợp lệ.', 1;

    DECLARE @TrangThaiHienTai VARCHAR(30), @SoTienHienTai DECIMAL(18,2), @SoTienMucTieu DECIMAL(18,2);
    SELECT @TrangThaiHienTai = TrangThai, @SoTienHienTai = SoTienHienTai, @SoTienMucTieu = SoTienMucTieu
    FROM dbo.MucTieuTaiChinh
    WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung;

    IF @TrangThaiHienTai IS NULL
        THROW 51031, N'Mục tiêu không tồn tại hoặc không thuộc quyền sở hữu của bạn.', 1;
    IF @TrangThaiHienTai = 'DA_HUY' AND @TrangThaiMoi <> 'DA_HUY'
        THROW 51032, N'Mục tiêu đã hủy để bảo lưu lịch sử nên không thể kích hoạt lại.', 1;
    IF @TrangThaiMoi = 'HOAN_THANH' AND @SoTienHienTai < @SoTienMucTieu
        THROW 51033, N'Chỉ có thể hoàn thành khi số tiền tích lũy đã đạt mục tiêu.', 1;
    IF @SoTienHienTai >= @SoTienMucTieu AND @TrangThaiMoi <> 'DA_HUY'
        SET @TrangThaiMoi = 'HOAN_THANH';

    UPDATE dbo.MucTieuTaiChinh
    SET TrangThai = @TrangThaiMoi
    WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung;

    SELECT @@ROWCOUNT AS RowsAffected;
END
GO
