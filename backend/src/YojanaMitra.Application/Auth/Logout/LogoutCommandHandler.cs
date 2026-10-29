using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Auth.Logout;

public class LogoutCommandHandler(
    IApplicationDbContext db,
    IRefreshTokenGenerator refreshTokenGenerator,
    TimeProvider timeProvider) : IRequestHandler<LogoutCommand>
{
    public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return;
        }

        var hash = refreshTokenGenerator.Hash(request.RefreshToken);
        var stored = await db.RefreshTokens.SingleOrDefaultAsync(t => t.TokenHash == hash, cancellationToken);
        if (stored is null || stored.RevokedAtUtc is not null)
        {
            return;
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        stored.RevokedAtUtc = now;
        db.AuditLogs.Add(new AuditLog
        {
            UserId = stored.UserId, Action = "Logout", EntityName = nameof(User),
            EntityId = stored.UserId.ToString(), AtUtc = now,
        });
        await db.SaveChangesAsync(cancellationToken);
    }
}
