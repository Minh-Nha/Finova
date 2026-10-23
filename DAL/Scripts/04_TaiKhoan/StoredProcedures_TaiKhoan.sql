USE [QuanLyTaiChinhAI]
GO

-- =========================================================================
-- MODULE: TÀI KHOẢN (TaiKhoanTaiChinh)
-- MÔ HÌNH: 3 LỚP (GUI -> BUS -> DAL -> Stored Procedure -> SQL Server)
-- =========================================================================

-- 1. SP: sp_TaiKhoan_GetByUser
-- Lấy danh sách toàn bộ tài khoản của một người dùng
IF OBJECT_ID('dbo.sp_TaiKhoan_GetByUser', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaiKhoan_GetByUser;
GO

CREATE PROCEDURE dbo.sp_TaiKhoan_GetByUser
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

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
    WHERE MaNguoiDung = @MaNguoiDung
    ORDER BY TrangThai DESC, NgayTao DESC;
END;
GO

-- 2. SP: sp_TaiKhoan_GetById
-- Lấy chi tiết tài khoản theo mã (có kiểm tra quyền sở hữu của người dùng)
IF OBJECT_ID('dbo.sp_TaiKhoan_GetById', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaiKhoan_GetById;
GO

CREATE PROCEDURE dbo.sp_TaiKhoan_GetById
    @MaNguoiDung INT,
    @MaTaiKhoan INT
AS
BEGIN
    SET NOCOUNT ON;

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
    WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
END;
GO

-- 3. SP: sp_TaiKhoan_GetTongSoDu
-- Lấy tổng số dư và phân loại tài sản theo loại tài khoản cho người dùng
IF OBJECT_ID('dbo.sp_TaiKhoan_GetTongSoDu', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaiKhoan_GetTongSoDu;
GO

CREATE PROCEDURE dbo.sp_TaiKhoan_GetTongSoDu
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        ISNULL(SUM(CASE WHEN TrangThai = 1 THEN SoDu ELSE 0 END), 0) AS TongSoDu,
        COUNT(CASE WHEN TrangThai = 1 THEN 1 END) AS SoTaiKhoan,
        ISNULL(SUM(CASE WHEN TrangThai = 1 AND (LoaiTaiKhoan = N'Tien mat' OR LoaiTaiKhoan = N'Tiền mặt') THEN SoDu ELSE 0 END), 0) AS SoDuTienMat,
        ISNULL(SUM(CASE WHEN TrangThai = 1 AND (LoaiTaiKhoan = N'Ngan hang' OR LoaiTaiKhoan = N'Ngân hàng') THEN SoDu ELSE 0 END), 0) AS SoDuNganHang,
        ISNULL(SUM(CASE WHEN TrangThai = 1 AND (LoaiTaiKhoan = N'Vi dien tu' OR LoaiTaiKhoan = N'Ví điện tử') THEN SoDu ELSE 0 END), 0) AS SoDuViDienTu
    FROM dbo.TaiKhoanTaiChinh
    WHERE MaNguoiDung = @MaNguoiDung;
END;
GO

-- 4. SP: sp_TaiKhoan_Insert
-- Thêm tài khoản mới, nếu có số dư ban đầu > 0 thì tự động ghi nhận giao dịch THU
IF OBJECT_ID('dbo.sp_TaiKhoan_Insert', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaiKhoan_Insert;
GO

CREATE PROCEDURE dbo.sp_TaiKhoan_Insert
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

-- 5. SP: sp_TaiKhoan_Update
-- Cập nhật thông tin tài khoản (không sửa trực tiếp số dư để đảm bảo toàn vẹn giao dịch)
IF OBJECT_ID('dbo.sp_TaiKhoan_Update', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaiKhoan_Update;
GO

CREATE PROCEDURE dbo.sp_TaiKhoan_Update
    @MaNguoiDung INT,
    @MaTaiKhoan INT,
    @TenTaiKhoan NVARCHAR(100),
    @LoaiTaiKhoan NVARCHAR(50),
    @TenNganHang NVARCHAR(100) = NULL,
    @SoTaiKhoan VARCHAR(30) = NULL,
    @TrangThai BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50004, N'Tài khoản không tồn tại hoặc bạn không có quyền cập nhật.', 1;
        RETURN;
    END

    IF @TenTaiKhoan IS NULL OR RTRIM(LTRIM(@TenTaiKhoan)) = ''
    BEGIN
        THROW 50005, N'Tên tài khoản không được để trống.', 1;
        RETURN;
    END

    IF @LoaiTaiKhoan IN (N'Tien mat', N'Tiền mặt')
    BEGIN
        SET @TenNganHang = NULL;
        SET @SoTaiKhoan = NULL;
    END

    UPDATE dbo.TaiKhoanTaiChinh
    SET 
        TenTaiKhoan = LTRIM(RTRIM(@TenTaiKhoan)),
        LoaiTaiKhoan = @LoaiTaiKhoan,
        TenNganHang = @TenNganHang,
        SoTaiKhoan = @SoTaiKhoan,
        TrangThai = ISNULL(@TrangThai, 1)
    WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;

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
    WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;
END;
GO

-- 6. SP: sp_TaiKhoan_Delete
-- Xóa tài khoản có kiểm tra quyền sở hữu và ràng buộc khóa ngoại
IF OBJECT_ID('dbo.sp_TaiKhoan_Delete', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaiKhoan_Delete;
GO

CREATE PROCEDURE dbo.sp_TaiKhoan_Delete
    @MaNguoiDung INT,
    @MaTaiKhoan INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung)
    BEGIN
        THROW 50006, N'Tài khoản không tồn tại hoặc bạn không có quyền xóa.', 1;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.GiaoDich WHERE MaTaiKhoan = @MaTaiKhoan)
    BEGIN
        THROW 50007, N'Không thể xóa tài khoản đã có lịch sử giao dịch. Bạn có thể chọn khóa tài khoản thay thế.', 1;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.ChuyenTien WHERE TaiKhoanNguon = @MaTaiKhoan OR TaiKhoanDich = @MaTaiKhoan)
    BEGIN
        THROW 50008, N'Không thể xóa tài khoản đã có dữ liệu chuyển tiền liên quan.', 1;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.GiaoDichDinhKy WHERE MaTaiKhoan = @MaTaiKhoan)
    BEGIN
        THROW 50009, N'Không thể xóa tài khoản đang được sử dụng trong giao dịch định kỳ.', 1;
        RETURN;
    END

    DELETE FROM dbo.TaiKhoanTaiChinh
    WHERE MaTaiKhoan = @MaTaiKhoan AND MaNguoiDung = @MaNguoiDung;

    SELECT 1 AS KetQua;
END;
GO

-- 7. SP: sp_TaiKhoan_NapTien
-- Nạp tiền vào tài khoản: tăng số dư và tạo bản ghi GiaoDich (THU) đồng bộ
IF OBJECT_ID('dbo.sp_TaiKhoan_NapTien', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaiKhoan_NapTien;
GO

CREATE PROCEDURE dbo.sp_TaiKhoan_NapTien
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

-- 8. SP: sp_TaiKhoan_RutTien
-- Rút tiền từ tài khoản: giảm số dư và tạo bản ghi GiaoDich (CHI) đồng bộ
IF OBJECT_ID('dbo.sp_TaiKhoan_RutTien', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_TaiKhoan_RutTien;
GO

CREATE PROCEDURE dbo.sp_TaiKhoan_RutTien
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
