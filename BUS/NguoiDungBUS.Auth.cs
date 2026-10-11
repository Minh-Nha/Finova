using System;
using System.Data;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using BUS.Security;
using DTO;

namespace BUS
{
    public partial class NguoiDungBUS
    {
        /// <summary>
        /// Xử lý đăng ký tài khoản người dùng mới:
        /// Thực hiện kiểm tra tính hợp lệ dữ liệu đầu vào (họ tên, email, mật khẩu, số điện thoại),
        /// băm mật khẩu bằng thuật toán an toàn PBKDF2 và gửi dữ liệu xuống DAL để tạo tài khoản trong cơ sở dữ liệu.
        /// </summary>
        /// <param name="hoTen">Họ và tên người dùng (tối đa 100 ký tự)</param>
        /// <param name="email">Địa chỉ email đăng ký (duy nhất trong hệ thống)</param>
        /// <param name="matKhau">Mật khẩu thô do người dùng nhập (tối thiểu 6 ký tự)</param>
        /// <param name="soDienThoai">Số điện thoại liên hệ (tùy chọn, đúng 10 chữ số nếu có)</param>
        /// <param name="errorMessage">Thông điệp lỗi chi tiết trả về nếu đăng ký thất bại</param>
        /// <returns>True nếu đăng ký thành công; ngược lại trả về False kèm errorMessage</returns>
        public bool DangKy(string hoTen, string email, string matKhau, string? soDienThoai, out string errorMessage)
        {
            errorMessage = string.Empty;

            // 1. Kiểm tra validation cơ bản đầu vào
            if (string.IsNullOrWhiteSpace(hoTen))
            {
                errorMessage = "Họ và tên không được để trống.";
                return false;
            }

            string trimmedHoTen = hoTen.Trim();
            if (trimmedHoTen.Length > 100)
            {
                errorMessage = "Họ và tên không được vượt quá 100 ký tự.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Email không được để trống.";
                return false;
            }

            string trimmedEmail = email.Trim();
            if (!IsValidEmail(trimmedEmail))
            {
                errorMessage = "Định dạng email không hợp lệ.";
                return false;
            }

            if (trimmedEmail.Length > 100)
            {
                errorMessage = "Email không được vượt quá 100 ký tự.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(matKhau) || matKhau.Length < 6)
            {
                errorMessage = "Mật khẩu phải có ít nhất 6 ký tự.";
                return false;
            }

            string? trimmedPhone = string.IsNullOrWhiteSpace(soDienThoai) ? null : soDienThoai.Trim();
            if (trimmedPhone != null && !Regex.IsMatch(trimmedPhone, @"^\d{10}$"))
            {
                errorMessage = "Số điện thoại phải gồm đúng 10 chữ số.";
                return false;
            }

            // 2. Hash mật khẩu bằng PBKDF2 với Salt an toàn trước khi lưu trữ
            string hashedPassword = PasswordHelper.HashPassword(matKhau);

            // 3. Gọi tầng DAL thực thi Stored Procedure tạo tài khoản
            var result = _dal.DangKy(trimmedHoTen, trimmedEmail, hashedPassword, trimmedPhone);
            if (!result.Success)
            {
                errorMessage = result.Message;
                return false;
            }

            return true;
        }

        /// <summary>
        /// Xử lý đăng nhập tài khoản:
        /// Kiểm tra định dạng email và mật khẩu, truy vấn thông tin tài khoản từ DAL,
        /// kiểm tra trạng thái hoạt động của tài khoản, đối chiếu hash mật khẩu bằng PBKDF2
        /// và khởi tạo phiên làm việc (UserSession) nếu xác thực thành công.
        /// </summary>
        /// <param name="email">Địa chỉ email người dùng</param>
        /// <param name="matKhau">Mật khẩu thô người dùng nhập</param>
        /// <param name="errorMessage">Thông điệp lỗi trả về nếu đăng nhập không thành công</param>
        /// <returns>Đối tượng NguoiDungDTO nếu đăng nhập thành công; ngược lại null</returns>
        public NguoiDungDTO? DangNhap(string email, string matKhau, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Vui lòng nhập địa chỉ email.";
                return null;
            }

            string trimmedEmail = email.Trim();
            if (!IsValidEmail(trimmedEmail))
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
            DataTable dt = _dal.DangNhap(trimmedEmail);
            if (dt == null || dt.Rows.Count == 0)
            {
                errorMessage = "Email không tồn tại trong hệ thống.";
                return null;
            }

            DataRow row = dt.Rows[0];

            // Kiểm tra trạng thái Success từ Stored Procedure
            bool success = !row.Table.Columns.Contains("Success") || Convert.ToBoolean(row["Success"]);
            if (!success)
            {
                errorMessage = row["Message"]?.ToString() ?? "Email không tồn tại trong hệ thống.";
                return null;
            }

            // Kiểm tra tài khoản có bị khóa/vô hiệu hóa không
            bool trangThai = Convert.ToBoolean(row["TrangThai"]);
            if (!trangThai)
            {
                errorMessage = "Tài khoản của bạn đã bị khóa hoặc ngừng hoạt động.";
                return null;
            }

            // Kiểm tra mật khẩu bằng thuật toán xác thực an toàn PBKDF2
            string storedPasswordHash = row["MatKhau"]?.ToString() ?? string.Empty;
            if (!PasswordHelper.VerifyPassword(matKhau, storedPasswordHash))
            {
                errorMessage = "Mật khẩu không chính xác. Vui lòng thử lại.";
                return null;
            }

            // Đăng nhập thành công, nạp dữ liệu vào DTO người dùng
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

            // Lưu người dùng hiện tại vào phiên đăng nhập tĩnh
            UserSession.CurrentUser = user;

            return user;
        }

        /// <summary>
        /// Kiểm tra sự tồn tại và trạng thái khả dụng của email để chuẩn bị cho quy trình quên mật khẩu.
        /// </summary>
        /// <param name="email">Địa chỉ email cần kiểm tra</param>
        /// <param name="user">Đối tượng thông tin người dùng cơ bản nếu tìm thấy</param>
        /// <param name="errorMessage">Thông điệp lỗi nếu email không hợp lệ hoặc tài khoản bị khóa</param>
        /// <returns>True nếu email tồn tại và tài khoản đang hoạt động; ngược lại False</returns>
        public bool KiemTraEmail(string email, out NguoiDungDTO? user, out string errorMessage)
        {
            user = null;
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Vui lòng nhập địa chỉ email.";
                return false;
            }

            string trimmedEmail = email.Trim();
            if (!IsValidEmail(trimmedEmail))
            {
                errorMessage = "Email không hợp lệ.";
                return false;
            }

            DataTable dt = _dal.KiemTraEmail(trimmedEmail);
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
        /// Tạo mã xác thực OTP ngẫu nhiên gồm 6 chữ số bằng bộ sinh số ngẫu nhiên an toàn (RNG),
        /// băm mã OTP bằng SHA-256 để lưu xuống database kèm thời gian hết hạn (2 phút).
        /// </summary>
        /// <param name="email">Địa chỉ email của tài khoản cần đặt lại mật khẩu</param>
        /// <param name="plainOtp">Mã OTP thô dùng để gửi email hoặc thông báo cho người dùng</param>
        /// <param name="errorMessage">Thông điệp lỗi nếu tạo mã thất bại</param>
        /// <returns>True nếu tạo và lưu OTP thành công; ngược lại False</returns>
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

            // Băm OTP bằng SHA-256 để lưu trữ an toàn trong database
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
        /// Xác thực mã OTP người dùng nhập vào so với mã băm lưu trong database kèm kiểm tra hạn dùng.
        /// </summary>
        /// <param name="email">Địa chỉ email tài khoản</param>
        /// <param name="otp">Mã OTP thô người dùng nhập vào</param>
        /// <param name="errorMessage">Thông điệp lỗi nếu mã OTP không khớp hoặc đã hết hạn</param>
        /// <returns>True nếu OTP hợp lệ và chưa hết hạn; ngược lại False</returns>
        public bool XacThucOTP(string email, string otp, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Email không được để trống.";
                return false;
            }

            string trimmedOtp = otp?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmedOtp) || trimmedOtp.Length != 6)
            {
                errorMessage = "Vui lòng nhập đúng mã OTP gồm 6 chữ số.";
                return false;
            }

            string otpHash = PasswordHelper.HashOtp(trimmedOtp);
            var result = _dal.XacThucOTP(email.Trim(), otpHash);
            if (!result.Success)
            {
                errorMessage = result.Message;
                return false;
            }

            return true;
        }

        /// <summary>
        /// Đặt lại mật khẩu mới sau khi đã xác thực OTP thành công:
        /// Băm mật khẩu mới bằng PBKDF2 và cập nhật vào cơ sở dữ liệu, đồng thời hủy hiệu lực của token OTP.
        /// </summary>
        /// <param name="email">Địa chỉ email tài khoản</param>
        /// <param name="otp">Mã OTP đã được xác thực</param>
        /// <param name="matKhauMoi">Mật khẩu mới (tối thiểu 6 ký tự)</param>
        /// <param name="errorMessage">Thông điệp lỗi nếu cập nhật mật khẩu thất bại</param>
        /// <returns>True nếu đặt lại mật khẩu thành công; ngược lại False</returns>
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

            // Băm mật khẩu mới bằng PBKDF2 và lấy hash của OTP để xác nhận bước cuối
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
    }
}
