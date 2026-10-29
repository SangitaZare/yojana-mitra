namespace YojanaMitra.Api.Contracts.Auth;

/// <summary>The refresh token is not here: it is set as an httpOnly cookie.</summary>
public sealed record AccessTokenResponse(string AccessToken, DateTime ExpiresAtUtc);
