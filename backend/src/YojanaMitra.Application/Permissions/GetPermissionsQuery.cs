using MediatR;

namespace YojanaMitra.Application.Permissions;

public sealed record GetPermissionsQuery : IRequest<IReadOnlyList<PermissionDto>>;
