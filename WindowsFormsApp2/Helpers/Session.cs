using WindowsFormsApp2.Models;

namespace WindowsFormsApp2.Helpers
{
    /// <summary>Holds the user who is currently logged in.</summary>
    public static class Session
    {
        public static User CurrentUser { get; set; }
        public static bool IsStudent { get { return CurrentUser != null && CurrentUser.Role == "Student"; } }
        public static bool IsManager { get { return CurrentUser != null && CurrentUser.Role == "Manager"; } }
        public static bool IsAdmin { get { return CurrentUser != null && CurrentUser.Role == "Admin"; } }
    }
}
