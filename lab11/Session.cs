namespace Lab11
{
    public static class Session
    {
        public static User CurrentUser { get; set; }
        public static bool IsInRole(UserRole role) => CurrentUser != null && CurrentUser.Role == role;
        public static bool CanDelete => IsInRole(UserRole.Admin);
        public static bool CanEdit => IsInRole(UserRole.Admin) || IsInRole(UserRole.Manager);
        public static void Logout() { CurrentUser = null; }
    }
}