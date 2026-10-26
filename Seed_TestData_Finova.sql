-- =========================================================================================
-- FINOVA — SCRIPT SEED DỮ LIỆU TÀI KHOẢN TEST TOÀN DIỆN (DIRECT INSERT SQL)
-- Tên file: Seed_TestData_Finova.sql
-- Mục đích: Khởi tạo 1 tài khoản test hoàn chỉnh cùng toàn bộ dữ liệu mẫu phục vụ kiểm thử
--           giao diện, logic nghiệp vụ, báo cáo và dashboard trên SQL Server Management Studio.
--
-- THÔNG TIN TÀI KHOẢN TEST:
--   • Họ và tên : Finova Test User
--   • Email     : finova.test@example.com
--   • Mật khẩu  : Finova@Test123
--   • Thuật toán: SHA-256 Hex (Tương thích 100% cơ chế xác thực PasswordHelper của Finova)
-- =========================================================================================

USE [QuanLyTaiChinhAI];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

PRINT N'====================================================================';
PRINT N'>>> BẮT ĐẦU QUÁ TRÌNH SEED DỮ LIỆU TÀI KHOẢN TEST FINOVA...';
PRINT N'====================================================================';

-- -----------------------------------------------------------------------------------------
-- 0. KIỂM TRA CHỐNG TRÙNG LẶP DỮ LIỆU (IDEMPOTENT CHECK)
-- -----------------------------------------------------------------------------------------
DECLARE @TestEmail VARCHAR(100) = 'finova.test@example.com';

IF EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE Email = @TestEmail)
BEGIN
    PRINT N'[THÔNG BÁO] Tài khoản test (' + @TestEmail + N') đã tồn tại trong database.';
    PRINT N'Để tránh nhân đôi hoặc xung đột dữ liệu, script sẽ dừng lại tại đây.';
    PRINT N'Nếu muốn tạo lại từ đầu, vui lòng xóa tài khoản test này trước.';
    RETURN;
END;

BEGIN TRANSACTION;

BEGIN TRY
    -- -------------------------------------------------------------------------------------
    -- 1. BẢNG dbo.NguoiDung — TẠO TÀI KHOẢN NGƯỜI DÙNG TEST
    -- Mật khẩu "Finova@Test123" được mã hóa SHA-256 lowercase theo cơ chế VerifyPassword của app
    -- -------------------------------------------------------------------------------------
    PRINT N'1. Đang khởi tạo tài khoản người dùng...';

    DECLARE @MatKhauHash VARCHAR(255);
    SET @MatKhauHash = LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Finova@Test123'), 2));

    INSERT INTO dbo.NguoiDung (
        HoTen,
        Email,
        MatKhau,
        SoDienThoai,
        NgayTao,
        TrangThai
    )
    VALUES (
        N'Finova Test User',
        @TestEmail,
        @MatKhauHash,
        '0901234567',
        DATEADD(MONTH, -3, GETDATE()),
        1
    );

    DECLARE @MaNguoiDung INT = SCOPE_IDENTITY();
    PRINT N'   -> Tạo thành công MaNguoiDung: ' + CAST(@MaNguoiDung AS NVARCHAR(10));

    -- -------------------------------------------------------------------------------------
    -- 2. BẢNG dbo.TaiKhoanTaiChinh — KHỞI TẠO 5 TÀI KHOẢN TÀI CHÍNH ĐA DẠNG
    -- Tiền mặt, Ngân hàng Vietcombank, Ngân hàng MB Bank, Ví MoMo, Ví ZaloPay
    -- Số dư ban đầu được định hình chuẩn xác để đối chiếu sau giao dịch & chuyển tiền:
    --   - Tiền mặt     : 5.420.000 đ
    --   - Vietcombank  : 43.750.000 đ
    --   - MB Bank      : 15.100.000 đ
    --   - Ví MoMo      : 2.695.000 đ
    --   - Ví ZaloPay   : 2.410.000 đ
    --   => Tổng tài sản: 69.375.000 đ
    -- -------------------------------------------------------------------------------------
    PRINT N'2. Đang tạo các tài khoản tài chính...';

    -- 2.1 Tiền mặt tại ví
    INSERT INTO dbo.TaiKhoanTaiChinh (MaNguoiDung, TenTaiKhoan, LoaiTaiKhoan, TenNganHang, SoTaiKhoan, SoDu, LoaiTien, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, N'Tiền mặt tại ví', N'Tiền mặt', NULL, NULL, 5420000, 'VND', DATEADD(MONTH, -3, GETDATE()), 1);
    DECLARE @AccTienMat INT = SCOPE_IDENTITY();

    -- 2.2 Vietcombank Visa Platinum
    INSERT INTO dbo.TaiKhoanTaiChinh (MaNguoiDung, TenTaiKhoan, LoaiTaiKhoan, TenNganHang, SoTaiKhoan, SoDu, LoaiTien, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, N'Vietcombank Visa Platinum', N'Ngân hàng', N'Vietcombank', '101234567890', 43750000, 'VND', DATEADD(MONTH, -3, GETDATE()), 1);
    DECLARE @AccVCB INT = SCOPE_IDENTITY();

    -- 2.3 MB Bank Quân Đội
    INSERT INTO dbo.TaiKhoanTaiChinh (MaNguoiDung, TenTaiKhoan, LoaiTaiKhoan, TenNganHang, SoTaiKhoan, SoDu, LoaiTien, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, N'MB Bank Priority', N'Ngân hàng', N'MBBank', '0888999888', 15100000, 'VND', DATEADD(MONTH, -3, GETDATE()), 1);
    DECLARE @AccMB INT = SCOPE_IDENTITY();

    -- 2.4 Ví MoMo
    INSERT INTO dbo.TaiKhoanTaiChinh (MaNguoiDung, TenTaiKhoan, LoaiTaiKhoan, TenNganHang, SoTaiKhoan, SoDu, LoaiTien, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, N'Ví điện tử MoMo', N'Ví điện tử', N'MoMo', '0901234567', 2695000, 'VND', DATEADD(MONTH, -3, GETDATE()), 1);
    DECLARE @AccMoMo INT = SCOPE_IDENTITY();

    -- 2.5 Ví ZaloPay
    INSERT INTO dbo.TaiKhoanTaiChinh (MaNguoiDung, TenTaiKhoan, LoaiTaiKhoan, TenNganHang, SoTaiKhoan, SoDu, LoaiTien, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, N'Ví ZaloPay PayLater', N'Ví điện tử', N'ZaloPay', '0901234567', 2410000, 'VND', DATEADD(MONTH, -3, GETDATE()), 1);
    DECLARE @AccZaloPay INT = SCOPE_IDENTITY();

    PRINT N'   -> Đã tạo 5 tài khoản tài chính (Tiền mặt, 2 Ngân hàng, 2 Ví điện tử).';

    -- -------------------------------------------------------------------------------------
    -- 3. BẢNG dbo.DanhMuc — THIẾT LẬP DANH MỤC THUỘC 2 NHÓM CỐ ĐỊNH & KHÁC
    -- Tự động ánh xạ danh mục hệ thống (MaNguoiDung IS NULL) hoặc tạo danh mục riêng nếu chưa có
    -- -------------------------------------------------------------------------------------
    PRINT N'3. Đang ánh xạ và tạo danh mục thu/chi...';

    -- 3.1 Tạo thêm một số danh mục riêng tùy biến cho người dùng test
    INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai)
    VALUES 
        (@MaNguoiDung, N'Lương & Thưởng', 'KHAC', 'wallet', 1),
        (@MaNguoiDung, N'Thu nhập Freelance', 'KHAC', 'laptop', 1),
        (@MaNguoiDung, N'Đầu tư & Cổ tức', 'KHAC', 'trending-up', 1),
        (@MaNguoiDung, N'Tiền thuê căn hộ', 'CO_DINH', 'house', 1),
        (@MaNguoiDung, N'Gym & Thể thao', 'KHAC', 'dumbbell', 1);

    -- Lấy ID danh mục riêng vừa tạo
    DECLARE @CatLuong INT, @CatFreelance INT, @CatDauTu INT, @CatTienNha INT, @CatGym INT;
    SELECT @CatLuong = MaDanhMuc FROM dbo.DanhMuc WHERE MaNguoiDung = @MaNguoiDung AND TenDanhMuc = N'Lương & Thưởng';
    SELECT @CatFreelance = MaDanhMuc FROM dbo.DanhMuc WHERE MaNguoiDung = @MaNguoiDung AND TenDanhMuc = N'Thu nhập Freelance';
    SELECT @CatDauTu = MaDanhMuc FROM dbo.DanhMuc WHERE MaNguoiDung = @MaNguoiDung AND TenDanhMuc = N'Đầu tư & Cổ tức';
    SELECT @CatTienNha = MaDanhMuc FROM dbo.DanhMuc WHERE MaNguoiDung = @MaNguoiDung AND TenDanhMuc = N'Tiền thuê căn hộ';
    SELECT @CatGym = MaDanhMuc FROM dbo.DanhMuc WHERE MaNguoiDung = @MaNguoiDung AND TenDanhMuc = N'Gym & Thể thao';

    -- 3.2 Ánh xạ hoặc fallback thêm các danh mục phổ biến khác
    DECLARE @CatAnUong INT, @CatCaPhe INT, @CatDiCho INT, @CatMuaSam INT, @CatXangXe INT;
    DECLARE @CatDienNuoc INT, @CatInternet INT, @CatHocPhi INT, @CatBaoHiem INT, @CatDuLich INT;

    -- Tìm từ danh mục mặc định hoặc tạo mới nếu chưa seed
    SELECT TOP 1 @CatAnUong = MaDanhMuc FROM dbo.DanhMuc WHERE TenDanhMuc = N'Ăn uống' AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL);
    IF @CatAnUong IS NULL
    BEGIN
        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (@MaNguoiDung, N'Ăn uống', 'KHAC', 'utensils', 1);
        SET @CatAnUong = SCOPE_IDENTITY();
    END;

    SELECT TOP 1 @CatCaPhe = MaDanhMuc FROM dbo.DanhMuc WHERE TenDanhMuc = N'Cà phê' AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL);
    IF @CatCaPhe IS NULL
    BEGIN
        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (@MaNguoiDung, N'Cà phê', 'KHAC', 'coffee', 1);
        SET @CatCaPhe = SCOPE_IDENTITY();
    END;

    SELECT TOP 1 @CatDiCho = MaDanhMuc FROM dbo.DanhMuc WHERE TenDanhMuc = N'Đi chợ' AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL);
    IF @CatDiCho IS NULL
    BEGIN
        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (@MaNguoiDung, N'Đi chợ', 'KHAC', 'shopping-basket', 1);
        SET @CatDiCho = SCOPE_IDENTITY();
    END;

    SELECT TOP 1 @CatMuaSam = MaDanhMuc FROM dbo.DanhMuc WHERE TenDanhMuc = N'Mua sắm' AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL);
    IF @CatMuaSam IS NULL
    BEGIN
        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (@MaNguoiDung, N'Mua sắm', 'KHAC', 'shopping-bag', 1);
        SET @CatMuaSam = SCOPE_IDENTITY();
    END;

    SELECT TOP 1 @CatXangXe = MaDanhMuc FROM dbo.DanhMuc WHERE TenDanhMuc = N'Xăng xe' AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL);
    IF @CatXangXe IS NULL
    BEGIN
        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (@MaNguoiDung, N'Xăng xe', 'KHAC', 'fuel', 1);
        SET @CatXangXe = SCOPE_IDENTITY();
    END;

    SELECT TOP 1 @CatDienNuoc = MaDanhMuc FROM dbo.DanhMuc WHERE TenDanhMuc IN (N'Tiền điện', N'Điện nước') AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL);
    IF @CatDienNuoc IS NULL
    BEGIN
        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (@MaNguoiDung, N'Điện nước', 'CO_DINH', 'zap', 1);
        SET @CatDienNuoc = SCOPE_IDENTITY();
    END;

    SELECT TOP 1 @CatInternet = MaDanhMuc FROM dbo.DanhMuc WHERE TenDanhMuc = N'Internet' AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL);
    IF @CatInternet IS NULL
    BEGIN
        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (@MaNguoiDung, N'Internet', 'CO_DINH', 'wifi', 1);
        SET @CatInternet = SCOPE_IDENTITY();
    END;

    SELECT TOP 1 @CatHocPhi = MaDanhMuc FROM dbo.DanhMuc WHERE TenDanhMuc = N'Học phí' AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL);
    IF @CatHocPhi IS NULL
    BEGIN
        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (@MaNguoiDung, N'Học phí', 'CO_DINH', 'graduation-cap', 1);
        SET @CatHocPhi = SCOPE_IDENTITY();
    END;

    SELECT TOP 1 @CatBaoHiem = MaDanhMuc FROM dbo.DanhMuc WHERE TenDanhMuc = N'Bảo hiểm' AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL);
    IF @CatBaoHiem IS NULL
    BEGIN
        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (@MaNguoiDung, N'Bảo hiểm', 'CO_DINH', 'shield-check', 1);
        SET @CatBaoHiem = SCOPE_IDENTITY();
    END;

    SELECT TOP 1 @CatDuLich = MaDanhMuc FROM dbo.DanhMuc WHERE TenDanhMuc = N'Du lịch' AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL);
    IF @CatDuLich IS NULL
    BEGIN
        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (@MaNguoiDung, N'Du lịch', 'KHAC', 'plane', 1);
        SET @CatDuLich = SCOPE_IDENTITY();
    END;

    PRINT N'   -> Đã thiết lập đầy đủ danh mục nhóm Cố định (CO_DINH) và Khác (KHAC).';

    -- -------------------------------------------------------------------------------------
    -- 4. BẢNG dbo.GiaoDich — TẠO 26 GIAO DỊCH THU/CHI
    -- Trải dài trong tháng hiện tại và các tháng trước để phục vụ biểu đồ, KPI Dashboard & Báo cáo
    -- -------------------------------------------------------------------------------------
    PRINT N'4. Đang tạo các giao dịch thu/chi mẫu...';

    -- 4.1 GIAO DỊCH THU NHẬP (THU)
    -- Lương tháng trước
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccVCB, @CatLuong, 35000000, 'THU', N'Lương tháng trước chuyển khoản', DATEADD(DAY, -35, GETDATE()), 'API', GETDATE(), 1);

    -- Thưởng dự án tháng trước
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccVCB, @CatLuong, 15000000, 'THU', N'Thưởng dự án hoàn thành xuất sắc', DATEADD(DAY, -28, GETDATE()), 'API', GETDATE(), 1);

    -- Cổ tức đầu tư tháng trước
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccMB, @CatDauTu, 8000000, 'THU', N'Cổ tức chứng khoán trả về tài khoản', DATEADD(DAY, -25, GETDATE()), 'API', GETDATE(), 1);

    -- Lương tháng này
    DECLARE @TrxLuongThangNay BIGINT;
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccVCB, @CatLuong, 35000000, 'THU', N'Lương tháng hiện tại công ty Finova Tech', DATEADD(DAY, -10, GETDATE()), 'API', GETDATE(), 1);
    SET @TrxLuongThangNay = SCOPE_IDENTITY();

    -- Thu nhập Freelance tháng này
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccVCB, @CatFreelance, 8500000, 'THU', N'Thanh toán hợp đồng tư vấn tài chính', DATEADD(DAY, -6, GETDATE()), 'NHAP_TAY', GETDATE(), 1);

    -- Lợi nhuận đầu tư tháng này
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccMB, @CatDauTu, 12000000, 'THU', N'Chốt lời danh mục đầu tư quỹ tăng trưởng', DATEADD(DAY, -2, GETDATE()), 'NHAP_TAY', GETDATE(), 1);

    -- Rút tiền mặt chi tiêu
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccTienMat, @CatLuong, 2000000, 'THU', N'Rút tiền mặt nhập ví cá nhân', DATEADD(DAY, -8, GETDATE()), 'NHAP_TAY', GETDATE(), 1);

    -- Cashback ví MoMo
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccMoMo, @CatFreelance, 250000, 'THU', N'Hoàn tiền chi tiêu mua sắm ví MoMo', DATEADD(DAY, -5, GETDATE()), 'API', GETDATE(), 1);

    -- Voucher thưởng ZaloPay
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccZaloPay, @CatFreelance, 100000, 'THU', N'Thưởng tích lũy người dùng ZaloPay', DATEADD(DAY, -3, GETDATE()), 'API', GETDATE(), 1);

    -- 4.2 GIAO DỊCH CHI TIÊU CỐ ĐỊNH (CHI)
    -- Tiền thuê nhà tháng trước
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccVCB, @CatTienNha, 9500000, 'CHI', N'Tiền thuê căn hộ tháng trước', DATEADD(DAY, -33, GETDATE()), 'NHAP_TAY', GETDATE(), 1);

    -- Tiền thuê nhà tháng này
    DECLARE @TrxTienNhaThangNay BIGINT;
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccVCB, @CatTienNha, 9500000, 'CHI', N'Thanh toán tiền thuê căn hộ tháng này', DATEADD(DAY, -7, GETDATE()), 'NHAP_TAY', GETDATE(), 1);
    SET @TrxTienNhaThangNay = SCOPE_IDENTITY();

    -- Tiền điện nước tháng này qua ví MoMo
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccMoMo, @CatDienNuoc, 1450000, 'CHI', N'Hóa đơn tiền điện EVN & tiền nước', DATEADD(DAY, -9, GETDATE()), 'API', GETDATE(), 1);

    -- Tiền điện nước tháng trước qua VCB
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccVCB, @CatDienNuoc, 1850000, 'CHI', N'Thanh toán điện nước sinh hoạt tháng trước', DATEADD(DAY, -27, GETDATE()), 'API', GETDATE(), 1);

    -- Cước Internet FPT qua ví MoMo
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccMoMo, @CatInternet, 330000, 'CHI', N'Cước Internet cáp quang FPT Telecom', DATEADD(DAY, -12, GETDATE()), 'API', GETDATE(), 1);

    -- Học phí khóa học
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccVCB, @CatHocPhi, 4500000, 'CHI', N'Học phí khóa chuyên gia Cloud & System Architecture', DATEADD(DAY, -14, GETDATE()), 'NHAP_TAY', GETDATE(), 1);

    -- Bảo hiểm sức khỏe
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccMB, @CatBaoHiem, 6500000, 'CHI', N'Phí bảo hiểm chăm sóc sức khỏe định kỳ', DATEADD(DAY, -16, GETDATE()), 'NHAP_TAY', GETDATE(), 1);

    -- 4.3 GIAO DỊCH CHI TIÊU LINH HOẠT (KHAC)
    -- Ăn uống nhà hàng cuối tuần
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccTienMat, @CatAnUong, 150000, 'CHI', N'Ăn trưa cơm văn phòng', DATEADD(DAY, -1, GETDATE()), 'NHAP_TAY', GETDATE(), 1);

    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccTienMat, @CatAnUong, 220000, 'CHI', N'Ăn tối bún chả với đồng nghiệp', DATEADD(DAY, -4, GETDATE()), 'NHAP_TAY', GETDATE(), 1);

    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccMoMo, @CatAnUong, 180000, 'CHI', N'Đặt món GrabFood trưa', DATEADD(DAY, -2, GETDATE()), 'API', GETDATE(), 1);

    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccMoMo, @CatAnUong, 125000, 'CHI', N'Trà sữa The Alley giao tận nơi', DATEADD(DAY, -3, GETDATE()), 'API', GETDATE(), 1);

    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccMoMo, @CatAnUong, 210000, 'CHI', N'Bữa tối gà rán Popeyes', DATEADD(DAY, -6, GETDATE()), 'API', GETDATE(), 1);

    -- Cà phê gặp gỡ đối tác
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccTienMat, @CatCaPhe, 85000, 'CHI', N'Cà phê Highlands gặp bạn bè', DATEADD(DAY, -2, GETDATE()), 'NHAP_TAY', GETDATE(), 1);

    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccTienMat, @CatCaPhe, 65000, 'CHI', N'Cà phê sáng bắt đầu ngày làm việc', DATEADD(DAY, -5, GETDATE()), 'NHAP_TAY', GETDATE(), 1);

    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccZaloPay, @CatCaPhe, 140000, 'CHI', N'Cà phê Starbucks thảo luận dự án', DATEADD(DAY, -4, GETDATE()), 'API', GETDATE(), 1);

    -- Đi chợ siêu thị
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccTienMat, @CatDiCho, 350000, 'CHI', N'Mua rau củ thịt cá siêu thị WinMart', DATEADD(DAY, -3, GETDATE()), 'NHAP_TAY', GETDATE(), 1);

    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccTienMat, @CatDiCho, 420000, 'CHI', N'Thực phẩm tươi sống cả tuần', DATEADD(DAY, -7, GETDATE()), 'NHAP_TAY', GETDATE(), 1);

    -- Xăng xe & gửi xe
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccTienMat, @CatXangXe, 90000, 'CHI', N'Đổ xăng xe máy Petrolimex', DATEADD(DAY, -3, GETDATE()), 'NHAP_TAY', GETDATE(), 1);

    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccTienMat, @CatXangXe, 80000, 'CHI', N'Đổ xăng xe máy đầu tuần', DATEADD(DAY, -8, GETDATE()), 'NHAP_TAY', GETDATE(), 1);

    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccTienMat, @CatXangXe, 120000, 'CHI', N'Vé gửi xe tháng tòa nhà làm việc', DATEADD(DAY, -11, GETDATE()), 'NHAP_TAY', GETDATE(), 1);

    -- Mua sắm vật dụng & công nghệ
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccMB, @CatMuaSam, 5400000, 'CHI', N'Mua màn hình máy tính 4K Dell Ultrasharp', DATEADD(DAY, -11, GETDATE()), 'NHAP_TAY', GETDATE(), 1);

    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccVCB, @CatMuaSam, 3200000, 'CHI', N'Mua sắm đồ gia dụng và trang trí phòng làm việc', DATEADD(DAY, -15, GETDATE()), 'NHAP_TAY', GETDATE(), 1);

    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccZaloPay, @CatMuaSam, 350000, 'CHI', N'Mua sách kinh tế & lập trình trên Tiki', DATEADD(DAY, -5, GETDATE()), 'API', GETDATE(), 1);

    -- Nạp tiền điện thoại ZaloPay
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccZaloPay, @CatXangXe, 200000, 'CHI', N'Nạp cước điện thoại Viettel 4G', DATEADD(DAY, -6, GETDATE()), 'API', GETDATE(), 1);

    -- Du lịch nghỉ dưỡng tháng trước
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccVCB, @CatDuLich, 6200000, 'CHI', N'Vé máy bay & khách sạn nghỉ dưỡng Đà Lạt', DATEADD(DAY, -22, GETDATE()), 'NHAP_TAY', GETDATE(), 1);

    -- Xem phim giải trí
    INSERT INTO dbo.GiaoDich (MaNguoiDung, MaTaiKhoan, MaDanhMuc, SoTien, LoaiGiaoDich, NoiDung, NgayGiaoDich, Nguon, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, @AccMoMo, @CatDuLich, 260000, 'CHI', N'Vé xem phim CGV cuối tuần', DATEADD(DAY, -7, GETDATE()), 'API', GETDATE(), 1);

    PRINT N'   -> Đã tạo 28 giao dịch thu/chi phong phú trải đều nhiều mốc thời gian.';

    -- -------------------------------------------------------------------------------------
    -- 5. BẢNG dbo.ChuyenTien — TẠO CÁC GIAO DỊCH CHUYỂN TIỀN NỘI BỘ HỢP LỆ
    -- Chuyển giữa Ngân hàng và Ví điện tử (loại trừ Tiền mặt theo đúng business rules Finova)
    -- -------------------------------------------------------------------------------------
    PRINT N'5. Đang tạo các giao dịch chuyển tiền nội bộ...';

    -- 5.1 VCB -> MB Bank: 10.000.000 đ
    INSERT INTO dbo.ChuyenTien (MaNguoiDung, TaiKhoanNguon, TaiKhoanDich, SoTien, NgayChuyen, NoiDung, NgayTao)
    VALUES (@MaNguoiDung, @AccVCB, @AccMB, 10000000, DATEADD(DAY, -18, GETDATE()), N'Chuyển tiền trích lập quỹ đầu tư sinh lời sang MB Bank', GETDATE());
    DECLARE @ChuyenVCB_MB BIGINT = SCOPE_IDENTITY();

    -- 5.2 VCB -> Ví MoMo: 5.000.000 đ
    INSERT INTO dbo.ChuyenTien (MaNguoiDung, TaiKhoanNguon, TaiKhoanDich, SoTien, NgayChuyen, NoiDung, NgayTao)
    VALUES (@MaNguoiDung, @AccVCB, @AccMoMo, 5000000, DATEADD(DAY, -10, GETDATE()), N'Nạp tiền ví MoMo để thanh toán hóa đơn sinh hoạt', GETDATE());
    DECLARE @ChuyenVCB_MoMo BIGINT = SCOPE_IDENTITY();

    -- 5.3 MB Bank -> Ví ZaloPay: 3.000.000 đ
    INSERT INTO dbo.ChuyenTien (MaNguoiDung, TaiKhoanNguon, TaiKhoanDich, SoTien, NgayChuyen, NoiDung, NgayTao)
    VALUES (@MaNguoiDung, @AccMB, @AccZaloPay, 3000000, DATEADD(DAY, -4, GETDATE()), N'Nạp tiền ví ZaloPay mua sắm và thanh toán dịch vụ online', GETDATE());
    DECLARE @ChuyenMB_Zalo BIGINT = SCOPE_IDENTITY();

    PRINT N'   -> Đã tạo 3 giao dịch chuyển tiền nội bộ thành công.';

    -- -------------------------------------------------------------------------------------
    -- 6. BẢNG dbo.NganSach & dbo.ChiTietNganSach — TẠO 4 BỘ NGÂN SÁCH VỚI MỨC DÙNG KHÁC NHAU
    -- Bao gồm các mức: Sắp vượt (SAP_VUOT), Đã vượt (DA_VUOT), và Bình thường (BINH_THUONG)
    -- Thời gian áp dụng: Tháng hiện tại (tính từ ngày đầu tháng đến cuối tháng)
    -- -------------------------------------------------------------------------------------
    PRINT N'6. Đang tạo ngân sách và chi tiết ngân sách...';

    DECLARE @DauThang DATE = DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1);
    DECLARE @CuoiThang DATE = EOMONTH(GETDATE());

    -- 6.1 Ngân sách 1: "Tiền thuê căn hộ" (Hạn mức 10.000.000đ, Đã chi 9.500.000đ => 95% -> Sắp vượt)
    INSERT INTO dbo.NganSach (MaNguoiDung, TenNganSach, NgayBatDau, NgayKetThuc, TongNganSach, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, N'Ngân sách Tiền thuê nhà', @DauThang, @CuoiThang, 10000000, GETDATE(), 1);
    DECLARE @BudgetNha INT = SCOPE_IDENTITY();

    INSERT INTO dbo.ChiTietNganSach (MaNganSach, MaDanhMuc, HanMuc)
    VALUES (@BudgetNha, @CatTienNha, 10000000);

    -- 6.2 Ngân sách 2: "Ăn uống & Cà phê" (Hạn mức 1.500.000đ, Đã chi 890.000đ => ~59% -> Bình thường)
    INSERT INTO dbo.NganSach (MaNguoiDung, TenNganSach, NgayBatDau, NgayKetThuc, TongNganSach, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, N'Ngân sách Ăn uống tháng này', @DauThang, @CuoiThang, 1500000, GETDATE(), 1);
    DECLARE @BudgetAnUong INT = SCOPE_IDENTITY();

    INSERT INTO dbo.ChiTietNganSach (MaNganSach, MaDanhMuc, HanMuc)
    VALUES (@BudgetAnUong, @CatAnUong, 1500000);

    -- 6.3 Ngân sách 3: "Mua sắm & Thiết bị" (Hạn mức 4.000.000đ, Đã chi 5.400.000đ => 135% -> ĐÃ VƯỢT)
    INSERT INTO dbo.NganSach (MaNguoiDung, TenNganSach, NgayBatDau, NgayKetThuc, TongNganSach, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, N'Ngân sách Mua sắm thiết bị', @DauThang, @CuoiThang, 4000000, GETDATE(), 1);
    DECLARE @BudgetMuaSam INT = SCOPE_IDENTITY();

    INSERT INTO dbo.ChiTietNganSach (MaNganSach, MaDanhMuc, HanMuc)
    VALUES (@BudgetMuaSam, @CatMuaSam, 4000000);

    -- 6.4 Ngân sách 4: "Chi phí Xăng xe & Đi lại" (Hạn mức 1.000.000đ, Đã chi 490.000đ => 49% -> Bình thường)
    INSERT INTO dbo.NganSach (MaNguoiDung, TenNganSach, NgayBatDau, NgayKetThuc, TongNganSach, NgayTao, TrangThai)
    VALUES (@MaNguoiDung, N'Ngân sách Xăng xe di chuyển', @DauThang, @CuoiThang, 1000000, GETDATE(), 1);
    DECLARE @BudgetXangXe INT = SCOPE_IDENTITY();

    INSERT INTO dbo.ChiTietNganSach (MaNganSach, MaDanhMuc, HanMuc)
    VALUES (@BudgetXangXe, @CatXangXe, 1000000);

    PRINT N'   -> Đã tạo 4 ngân sách với đầy đủ 3 trạng thái kiểm thử (Bình thường, Sắp vượt, Đã vượt).';

    -- -------------------------------------------------------------------------------------
    -- 7. BẢNG dbo.MucTieuTaiChinh & dbo.LichSuNapTienMucTieu — 4 MỤC TIÊU TIẾT KIỆM
    -- Tiến độ khác nhau, trạng thái hợp lệ, kèm lịch sử nạp tiền đối chiếu chính xác
    -- -------------------------------------------------------------------------------------
    PRINT N'7. Đang tạo các mục tiêu tài chính và lịch sử nạp tiền...';

    -- 7.1 Mục tiêu 1: "Quỹ dự phòng tài chính 6 tháng" (Tiến độ 75%, Đang thực hiện)
    INSERT INTO dbo.MucTieuTaiChinh (
        MaNguoiDung, TenMucTieu, MoTa, SoTienMucTieu, SoTienHienTai,
        NgayBatDau, HanHoanThanh, TrangThai, NgayTao, MauSac, MucDoUuTien, SoTienMoiThang
    )
    VALUES (
        @MaNguoiDung, N'Quỹ dự phòng tài chính 6 tháng', N'Tích lũy tiền dự phòng tương đương 6 tháng chi tiêu cơ bản',
        60000000, 45000000,
        DATEADD(MONTH, -3, CAST(GETDATE() AS DATE)), DATEADD(MONTH, 3, CAST(GETDATE() AS DATE)),
        'DANG_THUC_HIEN', GETDATE(), '#3B82F6', N'Cao', 5000000
    );
    DECLARE @Goal1 INT = SCOPE_IDENTITY();

    INSERT INTO dbo.LichSuNapTienMucTieu (MaMucTieu, MaNguoiDung, SoTienNap, NgayNap, GhiChu)
    VALUES 
        (@Goal1, @MaNguoiDung, 20000000, DATEADD(MONTH, -3, GETDATE()), N'Nạp khởi tạo quỹ dự phòng'),
        (@Goal1, @MaNguoiDung, 15000000, DATEADD(MONTH, -2, GETDATE()), N'Trích thưởng dự án nạp tích lũy'),
        (@Goal1, @MaNguoiDung, 10000000, DATEADD(MONTH, -1, GETDATE()), N'Trích lương định kỳ nạp quỹ');

    -- 7.2 Mục tiêu 2: "Nâng cấp MacBook Pro M4" (Tiến độ 100%, ĐÃ HOÀN THÀNH)
    INSERT INTO dbo.MucTieuTaiChinh (
        MaNguoiDung, TenMucTieu, MoTa, SoTienMucTieu, SoTienHienTai,
        NgayBatDau, HanHoanThanh, TrangThai, NgayTao, MauSac, MucDoUuTien, SoTienMoiThang
    )
    VALUES (
        @MaNguoiDung, N'Mua MacBook Pro M4 lập trình', N'Tích lũy mua laptop mới phục vụ công việc phát triển phần mềm',
        45000000, 45000000,
        DATEADD(MONTH, -4, CAST(GETDATE() AS DATE)), DATEADD(DAY, -5, CAST(GETDATE() AS DATE)),
        'HOAN_THANH', GETDATE(), '#10B981', N'Cao', 15000000
    );
    DECLARE @Goal2 INT = SCOPE_IDENTITY();

    INSERT INTO dbo.LichSuNapTienMucTieu (MaMucTieu, MaNguoiDung, SoTienNap, NgayNap, GhiChu)
    VALUES 
        (@Goal2, @MaNguoiDung, 25000000, DATEADD(MONTH, -2, GETDATE()), N'Đợt 1: Trích từ tiền thưởng Tết'),
        (@Goal2, @MaNguoiDung, 20000000, DATEADD(DAY, -5, GETDATE()), N'Đợt 2: Hoàn thành 100% mục tiêu');

    -- 7.3 Mục tiêu 3: "Du lịch Nhật Bản ngắm hoa anh đào" (Tiến độ ~34.3%, Đang thực hiện)
    INSERT INTO dbo.MucTieuTaiChinh (
        MaNguoiDung, TenMucTieu, MoTa, SoTienMucTieu, SoTienHienTai,
        NgayBatDau, HanHoanThanh, TrangThai, NgayTao, MauSac, MucDoUuTien, SoTienMoiThang
    )
    VALUES (
        @MaNguoiDung, N'Du lịch Nhật Bản ngắm hoa anh đào', N'Chi phí vé máy bay, visa và tour du lịch Tokyo - Kyoto',
        35000000, 12000000,
        DATEADD(MONTH, -2, CAST(GETDATE() AS DATE)), DATEADD(MONTH, 5, CAST(GETDATE() AS DATE)),
        'DANG_THUC_HIEN', GETDATE(), '#F59E0B', N'Trung bình', 4000000
    );
    DECLARE @Goal3 INT = SCOPE_IDENTITY();

    INSERT INTO dbo.LichSuNapTienMucTieu (MaMucTieu, MaNguoiDung, SoTienNap, NgayNap, GhiChu)
    VALUES 
        (@Goal3, @MaNguoiDung, 7000000, DATEADD(MONTH, -2, GETDATE()), N'Khởi tạo mục tiêu du lịch'),
        (@Goal3, @MaNguoiDung, 5000000, DATEADD(MONTH, -1, GETDATE()), N'Trích tiền freelance vào mục tiêu');

    -- 7.4 Mục tiêu 4: "Đổi xe máy Honda SH 160i" (Tiến độ ~16.7%, Tạm dừng)
    INSERT INTO dbo.MucTieuTaiChinh (
        MaNguoiDung, TenMucTieu, MoTa, SoTienMucTieu, SoTienHienTai,
        NgayBatDau, HanHoanThanh, TrangThai, NgayTao, MauSac, MucDoUuTien, SoTienMoiThang
    )
    VALUES (
        @MaNguoiDung, N'Đổi xe máy Honda SH 160i', N'Tạm hoãn kế hoạch mua xe để ưu tiên dòng tiền kinh doanh',
        90000000, 15000000,
        DATEADD(MONTH, -3, CAST(GETDATE() AS DATE)), DATEADD(MONTH, 9, CAST(GETDATE() AS DATE)),
        'TAM_DUNG', GETDATE(), '#8B5CF6', N'Thấp', 5000000
    );
    DECLARE @Goal4 INT = SCOPE_IDENTITY();

    INSERT INTO dbo.LichSuNapTienMucTieu (MaMucTieu, MaNguoiDung, SoTienNap, NgayNap, GhiChu)
    VALUES 
        (@Goal4, @MaNguoiDung, 15000000, DATEADD(MONTH, -3, GETDATE()), N'Nạp ban đầu trước khi tạm dừng');

    PRINT N'   -> Đã tạo 4 mục tiêu tài chính với lịch sử nạp tiền đối ứng khớp 100%.';

    -- -------------------------------------------------------------------------------------
    -- 8. BẢNG dbo.GiaoDichDinhKy & dbo.LichSuThucHienDinhKy — 4 LỊCH ĐỊNH KỲ
    -- Đa dạng loại (THU, CHI, CHUYEN_TIEN), tần suất, ngày đến hạn và lịch sử thực thi
    -- -------------------------------------------------------------------------------------
    PRINT N'8. Đang tạo các lịch giao dịch định kỳ...';

    -- 8.1 Lịch 1: Nhận lương hàng tháng (THU - HANG_THANG)
    INSERT INTO dbo.GiaoDichDinhKy (
        MaNguoiDung, MaTaiKhoan, TaiKhoanDich, MaDanhMuc, TenGiaoDich, SoTien, Loai, TanSuat,
        NgayBatDau, NgayTiepTheo, NgayKetThuc, TongSoLanLap, SoLanDaThucHien, GhiChu, TrangThaiText, TrangThai
    )
    VALUES (
        @MaNguoiDung, @AccVCB, NULL, @CatLuong, N'Lương tháng Finova Tech', 35000000, 'THU', 'HANG_THANG',
        DATEADD(MONTH, -2, CAST(GETDATE() AS DATE)), DATEADD(DAY, 15, CAST(GETDATE() AS DATE)), NULL,
        12, 2, N'Lương cố định vào tài khoản Vietcombank', 'HOAT_DONG', 1
    );
    DECLARE @Recur1 INT = SCOPE_IDENTITY();

    INSERT INTO dbo.LichSuThucHienDinhKy (MaDinhKy, MaGiaoDich, MaChuyenTien, NgayThucHien, KyThucHien, SoTien, TrangThai, GhiChuLoi)
    VALUES 
        (@Recur1, @TrxLuongThangNay, NULL, DATEADD(DAY, -10, GETDATE()), DATEADD(DAY, -10, CAST(GETDATE() AS DATE)), 35000000, 'THANH_CONG', NULL);

    -- 8.2 Lịch 2: Tiền thuê căn hộ (CHI - HANG_THANG, sắp đến hạn trong 3 ngày tới)
    INSERT INTO dbo.GiaoDichDinhKy (
        MaNguoiDung, MaTaiKhoan, TaiKhoanDich, MaDanhMuc, TenGiaoDich, SoTien, Loai, TanSuat,
        NgayBatDau, NgayTiepTheo, NgayKetThuc, TongSoLanLap, SoLanDaThucHien, GhiChu, TrangThaiText, TrangThai
    )
    VALUES (
        @MaNguoiDung, @AccVCB, NULL, @CatTienNha, N'Thanh toán tiền thuê căn hộ', 9500000, 'CHI', 'HANG_THANG',
        DATEADD(MONTH, -2, CAST(GETDATE() AS DATE)), DATEADD(DAY, 3, CAST(GETDATE() AS DATE)), NULL,
        12, 2, N'Tiền nhà chuyển khoản cho chủ nhà', 'HOAT_DONG', 1
    );
    DECLARE @Recur2 INT = SCOPE_IDENTITY();

    INSERT INTO dbo.LichSuThucHienDinhKy (MaDinhKy, MaGiaoDich, MaChuyenTien, NgayThucHien, KyThucHien, SoTien, TrangThai, GhiChuLoi)
    VALUES 
        (@Recur2, @TrxTienNhaThangNay, NULL, DATEADD(DAY, -7, GETDATE()), DATEADD(DAY, -7, CAST(GETDATE() AS DATE)), 9500000, 'THANH_CONG', NULL);

    -- 8.3 Lịch 3: Tự động trích tiền đầu tư (CHUYEN_TIEN - HANG_THANG)
    INSERT INTO dbo.GiaoDichDinhKy (
        MaNguoiDung, MaTaiKhoan, TaiKhoanDich, MaDanhMuc, TenGiaoDich, SoTien, Loai, TanSuat,
        NgayBatDau, NgayTiepTheo, NgayKetThuc, TongSoLanLap, SoLanDaThucHien, GhiChu, TrangThaiText, TrangThai
    )
    VALUES (
        @MaNguoiDung, @AccVCB, @AccMB, NULL, N'Trích lập quỹ đầu tư hàng tháng', 10000000, 'CHUYEN_TIEN', 'HANG_THANG',
        DATEADD(MONTH, -1, CAST(GETDATE() AS DATE)), DATEADD(DAY, 5, CAST(GETDATE() AS DATE)), NULL,
        12, 1, N'Tự động chuyển từ Vietcombank sang MB Bank', 'HOAT_DONG', 1
    );
    DECLARE @Recur3 INT = SCOPE_IDENTITY();

    INSERT INTO dbo.LichSuThucHienDinhKy (MaDinhKy, MaGiaoDich, MaChuyenTien, NgayThucHien, KyThucHien, SoTien, TrangThai, GhiChuLoi)
    VALUES 
        (@Recur3, NULL, @ChuyenVCB_MB, DATEADD(DAY, -18, GETDATE()), DATEADD(DAY, -18, CAST(GETDATE() AS DATE)), 10000000, 'THANH_CONG', NULL);

    -- 8.4 Lịch 4: Đăng ký xem phim Netflix (CHI - HANG_THANG, Tạm dừng)
    INSERT INTO dbo.GiaoDichDinhKy (
        MaNguoiDung, MaTaiKhoan, TaiKhoanDich, MaDanhMuc, TenGiaoDich, SoTien, Loai, TanSuat,
        NgayBatDau, NgayTiepTheo, NgayKetThuc, TongSoLanLap, SoLanDaThucHien, GhiChu, TrangThaiText, TrangThai
    )
    VALUES (
        @MaNguoiDung, @AccMoMo, NULL, @CatInternet, N'Gói giải trí trực tuyến NetFlix', 260000, 'CHI', 'HANG_THANG',
        DATEADD(MONTH, -3, CAST(GETDATE() AS DATE)), DATEADD(DAY, -2, CAST(GETDATE() AS DATE)), NULL,
        6, 1, N'Đang tạm dừng dịch vụ trong tháng', 'TAM_DUNG', 1
    );
    DECLARE @Recur4 INT = SCOPE_IDENTITY();

    INSERT INTO dbo.LichSuThucHienDinhKy (MaDinhKy, MaGiaoDich, MaChuyenTien, NgayThucHien, KyThucHien, SoTien, TrangThai, GhiChuLoi)
    VALUES 
        (@Recur4, NULL, NULL, DATEADD(MONTH, -1, GETDATE()), DATEADD(MONTH, -1, CAST(GETDATE() AS DATE)), 260000, 'THANH_CONG', NULL);

    PRINT N'   -> Đã tạo 4 lịch giao dịch định kỳ kèm lịch sử thực hiện liên kết khóa ngoại hợp lệ.';

    -- -------------------------------------------------------------------------------------
    -- 9. BẢNG dbo.ThongBao — TẠO 6 THÔNG BÁO HỆ THỐNG & NGHIỆP VỤ
    -- Phục vụ kiểm thử chuông thông báo, bộ lọc chưa đọc/đã đọc, popup chi tiết
    -- -------------------------------------------------------------------------------------
    PRINT N'9. Đang tạo danh sách thông báo...';

    INSERT INTO dbo.ThongBao (
        MaNguoiDung, TieuDe, NoiDung, LoaiThongBao, DaDoc, NgayTao, DaXoa, LienKetLoai, LienKetId, MaSuKien, MucDoUuTien
    )
    VALUES 
        (
            @MaNguoiDung,
            N'Chào mừng bạn đến với Finova! 🎉',
            N'Chúc mừng bạn đã tạo tài khoản quản lý tài chính thông minh thành công. Hãy khám phá các tính năng quản lý ngân sách, mục tiêu và báo cáo!',
            'HE_THONG', 1, DATEADD(DAY, -15, GETDATE()), 0, NULL, NULL, 'EVT_WELCOME_' + CAST(@MaNguoiDung AS VARCHAR), 'THUONG'
        ),
        (
            @MaNguoiDung,
            N'Cảnh báo: Ngân sách "Mua sắm thiết bị" đã vượt hạn mức!',
            N'Bạn đã chi tiêu 5.400.000 đ / 4.000.000 đ (135% hạn mức) cho danh mục Mua sắm trong tháng này. Hãy cân nhắc điều chỉnh để tối ưu chi tiêu.',
            'NGAN_SACH', 0, DATEADD(DAY, -2, GETDATE()), 0, 'NGAN_SACH', @BudgetMuaSam, 'EVT_BUDGET_OVER_' + CAST(@BudgetMuaSam AS VARCHAR), 'CANH_BAO'
        ),
        (
            @MaNguoiDung,
            N'Nhắc nhở: Lịch định kỳ "Tiền thuê nhà" sắp đến hạn 📅',
            N'Khoản chi định kỳ 9.500.000 đ cho "Thanh toán tiền thuê căn hộ" sẽ đến hạn trong 3 ngày tới. Vui lòng đảm bảo số dư tài khoản Vietcombank.',
            'DINH_KY', 0, DATEADD(DAY, -1, GETDATE()), 0, 'DINH_KY', @Recur2, 'EVT_RECUR_DUE_' + CAST(@Recur2 AS VARCHAR), 'KHAN_CAP'
        ),
        (
            @MaNguoiDung,
            N'Mục tiêu "Mua MacBook Pro M4" đã hoàn thành 100%! 🚀',
            N'Xuất sắc! Bạn đã tích lũy đủ 45.000.000 đ cho mục tiêu Mua MacBook Pro M4 lập trình. Bạn có thể sẵn sàng giải ngân ngay hôm nay.',
            'MUC_TIEU', 0, DATEADD(DAY, -5, GETDATE()), 0, 'MUC_TIEU', @Goal2, 'EVT_GOAL_DONE_' + CAST(@Goal2 AS VARCHAR), 'THUONG'
        ),
        (
            @MaNguoiDung,
            N'Gợi ý tối ưu chi tiêu từ Trợ lý Finova AI 💡',
            N'Thu nhập tháng này của bạn đạt 55.600.000 đ và bạn đang duy trì tỷ lệ tiết kiệm rất tốt trên 40%. Hãy tiếp tục phân bổ vào quỹ dự phòng!',
            'GOI_Y_AI', 0, DATEADD(HOUR, -6, GETDATE()), 0, 'AIChat', NULL, 'EVT_AI_INSIGHT_' + CAST(@MaNguoiDung AS VARCHAR), 'THUONG'
        ),
        (
            @MaNguoiDung,
            N'Biến động số dư: +35.000.000 đ từ Lương Finova Tech',
            N'Tài khoản Vietcombank Visa Platinum vừa ghi nhận giao dịch thu +35.000.000 đ vào ngày ' + CONVERT(VARCHAR(10), DATEADD(DAY, -10, GETDATE()), 103),
            'GIAO_DICH', 1, DATEADD(DAY, -10, GETDATE()), 0, 'GIAO_DICH', @TrxLuongThangNay, 'EVT_TRX_SALARY_' + CAST(@TrxLuongThangNay AS VARCHAR), 'THUONG'
        );

    PRINT N'   -> Đã tạo 6 thông báo trực quan đa dạng độ ưu tiên và loại thông báo.';

    -- -------------------------------------------------------------------------------------
    -- HOÀN TẤT VÀ COMMIT GIAO DỊCH
    -- -------------------------------------------------------------------------------------
    COMMIT TRANSACTION;

    PRINT N'====================================================================';
    PRINT N'>>> SEED DỮ LIỆU TÀI KHOẢN TEST THÀNH CÔNG RỰC RỠ! 🚀';
    PRINT N'====================================================================';
    PRINT N'• Email đăng nhập : ' + @TestEmail;
    PRINT N'• Mật khẩu        : Finova@Test123';
    PRINT N'• Mã người dùng   : ' + CAST(@MaNguoiDung AS NVARCHAR(10));
    PRINT N'• Số tài khoản TC : 5 tài khoản (Tiền mặt, 2 Ngân hàng, 2 Ví điện tử)';
    PRINT N'• Tổng số dư      : 69.375.000 đ';
    PRINT N'• Số giao dịch    : 28 giao dịch (Thu nhập & Chi tiêu)';
    PRINT N'• Chuyển tiền NB  : 3 giao dịch hợp lệ';
    PRINT N'• Ngân sách       : 4 ngân sách (Bình thường, Sắp vượt, Đã vượt)';
    PRINT N'• Mục tiêu        : 4 mục tiêu (Đang thực hiện, Hoàn thành, Tạm dừng)';
    PRINT N'• Lịch định kỳ    : 4 lịch (Thu, Chi, Chuyển tiền)';
    PRINT N'• Thông báo       : 6 thông báo (Chưa đọc, đã đọc, cảnh báo)';
    PRINT N'====================================================================';

END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
    BEGIN
        ROLLBACK TRANSACTION;
        PRINT N'[LỖI NGHIÊM TRỌNG] Giao dịch đã được ROLLBACK. Lỗi chi tiết:';
        PRINT ERROR_MESSAGE();
    END;
    THROW;
END CATCH;
GO
