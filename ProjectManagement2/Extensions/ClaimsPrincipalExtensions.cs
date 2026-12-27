using System.Security.Claims;
using ProjectManagement2.Enums;

namespace ProjectManagement2.Extensions;

/// <summary>
/// This is class to get the logged-in user's data, basically any thing stored in claims.
/// </summary>
public static class ClaimsPrincipalExtensions
{
    public static long GetId(this ClaimsPrincipal user) =>
        long.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException("User ID claim is missing"));
    
    public static string  GetName(this ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.Name) ?? throw new InvalidOperationException("Name claim is missing");

    public static AuthRoles GetRole(this ClaimsPrincipal user) =>
        Enum.Parse<AuthRoles>(user.FindFirstValue(ClaimTypes.Role) ?? throw new InvalidOperationException("Name claim is missing"));
}