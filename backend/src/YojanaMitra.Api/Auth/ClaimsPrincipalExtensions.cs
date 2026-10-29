using System.Security.Claims;

namespace YojanaMitra.Api.Auth;

public static class ClaimsPrincipalExtensions
{
    /// <summary>The signed-in user's id from the "sub" claim of the access token.</summary>
    public static int GetUserId(this ClaimsPrincipal user) =>
        int.Parse(user.FindFirstValue(AppClaimTypes.UserId)
            ?? throw new InvalidOperationException("The access token has no user id."));
}
