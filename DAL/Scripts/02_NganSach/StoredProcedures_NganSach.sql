-- =========================================================================================
-- FINOVA - STORED PROCEDURES MODULE: NGÂN SÁCH (BUDGET) - PRODUCTION GRADE
-- Bảng liên quan: dbo.NganSach, dbo.ChiTietNganSach, dbo.DanhMuc, dbo.GiaoDich
-- Quy tắc tính chi tiêu:
--   - Chỉ tính giao dịch: LoaiGiaoDich = 'CHI', TrangThai = 1
--   - Đúng người dùng: g.MaNguoiDung = @MaNguoiDung
--   - Đúng danh mục: g.MaDanhMuc = c.MaDanhMuc
--   - Đúng khoảng thời gian (bao gồm toàn bộ ngày cuối kỳ):
--     g.NgayGiaoDich >= CAST(n.NgayBatDau AS DATETIME) AND g.NgayGiaoDich < DATEADD(DAY, 1, CAST(n.NgayKetThuc AS DATETIME))
--   - Toàn vẹn giao dịch: Dùng TRANSACTION cho Insert, Update, Delete nhiều bảng.
--   - Không bao giờ xóa bản ghi giao dịch trong bảng dbo.GiaoDich khi xóa ngân sách.
-- =========================================================================================

USE [QuanLyTaiChinhAI];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF COL_LENGTH(N'dbo.NganSach', N'ChuKy') IS NULL
    ALTER TABLE dbo.NganSach ADD ChuKy VARCHAR(20) NULL;
GO

UPDATE dbo.NganSach
SET ChuKy = CASE
    WHEN DAY(NgayBatDau) = 1
     AND NgayKetThuc = EOMONTH(NgayBatDau)
     AND YEAR(NgayBatDau) = YEAR(NgayKetThuc)
     AND MONTH(NgayBatDau) = MONTH(NgayKetThuc) THEN 'THANG'
    WHEN DAY(NgayBatDau) = 1
     AND MONTH(NgayBatDau) IN (1,4,7,10)
     AND NgayKetThuc = EOMONTH(DATEADD(MONTH, 2, NgayBatDau)) THEN 'QUY'
    WHEN MONTH(NgayBatDau) = 1 AND DAY(NgayBatDau) = 1
     AND NgayKetThuc = DATEFROMPARTS(YEAR(NgayBatDau), 12, 31) THEN 'NAM'
    ELSE 'TUY_CHON'
END
WHERE ChuKy IS NULL OR ChuKy NOT IN ('THANG','QUY','NAM','TUY_CHON');
GO

ALTER TABLE dbo.NganSach ALTER COLUMN ChuKy VARCHAR(20) NOT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.default_constraints WHERE parent_object_id=OBJECT_ID(N'dbo.NganSach') AND name=N'DF_NganSach_ChuKy')
    ALTER TABLE dbo.NganSach ADD CONSTRAINT DF_NganSach_ChuKy DEFAULT ('TUY_CHON') FOR ChuKy;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id=OBJECT_ID(N'dbo.NganSach') AND name=N'CK_NganSach_ChuKy')
    ALTER TABLE dbo.NganSach WITH CHECK ADD CONSTRAINT CK_NganSach_ChuKy CHECK (ChuKy IN ('THANG','QUY','NAM','TUY_CHON'));
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.ChiTietNganSach') AND name=N'UX_ChiTietNganSach_OneCategory')
    CREATE UNIQUE INDEX UX_ChiTietNganSach_OneCategory ON dbo.ChiTietNganSach(MaNganSach);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.NganSach') AND name=N'IX_NganSach_User_Status_Dates')
    CREATE INDEX IX_NganSach_User_Status_Dates ON dbo.NganSach(MaNguoiDung, TrangThai, NgayBatDau, NgayKetThuc) INCLUDE (ChuKy, TenNganSach, TongNganSach);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.GiaoDich') AND name=N'IX_GiaoDich_BudgetSpend')
    CREATE INDEX IX_GiaoDich_BudgetSpend ON dbo.GiaoDich(MaNguoiDung, MaDanhMuc, LoaiGiaoDich, TrangThai, NgayGiaoDich) INCLUDE (SoTien);
GO

-- 1. LẤY DANH SÁCH NGÂN SÁCH CÓ TÍNH TOÁN CHI TIÊU THỰC TẾ
CREATE OR ALTER PROCEDURE dbo.sp_NganSach_GetList
    @MaNguoiDung INT,
    @Keyword NVARCHAR(100) = NULL,
    @StatusFilter VARCHAR(20) = NULL,     -- 'TAT_CA', 'BINH_THUONG', 'SAP_VUOT', 'DA_VUOT'
    @CycleFilter VARCHAR(20) = NULL,      -- 'TAT_CA', 'THANG', 'QUY', 'NAM'
    @Thang INT = NULL,
    @Nam INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF (@Thang IS NULL AND @Nam IS NOT NULL) OR (@Thang IS NOT NULL AND @Nam IS NULL)
        THROW 50001, N'Tháng và năm phải được cung cấp cùng nhau.', 1;
    IF @Thang IS NOT NULL AND (@Thang < 1 OR @Thang > 12 OR @Nam < 2000 OR @Nam > 9999)
        THROW 50002, N'Tháng hoặc năm không hợp lệ.', 1;

    SELECT 
        n.MaNganSach,
        c.MaChiTiet,
        n.MaNguoiDung,
        n.TenNganSach,
        c.MaDanhMuc,
        d.TenDanhMuc,
        ISNULL(d.BieuTuong, '🎯') AS BieuTuong,
        n.NgayBatDau,
        n.NgayKetThuc,
        n.ChuKy,
        c.HanMuc AS TongNganSach,
        ISNULL(chi.DaChi, 0) AS DaChiTieu,
        n.TrangThai,
        n.NgayTao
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
          AND g.NgayGiaoDich >= CASE WHEN @Thang IS NOT NULL AND DATEFROMPARTS(@Nam,@Thang,1) > n.NgayBatDau THEN DATEFROMPARTS(@Nam,@Thang,1) ELSE n.NgayBatDau END
          AND g.NgayGiaoDich < DATEADD(DAY, 1, CASE WHEN @Thang IS NOT NULL AND EOMONTH(DATEFROMPARTS(@Nam,@Thang,1)) < n.NgayKetThuc THEN EOMONTH(DATEFROMPARTS(@Nam,@Thang,1)) ELSE n.NgayKetThuc END)
    ) chi
    WHERE n.MaNguoiDung = @MaNguoiDung
      AND n.TrangThai = 1
      AND (@Keyword IS NULL OR LTRIM(RTRIM(@Keyword)) = '' 
           OR n.TenNganSach LIKE N'%' + LTRIM(RTRIM(@Keyword)) + N'%' 
           OR d.TenDanhMuc LIKE N'%' + LTRIM(RTRIM(@Keyword)) + N'%')
      AND (
          @StatusFilter IS NULL OR @StatusFilter = 'TAT_CA' OR
          (@StatusFilter = 'DA_KET_THUC' AND n.NgayKetThuc < CAST(GETDATE() AS DATE)) OR
          (@StatusFilter = 'DA_VUOT' AND CAST(GETDATE() AS DATE) BETWEEN n.NgayBatDau AND n.NgayKetThuc AND ISNULL(chi.DaChi, 0) > c.HanMuc) OR
          (@StatusFilter = 'SAP_VUOT' AND CAST(GETDATE() AS DATE) BETWEEN n.NgayBatDau AND n.NgayKetThuc AND c.HanMuc > 0 AND (ISNULL(chi.DaChi, 0) / NULLIF(c.HanMuc, 0)) >= 0.8 AND ISNULL(chi.DaChi, 0) <= c.HanMuc) OR
          (@StatusFilter = 'BINH_THUONG' AND CAST(GETDATE() AS DATE) BETWEEN n.NgayBatDau AND n.NgayKetThuc AND (c.HanMuc = 0 OR (ISNULL(chi.DaChi, 0) / NULLIF(c.HanMuc, 0)) < 0.8))
      )
      AND (
          @CycleFilter IS NULL OR @CycleFilter = 'TAT_CA' OR
          @CycleFilter = n.ChuKy
      )
      AND (
          @Thang IS NULL OR @Nam IS NULL OR (
              n.NgayBatDau <= EOMONTH(DATEFROMPARTS(@Nam, @Thang, 1))
              AND n.NgayKetThuc >= DATEFROMPARTS(@Nam, @Thang, 1)
          )
      )
    ORDER BY 
        (ISNULL(chi.DaChi, 0) / NULLIF(c.HanMuc, 0)) DESC,
        n.NgayKetThuc ASC,
        n.MaNganSach DESC;
END;
GO

-- 2. LẤY CHI TIẾT NGÂN SÁCH THEO ID
CREATE OR ALTER PROCEDURE dbo.sp_NganSach_GetById
    @MaNganSach INT,
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        n.MaNganSach,
        c.MaChiTiet,
        n.MaNguoiDung,
        n.TenNganSach,
        c.MaDanhMuc,
        d.TenDanhMuc,
        ISNULL(d.BieuTuong, '🎯') AS BieuTuong,
        n.NgayBatDau,
        n.NgayKetThuc,
        n.ChuKy,
        c.HanMuc AS TongNganSach,
        ISNULL(chi.DaChi, 0) AS DaChiTieu,
        n.TrangThai,
        n.NgayTao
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
          AND g.NgayGiaoDich >= CAST(n.NgayBatDau AS DATETIME)
          AND g.NgayGiaoDich < DATEADD(DAY, 1, CAST(n.NgayKetThuc AS DATETIME))
    ) chi
    WHERE n.MaNganSach = @MaNganSach
      AND n.MaNguoiDung = @MaNguoiDung
      AND n.TrangThai = 1;
END;
GO

-- 3. TẠO NGÂN SÁCH MỚI (CÓ TRANSACTION)
CREATE OR ALTER PROCEDURE dbo.sp_NganSach_Insert
    @MaNguoiDung INT,
    @TenNganSach NVARCHAR(100),
    @MaDanhMuc INT,
    @NgayBatDau DATE,
    @NgayKetThuc DATE,
    @HanMuc DECIMAL(18,2),
    @ChuKy VARCHAR(20),
    @NewMaNganSach INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT OFF; -- Cho phép rollback về savepoint khi có transaction bên ngoài.

    IF @MaNguoiDung <= 0 OR NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung)
    BEGIN
        RAISERROR(N'Người dùng không hợp lệ hoặc không tồn tại.', 16, 1);
        RETURN;
    END

    IF @TenNganSach IS NULL OR LTRIM(RTRIM(@TenNganSach)) = ''
    BEGIN
        RAISERROR(N'Tên ngân sách không được để trống.', 16, 1);
        RETURN;
    END

    SET @TenNganSach = LTRIM(RTRIM(@TenNganSach));

    IF @HanMuc <= 0
    BEGIN
        RAISERROR(N'Hạn mức ngân sách phải lớn hơn 0.', 16, 1);
        RETURN;
    END

    IF @NgayBatDau > @NgayKetThuc
    BEGIN
        RAISERROR(N'Ngày bắt đầu không được sau ngày kết thúc.', 16, 1);
        RETURN;
    END

    IF @ChuKy NOT IN ('THANG','QUY','NAM','TUY_CHON')
    BEGIN
        RAISERROR(N'Chu kỳ ngân sách không hợp lệ.', 16, 1);
        RETURN;
    END

    IF @MaDanhMuc <= 0 OR NOT EXISTS (
        SELECT 1 FROM dbo.DanhMuc 
        WHERE MaDanhMuc = @MaDanhMuc 
          AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL)
          AND TrangThai = 1
          AND ApDungNganSach = 1
          AND (MaNguoiDung IS NOT NULL OR NOT EXISTS
          (
              SELECT 1 FROM dbo.NguoiDungDanhMuc ndm
              WHERE ndm.MaNguoiDung=@MaNguoiDung AND ndm.MaDanhMuc=@MaDanhMuc AND ndm.TrangThai=0
          ))
    )
    BEGIN
        RAISERROR(N'Danh mục chi tiêu không tồn tại hoặc đã bị vô hiệu hóa.', 16, 1);
        RETURN;
    END

    DECLARE @InitialTranCount INT = @@TRANCOUNT;
    IF @InitialTranCount = 0 BEGIN TRANSACTION;
    ELSE SAVE TRANSACTION SaveNganSachInsert;

    BEGIN TRY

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
            THROW 50003, N'Đã tồn tại ngân sách cho danh mục này trong khoảng thời gian trùng lặp.', 1;
        END

        INSERT INTO dbo.NganSach (
            MaNguoiDung,
            TenNganSach,
            NgayBatDau,
            NgayKetThuc,
            TongNganSach,
            ChuKy,
            NgayTao,
            TrangThai
        )
        VALUES (
            @MaNguoiDung,
            @TenNganSach,
            @NgayBatDau,
            @NgayKetThuc,
            @HanMuc,
            @ChuKy,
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

        IF @InitialTranCount = 0 COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @InitialTranCount = 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        ELSE IF @InitialTranCount > 0 AND XACT_STATE() = 1 ROLLBACK TRANSACTION SaveNganSachInsert;
        THROW;
    END CATCH
END;
GO

-- 4. CẬP NHẬT NGÂN SÁCH (CÓ TRANSACTION)
CREATE OR ALTER PROCEDURE dbo.sp_NganSach_Update
    @MaNganSach INT,
    @MaNguoiDung INT,
    @TenNganSach NVARCHAR(100),
    @MaDanhMuc INT,
    @NgayBatDau DATE,
    @NgayKetThuc DATE,
    @HanMuc DECIMAL(18,2),
    @ChuKy VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT OFF; -- Cho phép rollback về savepoint khi có transaction bên ngoài.

    IF NOT EXISTS (SELECT 1 FROM dbo.NganSach WHERE MaNganSach = @MaNganSach AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
    BEGIN
        RAISERROR(N'Ngân sách không tồn tại hoặc bạn không có quyền chỉnh sửa.', 16, 1);
        RETURN;
    END

    IF @TenNganSach IS NULL OR LTRIM(RTRIM(@TenNganSach)) = ''
    BEGIN
        RAISERROR(N'Tên ngân sách không được để trống.', 16, 1);
        RETURN;
    END

    SET @TenNganSach = LTRIM(RTRIM(@TenNganSach));

    IF @HanMuc <= 0
    BEGIN
        RAISERROR(N'Hạn mức ngân sách phải lớn hơn 0.', 16, 1);
        RETURN;
    END

    IF @NgayBatDau > @NgayKetThuc
    BEGIN
        RAISERROR(N'Ngày bắt đầu không được sau ngày kết thúc.', 16, 1);
        RETURN;
    END

    IF @ChuKy NOT IN ('THANG','QUY','NAM','TUY_CHON')
    BEGIN
        RAISERROR(N'Chu kỳ ngân sách không hợp lệ.', 16, 1);
        RETURN;
    END

    IF @MaDanhMuc <= 0 OR NOT EXISTS (
        SELECT 1 FROM dbo.DanhMuc 
        WHERE MaDanhMuc = @MaDanhMuc 
          AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL)
          AND TrangThai = 1
          AND ApDungNganSach = 1
          AND (MaNguoiDung IS NOT NULL OR NOT EXISTS
          (
              SELECT 1 FROM dbo.NguoiDungDanhMuc ndm
              WHERE ndm.MaNguoiDung=@MaNguoiDung AND ndm.MaDanhMuc=@MaDanhMuc AND ndm.TrangThai=0
          ))
    )
    BEGIN
        RAISERROR(N'Danh mục chi tiêu không tồn tại hoặc đã bị vô hiệu hóa.', 16, 1);
        RETURN;
    END

    DECLARE @InitialTranCount INT = @@TRANCOUNT;
    IF @InitialTranCount = 0 BEGIN TRANSACTION;
    ELSE SAVE TRANSACTION SaveNganSachUpdate;

    BEGIN TRY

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
            THROW 50004, N'Đã tồn tại ngân sách khác cho danh mục này trong khoảng thời gian trùng lặp.', 1;
        END

        UPDATE dbo.NganSach
        SET TenNganSach = @TenNganSach,
            NgayBatDau = @NgayBatDau,
            NgayKetThuc = @NgayKetThuc,
            TongNganSach = @HanMuc,
            ChuKy = @ChuKy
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

        IF @InitialTranCount = 0 COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @InitialTranCount = 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        ELSE IF @InitialTranCount > 0 AND XACT_STATE() = 1 ROLLBACK TRANSACTION SaveNganSachUpdate;
        THROW;
    END CATCH
END;
GO

-- 5. XÓA NGÂN SÁCH (CÓ TRANSACTION)
CREATE OR ALTER PROCEDURE dbo.sp_NganSach_Delete
    @MaNganSach INT,
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT OFF; -- Cho phép rollback về savepoint khi có transaction bên ngoài.

    IF NOT EXISTS (SELECT 1 FROM dbo.NganSach WHERE MaNganSach = @MaNganSach AND MaNguoiDung = @MaNguoiDung AND TrangThai = 1)
    BEGIN
        RAISERROR(N'Ngân sách không tồn tại hoặc bạn không có quyền xóa.', 16, 1);
        RETURN;
    END

    DECLARE @InitialTranCount INT = @@TRANCOUNT;
    IF @InitialTranCount = 0 BEGIN TRANSACTION;
    ELSE SAVE TRANSACTION SaveNganSachDelete;

    BEGIN TRY

        DELETE FROM dbo.ChiTietNganSach
        WHERE MaNganSach = @MaNganSach;

        DELETE FROM dbo.NganSach
        WHERE MaNganSach = @MaNganSach AND MaNguoiDung = @MaNguoiDung;

        IF @InitialTranCount = 0 COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @InitialTranCount = 0 AND @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        ELSE IF @InitialTranCount > 0 AND XACT_STATE() = 1 ROLLBACK TRANSACTION SaveNganSachDelete;
        THROW;
    END CATCH
END;
GO

-- 6. THỐNG KÊ NGÂN SÁCH TỔNG QUAN (STAT CARDS)
CREATE OR ALTER PROCEDURE dbo.sp_NganSach_GetStatistics
    @MaNguoiDung INT,
    @Thang INT = NULL,
    @Nam INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF (@Thang IS NULL AND @Nam IS NOT NULL) OR (@Thang IS NOT NULL AND @Nam IS NULL)
        THROW 50005, N'Tháng và năm phải được cung cấp cùng nhau.', 1;
    IF @Thang IS NOT NULL AND (@Thang < 1 OR @Thang > 12 OR @Nam < 2000 OR @Nam > 9999)
        THROW 50006, N'Tháng hoặc năm không hợp lệ.', 1;

    SELECT 
        ISNULL(SUM(c.HanMuc), 0) AS TongNganSach,
        ISNULL(SUM(chi.DaChi), 0) AS TongDaChi,
        ISNULL(SUM(CASE WHEN c.HanMuc > ISNULL(chi.DaChi, 0) THEN c.HanMuc - ISNULL(chi.DaChi, 0) ELSE 0 END), 0) AS TongConLai,
        COUNT(CASE WHEN ISNULL(chi.DaChi, 0) > c.HanMuc THEN 1 END) AS SoNganSachVuot,
        COUNT(CASE WHEN c.HanMuc > 0 AND (ISNULL(chi.DaChi, 0) / NULLIF(c.HanMuc, 0)) >= 0.8 AND ISNULL(chi.DaChi, 0) <= c.HanMuc THEN 1 END) AS SoNganSachSapVuot,
        COUNT(*) AS TongSoNganSach
    FROM dbo.NganSach n
    JOIN dbo.ChiTietNganSach c ON n.MaNganSach = c.MaNganSach
    OUTER APPLY (
        SELECT SUM(g.SoTien) AS DaChi
        FROM dbo.GiaoDich g
        WHERE g.MaNguoiDung = @MaNguoiDung
          AND g.MaDanhMuc = c.MaDanhMuc
          AND g.LoaiGiaoDich = 'CHI'
          AND g.TrangThai = 1
          AND g.NgayGiaoDich >= CASE WHEN @Thang IS NOT NULL AND DATEFROMPARTS(@Nam,@Thang,1) > n.NgayBatDau THEN DATEFROMPARTS(@Nam,@Thang,1) ELSE n.NgayBatDau END
          AND g.NgayGiaoDich < DATEADD(DAY, 1, CASE WHEN @Thang IS NOT NULL AND EOMONTH(DATEFROMPARTS(@Nam,@Thang,1)) < n.NgayKetThuc THEN EOMONTH(DATEFROMPARTS(@Nam,@Thang,1)) ELSE n.NgayKetThuc END)
    ) chi
    WHERE n.MaNguoiDung = @MaNguoiDung
      AND n.TrangThai = 1
      AND (
          (@Thang IS NULL AND CAST(GETDATE() AS DATE) BETWEEN n.NgayBatDau AND n.NgayKetThuc) OR (
              n.NgayBatDau <= EOMONTH(DATEFROMPARTS(@Nam, @Thang, 1))
              AND n.NgayKetThuc >= DATEFROMPARTS(@Nam, @Thang, 1)
          )
      );
END;
GO

-- 7. LẤY CƠ CẤU CHI TIÊU THEO DANH MỤC TRONG KỲ
CREATE OR ALTER PROCEDURE dbo.sp_NganSach_GetCategoryBreakdown
    @MaNguoiDung INT,
    @Thang INT = NULL,
    @Nam INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF (@Thang IS NULL AND @Nam IS NOT NULL) OR (@Thang IS NOT NULL AND @Nam IS NULL)
        THROW 50007, N'Tháng và năm phải được cung cấp cùng nhau.', 1;
    IF @Thang IS NOT NULL AND (@Thang < 1 OR @Thang > 12 OR @Nam < 2000 OR @Nam > 9999)
        THROW 50008, N'Tháng hoặc năm không hợp lệ.', 1;

    SELECT 
        d.TenDanhMuc,
        ISNULL(d.BieuTuong, '🎯') AS BieuTuong,
        SUM(c.HanMuc) AS HanMuc,
        SUM(ISNULL(chi.DaChi, 0)) AS DaChi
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
          AND g.NgayGiaoDich >= CASE WHEN @Thang IS NOT NULL AND DATEFROMPARTS(@Nam,@Thang,1) > n.NgayBatDau THEN DATEFROMPARTS(@Nam,@Thang,1) ELSE n.NgayBatDau END
          AND g.NgayGiaoDich < DATEADD(DAY, 1, CASE WHEN @Thang IS NOT NULL AND EOMONTH(DATEFROMPARTS(@Nam,@Thang,1)) < n.NgayKetThuc THEN EOMONTH(DATEFROMPARTS(@Nam,@Thang,1)) ELSE n.NgayKetThuc END)
    ) chi
    WHERE n.MaNguoiDung = @MaNguoiDung
      AND n.TrangThai = 1
      AND (
          (@Thang IS NULL AND CAST(GETDATE() AS DATE) BETWEEN n.NgayBatDau AND n.NgayKetThuc) OR (
              n.NgayBatDau <= EOMONTH(DATEFROMPARTS(@Nam, @Thang, 1))
              AND n.NgayKetThuc >= DATEFROMPARTS(@Nam, @Thang, 1)
          )
      )
    GROUP BY d.MaDanhMuc, d.TenDanhMuc, d.BieuTuong
    ORDER BY SUM(ISNULL(chi.DaChi, 0)) DESC, SUM(c.HanMuc) DESC;
END;
GO
