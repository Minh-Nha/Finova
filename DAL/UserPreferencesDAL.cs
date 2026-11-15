using System;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO;

namespace DAL
{
    public sealed class UserPreferencesDAL
    {
        private static readonly object SchemaLock = new();
        private static bool _schemaReady;

        private static void EnsureSchema()
        {
            if (_schemaReady) return;
            lock (SchemaLock)
            {
                if (_schemaReady) return;
                DatabaseHelpers.ExecuteNonQueryRaw(@"
IF OBJECT_ID('dbo.CaiDatNguoiDung', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CaiDatNguoiDung
    (
        MaNguoiDung INT NOT NULL CONSTRAINT PK_CaiDatNguoiDung PRIMARY KEY,
        ThongBaoDay BIT NOT NULL CONSTRAINT DF_CaiDatNguoiDung_ThongBaoDay DEFAULT 1,
        CanhBaoNganSach BIT NOT NULL CONSTRAINT DF_CaiDatNguoiDung_CanhBaoNganSach DEFAULT 1,
        GoiYTuAI BIT NOT NULL CONSTRAINT DF_CaiDatNguoiDung_GoiYTuAI DEFAULT 1,
        DonViTienTe VARCHAR(10) NOT NULL CONSTRAINT DF_CaiDatNguoiDung_TienTe DEFAULT 'VND',
        NgayCapNhat DATETIME2 NOT NULL CONSTRAINT DF_CaiDatNguoiDung_NgayCapNhat DEFAULT SYSDATETIME(),
        CONSTRAINT FK_CaiDatNguoiDung_NguoiDung FOREIGN KEY (MaNguoiDung)
            REFERENCES dbo.NguoiDung(MaNguoiDung)
    );
END;");
                DatabaseHelpers.ExecuteNonQueryRaw(@"
IF COL_LENGTH('dbo.CaiDatNguoiDung', 'GroqApiKeyEncrypted') IS NULL
BEGIN
    ALTER TABLE dbo.CaiDatNguoiDung ADD GroqApiKeyEncrypted NVARCHAR(1000) NULL;
END;");
                _schemaReady = true;
            }
        }

        public UserPreferencesDTO? Get(int maNguoiDung)
        {
            EnsureSchema();
            DataTable table = DatabaseHelpers.ExecuteQuery(@"
SELECT MaNguoiDung, ThongBaoDay, CanhBaoNganSach, GoiYTuAI, DonViTienTe, GroqApiKeyEncrypted
FROM dbo.CaiDatNguoiDung
WHERE MaNguoiDung = @MaNguoiDung;",
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung });

            if (table.Rows.Count == 0) return null;
            DataRow row = table.Rows[0];
            return new UserPreferencesDTO
            {
                MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
                ThongBaoDay = Convert.ToBoolean(row["ThongBaoDay"]),
                CanhBaoNganSach = Convert.ToBoolean(row["CanhBaoNganSach"]),
                GoiYTuAI = Convert.ToBoolean(row["GoiYTuAI"]),
                DonViTienTe = row["DonViTienTe"]?.ToString() ?? "VND",
                GroqApiKeyEncrypted = row["GroqApiKeyEncrypted"] == DBNull.Value
                    ? null
                    : row["GroqApiKeyEncrypted"]?.ToString()
            };
        }

        public void Upsert(UserPreferencesDTO preferences)
        {
            EnsureSchema();
            DatabaseHelpers.ExecuteNonQueryRaw(@"
UPDATE dbo.CaiDatNguoiDung
SET ThongBaoDay = @ThongBaoDay,
    CanhBaoNganSach = @CanhBaoNganSach,
    GoiYTuAI = @GoiYTuAI,
    DonViTienTe = @DonViTienTe,
    GroqApiKeyEncrypted = @GroqApiKeyEncrypted,
    NgayCapNhat = SYSDATETIME()
WHERE MaNguoiDung = @MaNguoiDung;

IF @@ROWCOUNT = 0
BEGIN
    INSERT dbo.CaiDatNguoiDung
        (MaNguoiDung, ThongBaoDay, CanhBaoNganSach, GoiYTuAI, DonViTienTe, GroqApiKeyEncrypted)
    VALUES
        (@MaNguoiDung, @ThongBaoDay, @CanhBaoNganSach, @GoiYTuAI, @DonViTienTe, @GroqApiKeyEncrypted);
END;",
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = preferences.MaNguoiDung },
                new SqlParameter("@ThongBaoDay", SqlDbType.Bit) { Value = preferences.ThongBaoDay },
                new SqlParameter("@CanhBaoNganSach", SqlDbType.Bit) { Value = preferences.CanhBaoNganSach },
                new SqlParameter("@GoiYTuAI", SqlDbType.Bit) { Value = preferences.GoiYTuAI },
                new SqlParameter("@DonViTienTe", SqlDbType.VarChar, 10) { Value = preferences.DonViTienTe },
                new SqlParameter("@GroqApiKeyEncrypted", SqlDbType.NVarChar, 1000)
                {
                    Value = (object?)preferences.GroqApiKeyEncrypted ?? DBNull.Value
                });
        }
    }
}
