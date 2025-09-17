using System.Collections.Generic;

public static class UserSession
{
    public static string Username { get; private set; }
    public static List<string> Permissions { get; private set; }

    public static void StartSession(string username, List<string> permissions)
    {
        Username = username;
        Permissions = permissions;
    }

    public static void EndSession()
    {
        Username = null;
        Permissions = null;
    }

    // --- FIX IS HERE ---
    // This version is compatible with all C# versions.
    public static bool HasPermission(string permissionName)
    {
        if (Permissions == null)
        {
            return false;
        }
        return Permissions.Contains(permissionName);
    }
}