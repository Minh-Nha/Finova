using System;
using System.Collections.Generic;
using System.Data;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public class MucTieuDAL
    {
        public List<MucTieuDTO> GetByUser(int maNguoiDung, string? trangThai = null, string? tuKhoa = null)
        {
            var list = new List<MucTieuDTO>();
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@TrangThai", SqlDbType.VarChar, 30) { Value = (object?)trangThai ?? DBNull.Value },
                new SqlParameter("@TuKhoa", SqlDbType.NVarChar, 100) { Value = (object?)tuKhoa ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_MucTieu_GetByUser", parameters);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapDataRowToDTO(row));
            }

            return list;
        }

        public MucTieuDTO? GetById(int maNguoiDung, int maMucTieu)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@MaMucTieu", SqlDbType.Int) { Value = maMucTieu }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_MucTieu_GetById", parameters);
            if (dt.Rows.Count > 0)
            {
                return MapDataRowToDTO(dt.Rows[0]);
            }

            return null;
        }

        public MucTieuThongKeDTO GetThongKe(int maNguoiDung)
        {
            var thongKe = new MucTieuThongKeDTO();
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_MucTieu_GetThongKe", parameters);
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                thongKe.TongMucTieu = row["TongMucTieu"] != DBNull.Value ? Convert.ToInt32(row["TongMucTieu"]) : 0;
                thongKe.DangThucHien = row["DangThucHien"] != DBNull.Value ? Convert.ToInt32(row["DangThucHien"]) : 0;
                thongKe.DaHoanThanh = row["DaHoanThanh"] != DBNull.Value ? Convert.ToInt32(row["DaHoanThanh"]) : 0;
                thongKe.TamDung = row["TamDung"] != DBNull.Value ? Convert.ToInt32(row["TamDung"]) : 0;
                thongKe.DaHuy = row["DaHuy"] != DBNull.Value ? Convert.ToInt32(row["DaHuy"]) : 0;
                thongKe.TongTienDaTichLuy = row["TongTienDaTichLuy"] != DBNull.Value ? Convert.ToDecimal(row["TongTienDaTichLuy"]) : 0;
                thongKe.TongTienMucTieu = row["TongTienMucTieu"] != DBNull.Value ? Convert.ToDecimal(row["TongTienMucTieu"]) : 0;
                thongKe.TienDoTongThe = row["TienDoTongThe"] != DBNull.Value ? Convert.ToDouble(row["TienDoTongThe"]) : 0;
            }

            return thongKe;
        }

        public int Insert(MucTieuDTO dto)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = dto.MaNguoiDung },
                new SqlParameter("@TenMucTieu", SqlDbType.NVarChar, 100) { Value = dto.TenMucTieu },
                new SqlParameter("@MoTa", SqlDbType.NVarChar, 255) { Value = (object?)dto.MoTa ?? DBNull.Value },
                DecimalParameter("@SoTienMucTieu", dto.SoTienMucTieu),
                DecimalParameter("@SoTienHienTai", dto.SoTienHienTai),
                new SqlParameter("@NgayBatDau", SqlDbType.Date) { Value = dto.NgayBatDau },
                new SqlParameter("@HanHoanThanh", SqlDbType.Date) { Value = dto.HanHoanThanh },
                new SqlParameter("@MauSac", SqlDbType.VarChar, 20) { Value = dto.MauSac },
                new SqlParameter("@MucDoUuTien", SqlDbType.NVarChar, 30) { Value = dto.MucDoUuTien },
                DecimalParameter("@SoTienMoiThang", dto.SoTienMoiThang)
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_MucTieu_Insert", parameters);
            if (dt.Rows.Count > 0)
            {
                return Convert.ToInt32(dt.Rows[0]["MaMucTieu"]);
            }

            return 0;
        }

        public bool Update(MucTieuDTO dto)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = dto.MaNguoiDung },
                new SqlParameter("@MaMucTieu", SqlDbType.Int) { Value = dto.MaMucTieu },
                new SqlParameter("@TenMucTieu", SqlDbType.NVarChar, 100) { Value = dto.TenMucTieu },
                new SqlParameter("@MoTa", SqlDbType.NVarChar, 255) { Value = (object?)dto.MoTa ?? DBNull.Value },
                DecimalParameter("@SoTienMucTieu", dto.SoTienMucTieu),
                new SqlParameter("@HanHoanThanh", SqlDbType.Date) { Value = dto.HanHoanThanh },
                new SqlParameter("@MauSac", SqlDbType.VarChar, 20) { Value = dto.MauSac },
                new SqlParameter("@MucDoUuTien", SqlDbType.NVarChar, 30) { Value = dto.MucDoUuTien },
                DecimalParameter("@SoTienMoiThang", dto.SoTienMoiThang),
                new SqlParameter("@TrangThai", SqlDbType.VarChar, 30) { Value = (object?)dto.TrangThai ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_MucTieu_Update", parameters);
            return dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0]["RowsAffected"]) > 0;
        }

        public (bool Success, string ResultType, string Message) Delete(int maNguoiDung, int maMucTieu)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@MaMucTieu", SqlDbType.Int) { Value = maMucTieu }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_MucTieu_Delete", parameters);
            if (dt.Rows.Count > 0)
            {
                string ketQua = dt.Rows[0]["KetQua"].ToString() ?? "";
                string thongBao = dt.Rows[0]["ThongBao"].ToString() ?? "";
                return (true, ketQua, thongBao);
            }

            return (false, "FAILED", "Không thể xóa mục tiêu.");
        }

        public MucTieuDTO? NapTien(int maNguoiDung, int maMucTieu, decimal soTienNap, DateTime ngayNap, string? ghiChu)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@MaMucTieu", SqlDbType.Int) { Value = maMucTieu },
                DecimalParameter("@SoTienNap", soTienNap),
                new SqlParameter("@NgayNap", SqlDbType.DateTime2) { Value = ngayNap },
                new SqlParameter("@GhiChu", SqlDbType.NVarChar, 255) { Value = (object?)ghiChu ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_MucTieu_NapTien", parameters);
            if (dt.Rows.Count > 0)
            {
                return MapDataRowToDTO(dt.Rows[0]);
            }

            return null;
        }

        public List<LichSuNapTienMucTieuDTO> GetLichSuNapTien(int maNguoiDung, int maMucTieu)
        {
            var list = new List<LichSuNapTienMucTieuDTO>();
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@MaMucTieu", SqlDbType.Int) { Value = maMucTieu }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_MucTieu_GetLichSuNapTien", parameters);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new LichSuNapTienMucTieuDTO
                {
                    MaLichSu = Convert.ToInt32(row["MaLichSu"]),
                    MaMucTieu = Convert.ToInt32(row["MaMucTieu"]),
                    MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
                    SoTienNap = Convert.ToDecimal(row["SoTienNap"]),
                    NgayNap = Convert.ToDateTime(row["NgayNap"]),
                    GhiChu = row["GhiChu"] != DBNull.Value ? row["GhiChu"].ToString() : null
                });
            }

            return list;
        }

        public bool CapNhatTrangThai(int maNguoiDung, int maMucTieu, string trangThaiMoi)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@MaMucTieu", SqlDbType.Int) { Value = maMucTieu },
                new SqlParameter("@TrangThaiMoi", SqlDbType.VarChar, 30) { Value = trangThaiMoi }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_MucTieu_CapNhatTrangThai", parameters);
            return dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0]["RowsAffected"]) > 0;
        }

        private static SqlParameter DecimalParameter(string name, decimal value) => new(name, SqlDbType.Decimal)
        {
            Precision = 18,
            Scale = 2,
            Value = value
        };

        private MucTieuDTO MapDataRowToDTO(DataRow row)
        {
            return new MucTieuDTO
            {
                MaMucTieu = Convert.ToInt32(row["MaMucTieu"]),
                MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
                TenMucTieu = row["TenMucTieu"].ToString() ?? string.Empty,
                MoTa = row["MoTa"] != DBNull.Value ? row["MoTa"].ToString() : null,
                SoTienMucTieu = Convert.ToDecimal(row["SoTienMucTieu"]),
                SoTienHienTai = Convert.ToDecimal(row["SoTienHienTai"]),
                NgayBatDau = Convert.ToDateTime(row["NgayBatDau"]),
                HanHoanThanh = Convert.ToDateTime(row["HanHoanThanh"]),
                TrangThai = row["TrangThai"].ToString() ?? "DANG_THUC_HIEN",
                NgayTao = Convert.ToDateTime(row["NgayTao"]),
                MauSac = row.Table.Columns.Contains("MauSac") && row["MauSac"] != DBNull.Value ? row["MauSac"].ToString()! : "#E8472A",
                MucDoUuTien = row.Table.Columns.Contains("MucDoUuTien") && row["MucDoUuTien"] != DBNull.Value ? row["MucDoUuTien"].ToString()! : "Trung bình",
                SoTienMoiThang = row.Table.Columns.Contains("SoTienMoiThang") && row["SoTienMoiThang"] != DBNull.Value ? Convert.ToDecimal(row["SoTienMoiThang"]) : 0,
                PhanTramHoanThanh = row.Table.Columns.Contains("PhanTramHoanThanh") && row["PhanTramHoanThanh"] != DBNull.Value ? Convert.ToDouble(row["PhanTramHoanThanh"]) : 0,
                SoTienConThieu = row.Table.Columns.Contains("SoTienConThieu") && row["SoTienConThieu"] != DBNull.Value ? Convert.ToDecimal(row["SoTienConThieu"]) : 0,
                SoNgayConLai = row.Table.Columns.Contains("SoNgayConLai") && row["SoNgayConLai"] != DBNull.Value ? Convert.ToInt32(row["SoNgayConLai"]) : 0,
                SoLanNapTien = row.Table.Columns.Contains("SoLanNapTien") && row["SoLanNapTien"] != DBNull.Value ? Convert.ToInt32(row["SoLanNapTien"]) : 0
            };
        }
    }
}
