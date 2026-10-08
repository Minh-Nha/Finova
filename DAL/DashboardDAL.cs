using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public class DashboardDAL
    {
        public DataTable GetThongKeTongQuan(int maNguoiDung, int thang, int nam)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@Thang", SqlDbType.Int) { Value = thang },
                new SqlParameter("@Nam", SqlDbType.Int) { Value = nam }
            };

            return DatabaseHelpers.GetData("sp_Dashboard_ThongKeTongQuan", parameters);
        }

        public DataTable GetThuChiTheoThang(int maNguoiDung, int soThang)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@SoThang", SqlDbType.Int) { Value = soThang }
            };

            return DatabaseHelpers.GetData("sp_Dashboard_ThuChiTheoThang", parameters);
        }

        public DataTable GetChiTieuTheoDanhMuc(int maNguoiDung, int thang, int nam)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@Thang", SqlDbType.Int) { Value = thang },
                new SqlParameter("@Nam", SqlDbType.Int) { Value = nam }
            };

            return DatabaseHelpers.GetData("sp_Dashboard_ChiTieuTheoDanhMuc", parameters);
        }

        public DataTable GetGiaoDichGanDay(int maNguoiDung, int soLuong)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@SoLuong", SqlDbType.Int) { Value = soLuong }
            };

            return DatabaseHelpers.GetData("sp_Dashboard_GiaoDichGanDay", parameters);
        }

        public DataTable GetChiTieuTheoNgay(int maNguoiDung, DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@NgayBatDau", SqlDbType.Date) { Value = ngayBatDau.Date },
                new SqlParameter("@NgayKetThuc", SqlDbType.Date) { Value = ngayKetThuc.Date }
            };

            return DatabaseHelpers.GetData("sp_Dashboard_ChiTieuTheoNgay", parameters);
        }

        public DataTable GetMucTieuTieuBieu(int maNguoiDung)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung }
            };

            return DatabaseHelpers.GetData("sp_Dashboard_MucTieuTieuBieu", parameters);
        }

        public DataTable GetDanhSachMucTieu(int maNguoiDung, int soLuong)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@SoLuong", SqlDbType.Int) { Value = soLuong }
            };

            return DatabaseHelpers.GetData("sp_Dashboard_DanhSachMucTieu", parameters);
        }

        public DataTable GetNganSachHienTai(int maNguoiDung, int thang, int nam)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@Thang", SqlDbType.Int) { Value = thang },
                new SqlParameter("@Nam", SqlDbType.Int) { Value = nam }
            };

            return DatabaseHelpers.GetData("sp_Dashboard_NganSachHienTai", parameters);
        }

        public DataTable GetDinhKySapDenHan(int maNguoiDung, int soLuong)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@SoLuong", SqlDbType.Int) { Value = soLuong }
            };

            return DatabaseHelpers.GetData("sp_Dashboard_DinhKySapDenHan", parameters);
        }
    }
}
