using System;
using System.Collections.Generic;
using System.Data;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public class DanhMucDAL
    {
        public List<DanhMucDTO> GetByUser(int maNguoiDung, string? loai = null)
        {
            var list = new List<DanhMucDTO>();
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@Loai", SqlDbType.VarChar, 20) { Value = (object?)loai ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_DanhMuc_GetByUser", parameters);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapDataRowToDTO(row));
            }

            return list;
        }

        private static DanhMucDTO MapDataRowToDTO(DataRow row)
        {
            return new DanhMucDTO
            {
                MaDanhMuc = Convert.ToInt32(row["MaDanhMuc"]),
                MaNguoiDung = row["MaNguoiDung"] != DBNull.Value ? Convert.ToInt32(row["MaNguoiDung"]) : null,
                TenDanhMuc = row["TenDanhMuc"]?.ToString() ?? string.Empty,
                Loai = row["Loai"]?.ToString() ?? "CHI",
                BieuTuong = row["BieuTuong"] != DBNull.Value ? row["BieuTuong"]?.ToString() : "🏷️",
                TrangThai = row["TrangThai"] != DBNull.Value && Convert.ToBoolean(row["TrangThai"])
            };
        }
    }
}
