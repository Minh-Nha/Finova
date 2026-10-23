-- =========================================================================================
-- FINOVA - SCRIPT CẬP NHẬT & SỬA LỖI MÃ HÓA TIẾNG VIỆT CHO TOÀN BỘ STORED PROCEDURES
-- Database: QuanLyTaiChinhAI
-- NGUYÊN TẮC:
--   1. Giữ nguyên 100% tên Stored Procedure, schema dbo.
--   2. Giữ nguyên 100% số lượng, tên gọi, thứ tự, kiểu dữ liệu, chiều (INPUT/OUTPUT) của tham số.
--   3. Giữ nguyên 100% logic nghiệp vụ, câu truy vấn SELECT/INSERT/UPDATE/DELETE, TRANSACTION.
--   4. Chỉ khôi phục chính xác các chuỗi ký tự tiếng Việt (RAISERROR, THROW, SELECT fallback string).
-- =========================================================================================

USE [QuanLyTaiChinhAI];
GO

-- =========================================================================================
-- PHẦN 1: MODULE NGÂN SÁCH (BUDGET) - CÁC STORE BỊ LỖI MÃ HÓA
-- =========================================================================================

-- 1.1. dbo.sp_NganSach_Insert (ƯU TIÊN HÀNG ĐẦU - SỬA LỖI TẠO NGÂN SÁCH TRÙNG)
CREATE OR ALTER PROCEDURE dbo.sp_NganSach_Insert
    @MaNguoiDung INT,
    @TenNganSach NVARCHAR(100),
    @MaDanhMuc INT,
    @NgayBatDau DATE,
    @NgayKetThuc DATE,
    @HanMuc DECIMAL(18,2),
    @NewMaNganSach INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Kiểm tra người dùng
    IF @MaNguoiDung <= 0 OR NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
    BEGIN
        RAISERROR(N'Người dùng không hợp lệ hoặc không tồn tại.', 16, 1);
        RETURN;
    END

    -- 2. Kiểm tra tên ngân sách
    IF @TenNganSach IS NULL OR LTRIM(RTRIM(@TenNganSach)) = ''
    BEGIN
        RAISERROR(N'Tên ngân sách không được để trống.', 16, 1);
        RETURN;
    END

    SET @TenNganSach = LTRIM(RTRIM(@TenNganSach));

    -- 3. Kiểm tra hạn mức
    IF @HanMuc <= 0
    BEGIN
        RAISERROR(N'Hạn mức ngân sách phải lớn hơn 0.', 16, 1);
        RETURN;
    END

    -- 4. Kiểm tra ngày
    IF @NgayBatDau > @NgayKetThuc
    BEGIN
        RAISERROR(N'Ngày bắt đầu không được sau ngày kết thúc.', 16, 1);
        RETURN;
    END

    -- 5. Kiểm tra danh mục hợp lệ (phải là danh mục CHI và còn hoạt động)
    IF @MaDanhMuc <= 0 OR NOT EXISTS (
        SELECT 1 FROM dbo.DanhMuc 
        WHERE MaDanhMuc = @MaDanhMuc 
          AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL)
          AND Loai = 'CHI'
          AND TrangThai = 1
    )
    BEGIN
        RAISERROR(N'Danh mục chi tiêu không tồn tại, đã bị vô hiệu hóa hoặc không thuộc loại chi tiêu.', 16, 1);
        RETURN;
    END

    -- 6. Thực hiện thêm mới an toàn bằng TRANSACTION và kiểm tra trùng lặp với UPDLOCK/HOLDLOCK chống Race Condition
    BEGIN TRY
        BEGIN TRANSACTION;

        IF EXISTS (
            SELECT 1 
            FROM dbo.NganSach n WITH (UPDLOCK, HOLDLOCK)
            JOIN dbo.ChiTietNganSach c ON n.MaNganSach = c.MaNganSach
            WHERE n.MaNguoiDung = @MaNguoiDung
              AND c.MaDanhMuc = @MaDanhMuc
              AND n.TrangThai = 1
              AND n.NgayBatDau <= @NgayKetThuc
              AND n.NgayKetThuc >= @NgayBatDau
        )
        BEGIN
            RAISERROR(N'Đã tồn tại ngân sách cho danh mục này trong khoảng thời gian trùng lặp.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        INSERT INTO dbo.NganSach (
            MaNguoiDung,
            TenNganSach,
            NgayBatDau,
            NgayKetThuc,
            TongNganSach,
            NgayTao,
            TrangThai
        )
        VALUES (
            @MaNguoiDung,
            @TenNganSach,
            @NgayBatDau,
            @NgayKetThuc,
            @HanMuc,
            GETDATE(),
            1
        );

        SET @NewMaNganSach = SCOPE_IDENTITY();

        INSERT INTO dbo.ChiTietNganSach (
            MaNganSach,
            MaDanhMuc,
            HanMuc
        )
        VALUES (
            @NewMaNganSach,
            @MaDanhMuc,
            @HanMuc
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- 1.2. dbo.sp_NganSach_Update
CREATE OR ALTER PROCEDURE dbo.sp_NganSach_Update
    @MaNganSach INT,
    @MaNguoiDung INT,
    @TenNganSach NVARCHAR(100),
    @MaDanhMuc INT,
    @NgayBatDau DATE,
    @NgayKetThuc DATE,
    @HanMuc DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Kiểm tra ngân sách tồn tại và thuộc quyền sở hữu của user
    IF NOT EXISTS (
        SELECT 1 FROM dbo.NganSach 
        WHERE MaNganSach = @MaNganSach AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1
    )
    BEGIN
        RAISERROR(N'Ngân sách không tồn tại hoặc bạn không có quyền chỉnh sửa.', 16, 1);
        RETURN;
    END

    -- 2. Kiểm tra tên ngân sách
    IF @TenNganSach IS NULL OR LTRIM(RTRIM(@TenNganSach)) = ''
    BEGIN
        RAISERROR(N'Tên ngân sách không được để trống.', 16, 1);
        RETURN;
    END

    SET @TenNganSach = LTRIM(RTRIM(@TenNganSach));

    -- 3. Kiểm tra hạn mức
    IF @HanMuc <= 0
    BEGIN
        RAISERROR(N'Hạn mức ngân sách phải lớn hơn 0.', 16, 1);
        RETURN;
    END

    -- 4. Kiểm tra ngày hợp lệ
    IF @NgayBatDau > @NgayKetThuc
    BEGIN
        RAISERROR(N'Ngày bắt đầu không được sau ngày kết thúc.', 16, 1);
        RETURN;
    END

    -- 5. Kiểm tra danh mục hợp lệ (phải là danh mục CHI và còn hoạt động)
    IF @MaDanhMuc <= 0 OR NOT EXISTS (
        SELECT 1 FROM dbo.DanhMuc 
        WHERE MaDanhMuc = @MaDanhMuc 
          AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL)
          AND Loai = 'CHI'
          AND TrangThai = 1
    )
    BEGIN
        RAISERROR(N'Danh mục chi tiêu không tồn tại, đã bị vô hiệu hóa hoặc không thuộc loại chi tiêu.', 16, 1);
        RETURN;
    END

    -- 6. Thực hiện cập nhật an toàn bằng TRANSACTION và kiểm tra trùng lặp với UPDLOCK/HOLDLOCK
    BEGIN TRY
        BEGIN TRANSACTION;

        IF EXISTS (
            SELECT 1 
            FROM dbo.NganSach n WITH (UPDLOCK, HOLDLOCK)
            JOIN dbo.ChiTietNganSach c ON n.MaNganSach = c.MaNganSach
            WHERE n.MaNguoiDung = @MaNguoiDung
              AND n.MaNganSach <> @MaNganSach
              AND c.MaDanhMuc = @MaDanhMuc
              AND n.TrangThai = 1
              AND n.NgayBatDau <= @NgayKetThuc
              AND n.NgayKetThuc >= @NgayBatDau
        )
        BEGIN
            RAISERROR(N'Đã tồn tại ngân sách khác cho danh mục này trong khoảng thời gian trùng lặp.', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        UPDATE dbo.NganSach
        SET TenNganSach = @TenNganSach,
            NgayBatDau = @NgayBatDau,
            NgayKetThuc = @NgayKetThuc,
            TongNganSach = @HanMuc
        WHERE MaNganSach = @MaNganSach AND MaNguoiDung = @MaNguoiDung;

        IF EXISTS (SELECT 1 FROM dbo.ChiTietNganSach WHERE MaNganSach = @MaNganSach)
        BEGIN
            UPDATE dbo.ChiTietNganSach
            SET MaDanhMuc = @MaDanhMuc,
                HanMuc = @HanMuc
            WHERE MaNganSach = @MaNganSach;
        END
        ELSE
        BEGIN
            INSERT INTO dbo.ChiTietNganSach (MaNganSach, MaDanhMuc, HanMuc)
            VALUES (@MaNganSach, @MaDanhMuc, @HanMuc);
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- 1.3. dbo.sp_NganSach_Delete
CREATE OR ALTER PROCEDURE dbo.sp_NganSach_Delete
    @MaNganSach INT,
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM dbo.NganSach 
        WHERE MaNganSach = @MaNganSach AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1
    )
    BEGIN
        RAISERROR(N'Ngân sách không tồn tại hoặc bạn không có quyền xóa.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM dbo.ChiTietNganSach
        WHERE MaNganSach = @MaNganSach;

        DELETE FROM dbo.NganSach
        WHERE MaNganSach = @MaNganSach AND MaNguoiDung = @MaNguoiDung;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- =========================================================================================
-- PHẦN 2: MODULE DANH MỤC (DANH MUC) - CÁC STORE BỊ LỖI MÃ HÓA
-- =========================================================================================

-- 2.1. dbo.sp_DanhMuc_Delete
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

    DELETE FROM dbo.DanhMuc
    WHERE MaDanhMuc = @MaDanhMuc AND MaNguoiDung = @MaNguoiDung;
END;
GO

-- 2.2. dbo.sp_DanhMuc_ToggleStatus
CREATE OR ALTER PROCEDURE dbo.sp_DanhMuc_ToggleStatus
    @MaDanhMuc INT,
    @MaNguoiDung INT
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

    IF @OwnerId IS NOT NULL AND @OwnerId <> @MaNguoiDung
    BEGIN
        RAISERROR(N'Bạn không có quyền thay đổi trạng thái danh mục này.', 16, 1);
        RETURN;
    END

    UPDATE dbo.DanhMuc
    SET TrangThai = CASE WHEN @CurrentStatus = 1 THEN 0 ELSE 1 END
    WHERE MaDanhMuc = @MaDanhMuc;
END;
GO

-- 2.3. dbo.sp_DanhMuc_Update
CREATE OR ALTER PROCEDURE dbo.sp_DanhMuc_Update
    @MaDanhMuc INT,
    @MaNguoiDung INT,
    @TenDanhMuc NVARCHAR(100),
    @Loai VARCHAR(20),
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

    IF @Loai NOT IN ('THU', 'CHI')
    BEGIN
        RAISERROR(N'Loại giao dịch phải là THU hoặc CHI.', 16, 1);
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
          AND LOWER(TenDanhMuc) = LOWER(@TenDanhMuc)
          AND Loai = @Loai
          AND MaDanhMuc <> @MaDanhMuc
    )
    BEGIN
        RAISERROR(N'Danh mục này đã tồn tại.', 16, 1);
        RETURN;
    END

    UPDATE dbo.DanhMuc
    SET TenDanhMuc = @TenDanhMuc,
        Loai = @Loai,
        NhomDanhMuc = @NhomDanhMuc,
        BieuTuong = @BieuTuong,
        TrangThai = ISNULL(@TrangThai, TrangThai)
    WHERE MaDanhMuc = @MaDanhMuc AND MaNguoiDung = @MaNguoiDung;
END;
GO

-- =========================================================================================
-- PHẦN 3: MODULE GIAO DỊCH (GIAO DICH) - CÁC STORE BỊ LỖI MÃ HÓA
-- =========================================================================================

-- 3.1. dbo.sp_GiaoDich_GetById
CREATE OR ALTER PROCEDURE dbo.sp_GiaoDich_GetById
    @MaNguoiDung INT,
    @MaGiaoDich BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        g.MaGiaoDich,
        g.MaNguoiDung,
        g.MaTaiKhoan,
        g.MaDanhMuc,
        g.SoTien,
        g.LoaiGiaoDich,
        g.NoiDung,
        g.NgayGiaoDich,
        g.Nguon,
        g.NgayTao,
        g.NgayCapNhat,
        g.TrangThai,
        ISNULL(d.TenDanhMuc, N'Chung') AS TenDanhMuc,
        ISNULL(d.BieuTuong, CASE WHEN g.LoaiGiaoDich = 'THU' THEN N'💰' ELSE N'💸' END) AS BieuTuongDanhMuc,
        ISNULL(t.TenTaiKhoan, N'Tài khoản') AS TenTaiKhoan
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    LEFT JOIN dbo.TaiKhoanTaiChinh t ON g.MaTaiKhoan = t.MaTaiKhoan
    WHERE g.MaGiaoDich = @MaGiaoDich AND g.MaNguoiDung = @MaNguoiDung;
END;
GO

-- 3.2. dbo.sp_GiaoDich_Insert
CREATE OR ALTER PROCEDURE dbo.sp_GiaoDich_Insert
    @MaNguoiDung INT,
    @MaTaiKhoan INT,
    @MaDanhMuc INT,
    @SoTien DECIMAL(18, 2),
    @LoaiGiaoDich VARCHAR(20),
    @NoiDung NVARCHAR(255) = NULL,
    @NgayGiaoDich DATETIME = NULL,
    @Nguon VARCHAR(20) = 'NHAP_TAY'
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra người dùng tồn tại
    IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50001, N'Người dùng không tồn tại.', 1;
        RETURN;
    END

    -- Kiểm tra tài khoản thuộc người dùng và đang hoạt động
    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
    BEGIN
        THROW 50002, N'Tài khoản tài chính không hợp lệ hoặc đã bị khóa.', 1;
        RETURN;
    END

    -- Kiểm tra danh mục
    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaDanhMuc = @MaDanhMuc AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL) AND TrangThai = 1)
    BEGIN
        THROW 50003, N'Danh mục không tồn tại hoặc không hợp lệ.', 1;
        RETURN;
    END

    -- Kiểm tra số tiền
    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50004, N'Số tiền giao dịch phải lớn hơn 0.', 1;
        RETURN;
    END

    -- Kiểm tra loại giao dịch
    IF @LoaiGiaoDich NOT IN ('THU', 'CHI')
    BEGIN
        THROW 50005, N'Loại giao dịch không hợp lệ (chỉ chấp nhận THU hoặc CHI).', 1;
        RETURN;
    END

    IF @NgayGiaoDich IS NULL SET @NgayGiaoDich = GETDATE();
    IF @Nguon IS NULL OR @Nguon NOT IN ('API', 'NHAP_TAY', 'DINH_KY') SET @Nguon = 'NHAP_TAY';

    BEGIN TRY
        BEGIN TRANSACTION;

        -- 1. Thêm bản ghi GiaoDich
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
            @MaDanhMuc,
            @SoTien,
            @LoaiGiaoDich,
            @NoiDung,
            @NgayGiaoDich,
            @Nguon,
            GETDATE(),
            1
        );

        DECLARE @NewMaGiaoDich BIGINT = SCOPE_IDENTITY();

        -- 2. Cập nhật số dư tài khoản
        IF @LoaiGiaoDich = 'THU'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu + @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END
        ELSE IF @LoaiGiaoDich = 'CHI'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu - @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END

        COMMIT TRANSACTION;

        -- Trả về giao dịch vừa tạo
        EXEC dbo.sp_GiaoDich_GetById @MaNguoiDung = @MaNguoiDung, @MaGiaoDich = @NewMaGiaoDich;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- 3.3. dbo.sp_GiaoDich_Update
CREATE OR ALTER PROCEDURE dbo.sp_GiaoDich_Update
    @MaNguoiDung INT,
    @MaGiaoDich BIGINT,
    @MaTaiKhoan INT,
    @MaDanhMuc INT,
    @SoTien DECIMAL(18, 2),
    @LoaiGiaoDich VARCHAR(20),
    @NoiDung NVARCHAR(255) = NULL,
    @NgayGiaoDich DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra giao dịch tồn tại và thuộc về user
    DECLARE @OldMaTaiKhoan INT;
    DECLARE @OldSoTien DECIMAL(18, 2);
    DECLARE @OldLoai VARCHAR(20);

    SELECT 
        @OldMaTaiKhoan = MaTaiKhoan,
        @OldSoTien = SoTien,
        @OldLoai = LoaiGiaoDich
    FROM dbo.GiaoDich
    WHERE MaGiaoDich = @MaGiaoDich AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1;

    IF @OldMaTaiKhoan IS NULL
    BEGIN
        THROW 50006, N'Giao dịch không tồn tại hoặc bạn không có quyền chỉnh sửa.', 1;
        RETURN;
    END

    -- Kiểm tra tài khoản mới
    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
    BEGIN
        THROW 50007, N'Tài khoản tài chính không hợp lệ.', 1;
        RETURN;
    END

    -- Kiểm tra danh mục mới
    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaDanhMuc = @MaDanhMuc AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL) AND TrangThai = 1)
    BEGIN
        THROW 50008, N'Danh mục không hợp lệ.', 1;
        RETURN;
    END

    -- Kiểm tra số tiền
    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50009, N'Số tiền giao dịch phải lớn hơn 0.', 1;
        RETURN;
    END

    -- Kiểm tra loại
    IF @LoaiGiaoDich NOT IN ('THU', 'CHI')
    BEGIN
        THROW 50010, N'Loại giao dịch không hợp lệ.', 1;
        RETURN;
    END

    IF @NgayGiaoDich IS NULL SET @NgayGiaoDich = GETDATE();

    BEGIN TRY
        BEGIN TRANSACTION;

        -- 1. Hoàn tác tác động của giao dịch cũ lên tài khoản cũ
        IF @OldLoai = 'THU'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu - @OldSoTien
            WHERE MaTaiKhoan = @OldMaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END
        ELSE IF @OldLoai = 'CHI'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu + @OldSoTien
            WHERE MaTaiKhoan = @OldMaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END

        -- 2. Cập nhật bản ghi GiaoDich
        UPDATE dbo.GiaoDich
        SET 
            MaTaiKhoan = @MaTaiKhoan,
            MaDanhMuc = @MaDanhMuc,
            SoTien = @SoTien,
            LoaiGiaoDich = @LoaiGiaoDich,
            NoiDung = @NoiDung,
            NgayGiaoDich = @NgayGiaoDich,
            NgayCapNhat = GETDATE()
        WHERE MaGiaoDich = @MaGiaoDich AND MaNguoiDung = @MaNguoiDung;

        -- 3. Áp dụng tác động mới lên tài khoản mới
        IF @LoaiGiaoDich = 'THU'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu + @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END
        ELSE IF @LoaiGiaoDich = 'CHI'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu - @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END

        COMMIT TRANSACTION;

        -- Trả về giao dịch sau khi cập nhật
        EXEC dbo.sp_GiaoDich_GetById @MaNguoiDung = @MaNguoiDung, @MaGiaoDich = @MaGiaoDich;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- 3.4. dbo.sp_GiaoDich_Delete
CREATE OR ALTER PROCEDURE dbo.sp_GiaoDich_Delete
    @MaNguoiDung INT,
    @MaGiaoDich BIGINT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaTaiKhoan INT;
    DECLARE @SoTien DECIMAL(18, 2);
    DECLARE @LoaiGiaoDich VARCHAR(20);

    SELECT 
        @MaTaiKhoan = MaTaiKhoan,
        @SoTien = SoTien,
        @LoaiGiaoDich = LoaiGiaoDich
    FROM dbo.GiaoDich
    WHERE MaGiaoDich = @MaGiaoDich AND MaNguoiDung = @MaNguoiDung;

    IF @MaTaiKhoan IS NULL
    BEGIN
        THROW 50011, N'Giao dịch không tồn tại hoặc bạn không có quyền xóa.', 1;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        -- 1. Hoàn tác số dư
        IF @LoaiGiaoDich = 'THU'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu - @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END
        ELSE IF @LoaiGiaoDich = 'CHI'
        BEGIN
            UPDATE dbo.TaiKhoanTaiChinh
            SET SoDu = SoDu + @SoTien
            WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
        END

        -- 2. Đổi trạng thái sang HỦY (TrangThai = 0), không xóa hẳn khỏi cơ sở dữ liệu
        UPDATE dbo.GiaoDich
        SET TrangThai = 0,
            NgayCapNhat = GETDATE()
        WHERE MaGiaoDich = @MaGiaoDich AND MaNguoiDung = @MaNguoiDung;

        COMMIT TRANSACTION;

        SELECT 1 AS Success;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- =========================================================================================
-- PHẦN 4: MODULE ĐỊNH KỲ (DINH KY) - CÁC STORE BỊ LỖI MÃ HÓA
-- =========================================================================================

-- 4.1. dbo.sp_DinhKy_Insert
CREATE OR ALTER PROCEDURE dbo.sp_DinhKy_Insert
    @MaNguoiDung INT,
    @MaTaiKhoan INT,
    @TaiKhoanDich INT = NULL,
    @MaDanhMuc INT = NULL,
    @TenGiaoDich NVARCHAR(100),
    @SoTien DECIMAL(18, 2),
    @Loai VARCHAR(20),
    @TanSuat VARCHAR(30),
    @NgayBatDau DATE,
    @NgayTiepTheo DATE,
    @NgayKetThuc DATE = NULL,
    @TongSoLanLap INT = NULL,
    @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @MaNguoiDung IS NULL OR @MaNguoiDung <= 0 OR NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50101, N'Người dùng không tồn tại hoặc không hợp lệ.', 1;
    END

    IF @TenGiaoDich IS NULL OR LTRIM(RTRIM(@TenGiaoDich)) = ''
    BEGIN
        THROW 50102, N'Tên lịch định kỳ không được để trống.', 1;
    END

    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50103, N'Số tiền định kỳ phải lớn hơn 0.', 1;
    END

    IF @Loai NOT IN ('THU', 'CHI', 'CHUYEN_TIEN')
    BEGIN
        THROW 50104, N'Loại giao dịch không hợp lệ (THU, CHI, hoặc CHUYEN_TIEN).', 1;
    END

    IF @TanSuat NOT IN ('HANG_NGAY', 'HANG_TUAN', 'HANG_THANG', 'HANG_NAM')
    BEGIN
        THROW 50105, N'Tần suất lặp lại không hợp lệ.', 1;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
    BEGIN
        THROW 50106, N'Tài khoản thanh toán không tồn tại hoặc không thuộc người dùng.', 1;
    END

    IF @Loai = 'CHUYEN_TIEN'
    BEGIN
        IF @TaiKhoanDich IS NULL OR @TaiKhoanDich <= 0
        BEGIN
            THROW 50107, N'Vui lòng chọn tài khoản nhận tiền.', 1;
        END

        IF @TaiKhoanDich = @MaTaiKhoan
        BEGIN
            THROW 50108, N'Tài khoản nguồn và tài khoản nhận không được trùng nhau.', 1;
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @TaiKhoanDich AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
        BEGIN
            THROW 50109, N'Tài khoản nhận tiền không hợp lệ hoặc đã bị khóa.', 1;
        END
    END
    ELSE
    BEGIN
        IF @MaDanhMuc IS NULL OR @MaDanhMuc <= 0 OR NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaDanhMuc = @MaDanhMuc AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL) AND TrangThai = 1)
        BEGIN
            THROW 50110, N'Danh mục được chọn không hợp lệ.', 1;
        END
    END

    IF @NgayBatDau IS NULL
        SET @NgayBatDau = CAST(GETDATE() AS DATE);

    IF @NgayTiepTheo IS NULL
        SET @NgayTiepTheo = @NgayBatDau;

    IF @NgayKetThuc IS NOT NULL AND @NgayKetThuc < @NgayBatDau
    BEGIN
        THROW 50111, N'Ngày kết thúc không được sớm hơn ngày bắt đầu.', 1;
    END

    INSERT INTO dbo.GiaoDichDinhKy
    (
        MaNguoiDung,
        MaTaiKhoan,
        TaiKhoanDich,
        MaDanhMuc,
        TenGiaoDich,
        SoTien,
        Loai,
        TanSuat,
        NgayBatDau,
        NgayTiepTheo,
        NgayKetThuc,
        TongSoLanLap,
        SoLanDaThucHien,
        GhiChu,
        TrangThaiText,
        TrangThai
    )
    VALUES
    (
        @MaNguoiDung,
        @MaTaiKhoan,
        CASE WHEN @Loai = 'CHUYEN_TIEN' THEN @TaiKhoanDich ELSE NULL END,
        CASE WHEN @Loai = 'CHUYEN_TIEN' THEN NULL ELSE @MaDanhMuc END,
        LTRIM(RTRIM(@TenGiaoDich)),
        @SoTien,
        @Loai,
        @TanSuat,
        @NgayBatDau,
        @NgayTiepTheo,
        @NgayKetThuc,
        @TongSoLanLap,
        0,
        @GhiChu,
        'HOAT_DONG',
        1
    );

    DECLARE @NewMaDinhKy INT = SCOPE_IDENTITY();
    EXEC dbo.sp_DinhKy_GetById @MaNguoiDung = @MaNguoiDung, @MaDinhKy = @NewMaDinhKy;
END;
GO

-- 4.2. dbo.sp_DinhKy_Update
CREATE OR ALTER PROCEDURE dbo.sp_DinhKy_Update
    @MaNguoiDung INT,
    @MaDinhKy INT,
    @TenGiaoDich NVARCHAR(100),
    @Loai VARCHAR(20),
    @SoTien DECIMAL(18, 2),
    @MaTaiKhoan INT,
    @TaiKhoanDich INT = NULL,
    @MaDanhMuc INT = NULL,
    @TanSuat VARCHAR(30),
    @NgayBatDau DATE,
    @NgayTiepTheo DATE,
    @NgayKetThuc DATE = NULL,
    @TongSoLanLap INT = NULL,
    @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.GiaoDichDinhKy WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
    BEGIN
        THROW 50120, N'Lịch định kỳ không tồn tại hoặc bạn không có quyền chỉnh sửa.', 1;
    END

    IF @TenGiaoDich IS NULL OR LTRIM(RTRIM(@TenGiaoDich)) = ''
    BEGIN
        THROW 50102, N'Tên lịch định kỳ không được để trống.', 1;
    END

    IF @SoTien IS NULL OR @SoTien <= 0
    BEGIN
        THROW 50103, N'Số tiền định kỳ phải lớn hơn 0.', 1;
    END

    IF @Loai NOT IN ('THU', 'CHI', 'CHUYEN_TIEN')
    BEGIN
        THROW 50104, N'Loại giao dịch không hợp lệ.', 1;
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
    BEGIN
        THROW 50106, N'Tài khoản nguồn không hợp lệ.', 1;
    END

    IF @Loai = 'CHUYEN_TIEN'
    BEGIN
        IF @TaiKhoanDich IS NULL OR @TaiKhoanDich = @MaTaiKhoan
        BEGIN
            THROW 50108, N'Tài khoản nhận tiền không được trùng tài khoản nguồn.', 1;
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @TaiKhoanDich AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
        BEGIN
            THROW 50109, N'Tài khoản nhận tiền không hợp lệ.', 1;
        END
    END

    IF @NgayKetThuc IS NOT NULL AND @NgayKetThuc < @NgayBatDau
    BEGIN
        THROW 50111, N'Ngày kết thúc không được trước ngày bắt đầu.', 1;
    END

    UPDATE dbo.GiaoDichDinhKy
    SET
        TenGiaoDich = LTRIM(RTRIM(@TenGiaoDich)),
        Loai = @Loai,
        SoTien = @SoTien,
        MaTaiKhoan = @MaTaiKhoan,
        TaiKhoanDich = CASE WHEN @Loai = 'CHUYEN_TIEN' THEN @TaiKhoanDich ELSE NULL END,
        MaDanhMuc = CASE WHEN @Loai = 'CHUYEN_TIEN' THEN NULL ELSE @MaDanhMuc END,
        TanSuat = @TanSuat,
        NgayBatDau = @NgayBatDau,
        NgayTiepTheo = @NgayTiepTheo,
        NgayKetThuc = @NgayKetThuc,
        TongSoLanLap = @TongSoLanLap,
        GhiChu = @GhiChu
    WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung;

    EXEC dbo.sp_DinhKy_GetById @MaNguoiDung = @MaNguoiDung, @MaDinhKy = @MaDinhKy;
END;
GO

-- 4.3. dbo.sp_DinhKy_CapNhatTrangThai
CREATE OR ALTER PROCEDURE dbo.sp_DinhKy_CapNhatTrangThai
    @MaNguoiDung INT,
    @MaDinhKy INT,
    @TrangThaiText VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.GiaoDichDinhKy WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
    BEGIN
        THROW 50130, N'Lịch định kỳ không tồn tại hoặc không thuộc người dùng.', 1;
    END

    IF @TrangThaiText NOT IN ('HOAT_DONG', 'TAM_DUNG', 'DA_KET_THUC')
    BEGIN
        THROW 50131, N'Trạng thái không hợp lệ.', 1;
    END

    UPDATE dbo.GiaoDichDinhKy
    SET TrangThaiText = @TrangThaiText
    WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung;

    SELECT 1 AS Success;
END;
GO

-- 4.4. dbo.sp_DinhKy_Delete
CREATE OR ALTER PROCEDURE dbo.sp_DinhKy_Delete
    @MaNguoiDung INT,
    @MaDinhKy INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.GiaoDichDinhKy WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
    BEGIN
        THROW 50140, N'Lịch định kỳ không tồn tại hoặc đã bị xóa.', 1;
    END

    UPDATE dbo.GiaoDichDinhKy
    SET TrangThai = 0,
        TrangThaiText = 'DA_KET_THUC'
    WHERE MaDinhKy = @MaDinhKy AND MaNguoiDung = @MaNguoiDung;

    SELECT 1 AS Success;
END;
GO

-- 4.5. dbo.sp_DinhKy_ThucThiLich
CREATE OR ALTER PROCEDURE dbo.sp_DinhKy_ThucThiLich
    @MaNguoiDung INT,
    @MaDinhKy INT,
    @KyThucHien DATE = NULL,
    @MaLichSuOutput BIGINT OUTPUT,
    @TrangThaiKetQua VARCHAR(30) OUTPUT,
    @ThongBaoKetQua NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Loai VARCHAR(20), @SoTien DECIMAL(18,2), @MaTaiKhoan INT, @TaiKhoanDich INT, @MaDanhMuc INT;
    DECLARE @TenGiaoDich NVARCHAR(100), @TanSuat VARCHAR(30), @NgayTiepTheo DATE, @NgayKetThuc DATE;
    DECLARE @SoLanDaThucHien INT, @TongSoLanLap INT, @TrangThaiText VARCHAR(20);

    SELECT 
        @Loai = g.Loai,
        @SoTien = g.SoTien,
        @MaTaiKhoan = g.MaTaiKhoan,
        @TaiKhoanDich = g.TaiKhoanDich,
        @MaDanhMuc = g.MaDanhMuc,
        @TenGiaoDich = g.TenGiaoDich,
        @TanSuat = g.TanSuat,
        @NgayTiepTheo = g.NgayTiepTheo,
        @NgayKetThuc = g.NgayKetThuc,
        @SoLanDaThucHien = g.SoLanDaThucHien,
        @TongSoLanLap = g.TongSoLanLap,
        @TrangThaiText = g.TrangThaiText
    FROM dbo.GiaoDichDinhKy g
    WHERE g.MaDinhKy = @MaDinhKy AND g.MaNguoiDung = @MaNguoiDung;

    IF @Loai IS NULL
    BEGIN
        SET @TrangThaiKetQua = 'THAT_BAI';
        SET @ThongBaoKetQua = N'Lịch định kỳ không tồn tại hoặc không thuộc người dùng.';
        RETURN;
    END

    IF @TrangThaiText <> 'HOAT_DONG'
    BEGIN
        SET @TrangThaiKetQua = 'THAT_BAI';
        SET @ThongBaoKetQua = N'Lịch định kỳ đang ở trạng thái ' + @TrangThaiText + N', không thể thực thi.';
        RETURN;
    END

    IF @KyThucHien IS NULL
        SET @KyThucHien = @NgayTiepTheo;

    IF EXISTS (
        SELECT 1 FROM dbo.LichSuThucHienDinhKy 
        WHERE MaDinhKy = @MaDinhKy AND KyThucHien = @KyThucHien AND TrangThai = 'THANH_CONG'
    )
    BEGIN
        SET @TrangThaiKetQua = 'DA_THUC_HIEN';
        SET @ThongBaoKetQua = N'Kỳ ' + CONVERT(VARCHAR(10), @KyThucHien, 103) + N' của lịch này đã được thực thi thành công trước đó.';
        RETURN;
    END

    DECLARE @SoDuHienTai DECIMAL(18,2) = 0;
    SELECT @SoDuHienTai = SoDu FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan;

    IF (@Loai = 'CHI' OR @Loai = 'CHUYEN_TIEN') AND (@SoDuHienTai < @SoTien)
    BEGIN
        INSERT INTO dbo.LichSuThucHienDinhKy (MaDinhKy, NgayThucHien, KyThucHien, SoTien, TrangThai, GhiChuLoi)
        VALUES (@MaDinhKy, GETDATE(), @KyThucHien, @SoTien, 'THAT_BAI', 
                N'Số dư không đủ. Cần: ' + FORMAT(@SoTien, 'N0') + N' đ, Hiện có: ' + FORMAT(@SoDuHienTai, 'N0') + N' đ');

        SET @MaLichSuOutput = SCOPE_IDENTITY();
        SET @TrangThaiKetQua = 'THAT_BAI';
        SET @ThongBaoKetQua = N'Tài khoản nguồn không đủ số dư để thực hiện giao dịch (Thiếu ' + FORMAT(@SoTien - @SoDuHienTai, 'N0') + N' đ).';
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @MaGiaoDichMoi BIGINT = NULL;
        DECLARE @MaChuyenTienMoi BIGINT = NULL;

        IF @Loai = 'CHI' OR @Loai = 'THU'
        BEGIN
            INSERT INTO dbo.GiaoDich
            (
                MaNguoiDung,
                MaTaiKhoan,
                MaDanhMuc,
                SoTien,
                LoaiGiaoDich,
                NgayGiaoDich,
                NoiDung,
                Nguon,
                NgayTao,
                TrangThai
            )
            VALUES
            (
                @MaNguoiDung,
                @MaTaiKhoan,
                @MaDanhMuc,
                @SoTien,
                @Loai,
                CAST(@KyThucHien AS DATETIME),
                @TenGiaoDich + N' (Tự động định kỳ)',
                'DINH_KY',
                GETDATE(),
                1
            );

            SET @MaGiaoDichMoi = SCOPE_IDENTITY();

            IF @Loai = 'CHI'
            BEGIN
                UPDATE dbo.TaiKhoanTaiChinh
                SET SoDu = SoDu - @SoTien
                WHERE MaTaiKhoan = @MaTaiKhoan;
            END
            ELSE
            BEGIN
                UPDATE dbo.TaiKhoanTaiChinh
                SET SoDu = SoDu + @SoTien
                WHERE MaTaiKhoan = @MaTaiKhoan;
            END
        END
        ELSE IF @Loai = 'CHUYEN_TIEN'
        BEGIN
            INSERT INTO dbo.ChuyenTien
            (
                MaNguoiDung,
                TaiKhoanNguon,
                TaiKhoanDich,
                SoTien,
                NgayChuyen,
                NoiDung,
                NgayTao
            )
            VALUES
            (
                @MaNguoiDung,
                @MaTaiKhoan,
                @TaiKhoanDich,
                @SoTien,
                CAST(@KyThucHien AS DATETIME),
                @TenGiaoDich + N' (Chuyển tiền tự động)',
                GETDATE()
            );

            SET @MaChuyenTienMoi = SCOPE_IDENTITY();

            UPDATE dbo.TaiKhoanTaiChinh SET SoDu = SoDu - @SoTien WHERE MaTaiKhoan = @MaTaiKhoan;
            UPDATE dbo.TaiKhoanTaiChinh SET SoDu = SoDu + @SoTien WHERE MaTaiKhoan = @TaiKhoanDich;
        END

        DECLARE @NgayKeTiep DATE = @NgayTiepTheo;
        IF @TanSuat = 'HANG_NGAY'
            SET @NgayKeTiep = DATEADD(DAY, 1, @NgayTiepTheo);
        ELSE IF @TanSuat = 'HANG_TUAN'
            SET @NgayKeTiep = DATEADD(WEEK, 1, @NgayTiepTheo);
        ELSE IF @TanSuat = 'HANG_THANG'
            SET @NgayKeTiep = DATEADD(MONTH, 1, @NgayTiepTheo);
        ELSE IF @TanSuat = 'HANG_NAM'
            SET @NgayKeTiep = DATEADD(YEAR, 1, @NgayTiepTheo);

        DECLARE @MoiSoLanThucHien INT = @SoLanDaThucHien + 1;
        DECLARE @MoiTrangThaiText VARCHAR(20) = 'HOAT_DONG';

        IF (@TongSoLanLap IS NOT NULL AND @MoiSoLanThucHien >= @TongSoLanLap)
           OR (@NgayKetThuc IS NOT NULL AND @NgayKeTiep > @NgayKetThuc)
        BEGIN
            SET @MoiTrangThaiText = 'DA_KET_THUC';
        END

        UPDATE dbo.GiaoDichDinhKy
        SET
            SoLanDaThucHien = @MoiSoLanThucHien,
            NgayTiepTheo = @NgayKeTiep,
            TrangThaiText = @MoiTrangThaiText
        WHERE MaDinhKy = @MaDinhKy;

        INSERT INTO dbo.LichSuThucHienDinhKy
        (
            MaDinhKy,
            NgayThucHien,
            KyThucHien,
            SoTien,
            TrangThai,
            MaGiaoDich,
            MaChuyenTien,
            GhiChuLoi
        )
        VALUES
        (
            @MaDinhKy,
            GETDATE(),
            @KyThucHien,
            @SoTien,
            'THANH_CONG',
            @MaGiaoDichMoi,
            @MaChuyenTienMoi,
            NULL
        );

        SET @MaLichSuOutput = SCOPE_IDENTITY();
        SET @TrangThaiKetQua = 'THANH_CONG';
        SET @ThongBaoKetQua = N'Thực thi lịch định kỳ thành công. Kỳ tiếp theo: ' + CONVERT(VARCHAR(10), @NgayKeTiep, 103);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

        INSERT INTO dbo.LichSuThucHienDinhKy (MaDinhKy, NgayThucHien, KyThucHien, SoTien, TrangThai, GhiChuLoi)
        VALUES (@MaDinhKy, GETDATE(), @KyThucHien, @SoTien, 'THAT_BAI', ERROR_MESSAGE());

        SET @MaLichSuOutput = SCOPE_IDENTITY();
        SET @TrangThaiKetQua = 'THAT_BAI';
        SET @ThongBaoKetQua = N'Lỗi thực thi transaction: ' + ERROR_MESSAGE();
    END CATCH
END;
GO

-- 4.6. dbo.sp_DinhKy_GetById
CREATE OR ALTER PROCEDURE dbo.sp_DinhKy_GetById
    @MaNguoiDung INT,
    @MaDinhKy INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        g.MaDinhKy,
        g.MaNguoiDung,
        g.MaTaiKhoan AS TaiKhoanNguon,
        ISNULL(tNguon.TenTaiKhoan, N'Tài khoản nguồn') AS TenTaiKhoanNguon,
        ISNULL(tNguon.LoaiTaiKhoan, N'TIEN_MAT') AS LoaiTaiKhoanNguon,
        tNguon.SoDu AS SoDuNguon,
        g.TaiKhoanDich,
        ISNULL(tDich.TenTaiKhoan, N'') AS TenTaiKhoanDich,
        ISNULL(tDich.LoaiTaiKhoan, N'') AS LoaiTaiKhoanDich,
        g.MaDanhMuc,
        ISNULL(d.TenDanhMuc, CASE WHEN g.Loai = 'CHUYEN_TIEN' THEN N'Chuyển tiền nội bộ' ELSE N'Chung' END) AS TenDanhMuc,
        ISNULL(d.BieuTuong, CASE 
            WHEN g.Loai = 'CHUYEN_TIEN' THEN '🔁'
            WHEN g.Loai = 'THU' THEN '💰'
            ELSE '💸' END) AS BieuTuongDanhMuc,
        g.TenGiaoDich,
        g.SoTien,
        g.Loai,
        g.TanSuat,
        g.NgayBatDau,
        g.NgayTiepTheo,
        g.NgayKetThuc,
        g.SoLanDaThucHien,
        g.TongSoLanLap,
        ISNULL(g.GhiChu, '') AS GhiChu,
        g.TrangThaiText,
        g.TrangThai,
        DATEDIFF(DAY, CAST(GETDATE() AS DATE), g.NgayTiepTheo) AS SoNgayConLai,
        (SELECT COUNT(1) FROM dbo.LichSuThucHienDinhKy ls 
         WHERE ls.MaDinhKy = g.MaDinhKy AND ls.TrangThai = 'THAT_BAI') AS SoLanThatBai
    FROM dbo.GiaoDichDinhKy g
    LEFT JOIN dbo.TaiKhoanTaiChinh tNguon ON g.MaTaiKhoan = tNguon.MaTaiKhoan
    LEFT JOIN dbo.TaiKhoanTaiChinh tDich ON g.TaiKhoanDich = tDich.MaTaiKhoan
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    WHERE g.MaDinhKy = @MaDinhKy AND g.MaNguoiDung = @MaNguoiDung;
END;
GO

-- 4.7. dbo.sp_DinhKy_GetByUser
CREATE OR ALTER PROCEDURE dbo.sp_DinhKy_GetByUser
    @MaNguoiDung INT,
    @Keyword NVARCHAR(100) = NULL,
    @Loai VARCHAR(20) = NULL,             -- 'THU', 'CHI', 'CHUYEN_TIEN', hoặc 'ALL'/NULL
    @TrangThaiText VARCHAR(20) = NULL,     -- 'HOAT_DONG', 'TAM_DUNG', 'DA_KET_THUC', hoặc 'ALL'/NULL
    @TanSuat VARCHAR(30) = NULL            -- 'HANG_NGAY', 'HANG_TUAN', 'HANG_THANG', 'HANG_NAM', hoặc 'ALL'/NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Loai = 'ALL' OR @Loai = '' SET @Loai = NULL;
    IF @TrangThaiText = 'ALL' OR @TrangThaiText = '' SET @TrangThaiText = NULL;
    IF @TanSuat = 'ALL' OR @TanSuat = '' SET @TanSuat = NULL;
    IF @Keyword IS NOT NULL SET @Keyword = RTRIM(LTRIM(@Keyword));
    IF @Keyword = '' SET @Keyword = NULL;

    SELECT 
        g.MaDinhKy,
        g.MaNguoiDung,
        g.MaTaiKhoan AS TaiKhoanNguon,
        ISNULL(tNguon.TenTaiKhoan, N'Tài khoản nguồn') AS TenTaiKhoanNguon,
        ISNULL(tNguon.LoaiTaiKhoan, N'TIEN_MAT') AS LoaiTaiKhoanNguon,
        tNguon.SoDu AS SoDuNguon,
        g.TaiKhoanDich,
        ISNULL(tDich.TenTaiKhoan, N'') AS TenTaiKhoanDich,
        ISNULL(tDich.LoaiTaiKhoan, N'') AS LoaiTaiKhoanDich,
        g.MaDanhMuc,
        ISNULL(d.TenDanhMuc, CASE WHEN g.Loai = 'CHUYEN_TIEN' THEN N'Chuyển tiền nội bộ' ELSE N'Chung' END) AS TenDanhMuc,
        ISNULL(d.BieuTuong, CASE 
            WHEN g.Loai = 'CHUYEN_TIEN' THEN '🔁'
            WHEN g.Loai = 'THU' THEN '💰'
            ELSE '💸' END) AS BieuTuongDanhMuc,
        g.TenGiaoDich,
        g.SoTien,
        g.Loai,
        g.TanSuat,
        g.NgayBatDau,
        g.NgayTiepTheo,
        g.NgayKetThuc,
        g.SoLanDaThucHien,
        g.TongSoLanLap,
        ISNULL(g.GhiChu, '') AS GhiChu,
        g.TrangThaiText,
        g.TrangThai,
        DATEDIFF(DAY, CAST(GETDATE() AS DATE), g.NgayTiepTheo) AS SoNgayConLai,
        (SELECT COUNT(1) FROM dbo.LichSuThucHienDinhKy ls 
         WHERE ls.MaDinhKy = g.MaDinhKy AND ls.TrangThai = 'THAT_BAI') AS SoLanThatBai
    FROM dbo.GiaoDichDinhKy g
    LEFT JOIN dbo.TaiKhoanTaiChinh tNguon ON g.MaTaiKhoan = tNguon.MaTaiKhoan
    LEFT JOIN dbo.TaiKhoanTaiChinh tDich ON g.TaiKhoanDich = tDich.MaTaiKhoan
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND (@Loai IS NULL OR g.Loai = @Loai)
      AND (@TrangThaiText IS NULL OR g.TrangThaiText = @TrangThaiText)
      AND (@TanSuat IS NULL OR g.TanSuat = @TanSuat)
      AND (@Keyword IS NULL OR (
            g.TenGiaoDich LIKE N'%' + @Keyword + N'%' OR
            ISNULL(g.GhiChu, '') LIKE N'%' + @Keyword + N'%' OR
            tNguon.TenTaiKhoan LIKE N'%' + @Keyword + N'%' OR
            ISNULL(tDich.TenTaiKhoan, '') LIKE N'%' + @Keyword + N'%' OR
            ISNULL(d.TenDanhMuc, '') LIKE N'%' + @Keyword + N'%'
          ))
    ORDER BY 
        CASE g.TrangThaiText 
            WHEN 'HOAT_DONG' THEN 1 
            WHEN 'TAM_DUNG' THEN 2 
            ELSE 3 
        END ASC,
        g.NgayTiepTheo ASC,
        g.MaDinhKy DESC;
END;
GO

-- 4.8. dbo.sp_DinhKy_GetThongKe
CREATE OR ALTER PROCEDURE dbo.sp_DinhKy_GetThongKe
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TongChiThang DECIMAL(18,2) = 0;
    DECLARE @TongThuThang DECIMAL(18,2) = 0;
    DECLARE @SoLichHoatDong INT = 0;
    DECLARE @SoLichSapDenHan INT = 0;
    DECLARE @SoLichTamDung INT = 0;
    DECLARE @SoLichDaKetThuc INT = 0;

    SELECT @TongChiThang = ISNULL(SUM(
        CASE g.TanSuat
            WHEN 'HANG_NGAY' THEN g.SoTien * 30.0
            WHEN 'HANG_TUAN' THEN g.SoTien * 4.33
            WHEN 'HANG_THANG' THEN g.SoTien
            WHEN 'HANG_NAM' THEN g.SoTien / 12.0
            ELSE g.SoTien
        END
    ), 0)
    FROM dbo.GiaoDichDinhKy g
    WHERE g.MaNguoiDung = @MaNguoiDung 
      AND g.Loai = 'CHI' 
      AND g.TrangThaiText = 'HOAT_DONG';

    SELECT @TongThuThang = ISNULL(SUM(
        CASE g.TanSuat
            WHEN 'HANG_NGAY' THEN g.SoTien * 30.0
            WHEN 'HANG_TUAN' THEN g.SoTien * 4.33
            WHEN 'HANG_THANG' THEN g.SoTien
            WHEN 'HANG_NAM' THEN g.SoTien / 12.0
            ELSE g.SoTien
        END
    ), 0)
    FROM dbo.GiaoDichDinhKy g
    WHERE g.MaNguoiDung = @MaNguoiDung 
      AND g.Loai = 'THU' 
      AND g.TrangThaiText = 'HOAT_DONG';

    SELECT 
        @SoLichHoatDong = COUNT(CASE WHEN TrangThaiText = 'HOAT_DONG' THEN 1 END),
        @SoLichTamDung = COUNT(CASE WHEN TrangThaiText = 'TAM_DUNG' THEN 1 END),
        @SoLichDaKetThuc = COUNT(CASE WHEN TrangThaiText = 'DA_KET_THUC' THEN 1 END),
        @SoLichSapDenHan = COUNT(CASE WHEN TrangThaiText = 'HOAT_DONG' AND NgayTiepTheo <= DATEADD(DAY, 7, CAST(GETDATE() AS DATE)) THEN 1 END)
    FROM dbo.GiaoDichDinhKy
    WHERE MaNguoiDung = @MaNguoiDung;

    SELECT 
        @TongChiThang AS TongChiThang,
        @TongThuThang AS TongThuThang,
        @SoLichHoatDong AS SoLichHoatDong,
        @SoLichSapDenHan AS SoLichSapDenHan,
        @SoLichTamDung AS SoLichTamDung,
        @SoLichDaKetThuc AS SoLichDaKetThuc;
END;
GO

-- =========================================================================================
-- PHẦN 5: MODULE BÁO CÁO (BAO CAO) - CÁC STORE BỊ LỖI MÃ HÓA
-- =========================================================================================

-- 5.1. dbo.sp_BaoCao_GetChiTietGiaoDich
CREATE OR ALTER PROCEDURE dbo.sp_BaoCao_GetChiTietGiaoDich
    @MaNguoiDung INT,
    @TuNgay DATETIME,
    @DenNgay DATETIME,
    @MaTaiKhoan INT = NULL,
    @LoaiGiaoDich VARCHAR(20) = NULL,
    @Keyword NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @LoaiGiaoDich = 'ALL' OR @LoaiGiaoDich = '' SET @LoaiGiaoDich = NULL;
    IF @Keyword IS NOT NULL SET @Keyword = RTRIM(LTRIM(@Keyword));
    IF @Keyword = '' SET @Keyword = NULL;

    SELECT 
        g.MaGiaoDich,
        g.MaNguoiDung,
        g.MaTaiKhoan,
        g.MaDanhMuc,
        g.SoTien,
        g.LoaiGiaoDich,
        ISNULL(g.NoiDung, d.TenDanhMuc) AS NoiDung,
        g.NgayGiaoDich,
        g.Nguon,
        g.NgayTao,
        g.NgayCapNhat,
        g.TrangThai,
        ISNULL(d.TenDanhMuc, N'Chung') AS TenDanhMuc,
        ISNULL(d.BieuTuong, CASE WHEN g.LoaiGiaoDich = 'THU' THEN N'💰' ELSE N'💸' END) AS BieuTuongDanhMuc,
        ISNULL(t.TenTaiKhoan, N'Tài khoản') AS TenTaiKhoan
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    LEFT JOIN dbo.TaiKhoanTaiChinh t ON g.MaTaiKhoan = t.MaTaiKhoan
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND g.TrangThai = 1
      AND g.NgayGiaoDich >= @TuNgay
      AND g.NgayGiaoDich <= @DenNgay
      AND (@LoaiGiaoDich IS NULL OR g.LoaiGiaoDich = @LoaiGiaoDich)
      AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR g.MaTaiKhoan = @MaTaiKhoan)
      AND (@Keyword IS NULL OR (
            g.NoiDung LIKE N'%' + @Keyword + N'%' OR
            d.TenDanhMuc LIKE N'%' + @Keyword + N'%' OR
            t.TenTaiKhoan LIKE N'%' + @Keyword + N'%'
          ))
    ORDER BY g.NgayGiaoDich DESC, g.MaGiaoDich DESC;
END;
GO

-- 5.2. dbo.sp_BaoCao_GetChiTieuTheoDanhMuc
CREATE OR ALTER PROCEDURE dbo.sp_BaoCao_GetChiTieuTheoDanhMuc
    @MaNguoiDung INT,
    @TuNgay DATETIME,
    @DenNgay DATETIME,
    @MaTaiKhoan INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TongChiToanKy DECIMAL(18, 2) = 0;
    SELECT @TongChiToanKy = ISNULL(SUM(SoTien), 0)
    FROM dbo.GiaoDich
    WHERE MaNguoiDung = @MaNguoiDung
      AND TrangThai = 1
      AND LoaiGiaoDich = 'CHI'
      AND NgayGiaoDich >= @TuNgay
      AND NgayGiaoDich <= @DenNgay
      AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR MaTaiKhoan = @MaTaiKhoan);

    ;WITH NganSachTheoDanhMuc AS (
        SELECT 
            ct.MaDanhMuc,
            SUM(ct.HanMuc) AS TongHanMuc
        FROM dbo.ChiTietNganSach ct
        INNER JOIN dbo.NganSach ns ON ct.MaNganSach = ns.MaNganSach
        WHERE ns.MaNguoiDung = @MaNguoiDung
          AND ns.TrangThai = 1
          AND ns.NgayBatDau <= @DenNgay
          AND ns.NgayKetThuc >= @TuNgay
        GROUP BY ct.MaDanhMuc
    )
    SELECT 
        d.MaDanhMuc,
        ISNULL(d.TenDanhMuc, N'Khác') AS TenDanhMuc,
        ISNULL(d.BieuTuong, N'🏷️') AS BieuTuong,
        'CHI' AS Loai,
        SUM(g.SoTien) AS TongChi,
        COUNT(g.MaGiaoDich) AS SoGiaoDich,
        CASE 
            WHEN @TongChiToanKy > 0 THEN ROUND((SUM(g.SoTien) / @TongChiToanKy) * 100.0, 1)
            ELSE 0.0 
        END AS PhanTram,
        ISNULL(ns.TongHanMuc, 0) AS NganSach
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    LEFT JOIN NganSachTheoDanhMuc ns ON d.MaDanhMuc = ns.MaDanhMuc
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND g.TrangThai = 1
      AND g.LoaiGiaoDich = 'CHI'
      AND g.NgayGiaoDich >= @TuNgay
      AND g.NgayGiaoDich <= @DenNgay
      AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR g.MaTaiKhoan = @MaTaiKhoan)
    GROUP BY d.MaDanhMuc, d.TenDanhMuc, d.BieuTuong, ns.TongHanMuc
    ORDER BY TongChi DESC;
END;
GO

-- 5.3. dbo.sp_BaoCao_GetTongQuan
CREATE OR ALTER PROCEDURE dbo.sp_BaoCao_GetTongQuan
    @MaNguoiDung INT,
    @TuNgay DATETIME,
    @DenNgay DATETIME,
    @MaTaiKhoan INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @TuNgay IS NULL SET @TuNgay = DATEADD(DAY, 1 - DAY(GETDATE()), CAST(GETDATE() AS DATE));
    IF @DenNgay IS NULL SET @DenNgay = GETDATE();

    DECLARE @TongThu DECIMAL(18, 2) = 0;
    DECLARE @SoGiaoDichThu INT = 0;
    DECLARE @TongChi DECIMAL(18, 2) = 0;
    DECLARE @SoGiaoDichChi INT = 0;

    SELECT 
        @TongThu = ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'THU' THEN SoTien ELSE 0 END), 0),
        @SoGiaoDichThu = COUNT(CASE WHEN LoaiGiaoDich = 'THU' THEN 1 END),
        @TongChi = ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'CHI' THEN SoTien ELSE 0 END), 0),
        @SoGiaoDichChi = COUNT(CASE WHEN LoaiGiaoDich = 'CHI' THEN 1 END)
    FROM dbo.GiaoDich
    WHERE MaNguoiDung = @MaNguoiDung
      AND TrangThai = 1
      AND NgayGiaoDich >= @TuNgay
      AND NgayGiaoDich <= @DenNgay
      AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR MaTaiKhoan = @MaTaiKhoan);

    DECLARE @DanhMucChiNhieuNhat NVARCHAR(100) = N'';
    DECLARE @SoTienChiNhieuNhat DECIMAL(18, 2) = 0;

    SELECT TOP 1
        @DanhMucChiNhieuNhat = ISNULL(d.TenDanhMuc, N'Khác'),
        @SoTienChiNhieuNhat = SUM(g.SoTien)
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND g.TrangThai = 1
      AND g.LoaiGiaoDich = 'CHI'
      AND g.NgayGiaoDich >= @TuNgay
      AND g.NgayGiaoDich <= @DenNgay
      AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR g.MaTaiKhoan = @MaTaiKhoan)
    GROUP BY d.TenDanhMuc
    ORDER BY SUM(g.SoTien) DESC;

    DECLARE @SoNgay INT = DATEDIFF(DAY, @TuNgay, @DenNgay) + 1;
    IF @SoNgay < 1 SET @SoNgay = 1;

    DECLARE @TuNgayKyTruoc DATETIME = DATEADD(DAY, -@SoNgay, @TuNgay);
    DECLARE @DenNgayKyTruoc DATETIME = DATEADD(MILLISECOND, -3, @TuNgay);

    DECLARE @TongThuKyTruoc DECIMAL(18, 2) = 0;
    DECLARE @TongChiKyTruoc DECIMAL(18, 2) = 0;

    SELECT 
        @TongThuKyTruoc = ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'THU' THEN SoTien ELSE 0 END), 0),
        @TongChiKyTruoc = ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'CHI' THEN SoTien ELSE 0 END), 0)
    FROM dbo.GiaoDich
    WHERE MaNguoiDung = @MaNguoiDung
      AND TrangThai = 1
      AND NgayGiaoDich >= @TuNgayKyTruoc
      AND NgayGiaoDich <= @DenNgayKyTruoc
      AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR MaTaiKhoan = @MaTaiKhoan);

    SELECT 
        @TongThu AS TongThu,
        @SoGiaoDichThu AS SoGiaoDichThu,
        @TongChi AS TongChi,
        @SoGiaoDichChi AS SoGiaoDichChi,
        (@TongThu - @TongChi) AS ChenhLech,
        @DanhMucChiNhieuNhat AS DanhMucChiNhieuNhat,
        @SoTienChiNhieuNhat AS SoTienChiNhieuNhat,
        @TongThuKyTruoc AS TongThuKyTruoc,
        @TongChiKyTruoc AS TongChiKyTruoc,
        (@TongThuKyTruoc - @TongChiKyTruoc) AS ChenhLechKyTruoc;
END;
GO

-- =========================================================================================
-- PHẦN 6: MODULE DASHBOARD - CÁC STORE BỊ LỖI MÃ HÓA
-- =========================================================================================

-- 6.1. dbo.sp_Dashboard_ChiTieuTheoDanhMuc
CREATE OR ALTER PROCEDURE dbo.sp_Dashboard_ChiTieuTheoDanhMuc
    @MaNguoiDung INT,
    @Thang INT = NULL,
    @Nam INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Thang IS NULL SET @Thang = MONTH(GETDATE());
    IF @Nam IS NULL SET @Nam = YEAR(GETDATE());

    SELECT 
        ISNULL(d.TenDanhMuc, N'Khác') AS TenDanhMuc,
        ISNULL(d.BieuTuong, '📦') AS BieuTuong,
        SUM(g.SoTien) AS TongTien
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND g.TrangThai = 1
      AND g.LoaiGiaoDich = 'CHI'
      AND MONTH(g.NgayGiaoDich) = @Thang
      AND YEAR(g.NgayGiaoDich) = @Nam
    GROUP BY ISNULL(d.TenDanhMuc, N'Khác'), ISNULL(d.BieuTuong, '📦')
    ORDER BY TongTien DESC;
END;
GO

-- 6.2. dbo.sp_Dashboard_GiaoDichGanDay
CREATE OR ALTER PROCEDURE dbo.sp_Dashboard_GiaoDichGanDay
    @MaNguoiDung INT,
    @SoLuong INT = 5
AS
BEGIN
    SET NOCOUNT ON;

    IF @SoLuong IS NULL OR @SoLuong <= 0 SET @SoLuong = 5;

    SELECT TOP (@SoLuong)
        g.MaGiaoDich,
        ISNULL(g.NoiDung, d.TenDanhMuc) AS NoiDung,
        g.SoTien,
        g.LoaiGiaoDich,
        g.NgayGiaoDich,
        ISNULL(d.TenDanhMuc, N'Khác') AS TenDanhMuc,
        ISNULL(d.BieuTuong, '💵') AS BieuTuong,
        ISNULL(t.TenTaiKhoan, N'Tài khoản') AS TenTaiKhoan,
        g.Nguon
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    LEFT JOIN dbo.TaiKhoanTaiChinh t ON g.MaTaiKhoan = t.MaTaiKhoan
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND g.TrangThai = 1
    ORDER BY g.NgayGiaoDich DESC, g.MaGiaoDich DESC;
END;
GO
