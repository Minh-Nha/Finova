using System;
using System.Collections.Generic;
using System.Data;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public class BaoCaoDAL
    {
        public BaoCaoTongQuanDTO GetTongQuan(int maNguoiDung, DateTime tuNgay, DateTime denNgay, int? maTaiKhoan = null)
        {
            var result = new BaoCaoTongQuanDTO
            {
                TuNgay = tuNgay,
                DenNgay = denNgay
            };

            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@TuNgay", SqlDbType.DateTime) { Value = tuNgay },
                new SqlParameter("@DenNgay", SqlDbType.DateTime) { Value = denNgay },
                new SqlParameter("@MaTaiKhoan", SqlDbType.Int) { Value = (object?)maTaiKhoan ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_BaoCao_GetTongQuan", parameters);
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                result.TongThu = r["TongThu"] != DBNull.Value ? Convert.ToDecimal(r["TongThu"]) : 0;
                result.SoGiaoDichThu = r["SoGiaoDichThu"] != DBNull.Value ? Convert.ToInt32(r["SoGiaoDichThu"]) : 0;
                result.TongChi = r["TongChi"] != DBNull.Value ? Convert.ToDecimal(r["TongChi"]) : 0;
                result.SoGiaoDichChi = r["SoGiaoDichChi"] != DBNull.Value ? Convert.ToInt32(r["SoGiaoDichChi"]) : 0;
                result.DanhMucChiNhieuNhat = r["DanhMucChiNhieuNhat"] != DBNull.Value ? r["DanhMucChiNhieuNhat"].ToString() ?? "" : "";
                result.SoTienChiNhieuNhat = r["SoTienChiNhieuNhat"] != DBNull.Value ? Convert.ToDecimal(r["SoTienChiNhieuNhat"]) : 0;
                result.TongThuKyTruoc = r["TongThuKyTruoc"] != DBNull.Value ? Convert.ToDecimal(r["TongThuKyTruoc"]) : 0;
                result.TongChiKyTruoc = r["TongChiKyTruoc"] != DBNull.Value ? Convert.ToDecimal(r["TongChiKyTruoc"]) : 0;
            }

            return result;
        }

        public List<BaoCaoDanhMucDTO> GetChiTieuTheoDanhMuc(int maNguoiDung, DateTime tuNgay, DateTime denNgay, int? maTaiKhoan = null)
        {
            var list = new List<BaoCaoDanhMucDTO>();

            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@TuNgay", SqlDbType.DateTime) { Value = tuNgay },
                new SqlParameter("@DenNgay", SqlDbType.DateTime) { Value = denNgay },
                new SqlParameter("@MaTaiKhoan", SqlDbType.Int) { Value = (object?)maTaiKhoan ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_BaoCao_GetChiTieuTheoDanhMuc", parameters);
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new BaoCaoDanhMucDTO
                {
                    MaDanhMuc = r["MaDanhMuc"] != DBNull.Value ? Convert.ToInt32(r["MaDanhMuc"]) : 0,
                    TenDanhMuc = r["TenDanhMuc"] != DBNull.Value ? r["TenDanhMuc"].ToString() ?? "Khác" : "Khác",
                    BieuTuong = r["BieuTuong"] != DBNull.Value ? r["BieuTuong"].ToString() ?? "🏷️" : "🏷️",
                    Loai = r["Loai"] != DBNull.Value ? r["Loai"].ToString() ?? "CHI" : "CHI",
                    TongChi = r["TongChi"] != DBNull.Value ? Convert.ToDecimal(r["TongChi"]) : 0,
                    SoGiaoDich = r["SoGiaoDich"] != DBNull.Value ? Convert.ToInt32(r["SoGiaoDich"]) : 0,
                    PhanTram = r["PhanTram"] != DBNull.Value ? Convert.ToDouble(r["PhanTram"]) : 0,
                    NganSach = r["NganSach"] != DBNull.Value ? Convert.ToDecimal(r["NganSach"]) : 0
                });
            }

            return list;
        }

        public List<BaoCaoMocThoiGianDTO> GetThuChiTheoThoiGian(int maNguoiDung, DateTime tuNgay, DateTime denNgay, int? maTaiKhoan = null, string groupBy = "AUTO")
        {
            var list = new List<BaoCaoMocThoiGianDTO>();

            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@TuNgay", SqlDbType.DateTime) { Value = tuNgay },
                new SqlParameter("@DenNgay", SqlDbType.DateTime) { Value = denNgay },
                new SqlParameter("@MaTaiKhoan", SqlDbType.Int) { Value = (object?)maTaiKhoan ?? DBNull.Value },
                new SqlParameter("@GroupBy", SqlDbType.VarChar, 10) { Value = groupBy }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_BaoCao_GetThuChiTheoThoiGian", parameters);
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new BaoCaoMocThoiGianDTO
                {
                    MocThoiGian = r["MocThoiGian"] != DBNull.Value ? Convert.ToDateTime(r["MocThoiGian"]) : DateTime.MinValue,
                    NhanThoiGian = r["NhanThoiGian"] != DBNull.Value ? r["NhanThoiGian"].ToString() ?? "" : "",
                    TongThu = r["TongThu"] != DBNull.Value ? Convert.ToDecimal(r["TongThu"]) : 0,
                    TongChi = r["TongChi"] != DBNull.Value ? Convert.ToDecimal(r["TongChi"]) : 0,
                    ThuTrongTuan = r["ThuTrongTuan"] != DBNull.Value ? r["ThuTrongTuan"].ToString() ?? "" : ""
                });
            }

            return list;
        }

        public List<BaoCaoTuanDTO> GetChiTieuTheoTuan(int maNguoiDung, int thang, int nam, int? maTaiKhoan = null)
        {
            var list = new List<BaoCaoTuanDTO>();

            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@Thang", SqlDbType.Int) { Value = thang },
                new SqlParameter("@Nam", SqlDbType.Int) { Value = nam },
                new SqlParameter("@MaTaiKhoan", SqlDbType.Int) { Value = (object?)maTaiKhoan ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_BaoCao_GetChiTieuTheoTuan", parameters);
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new BaoCaoTuanDTO
                {
                    Tuan = r["Tuan"] != DBNull.Value ? Convert.ToInt32(r["Tuan"]) : 0,
                    NhanTuan = r["NhanTuan"] != DBNull.Value ? r["NhanTuan"].ToString() ?? "" : "",
                    TuNgay = r["TuNgay"] != DBNull.Value ? Convert.ToDateTime(r["TuNgay"]) : DateTime.MinValue,
                    DenNgay = r["DenNgay"] != DBNull.Value ? Convert.ToDateTime(r["DenNgay"]) : DateTime.MinValue,
                    TongChi = r["TongChi"] != DBNull.Value ? Convert.ToDecimal(r["TongChi"]) : 0,
                    SoGiaoDich = r["SoGiaoDich"] != DBNull.Value ? Convert.ToInt32(r["SoGiaoDich"]) : 0,
                    PhanTram = r["PhanTram"] != DBNull.Value ? Convert.ToDouble(r["PhanTram"]) : 0,
                    IsHighest = r["IsHighest"] != DBNull.Value && Convert.ToBoolean(r["IsHighest"])
                });
            }

            return list;
        }

        public List<GiaoDichDTO> GetChiTietGiaoDich(int maNguoiDung, DateTime tuNgay, DateTime denNgay, int? maTaiKhoan = null, string? loaiGiaoDich = null, string? keyword = null)
        {
            var list = new List<GiaoDichDTO>();

            SqlParameter[] parameters = {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@TuNgay", SqlDbType.DateTime) { Value = tuNgay },
                new SqlParameter("@DenNgay", SqlDbType.DateTime) { Value = denNgay },
                new SqlParameter("@MaTaiKhoan", SqlDbType.Int) { Value = (object?)maTaiKhoan ?? DBNull.Value },
                new SqlParameter("@LoaiGiaoDich", SqlDbType.VarChar, 20) { Value = (object?)loaiGiaoDich ?? DBNull.Value },
                new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = (object?)keyword ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("dbo.sp_BaoCao_GetChiTietGiaoDich", parameters);
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new GiaoDichDTO
                {
                    MaGiaoDich = r["MaGiaoDich"] != DBNull.Value ? Convert.ToInt64(r["MaGiaoDich"]) : 0,
                    MaNguoiDung = r["MaNguoiDung"] != DBNull.Value ? Convert.ToInt32(r["MaNguoiDung"]) : 0,
                    MaTaiKhoan = r["MaTaiKhoan"] != DBNull.Value ? Convert.ToInt32(r["MaTaiKhoan"]) : 0,
                    MaDanhMuc = r["MaDanhMuc"] != DBNull.Value ? Convert.ToInt32(r["MaDanhMuc"]) : 0,
                    SoTien = r["SoTien"] != DBNull.Value ? Convert.ToDecimal(r["SoTien"]) : 0,
                    LoaiGiaoDich = r["LoaiGiaoDich"] != DBNull.Value ? r["LoaiGiaoDich"].ToString() ?? "CHI" : "CHI",
                    NoiDung = r["NoiDung"] != DBNull.Value ? r["NoiDung"].ToString() : null,
                    NgayGiaoDich = r["NgayGiaoDich"] != DBNull.Value ? Convert.ToDateTime(r["NgayGiaoDich"]) : DateTime.Now,
                    Nguon = r["Nguon"] != DBNull.Value ? r["Nguon"].ToString() ?? "NHAP_TAY" : "NHAP_TAY",
                    NgayTao = r["NgayTao"] != DBNull.Value ? Convert.ToDateTime(r["NgayTao"]) : DateTime.Now,
                    NgayCapNhat = r["NgayCapNhat"] != DBNull.Value ? Convert.ToDateTime(r["NgayCapNhat"]) : null,
                    TrangThai = r["TrangThai"] != DBNull.Value && Convert.ToBoolean(r["TrangThai"]),
                    TenDanhMuc = r["TenDanhMuc"] != DBNull.Value ? r["TenDanhMuc"].ToString() ?? "Chung" : "Chung",
                    BieuTuongDanhMuc = r["BieuTuongDanhMuc"] != DBNull.Value ? r["BieuTuongDanhMuc"].ToString() ?? "🏷️" : "🏷️",
                    TenTaiKhoan = r["TenTaiKhoan"] != DBNull.Value ? r["TenTaiKhoan"].ToString() ?? "Tài khoản" : "Tài khoản"
                });
            }

            return list;
        }
    }
}
