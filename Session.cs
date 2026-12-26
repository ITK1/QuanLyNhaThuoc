using QuanLyNhaThuoc.Models;

namespace QuanLyNhaThuoc
{
    public static class Session
    {
        public static NguoiDung CurrentUser { get; set; }
        public static bool IsLoggedIn => CurrentUser != null;
        public static bool IsAdmin => CurrentUser?.IsAdmin == true;

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
