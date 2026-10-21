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
        /// Truy vấn danh sách danh mục theo người dùng và loại giao dịch (THU/CHI).
        /// </summary>
        public List<DanhMucDTO> GetByUser(int maNguoiDung, string? loai = null)
        {
            return GetList(maNguoiDung, null, loai, null, null, null);
        }

        /// <summary>
        /// Truy vấn danh sách danh mục theo bộ lọc tổng hợp gồm nhóm, loại, trạng thái, từ khóa và sắp xếp.
        /// </summary>
        public List<DanhMucDTO> GetList(int maNguoiDung, string? nhomDanhMuc = null, string? loai = null, bool? trangThai = null, string? keyword = null, string? sortBy = null)
        {
            var list = new List<DanhMucDTO>();
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@NhomDanhMuc", SqlDbType.VarChar, 20) { Value = (object?)nhomDanhMuc ?? DBNull.Value },
                new SqlParameter("@Loai", SqlDbType.VarChar, 20) { Value = (object?)loai ?? DBNull.Value },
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
                new SqlParameter("@Loai", SqlDbType.VarChar, 20) { Value = dto.Loai },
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
                new SqlParameter("@Loai", SqlDbType.VarChar, 20) { Value = dto.Loai },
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
            SqlParameter[] parameters = {
                new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = maDanhMuc },
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@TrangThai", SqlDbType.Bit) { Value = trangThai }
            };

            int rows = DatabaseHelpers.ExecuteNonQuery("dbo.sp_DanhMuc_ToggleStatus", parameters);
            return rows > 0 || rows == -1;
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
                    DanhMucCoDinh = r["DanhMucCoDinh"] != DBNull.Value ? Convert.ToInt32(r["DanhMucCoDinh"]) : 0,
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
                Loai = row["Loai"]?.ToString() ?? "CHI",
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
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Tiền nhà', 'CHI', 'CO_DINH', 'house', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'house', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Tiền nhà';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Tiền điện')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Tiền điện', 'CHI', 'CO_DINH', 'zap', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'zap', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Tiền điện';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Tiền nước')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Tiền nước', 'CHI', 'CO_DINH', 'droplets', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'droplets', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Tiền nước';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Internet')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Internet', 'CHI', 'CO_DINH', 'wifi', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'wifi', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Internet';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Điện thoại')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Điện thoại', 'CHI', 'CO_DINH', 'smartphone', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'smartphone', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Điện thoại';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Học phí')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Học phí', 'CHI', 'CO_DINH', 'graduation-cap', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'graduation-cap', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Học phí';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Bảo hiểm')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Bảo hiểm', 'CHI', 'CO_DINH', 'shield-check', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'shield-check', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Bảo hiểm';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Trả góp')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Trả góp', 'CHI', 'CO_DINH', 'calendar-clock', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'calendar-clock', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Trả góp';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Gửi xe')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Gửi xe', 'CHI', 'CO_DINH', 'parking-circle', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'parking-circle', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Gửi xe';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Phí dịch vụ')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Phí dịch vụ', 'CHI', 'CO_DINH', 'receipt', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'CO_DINH', BieuTuong = 'receipt', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Phí dịch vụ';

                    -- 2. KHÁC (KHAC)
                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Ăn uống')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Ăn uống', 'CHI', 'KHAC', 'utensils', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'utensils', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Ăn uống';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Cà phê')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Cà phê', 'CHI', 'KHAC', 'coffee', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'coffee', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Cà phê';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Đi chợ')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Đi chợ', 'CHI', 'KHAC', 'shopping-basket', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'shopping-basket', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Đi chợ';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Mua sắm')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Mua sắm', 'CHI', 'KHAC', 'shopping-bag', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'shopping-bag', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Mua sắm';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Đi lại')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Đi lại', 'CHI', 'KHAC', 'car', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'car', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Đi lại';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Xăng xe')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Xăng xe', 'CHI', 'KHAC', 'fuel', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'fuel', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Xăng xe';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Sức khỏe')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Sức khỏe', 'CHI', 'KHAC', 'heart-pulse', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'heart-pulse', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Sức khỏe';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Thuốc men')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Thuốc men', 'CHI', 'KHAC', 'pill', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'pill', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Thuốc men';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Giải trí')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Giải trí', 'CHI', 'KHAC', 'gamepad-2', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'gamepad-2', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Giải trí';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Du lịch')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Du lịch', 'CHI', 'KHAC', 'plane', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'plane', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Du lịch';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Làm đẹp')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Làm đẹp', 'CHI', 'KHAC', 'sparkles', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'sparkles', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Làm đẹp';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Quần áo')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Quần áo', 'CHI', 'KHAC', 'shirt', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'shirt', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Quần áo';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Hiếu hỉ, quà tặng')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Hiếu hỉ, quà tặng', 'CHI', 'KHAC', 'gift', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'gift', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Hiếu hỉ, quà tặng';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Thú cưng')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Thú cưng', 'CHI', 'KHAC', 'paw-print', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'paw-print', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Thú cưng';

                    IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Khác')
                        INSERT INTO dbo.DanhMuc (MaNguoiDung, TenDanhMuc, Loai, NhomDanhMuc, BieuTuong, TrangThai) VALUES (NULL, N'Khác', 'CHI', 'KHAC', 'ellipsis', 1);
                    ELSE UPDATE dbo.DanhMuc SET NhomDanhMuc = 'KHAC', BieuTuong = 'ellipsis', Loai = 'CHI', TrangThai = 1 WHERE MaNguoiDung IS NULL AND TenDanhMuc = N'Khác';
                END";

                DatabaseHelpers.ExecuteNonQueryRaw(sql);
            }
            catch
            {
                // Không làm gián đoạn ứng dụng nếu kết nối database tạm bận
            }
        }
    }
}
