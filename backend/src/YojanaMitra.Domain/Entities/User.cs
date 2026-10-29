using YojanaMitra.Domain.Common;
using YojanaMitra.Domain.Enums;

namespace YojanaMitra.Domain.Entities;

/// <summary>A staff member who signs in: Sahayak, Supervisor or Admin.</summary>
public class User : IAuditable
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public AppLanguage PreferredLanguage { get; set; } = AppLanguage.Mr;
    public bool IsActive { get; set; } = true;
    public int FailedLoginCount { get; set; }
    public DateTime? LockoutEndUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = [];
    public ICollection<UserVillage> UserVillages { get; set; } = [];
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
}
