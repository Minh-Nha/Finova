using System;
using System.Net.Mail;
using DAL;
using DTO;

namespace BUS
{
    /// <summary>
    /// Lớp xử lý nghiệp vụ người dùng: quản lý xác thực (đăng nhập, đăng ký, quên mật khẩu)
    /// và quản lý hồ sơ cá nhân (thông tin tài khoản, đổi mật khẩu, xóa tài khoản).
    /// Được phân chia thành các file partial:
    /// - NguoiDungBUS.cs: Khởi tạo, tài nguyên và tiện ích kiểm tra chung.
    /// - NguoiDungBUS.Auth.cs: Nghiệp vụ đăng nhập, đăng ký, xác thực OTP và đặt lại mật khẩu.
    /// - NguoiDungBUS.Profile.cs: Nghiệp vụ xem/cập nhật thông tin, đổi mật khẩu và vô hiệu hóa tài khoản.
    /// </summary>
    public partial class NguoiDungBUS
    {
        private readonly NguoiDungDAL _dal;

        /// <summary>
        /// Sự kiện phát ra khi thông tin hồ sơ của người dùng đăng nhập hiện tại được cập nhật thành công.
        /// </summary>
        public static event Action<NguoiDungDTO>? UserProfileChanged;

        /// <summary>
        /// Khởi tạo đối tượng NguoiDungBUS với thể hiện DAL tương ứng.
        /// </summary>
        public NguoiDungBUS()
        {
            _dal = new NguoiDungDAL();
        }

        /// <summary>
        /// Kiểm tra tính hợp lệ của định dạng địa chỉ email bằng MailAddress tiêu chuẩn.
        /// </summary>
        /// <param name="email">Chuỗi địa chỉ email cần kiểm tra</param>
        /// <returns>True nếu email đúng định dạng RFC chuẩn; ngược lại False</returns>
        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;

            try
            {
                var addr = new MailAddress(email.Trim());
                return addr.Address == email.Trim();
            }
            catch
            {
                return false;
            }
        }
    }
}
