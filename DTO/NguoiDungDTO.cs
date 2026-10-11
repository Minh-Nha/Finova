using System;

namespace DTO
{
    /// <summary>
    /// Đối tượng truyền tải dữ liệu (Data Transfer Object) đại diện cho tài khoản người dùng trong hệ thống Finova.
    /// </summary>
    public class NguoiDungDTO
    {
        /// <summary>
        /// Khóa chính định danh duy nhất của người dùng.
        /// </summary>
        public int MaNguoiDung { get; set; }

        /// <summary>
        /// Họ và tên đầy đủ của người dùng.
        /// </summary>
        public string HoTen { get; set; } = string.Empty;

        /// <summary>
        /// Địa chỉ email đăng ký tài khoản (duy nhất).
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Chuỗi băm mật khẩu bảo mật (PBKDF2/SHA-256). Tuyệt đối không lưu mật khẩu thô.
        /// </summary>
        public string MatKhau { get; set; } = string.Empty;

        /// <summary>
        /// Số điện thoại liên hệ (10 chữ số).
        /// </summary>
        public string? SoDienThoai { get; set; }

        /// <summary>
        /// Thời điểm tài khoản được khởi tạo.
        /// </summary>
        public DateTime NgayTao { get; set; } = DateTime.Now;

        /// <summary>
        /// Trạng thái hoạt động của tài khoản (true: đang hoạt động, false: đã bị khóa/vô hiệu hóa).
        /// </summary>
        public bool TrangThai { get; set; } = true;
    }
}
