/* Lưu Groq API key đã mã hoá theo từng tài khoản Finova. */
IF OBJECT_ID('dbo.CaiDatNguoiDung', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.CaiDatNguoiDung', 'GroqApiKeyEncrypted') IS NULL
BEGIN
    ALTER TABLE dbo.CaiDatNguoiDung ADD GroqApiKeyEncrypted NVARCHAR(1000) NULL;
END;
GO
