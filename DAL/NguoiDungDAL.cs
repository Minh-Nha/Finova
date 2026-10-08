using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public class NguoiDungDAL
    {
        /// <summary>
        /// Gọi Stored Procedure sp_NguoiDung_DangNhap để lấy thông tin tài khoản người dùng
        /// </summary>
        public DataTable DangNhap(string email, string? matKhau = null)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Email", SqlDbType.VarChar, 100) { Value = email },
                new SqlParameter("@MatKhau", SqlDbType.VarChar, 255) { Value = (object?)matKhau ?? DBNull.Value }
            };

            return DatabaseHelpers.GetData("sp_NguoiDung_DangNhap", parameters);
        }

        /// <summary>
        /// Gọi Stored Procedure sp_NguoiDung_DangKy để tạo người dùng mới
        /// </summary>
        public (bool Success, string Message, int MaNguoiDung) DangKy(string hoTen, string email, string matKhau, string? soDienThoai)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@HoTen", SqlDbType.NVarChar, 100) { Value = hoTen },
                new SqlParameter("@Email", SqlDbType.VarChar, 100) { Value = email },
                new SqlParameter("@MatKhau", SqlDbType.VarChar, 255) { Value = matKhau },
                new SqlParameter("@SoDienThoai", SqlDbType.VarChar, 20) { Value = (object?)soDienThoai ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("sp_NguoiDung_DangKy", parameters);
            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                bool success = Convert.ToBoolean(row["Success"]);
                string message = row["Message"]?.ToString() ?? string.Empty;
                int maNguoiDung = row["MaNguoiDung"] != DBNull.Value ? Convert.ToInt32(row["MaNguoiDung"]) : 0;
                return (success, message, maNguoiDung);
            }

            return (false, "Không thể kết nối đến cơ sở dữ liệu.", 0);
        }

        /// <summary>
        /// Gọi Stored Procedure sp_NguoiDung_KiemTraEmail để kiểm tra email có tồn tại không
        /// </summary>
        public DataTable KiemTraEmail(string email)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Email", SqlDbType.VarChar, 100) { Value = email }
            };

            return DatabaseHelpers.GetData("sp_NguoiDung_KiemTraEmail", parameters);
        }

        /// <summary>
        /// Gọi Stored Procedure sp_NguoiDung_TaoMaDatLaiMatKhau để lưu OTP reset mật khẩu
        /// </summary>
        public (bool Success, string Message) TaoMaDatLaiMatKhau(int maNguoiDung, string otpHash, DateTime thoiGianHetHan)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@OTPHash", SqlDbType.VarChar, 128) { Value = otpHash },
                new SqlParameter("@ThoiGianHetHan", SqlDbType.DateTime) { Value = thoiGianHetHan }
            };

            DataTable dt = DatabaseHelpers.GetData("sp_NguoiDung_TaoMaDatLaiMatKhau", parameters);
            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                bool success = Convert.ToBoolean(row["Success"]);
                string message = row["Message"]?.ToString() ?? string.Empty;
                return (success, message);
            }

            return (false, "Lỗi khi lưu mã xác thực.");
        }

        /// <summary>
        /// Gọi Stored Procedure sp_NguoiDung_XacThucOTP để kiểm tra mã OTP
        /// </summary>
        public (bool Success, string Message) XacThucOTP(string email, string otpHash)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Email", SqlDbType.VarChar, 100) { Value = email },
                new SqlParameter("@OTPHash", SqlDbType.VarChar, 128) { Value = otpHash }
            };

            DataTable dt = DatabaseHelpers.GetData("sp_NguoiDung_XacThucOTP", parameters);
            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                bool success = Convert.ToBoolean(row["Success"]);
                string message = row["Message"]?.ToString() ?? string.Empty;
                return (success, message);
            }

            return (false, "Không thể xác thực mã OTP.");
        }

        /// <summary>
        /// Gọi Stored Procedure sp_NguoiDung_DatLaiMatKhau để cập nhật mật khẩu mới và hủy token
        /// </summary>
        public (bool Success, string Message) DatLaiMatKhau(string email, string otpHash, string matKhauMoi)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Email", SqlDbType.VarChar, 100) { Value = email },
                new SqlParameter("@OTPHash", SqlDbType.VarChar, 128) { Value = otpHash },
                new SqlParameter("@MatKhauMoi", SqlDbType.VarChar, 255) { Value = matKhauMoi }
            };

            DataTable dt = DatabaseHelpers.GetData("sp_NguoiDung_DatLaiMatKhau", parameters);
            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                bool success = Convert.ToBoolean(row["Success"]);
                string message = row["Message"]?.ToString() ?? string.Empty;
                return (success, message);
            }

            return (false, "Không thể cập nhật mật khẩu mới.");
        }
    }
}
