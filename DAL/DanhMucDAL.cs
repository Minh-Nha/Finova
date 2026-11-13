using System;
using System.Collections.Generic;
using System.Data;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAL
{
    /// <summary>
    /// Lớp truy xuất cơ sở dữ liệu cho phân hệ Danh mục thu chi (Category).
    /// Thực thi các Stored Procedure:
    /// - sp_DanhMuc_GetByUser
    /// - sp_DanhMuc_GetById
    /// - sp_DanhMuc_Insert
    /// - sp_DanhMuc_Update
    /// - sp_DanhMuc_Delete
    /// - sp_DanhMuc_ToggleStatus
    /// - sp_DanhMuc_GetStatistics
    /// </summary>
    public class DanhMucDAL
    {
        /// <summary>
        /// Truy vấn danh sách danh mục theo người dùng và nhóm danh mục (CO_DINH/KHAC).
        /// </summary>
        public List<DanhMucDTO> GetByUser(int maNguoiDung, string? nhomDanhMuc = null)
        {
            return GetList(maNguoiDung, nhomDanhMuc, null, null, null);
        }

        /// <summary>
        /// Truy vấn danh sách danh mục theo bộ lọc tổng hợp gồm nhóm, trạng thái, từ khóa và sắp xếp.
        /// </summary>
        public List<DanhMucDTO> GetList(int maNguoiDung, string? nhomDanhMuc = null, bool? trangThai = null, string? keyword = null, string? sortBy = null)
        {
            var list = new List<DanhMucDTO>();
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@NhomDanhMuc", SqlDbType.VarChar, 20) { Value = (object?)nhomDanhMuc ?? DBNull.Value },
                new SqlParameter("@TrangThai", SqlDbType.Bit) { Value = (object?)trangThai ?? DBNull.Value },
                new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = (object?)keyword ?? DBNull.Value },
                new SqlParameter("@SortBy", SqlDbType.VarChar, 50) { Value = (object?)sortBy ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_DanhMuc_GetByUser", parameters);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapDataRowToDTO(row));
            }

            return list;
        }

        /// <summary>
        /// Truy vấn chi tiết một danh mục theo mã danh mục và mã người dùng.
        /// </summary>
        public DanhMucDTO? GetById(int maDanhMuc, int maNguoiDung)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = maDanhMuc },
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_DanhMuc_GetById", parameters);
            if (dt.Rows.Count > 0)
            {
                return MapDataRowToDTO(dt.Rows[0]);
            }

            return null;
        }

        /// <summary>
        /// Thực thi Stored Procedure thêm mới danh mục cá nhân và trả về ID vừa sinh.
        /// </summary>
        public int Insert(DanhMucDTO dto)
        {
            var pNewId = new SqlParameter("@NewMaDanhMuc", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = dto.MaNguoiDung ?? (object)DBNull.Value },
                new SqlParameter("@TenDanhMuc", SqlDbType.NVarChar, 100) { Value = dto.TenDanhMuc },
                new SqlParameter("@NhomDanhMuc", SqlDbType.VarChar, 20) { Value = dto.NhomDanhMuc },
                new SqlParameter("@BieuTuong", SqlDbType.VarChar, 100) { Value = (object?)dto.BieuTuong ?? DBNull.Value },
                new SqlParameter("@TrangThai", SqlDbType.Bit) { Value = dto.TrangThai },
                pNewId
            };

            DatabaseHelpers.ExecuteNonQuery("dbo.sp_DanhMuc_Insert", parameters);

            if (pNewId.Value != null && pNewId.Value != DBNull.Value)
            {
                return Convert.ToInt32(pNewId.Value);
            }

            return 0;
        }

        /// <summary>
        /// Thực thi Stored Procedure cập nhật thông tin danh mục.
        /// </summary>
        public bool Update(DanhMucDTO dto)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = dto.MaDanhMuc },
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = dto.MaNguoiDung ?? 0 },
                new SqlParameter("@TenDanhMuc", SqlDbType.NVarChar, 100) { Value = dto.TenDanhMuc },
                new SqlParameter("@NhomDanhMuc", SqlDbType.VarChar, 20) { Value = dto.NhomDanhMuc },
                new SqlParameter("@BieuTuong", SqlDbType.VarChar, 100) { Value = (object?)dto.BieuTuong ?? DBNull.Value },
                new SqlParameter("@TrangThai", SqlDbType.Bit) { Value = dto.TrangThai }
            };

            int rows = DatabaseHelpers.ExecuteNonQuery("dbo.sp_DanhMuc_Update", parameters);
            return rows > 0 || rows == -1;
        }

        /// <summary>
        /// Thực thi Stored Procedure xóa danh mục cá nhân.
        /// </summary>
        public bool Delete(int maDanhMuc, int maNguoiDung)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = maDanhMuc },
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung }
            };

            int rows = DatabaseHelpers.ExecuteNonQuery("dbo.sp_DanhMuc_Delete", parameters);
            return rows > 0 || rows == -1;
        }

        /// <summary>
        /// Thực thi Stored Procedure bật/tắt trạng thái hoạt động của danh mục.
        /// </summary>
        public bool ToggleStatus(int maDanhMuc, int maNguoiDung, bool trangThai)
        {
            try
            {
                SqlParameter[] parameters = {
                    new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = maDanhMuc },
                    new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                    new SqlParameter("@TrangThai", SqlDbType.Bit) { Value = trangThai }
                };

                int rows = DatabaseHelpers.ExecuteNonQuery("dbo.sp_DanhMuc_ToggleStatus", parameters);
                return rows > 0 || rows == -1;
            }
            catch (SqlException ex) when (ex.Message.Contains("too many arguments", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    // Fallback tương thích nếu SP trong database hiện tại chỉ có 2 tham số (@MaDanhMuc, @MaNguoiDung)
                    SqlParameter[] legacyParameters = {
                        new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = maDanhMuc },
                        new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung }
                    };

                    int rows = DatabaseHelpers.ExecuteNonQuery("dbo.sp_DanhMuc_ToggleStatus", legacyParameters);
                    return rows > 0 || rows == -1;
                }
                catch
                {
                    // Nếu vẫn thất bại, cập nhật trực tiếp qua câu lệnh SQL
                    string sql = "UPDATE dbo.DanhMuc SET TrangThai = @TrangThai WHERE MaDanhMuc = @MaDanhMuc AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL)";
                    SqlParameter[] fallbackParams = {
                        new SqlParameter("@TrangThai", SqlDbType.Bit) { Value = trangThai },
                        new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = maDanhMuc },
                        new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung }
                    };
                    int rows = DatabaseHelpers.ExecuteNonQueryRaw(sql, fallbackParams);
                    return rows > 0 || rows == -1;
                }
            }
            catch
            {
                // Fallback trực tiếp bằng câu lệnh SQL nếu SP gặp sự cố bất ngờ
                string sql = "UPDATE dbo.DanhMuc SET TrangThai = @TrangThai WHERE MaDanhMuc = @MaDanhMuc AND (MaNguoiDung = @MaNguoiDung OR MaNguoiDung IS NULL)";
                SqlParameter[] fallbackParams = {
                    new SqlParameter("@TrangThai", SqlDbType.Bit) { Value = trangThai },
                    new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = maDanhMuc },
                    new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung }
                };
                int rows = DatabaseHelpers.ExecuteNonQueryRaw(sql, fallbackParams);
                return rows > 0 || rows == -1;
            }
        }

        /// <summary>
        /// Truy vấn dữ liệu thống kê danh mục của người dùng.
        /// </summary>
        public DanhMucThongKeDTO GetStatistics(int maNguoiDung)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_DanhMuc_GetStatistics", parameters);
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                return new DanhMucThongKeDTO
                {
                    TongDanhMuc = r["TongDanhMuc"] != DBNull.Value ? Convert.ToInt32(r["TongDanhMuc"]) : 0,
                    DangHoatDong = r["DangHoatDong"] != DBNull.Value ? Convert.ToInt32(r["DangHoatDong"]) : 0,
                    DanhMucKhac = r["DanhMucKhac"] != DBNull.Value ? Convert.ToInt32(r["DanhMucKhac"]) : 0
                };
            }

            return new DanhMucThongKeDTO();
        }

        /// <summary>
        /// Ánh xạ từ một DataRow sang đối tượng DanhMucDTO an toàn.
        /// </summary>
        private static DanhMucDTO MapDataRowToDTO(DataRow row)
        {
            return new DanhMucDTO
            {
                MaDanhMuc = Convert.ToInt32(row["MaDanhMuc"]),
                MaNguoiDung = row["MaNguoiDung"] != DBNull.Value ? Convert.ToInt32(row["MaNguoiDung"]) : null,
                TenDanhMuc = row["TenDanhMuc"]?.ToString() ?? string.Empty,
                NhomDanhMuc = row.Table.Columns.Contains("NhomDanhMuc") && row["NhomDanhMuc"] != DBNull.Value
                    ? row["NhomDanhMuc"].ToString()!
                    : "KHAC",
                BieuTuong = row["BieuTuong"] != DBNull.Value ? row["BieuTuong"]?.ToString() : "🏷️",
                TrangThai = row["TrangThai"] != DBNull.Value && Convert.ToBoolean(row["TrangThai"]),
                SoGiaoDich = row.Table.Columns.Contains("SoGiaoDich") && row["SoGiaoDich"] != DBNull.Value
                    ? Convert.ToInt32(row["SoGiaoDich"])
                    : 0,
                TongTien = row.Table.Columns.Contains("TongTien") && row["TongTien"] != DBNull.Value
                    ? Convert.ToDecimal(row["TongTien"])
                    : 0
            };
        }
        /// <summary>
        /// Tự động kiểm tra và khởi tạo bộ danh mục mặc định chuẩn theo hai nhóm CO_DINH và KHAC (idempotent).
        /// </summary>
        public void EnsureDefaultCategories()
        {
            try
            {
                string sql = @"
                IF NOT EXISTS (
                    SELECT 1 FROM dbo.DanhMuc 
                    WHERE MaNguoiDung IS NULL 
                      AND TenDanhMuc IN (N'Tiền nhà', N'Tiền điện', N'Tiền nước', N'Internet', N'Điện thoại',
                                         N'Học phí', N'Bảo hiểm', N'Trả góp', N'Gửi xe', N'Phí dịch vụ',
                                         N'Ăn uống', N'Cà phê', N'Đi chợ', N'Mua sắm', N'Đi lại',
                                         N'Xăng xe', N'Sức khỏe', N'Thuốc men', N'Giải trí', N'Du lịch',
                                         N'Làm đẹp', N'Quần áo', N'Hiếu hỉ, quà tặng', N'Thú cưng', N'Khác')
                    HAVING COUNT(DISTINCT TenDanhMuc) >= 25
                )
                BEGIN
                    -- 1. CỐ ĐỊNH (CO_DINH)
                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Tiền nhà')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Tiền nhà', 'CO_DINH', 'house', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'house', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Tiền nhà';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Tiền điện')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Tiền điện', 'CO_DINH', 'zap', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'zap', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Tiền điện';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Tiền nước')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Tiền nước', 'CO_DINH', 'droplets', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'droplets', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Tiền nước';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Internet')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Internet', 'CO_DINH', 'wifi', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'wifi', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Internet';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Điện thoại')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Điện thoại', 'CO_DINH', 'smartphone', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'smartphone', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Điện thoại';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Học phí')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Học phí', 'CO_DINH', 'graduation-cap', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'graduation-cap', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Học phí';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Bảo hiểm')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Bảo hiểm', 'CO_DINH', 'shield-check', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'shield-check', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Bảo hiểm';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Trả góp')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Trả góp', 'CO_DINH', 'calendar-clock', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'calendar-clock', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Trả góp';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Gửi xe')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Gửi xe', 'CO_DINH', 'parking-circle', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'parking-circle', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Gửi xe';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Phí dịch vụ')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Phí dịch vụ', 'CO_DINH', 'receipt', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'receipt', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Phí dịch vụ';

                    -- 2. KHÁC (KHAC)
                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Ăn uống')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Ăn uống', 'KHAC', 'utensils', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'utensils', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Ăn uống';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Cà phê')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Cà phê', 'KHAC', 'coffee', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'coffee', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Cà phê';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Đi chợ')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Đi chợ', 'KHAC', 'shopping-basket', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'shopping-basket', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Đi chợ';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Mua sắm')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Mua sắm', 'KHAC', 'shopping-bag', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'shopping-bag', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Mua sắm';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Đi lại')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Đi lại', 'KHAC', 'car', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'car', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Đi lại';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Xăng xe')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Xăng xe', 'KHAC', 'fuel', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'fuel', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Xăng xe';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Sức khỏe')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Sức khỏe', 'KHAC', 'heart-pulse', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'heart-pulse', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Sức khỏe';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Thuốc men')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Thuốc men', 'KHAC', 'pill', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'pill', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Thuốc men';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Giải trí')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Giải trí', 'KHAC', 'gamepad-2', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'gamepad-2', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Giải trí';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Du lịch')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Du lịch', 'KHAC', 'plane', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'plane', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Du lịch';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Làm đẹp')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Làm đẹp', 'KHAC', 'sparkles', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'sparkles', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Làm đẹp';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Quần áo')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Quần áo', 'KHAC', 'shirt', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'shirt', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Quần áo';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Hiếu hỉ, quà tặng')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Hiếu hỉ, quà tặng', 'KHAC', 'gift', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'gift', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Hiếu hỉ, quà tặng';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Thú cưng')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Thú cưng', 'KHAC', 'paw-print', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'paw-print', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Thú cưng';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Khác')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Khác', 'KHAC', 'ellipsis', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'ellipsis', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Khác';
                END";

                DatabaseHelpers.ExecuteNonQueryRaw(sql);

                // Đồng bộ và nâng cấp sp_DanhMuc_ToggleStatus để hỗ trợ cả 2 hoặc 3 tham số
                string fixToggleSp = @"
                CREATE OR ALTER PROCEDURE dbo.sp_DanhMuc_ToggleStatus
                    @MaDanhMuc INT,
                    @MaNguoiDung INT,
                    @TrangThai BIT = NULL
                AS
                BEGIN
                    SET NOCOUNT ON;
                    DECLARE @CurrentStatus BIT;
                    DECLARE @OwnerId INT;

                    SELECT @CurrentStatus = TrangThai, @OwnerId = MaNguoiDung
                    FROM dbo.DanhMuc
                    WHERE MaDanhMuc = @MaDanhMuc;

                    IF @CurrentStatus IS NULL
                    BEGIN
                        RAISERROR(N'Danh mục không tồn tại.', 16, 1);
                        RETURN;
                    END

                    IF @OwnerId IS NOT NULL AND @OwnerId <> @MaNguoiDung
                    BEGIN
                        RAISERROR(N'Bạn không có quyền thay đổi trạng thái danh mục này.', 16, 1);
                        RETURN;
                    END

                    UPDATE dbo.DanhMuc
                    SET TrangThai = ISNULL(@TrangThai, CASE WHEN @CurrentStatus = 1 THEN 0 ELSE 1 END)
                    WHERE MaDanhMuc = @MaDanhMuc;
                END;";

                DatabaseHelpers.ExecuteNonQueryRaw(fixToggleSp);
            }
            catch
            {
                // Không làm gián đoạn ứng dụng nếu kết nối database tạm bận
            }
        }
    }
}
