using System;
using System.Data;
using System.Text.RegularExpressions;
using BUS.Security;
using DTO;

namespace BUS
{
    public partial class NguoiDungBUS
    {
        /// <summary>
        /// Lấy toàn bộ thông tin hồ sơ của người dùng theo mã định danh.
        /// </summary>
        /// <param name="maNguoiDung">Mã định danh người dùng trong hệ thống</param>
        /// <param name="errorMessage">Thông điệp lỗi nếu không tìm thấy dữ liệu</param>
        /// <returns>Đối tượng NguoiDungDTO nếu tìm thấy; ngược lại null</returns>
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
            bool success = !row.Table.Columns.Contains("Success") || Convert.ToBoolean(row["Success"]);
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
                TrangThai = !row.Table.Columns.Contains("TrangThai") || Convert.ToBoolean(row["TrangThai"])
            };

            return user;
        }

        /// <summary>
        /// Cập nhật thông tin cá nhân của người dùng (Họ tên, Email, Số điện thoại)
        /// và đồng bộ cập nhật vào UserSession nếu người dùng đang đăng nhập.
        /// </summary>
        /// <param name="maNguoiDung">Mã định danh người dùng cần cập nhật</param>
        /// <param name="hoTen">Họ và tên mới (tối đa 100 ký tự)</param>
        /// <param name="email">Địa chỉ email mới (duy nhất trong hệ thống)</param>
        /// <param name="soDienThoai">Số điện thoại liên hệ (tùy chọn, đúng 10 số nếu có)</param>
        /// <param name="errorMessage">Thông điệp lỗi trả về nếu cập nhật không thành công</param>
        /// <returns>True nếu cập nhật thành công; ngược lại False</returns>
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

            string? trimmedPhone = string.IsNullOrWhiteSpace(soDienThoai) ? null : soDienThoai.Trim();
            if (trimmedPhone != null && !Regex.IsMatch(trimmedPhone, @"^\d{10}$"))
            {
                errorMessage = "Số điện thoại phải gồm đúng 10 chữ số.";
                return false;
            }

            var result = _dal.CapNhatThongTin(maNguoiDung, trimmedHoTen, trimmedEmail, trimmedPhone);
            if (!result.Success)
            {
                errorMessage = result.Message;
                return false;
            }

            // Đồng bộ dữ liệu vào UserSession.CurrentUser nếu đang là tài khoản hiện tại
            if (UserSession.CurrentUser != null && UserSession.CurrentUser.MaNguoiDung == maNguoiDung)
            {
                UserSession.CurrentUser.HoTen = trimmedHoTen;
                UserSession.CurrentUser.Email = trimmedEmail;
                UserSession.CurrentUser.SoDienThoai = trimmedPhone;
                UserProfileChanged?.Invoke(UserSession.CurrentUser);
            }

            return true;
        }

        /// <summary>
        /// Đổi mật khẩu tài khoản:
        /// Xác thực mật khẩu cũ bằng PBKDF2, kiểm tra điều kiện mật khẩu mới (độ dài >= 6, không trùng mật khẩu cũ, khớp xác nhận),
        /// băm mật khẩu mới bằng PBKDF2 và cập nhật vào cơ sở dữ liệu.
        /// </summary>
        /// <param name="maNguoiDung">Mã định danh người dùng</param>
        /// <param name="matKhauHienTai">Mật khẩu hiện tại</param>
        /// <param name="matKhauMoi">Mật khẩu mới</param>
        /// <param name="xacNhanMatKhau">Nhập lại mật khẩu mới để xác nhận</param>
        /// <param name="errorMessage">Thông điệp lỗi trả về nếu đổi mật khẩu thất bại</param>
        /// <returns>True nếu đổi mật khẩu thành công; ngược lại False</returns>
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

            // Cập nhật lại hash trong UserSession nếu là tài khoản đang đăng nhập
            if (UserSession.CurrentUser != null && UserSession.CurrentUser.MaNguoiDung == maNguoiDung)
            {
                UserSession.CurrentUser.MatKhau = hashedNewPassword;
            }

            return true;
        }

        /// <summary>
        /// Vô hiệu hóa tài khoản người dùng và tự động hủy phiên đăng nhập nếu tài khoản đang kích hoạt.
        /// </summary>
        /// <param name="maNguoiDung">Mã định danh người dùng cần vô hiệu hóa</param>
        /// <param name="errorMessage">Thông điệp lỗi nếu thao tác thất bại</param>
        /// <returns>True nếu vô hiệu hóa thành công; ngược lại False</returns>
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
    }
}
