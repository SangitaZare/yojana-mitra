namespace YojanaMitra.Domain.Entities;

/// <summary>Link table: which permissions a role has (many-to-many).</summary>
public class RolePermission
{
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
    public int PermissionId { get; set; }
    public Permission Permission { get; set; } = null!;
}
