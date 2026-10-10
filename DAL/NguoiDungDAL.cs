using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public class NguoiDungDAL
    {
        private static bool _isSchemaEnsured = false;
        private static readonly object _schemaLock = new();

        public NguoiDungDAL()
        {
            EnsureStoredProcedures();
        }

        public static void EnsureStoredProcedures()
        {
            if (_isSchemaEnsured) return;
            lock (_schemaLock)
            {
                if (_isSchemaEnsured) return;

                try
                {
                    string sql = @"
IF NOT EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_NguoiDung_LayThongTin')
BEGIN
    EXEC('CREATE PROCEDURE dbo.sp_NguoiDung_LayThongTin @MaNguoiDung INT AS SELECT 1 AS Success, N''OK'' AS Message, MaNguoiDung, HoTen, Email, MatKhau, SoDienThoai, NgayTao, TrangThai FROM dbo.NguoiDung WHERE MaNguoiDung = @MaNguoiDung;');
END;

IF NOT EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_NguoiDung_CapNhatThongTin')
BEGIN
    EXEC('CREATE PROCEDURE dbo.sp_NguoiDung_CapNhatThongTin @MaNguoiDung INT, @HoTen NVARCHAR(100), @Email VARCHAR(100), @SoDienThoai VARCHAR(20) = NULL AS BEGIN SET NOCOUNT ON; IF EXISTS(SELECT 1 FROM dbo.NguoiDung WHERE Email = @Email AND MaNguoiDung <> @MaNguoiDung) BEGIN SELECT 0 AS Success, N''Email đã được sử dụng bởi một tài khoản khác.'' AS Message; RETURN; END; UPDATE dbo.NguoiDung SET HoTen = @HoTen, Email = @Email, SoDienThoai = @SoDienThoai WHERE MaNguoiDung = @MaNguoiDung; SELECT 1 AS Success, N''Cập nhật thông tin thành công.'' AS Message; END;');
END;

IF NOT EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_NguoiDung_DoiMatKhau')
BEGIN
    EXEC('CREATE PROCEDURE dbo.sp_NguoiDung_DoiMatKhau @MaNguoiDung INT, @MatKhauMoi VARCHAR(255) AS BEGIN SET NOCOUNT ON; UPDATE dbo.NguoiDung SET MatKhau = @MatKhauMoi WHERE MaNguoiDung = @MaNguoiDung; SELECT 1 AS Success, N''Đổi mật khẩu thành công.'' AS Message; END;');
END;

IF NOT EXISTS (SELECT 1 FROM sys.procedures WHERE name = 'sp_NguoiDung_XoaTaiKhoan')
BEGIN
    EXEC('CREATE PROCEDURE dbo.sp_NguoiDung_XoaTaiKhoan @MaNguoiDung INT AS BEGIN SET NOCOUNT ON; UPDATE dbo.NguoiDung SET TrangThai = 0 WHERE MaNguoiDung = @MaNguoiDung; SELECT 1 AS Success, N''Vô hiệu hóa tài khoản thành công.'' AS Message; END;');
END;
";
                    DatabaseHelpers.ExecuteNonQueryRaw(sql);
                    _isSchemaEnsured = true;
                }
                catch
                {
                    // Tránh chặn ứng dụng nếu SQL Server chưa sẵn sàng hoặc offline
                }
            }
        }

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

        /// <summary>
        /// Lấy thông tin tài khoản người dùng theo MaNguoiDung
        /// </summary>
        public DataTable LayThongTin(int maNguoiDung)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung }
            };

            return DatabaseHelpers.GetData("sp_NguoiDung_LayThongTin", parameters);
        }

        /// <summary>
        /// Cập nhật thông tin cá nhân của người dùng
        /// </summary>
        public (bool Success, string Message) CapNhatThongTin(int maNguoiDung, string hoTen, string email, string? soDienThoai)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@HoTen", SqlDbType.NVarChar, 100) { Value = hoTen },
                new SqlParameter("@Email", SqlDbType.VarChar, 100) { Value = email },
                new SqlParameter("@SoDienThoai", SqlDbType.VarChar, 20) { Value = (object?)soDienThoai ?? DBNull.Value }
            };

            DataTable dt = DatabaseHelpers.GetData("sp_NguoiDung_CapNhatThongTin", parameters);
            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                bool success = Convert.ToBoolean(row["Success"]);
                string message = row["Message"]?.ToString() ?? string.Empty;
                return (success, message);
            }

            return (false, "Không thể kết nối đến cơ sở dữ liệu để cập nhật thông tin.");
        }

        /// <summary>
        /// Cập nhật mật khẩu mới cho người dùng
        /// </summary>
        public (bool Success, string Message) DoiMatKhau(int maNguoiDung, string matKhauMoi)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung },
                new SqlParameter("@MatKhauMoi", SqlDbType.VarChar, 255) { Value = matKhauMoi }
            };

            DataTable dt = DatabaseHelpers.GetData("sp_NguoiDung_DoiMatKhau", parameters);
            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                bool success = Convert.ToBoolean(row["Success"]);
                string message = row["Message"]?.ToString() ?? string.Empty;
                return (success, message);
            }

            return (false, "Không thể kết nối đến cơ sở dữ liệu để đổi mật khẩu.");
        }

        /// <summary>
        /// Vô hiệu hóa tài khoản người dùng
        /// </summary>
        public (bool Success, string Message) XoaTaiKhoan(int maNguoiDung)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung }
            };

            DataTable dt = DatabaseHelpers.GetData("sp_NguoiDung_XoaTaiKhoan", parameters);
            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                bool success = Convert.ToBoolean(row["Success"]);
                string message = row["Message"]?.ToString() ?? string.Empty;
                return (success, message);
            }

            return (false, "Không thể kết nối đến cơ sở dữ liệu để xóa tài khoản.");
        }
    }
}
