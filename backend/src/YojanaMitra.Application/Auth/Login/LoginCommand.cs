using MediatR;

namespace YojanaMitra.Application.Auth.Login;

public sealed record LoginCommand(string Mobile, string Password, string? IpAddress) : IRequest<AuthResult>;
