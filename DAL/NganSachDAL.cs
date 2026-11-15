using System;
using System.Collections.Generic;
using System.Data;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public class NganSachDAL
    {
        public List<NganSachDTO> GetList(
            int maNguoiDung,
            string? keyword = null,
            string? statusFilter = null,
            string? cycleFilter = null,
            int? thang = null,
            int? nam = null)
        {
            var list = new List<NganSachDTO>();
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = (object?)keyword ?? DBNull.Value },
                new SqlParameter("@StatusFilter", SqlDbType.VarChar, 20) { Value = (object?)statusFilter ?? DBNull.Value },
                new SqlParameter("@CycleFilter", SqlDbType.VarChar, 20) { Value = (object?)cycleFilter ?? DBNull.Value },
                new SqlParameter("@Thang", SqlDbType.Int) { Value = (object?)thang ?? DBNull.Value },
                new SqlParameter("@Nam", SqlDbType.Int) { Value = (object?)nam ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_NganSach_GetList", parameters);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapRowToDTO(row));
            }

            return list;
        }

        public NganSachDTO? GetById(int maNganSach, int maNguoiDung)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaNganSach", SqlDbType.Int) { Value = maNganSach },
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_NganSach_GetById", parameters);
            if (dt.Rows.Count > 0)
            {
                return MapRowToDTO(dt.Rows[0]);
            }

            return null;
        }

        public int Insert(NganSachDTO dto)
        {
            var pNewId = new SqlParameter("@NewMaNganSach", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = dto.MaNguoiDung },
                new SqlParameter("@TenNganSach", SqlDbType.NVarChar, 100) { Value = dto.TenNganSach },
                new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = dto.MaDanhMuc },
                new SqlParameter("@NgayBatDau", SqlDbType.Date) { Value = dto.NgayBatDau },
                new SqlParameter("@NgayKetThuc", SqlDbType.Date) { Value = dto.NgayKetThuc },
                new SqlParameter("@HanMuc", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = dto.TongNganSach },
                new SqlParameter("@ChuKy", SqlDbType.VarChar, 20) { Value = dto.ChuKy },
                pNewId
            };

            DatabaseHelpers.ExecuteNonQuery("dbo.sp_NganSach_Insert", parameters);
            return pNewId.Value != DBNull.Value ? Convert.ToInt32(pNewId.Value) : 0;
        }

        public bool Update(NganSachDTO dto)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaNganSach", SqlDbType.Int) { Value = dto.MaNganSach },
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = dto.MaNguoiDung },
                new SqlParameter("@TenNganSach", SqlDbType.NVarChar, 100) { Value = dto.TenNganSach },
                new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = dto.MaDanhMuc },
                new SqlParameter("@NgayBatDau", SqlDbType.Date) { Value = dto.NgayBatDau },
                new SqlParameter("@NgayKetThuc", SqlDbType.Date) { Value = dto.NgayKetThuc },
                new SqlParameter("@HanMuc", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = dto.TongNganSach },
                new SqlParameter("@ChuKy", SqlDbType.VarChar, 20) { Value = dto.ChuKy }
            };

            DatabaseHelpers.ExecuteNonQuery("dbo.sp_NganSach_Update", parameters);
            return true;
        }

        public bool Delete(int maNganSach, int maNguoiDung)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaNganSach", SqlDbType.Int) { Value = maNganSach },
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung }
            };

            DatabaseHelpers.ExecuteNonQuery("dbo.sp_NganSach_Delete", parameters);
            return true;
        }

        public NganSachThongKeDTO GetStatistics(int maNguoiDung, int? thang = null, int? nam = null)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@Thang", SqlDbType.Int) { Value = (object?)thang ?? DBNull.Value },
                new SqlParameter("@Nam", SqlDbType.Int) { Value = (object?)nam ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_NganSach_GetStatistics", parameters);
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                return new NganSachThongKeDTO
                {
                    TongNganSach = r["TongNganSach"] != DBNull.Value ? Convert.ToDecimal(r["TongNganSach"]) : 0,
                    TongDaChi = r["TongDaChi"] != DBNull.Value ? Convert.ToDecimal(r["TongDaChi"]) : 0,
                    TongConLai = r["TongConLai"] != DBNull.Value ? Convert.ToDecimal(r["TongConLai"]) : 0,
                    SoNganSachVuot = r["SoNganSachVuot"] != DBNull.Value ? Convert.ToInt32(r["SoNganSachVuot"]) : 0,
                    SoNganSachSapVuot = r["SoNganSachSapVuot"] != DBNull.Value ? Convert.ToInt32(r["SoNganSachSapVuot"]) : 0,
                    TongSoNganSach = r["TongSoNganSach"] != DBNull.Value ? Convert.ToInt32(r["TongSoNganSach"]) : 0
                };
            }

            return new NganSachThongKeDTO();
        }

        public List<NganSachCategoryBreakdownDTO> GetCategoryBreakdown(int maNguoiDung, int? thang = null, int? nam = null)
        {
            var list = new List<NganSachCategoryBreakdownDTO>();
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@Thang", SqlDbType.Int) { Value = (object?)thang ?? DBNull.Value },
                new SqlParameter("@Nam", SqlDbType.Int) { Value = (object?)nam ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_NganSach_GetCategoryBreakdown", parameters);
            decimal totalSpent = 0;
            foreach (DataRow r in dt.Rows)
            {
                totalSpent += r["DaChi"] != DBNull.Value ? Convert.ToDecimal(r["DaChi"]) : 0;
            }

            string[] colors = { "#E8472A", "#E84393", "#F1C40F", "#6C5CE7", "#FF7675", "#00CEC9", "#00C48C", "#3B82F6" };
            int cIndex = 0;

            foreach (DataRow r in dt.Rows)
            {
                decimal daChi = r["DaChi"] != DBNull.Value ? Convert.ToDecimal(r["DaChi"]) : 0;
                decimal hanMuc = r["HanMuc"] != DBNull.Value ? Convert.ToDecimal(r["HanMuc"]) : 0;
                double pct = totalSpent > 0 ? (double)(daChi / totalSpent * 100) : 0;

                list.Add(new NganSachCategoryBreakdownDTO
                {
                    TenDanhMuc = r["TenDanhMuc"]?.ToString() ?? string.Empty,
                    BieuTuong = r["BieuTuong"]?.ToString() ?? "🎯",
                    HanMuc = hanMuc,
                    DaChi = daChi,
                    PhanTram = pct,
                    MauSac = colors[cIndex % colors.Length]
                });
                cIndex++;
            }

            return list;
        }

        private static NganSachDTO MapRowToDTO(DataRow row)
        {
            return new NganSachDTO
            {
                MaNganSach = Convert.ToInt32(row["MaNganSach"]),
                MaChiTiet = Convert.ToInt32(row["MaChiTiet"]),
                MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
                TenNganSach = row["TenNganSach"]?.ToString() ?? string.Empty,
                MaDanhMuc = Convert.ToInt32(row["MaDanhMuc"]),
                TenDanhMuc = row["TenDanhMuc"]?.ToString() ?? string.Empty,
                BieuTuong = row["BieuTuong"]?.ToString() ?? "🎯",
                NgayBatDau = Convert.ToDateTime(row["NgayBatDau"]),
                NgayKetThuc = Convert.ToDateTime(row["NgayKetThuc"]),
                ChuKy = row.Table.Columns.Contains("ChuKy") && row["ChuKy"] != DBNull.Value ? row["ChuKy"].ToString()! : "TUY_CHON",
                TongNganSach = Convert.ToDecimal(row["TongNganSach"]),
                DaChiTieu = Convert.ToDecimal(row["DaChiTieu"]),
                TrangThai = Convert.ToBoolean(row["TrangThai"]),
                NgayTao = Convert.ToDateTime(row["NgayTao"])
            };
        }
    }
}
