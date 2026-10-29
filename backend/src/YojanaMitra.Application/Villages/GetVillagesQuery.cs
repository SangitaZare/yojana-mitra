using MediatR;

namespace YojanaMitra.Application.Villages;

/// <summary>The villages the signed-in user works in (all villages for an Admin), for filters and forms.</summary>
public sealed record GetVillagesQuery : IRequest<IReadOnlyList<VillageDto>>;
