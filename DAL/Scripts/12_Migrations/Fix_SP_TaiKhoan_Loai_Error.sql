-- =========================================================================================
-- FIX SCRIPT: CẬP NHẬT CÁC STORED PROCEDURE TÀI KHOẢN SAU KHI XÓA CỘT Loai KHỎI dbo.DanhMuc
-- Lỗi gặp phải: "Invalid column name 'Loai'." khi Thêm tài khoản mới (sp_TaiKhoan_Insert),
--               Nạp tiền (sp_TaiKhoan_NapTien), hoặc Rút tiền (sp_TaiKhoan_RutTien).
-- Nguyên nhân: Bảng dbo.DanhMuc đã bỏ cột Loai, nhưng 3 SP này trong database vẫn truy vấn / chèn cột Loai.
-- =========================================================================================

USE [QuanLyTaiChinhAI];
GO

PRINT N'>>> BẮT ĐẦU CẬP NHẬT CÁC STORED PROCEDURE TÀI KHOẢN (sp_TaiKhoan_Insert, NapTien, RutTien)...';
GO

-- 1. SP: sp_TaiKhoan_Insert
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

        -- Nếu số dư ban đầu > 0, tự động ghi nhận 1 giao dịch THU ban đầu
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
PRINT N'>>> Đã cập nhật thành công: sp_TaiKhoan_Insert';
GO

-- 2. SP: sp_TaiKhoan_NapTien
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
PRINT N'>>> Đã cập nhật thành công: sp_TaiKhoan_NapTien';
GO

-- 3. SP: sp_TaiKhoan_RutTien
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
PRINT N'>>> Đã cập nhật thành công: sp_TaiKhoan_RutTien';
GO

PRINT N'>>> HOÀN TẤT! ĐÃ SỬA XONG LỖI Invalid column name ''Loai'' CHO CÁC STORED PROCEDURES TÀI KHOẢN.';
GO
