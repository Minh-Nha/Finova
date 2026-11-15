/* Cài đặt cá nhân đồng bộ theo tài khoản Finova. */
IF OBJECT_ID('dbo.CaiDatNguoiDung', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CaiDatNguoiDung
    (
        MaNguoiDung INT NOT NULL CONSTRAINT PK_CaiDatNguoiDung PRIMARY KEY,
        ThongBaoDay BIT NOT NULL CONSTRAINT DF_CaiDatNguoiDung_ThongBaoDay DEFAULT 1,
        CanhBaoNganSach BIT NOT NULL CONSTRAINT DF_CaiDatNguoiDung_CanhBaoNganSach DEFAULT 1,
        GoiYTuAI BIT NOT NULL CONSTRAINT DF_CaiDatNguoiDung_GoiYTuAI DEFAULT 1,
        DonViTienTe VARCHAR(10) NOT NULL CONSTRAINT DF_CaiDatNguoiDung_TienTe DEFAULT 'VND',
        GroqApiKeyEncrypted NVARCHAR(1000) NULL,
        NgayCapNhat DATETIME2 NOT NULL CONSTRAINT DF_CaiDatNguoiDung_NgayCapNhat DEFAULT SYSDATETIME(),
        CONSTRAINT FK_CaiDatNguoiDung_NguoiDung FOREIGN KEY (MaNguoiDung)
            REFERENCES dbo.NguoiDung(MaNguoiDung)
    );
END;
GO

IF COL_LENGTH('dbo.CaiDatNguoiDung', 'GroqApiKeyEncrypted') IS NULL
    ALTER TABLE dbo.CaiDatNguoiDung ADD GroqApiKeyEncrypted NVARCHAR(1000) NULL;
GO

CREATE OR ALTER PROCEDURE dbo.sp_CaiDatNguoiDung_Get
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MaNguoiDung, ThongBaoDay, CanhBaoNganSach, GoiYTuAI, DonViTienTe, GroqApiKeyEncrypted, NgayCapNhat
    FROM dbo.CaiDatNguoiDung
    WHERE MaNguoiDung = @MaNguoiDung;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_CaiDatNguoiDung_Upsert
    @MaNguoiDung INT,
    @ThongBaoDay BIT,
    @CanhBaoNganSach BIT,
    @GoiYTuAI BIT,
    @DonViTienTe VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    UPDATE dbo.CaiDatNguoiDung
    SET ThongBaoDay = @ThongBaoDay,
        CanhBaoNganSach = @CanhBaoNganSach,
        GoiYTuAI = @GoiYTuAI,
        DonViTienTe = @DonViTienTe,
        NgayCapNhat = SYSDATETIME()
    WHERE MaNguoiDung = @MaNguoiDung;

    IF @@ROWCOUNT = 0
    BEGIN
        INSERT dbo.CaiDatNguoiDung
            (MaNguoiDung, ThongBaoDay, CanhBaoNganSach, GoiYTuAI, DonViTienTe)
        VALUES
            (@MaNguoiDung, @ThongBaoDay, @CanhBaoNganSach, @GoiYTuAI, @DonViTienTe);
    END;
END;
GO
