using POSSystem.Models;

namespace POSSystem.Helpers;

public static class SessionManager
{
    public static User? CurrentUser { get; set; }
    public static Role? CurrentRole { get; set; }

    public static bool IsLoggedIn => CurrentUser != null;

    public static bool HasPermission(string permission)
    {
        if (CurrentRole == null) return false;

        try
        {
            var permissions = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, bool>>(CurrentRole.Permissions);
            return permissions != null && permissions.TryGetValue(permission, out var hasPermission) && hasPermission;
        }
        catch
        {
            return false;
        }
    }

    public static void Logout()
    {
        CurrentUser = null;
        CurrentRole = null;
    }
}
