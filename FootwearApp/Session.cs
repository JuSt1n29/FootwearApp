using FootwearApp.Tables;

namespace FootwearApp
{
    public static class Session
    {
        public static UserTable? CurrentUser { get; set; }

        public static string CurrentRole => CurrentUser?.role ?? "guest";
        public static bool IsGuest => CurrentRole == "guest";
        public static bool IsUser => CurrentRole == "user";
        public static bool IsAdmin => CurrentRole == "admin";
    }
}