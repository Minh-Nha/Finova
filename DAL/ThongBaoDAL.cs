using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO;

namespace DAL
{
    public class ThongBaoDAL
    {
        private static bool _isSchemaEnsured = false;
        private static readonly object _schemaLock = new();

        public ThongBaoDAL()
        {
            // Schema được quản lý tập trung bởi DAL/Scripts/10_ThongBao.
            // Không tự ý thay đổi bảng/SP khi người dùng chỉ mở màn hình thông báo.
        }

        /// <summary>
        /// Đảm bảo bảng ThongBao có đủ các cột cần thiết và các Stored Procedure được khởi tạo
        /// </summary>
        public static void EnsureSchemaAndStoredProcedures()
        {
            if (_isSchemaEnsured) return;
            lock (_schemaLock)
            {
                if (_isSchemaEnsured) return;

                try
                {
                    // 1. Đảm bảo các cột mới tồn tại
                    string alterTableSql = @"
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'ThongBao')
BEGIN
    CREATE TABLE dbo.ThongBao (
        MaThongBao BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        MaNguoiDung INT NOT NULL,
        TieuDe NVARCHAR(200) NOT NULL,
        NoiDung NVARCHAR(500) NOT NULL,
        LoaiThongBao VARCHAR(50) NOT NULL,
        DaDoc BIT NOT NULL DEFAULT 0,
        NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
        DaXoa BIT NOT NULL DEFAULT 0,
        LienKetLoai VARCHAR(50) NULL,
        LienKetId INT NULL,
        MaSuKien VARCHAR(150) NULL,
        MucDoUuTien VARCHAR(20) NOT NULL DEFAULT 'THUONG'
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ThongBao') AND name = 'DaXoa')
    ALTER TABLE dbo.ThongBao ADD DaXoa BIT NOT NULL DEFAULT 0;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ThongBao') AND name = 'LienKetLoai')
    ALTER TABLE dbo.ThongBao ADD LienKetLoai VARCHAR(50) NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ThongBao') AND name = 'LienKetId')
    ALTER TABLE dbo.ThongBao ADD LienKetId INT NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ThongBao') AND name = 'MaSuKien')
    ALTER TABLE dbo.ThongBao ADD MaSuKien VARCHAR(150) NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ThongBao') AND name = 'MucDoUuTien')
    ALTER TABLE dbo.ThongBao ADD MucDoUuTien VARCHAR(20) NOT NULL DEFAULT 'THUONG';
";
                    DatabaseHelpers.ExecuteNonQueryRaw(alterTableSql);

                    // 2. Tạo hoặc cập nhật Stored Procedures
                    string createSPGetList = @"
CREATE OR ALTER PROCEDURE dbo.sp_ThongBao_GetList
    @MaNguoiDung INT,
    @LoaiThongBao VARCHAR(50) = NULL,
    @OnlyChuaDoc BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaThongBao, MaNguoiDung, TieuDe, NoiDung, LoaiThongBao,
        DaDoc, NgayTao, DaXoa, LienKetLoai, LienKetId, MaSuKien, MucDoUuTien
    FROM dbo.ThongBao
    WHERE MaNguoiDung = @MaNguoiDung
      AND DaXoa = 0
      AND (@OnlyChuaDoc = 0 OR DaDoc = 0)
      AND (
          @LoaiThongBao IS NULL 
          OR @LoaiThongBao = ''
          OR @LoaiThongBao = 'TAT_CA'
          OR (@LoaiThongBao = 'CHUA_DOC' AND DaDoc = 0)
          OR LoaiThongBao = @LoaiThongBao
      )
    ORDER BY NgayTao DESC, MaThongBao DESC;
END;";
                    DatabaseHelpers.ExecuteNonQueryRaw(createSPGetList);

                    string createSPCounts = @"
CREATE OR ALTER PROCEDURE dbo.sp_ThongBao_GetCounts
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        ISNULL(SUM(CASE WHEN DaDoc = 0 THEN 1 ELSE 0 END), 0) AS TongChuaDoc,
        ISNULL(SUM(CASE WHEN DaDoc = 0 AND LoaiThongBao = 'NGAN_SACH' THEN 1 ELSE 0 END), 0) AS ChuaDocNganSach,
        ISNULL(SUM(CASE WHEN DaDoc = 0 AND LoaiThongBao = 'MUC_TIEU' THEN 1 ELSE 0 END), 0) AS ChuaDocMucTieu,
        ISNULL(SUM(CASE WHEN DaDoc = 0 AND LoaiThongBao = 'DINH_KY' THEN 1 ELSE 0 END), 0) AS ChuaDocDinhKy,
        ISNULL(SUM(CASE WHEN DaDoc = 0 AND LoaiThongBao = 'GOI_Y_AI' THEN 1 ELSE 0 END), 0) AS ChuaDocGoiYAI,
        ISNULL(SUM(CASE WHEN DaDoc = 0 AND LoaiThongBao = 'CANH_BAO' THEN 1 ELSE 0 END), 0) AS ChuaDocCanhBao,
        ISNULL(SUM(CASE WHEN DaDoc = 0 AND LoaiThongBao = 'GIAO_DICH' THEN 1 ELSE 0 END), 0) AS ChuaDocGiaoDich,
        COUNT(*) AS TongTatCa
    FROM dbo.ThongBao
    WHERE MaNguoiDung = @MaNguoiDung AND DaXoa = 0;
END;";
                    DatabaseHelpers.ExecuteNonQueryRaw(createSPCounts);

                    string createSPMarkRead = @"
CREATE OR ALTER PROCEDURE dbo.sp_ThongBao_MarkAsRead
    @MaThongBao BIGINT,
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.ThongBao
    SET DaDoc = 1
    WHERE MaThongBao = @MaThongBao AND MaNguoiDung = @MaNguoiDung;
    SELECT @@ROWCOUNT AS RowsAffected;
END;";
                    DatabaseHelpers.ExecuteNonQueryRaw(createSPMarkRead);

                    string createSPMarkAllRead = @"
CREATE OR ALTER PROCEDURE dbo.sp_ThongBao_MarkAllAsRead
    @MaNguoiDung INT,
    @LoaiThongBao VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.ThongBao
    SET DaDoc = 1
    WHERE MaNguoiDung = @MaNguoiDung
      AND DaDoc = 0
      AND DaXoa = 0
      AND (
          @LoaiThongBao IS NULL 
          OR @LoaiThongBao = ''
          OR @LoaiThongBao = 'TAT_CA'
          OR LoaiThongBao = @LoaiThongBao
      );
    SELECT @@ROWCOUNT AS RowsAffected;
END;";
                    DatabaseHelpers.ExecuteNonQueryRaw(createSPMarkAllRead);

                    string createSPDelete = @"
CREATE OR ALTER PROCEDURE dbo.sp_ThongBao_Delete
    @MaThongBao BIGINT,
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.ThongBao
    SET DaXoa = 1
    WHERE MaThongBao = @MaThongBao AND MaNguoiDung = @MaNguoiDung;
    SELECT @@ROWCOUNT AS RowsAffected;
END;";
                    DatabaseHelpers.ExecuteNonQueryRaw(createSPDelete);

                    string createSPInsert = @"
CREATE OR ALTER PROCEDURE dbo.sp_ThongBao_Insert
    @MaNguoiDung INT,
    @TieuDe NVARCHAR(200),
    @NoiDung NVARCHAR(500),
    @LoaiThongBao VARCHAR(50),
    @LienKetLoai VARCHAR(50) = NULL,
    @LienKetId INT = NULL,
    @MaSuKien VARCHAR(150) = NULL,
    @MucDoUuTien VARCHAR(20) = 'THUONG'
AS
BEGIN
    SET NOCOUNT ON;
    IF @MaSuKien IS NOT NULL AND EXISTS (
        SELECT 1 FROM dbo.ThongBao 
        WHERE MaNguoiDung = @MaNguoiDung AND MaSuKien = @MaSuKien AND DaXoa = 0
    )
    BEGIN
        SELECT MaThongBao FROM dbo.ThongBao 
        WHERE MaNguoiDung = @MaNguoiDung AND MaSuKien = @MaSuKien;
        RETURN;
    END

    INSERT INTO dbo.ThongBao (
        MaNguoiDung, TieuDe, NoiDung, LoaiThongBao,
        DaDoc, NgayTao, DaXoa, LienKetLoai, LienKetId, MaSuKien, MucDoUuTien
    )
    VALUES (
        @MaNguoiDung, @TieuDe, @NoiDung, @LoaiThongBao,
        0, GETDATE(), 0, @LienKetLoai, @LienKetId, @MaSuKien, @MucDoUuTien
    );

    SELECT SCOPE_IDENTITY() AS MaThongBao;
END;";
                    DatabaseHelpers.ExecuteNonQueryRaw(createSPInsert);

                    _isSchemaEnsured = true;
                }
                catch
                {
                    // Tránh crash nếu DB quyền hạn chế, các hàm sau vẫn thử execute SP
                }
            }
        }

        public List<ThongBaoDTO> GetList(int maNguoiDung, string? loaiThongBao = null, bool onlyChuaDoc = false)
        {
            var result = new List<ThongBaoDTO>();
            if (maNguoiDung <= 0) return result;

            var pUser = new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung };
            var pType = new SqlParameter("@LoaiThongBao", SqlDbType.VarChar, 50)
            {
                Value = string.IsNullOrWhiteSpace(loaiThongBao) ? DBNull.Value : loaiThongBao
            };
            var pOnlyUnread = new SqlParameter("@OnlyChuaDoc", SqlDbType.Bit) { Value = onlyChuaDoc };

            var dt = DatabaseHelpers.GetData("dbo.sp_ThongBao_GetList", pUser, pType, pOnlyUnread);

            foreach (DataRow row in dt.Rows)
            {
                result.Add(MapRowToDTO(row));
            }

            return result;
        }

        public ThongBaoCountDTO GetCounts(int maNguoiDung)
        {
            var counts = new ThongBaoCountDTO();
            if (maNguoiDung <= 0) return counts;

            var pUser = new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung };
            var dt = DatabaseHelpers.GetData("dbo.sp_ThongBao_GetCounts", pUser);

            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                counts.TongChuaDoc = Convert.ToInt32(row["TongChuaDoc"]);
                counts.ChuaDocNganSach = Convert.ToInt32(row["ChuaDocNganSach"]);
                counts.ChuaDocMucTieu = Convert.ToInt32(row["ChuaDocMucTieu"]);
                counts.ChuaDocDinhKy = Convert.ToInt32(row["ChuaDocDinhKy"]);
                counts.ChuaDocGoiYAI = Convert.ToInt32(row["ChuaDocGoiYAI"]);
                counts.ChuaDocCanhBao = Convert.ToInt32(row["ChuaDocCanhBao"]);
                counts.ChuaDocGiaoDich = Convert.ToInt32(row["ChuaDocGiaoDich"]);
                counts.TongTatCa = Convert.ToInt32(row["TongTatCa"]);
            }

            return counts;
        }

        public bool MarkAsRead(long maThongBao, int maNguoiDung)
        {
            if (maThongBao <= 0 || maNguoiDung <= 0) return false;

            var pId = new SqlParameter("@MaThongBao", SqlDbType.BigInt) { Value = maThongBao };
            var pUser = new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung };

            var dt = DatabaseHelpers.GetData("dbo.sp_ThongBao_MarkAsRead", pId, pUser);
            if (dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0]["RowsAffected"]) > 0)
            {
                return true;
            }
            return false;
        }

        public int MarkAllAsRead(int maNguoiDung, string? loaiThongBao = null)
        {
            if (maNguoiDung <= 0) return 0;

            var pUser = new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung };
            var pType = new SqlParameter("@LoaiThongBao", SqlDbType.VarChar, 50)
            {
                Value = string.IsNullOrWhiteSpace(loaiThongBao) ? DBNull.Value : loaiThongBao
            };

            var dt = DatabaseHelpers.GetData("dbo.sp_ThongBao_MarkAllAsRead", pUser, pType);
            if (dt.Rows.Count > 0)
            {
                return Convert.ToInt32(dt.Rows[0]["RowsAffected"]);
            }
            return 0;
        }

        public bool Delete(long maThongBao, int maNguoiDung)
        {
            if (maThongBao <= 0 || maNguoiDung <= 0) return false;

            var pId = new SqlParameter("@MaThongBao", SqlDbType.BigInt) { Value = maThongBao };
            var pUser = new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung };

            var dt = DatabaseHelpers.GetData("dbo.sp_ThongBao_Delete", pId, pUser);
            if (dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0]["RowsAffected"]) > 0)
            {
                return true;
            }
            return false;
        }

        public long Insert(ThongBaoDTO dto)
        {
            if (dto == null || dto.MaNguoiDung <= 0) return 0;

            var pUser = new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = dto.MaNguoiDung };
            var pTitle = new SqlParameter("@TieuDe", SqlDbType.NVarChar, 200) { Value = dto.TieuDe };
            var pContent = new SqlParameter("@NoiDung", SqlDbType.NVarChar, 500) { Value = dto.NoiDung };
            var pType = new SqlParameter("@LoaiThongBao", SqlDbType.VarChar, 50) { Value = dto.LoaiThongBao };
            var pRefType = new SqlParameter("@LienKetLoai", SqlDbType.VarChar, 50)
            {
                Value = string.IsNullOrEmpty(dto.LienKetLoai) ? DBNull.Value : dto.LienKetLoai
            };
            var pRefId = new SqlParameter("@LienKetId", SqlDbType.Int)
            {
                Value = dto.LienKetId.HasValue ? checked((int)dto.LienKetId.Value) : DBNull.Value
            };
            var pEventKey = new SqlParameter("@MaSuKien", SqlDbType.VarChar, 150)
            {
                Value = string.IsNullOrEmpty(dto.MaSuKien) ? DBNull.Value : dto.MaSuKien
            };
            var pPriority = new SqlParameter("@MucDoUuTien", SqlDbType.VarChar, 20) { Value = dto.MucDoUuTien ?? "THUONG" };

            var dt = DatabaseHelpers.GetData("dbo.sp_ThongBao_Insert", pUser, pTitle, pContent, pType, pRefType, pRefId, pEventKey, pPriority);

            if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
            {
                return Convert.ToInt64(dt.Rows[0][0]);
            }
            return 0;
        }

        public bool CheckEventKeyExists(int maNguoiDung, string maSuKien)
        {
            if (maNguoiDung <= 0 || string.IsNullOrWhiteSpace(maSuKien)) return false;

            string query = "SELECT COUNT(*) FROM dbo.ThongBao WHERE MaNguoiDung = @MaNguoiDung AND MaSuKien = @MaSuKien AND DaXoa = 0;";
            var pUser = new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung };
            var pKey = new SqlParameter("@MaSuKien", SqlDbType.VarChar, 150) { Value = maSuKien };

            var dt = DatabaseHelpers.ExecuteQuery(query, pUser, pKey);
            if (dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0)
            {
                return true;
            }
            return false;
        }

        private static ThongBaoDTO MapRowToDTO(DataRow row)
        {
            return new ThongBaoDTO
            {
                MaThongBao = Convert.ToInt64(row["MaThongBao"]),
                MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
                TieuDe = row["TieuDe"].ToString() ?? "",
                NoiDung = row["NoiDung"].ToString() ?? "",
                LoaiThongBao = row["LoaiThongBao"].ToString() ?? "HE_THONG",
                DaDoc = Convert.ToBoolean(row["DaDoc"]),
                NgayTao = Convert.ToDateTime(row["NgayTao"]),
                DaXoa = row.Table.Columns.Contains("DaXoa") && row["DaXoa"] != DBNull.Value ? Convert.ToBoolean(row["DaXoa"]) : false,
                LienKetLoai = row.Table.Columns.Contains("LienKetLoai") && row["LienKetLoai"] != DBNull.Value ? row["LienKetLoai"].ToString() : null,
                LienKetId = row.Table.Columns.Contains("LienKetId") && row["LienKetId"] != DBNull.Value ? Convert.ToInt64(row["LienKetId"]) : null,
                MaSuKien = row.Table.Columns.Contains("MaSuKien") && row["MaSuKien"] != DBNull.Value ? row["MaSuKien"].ToString() : null,
                MucDoUuTien = row.Table.Columns.Contains("MucDoUuTien") && row["MucDoUuTien"] != DBNull.Value ? row["MucDoUuTien"].ToString() ?? "THUONG" : "THUONG"
            };
        }
    }
}
