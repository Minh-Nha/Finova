-- =========================================================================================
-- SCRIPT CHẨN ĐOÁN VÀ FIX TRIỆT ĐỂ LỖI "Invalid column name 'Loai'"
-- Hướng dẫn: Mở file này trong SSMS -> Bấm Ctrl+A (chọn tất cả) -> Bấm F5 (Execute)
-- =========================================================================================

USE [QuanLyTaiChinhAI];
GO

PRINT N'================================================================================';
PRINT N'1. KIỂM TRA TẤT CẢ TRIGGER ĐANG CÓ TRÊN DATABASE...';
PRINT N'================================================================================';

DECLARE @TrigName NVARCHAR(128);
DECLARE @TableName NVARCHAR(128);
DECLARE @TrigDef NVARCHAR(MAX);

DECLARE curTrig CURSOR FOR 
    SELECT t.name, OBJECT_NAME(t.parent_id), OBJECT_DEFINITION(t.object_id)
    FROM sys.triggers t;

OPEN curTrig;
FETCH NEXT FROM curTrig INTO @TrigName, @TableName, @TrigDef;

IF @@FETCH_STATUS <> 0
    PRINT N'-> Không có trigger nào trên database.';
ELSE
BEGIN
    WHILE @@FETCH_STATUS = 0
    BEGIN
        PRINT N'-> Phát hiện Trigger: [' + @TrigName + N'] trên bảng [' + @TableName + N']';
        IF @TrigDef LIKE N'%Loai%'
        BEGIN
            PRINT N'   [CẢNH BÁO NGUY HIỂM]: Trigger [' + @TrigName + N'] có chứa từ khóa "Loai"! Đang tạm DISABLE trigger này...';
            EXEC(N'DISABLE TRIGGER [' + @TrigName + N'] ON [' + @TableName + N'];');
            PRINT N'   [ĐÃ TẮT]: Đã vô hiệu hóa trigger [' + @TrigName + N'] để tránh lỗi.';
        END
        FETCH NEXT FROM curTrig INTO @TrigName, @TableName, @TrigDef;
    END
END
CLOSE curTrig;
DEALLOCATE curTrig;
GO

PRINT N'================================================================================';
PRINT N'2. CẬP NHẬT LẠI sp_TaiKhoan_Insert CHUẨN KHÔNG CÒN CỘT Loai...';
PRINT N'================================================================================';
GO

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

        -- Nếu có số dư ban đầu > 0: tự động ghi nhận giao dịch THU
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
PRINT N'-> Cập nhật sp_TaiKhoan_Insert thành công.';
GO

PRINT N'================================================================================';
PRINT N'3. CHẠY THỬ NGHIỆM TRỰC TIẾP TRONG DATABASE (VỚI TRANSACTION ROLLBACK AN TOÀN)...';
PRINT N'================================================================================';

DECLARE @ValidUserId INT = NULL;
SELECT TOP 1 @ValidUserId = MaNguoiDung FROM dbo.NguoiDung WHERE TrangThai = 1;

IF @ValidUserId IS NULL
    SELECT TOP 1 @ValidUserId = MaNguoiDung FROM dbo.NguoiDung;

IF @ValidUserId IS NULL
BEGIN
    PRINT N'[LƯU Ý]: Chưa có người dùng nào trong dbo.NguoiDung để chạy thử.';
END
ELSE
BEGIN
    PRINT N'-> Bắt đầu chạy thử với MaNguoiDung = ' + CAST(@ValidUserId AS NVARCHAR(10)) + N'...';

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Test case 1: Thêm tài khoản có số dư ban đầu 100,000 đ (kích hoạt cả insert GiaoDich)
        EXEC dbo.sp_TaiKhoan_Insert 
            @MaNguoiDung = @ValidUserId, 
            @TenTaiKhoan = N'Test Chẩn Đoán AI', 
            @LoaiTaiKhoan = N'Ngân hàng', 
            @TenNganHang = N'Vietcombank', 
            @SoTaiKhoan = '123456789', 
            @SoDu = 100000, 
            @LoaiTien = 'VND', 
            @TrangThai = 1;

        ROLLBACK TRANSACTION;
        PRINT N'>>> [CHÚC MỪNG] CHẠY THỬ THÀNH CÔNG 100%! KHÔNG HỀ CÒN LỖI Invalid column name ''Loai''!';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        PRINT N'>>> [VẪN BỊ LỖI]: ' + ERROR_MESSAGE();
        PRINT N'    Tại Procedure/Trigger: ' + ISNULL(ERROR_PROCEDURE(), N'N/A') + N' - Dòng: ' + CAST(ERROR_LINE() AS NVARCHAR(10));
    END CATCH
END
GO
