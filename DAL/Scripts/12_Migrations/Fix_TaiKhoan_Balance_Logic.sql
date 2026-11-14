USE [QuanLyTaiChinhAI];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;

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

-- Các bản ghi này là điều chỉnh số dư do module Tài khoản tự sinh trong phiên bản cũ.
-- Giữ lại để truy vết nhưng ngừng cho chúng ảnh hưởng tới Dashboard/Báo cáo.
IF OBJECT_ID('dbo.Backup_GiaoDichDieuChinhSoDu_20261115', 'U') IS NULL
BEGIN
    SELECT MaGiaoDich, TrangThai AS TrangThaiTruocMigration
    INTO dbo.Backup_GiaoDichDieuChinhSoDu_20261115
    FROM dbo.GiaoDich
    WHERE TrangThai = 1
      AND Nguon = 'NHAP_TAY'
      AND
      (
          NoiDung LIKE N'Nạp tiền vào tài khoản%'
          OR NoiDung LIKE N'Rút tiền từ tài khoản%'
          OR NoiDung LIKE N'Số dư ban đầu khi khởi tạo tài khoản%'
      );

    ALTER TABLE dbo.Backup_GiaoDichDieuChinhSoDu_20261115
        ADD CONSTRAINT PK_Backup_GiaoDichDieuChinhSoDu_20261115 PRIMARY KEY (MaGiaoDich);
END;

UPDATE dbo.GiaoDich
SET TrangThai = 0,
    NgayCapNhat = GETDATE()
WHERE TrangThai = 1
  AND Nguon = 'NHAP_TAY'
  AND
  (
      NoiDung LIKE N'Nạp tiền vào tài khoản%'
      OR NoiDung LIKE N'Rút tiền từ tài khoản%'
      OR NoiDung LIKE N'Số dư ban đầu khi khởi tạo tài khoản%'
  );

-- Dữ liệu đồ án cũ có thể trùng số tài khoản trong cùng một người dùng.
-- Giữ bản ghi cũ nhất, xóa số tài khoản trên các bản ghi trùng còn lại.
;WITH DuplicateAccounts AS
(
    SELECT MaTaiKhoan,
           ROW_NUMBER() OVER
           (
               PARTITION BY MaNguoiDung, LTRIM(RTRIM(SoTaiKhoan))
               ORDER BY MaTaiKhoan
           ) AS DuplicateOrder
    FROM dbo.TaiKhoanTaiChinh
    WHERE NULLIF(LTRIM(RTRIM(SoTaiKhoan)), '') IS NOT NULL
)
UPDATE t
SET SoTaiKhoan = NULL
FROM dbo.TaiKhoanTaiChinh t
JOIN DuplicateAccounts d ON d.MaTaiKhoan = t.MaTaiKhoan
WHERE d.DuplicateOrder > 1;

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.TaiKhoanTaiChinh')
      AND name = 'UX_TaiKhoan_NguoiDung_SoTaiKhoan'
)
BEGIN
    CREATE UNIQUE INDEX UX_TaiKhoan_NguoiDung_SoTaiKhoan
        ON dbo.TaiKhoanTaiChinh(MaNguoiDung, SoTaiKhoan)
        WHERE SoTaiKhoan IS NOT NULL;
END;

COMMIT TRANSACTION;
GO
