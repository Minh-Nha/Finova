-- =====================================================================
-- HỆ THỐNG STORED PROCEDURES VÀ SCHEMA CHO MODULE MỤC TIÊU TÀI CHÍNH
-- Database: QuanLyTaiChinhAI
-- Kiến trúc: 3 lớp chuẩn mực (GUI -> BUS -> DAL -> Stored Procedure)
-- =====================================================================

USE [QuanLyTaiChinhAI]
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

IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_MucTieu_TrangThai')
BEGIN
    ALTER TABLE dbo.MucTieuTaiChinh DROP CONSTRAINT CK_MucTieu_TrangThai;
END
GO
ALTER TABLE dbo.MucTieuTaiChinh ADD CONSTRAINT CK_MucTieu_TrangThai 
CHECK (TrangThai IN ('DANG_THUC_HIEN', 'HOAN_THANH', 'DA_HOAN_THANH', 'TAM_DUNG', 'DA_HUY'));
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
    IF @SoTienMoiThang < 0 SET @SoTienMoiThang = 0;

    DECLARE @TrangThai VARCHAR(30) = 'DANG_THUC_HIEN';
    IF @SoTienHienTai >= @SoTienMucTieu
    BEGIN
        SET @TrangThai = 'HOAN_THANH';
    END

    BEGIN TRANSACTION;
    BEGIN TRY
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

        COMMIT TRANSACTION;

        SELECT @NewId AS MaMucTieu;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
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

    IF NOT EXISTS (SELECT 1 FROM dbo.MucTieuTaiChinh WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        RAISERROR(N'Mục tiêu không tồn tại hoặc không thuộc quyền sở hữu của bạn.', 16, 1);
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

    DECLARE @CurrentSaved DECIMAL(18,2);
    SELECT @CurrentSaved = SoTienHienTai FROM dbo.MucTieuTaiChinh WHERE MaMucTieu = @MaMucTieu;

    IF @SoTienMucTieu < @CurrentSaved
    BEGIN
        RAISERROR(N'Số tiền mục tiêu mới không được nhỏ hơn số tiền đã tích lũy hiện tại.', 16, 1);
        RETURN;
    END

    DECLARE @NewTrangThai VARCHAR(30);
    IF @TrangThai IS NOT NULL AND LTRIM(RTRIM(@TrangThai)) <> ''
    BEGIN
        SET @NewTrangThai = @TrangThai;
    END
    ELSE
    BEGIN
        SELECT @NewTrangThai = TrangThai FROM dbo.MucTieuTaiChinh WHERE MaMucTieu = @MaMucTieu;
        IF @CurrentSaved >= @SoTienMucTieu AND @NewTrangThai <> 'DA_HUY'
        BEGIN
            SET @NewTrangThai = 'HOAN_THANH';
        END
    END

    UPDATE dbo.MucTieuTaiChinh
    SET 
        TenMucTieu = LTRIM(RTRIM(@TenMucTieu)),
        MoTa = @MoTa,
        SoTienMucTieu = @SoTienMucTieu,
        HanHoanThanh = ISNULL(@HanHoanThanh, HanHoanThanh),
        MauSac = ISNULL(@MauSac, MauSac),
        MucDoUuTien = ISNULL(@MucDoUuTien, MucDoUuTien),
        SoTienMoiThang = ISNULL(@SoTienMoiThang, SoTienMoiThang),
        TrangThai = @NewTrangThai
    WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung;

    SELECT @@ROWCOUNT AS RowsAffected;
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
    @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.MucTieuTaiChinh WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        RAISERROR(N'Mục tiêu không tồn tại hoặc không thuộc quyền sở hữu của bạn.', 16, 1);
        RETURN;
    END

    IF @SoTienNap <= 0
    BEGIN
        RAISERROR(N'Số tiền nạp phải lớn hơn 0.', 16, 1);
        RETURN;
    END

    DECLARE @TrangThaiHienTai VARCHAR(30);
    DECLARE @SoTienHienTai DECIMAL(18,2);
    DECLARE @SoTienMucTieu DECIMAL(18,2);

    SELECT 
        @TrangThaiHienTai = TrangThai,
        @SoTienHienTai = SoTienHienTai,
        @SoTienMucTieu = SoTienMucTieu
    FROM dbo.MucTieuTaiChinh
    WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung;

    IF @TrangThaiHienTai = 'DA_HUY'
    BEGIN
        RAISERROR(N'Mục tiêu này đã bị hủy, không thể nạp thêm tiền.', 16, 1);
        RETURN;
    END

    IF @TrangThaiHienTai = 'TAM_DUNG'
    BEGIN
        RAISERROR(N'Mục tiêu này đang tạm dừng. Vui lòng kích hoạt lại mục tiêu trước khi nạp tiền.', 16, 1);
        RETURN;
    END

    IF @TrangThaiHienTai = 'HOAN_THANH' OR @TrangThaiHienTai = 'DA_HOAN_THANH'
    BEGIN
        RAISERROR(N'Mục tiêu này đã hoàn thành 100%, không cần nạp thêm.', 16, 1);
        RETURN;
    END

    DECLARE @SoTienMoi DECIMAL(18,2) = @SoTienHienTai + @SoTienNap;
    DECLARE @TrangThaiMoi VARCHAR(30) = @TrangThaiHienTai;

    IF @SoTienMoi > @SoTienMucTieu
    BEGIN
        RAISERROR(N'Số tiền nạp vượt quá số tiền còn thiếu để hoàn thành mục tiêu.', 16, 1);
        RETURN;
    END

    IF @SoTienMoi >= @SoTienMucTieu
    BEGIN
        SET @TrangThaiMoi = 'HOAN_THANH';
    END

    BEGIN TRANSACTION;
    BEGIN TRY
        UPDATE dbo.MucTieuTaiChinh
        SET 
            SoTienHienTai = @SoTienMoi,
            TrangThai = @TrangThaiMoi
        WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung;

        INSERT INTO dbo.LichSuNapTienMucTieu (MaMucTieu, MaNguoiDung, SoTienNap, NgayNap, GhiChu)
        VALUES (@MaMucTieu, @MaNguoiDung, @SoTienNap, GETDATE(), @GhiChu);

        COMMIT TRANSACTION;

        EXEC dbo.sp_MucTieu_GetById @MaNguoiDung = @MaNguoiDung, @MaMucTieu = @MaMucTieu;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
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

    IF NOT EXISTS (SELECT 1 FROM dbo.MucTieuTaiChinh WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        RAISERROR(N'Mục tiêu không tồn tại hoặc không thuộc quyền sở hữu của bạn.', 16, 1);
        RETURN;
    END

    UPDATE dbo.MucTieuTaiChinh
    SET TrangThai = @TrangThaiMoi
    WHERE MaMucTieu = @MaMucTieu AND MaNguoiDung = @MaNguoiDung;

    SELECT @@ROWCOUNT AS RowsAffected;
END
GO
