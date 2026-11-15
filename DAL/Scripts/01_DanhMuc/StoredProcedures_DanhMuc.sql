-- =========================================================================================
-- FINOVA - STORED PROCEDURES MODULE: DANH MỤC
-- Phân loại danh mục duy nhất theo:
--   - NhomDanhMuc: CO_DINH / KHAC (Cố định: thiết yếu/thường xuyên; Khác: biến đổi/tùy chọn)
-- Không còn trường Loai (THU/CHI) trong bảng DanhMuc.
-- =========================================================================================

USE [QuanLyTaiChinhAI];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- Trạng thái của danh mục hệ thống phải thuộc từng người dùng, không lưu trên
-- bản ghi DanhMuc dùng chung.
IF OBJECT_ID(N'dbo.NguoiDungDanhMuc', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NguoiDungDanhMuc
    (
        MaNguoiDung INT NOT NULL,
        MaDanhMuc INT NOT NULL,
        TrangThai BIT NOT NULL,
        NgayCapNhat DATETIME2 NOT NULL
            CONSTRAINT DF_NguoiDungDanhMuc_NgayCapNhat DEFAULT SYSDATETIME(),
        CONSTRAINT PK_NguoiDungDanhMuc PRIMARY KEY (MaNguoiDung, MaDanhMuc),
        CONSTRAINT FK_NguoiDungDanhMuc_NguoiDung FOREIGN KEY (MaNguoiDung)
            REFERENCES dbo.NguoiDung(MaNguoiDung),
        CONSTRAINT FK_NguoiDungDanhMuc_DanhMuc FOREIGN KEY (MaDanhMuc)
            REFERENCES dbo.DanhMuc(MaDanhMuc) ON DELETE CASCADE
    );
END;
GO

IF COL_LENGTH(N'dbo.DanhMuc', N'ApDungNganSach') IS NULL
BEGIN
    ALTER TABLE dbo.DanhMuc ADD ApDungNganSach BIT NOT NULL
        CONSTRAINT DF_DanhMuc_ApDungNganSach DEFAULT (1);

    -- Chỉ phân loại dữ liệu cũ đúng một lần khi tạo cột. Các lần triển khai
    -- sau phải giữ nguyên lựa chọn người dùng đã lưu từ giao diện.
    UPDATE dbo.DanhMuc
    SET ApDungNganSach = CASE
        WHEN UPPER(ISNULL(BieuTuong,'')) IN ('LUONG','THUONG','PHU','DAU_TU')
          OR TenDanhMuc LIKE N'%Lương%'
          OR TenDanhMuc LIKE N'%Thu nhập%'
          OR TenDanhMuc LIKE N'%Cổ tức%' THEN 0
        ELSE 1
    END;
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_DanhMuc_NhomDanhMuc')
    ALTER TABLE dbo.DanhMuc WITH CHECK ADD CONSTRAINT CK_DanhMuc_NhomDanhMuc
        CHECK (NhomDanhMuc IN ('CO_DINH', 'KHAC'));
GO

-- Collation hiện tại không phân biệt hoa/thường và bỏ qua khoảng trắng cuối,
-- vì vậy index này đóng luôn lỗ hổng chèn trùng do hai request đồng thời.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.DanhMuc') AND name = N'UX_DanhMuc_Owner_Name')
    CREATE UNIQUE INDEX UX_DanhMuc_Owner_Name ON dbo.DanhMuc (MaNguoiDung, TenDanhMuc);
GO

-- Sửa dữ liệu mojibake từ các bản seed cũ.
UPDATE d
SET TenDanhMuc = N'Nạp tiền'
FROM dbo.DanhMuc d
WHERE d.TenDanhMuc = N'Náº¡p tiá»n'
  AND NOT EXISTS
  (
      SELECT 1 FROM dbo.DanhMuc x
      WHERE ISNULL(x.MaNguoiDung, -1) = ISNULL(d.MaNguoiDung, -1)
        AND x.TenDanhMuc = N'Nạp tiền'
  );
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
        d.ApDungNganSach,
        h.TrangThai,
        ISNULL(COUNT(g.MaGiaoDich), 0) AS SoGiaoDich,
        ISNULL(SUM(g.SoTien), 0) AS TongTien
    FROM dbo.DanhMuc d
    LEFT JOIN dbo.GiaoDich g 
        ON d.MaDanhMuc = g.MaDanhMuc 
       AND (g.TrangThai = 1 OR g.TrangThai IS NULL) 
       AND g.MaNguoiDung = @MaNguoiDung
    LEFT JOIN dbo.NguoiDungDanhMuc ndm
        ON ndm.MaNguoiDung = @MaNguoiDung
       AND ndm.MaDanhMuc = d.MaDanhMuc
    CROSS APPLY (VALUES (CONVERT(BIT, CASE WHEN d.MaNguoiDung IS NULL THEN ISNULL(ndm.TrangThai, d.TrangThai) ELSE d.TrangThai END))) h(TrangThai)
    WHERE (d.MaNguoiDung = @MaNguoiDung OR d.MaNguoiDung IS NULL)
      AND NOT (d.MaNguoiDung IS NULL AND EXISTS
      (
          SELECT 1 FROM dbo.DanhMuc caNhan
          WHERE caNhan.MaNguoiDung = @MaNguoiDung
            AND LOWER(LTRIM(RTRIM(caNhan.TenDanhMuc))) = LOWER(LTRIM(RTRIM(d.TenDanhMuc)))
      ))
      AND (@NhomDanhMuc IS NULL OR d.NhomDanhMuc = @NhomDanhMuc)
      AND (@TrangThai IS NULL OR h.TrangThai = @TrangThai)
      AND (@Keyword IS NULL OR LTRIM(RTRIM(@Keyword)) = '' OR d.TenDanhMuc LIKE N'%' + LTRIM(RTRIM(@Keyword)) + N'%')
    GROUP BY 
        d.MaDanhMuc,
        d.MaNguoiDung,
        d.TenDanhMuc,
        d.NhomDanhMuc,
        d.BieuTuong,
        d.ApDungNganSach,
        h.TrangThai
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
        d.ApDungNganSach,
        h.TrangThai,
        ISNULL(COUNT(g.MaGiaoDich), 0) AS SoGiaoDich,
        ISNULL(SUM(g.SoTien), 0) AS TongTien
    FROM dbo.DanhMuc d
    LEFT JOIN dbo.GiaoDich g 
        ON d.MaDanhMuc = g.MaDanhMuc 
       AND (g.TrangThai = 1 OR g.TrangThai IS NULL) 
       AND g.MaNguoiDung = @MaNguoiDung
    LEFT JOIN dbo.NguoiDungDanhMuc ndm
        ON ndm.MaNguoiDung = @MaNguoiDung
       AND ndm.MaDanhMuc = d.MaDanhMuc
    CROSS APPLY (VALUES (CONVERT(BIT, CASE WHEN d.MaNguoiDung IS NULL THEN ISNULL(ndm.TrangThai, d.TrangThai) ELSE d.TrangThai END))) h(TrangThai)
    WHERE d.MaDanhMuc = @MaDanhMuc 
      AND (d.MaNguoiDung = @MaNguoiDung OR d.MaNguoiDung IS NULL)
    GROUP BY 
        d.MaDanhMuc,
        d.MaNguoiDung,
        d.TenDanhMuc,
        d.NhomDanhMuc,
        d.BieuTuong,
        d.ApDungNganSach,
        h.TrangThai;
END;
GO

-- 3. THÊM DANH MỤC MỚI
CREATE OR ALTER PROCEDURE dbo.sp_DanhMuc_Insert
    @MaNguoiDung INT,
    @TenDanhMuc NVARCHAR(100),
    @NhomDanhMuc VARCHAR(20),
    @BieuTuong VARCHAR(100) = NULL,
    @ApDungNganSach BIT = 1,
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
        WHERE MaNguoiDung = @MaNguoiDung
          AND LOWER(LTRIM(RTRIM(TenDanhMuc))) = LOWER(@TenDanhMuc)
    )
    BEGIN
        RAISERROR(N'Danh mục này đã tồn tại.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, ApDungNganSach, TrangThai)
        VALUES (@MaNguoiDung, @TenDanhMuc, @NhomDanhMuc, @BieuTuong, ISNULL(@ApDungNganSach, 1), ISNULL(@TrangThai, 1));

        SET @NewMaDanhMuc = SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() IN (2601, 2627)
            RAISERROR(N'Danh mục này đã tồn tại.', 16, 1);
        ELSE
            THROW;
    END CATCH
END;
GO

-- 4. CẬP NHẬT DANH MỤC
CREATE OR ALTER PROCEDURE dbo.sp_DanhMuc_Update
    @MaDanhMuc INT,
    @MaNguoiDung INT,
    @TenDanhMuc NVARCHAR(100),
    @NhomDanhMuc VARCHAR(20),
    @BieuTuong VARCHAR(100) = NULL,
    @ApDungNganSach BIT = 1,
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
        WHERE MaNguoiDung = @MaNguoiDung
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
        ApDungNganSach = ISNULL(@ApDungNganSach, 1),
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
    SET NOCOUNT OFF;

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

    IF @OwnerId IS NULL
    BEGIN
        BEGIN TRANSACTION;
        BEGIN TRY
            UPDATE dbo.NguoiDungDanhMuc WITH (UPDLOCK, SERIALIZABLE)
            SET TrangThai = @TrangThai, NgayCapNhat = SYSDATETIME()
            WHERE MaNguoiDung = @MaNguoiDung AND MaDanhMuc = @MaDanhMuc;

            IF @@ROWCOUNT = 0
                INSERT dbo.NguoiDungDanhMuc (MaNguoiDung, MaDanhMuc, TrangThai)
                VALUES (@MaNguoiDung, @MaDanhMuc, @TrangThai);

            COMMIT TRANSACTION;
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
            THROW;
        END CATCH
        RETURN;
    END

    UPDATE dbo.DanhMuc
    SET TrangThai = @TrangThai
    WHERE MaDanhMuc = @MaDanhMuc AND MaNguoiDung = @MaNguoiDung;
END;
GO

-- 7. LẤY THỐNG KÊ TỔNG QUAN DANH MỤC (STAT CARDS)
CREATE OR ALTER PROCEDURE dbo.sp_DanhMuc_GetStatistics
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH DanhMucHieuLuc AS
    (
        SELECT d.NhomDanhMuc,
               CONVERT(BIT, CASE WHEN d.MaNguoiDung IS NULL THEN ISNULL(ndm.TrangThai, d.TrangThai) ELSE d.TrangThai END) AS TrangThai
        FROM dbo.DanhMuc d
        LEFT JOIN dbo.NguoiDungDanhMuc ndm
          ON ndm.MaNguoiDung = @MaNguoiDung AND ndm.MaDanhMuc = d.MaDanhMuc
        WHERE (d.MaNguoiDung = @MaNguoiDung OR d.MaNguoiDung IS NULL)
          AND NOT (d.MaNguoiDung IS NULL AND EXISTS
          (
              SELECT 1 FROM dbo.DanhMuc caNhan
              WHERE caNhan.MaNguoiDung = @MaNguoiDung
                AND LOWER(LTRIM(RTRIM(caNhan.TenDanhMuc))) = LOWER(LTRIM(RTRIM(d.TenDanhMuc)))
          ))
    )
    SELECT
        COUNT(*) AS TongDanhMuc,
        COUNT(CASE WHEN TrangThai = 1 THEN 1 END) AS DangHoatDong,
        COUNT(CASE WHEN NhomDanhMuc = 'CO_DINH' THEN 1 END) AS DanhMucCoDinh,
        COUNT(CASE WHEN NhomDanhMuc = 'KHAC' THEN 1 END) AS DanhMucKhac
    FROM DanhMucHieuLuc;
END;
GO
