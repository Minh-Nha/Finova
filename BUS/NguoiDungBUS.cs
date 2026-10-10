using System;
using System.Data;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using BUS.Security;
using DAL;
using DTO;

namespace BUS
{
    public class NguoiDungBUS
    {
        private readonly NguoiDungDAL _dal = new NguoiDungDAL();

        /// <summary>
        /// Sự kiện phát ra khi thông tin người dùng được cập nhật thành công
        /// </summary>
        public static event Action<NguoiDungDTO>? UserProfileChanged;

        /// <summary>
        /// Xử lý đăng ký người dùng mới: validate nghiệp vụ, hash mật khẩu PBKDF2 và gọi DAL
        /// </summary>
        public bool DangKy(string hoTen, string email, string matKhau, string? soDienThoai, out string errorMessage)
        {
            errorMessage = string.Empty;

            // 1. Kiểm tra validation cơ bản
            if (string.IsNullOrWhiteSpace(hoTen))
            {
                errorMessage = "Họ và tên không được để trống.";
                return false;
            }

            if (hoTen.Trim().Length > 100)
            {
                errorMessage = "Họ và tên không được vượt quá 100 ký tự.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Email không được để trống.";
                return false;
            }

            if (!IsValidEmail(email.Trim()))
            {
                errorMessage = "Định dạng email không hợp lệ.";
                return false;
            }

            if (email.Trim().Length > 100)
            {
                errorMessage = "Email không được vượt quá 100 ký tự.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(matKhau) || matKhau.Length < 6)
            {
                errorMessage = "Mật khẩu phải có ít nhất 6 ký tự.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(soDienThoai) && !Regex.IsMatch(soDienThoai.Trim(), @"^\d{10}$"))
            {
                errorMessage = "Số điện thoại phải gồm đúng 10 chữ số.";
                return false;
            }

            // 2. Hash mật khẩu bằng PBKDF2 trước khi gửi xuống DAL
            string hashedPassword = PasswordHelper.HashPassword(matKhau);

            // 3. Gọi DAL thực thi Stored Procedure
            var result = _dal.DangKy(hoTen.Trim(), email.Trim(), hashedPassword, string.IsNullOrWhiteSpace(soDienThoai) ? null : soDienThoai.Trim());
            if (!result.Success)
            {
                errorMessage = result.Message;
                return false;
            }

            return true;
        }

        /// <summary>
        /// Xử lý đăng nhập: kiểm tra email, trạng thái tài khoản, xác thực hash mật khẩu và lưu session
        /// </summary>
        public NguoiDungDTO? DangNhap(string email, string matKhau, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Vui lòng nhập địa chỉ email.";
                return null;
            }

            if (!IsValidEmail(email.Trim()))
            {
                errorMessage = "Địa chỉ email không đúng định dạng.";
                return null;
            }

            if (string.IsNullOrWhiteSpace(matKhau))
            {
                errorMessage = "Vui lòng nhập mật khẩu.";
                return null;
            }

            // Gọi DAL lấy thông tin người dùng từ Stored Procedure
            DataTable dt = _dal.DangNhap(email.Trim());
            if (dt == null || dt.Rows.Count == 0)
            {
                errorMessage = "Email không tồn tại trong hệ thống.";
                return null;
            }

            DataRow row = dt.Rows[0];

            // Kiểm tra trạng thái Success từ SP
            bool success = row.Table.Columns.Contains("Success") ? Convert.ToBoolean(row["Success"]) : true;
            if (!success)
            {
                errorMessage = row["Message"]?.ToString() ?? "Email không tồn tại trong hệ thống.";
                return null;
            }

            // Kiểm tra tài khoản có bị khóa không
            bool trangThai = Convert.ToBoolean(row["TrangThai"]);
            if (!trangThai)
            {
                errorMessage = "Tài khoản của bạn đã bị khóa hoặc ngừng hoạt động.";
                return null;
            }

            // Kiểm tra mật khẩu bằng thuật toán xác thực PBKDF2
            string storedPasswordHash = row["MatKhau"]?.ToString() ?? string.Empty;
            if (!PasswordHelper.VerifyPassword(matKhau, storedPasswordHash))
            {
                errorMessage = "Mật khẩu không chính xác. Vui lòng thử lại.";
                return null;
            }

            // Đăng nhập thành công, tạo DTO người dùng
            DateTime ngayTao = DateTime.Now;
            if (row.Table.Columns.Contains("NgayTao") && row["NgayTao"] != DBNull.Value)
            {
                ngayTao = Convert.ToDateTime(row["NgayTao"]);
            }

            var user = new NguoiDungDTO
            {
                MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
                HoTen = row["HoTen"]?.ToString() ?? string.Empty,
                Email = row["Email"]?.ToString() ?? string.Empty,
                MatKhau = storedPasswordHash,
                SoDienThoai = row["SoDienThoai"] != DBNull.Value ? row["SoDienThoai"]?.ToString() : null,
                NgayTao = ngayTao,
                TrangThai = trangThai
            };

            // Lưu vào phiên đăng nhập tĩnh
            UserSession.CurrentUser = user;

            return user;
        }

        /// <summary>
        /// Kiểm tra sự tồn tại của email phục vụ quên mật khẩu
        /// </summary>
        public bool KiemTraEmail(string email, out NguoiDungDTO? user, out string errorMessage)
        {
            user = null;
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Vui lòng nhập địa chỉ email.";
                return false;
            }

            if (!IsValidEmail(email.Trim()))
            {
                errorMessage = "Email không hợp lệ.";
                return false;
            }

            DataTable dt = _dal.KiemTraEmail(email.Trim());
            if (dt == null || dt.Rows.Count == 0)
            {
                errorMessage = "Email không tồn tại trong hệ thống.";
                return false;
            }

            DataRow row = dt.Rows[0];
            bool exists = Convert.ToBoolean(row["ExistsUser"]);
            if (!exists)
            {
                errorMessage = "Email không tồn tại trong hệ thống.";
                return false;
            }

            bool trangThai = Convert.ToBoolean(row["TrangThai"]);
            if (!trangThai)
            {
                errorMessage = "Tài khoản của bạn đã bị khóa hoặc vô hiệu hóa.";
                return false;
            }

            user = new NguoiDungDTO
            {
                MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
                HoTen = row["HoTen"]?.ToString() ?? string.Empty,
                Email = row["Email"]?.ToString() ?? string.Empty,
                TrangThai = trangThai
            };

            return true;
        }

        /// <summary>
        /// Sinh mã OTP ngẫu nhiên an toàn, lưu mã hash vào DB kèm thời hạn 2 phút
        /// </summary>
        public bool TaoMaDatLaiMatKhau(string email, out string plainOtp, out string errorMessage)
        {
            plainOtp = string.Empty;

            if (!KiemTraEmail(email, out var user, out errorMessage))
            {
                return false;
            }

            // Sinh mã OTP 6 chữ số ngẫu nhiên bằng bộ sinh số an toàn Cryptography
            int otpNumber = RandomNumberGenerator.GetInt32(100000, 1000000);
            plainOtp = otpNumber.ToString();

            // Băm OTP bằng SHA-256 để lưu xuống database
            string otpHash = PasswordHelper.HashOtp(plainOtp);
            DateTime thoiGianHetHan = DateTime.Now.AddMinutes(2);

            var result = _dal.TaoMaDatLaiMatKhau(user!.MaNguoiDung, otpHash, thoiGianHetHan);
            if (!result.Success)
            {
                errorMessage = result.Message;
                return false;
            }

            return true;
        }

        /// <summary>
        /// Xác thực mã OTP người dùng nhập vào
        /// </summary>
        public bool XacThucOTP(string email, string otp, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Email không được để trống.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(otp) || otp.Trim().Length != 6)
            {
                errorMessage = "Vui lòng nhập đúng mã OTP gồm 6 chữ số.";
                return false;
            }

            string otpHash = PasswordHelper.HashOtp(otp.Trim());
            var result = _dal.XacThucOTP(email.Trim(), otpHash);
            if (!result.Success)
            {
                errorMessage = result.Message;
                return false;
            }

            return true;
        }

        /// <summary>
        /// Cập nhật mật khẩu mới sau khi xác thực OTP thành công
        /// </summary>
        public bool DatLaiMatKhau(string email, string otp, string matKhauMoi, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Email không được để trống.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(otp))
            {
                errorMessage = "Mã OTP không hợp lệ.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(matKhauMoi) || matKhauMoi.Length < 6)
            {
                errorMessage = "Mật khẩu mới phải có ít nhất 6 ký tự.";
                return false;
            }

            // Hash mật khẩu mới bằng PBKDF2
            string hashedNewPassword = PasswordHelper.HashPassword(matKhauMoi);
            string otpHash = PasswordHelper.HashOtp(otp.Trim());

            var result = _dal.DatLaiMatKhau(email.Trim(), otpHash, hashedNewPassword);
            if (!result.Success)
            {
                errorMessage = result.Message;
                return false;
            }

            return true;
        }

        /// <summary>
        /// Lấy thông tin tài khoản đầy đủ của người dùng
        /// </summary>
        public NguoiDungDTO? LayThongTin(int maNguoiDung, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (maNguoiDung <= 0)
            {
                errorMessage = "Mã người dùng không hợp lệ.";
                return null;
            }

            DataTable dt = _dal.LayThongTin(maNguoiDung);
            if (dt == null || dt.Rows.Count == 0)
            {
                errorMessage = "Không tìm thấy thông tin tài khoản người dùng.";
                return null;
            }

            DataRow row = dt.Rows[0];
            bool success = row.Table.Columns.Contains("Success") ? Convert.ToBoolean(row["Success"]) : true;
            if (!success)
            {
                errorMessage = row["Message"]?.ToString() ?? "Không tìm thấy thông tin tài khoản người dùng.";
                return null;
            }

            DateTime ngayTao = DateTime.Now;
            if (row.Table.Columns.Contains("NgayTao") && row["NgayTao"] != DBNull.Value)
            {
                ngayTao = Convert.ToDateTime(row["NgayTao"]);
            }

            var user = new NguoiDungDTO
            {
                MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
                HoTen = row["HoTen"]?.ToString() ?? string.Empty,
                Email = row["Email"]?.ToString() ?? string.Empty,
                MatKhau = row["MatKhau"]?.ToString() ?? string.Empty,
                SoDienThoai = row["SoDienThoai"] != DBNull.Value ? row["SoDienThoai"]?.ToString() : null,
                NgayTao = ngayTao,
                TrangThai = row.Table.Columns.Contains("TrangThai") ? Convert.ToBoolean(row["TrangThai"]) : true
            };

            return user;
        }

        /// <summary>
        /// Cập nhật thông tin cá nhân (Họ tên, Email, Số điện thoại)
        /// </summary>
        public bool CapNhatThongTin(int maNguoiDung, string hoTen, string email, string? soDienThoai, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (maNguoiDung <= 0)
            {
                errorMessage = "Mã người dùng không hợp lệ.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                errorMessage = "Họ và tên không được để trống.";
                return false;
            }

            if (hoTen.Trim().Length > 100)
            {
                errorMessage = "Họ và tên không được vượt quá 100 ký tự.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Email không được để trống.";
                return false;
            }

            if (!IsValidEmail(email.Trim()))
            {
                errorMessage = "Định dạng email không hợp lệ.";
                return false;
            }

            if (email.Trim().Length > 100)
            {
                errorMessage = "Email không được vượt quá 100 ký tự.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(soDienThoai) && !Regex.IsMatch(soDienThoai.Trim(), @"^\d{10}$"))
            {
                errorMessage = "Số điện thoại phải gồm đúng 10 chữ số.";
                return false;
            }

            var result = _dal.CapNhatThongTin(maNguoiDung, hoTen.Trim(), email.Trim(), string.IsNullOrWhiteSpace(soDienThoai) ? null : soDienThoai.Trim());
            if (!result.Success)
            {
                errorMessage = result.Message;
                return false;
            }

            // Đồng bộ dữ liệu vào UserSession.CurrentUser nếu đang là tài khoản hiện tại
            if (UserSession.CurrentUser != null && UserSession.CurrentUser.MaNguoiDung == maNguoiDung)
            {
                UserSession.CurrentUser.HoTen = hoTen.Trim();
                UserSession.CurrentUser.Email = email.Trim();
                UserSession.CurrentUser.SoDienThoai = string.IsNullOrWhiteSpace(soDienThoai) ? null : soDienThoai.Trim();
                UserProfileChanged?.Invoke(UserSession.CurrentUser);
            }

            return true;
        }

        /// <summary>
        /// Đổi mật khẩu tài khoản: kiểm tra mật khẩu cũ bằng PBKDF2, validate mật khẩu mới và cập nhật hash
        /// </summary>
        public bool DoiMatKhau(int maNguoiDung, string matKhauHienTai, string matKhauMoi, string xacNhanMatKhau, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (maNguoiDung <= 0)
            {
                errorMessage = "Mã người dùng không hợp lệ.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(matKhauHienTai))
            {
                errorMessage = "Vui lòng nhập mật khẩu hiện tại.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(matKhauMoi) || matKhauMoi.Length < 6)
            {
                errorMessage = "Mật khẩu mới phải có ít nhất 6 ký tự.";
                return false;
            }

            if (matKhauMoi != xacNhanMatKhau)
            {
                errorMessage = "Xác nhận mật khẩu mới không khớp.";
                return false;
            }

            if (matKhauMoi == matKhauHienTai)
            {
                errorMessage = "Mật khẩu mới không được trùng với mật khẩu hiện tại.";
                return false;
            }

            // Lấy thông tin tài khoản hiện tại để đối chiếu mật khẩu
            var user = LayThongTin(maNguoiDung, out errorMessage);
            if (user == null)
            {
                return false;
            }

            // Kiểm tra mật khẩu hiện tại
            if (!PasswordHelper.VerifyPassword(matKhauHienTai, user.MatKhau))
            {
                errorMessage = "Mật khẩu hiện tại không chính xác. Vui lòng kiểm tra lại.";
                return false;
            }

            // Hash mật khẩu mới bằng PBKDF2
            string hashedNewPassword = PasswordHelper.HashPassword(matKhauMoi);
            var result = _dal.DoiMatKhau(maNguoiDung, hashedNewPassword);
            if (!result.Success)
            {
                errorMessage = result.Message;
                return false;
            }

            // Cập nhật lại hash trong UserSession nếu có
            if (UserSession.CurrentUser != null && UserSession.CurrentUser.MaNguoiDung == maNguoiDung)
            {
                UserSession.CurrentUser.MatKhau = hashedNewPassword;
            }

            return true;
        }

        /// <summary>
        /// Vô hiệu hóa tài khoản người dùng
        /// </summary>
        public bool XoaTaiKhoan(int maNguoiDung, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (maNguoiDung <= 0)
            {
                errorMessage = "Mã người dùng không hợp lệ.";
                return false;
            }

            var result = _dal.XoaTaiKhoan(maNguoiDung);
            if (!result.Success)
            {
                errorMessage = result.Message;
                return false;
            }

            if (UserSession.CurrentUser != null && UserSession.CurrentUser.MaNguoiDung == maNguoiDung)
            {
                UserSession.Logout();
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
