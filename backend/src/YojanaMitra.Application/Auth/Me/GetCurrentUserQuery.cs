using MediatR;

namespace YojanaMitra.Application.Auth.Me;

public sealed record GetCurrentUserQuery(int UserId) : IRequest<CurrentUserDto>;
