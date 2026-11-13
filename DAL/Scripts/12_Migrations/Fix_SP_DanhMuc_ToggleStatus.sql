-- =========================================================================================
-- FINOVA — NÂNG CẤP STORED PROCEDURE sp_DanhMuc_ToggleStatus
-- =========================================================================================
-- Khắc phục lỗi: "Procedure or function sp_DanhMuc_ToggleStatus has too many arguments specified."
-- Nguyên nhân: Procedure cũ trong DB chỉ nhận 2 tham số (@MaDanhMuc, @MaNguoiDung),
-- trong khi tầng DAL gọi với 3 tham số (@MaDanhMuc, @MaNguoiDung, @TrangThai).
--
-- Hướng dẫn: Mở file này trong SQL Server Management Studio (SSMS) và nhấn F5 (Execute).
-- =========================================================================================

USE [QuanLyTaiChinhAI];
GO

SET NOCOUNT ON;
PRINT N'==> ĐANG CẬP NHẬT dbo.sp_DanhMuc_ToggleStatus...';
GO

CREATE OR ALTER PROCEDURE dbo.sp_DanhMuc_ToggleStatus
    @MaDanhMuc INT,
    @MaNguoiDung INT,
    @TrangThai BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CurrentStatus BIT;
    DECLARE @OwnerId INT;

    SELECT @CurrentStatus = TrangThai, @OwnerId = MaNguoiDung
    FROM dbo.DanhMuc
    WHERE MaDanhMuc = @MaDanhMuc;

    IF @CurrentStatus IS NULL
    BEGIN
        RAISERROR(N'Danh mục không tồn tại.', 16, 1);
        RETURN;
    END

    -- Cho phép cập nhật nếu là danh mục hệ thống (MaNguoiDung IS NULL) hoặc chính chủ sở hữu
    IF @OwnerId IS NOT NULL AND @OwnerId <> @MaNguoiDung
    BEGIN
        RAISERROR(N'Bạn không có quyền thay đổi trạng thái danh mục này.', 16, 1);
        RETURN;
    END

    UPDATE dbo.DanhMuc
    SET TrangThai = ISNULL(@TrangThai, CASE WHEN @CurrentStatus = 1 THEN 0 ELSE 1 END)
    WHERE MaDanhMuc = @MaDanhMuc;
END;
GO

PRINT N'==> CẬP NHẬT THÀNH CÔNG sp_DanhMuc_ToggleStatus!';
GO

