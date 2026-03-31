using System.Collections.Generic;
using System.Linq;

namespace FreelanceAze_Backend.Application.Common.Constants;

public static class RoleConstants
{
    public const string Admin = "Admin";
    public const string Client = "Client";
    public const string LegacyMember = "Member";

    public static bool IsAdmin(string? roleName)
    {
        return string.Equals(roleName, Admin, StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsClient(string? roleName)
    {
        return string.IsNullOrWhiteSpace(roleName) ||
               string.Equals(roleName, Client, StringComparison.OrdinalIgnoreCase) ||
               string.Equals(roleName, LegacyMember, StringComparison.OrdinalIgnoreCase);
    }

    public static string NormalizePrimaryRole(IEnumerable<string>? roleNames)
    {
        return roleNames?.Any(IsAdmin) == true
            ? Admin
            : Client;
    }

    public static string NormalizePrimaryRole(string? roleName)
    {
        return IsAdmin(roleName) ? Admin : Client;
    }

    public static IList<string> NormalizeRoleList(IEnumerable<string>? roleNames)
    {
        return new List<string> { NormalizePrimaryRole(roleNames) };
    }
}
