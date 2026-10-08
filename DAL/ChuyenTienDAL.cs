using System;
using System.Collections.Generic;
using System.Data;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public class ChuyenTienDAL
    {
        public List<TaiKhoanDTO> GetAccountsByUser(int maNguoiDung)
        {
            var list = new List<TaiKhoanDTO>();
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_ChuyenTien_GetAccounts", parameters);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new TaiKhoanDTO
                {
                    MaTaiKhoan = Convert.ToInt32(row["MaTaiKhoan"]),
                    MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
                    TenTaiKhoan = row["TenTaiKhoan"]?.ToString() ?? string.Empty,
                    LoaiTaiKhoan = row["LoaiTaiKhoan"]?.ToString() ?? string.Empty,
                    TenNganHang = row["TenNganHang"] != DBNull.Value ? row["TenNganHang"]?.ToString() : null,
                    SoTaiKhoan = row["SoTaiKhoan"] != DBNull.Value ? row["SoTaiKhoan"]?.ToString() : null,
                    SoDu = row["SoDu"] != DBNull.Value ? Convert.ToDecimal(row["SoDu"]) : 0,
                    LoaiTien = row["LoaiTien"]?.ToString() ?? "VND",
                    NgayTao = row["NgayTao"] != DBNull.Value ? Convert.ToDateTime(row["NgayTao"]) : DateTime.Now,
                    TrangThai = row["TrangThai"] != DBNull.Value && Convert.ToBoolean(row["TrangThai"])
                });
            }

            return list;
        }

        public List<ChuyenTienDTO> GetHistoryByUser(int maNguoiDung, int top = 20)
        {
            var list = new List<ChuyenTienDTO>();
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@Top", SqlDbType.Int) { Value = top }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_ChuyenTien_GetByUser", parameters);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new ChuyenTienDTO
                {
                    MaChuyenTien = Convert.ToInt64(row["MaChuyenTien"]),
                    MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
                    TaiKhoanNguon = Convert.ToInt32(row["TaiKhoanNguon"]),
                    TenTaiKhoanNguon = row["TenTaiKhoanNguon"]?.ToString() ?? string.Empty,
                    LoaiTaiKhoanNguon = row["LoaiTaiKhoanNguon"]?.ToString() ?? string.Empty,
                    TaiKhoanDich = Convert.ToInt32(row["TaiKhoanDich"]),
                    TenTaiKhoanDich = row["TenTaiKhoanDich"]?.ToString() ?? string.Empty,
                    LoaiTaiKhoanDich = row["LoaiTaiKhoanDich"]?.ToString() ?? string.Empty,
                    SoTien = Convert.ToDecimal(row["SoTien"]),
                    NgayChuyen = Convert.ToDateTime(row["NgayChuyen"]),
                    NoiDung = row["NoiDung"] != DBNull.Value ? row["NoiDung"]?.ToString() : null,
                    NgayTao = Convert.ToDateTime(row["NgayTao"])
                });
            }

            return list;
        }

        public long ExecuteTransfer(ChuyenTienDTO dto)
        {
            var pOut = new SqlParameter("@MaChuyenTienMoi", SqlDbType.BigInt)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = dto.MaNguoiDung },
                new SqlParameter("@TaiKhoanNguon", SqlDbType.Int) { Value = dto.TaiKhoanNguon },
                new SqlParameter("@TaiKhoanDich", SqlDbType.Int) { Value = dto.TaiKhoanDich },
                new SqlParameter("@SoTien", SqlDbType.Decimal) { Value = dto.SoTien },
                new SqlParameter("@NgayChuyen", SqlDbType.DateTime) { Value = dto.NgayChuyen },
                new SqlParameter("@NoiDung", SqlDbType.NVarChar, 255) { Value = (object?)dto.NoiDung ?? DBNull.Value },
                pOut
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_ChuyenTien_ThucHien", parameters);

            if (pOut.Value != null && pOut.Value != DBNull.Value)
            {
                return Convert.ToInt64(pOut.Value);
            }

            if (dt.Rows.Count > 0 && dt.Rows[0]["MaChuyenTien"] != DBNull.Value)
            {
                return Convert.ToInt64(dt.Rows[0]["MaChuyenTien"]);
            }

            return 0;
        }
    }
}
