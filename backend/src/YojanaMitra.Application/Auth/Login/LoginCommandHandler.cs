using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using YojanaMitra.Application.Abstractions;
using YojanaMitra.Application.Common.Exceptions;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Application.Auth.Login;

public class LoginCommandHandler(
    IApplicationDbContext db,
    IPasswordHashService passwordHashService,
    TokenIssuer tokenIssuer,
    IOptions<AuthSettings> authSettings,
    TimeProvider timeProvider,
    ILogger<LoginCommandHandler> logger) : IRequestHandler<LoginCommand, AuthResult>
{
    public async Task<AuthResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var user = await db.Users.SingleOrDefaultAsync(u => u.Mobile == request.Mobile, cancellationToken);

        // Unknown or inactive user: same answer and (via the dummy hash) same timing as a wrong password.
        if (user is null || !user.IsActive)
        {
            passwordHashService.Verify(null, request.Password);
            logger.LogWarning("Sign-in failed for an unknown or inactive account");
            throw AuthenticationFailedException.InvalidCredentials();
        }

        if (user.LockoutEndUtc > now)
        {
            logger.LogWarning("Sign-in refused for locked user {UserId}", user.Id);
            throw AuthenticationFailedException.Locked(user.LockoutEndUtc.Value);
        }

        if (!passwordHashService.Verify(user, request.Password))
        {
            await RegisterFailedAttemptAsync(user, now, cancellationToken);
            // Locked by this attempt? Tell the user now, not on the next try.
            throw user.LockoutEndUtc > now
                ? AuthenticationFailedException.Locked(user.LockoutEndUtc.Value)
                : AuthenticationFailedException.InvalidCredentials();
        }

        user.FailedLoginCount = 0;
        user.LockoutEndUtc = null;
        var (result, _) = await tokenIssuer.IssueAsync(user, request.IpAddress, cancellationToken);
        db.AuditLogs.Add(Audit(user.Id, "LoginSucceeded", now));
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("User {UserId} signed in", user.Id);
        return result;
    }

    private async Task RegisterFailedAttemptAsync(User user, DateTime now, CancellationToken cancellationToken)
    {
        user.FailedLoginCount++;
        var settings = authSettings.Value;

        if (user.FailedLoginCount >= settings.MaxFailedLoginAttempts)
        {
            user.FailedLoginCount = 0;
            user.LockoutEndUtc = now.AddMinutes(settings.LockoutMinutes);
            db.AuditLogs.Add(Audit(user.Id, "AccountLocked", now));
            logger.LogWarning("User {UserId} locked until {LockoutEndUtc} after too many failed sign-ins", user.Id, user.LockoutEndUtc);
        }
        else
        {
            db.AuditLogs.Add(Audit(user.Id, "LoginFailed", now));
            logger.LogWarning("Sign-in failed for user {UserId} (attempt {Attempt})", user.Id, user.FailedLoginCount);
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private static AuditLog Audit(int userId, string action, DateTime now) =>
        new() { UserId = userId, Action = action, EntityName = nameof(User), EntityId = userId.ToString(), AtUtc = now };
}
