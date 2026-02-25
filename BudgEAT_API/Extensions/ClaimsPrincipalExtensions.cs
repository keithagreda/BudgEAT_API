using System.Security.Claims;

namespace BudgEAT_API.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Ulid GetUserId(this ClaimsPrincipal user)
    {
        var id = user.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? throw new UnauthorizedAccessException("User ID not found in claims.");
        return Ulid.Parse(id);
    }
}