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
    }
}
