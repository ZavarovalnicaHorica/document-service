// DocumentService.Api/Auth/ClaimsPrincipalExtensions.cs
using System.Security.Claims;
using DocumentService.Core.Auth;

namespace DocumentService.Api.Auth;

public static class ClaimsPrincipalExtensions
{
    private static readonly HashSet<string> CustomerRoles = new(StringComparer.OrdinalIgnoreCase)
        { "CLIENT", "CUSTOMER" };

    private static readonly HashSet<string> StaffRoles = new(StringComparer.OrdinalIgnoreCase)
        { "AGENT", "REVIEWER", "ADMIN", "EMPLOYEE", "MANAGER" };

    public static CurrentUser ToCurrentUser(this ClaimsPrincipal user)
    {
        var id = user.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? user.FindFirstValue("sub")
                 ?? "anonymous";

        var roles = user.FindAll(ClaimTypes.Role).Select(c => c.Value)
            .Concat(user.FindAll("role").Select(c => c.Value));

        var roleList = roles.ToList();
        return new CurrentUser(
            Id: id,
            IsCustomer: roleList.Any(CustomerRoles.Contains),
            IsStaff: roleList.Any(StaffRoles.Contains));
    }
}