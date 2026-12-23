using System.Security.Claims;

namespace MechanicDesk.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int? GetClientId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue("clientId");
        return int.TryParse(value, out var id) ? id : null;
    }
}
