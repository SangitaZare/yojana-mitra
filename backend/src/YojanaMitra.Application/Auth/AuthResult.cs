namespace YojanaMitra.Application.Auth;

/// <summary>Tokens after a successful login or refresh. The API puts the refresh token in an httpOnly cookie.</summary>
public sealed record AuthResult(
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc,
    string RefreshToken,
    DateTime RefreshTokenExpiresAtUtc);
