USE [QuanLyTaiChinhAI];
GO

SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;

IF OBJECT_ID('dbo.Backup_GiaoDichNgayTuongLai_20261115', 'U') IS NULL
BEGIN
    SELECT MaGiaoDich, NgayGiaoDich AS NgayGiaoDichTruocMigration
    INTO dbo.Backup_GiaoDichNgayTuongLai_20261115
    FROM dbo.GiaoDich
    WHERE TrangThai = 1
      AND Nguon = 'NHAP_TAY'
      AND CAST(NgayGiaoDich AS DATE) > CAST(GETDATE() AS DATE);

    ALTER TABLE dbo.Backup_GiaoDichNgayTuongLai_20261115
        ADD CONSTRAINT PK_Backup_GiaoDichNgayTuongLai_20261115 PRIMARY KEY (MaGiaoDich);
END;

-- Giao dịch thủ công tương lai đã tác động số dư ngay từ lúc tạo.
-- Chuẩn hóa ngày về ngày tạo để dữ liệu lịch sử phản ánh đúng thời điểm tác động số dư.
UPDATE g
SET NgayGiaoDich = CAST(g.NgayTao AS DATE),
    NgayCapNhat = GETDATE()
FROM dbo.GiaoDich g
WHERE g.TrangThai = 1
  AND g.Nguon = 'NHAP_TAY'
  AND CAST(g.NgayGiaoDich AS DATE) > CAST(GETDATE() AS DATE);

COMMIT TRANSACTION;
GO
