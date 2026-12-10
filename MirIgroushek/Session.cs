using MirIgroushek.Models;

namespace MirIgroushek
{
    public static class Session
    {
        public static User CurrentUser { get; set; }
        public static string CurrentRoleName { get; set; }
        public static string CurrentFullName { get; set; }
        public static bool IsGuest { get; set; }

        public static bool IsAdmin
        {
            get { return CurrentRoleName == "Администратор"; }
        }

        public static bool CanManageCatalog
        {
            get { return IsAdmin || CurrentRoleName == "Менеджер"; }
        }

        public static void Clear()
        {
            CurrentUser = null;
            CurrentRoleName = null;
            CurrentFullName = null;
            IsGuest = false;
        }
    }
}
