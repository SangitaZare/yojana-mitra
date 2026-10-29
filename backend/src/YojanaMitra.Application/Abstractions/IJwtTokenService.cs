using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Abstractions;

public interface IJwtTokenService
{
    /// <summary>Creates a short-lived signed access token carrying the user id, name and permissions.</summary>
    AccessToken CreateAccessToken(User user, IReadOnlyCollection<string> permissions);
}
