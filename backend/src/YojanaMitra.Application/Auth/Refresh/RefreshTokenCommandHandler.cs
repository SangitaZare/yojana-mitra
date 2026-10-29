using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Exceptions;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Auth.Refresh;

/// <summary>
/// Rotation: every refresh token works exactly once. Using it revokes it and issues a new one.
/// Reuse detection: if an already-rotated token comes back, it was probably stolen, so all of
/// that user's sessions are revoked.
/// </summary>
public class RefreshTokenCommandHandler(
    IApplicationDbContext db,
    IRefreshTokenGenerator refreshTokenGenerator,
    TokenIssuer tokenIssuer,
    TimeProvider timeProvider,
    ILogger<RefreshTokenCommandHandler> logger) : IRequestHandler<RefreshTokenCommand, AuthResult>
{
    public async Task<AuthResult> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var hash = refreshTokenGenerator.Hash(request.RefreshToken);
        var stored = await db.RefreshTokens
            .Include(t => t.User)
            .SingleOrDefaultAsync(t => t.TokenHash == hash, cancellationToken)
            ?? throw AuthenticationFailedException.InvalidRefreshToken();

        if (stored.RevokedAtUtc is not null)
        {
            if (stored.ReplacedByTokenHash is not null)
            {
                await RevokeAllSessionsAsync(stored.UserId, now, cancellationToken);
                logger.LogWarning("Refresh token reuse detected for user {UserId}; all sessions revoked", stored.UserId);
            }
            throw AuthenticationFailedException.InvalidRefreshToken();
        }

        var user = stored.User;
        if (stored.ExpiresAtUtc <= now || !user.IsActive || user.LockoutEndUtc > now)
        {
            throw AuthenticationFailedException.InvalidRefreshToken();
        }

        var (result, newToken) = await tokenIssuer.IssueAsync(user, request.IpAddress, cancellationToken);
        stored.RevokedAtUtc = now;
        stored.ReplacedByTokenHash = newToken.TokenHash;
        await db.SaveChangesAsync(cancellationToken);

        return result;
    }

    private async Task RevokeAllSessionsAsync(int userId, DateTime now, CancellationToken cancellationToken)
    {
        var active = await db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAtUtc == null)
            .ToListAsync(cancellationToken);
        foreach (var token in active)
        {
            token.RevokedAtUtc = now;
        }

        db.AuditLogs.Add(new AuditLog
        {
            UserId = userId, Action = "RefreshTokenReuseDetected", EntityName = nameof(User),
            EntityId = userId.ToString(), AtUtc = now,
        });
        await db.SaveChangesAsync(cancellationToken);
    }
}
