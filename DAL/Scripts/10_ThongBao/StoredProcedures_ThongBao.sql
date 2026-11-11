-- =============================================================================
-- FINOVA NOTIFICATION SUBSYSTEM (PHÂN HỆ THÔNG BÁO)
-- Database: QuanLyTaiChinhAI
-- Kiến trúc: GUI -> BUS -> DAL -> Stored Procedure -> SQL Server
-- =============================================================================

USE [QuanLyTaiChinhAI]
GO

-- 1. BẢNG DỮ LIỆU & RÀNG BUỘC (TABLE SCHEMA & CONSTRAINTS)
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'ThongBao')
BEGIN
    CREATE TABLE [dbo].[ThongBao](
        [MaThongBao] [bigint] IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [MaNguoiDung] [int] NOT NULL,
        [TieuDe] [nvarchar](200) NOT NULL,
        [NoiDung] [nvarchar](500) NOT NULL,
        [LoaiThongBao] [varchar](50) NOT NULL,
        [DaDoc] [bit] NOT NULL DEFAULT ((0)),
        [NgayTao] [datetime] NOT NULL DEFAULT (getdate()),
        [DaXoa] [bit] NOT NULL DEFAULT ((0)),
        [LienKetLoai] [varchar](50) NULL,
        [LienKetId] [int] NULL,
        [MaSuKien] [varchar](150) NULL,
        [MucDoUuTien] [varchar](20) NOT NULL DEFAULT ('THUONG'),
        CONSTRAINT [FK_ThongBao_NguoiDung] FOREIGN KEY([MaNguoiDung]) REFERENCES [dbo].[NguoiDung] ([MaNguoiDung])
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ThongBao') AND name = 'DaXoa')
    ALTER TABLE dbo.ThongBao ADD DaXoa BIT NOT NULL DEFAULT 0;
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ThongBao') AND name = 'LienKetLoai')
    ALTER TABLE dbo.ThongBao ADD LienKetLoai VARCHAR(50) NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ThongBao') AND name = 'LienKetId')
    ALTER TABLE dbo.ThongBao ADD LienKetId INT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ThongBao') AND name = 'MaSuKien')
    ALTER TABLE dbo.ThongBao ADD MaSuKien VARCHAR(150) NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ThongBao') AND name = 'MucDoUuTien')
    ALTER TABLE dbo.ThongBao ADD MucDoUuTien VARCHAR(20) NOT NULL DEFAULT 'THUONG';
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_ThongBao_MaSuKien' AND object_id = OBJECT_ID('dbo.ThongBao'))
    CREATE UNIQUE NONCLUSTERED INDEX UQ_ThongBao_MaSuKien ON dbo.ThongBao (MaNguoiDung, MaSuKien) WHERE MaSuKien IS NOT NULL;
GO

-- 2. STORED PROCEDURE: LẤY DANH SÁCH THÔNG BÁO THEO BỘ LỌC
CREATE OR ALTER PROCEDURE dbo.sp_ThongBao_GetList
    @MaNguoiDung INT,
    @LoaiThongBao VARCHAR(50) = NULL,
    @OnlyChuaDoc BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        MaThongBao,
        MaNguoiDung,
        TieuDe,
        NoiDung,
        LoaiThongBao,
        DaDoc,
        NgayTao,
        DaXoa,
        LienKetLoai,
        LienKetId,
        MaSuKien,
        MucDoUuTien
    FROM dbo.ThongBao
    WHERE MaNguoiDung = @MaNguoiDung
      AND DaXoa = 0
      AND (@OnlyChuaDoc = 0 OR DaDoc = 0)
      AND (
          @LoaiThongBao IS NULL 
          OR @LoaiThongBao = ''
          OR @LoaiThongBao = 'TAT_CA'
          OR (@LoaiThongBao = 'CHUA_DOC' AND DaDoc = 0)
          OR LoaiThongBao = @LoaiThongBao
      )
    ORDER BY NgayTao DESC, MaThongBao DESC;
END;
GO

-- 3. STORED PROCEDURE: LẤY SỐ LƯỢNG CHƯA ĐỌC THEO PHÂN LOẠI
CREATE OR ALTER PROCEDURE dbo.sp_ThongBao_GetCounts
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        ISNULL(SUM(CASE WHEN DaDoc = 0 THEN 1 ELSE 0 END), 0) AS TongChuaDoc,
        ISNULL(SUM(CASE WHEN DaDoc = 0 AND LoaiThongBao = 'NGAN_SACH' THEN 1 ELSE 0 END), 0) AS ChuaDocNganSach,
        ISNULL(SUM(CASE WHEN DaDoc = 0 AND LoaiThongBao = 'MUC_TIEU' THEN 1 ELSE 0 END), 0) AS ChuaDocMucTieu,
        ISNULL(SUM(CASE WHEN DaDoc = 0 AND LoaiThongBao = 'DINH_KY' THEN 1 ELSE 0 END), 0) AS ChuaDocDinhKy,
        ISNULL(SUM(CASE WHEN DaDoc = 0 AND LoaiThongBao = 'GOI_Y_AI' THEN 1 ELSE 0 END), 0) AS ChuaDocGoiYAI,
        ISNULL(SUM(CASE WHEN DaDoc = 0 AND LoaiThongBao = 'CANH_BAO' THEN 1 ELSE 0 END), 0) AS ChuaDocCanhBao,
        ISNULL(SUM(CASE WHEN DaDoc = 0 AND LoaiThongBao = 'GIAO_DICH' THEN 1 ELSE 0 END), 0) AS ChuaDocGiaoDich,
        COUNT(*) AS TongTatCa
    FROM dbo.ThongBao
    WHERE MaNguoiDung = @MaNguoiDung AND DaXoa = 0;
END;
GO

-- 4. STORED PROCEDURE: ĐÁNH DẤU MỘT THÔNG BÁO LÀ ĐÃ ĐỌC
CREATE OR ALTER PROCEDURE dbo.sp_ThongBao_MarkAsRead
    @MaThongBao BIGINT,
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.ThongBao
    SET DaDoc = 1
    WHERE MaThongBao = @MaThongBao AND MaNguoiDung = @MaNguoiDung;

    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO

-- 5. STORED PROCEDURE: ĐÁNH DẤU TẤT CẢ THÔNG BÁO LÀ ĐÃ ĐỌC
CREATE OR ALTER PROCEDURE dbo.sp_ThongBao_MarkAllAsRead
    @MaNguoiDung INT,
    @LoaiThongBao VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.ThongBao
    SET DaDoc = 1
    WHERE MaNguoiDung = @MaNguoiDung
      AND DaDoc = 0
      AND DaXoa = 0
      AND (
          @LoaiThongBao IS NULL 
          OR @LoaiThongBao = ''
          OR @LoaiThongBao = 'TAT_CA'
          OR LoaiThongBao = @LoaiThongBao
      );

    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO

-- 6. STORED PROCEDURE: XÓA THÔNG BÁO (SOFT DELETE)
CREATE OR ALTER PROCEDURE dbo.sp_ThongBao_Delete
    @MaThongBao BIGINT,
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.ThongBao
    SET DaXoa = 1
    WHERE MaThongBao = @MaThongBao AND MaNguoiDung = @MaNguoiDung;

    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO

-- 7. STORED PROCEDURE: THÊM MỚI THÔNG BÁO KÈM CHỐNG TRÙNG SỰ KIỆN
CREATE OR ALTER PROCEDURE dbo.sp_ThongBao_Insert
    @MaNguoiDung INT,
    @TieuDe NVARCHAR(200),
    @NoiDung NVARCHAR(500),
    @LoaiThongBao VARCHAR(50),
    @LienKetLoai VARCHAR(50) = NULL,
    @LienKetId INT = NULL,
    @MaSuKien VARCHAR(150) = NULL,
    @MucDoUuTien VARCHAR(20) = 'THUONG'
AS
BEGIN
    SET NOCOUNT ON;

    IF @MaSuKien IS NOT NULL AND EXISTS (
        SELECT 1 FROM dbo.ThongBao 
        WHERE MaNguoiDung = @MaNguoiDung AND MaSuKien = @MaSuKien
    )
    BEGIN
        SELECT MaThongBao FROM dbo.ThongBao 
        WHERE MaNguoiDung = @MaNguoiDung AND MaSuKien = @MaSuKien;
        RETURN;
    END

    INSERT INTO dbo.ThongBao (
        MaNguoiDung,
        TieuDe,
        NoiDung,
        LoaiThongBao,
        DaDoc,
        NgayTao,
        DaXoa,
        LienKetLoai,
        LienKetId,
        MaSuKien,
        MucDoUuTien
    )
    VALUES (
        @MaNguoiDung,
        @TieuDe,
        @NoiDung,
        @LoaiThongBao,
        0,
        GETDATE(),
        0,
        @LienKetLoai,
        @LienKetId,
        @MaSuKien,
        @MucDoUuTien
    );

    SELECT SCOPE_IDENTITY() AS MaThongBao;
END;
GO
