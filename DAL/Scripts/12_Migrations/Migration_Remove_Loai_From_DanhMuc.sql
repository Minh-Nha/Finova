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

-- 5. SP: sp_TaiKhoan_Insert
CREATE OR ALTER PROCEDURE dbo.sp_TaiKhoan_Insert
    @MaNguoiDung INT,
    @TenTaiKhoan NVARCHAR(100),
    @LoaiTaiKhoan NVARCHAR(50),
    @TenNganHang NVARCHAR(100) = NULL,
    @SoTaiKhoan VARCHAR(30) = NULL,
    @SoDu DECIMAL(18, 2) = 0,
    @LoaiTien VARCHAR(10) = 'VND',
    @TrangThai BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50001, N'Người dùng không tồn tại.', 1;
        RETURN;
    END

    IF @TenTaiKhoan IS NULL OR RTRIM(LTRIM(@TenTaiKhoan)) = ''
    BEGIN
        THROW 50002, N'Tên tài khoản không được để trống.', 1;
        RETURN;
    END

    IF @SoDu < 0
    BEGIN
        THROW 50003, N'Số dư ban đầu không được nhỏ hơn 0.', 1;
        RETURN;
    END

    IF @LoaiTaiKhoan IN (N'Tien mat', N'Tiền mặt')
    BEGIN
        SET @TenNganHang = NULL;
        SET @SoTaiKhoan = NULL;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO dbo.TaiKhoanTaiChinh
        (
            MaNguoiDung,
            TenTaiKhoan,
            LoaiTaiKhoan,
            TenNganHang,
            SoTaiKhoan,
            SoDu,
            LoaiTien,
            NgayTao,
            TrangThai
        )
        VALUES
        (
            @MaNguoiDung,
            LTRIM(RTRIM(@TenTaiKhoan)),
            @LoaiTaiKhoan,
            @TenNganHang,
            @SoTaiKhoan,
            @SoDu,
            ISNULL(@LoaiTien, 'VND'),
            GETDATE(),
            ISNULL(@TrangThai, 1)
        );

        DECLARE @NewMaTaiKhoan INT = SCOPE_IDENTITY();

        -- Nếu số dư ban đầu > 0, ghi nhận 1 giao dịch THU ban đầu
        IF @SoDu > 0
        BEGIN
            DECLARE @MaDanhMucThu INT = NULL;

            SELECT TOP 1 @MaDanhMucThu = MaDanhMuc
            FROM dbo.DanhMuc
            WHERE (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL)
              AND TenDanhMuc = N'Số dư ban đầu'
              AND TrangThai = 1
            ORDER BY CASE WHEN MaNguoiDung = @MaNguoiDung THEN 0 ELSE 1 END, MaDanhMuc ASC;

            IF @MaDanhMucThu IS NULL
            BEGIN
                INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai)
                VALUES (@MaNguoiDung, N'Số dư ban đầu', 'KHAC', 'so_du', 1);

                SET @MaDanhMucThu = SCOPE_IDENTITY();
            END

            INSERT INTO dbo.GiaoDich
            (
                MaNguoiDung,
                MaTaiKhoan,
                MaDanhMuc,
                SoTien,
                LoaiGiaoDich,
                NoiDung,
                NgayGiaoDich,
                Nguon,
                NgayTao,
                TrangThai
            )
            VALUES
            (
                @MaNguoiDung,
                @NewMaTaiKhoan,
                @MaDanhMucThu,
                @SoDu,
                'THU',
                N'Số dư ban đầu khi khởi tạo tài khoản ' + @TenTaiKhoan,
                GETDATE(),
                'NHAP_TAY',
                GETDATE(),
                1
            );
        END

        COMMIT TRANSACTION;

        SELECT 
            MaTaiKhoan,
            MaNguoiDung,
            TenTaiKhoan,
            LoaiTaiKhoan,
            TenNganHang,
            SoTaiKhoan,
            SoDu,
            LoaiTien,
            NgayTao,
            TrangThai
        FROM dbo.TaiKhoanTaiChinh
        WHERE MaTaiKhoan = @NewMaTaiKhoan;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;
GO

-- 6. SP: sp_TaiKhoan_NapTien
CREATE OR ALTER PROCEDURE dbo.sp_TaiKhoan_NapTien
    @MaNguoiDung INT,
    @MaTaiKhoan INT,
    @SoTien DECIMAL(18, 2),
    @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50010, N'Số tiền nạp phải lớn hơn 0.', 1;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50011, N'Tài khoản không tồn tại hoặc bạn không có quyền nạp tiền vào tài khoản này.', 1;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND TrangThai = 0)
    BEGIN
        THROW 50012, N'Tài khoản hiện đang bị khóa, không thể thực hiện giao dịch nạp tiền.', 1;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.TaiKhoanTaiChinh
        SET SoDu = SoDu + @SoTien
        WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;

        DECLARE @MaDanhMucThu INT = NULL;

        SELECT TOP 1 @MaDanhMucThu = MaDanhMuc
        FROM dbo.DanhMuc
        WHERE (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL)
          AND (TenDanhMuc LIKE N'%Nạp tiền%' OR TenDanhMuc LIKE N'%Nap tien%')
          AND TrangThai = 1
        ORDER BY CASE WHEN MaNguoiDung = @MaNguoiDung THEN 0 ELSE 1 END, MaDanhMuc ASC;

        IF @MaDanhMucThu IS NULL
        BEGIN
            INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai)
            VALUES (@MaNguoiDung, N'Nạp tiền', 'KHAC', 'so_du', 1);

            SET @MaDanhMucThu = SCOPE_IDENTITY();
        END

        INSERT INTO dbo.GiaoDich
        (
            MaNguoiDung,
            MaTaiKhoan,
            MaDanhMuc,
            SoTien,
            LoaiGiaoDich,
            NoiDung,
            NgayGiaoDich,
            Nguon,
            NgayTao,
            TrangThai
        )
        VALUES
        (
            @MaNguoiDung,
            @MaTaiKhoan,
            @MaDanhMucThu,
            @SoTien,
            'THU',
            ISNULL(@GhiChu, N'Nạp tiền vào tài khoản'),
            GETDATE(),
            'NHAP_TAY',
            GETDATE(),
            1
        );

        COMMIT TRANSACTION;

        SELECT 
            MaTaiKhoan,
            MaNguoiDung,
            TenTaiKhoan,
            LoaiTaiKhoan,
            TenNganHang,
            SoTaiKhoan,
            SoDu,
            LoaiTien,
            NgayTao,
            TrangThai
        FROM dbo.TaiKhoanTaiChinh
        WHERE MaTaiKhoan = @MaTaiKhoan;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;
GO

-- 7. SP: sp_TaiKhoan_RutTien
CREATE OR ALTER PROCEDURE dbo.sp_TaiKhoan_RutTien
    @MaNguoiDung INT,
    @MaTaiKhoan INT,
    @SoTien DECIMAL(18, 2),
    @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50013, N'Số tiền rút phải lớn hơn 0.', 1;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50014, N'Tài khoản không tồn tại hoặc bạn không có quyền rút tiền từ tài khoản này.', 1;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND TrangThai = 0)
    BEGIN
        THROW 50015, N'Tài khoản hiện đang bị khóa, không thể thực hiện giao dịch rút tiền.', 1;
        RETURN;
    END

    DECLARE @SoDuHienTai DECIMAL(18, 2);
    SELECT @SoDuHienTai = SoDu 
    FROM dbo.TaiKhoanTaiChinh 
    WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;

    IF @SoDuHienTai < @SoTien
    BEGIN
        THROW 50016, N'Số dư tài khoản không đủ.', 1;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.TaiKhoanTaiChinh
        SET SoDu = SoDu - @SoTien
        WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;

        DECLARE @MaDanhMucChi INT = NULL;

        SELECT TOP 1 @MaDanhMucChi = MaDanhMuc
        FROM dbo.DanhMuc
        WHERE (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL) AND TrangThai = 1
        ORDER BY CASE WHEN TenDanhMuc LIKE N'%Rút tiền%' OR TenDanhMuc LIKE N'%Rut tien%' THEN 1 ELSE 2 END, MaDanhMuc ASC;

        IF @MaDanhMucChi IS NULL
        BEGIN
            INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai)
            VALUES (@MaNguoiDung, N'Rút tiền', 'KHAC', 'RUT_TIEN', 1);

            SET @MaDanhMucChi = SCOPE_IDENTITY();
        END

        INSERT INTO dbo.GiaoDich
        (
            MaNguoiDung,
            MaTaiKhoan,
            MaDanhMuc,
            SoTien,
            LoaiGiaoDich,
            NoiDung,
            NgayGiaoDich,
            Nguon,
            NgayTao,
            TrangThai
        )
        VALUES
        (
            @MaNguoiDung,
            @MaTaiKhoan,
            @MaDanhMucChi,
            @SoTien,
            'CHI',
            ISNULL(@GhiChu, N'Rút tiền từ tài khoản'),
            GETDATE(),
            'NHAP_TAY',
            GETDATE(),
            1
        );

        COMMIT TRANSACTION;

        SELECT 
            MaTaiKhoan,
            MaNguoiDung,
            TenTaiKhoan,
            LoaiTaiKhoan,
            TenNganHang,
            SoTaiKhoan,
            SoDu,
            LoaiTien,
            NgayTao,
            TrangThai
        FROM dbo.TaiKhoanTaiChinh
        WHERE MaTaiKhoan = @MaTaiKhoan;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;
GO

PRINT N'>>> HOÀN TẤT TOÀN BỘ MIGRATION LOẠI BỎ CỘT Loai KHỎI dbo.DanhMuc VÀ CẬP NHẬT STORED PROCEDURES THÀNH CÔNG!';
GO
