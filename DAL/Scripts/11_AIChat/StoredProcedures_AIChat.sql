USE [QuanLyTaiChinhAI]
GO
SET XACT_ABORT ON;
GO

IF OBJECT_ID('dbo.AIChatSession','U') IS NULL
BEGIN
    CREATE TABLE dbo.AIChatSession
    (
        MaPhien VARCHAR(32) NOT NULL CONSTRAINT PK_AIChatSession PRIMARY KEY,
        MaNguoiDung INT NOT NULL,
        TieuDe NVARCHAR(100) NOT NULL,
        Provider VARCHAR(10) NOT NULL,
        Model VARCHAR(100) NOT NULL,
        NgayTao DATETIME2(3) NOT NULL CONSTRAINT DF_AIChatSession_NgayTao DEFAULT SYSDATETIME(),
        NgayCapNhat DATETIME2(3) NOT NULL CONSTRAINT DF_AIChatSession_NgayCapNhat DEFAULT SYSDATETIME(),
        DaXoa BIT NOT NULL CONSTRAINT DF_AIChatSession_DaXoa DEFAULT 0,
        CONSTRAINT FK_AIChatSession_NguoiDung FOREIGN KEY(MaNguoiDung) REFERENCES dbo.NguoiDung(MaNguoiDung),
        CONSTRAINT CK_AIChatSession_Provider CHECK(Provider IN ('GPT','OLLAMA'))
    );
END
GO

IF OBJECT_ID('dbo.AIChatMessage','U') IS NULL
BEGIN
    CREATE TABLE dbo.AIChatMessage
    (
        MaTinNhan BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AIChatMessage PRIMARY KEY,
        MaPhien VARCHAR(32) NOT NULL,
        VaiTro VARCHAR(10) NOT NULL,
        NoiDung NVARCHAR(MAX) NOT NULL,
        LaLoi BIT NOT NULL CONSTRAINT DF_AIChatMessage_LaLoi DEFAULT 0,
        NgayTao DATETIME2(3) NOT NULL CONSTRAINT DF_AIChatMessage_NgayTao DEFAULT SYSDATETIME(),
        CONSTRAINT FK_AIChatMessage_Session FOREIGN KEY(MaPhien) REFERENCES dbo.AIChatSession(MaPhien),
        CONSTRAINT CK_AIChatMessage_VaiTro CHECK(VaiTro IN ('user','assistant')),
        CONSTRAINT CK_AIChatMessage_NoiDung CHECK(LEN(NoiDung)>0)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.AIChatSession') AND name='IX_AIChatSession_User_Updated')
    CREATE INDEX IX_AIChatSession_User_Updated ON dbo.AIChatSession(MaNguoiDung,DaXoa,NgayCapNhat DESC);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.AIChatMessage') AND name='IX_AIChatMessage_Session_Date')
    CREATE INDEX IX_AIChatMessage_Session_Date ON dbo.AIChatMessage(MaPhien,MaTinNhan);
GO

CREATE OR ALTER PROCEDURE dbo.sp_AIChat_GetSessions @MaNguoiDung INT,@Take INT=100 AS
BEGIN
    SET NOCOUNT ON;
    IF @Take<1 SET @Take=100; IF @Take>200 SET @Take=200;
    SELECT TOP(@Take) MaPhien,MaNguoiDung,TieuDe,Provider,Model,NgayTao,NgayCapNhat
    FROM dbo.AIChatSession WHERE MaNguoiDung=@MaNguoiDung AND DaXoa=0
    ORDER BY NgayCapNhat DESC,MaPhien DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_AIChat_GetMessages @MaNguoiDung INT,@MaPhien VARCHAR(32) AS
BEGIN
    SET NOCOUNT ON;
    SELECT m.VaiTro,m.NoiDung,m.LaLoi,m.NgayTao
    FROM dbo.AIChatMessage m INNER JOIN dbo.AIChatSession s ON s.MaPhien=m.MaPhien
    WHERE s.MaPhien=@MaPhien AND s.MaNguoiDung=@MaNguoiDung AND s.DaXoa=0
    ORDER BY m.MaTinNhan;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_AIChat_CreateSession
    @MaPhien VARCHAR(32),@MaNguoiDung INT,@TieuDe NVARCHAR(100),@Provider VARCHAR(10),
    @Model VARCHAR(100),@WelcomeMessage NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    IF @MaPhien IS NULL OR LEN(@MaPhien)<>32 THROW 51201,N'Mã phiên chat không hợp lệ.',1;
    IF NOT EXISTS(SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung=@MaNguoiDung) THROW 51202,N'Người dùng không tồn tại.',1;
    SET @Provider=UPPER(LTRIM(RTRIM(@Provider)));
    IF @Provider NOT IN ('GPT','OLLAMA') THROW 51203,N'Nhà cung cấp AI không hợp lệ.',1;
    IF NULLIF(LTRIM(RTRIM(@WelcomeMessage)),N'') IS NULL THROW 51204,N'Lời chào không hợp lệ.',1;
    BEGIN TRAN;
    INSERT dbo.AIChatSession(MaPhien,MaNguoiDung,TieuDe,Provider,Model)
    VALUES(@MaPhien,@MaNguoiDung,LEFT(LTRIM(RTRIM(@TieuDe)),100),@Provider,LEFT(@Model,100));
    INSERT dbo.AIChatMessage(MaPhien,VaiTro,NoiDung) VALUES(@MaPhien,'assistant',@WelcomeMessage);
    COMMIT;
    SELECT 1 KetQua;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_AIChat_AddMessage
    @MaNguoiDung INT,@MaPhien VARCHAR(32),@VaiTro VARCHAR(10),@NoiDung NVARCHAR(MAX),@LaLoi BIT=0
AS
BEGIN
    SET NOCOUNT ON;
    IF @VaiTro NOT IN ('user','assistant') THROW 51211,N'Vai trò tin nhắn không hợp lệ.',1;
    IF NULLIF(LTRIM(RTRIM(@NoiDung)),N'') IS NULL THROW 51212,N'Nội dung tin nhắn trống.',1;
    IF NOT EXISTS(SELECT 1 FROM dbo.AIChatSession WHERE MaPhien=@MaPhien AND MaNguoiDung=@MaNguoiDung AND DaXoa=0)
        THROW 51213,N'Phiên chat không tồn tại hoặc không thuộc người dùng.',1;
    BEGIN TRAN;
    INSERT dbo.AIChatMessage(MaPhien,VaiTro,NoiDung,LaLoi) VALUES(@MaPhien,@VaiTro,@NoiDung,@LaLoi);
    UPDATE dbo.AIChatSession SET NgayCapNhat=SYSDATETIME() WHERE MaPhien=@MaPhien;
    COMMIT;
    SELECT 1 KetQua;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_AIChat_UpdateTitle @MaNguoiDung INT,@MaPhien VARCHAR(32),@TieuDe NVARCHAR(100) AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.AIChatSession SET TieuDe=LEFT(LTRIM(RTRIM(@TieuDe)),100),NgayCapNhat=SYSDATETIME()
    WHERE MaPhien=@MaPhien AND MaNguoiDung=@MaNguoiDung AND DaXoa=0;
    SELECT CASE WHEN @@ROWCOUNT>0 THEN 1 ELSE 0 END KetQua;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_AIChat_UpdateProvider
    @MaNguoiDung INT,@MaPhien VARCHAR(32),@Provider VARCHAR(10),@Model VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET @Provider=UPPER(LTRIM(RTRIM(@Provider)));
    IF @Provider NOT IN ('GPT','OLLAMA') THROW 51221,N'Nhà cung cấp AI không hợp lệ.',1;
    IF NULLIF(LTRIM(RTRIM(@Model)),'') IS NULL THROW 51222,N'Model AI không hợp lệ.',1;
    UPDATE dbo.AIChatSession
    SET Provider=@Provider,Model=LEFT(LTRIM(RTRIM(@Model)),100),NgayCapNhat=SYSDATETIME()
    WHERE MaPhien=@MaPhien AND MaNguoiDung=@MaNguoiDung AND DaXoa=0;
    SELECT CASE WHEN @@ROWCOUNT>0 THEN 1 ELSE 0 END KetQua;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_AIChat_DeleteSession @MaNguoiDung INT,@MaPhien VARCHAR(32) AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.AIChatSession SET DaXoa=1,NgayCapNhat=SYSDATETIME()
    WHERE MaPhien=@MaPhien AND MaNguoiDung=@MaNguoiDung AND DaXoa=0;
    SELECT CASE WHEN @@ROWCOUNT>0 THEN 1 ELSE 0 END KetQua;
END
GO
