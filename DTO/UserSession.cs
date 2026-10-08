namespace DTO
{
    public static class UserSession
    {
        public static NguoiDungDTO? CurrentUser { get; set; }

        public static bool IsLoggedIn => CurrentUser != null;

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
