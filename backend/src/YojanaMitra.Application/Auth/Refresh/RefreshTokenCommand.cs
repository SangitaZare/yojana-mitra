using MediatR;

namespace YojanaMitra.Application.Auth.Refresh;

public sealed record RefreshTokenCommand(string RefreshToken, string? IpAddress) : IRequest<AuthResult>;
