namespace DTO
{
    /// <summary>
    /// Lớp lưu trữ trạng thái phiên làm việc tĩnh toàn cục của người dùng đang đăng nhập trong ứng dụng Finova.
    /// </summary>
    public static class UserSession
    {
        /// <summary>
        /// Thông tin người dùng hiện tại đang đăng nhập trong hệ thống.
        /// </summary>
        public static NguoiDungDTO? CurrentUser { get; set; }

        /// <summary>
        /// Kiểm tra xem người dùng hiện tại đã đăng nhập hợp lệ hay chưa.
        /// </summary>
        public static bool IsLoggedIn => CurrentUser != null && CurrentUser.MaNguoiDung > 0;

        /// <summary>
        /// Đăng xuất và xóa phiên làm việc của người dùng hiện tại.
        /// </summary>
        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
