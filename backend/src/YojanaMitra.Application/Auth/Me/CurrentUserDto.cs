using YojanaMitra.Application.Villages;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Application.Auth.Me;

/// <summary>What Angular needs after sign-in: who I am, where I work, what I may do, and my menu.</summary>
public sealed record CurrentUserDto(
    int Id,
    string FullName,
    AppLanguage PreferredLanguage,
    IReadOnlyList<string> Roles,
    IReadOnlyList<VillageDto> Villages,
    IReadOnlyList<string> Permissions,
    IReadOnlyList<MenuItemDto> Menu);
