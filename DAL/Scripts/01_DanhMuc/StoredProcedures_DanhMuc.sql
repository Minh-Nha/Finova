-- =========================================================================================
-- FINOVA - STORED PROCEDURES MODULE: DANH MỤC
-- Phân loại danh mục duy nhất theo:
--   - NhomDanhMuc: CO_DINH / KHAC (Cố định: thiết yếu/thường xuyên; Khác: biến đổi/tùy chọn)
-- Không còn trường Loai (THU/CHI) trong bảng DanhMuc.
-- =========================================================================================

USE [QuanLyTaiChinhAI];
GO

-- 1. LẤY DANH SÁCH DANH MỤC THEO USER VÀ BỘ LỌC TÍCH HỢP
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

-- 2. LẤY CHI TIẾT DANH MỤC THEO ID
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

-- 3. THÊM DANH MỤC MỚI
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

-- 4. CẬP NHẬT DANH MỤC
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

-- 5. XÓA DANH MỤC
CREATE OR ALTER PROCEDURE dbo.sp_DanhMuc_Delete
    @MaDanhMuc INT,
    @MaNguoiDung INT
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
        RAISERROR(N'Không thể xóa danh mục mặc định của hệ thống.', 16, 1);
        RETURN;
    END

    IF @OwnerId <> @MaNguoiDung
    BEGIN
        RAISERROR(N'Bạn không có quyền xóa danh mục này.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.GiaoDich WHERE MaDanhMuc = @MaDanhMuc)
    BEGIN
        RAISERROR(N'Không thể xóa danh mục vì đang có giao dịch sử dụng danh mục này.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.GiaoDichDinhKy WHERE MaDanhMuc = @MaDanhMuc)
    BEGIN
        RAISERROR(N'Không thể xóa danh mục vì đang có giao dịch định kỳ sử dụng danh mục này.', 16, 1);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.ChiTietNganSach WHERE MaDanhMuc = @MaDanhMuc)
    BEGIN
        RAISERROR(N'Không thể xóa danh mục vì đang có ngân sách sử dụng danh mục này.', 16, 1);
        RETURN;
    END

    SET NOCOUNT OFF;

    DELETE FROM dbo.DanhMuc
    WHERE MaDanhMuc = @MaDanhMuc AND MaNguoiDung = @MaNguoiDung;
END;
GO

-- 6. BẬT/TẮT TRẠNG THÁI HOẠT ĐỘNG DANH MỤC
CREATE OR ALTER PROCEDURE dbo.sp_DanhMuc_ToggleStatus
    @MaDanhMuc INT,
    @MaNguoiDung INT,
    @TrangThai BIT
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

    IF @OwnerId IS NOT NULL AND @OwnerId <> @MaNguoiDung
    BEGIN
        RAISERROR(N'Bạn không có quyền thay đổi trạng thái danh mục này.', 16, 1);
        RETURN;
    END

    SET NOCOUNT OFF;

    UPDATE dbo.DanhMuc
    SET TrangThai = @TrangThai
    WHERE MaDanhMuc = @MaDanhMuc;
END;
GO

-- 7. LẤY THỐNG KÊ TỔNG QUAN DANH MỤC (STAT CARDS)
CREATE OR ALTER PROCEDURE dbo.sp_DanhMuc_GetStatistics
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        COUNT(*) AS TongDanhMuc,
        COUNT(CASE WHEN TrangThai = 1 THEN 1 END) AS DangHoatDong,
        COUNT(CASE WHEN NhomDanhMuc = 'CO_DINH' THEN 1 END) AS DanhMucCoDinh,
        COUNT(CASE WHEN NhomDanhMuc = 'KHAC' THEN 1 END) AS DanhMucKhac
    FROM dbo.DanhMuc
    WHERE (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL);
END;
GO
