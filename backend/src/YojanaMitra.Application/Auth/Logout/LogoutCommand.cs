using MediatR;

namespace YojanaMitra.Application.Auth.Logout;

/// <summary>Revokes the refresh token from the cookie. Safe to call when there is none.</summary>
public sealed record LogoutCommand(string? RefreshToken) : IRequest;
