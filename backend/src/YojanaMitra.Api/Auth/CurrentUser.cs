using YojanaMitra.Application.Abstractions;

namespace YojanaMitra.Api.Auth;

/// <summary>Reads the signed-in user's id from the validated access token of the current request.</summary>
public class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public int UserId =>
        (httpContextAccessor.HttpContext?.User ?? throw new InvalidOperationException("No HTTP request in progress."))
        .GetUserId();
}
