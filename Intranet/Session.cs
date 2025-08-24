internal static class Session
{
    public static bool IsLoggedIn { get; private set; } = false;
    public static int CurrentUserId { get; private set; }
    public static string CurrentUserName { get; private set; }
    public static string CurrentUserRole { get; private set; }

    public static bool IsRiding { get; set; } = false;
    public static List<string> RidingList { get; } = new List<string>();

    public static void SetCurrentUser(int userId, string userName, string role)
    {
        CurrentUserId = userId;
        CurrentUserName = userName;
        CurrentUserRole = role;
        IsLoggedIn = true;
        IsRiding = false;
    }

    public static void Clear()
    {
        CurrentUserId = 0;
        CurrentUserName = null;
        CurrentUserRole = null;
        IsLoggedIn = false;
        IsRiding = false;
        RidingList.Clear();
    }
}
