using System;
using System.Collections.Generic;
using System.Data;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public class DinhKyDAL
    {
        public List<DinhKyDTO> GetByUser(int maNguoiDung, DinhKyFilterDTO? filter = null)
        {
            var list = new List<DinhKyDTO>();

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = (object?)filter?.Keyword ?? DBNull.Value },
                new SqlParameter("@Loai", SqlDbType.VarChar, 20) { Value = (object?)filter?.Loai ?? DBNull.Value },
                new SqlParameter("@TrangThaiText", SqlDbType.VarChar, 20) { Value = (object?)filter?.TrangThaiText ?? DBNull.Value },
                new SqlParameter("@TanSuat", SqlDbType.VarChar, 30) { Value = (object?)filter?.TanSuat ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_DinhKy_GetByUser", parameters.ToArray());

            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapRowToDTO(row));
            }

            return list;
        }

        public DinhKyDTO? GetById(int maNguoiDung, int maDinhKy)
        {
            var parameters = new[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@MaDinhKy", SqlDbType.Int) { Value = maDinhKy }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_DinhKy_GetById", parameters);
            if (dt.Rows.Count > 0)
            {
                return MapRowToDTO(dt.Rows[0]);
            }
            return null;
        }

        public DinhKyThongKeDTO GetThongKe(int maNguoiDung)
        {
            var result = new DinhKyThongKeDTO();
            var parameters = new[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_DinhKy_GetThongKe", parameters);
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                result.TongChiThang = row["TongChiThang"] != DBNull.Value ? Convert.ToDecimal(row["TongChiThang"]) : 0;
                result.TongThuThang = row["TongThuThang"] != DBNull.Value ? Convert.ToDecimal(row["TongThuThang"]) : 0;
                result.SoLichHoatDong = row["SoLichHoatDong"] != DBNull.Value ? Convert.ToInt32(row["SoLichHoatDong"]) : 0;
                result.SoLichSapDenHan = row["SoLichSapDenHan"] != DBNull.Value ? Convert.ToInt32(row["SoLichSapDenHan"]) : 0;
                result.SoLichTamDung = row["SoLichTamDung"] != DBNull.Value ? Convert.ToInt32(row["SoLichTamDung"]) : 0;
                result.SoLichDaKetThuc = row["SoLichDaKetThuc"] != DBNull.Value ? Convert.ToInt32(row["SoLichDaKetThuc"]) : 0;
            }

            return result;
        }

        public DinhKyDTO Insert(DinhKyDTO dto)
        {
            var parameters = new[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = dto.MaNguoiDung },
                new SqlParameter("@TenGiaoDich", SqlDbType.NVarChar, 100) { Value = dto.TenGiaoDich },
                new SqlParameter("@Loai", SqlDbType.VarChar, 20) { Value = dto.Loai },
                DecimalParameter("@SoTien", dto.SoTien),
                new SqlParameter("@MaTaiKhoan", SqlDbType.Int) { Value = dto.TaiKhoanNguon },
                new SqlParameter("@TaiKhoanDich", SqlDbType.Int) { Value = (object?)dto.TaiKhoanDich ?? DBNull.Value },
                new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = (object?)dto.MaDanhMuc ?? DBNull.Value },
                new SqlParameter("@TanSuat", SqlDbType.VarChar, 30) { Value = dto.TanSuat },
                new SqlParameter("@NgayBatDau", SqlDbType.Date) { Value = dto.NgayBatDau.Date },
                new SqlParameter("@NgayTiepTheo", SqlDbType.Date) { Value = dto.NgayTiepTheo.Date },
                new SqlParameter("@NgayKetThuc", SqlDbType.Date) { Value = dto.NgayKetThuc.HasValue ? (object)dto.NgayKetThuc.Value.Date : DBNull.Value },
                new SqlParameter("@TongSoLanLap", SqlDbType.Int) { Value = (object?)dto.TongSoLanLap ?? DBNull.Value },
                new SqlParameter("@GhiChu", SqlDbType.NVarChar, 255) { Value = (object?)dto.GhiChu ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_DinhKy_Insert", parameters);
            if (dt.Rows.Count > 0)
            {
                return MapRowToDTO(dt.Rows[0]);
            }

            throw new Exception("Không nhận được dữ liệu trả về sau khi thêm lịch định kỳ.");
        }

        public DinhKyDTO Update(DinhKyDTO dto)
        {
            var parameters = new[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = dto.MaNguoiDung },
                new SqlParameter("@MaDinhKy", SqlDbType.Int) { Value = dto.MaDinhKy },
                new SqlParameter("@TenGiaoDich", SqlDbType.NVarChar, 100) { Value = dto.TenGiaoDich },
                new SqlParameter("@Loai", SqlDbType.VarChar, 20) { Value = dto.Loai },
                DecimalParameter("@SoTien", dto.SoTien),
                new SqlParameter("@MaTaiKhoan", SqlDbType.Int) { Value = dto.TaiKhoanNguon },
                new SqlParameter("@TaiKhoanDich", SqlDbType.Int) { Value = (object?)dto.TaiKhoanDich ?? DBNull.Value },
                new SqlParameter("@MaDanhMuc", SqlDbType.Int) { Value = (object?)dto.MaDanhMuc ?? DBNull.Value },
                new SqlParameter("@TanSuat", SqlDbType.VarChar, 30) { Value = dto.TanSuat },
                new SqlParameter("@NgayBatDau", SqlDbType.Date) { Value = dto.NgayBatDau.Date },
                new SqlParameter("@NgayTiepTheo", SqlDbType.Date) { Value = dto.NgayTiepTheo.Date },
                new SqlParameter("@NgayKetThuc", SqlDbType.Date) { Value = dto.NgayKetThuc.HasValue ? (object)dto.NgayKetThuc.Value.Date : DBNull.Value },
                new SqlParameter("@TongSoLanLap", SqlDbType.Int) { Value = (object?)dto.TongSoLanLap ?? DBNull.Value },
                new SqlParameter("@GhiChu", SqlDbType.NVarChar, 255) { Value = (object?)dto.GhiChu ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_DinhKy_Update", parameters);
            if (dt.Rows.Count > 0)
            {
                return MapRowToDTO(dt.Rows[0]);
            }

            throw new Exception("Không nhận được dữ liệu trả về sau khi cập nhật lịch định kỳ.");
        }

        public bool Delete(int maNguoiDung, int maDinhKy)
        {
            var parameters = new[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@MaDinhKy", SqlDbType.Int) { Value = maDinhKy }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_DinhKy_Delete", parameters);
            return dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0]["KetQua"]) == 1;
        }

        public bool CapNhatTrangThai(int maNguoiDung, int maDinhKy, string trangThaiText)
        {
            var parameters = new[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@MaDinhKy", SqlDbType.Int) { Value = maDinhKy },
                new SqlParameter("@TrangThaiText", SqlDbType.VarChar, 20) { Value = trangThaiText }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_DinhKy_CapNhatTrangThai", parameters);
            return dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0]["KetQua"]) == 1;
        }

        public List<LichSuThucHienDinhKyDTO> GetLichSuThucHien(int maNguoiDung, int maDinhKy, int top = 50)
        {
            var list = new List<LichSuThucHienDinhKyDTO>();
            var parameters = new[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@MaDinhKy", SqlDbType.Int) { Value = maDinhKy },
                new SqlParameter("@Top", SqlDbType.Int) { Value = top }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_DinhKy_GetLichSuThucHien", parameters);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new LichSuThucHienDinhKyDTO
                {
                    MaLichSu = Convert.ToInt64(row["MaLichSu"]),
                    MaDinhKy = Convert.ToInt32(row["MaDinhKy"]),
                    MaGiaoDich = row["MaGiaoDich"] != DBNull.Value ? Convert.ToInt64(row["MaGiaoDich"]) : null,
                    MaChuyenTien = row["MaChuyenTien"] != DBNull.Value ? Convert.ToInt64(row["MaChuyenTien"]) : null,
                    NgayThucHien = Convert.ToDateTime(row["NgayThucHien"]),
                    KyThucHien = Convert.ToDateTime(row["KyThucHien"]),
                    SoTien = Convert.ToDecimal(row["SoTien"]),
                    TrangThai = row["TrangThai"].ToString() ?? "THANH_CONG",
                    GhiChuLoi = row["GhiChuLoi"] != DBNull.Value ? row["GhiChuLoi"].ToString() : null
                });
            }

            return list;
        }

        public List<DinhKyDTO> GetDanhSachDenHan(int? maNguoiDung = null)
        {
            var list = new List<DinhKyDTO>();
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = (object?)maNguoiDung ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_DinhKy_GetDanhSachDenHan", parameters.ToArray());
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new DinhKyDTO
                {
                    MaDinhKy = Convert.ToInt32(row["MaDinhKy"]),
                    MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
                    TaiKhoanNguon = Convert.ToInt32(row["TaiKhoanNguon"]),
                    TaiKhoanDich = row["TaiKhoanDich"] != DBNull.Value ? Convert.ToInt32(row["TaiKhoanDich"]) : null,
                    MaDanhMuc = row["MaDanhMuc"] != DBNull.Value ? Convert.ToInt32(row["MaDanhMuc"]) : null,
                    TenGiaoDich = row["TenGiaoDich"].ToString() ?? string.Empty,
                    SoTien = Convert.ToDecimal(row["SoTien"]),
                    Loai = row["Loai"].ToString() ?? "CHI",
                    TanSuat = row["TanSuat"].ToString() ?? "HANG_THANG",
                    NgayBatDau = Convert.ToDateTime(row["NgayBatDau"]),
                    NgayTiepTheo = Convert.ToDateTime(row["NgayTiepTheo"]),
                    NgayKetThuc = row["NgayKetThuc"] != DBNull.Value ? Convert.ToDateTime(row["NgayKetThuc"]) : null,
                    SoLanDaThucHien = row["SoLanDaThucHien"] != DBNull.Value ? Convert.ToInt32(row["SoLanDaThucHien"]) : 0,
                    TongSoLanLap = row["TongSoLanLap"] != DBNull.Value ? Convert.ToInt32(row["TongSoLanLap"]) : null,
                    GhiChu = row["GhiChu"] != DBNull.Value ? row["GhiChu"].ToString() ?? "" : "",
                    TrangThaiText = row["TrangThaiText"].ToString() ?? "HOAT_DONG"
                });
            }

            return list;
        }

        public ThucThiDinhKyResultDTO ThucThiLich(int maNguoiDung, int maDinhKy, DateTime? kyThucHien = null)
        {
            var pMaLichSu = new SqlParameter("@MaLichSuOutput", SqlDbType.BigInt) { Direction = ParameterDirection.Output };
            var pTrangThai = new SqlParameter("@TrangThaiKetQua", SqlDbType.VarChar, 30) { Direction = ParameterDirection.Output };
            var pThongBao = new SqlParameter("@ThongBaoKetQua", SqlDbType.NVarChar, 500) { Direction = ParameterDirection.Output };

            var parameters = new[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@MaDinhKy", SqlDbType.Int) { Value = maDinhKy },
                new SqlParameter("@KyThucHien", SqlDbType.Date) { Value = kyThucHien.HasValue ? (object)kyThucHien.Value.Date : DBNull.Value },
                pMaLichSu,
                pTrangThai,
                pThongBao
            };

            DatabaseHelpers.ExecuteNonQuery("dbo.sp_DinhKy_ThucThiLich", parameters);

            return new ThucThiDinhKyResultDTO
            {
                MaDinhKy = maDinhKy,
                MaLichSu = pMaLichSu.Value != DBNull.Value ? Convert.ToInt64(pMaLichSu.Value) : 0,
                TrangThai = pTrangThai.Value != DBNull.Value ? pTrangThai.Value.ToString() ?? "THAT_BAI" : "THAT_BAI",
                ThongBao = pThongBao.Value != DBNull.Value ? pThongBao.Value.ToString() ?? "" : ""
            };
        }

        private static DinhKyDTO MapRowToDTO(DataRow row)
        {
            return new DinhKyDTO
            {
                MaDinhKy = Convert.ToInt32(row["MaDinhKy"]),
                MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
                TaiKhoanNguon = Convert.ToInt32(row["TaiKhoanNguon"]),
                TenTaiKhoanNguon = row["TenTaiKhoanNguon"] != DBNull.Value ? row["TenTaiKhoanNguon"].ToString() ?? "" : "",
                LoaiTaiKhoanNguon = row["LoaiTaiKhoanNguon"] != DBNull.Value ? row["LoaiTaiKhoanNguon"].ToString() ?? "" : "",
                SoDuNguon = row["SoDuNguon"] != DBNull.Value ? Convert.ToDecimal(row["SoDuNguon"]) : 0,

                TaiKhoanDich = row["TaiKhoanDich"] != DBNull.Value ? Convert.ToInt32(row["TaiKhoanDich"]) : null,
                TenTaiKhoanDich = row["TenTaiKhoanDich"] != DBNull.Value ? row["TenTaiKhoanDich"].ToString() ?? "" : "",
                LoaiTaiKhoanDich = row["LoaiTaiKhoanDich"] != DBNull.Value ? row["LoaiTaiKhoanDich"].ToString() ?? "" : "",

                MaDanhMuc = row["MaDanhMuc"] != DBNull.Value ? Convert.ToInt32(row["MaDanhMuc"]) : null,
                TenDanhMuc = row["TenDanhMuc"] != DBNull.Value ? row["TenDanhMuc"].ToString() ?? "" : "",
                BieuTuongDanhMuc = (row["BieuTuongDanhMuc"] != DBNull.Value && row["BieuTuongDanhMuc"].ToString() != "??" && !string.IsNullOrWhiteSpace(row["BieuTuongDanhMuc"].ToString()))
                    ? row["BieuTuongDanhMuc"].ToString()!
                    : ((row["Loai"]?.ToString() == "CHUYEN_TIEN") ? "🔁" : ((row["Loai"]?.ToString() == "THU") ? "💰" : "💸")),

                TenGiaoDich = row["TenGiaoDich"] != DBNull.Value ? row["TenGiaoDich"].ToString() ?? "" : "",
                SoTien = Convert.ToDecimal(row["SoTien"]),
                Loai = row["Loai"].ToString() ?? "CHI",
                TanSuat = row["TanSuat"].ToString() ?? "HANG_THANG",

                NgayBatDau = Convert.ToDateTime(row["NgayBatDau"]),
                NgayTiepTheo = Convert.ToDateTime(row["NgayTiepTheo"]),
                NgayKetThuc = row["NgayKetThuc"] != DBNull.Value ? Convert.ToDateTime(row["NgayKetThuc"]) : null,
                SoLanDaThucHien = row["SoLanDaThucHien"] != DBNull.Value ? Convert.ToInt32(row["SoLanDaThucHien"]) : 0,
                TongSoLanLap = row["TongSoLanLap"] != DBNull.Value ? Convert.ToInt32(row["TongSoLanLap"]) : null,

                GhiChu = row["GhiChu"] != DBNull.Value ? row["GhiChu"].ToString() ?? "" : "",
                TrangThaiText = row["TrangThaiText"].ToString() ?? "HOAT_DONG",
                TrangThai = row["TrangThai"] != DBNull.Value && Convert.ToBoolean(row["TrangThai"]),

                SoNgayConLai = row["SoNgayConLai"] != DBNull.Value ? Convert.ToInt32(row["SoNgayConLai"]) : 0,
                SoLanThatBai = row["SoLanThatBai"] != DBNull.Value ? Convert.ToInt32(row["SoLanThatBai"]) : 0
            };
        }

        private static SqlParameter DecimalParameter(string name, decimal value) => new(name, SqlDbType.Decimal)
        {
            Precision = 18,
            Scale = 2,
            Value = value
        };
    }
}
