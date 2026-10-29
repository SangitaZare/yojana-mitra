using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Auth;

/// <summary>Creates an access token + a new refresh token for a user. Used by login and refresh.</summary>
public class TokenIssuer(
    IApplicationDbContext db,
    IJwtTokenService jwtTokenService,
    IRefreshTokenGenerator refreshTokenGenerator,
    IOptions<AuthSettings> authSettings,
    TimeProvider timeProvider)
{
    /// <summary>Adds the new refresh token to the context; the caller saves changes.</summary>
    public async Task<(AuthResult Result, RefreshToken StoredToken)> IssueAsync(User user, string? ipAddress, CancellationToken cancellationToken)
    {
        var permissions = await db.GetPermissionCodesAsync(user.Id, cancellationToken);
        var accessToken = jwtTokenService.CreateAccessToken(user, permissions);

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var (token, hash) = refreshTokenGenerator.Generate();
        var stored = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = hash,
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddDays(authSettings.Value.RefreshTokenDays),
            CreatedByIp = ipAddress,
        };
        db.RefreshTokens.Add(stored);

        return (new AuthResult(accessToken.Token, accessToken.ExpiresAtUtc, token, stored.ExpiresAtUtc), stored);
    }
}
