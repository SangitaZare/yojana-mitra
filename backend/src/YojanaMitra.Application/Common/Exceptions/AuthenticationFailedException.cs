namespace YojanaMitra.Application.Common.Exceptions;

/// <summary>Sign-in or token refresh failed. The API turns this into 401 ProblemDetails.</summary>
public class AuthenticationFailedException(string title, string detail, DateTime? lockedUntilUtc = null) : Exception(detail)
{
    public string Title { get; } = title;
    public DateTime? LockedUntilUtc { get; } = lockedUntilUtc;

    public static AuthenticationFailedException InvalidCredentials() =>
        new("Sign-in failed", "Mobile number or password is wrong.");

    public static AuthenticationFailedException Locked(DateTime lockedUntilUtc) =>
        new("Account locked", "Too many wrong passwords. Try again later or ask your supervisor to unlock it.", lockedUntilUtc);

    public static AuthenticationFailedException InvalidRefreshToken() =>
        new("Session expired", "Please sign in again.");
}
