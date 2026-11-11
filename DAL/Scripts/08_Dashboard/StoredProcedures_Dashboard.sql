-- =====================================================================
-- HỆ THỐNG STORED PROCEDURES CHO CHỨC NĂNG DASHBOARD / TỔNG QUAN FINOVA
-- Database: QuanLyTaiChinhAI
-- =====================================================================

USE [QuanLyTaiChinhAI]
GO

-- 1. SP: sp_Dashboard_ThongKeTongQuan
CREATE OR ALTER PROCEDURE dbo.sp_Dashboard_ThongKeTongQuan
    @MaNguoiDung INT,
    @Thang INT = NULL,
    @Nam INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Thang IS NULL SET @Thang = MONTH(GETDATE());
    IF @Nam IS NULL SET @Nam = YEAR(GETDATE());

    DECLARE @ThangTruoc INT, @NamTruoc INT;
    IF @Thang = 1
    BEGIN
        SET @ThangTruoc = 12;
        SET @NamTruoc = @Nam - 1;
    END
    ELSE
    BEGIN
        SET @ThangTruoc = @Thang - 1;
        SET @NamTruoc = @Nam;
    END

    -- 1. Tổng số dư hiện tại của tất cả tài khoản đang hoạt động
    DECLARE @TongSoDu DECIMAL(18, 2);
    SELECT @TongSoDu = ISNULL(SUM(SoDu), 0)
    FROM dbo.TaiKhoanTaiChinh
    WHERE MaNguoiDung = @MaNguoiDung AND TrangThai = 1;

    -- 2. Thu nhập tháng hiện tại
    DECLARE @TongThu DECIMAL(18, 2);
    SELECT @TongThu = ISNULL(SUM(SoTien), 0)
    FROM dbo.GiaoDich
    WHERE MaNguoiDung = @MaNguoiDung
      AND LoaiGiaoDich = 'THU'
      AND TrangThai = 1
      AND MONTH(NgayGiaoDich) = @Thang
      AND YEAR(NgayGiaoDich) = @Nam;

    -- 3. Chi tiêu tháng hiện tại
    DECLARE @TongChi DECIMAL(18, 2);
    SELECT @TongChi = ISNULL(SUM(SoTien), 0)
    FROM dbo.GiaoDich
    WHERE MaNguoiDung = @MaNguoiDung
      AND LoaiGiaoDich = 'CHI'
      AND TrangThai = 1
      AND MONTH(NgayGiaoDich) = @Thang
      AND YEAR(NgayGiaoDich) = @Nam;

    -- 4. Tiết kiệm tháng hiện tại
    DECLARE @TietKiem DECIMAL(18, 2);
    SET @TietKiem = @TongThu - @TongChi;

    -- 5. Thu nhập tháng trước
    DECLARE @TongThuKyTruoc DECIMAL(18, 2);
    SELECT @TongThuKyTruoc = ISNULL(SUM(SoTien), 0)
    FROM dbo.GiaoDich
    WHERE MaNguoiDung = @MaNguoiDung
      AND LoaiGiaoDich = 'THU'
      AND TrangThai = 1
      AND MONTH(NgayGiaoDich) = @ThangTruoc
      AND YEAR(NgayGiaoDich) = @NamTruoc;

    -- 6. Chi tiêu tháng trước
    DECLARE @TongChiKyTruoc DECIMAL(18, 2);
    SELECT @TongChiKyTruoc = ISNULL(SUM(SoTien), 0)
    FROM dbo.GiaoDich
    WHERE MaNguoiDung = @MaNguoiDung
      AND LoaiGiaoDich = 'CHI'
      AND TrangThai = 1
      AND MONTH(NgayGiaoDich) = @ThangTruoc
      AND YEAR(NgayGiaoDich) = @NamTruoc;

    -- 7. Tiết kiệm tháng trước
    DECLARE @TietKiemKyTruoc DECIMAL(18, 2);
    SET @TietKiemKyTruoc = @TongThuKyTruoc - @TongChiKyTruoc;

    -- 8. Tổng số dư ước tính kỳ trước
    DECLARE @TongSoDuKyTruoc DECIMAL(18, 2);
    SET @TongSoDuKyTruoc = @TongSoDu - (@TongThu - @TongChi);

    SELECT 
        @TongSoDu AS TongSoDu,
        @TongSoDuKyTruoc AS TongSoDuKyTruoc,
        @TongThu AS TongThu,
        @TongThuKyTruoc AS TongThuKyTruoc,
        @TongChi AS TongChi,
        @TongChiKyTruoc AS TongChiKyTruoc,
        @TietKiem AS TietKiem,
        @TietKiemKyTruoc AS TietKiemKyTruoc;
END
GO

-- 2. SP: sp_Dashboard_ThuChiTheoThang
CREATE OR ALTER PROCEDURE dbo.sp_Dashboard_ThuChiTheoThang
    @MaNguoiDung INT,
    @SoThang INT = 6
AS
BEGIN
    SET NOCOUNT ON;

    IF @SoThang IS NULL OR @SoThang <= 0 SET @SoThang = 6;
    IF @SoThang > 24 SET @SoThang = 24;

    ;WITH MonthSeries AS (
        SELECT 
            0 AS Offset,
            DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1) AS ThangDau
        UNION ALL
        SELECT 
            Offset + 1,
            DATEADD(month, -1, ThangDau)
        FROM MonthSeries
        WHERE Offset + 1 < @SoThang
    )
    SELECT 
        YEAR(m.ThangDau) AS Nam,
        MONTH(m.ThangDau) AS Thang,
        N'T' + CAST(MONTH(m.ThangDau) AS NVARCHAR(2)) AS NhanThang,
        ISNULL(SUM(CASE WHEN g.LoaiGiaoDich = 'THU' THEN g.SoTien ELSE 0 END), 0) AS TongThu,
        ISNULL(SUM(CASE WHEN g.LoaiGiaoDich = 'CHI' THEN g.SoTien ELSE 0 END), 0) AS TongChi
    FROM MonthSeries m
    LEFT JOIN dbo.GiaoDich g ON g.MaNguoiDung = @MaNguoiDung
        AND g.TrangThai = 1
        AND YEAR(g.NgayGiaoDich) = YEAR(m.ThangDau)
        AND MONTH(g.NgayGiaoDich) = MONTH(m.ThangDau)
    GROUP BY YEAR(m.ThangDau), MONTH(m.ThangDau)
    ORDER BY YEAR(m.ThangDau) ASC, MONTH(m.ThangDau) ASC
    OPTION (MAXRECURSION 100);
END
GO

-- 3. SP: sp_Dashboard_ChiTieuTheoDanhMuc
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
        ISNULL(SUM(g.SoTien), 0) AS TongChi
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND g.LoaiGiaoDich = 'CHI'
      AND g.TrangThai = 1
      AND MONTH(g.NgayGiaoDich) = @Thang
      AND YEAR(g.NgayGiaoDich) = @Nam
    GROUP BY ISNULL(d.TenDanhMuc, N'Khác'), ISNULL(d.BieuTuong, '📦')
    ORDER BY TongChi DESC;
END
GO

-- 4. SP: sp_Dashboard_GiaoDichGanDay
CREATE OR ALTER PROCEDURE dbo.sp_Dashboard_GiaoDichGanDay
    @MaNguoiDung INT,
    @SoLuong INT = 5
AS
BEGIN
    SET NOCOUNT ON;

    IF @SoLuong IS NULL OR @SoLuong <= 0 SET @SoLuong = 5;

    SELECT TOP (@SoLuong)
        g.MaGiaoDich,
        g.NgayGiaoDich,
        ISNULL(g.NoiDung, d.TenDanhMuc) AS NoiDung,
        ISNULL(d.TenDanhMuc, N'Chung') AS TenDanhMuc,
        ISNULL(d.BieuTuong, CASE WHEN g.LoaiGiaoDich = 'THU' THEN '💵' ELSE '💸' END) AS BieuTuong,
        ISNULL(t.TenTaiKhoan, N'Tài khoản') AS TenTaiKhoan,
        g.LoaiGiaoDich,
        g.SoTien
    FROM dbo.GiaoDich g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    LEFT JOIN dbo.TaiKhoanTaiChinh t ON g.MaTaiKhoan = t.MaTaiKhoan
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND g.TrangThai = 1
    ORDER BY g.NgayGiaoDich DESC, g.MaGiaoDich DESC;
END
GO

-- 5. SP: sp_Dashboard_ChiTieuTheoNgay
CREATE OR ALTER PROCEDURE dbo.sp_Dashboard_ChiTieuTheoNgay
    @MaNguoiDung INT,
    @NgayBatDau DATE = NULL,
    @NgayKetThuc DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @NgayBatDau IS NULL
    BEGIN
        DECLARE @Today DATE = CAST(GETDATE() AS DATE);
        SET @NgayBatDau = DATEADD(DAY, -((DATEPART(WEEKDAY, @Today) + @@DATEFIRST - 2) % 7), @Today);
    END

    IF @NgayKetThuc IS NULL
    BEGIN
        SET @NgayKetThuc = DATEADD(DAY, 6, @NgayBatDau);
    END

    ;WITH DaySeries AS (
        SELECT 0 AS DayOffset, @NgayBatDau AS Ngay
        UNION ALL
        SELECT DayOffset + 1, DATEADD(DAY, 1, Ngay)
        FROM DaySeries
        WHERE DayOffset + 1 <= DATEDIFF(DAY, @NgayBatDau, @NgayKetThuc)
    )
    SELECT 
        d.Ngay,
        CASE ((DATEPART(WEEKDAY, d.Ngay) + @@DATEFIRST - 1) % 7)
            WHEN 1 THEN 'T2'
            WHEN 2 THEN 'T3'
            WHEN 3 THEN 'T4'
            WHEN 4 THEN 'T5'
            WHEN 5 THEN 'T6'
            WHEN 6 THEN 'T7'
            WHEN 0 THEN 'CN'
        END AS ThuTrongTuan,
        ISNULL(SUM(g.SoTien), 0) AS TongChi
    FROM DaySeries d
    LEFT JOIN dbo.GiaoDich g ON g.MaNguoiDung = @MaNguoiDung
        AND g.LoaiGiaoDich = 'CHI'
        AND g.TrangThai = 1
        AND CAST(g.NgayGiaoDich AS DATE) = d.Ngay
    GROUP BY d.Ngay
    ORDER BY d.Ngay ASC
    OPTION (MAXRECURSION 10);
END
GO

-- 6. SP: sp_Dashboard_MucTieuTieuBieu
CREATE OR ALTER PROCEDURE dbo.sp_Dashboard_MucTieuTieuBieu
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1
        m.MaMucTieu,
        m.TenMucTieu,
        m.SoTienMucTieu,
        m.SoTienHienTai,
        m.HanHoanThanh,
        m.TrangThai
    FROM dbo.MucTieuTaiChinh m
    WHERE m.MaNguoiDung = @MaNguoiDung
      AND m.TrangThai <> 'DA_HOAN_THANH'
    ORDER BY m.HanHoanThanh ASC, m.MaMucTieu DESC;
END
GO

-- 7. SP: sp_Dashboard_DanhSachMucTieu
CREATE OR ALTER PROCEDURE dbo.sp_Dashboard_DanhSachMucTieu
    @MaNguoiDung INT,
    @SoLuong INT = 3
AS
BEGIN
    SET NOCOUNT ON;

    IF @SoLuong IS NULL OR @SoLuong <= 0 SET @SoLuong = 3;

    SELECT TOP (@SoLuong)
        m.MaMucTieu,
        m.TenMucTieu,
        m.SoTienMucTieu,
        m.SoTienHienTai,
        m.HanHoanThanh,
        m.TrangThai
    FROM dbo.MucTieuTaiChinh m
    WHERE m.MaNguoiDung = @MaNguoiDung
    ORDER BY 
        CASE WHEN m.TrangThai = 'DANG_THUC_HIEN' THEN 0 ELSE 1 END,
        m.HanHoanThanh ASC,
        m.MaMucTieu DESC;
END
GO

-- 8. SP: sp_Dashboard_NganSachHienTai
CREATE OR ALTER PROCEDURE dbo.sp_Dashboard_NganSachHienTai
    @MaNguoiDung INT,
    @Thang INT = NULL,
    @Nam INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Thang IS NULL SET @Thang = MONTH(GETDATE());
    IF @Nam IS NULL SET @Nam = YEAR(GETDATE());

    SELECT 
        c.MaChiTiet,
        d.TenDanhMuc,
        ISNULL(d.BieuTuong, '🎯') AS BieuTuong,
        c.HanMuc,
        ISNULL(chi.DaChi, 0) AS DaChi
    FROM dbo.NganSach n
    JOIN dbo.ChiTietNganSach c ON n.MaNganSach = c.MaNganSach
    JOIN dbo.DanhMuc d ON c.MaDanhMuc = d.MaDanhMuc
    OUTER APPLY (
        SELECT SUM(g.SoTien) AS DaChi
        FROM dbo.GiaoDich g
        WHERE g.MaNguoiDung = @MaNguoiDung
          AND g.MaDanhMuc = c.MaDanhMuc
          AND g.LoaiGiaoDich = 'CHI'
          AND g.TrangThai = 1
          AND MONTH(g.NgayGiaoDich) = @Thang
          AND YEAR(g.NgayGiaoDich) = @Nam
    ) chi
    WHERE n.MaNguoiDung = @MaNguoiDung
      AND n.TrangThai = 1
      AND (
          (MONTH(n.NgayBatDau) <= @Thang AND MONTH(n.NgayKetThuc) >= @Thang AND YEAR(n.NgayBatDau) <= @Nam AND YEAR(n.NgayKetThuc) >= @Nam)
          OR (n.NgayBatDau <= DATEFROMPARTS(@Nam, @Thang, 28) AND n.NgayKetThuc >= DATEFROMPARTS(@Nam, @Thang, 1))
      )
    ORDER BY (ISNULL(chi.DaChi, 0) / NULLIF(c.HanMuc, 0)) DESC;
END
GO

-- 9. SP: sp_Dashboard_DinhKySapDenHan
CREATE OR ALTER PROCEDURE dbo.sp_Dashboard_DinhKySapDenHan
    @MaNguoiDung INT,
    @SoLuong INT = 4
AS
BEGIN
    SET NOCOUNT ON;

    IF @SoLuong IS NULL OR @SoLuong <= 0 SET @SoLuong = 4;

    SELECT TOP (@SoLuong)
        g.MaDinhKy,
        g.TenGiaoDich,
        g.SoTien,
        g.NgayTiepTheo,
        DATEDIFF(DAY, CAST(GETDATE() AS DATE), g.NgayTiepTheo) AS SoNgayConLai,
        ISNULL(d.BieuTuong, '📅') AS BieuTuong,
        ISNULL(d.TenDanhMuc, N'Định kỳ') AS TenDanhMuc
    FROM dbo.GiaoDichDinhKy g
    LEFT JOIN dbo.DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc
    WHERE g.MaNguoiDung = @MaNguoiDung
      AND g.TrangThai = 1
    ORDER BY g.NgayTiepTheo ASC, g.MaDinhKy ASC;
END
GO
