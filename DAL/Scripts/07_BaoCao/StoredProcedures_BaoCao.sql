-- =========================================================================
-- MODULE: BÁO CÁO TÀI CHÍNH (BaoCao)
-- DỰ ÁN: FINOVA - Quản lý tài chính cá nhân
-- DATABASE: QuanLyTaiChinhAI
-- KIẾN TRÚC: 3 Lớp (GUI -> BUS -> DAL -> Stored Procedure -> SQL Server)
-- =========================================================================

USE [QuanLyTaiChinhAI]
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.GiaoDich') AND name='IX_GiaoDich_ReportRange')
    CREATE INDEX IX_GiaoDich_ReportRange
    ON dbo.GiaoDich(MaNguoiDung,TrangThai,NgayGiaoDich,MaTaiKhoan,LoaiGiaoDich)
    INCLUDE(MaDanhMuc,SoTien,NoiDung,Nguon);
GO

-- 1. SP: sp_BaoCao_GetTongQuan
CREATE OR ALTER PROCEDURE dbo.sp_BaoCao_GetTongQuan
    @MaNguoiDung INT,
    @TuNgay DATETIME,
    @DenNgay DATETIME,
    @MaTaiKhoan INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @MaNguoiDung<=0 OR NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung=@MaNguoiDung)
        THROW 51101, N'Người dùng báo cáo không hợp lệ.', 1;
    IF @TuNgay>@DenNgay THROW 51102, N'Khoảng thời gian báo cáo không hợp lệ.', 1;
    IF @MaTaiKhoan IS NOT NULL AND @MaTaiKhoan<>0 AND NOT EXISTS
       (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan=@MaTaiKhoan AND MaNguoiDung=@MaNguoiDung)
        THROW 51103, N'Tài khoản báo cáo không thuộc người dùng.', 1;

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

-- 2. SP: sp_BaoCao_GetChiTieuTheoDanhMuc
CREATE OR ALTER PROCEDURE dbo.sp_BaoCao_GetChiTieuTheoDanhMuc
    @MaNguoiDung INT,
    @TuNgay DATETIME,
    @DenNgay DATETIME,
    @MaTaiKhoan INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @TuNgay>@DenNgay THROW 51112, N'Khoảng thời gian báo cáo không hợp lệ.', 1;
    IF @MaTaiKhoan IS NOT NULL AND @MaTaiKhoan<>0 AND NOT EXISTS
       (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan=@MaTaiKhoan AND MaNguoiDung=@MaNguoiDung)
        THROW 51113, N'Tài khoản báo cáo không thuộc người dùng.', 1;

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

-- 3. SP: sp_BaoCao_GetThuChiTheoThoiGian
CREATE OR ALTER PROCEDURE dbo.sp_BaoCao_GetThuChiTheoThoiGian
    @MaNguoiDung INT,
    @TuNgay DATETIME,
    @DenNgay DATETIME,
    @MaTaiKhoan INT = NULL,
    @GroupBy VARCHAR(10) = 'AUTO'
AS
BEGIN
    SET NOCOUNT ON;
    SET @GroupBy=UPPER(ISNULL(@GroupBy,'AUTO'));
    IF @TuNgay>@DenNgay THROW 51122, N'Khoảng thời gian báo cáo không hợp lệ.', 1;
    IF @GroupBy NOT IN ('AUTO','NGAY','THANG') THROW 51124, N'Kiểu nhóm báo cáo không hợp lệ.', 1;
    IF @MaTaiKhoan IS NOT NULL AND @MaTaiKhoan<>0 AND NOT EXISTS
       (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan=@MaTaiKhoan AND MaNguoiDung=@MaNguoiDung)
        THROW 51123, N'Tài khoản báo cáo không thuộc người dùng.', 1;
    SET DATEFIRST 7; -- Đảm bảo Chủ nhật = 1, Thứ 2 = 2 ... Thứ 7 = 7 không phụ thuộc ngôn ngữ Server

    DECLARE @SoNgay INT = DATEDIFF(DAY, @TuNgay, @DenNgay) + 1;

    IF @GroupBy = 'AUTO'
    BEGIN
        IF @SoNgay <= 35
            SET @GroupBy = 'NGAY';
        ELSE
            SET @GroupBy = 'THANG';
    END

    IF @GroupBy = 'NGAY'
    BEGIN
        ;WITH DateRange AS (
            SELECT CAST(@TuNgay AS DATE) AS Ngay
            UNION ALL
            SELECT DATEADD(DAY, 1, Ngay)
            FROM DateRange
            WHERE Ngay < CAST(@DenNgay AS DATE)
        ),
        AggregatedData AS (
            SELECT 
                CAST(NgayGiaoDich AS DATE) AS Ngay,
                ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'THU' THEN SoTien ELSE 0 END), 0) AS TongThu,
                ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'CHI' THEN SoTien ELSE 0 END), 0) AS TongChi
            FROM dbo.GiaoDich
            WHERE MaNguoiDung = @MaNguoiDung
              AND TrangThai = 1
              AND NgayGiaoDich >= @TuNgay
              AND NgayGiaoDich <= @DenNgay
              AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR MaTaiKhoan = @MaTaiKhoan)
            GROUP BY CAST(NgayGiaoDich AS DATE)
        )
        SELECT 
            CAST(d.Ngay AS DATETIME) AS MocThoiGian,
            RIGHT('0' + CAST(DAY(d.Ngay) AS VARCHAR(2)), 2) + '/' + RIGHT('0' + CAST(MONTH(d.Ngay) AS VARCHAR(2)), 2) AS NhanThoiGian,
            ISNULL(a.TongThu, 0) AS TongThu,
            ISNULL(a.TongChi, 0) AS TongChi,
            (ISNULL(a.TongThu, 0) - ISNULL(a.TongChi, 0)) AS TietKiem,
            CASE DATEPART(WEEKDAY, d.Ngay)
                WHEN 1 THEN N'CN'
                WHEN 2 THEN N'T2'
                WHEN 3 THEN N'T3'
                WHEN 4 THEN N'T4'
                WHEN 5 THEN N'T5'
                WHEN 6 THEN N'T6'
                WHEN 7 THEN N'T7'
            END AS ThuTrongTuan
        FROM DateRange d
        LEFT JOIN AggregatedData a ON d.Ngay = a.Ngay
        ORDER BY d.Ngay ASC
        OPTION (MAXRECURSION 400);
    END
    ELSE
    BEGIN
        DECLARE @StartMonth DATE = DATEFROMPARTS(YEAR(@TuNgay), MONTH(@TuNgay), 1);
        DECLARE @EndMonth DATE = DATEFROMPARTS(YEAR(@DenNgay), MONTH(@DenNgay), 1);

        ;WITH MonthRange AS (
            SELECT @StartMonth AS ThangBatDau
            UNION ALL
            SELECT DATEADD(MONTH, 1, ThangBatDau)
            FROM MonthRange
            WHERE ThangBatDau < @EndMonth
        ),
        AggregatedData AS (
            SELECT 
                DATEFROMPARTS(YEAR(NgayGiaoDich), MONTH(NgayGiaoDich), 1) AS ThangBatDau,
                ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'THU' THEN SoTien ELSE 0 END), 0) AS TongThu,
                ISNULL(SUM(CASE WHEN LoaiGiaoDich = 'CHI' THEN SoTien ELSE 0 END), 0) AS TongChi
            FROM dbo.GiaoDich
            WHERE MaNguoiDung = @MaNguoiDung
              AND TrangThai = 1
              AND NgayGiaoDich >= @TuNgay
              AND NgayGiaoDich <= @DenNgay
              AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR MaTaiKhoan = @MaTaiKhoan)
            GROUP BY DATEFROMPARTS(YEAR(NgayGiaoDich), MONTH(NgayGiaoDich), 1)
        )
        SELECT 
            CAST(m.ThangBatDau AS DATETIME) AS MocThoiGian,
            'T' + CAST(MONTH(m.ThangBatDau) AS VARCHAR(2)) +
            CASE WHEN YEAR(@TuNgay)<>YEAR(@DenNgay) THEN '/' + CAST(YEAR(m.ThangBatDau) AS VARCHAR(4)) ELSE '' END AS NhanThoiGian,
            ISNULL(a.TongThu, 0) AS TongThu,
            ISNULL(a.TongChi, 0) AS TongChi,
            (ISNULL(a.TongThu, 0) - ISNULL(a.TongChi, 0)) AS TietKiem,
            '' AS ThuTrongTuan
        FROM MonthRange m
        LEFT JOIN AggregatedData a ON m.ThangBatDau = a.ThangBatDau
        ORDER BY m.ThangBatDau ASC
        OPTION (MAXRECURSION 0);
    END
END;
GO

-- 4. SP: sp_BaoCao_GetChiTieuTheoTuan
CREATE OR ALTER PROCEDURE dbo.sp_BaoCao_GetChiTieuTheoTuan
    @MaNguoiDung INT,
    @Thang INT = NULL,
    @Nam INT = NULL,
    @MaTaiKhoan INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Thang IS NULL SET @Thang = MONTH(GETDATE());
    IF @Nam IS NULL SET @Nam = YEAR(GETDATE());
    IF @Thang NOT BETWEEN 1 AND 12 OR @Nam NOT BETWEEN 1900 AND 9999
        THROW 51131, N'Tháng hoặc năm báo cáo không hợp lệ.', 1;
    IF @MaTaiKhoan IS NOT NULL AND @MaTaiKhoan<>0 AND NOT EXISTS
       (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan=@MaTaiKhoan AND MaNguoiDung=@MaNguoiDung)
        THROW 51133, N'Tài khoản báo cáo không thuộc người dùng.', 1;

    DECLARE @FirstDay DATE = DATEFROMPARTS(@Nam, @Thang, 1);
    DECLARE @LastDay DATE = EOMONTH(@FirstDay);
    DECLARE @MaxDay INT = DAY(@LastDay);

    DECLARE @Weeks TABLE (
        Tuan INT,
        NhanTuan NVARCHAR(50),
        TuNgay DATETIME,
        DenNgay DATETIME
    );

    INSERT INTO @Weeks VALUES
    (1, N'Tuần 1', CAST(DATEFROMPARTS(@Nam, @Thang, 1) AS DATETIME), DATEADD(MILLISECOND, -3, CAST(DATEFROMPARTS(@Nam, @Thang, 8) AS DATETIME))),
    (2, N'Tuần 2', CAST(DATEFROMPARTS(@Nam, @Thang, 8) AS DATETIME), DATEADD(MILLISECOND, -3, CAST(DATEFROMPARTS(@Nam, @Thang, 15) AS DATETIME))),
    (3, N'Tuần 3', CAST(DATEFROMPARTS(@Nam, @Thang, 15) AS DATETIME), DATEADD(MILLISECOND, -3, CAST(DATEFROMPARTS(@Nam, @Thang, 22) AS DATETIME))),
    (4, N'Tuần 4', CAST(DATEFROMPARTS(@Nam, @Thang, 22) AS DATETIME), 
        DATEADD(MILLISECOND, -3, CAST(DATEADD(DAY, 1, DATEFROMPARTS(@Nam, @Thang, CASE WHEN @MaxDay > 28 THEN 28 ELSE @MaxDay END)) AS DATETIME)));

    IF @MaxDay > 28
    BEGIN
        INSERT INTO @Weeks VALUES
        (5, N'Tuần 5', CAST(DATEFROMPARTS(@Nam, @Thang, 29) AS DATETIME), 
            DATEADD(MILLISECOND, -3, CAST(DATEADD(DAY, 1, @LastDay) AS DATETIME)));
    END

    DECLARE @TongChiThang DECIMAL(18, 2) = 0;
    SELECT @TongChiThang = ISNULL(SUM(SoTien), 0)
    FROM dbo.GiaoDich
    WHERE MaNguoiDung = @MaNguoiDung
      AND TrangThai = 1
      AND LoaiGiaoDich = 'CHI'
      AND NgayGiaoDich >= CAST(@FirstDay AS DATETIME)
      AND NgayGiaoDich < DATEADD(DAY, 1, CAST(@LastDay AS DATETIME))
      AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR MaTaiKhoan = @MaTaiKhoan);

    ;WITH WeekSpending AS (
        SELECT 
            w.Tuan,
            w.NhanTuan,
            w.TuNgay,
            w.DenNgay,
            ISNULL(SUM(g.SoTien), 0) AS TongChi,
            COUNT(g.MaGiaoDich) AS SoGiaoDich
        FROM @Weeks w
        LEFT JOIN dbo.GiaoDich g ON g.MaNguoiDung = @MaNguoiDung
                                AND g.TrangThai = 1
                                AND g.LoaiGiaoDich = 'CHI'
                                AND g.NgayGiaoDich >= w.TuNgay
                                AND g.NgayGiaoDich <= w.DenNgay
                                AND (@MaTaiKhoan IS NULL OR @MaTaiKhoan = 0 OR g.MaTaiKhoan = @MaTaiKhoan)
        GROUP BY w.Tuan, w.NhanTuan, w.TuNgay, w.DenNgay
    )
    SELECT 
        ws.Tuan,
        ws.NhanTuan,
        ws.TuNgay,
        ws.DenNgay,
        ws.TongChi,
        ws.SoGiaoDich,
        CASE 
            WHEN @TongChiThang > 0 THEN ROUND(ws.TongChi / @TongChiThang * 100.0, 1)
            ELSE 0.0 
        END AS PhanTram,
        CASE 
            WHEN ws.TongChi > 0 AND ws.TongChi = MAX(ws.TongChi) OVER() THEN CAST(1 AS BIT)
            ELSE CAST(0 AS BIT)
        END AS IsHighest
    FROM WeekSpending ws
    ORDER BY ws.Tuan ASC;
END;
GO

-- 5. SP: sp_BaoCao_GetChiTietGiaoDich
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
    IF @TuNgay>@DenNgay THROW 51142, N'Khoảng thời gian báo cáo không hợp lệ.', 1;
    IF @MaTaiKhoan IS NOT NULL AND @MaTaiKhoan<>0 AND NOT EXISTS
       (SELECT 1 FROM dbo.TaiKhoanTaiChinh WHERE MaTaiKhoan=@MaTaiKhoan AND MaNguoiDung=@MaNguoiDung)
        THROW 51143, N'Tài khoản báo cáo không thuộc người dùng.', 1;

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
