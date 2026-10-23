-- =========================================================================================
-- MIGRATION SCRIPT: LOẠI BỎ CỘT LOẠI (THU/CHI) KHỎI BẢNG dbo.DanhMuc
-- Mô tả:
-- 1. Kiểm tra an toàn sự tồn tại của cột Loai trong dbo.DanhMuc.
-- 2. Tự động tìm và drop các default constraint, check constraint, index liên quan đến cột Loai.
-- 3. Xóa cột Loai một cách an toàn và idempotent (chạy lại nhiều lần không báo lỗi).
-- 4. Cập nhật ràng buộc trùng lặp tên danh mục (nếu có index duy nhất) phù hợp với NhomDanhMuc.
-- =========================================================================================

SET NOCOUNT ON;

PRINT N'>>> BẮT ĐẦU MIGRATION LOẠI BỎ CỘT Loai KHỎI dbo.DanhMuc...';

IF EXISTS (
    SELECT 1 
    FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'dbo.DanhMuc') 
      AND name = N'Loai'
)
BEGIN
    PRINT N'1. Phát hiện cột Loai trong bảng dbo.DanhMuc. Đang tiến hành gỡ bỏ các ràng buộc phụ thuộc...';

    DECLARE @Sql NVARCHAR(MAX) = N'';

    -- 1.1 Xóa tất cả CHECK CONSTRAINTS liên quan đến cột Loai
    SELECT @Sql += N'ALTER TABLE dbo.DanhMuc DROP CONSTRAINT ' + QUOTENAME(cc.name) + N';' + CHAR(13)
    FROM sys.check_constraints cc
    JOIN sys.columns c ON cc.parent_object_id = c.object_id AND cc.parent_column_id = c.column_id
    WHERE cc.parent_object_id = OBJECT_ID(N'dbo.DanhMuc')
      AND c.name = N'Loai';

    -- 1.2 Xóa tất cả DEFAULT CONSTRAINTS liên quan đến cột Loai
    SELECT @Sql += N'ALTER TABLE dbo.DanhMuc DROP CONSTRAINT ' + QUOTENAME(dc.name) + N';' + CHAR(13)
    FROM sys.default_constraints dc
    JOIN sys.columns c ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
    WHERE dc.parent_object_id = OBJECT_ID(N'dbo.DanhMuc')
      AND c.name = N'Loai';

    -- 1.3 Xóa tất cả INDEXES liên quan đến cột Loai
    SELECT @Sql += N'DROP INDEX ' + QUOTENAME(i.name) + N' ON dbo.DanhMuc;' + CHAR(13)
    FROM sys.indexes i
    JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
    JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
    WHERE i.object_id = OBJECT_ID(N'dbo.DanhMuc')
      AND c.name = N'Loai'
      AND i.is_primary_key = 0;

    IF LEN(@Sql) > 0
    BEGIN
        PRINT N'   Đang thực thi drop constraints/indexes:' + CHAR(13) + @Sql;
        EXEC sp_executesql @Sql;
    END

    -- 1.4 Thực hiện drop cột Loai
    PRINT N'2. Đang xóa cột Loai khỏi bảng dbo.DanhMuc...';
    ALTER TABLE dbo.DanhMuc DROP COLUMN Loai;
    PRINT N'>>> Xóa cột Loai thành công.';
END
ELSE
BEGIN
    PRINT N'>>> Cột Loai không tồn tại trong bảng dbo.DanhMuc. Bỏ qua bước xóa cột.';
END

-- Đảm bảo cột NhomDanhMuc tồn tại với giá trị mặc định 'KHAC' và ràng buộc hợp lệ
IF NOT EXISTS (
    SELECT 1 
    FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'dbo.DanhMuc') 
      AND name = N'NhomDanhMuc'
)
BEGIN
    PRINT N'3. Thêm cột NhomDanhMuc vào dbo.DanhMuc...';
    ALTER TABLE dbo.DanhMuc ADD NhomDanhMuc VARCHAR(20) NOT NULL CONSTRAINT DF_DanhMuc_NhomDanhMuc DEFAULT 'KHAC';
    ALTER TABLE dbo.DanhMuc ADD CONSTRAINT CK_DanhMuc_NhomDanhMuc CHECK (NhomDanhMuc IN ('CO_DINH', 'KHAC'));
END
ELSE
BEGIN
    PRINT N'3. Cột NhomDanhMuc đã tồn tại trong dbo.DanhMuc.';
    UPDATE dbo.DanhMuc
    SET NhomDanhMuc = 'KHAC'
    WHERE NhomDanhMuc IS NULL OR NhomDanhMuc NOT IN ('CO_DINH', 'KHAC');
END

PRINT N'>>> HOÀN TẤT BƯỚC MIGRATION SCHEMA BẢNG dbo.DanhMuc!';
GO

-- =========================================================================================
-- CẬP NHẬT CÁC STORED PROCEDURE DANH MỤC KHÔNG CÒN CỘT LOẠI
-- =========================================================================================
PRINT N'>>> Đang cập nhật các Stored Procedure Danh mục...';
GO

-- 1. SP: sp_DanhMuc_GetByUser
CREATE OR ALTER PROCEDURE dbo.sp_DanhMuc_GetByUser
    @MaNguoiDung INT,
    @NhomDanhMuc VARCHAR(20) = NULL,   -- 'CO_DINH', 'KHAC', hoặc NULL (Tất cả)
    @TrangThai BIT = NULL,             -- 1, 0, hoặc NULL (Tất cả)
    @Keyword NVARCHAR(100) = NULL,     -- Tìm kiếm theo tên
    @SortBy VARCHAR(50) = NULL         -- 'A_Z', 'NHOM', 'NHIEU_DUNG_NHAT', 'SO_TIEN_CAO_NHAT'
AS
BEGIN
    SET NOCOUNT ON;

    IF @NhomDanhMuc = 'ALL' SET @NhomDanhMuc = NULL;

    SELECT 
        d.MaDanhMuc,
        d.MaNguoiDung,
        d.TenDanhMuc,
        d.NhomDanhMuc,
        d.BieuTuong,
        d.TrangThai,
        ISNULL(COUNT(g.MaGiaoDich), 0) AS SoGiaoDich,
        ISNULL(SUM(g.SoTien), 0) AS TongTien
    FROM dbo.DanhMuc d
    LEFT JOIN dbo.GiaoDich g 
        ON d.MaDanhMuc = g.MaDanhMuc 
       AND (g.TrangThai = 1 OR g.TrangThai IS NULL) 
       AND g.MaNguoiDung = @MaNguoiDung
    WHERE (d.MaNguoiDung = @MaNguoiDung OR d.MaNguoiDung IS NULL)
      AND (@NhomDanhMuc IS NULL OR d.NhomDanhMuc = @NhomDanhMuc)
      AND (@TrangThai IS NULL OR d.TrangThai = @TrangThai)
      AND (@Keyword IS NULL OR LTRIM(RTRIM(@Keyword)) = '' OR d.TenDanhMuc LIKE N'%' + LTRIM(RTRIM(@Keyword)) + N'%')
    GROUP BY 
        d.MaDanhMuc,
        d.MaNguoiDung,
        d.TenDanhMuc,
        d.NhomDanhMuc,
        d.BieuTuong,
        d.TrangThai
    ORDER BY
        CASE WHEN @SortBy = 'A_Z' THEN d.TenDanhMuc END ASC,
        CASE WHEN @SortBy = 'NHOM' THEN d.NhomDanhMuc END ASC,
        CASE WHEN @SortBy = 'NHIEU_DUNG_NHAT' THEN COUNT(g.MaGiaoDich) END DESC,
        CASE WHEN @SortBy = 'SO_TIEN_CAO_NHAT' THEN SUM(g.SoTien) END DESC,
        d.NhomDanhMuc ASC,
        d.TenDanhMuc ASC;
END;
GO

-- 2. SP: sp_DanhMuc_GetById
CREATE OR ALTER PROCEDURE dbo.sp_DanhMuc_GetById
    @MaDanhMuc INT,
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        d.MaDanhMuc,
        d.MaNguoiDung,
        d.TenDanhMuc,
        d.NhomDanhMuc,
        d.BieuTuong,
        d.TrangThai,
        ISNULL(COUNT(g.MaGiaoDich), 0) AS SoGiaoDich,
        ISNULL(SUM(g.SoTien), 0) AS TongTien
    FROM dbo.DanhMuc d
    LEFT JOIN dbo.GiaoDich g 
        ON d.MaDanhMuc = g.MaDanhMuc 
       AND (g.TrangThai = 1 OR g.TrangThai IS NULL) 
       AND g.MaNguoiDung = @MaNguoiDung
    WHERE d.MaDanhMuc = @MaDanhMuc 
      AND (d.MaNguoiDung = @MaNguoiDung OR d.MaNguoiDung IS NULL)
    GROUP BY 
        d.MaDanhMuc,
        d.MaNguoiDung,
        d.TenDanhMuc,
        d.NhomDanhMuc,
        d.BieuTuong,
        d.TrangThai;
END;
GO

-- 3. SP: sp_DanhMuc_Insert
CREATE OR ALTER PROCEDURE dbo.sp_DanhMuc_Insert
    @MaNguoiDung INT,
    @TenDanhMuc NVARCHAR(100),
    @NhomDanhMuc VARCHAR(20),
    @BieuTuong VARCHAR(100) = NULL,
    @TrangThai BIT = 1,
    @NewMaDanhMuc INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @MaNguoiDung IS NULL OR @MaNguoiDung <= 0
    BEGIN
        RAISERROR(N'Mã người dùng không hợp lệ.', 16, 1);
        RETURN;
    END

    IF @TenDanhMuc IS NULL OR LTRIM(RTRIM(@TenDanhMuc)) = ''
    BEGIN
        RAISERROR(N'Tên danh mục không được để trống.', 16, 1);
        RETURN;
    END

    SET @TenDanhMuc = LTRIM(RTRIM(@TenDanhMuc));

    IF LEN(@TenDanhMuc) > 100
    BEGIN
        RAISERROR(N'Tên danh mục không được vượt quá 100 ký tự.', 16, 1);
        RETURN;
    END

    IF @NhomDanhMuc NOT IN ('CO_DINH', 'KHAC')
    BEGIN
        RAISERROR(N'Nhóm danh mục phải là CO_DINH hoặc KHAC.', 16, 1);
        RETURN;
    END

    IF EXISTS (
        SELECT 1 
        FROM dbo.DanhMuc 
        WHERE (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL)
          AND LOWER(LTRIM(RTRIM(TenDanhMuc))) = LOWER(@TenDanhMuc)
    )
    BEGIN
        RAISERROR(N'Danh mục này đã tồn tại.', 16, 1);
        RETURN;
    END

    INSERT INTO dbo.DanhMuc (
        MaNguoiDung,
        TenDanhMuc,
        NhomDanhMuc,
        BieuTuong,
        TrangThai
    )
    VALUES (
        @MaNguoiDung,
        @TenDanhMuc,
        @NhomDanhMuc,
        @BieuTuong,
        ISNULL(@TrangThai, 1)
    );

    SET @NewMaDanhMuc = SCOPE_IDENTITY();
END;
GO

-- 4. SP: sp_DanhMuc_Update
CREATE OR ALTER PROCEDURE dbo.sp_DanhMuc_Update
    @MaDanhMuc INT,
    @MaNguoiDung INT,
    @TenDanhMuc NVARCHAR(100),
    @NhomDanhMuc VARCHAR(20),
    @BieuTuong VARCHAR(100) = NULL,
    @TrangThai BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @OwnerId INT;
    SELECT @OwnerId = MaNguoiDung
    FROM dbo.DanhMuc
    WHERE MaDanhMuc = @MaDanhMuc;

    IF @OwnerId IS NULL AND NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaDanhMuc = @MaDanhMuc)
    BEGIN
        RAISERROR(N'Danh mục không tồn tại.', 16, 1);
        RETURN;
    END

    IF @OwnerId IS NULL
    BEGIN
        RAISERROR(N'Không thể chỉnh sửa danh mục mặc định của hệ thống.', 16, 1);
        RETURN;
    END

    IF @OwnerId <> @MaNguoiDung
    BEGIN
        RAISERROR(N'Bạn không có quyền chỉnh sửa danh mục này.', 16, 1);
        RETURN;
    END

    IF @TenDanhMuc IS NULL OR LTRIM(RTRIM(@TenDanhMuc)) = ''
    BEGIN
        RAISERROR(N'Tên danh mục không được để trống.', 16, 1);
        RETURN;
    END

    SET @TenDanhMuc = LTRIM(RTRIM(@TenDanhMuc));

    IF LEN(@TenDanhMuc) > 100
    BEGIN
        RAISERROR(N'Tên danh mục không được vượt quá 100 ký tự.', 16, 1);
        RETURN;
    END

    IF @NhomDanhMuc NOT IN ('CO_DINH', 'KHAC')
    BEGIN
        RAISERROR(N'Nhóm danh mục phải là CO_DINH hoặc KHAC.', 16, 1);
        RETURN;
    END

    IF EXISTS (
        SELECT 1 
        FROM dbo.DanhMuc 
        WHERE (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL)
          AND LOWER(LTRIM(RTRIM(TenDanhMuc))) = LOWER(@TenDanhMuc)
          AND MaDanhMuc <> @MaDanhMuc
    )
    BEGIN
        RAISERROR(N'Danh mục này đã tồn tại.', 16, 1);
        RETURN;
    END

    SET NOCOUNT OFF;

    UPDATE dbo.DanhMuc
    SET TenDanhMuc = @TenDanhMuc,
        NhomDanhMuc = @NhomDanhMuc,
        BieuTuong = @BieuTuong,
        TrangThai = ISNULL(@TrangThai, 1)
    WHERE MaDanhMuc = @MaDanhMuc AND MaNguoiDung = @MaNguoiDung;
END;
GO

PRINT N'>>> HOÀN TẤT TOÀN BỘ MIGRATION LOẠI BỎ CỘT Loai KHỎI dbo.DanhMuc VÀ CẬP NHẬT STORED PROCEDURES THÀNH CÔNG!';
GO
