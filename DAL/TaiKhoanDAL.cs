using System;
using System.Collections.Generic;
using System.Data;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public class TaiKhoanDAL
    {
        public List<TaiKhoanDTO> GetByUser(int maNguoiDung)
        {
            var list = new List<TaiKhoanDTO>();
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_TaiKhoan_GetByUser", parameters);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapDataRowToDTO(row));
            }

            return list;
        }

        public TaiKhoanDTO? GetById(int maNguoiDung, int maTaiKhoan)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@MaTaiKhoan", SqlDbType.Int) { Value = maTaiKhoan }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_TaiKhoan_GetById", parameters);

            if (dt.Rows.Count > 0)
            {
                return MapDataRowToDTO(dt.Rows[0]);
            }

            return null;
        }

        public TaiKhoanOverviewDTO GetTongSoDu(int maNguoiDung)
        {
            var overview = new TaiKhoanOverviewDTO();
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_TaiKhoan_GetTongSoDu", parameters);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                overview.TongSoDu = row["TongSoDu"] != DBNull.Value ? Convert.ToDecimal(row["TongSoDu"]) : 0;
                overview.SoTaiKhoan = row["SoTaiKhoan"] != DBNull.Value ? Convert.ToInt32(row["SoTaiKhoan"]) : 0;
                overview.SoDuTienMat = row["SoDuTienMat"] != DBNull.Value ? Convert.ToDecimal(row["SoDuTienMat"]) : 0;
                overview.SoDuNganHang = row["SoDuNganHang"] != DBNull.Value ? Convert.ToDecimal(row["SoDuNganHang"]) : 0;
                overview.SoDuViDienTu = row["SoDuViDienTu"] != DBNull.Value ? Convert.ToDecimal(row["SoDuViDienTu"]) : 0;
            }

            return overview;
        }

        public TaiKhoanDTO Insert(TaiKhoanDTO dto)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = dto.MaNguoiDung },
                new SqlParameter("@TenTaiKhoan", SqlDbType.NVarChar, 100) { Value = dto.TenTaiKhoan },
                new SqlParameter("@LoaiTaiKhoan", SqlDbType.NVarChar, 50) { Value = dto.LoaiTaiKhoan },
                new SqlParameter("@TenNganHang", SqlDbType.NVarChar, 100) { Value = (object?)dto.TenNganHang ?? DBNull.Value },
                new SqlParameter("@SoTaiKhoan", SqlDbType.VarChar, 30) { Value = (object?)dto.SoTaiKhoan ?? DBNull.Value },
                new SqlParameter("@SoDu", SqlDbType.Decimal) { Value = dto.SoDu },
                new SqlParameter("@LoaiTien", SqlDbType.VarChar, 10) { Value = string.IsNullOrWhiteSpace(dto.LoaiTien) ? "VND" : dto.LoaiTien },
                new SqlParameter("@TrangThai", SqlDbType.Bit) { Value = dto.TrangThai }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_TaiKhoan_Insert", parameters);

            if (dt.Rows.Count > 0)
            {
                return MapDataRowToDTO(dt.Rows[0]);
            }

            throw new Exception("Không thể lấy thông tin tài khoản sau khi thêm.");
        }

        public TaiKhoanDTO Update(TaiKhoanDTO dto)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = dto.MaNguoiDung },
                new SqlParameter("@MaTaiKhoan", SqlDbType.Int) { Value = dto.MaTaiKhoan },
                new SqlParameter("@TenTaiKhoan", SqlDbType.NVarChar, 100) { Value = dto.TenTaiKhoan },
                new SqlParameter("@LoaiTaiKhoan", SqlDbType.NVarChar, 50) { Value = dto.LoaiTaiKhoan },
                new SqlParameter("@TenNganHang", SqlDbType.NVarChar, 100) { Value = (object?)dto.TenNganHang ?? DBNull.Value },
                new SqlParameter("@SoTaiKhoan", SqlDbType.VarChar, 30) { Value = (object?)dto.SoTaiKhoan ?? DBNull.Value },
                new SqlParameter("@TrangThai", SqlDbType.Bit) { Value = dto.TrangThai }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_TaiKhoan_Update", parameters);

            if (dt.Rows.Count > 0)
            {
                return MapDataRowToDTO(dt.Rows[0]);
            }

            throw new Exception("Không thể cập nhật thông tin tài khoản.");
        }

        public bool Delete(int maNguoiDung, int maTaiKhoan)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@MaTaiKhoan", SqlDbType.Int) { Value = maTaiKhoan }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_TaiKhoan_Delete", parameters);
            return dt.Rows.Count > 0;
        }

        public TaiKhoanDTO NapTien(int maNguoiDung, int maTaiKhoan, decimal soTien, string? ghiChu)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@MaTaiKhoan", SqlDbType.Int) { Value = maTaiKhoan },
                new SqlParameter("@SoTien", SqlDbType.Decimal) { Value = soTien },
                new SqlParameter("@GhiChu", SqlDbType.NVarChar, 255) { Value = (object?)ghiChu ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_TaiKhoan_NapTien", parameters);

            if (dt.Rows.Count > 0)
            {
                return MapDataRowToDTO(dt.Rows[0]);
            }

            throw new Exception("Không thể thực hiện nạp tiền vào tài khoản.");
        }

        public TaiKhoanDTO RutTien(int maNguoiDung, int maTaiKhoan, decimal soTien, string? ghiChu)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@MaTaiKhoan", SqlDbType.Int) { Value = maTaiKhoan },
                new SqlParameter("@SoTien", SqlDbType.Decimal) { Value = soTien },
                new SqlParameter("@GhiChu", SqlDbType.NVarChar, 255) { Value = (object?)ghiChu ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_TaiKhoan_RutTien", parameters);

            if (dt.Rows.Count > 0)
            {
                return MapDataRowToDTO(dt.Rows[0]);
            }

            throw new Exception("Không thể thực hiện rút tiền từ tài khoản.");
        }

        private static TaiKhoanDTO MapDataRowToDTO(DataRow row)
        {
            return new TaiKhoanDTO
            {
                MaTaiKhoan = Convert.ToInt32(row["MaTaiKhoan"]),
                MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
                TenTaiKhoan = row["TenTaiKhoan"]?.ToString() ?? string.Empty,
                LoaiTaiKhoan = row["LoaiTaiKhoan"]?.ToString() ?? string.Empty,
                TenNganHang = row["TenNganHang"] != DBNull.Value ? row["TenNganHang"]?.ToString() : null,
                SoTaiKhoan = row["SoTaiKhoan"] != DBNull.Value ? row["SoTaiKhoan"]?.ToString() : null,
                SoDu = row["SoDu"] != DBNull.Value ? Convert.ToDecimal(row["SoDu"]) : 0,
                LoaiTien = row["LoaiTien"]?.ToString() ?? "VND",
                NgayTao = row["NgayTao"] != DBNull.Value ? Convert.ToDateTime(row["NgayTao"]) : DateTime.MinValue,
                TrangThai = row["TrangThai"] != DBNull.Value && Convert.ToBoolean(row["TrangThai"])
            };
        }
    }
}
