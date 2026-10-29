using YojanaMitra.Domain.Authorization;
using YojanaMitra.Domain.Entities;

namespace YojanaMitra.Infrastructure.Persistence.Seed;

/// <summary>Roles, permissions and the permission matrix from PROJECT_BRIEF.md section 2.</summary>
public static class IdentitySeed
{
    public const int AdminRoleId = 1;
    public const int SupervisorRoleId = 2;
    public const int SahayakRoleId = 3;

    public static readonly Role[] Roles =
    [
        new() { Id = AdminRoleId, Name = "Admin" },
        new() { Id = SupervisorRoleId, Name = "Supervisor" },
        new() { Id = SahayakRoleId, Name = "Sahayak" },
    ];

    public static readonly Permission[] Permissions =
    [
        new() { Id = 1, Code = PermissionCodes.VillagersView, Description = "View villagers and households" },
        new() { Id = 2, Code = PermissionCodes.VillagersCreate, Description = "Register households and members" },
        new() { Id = 3, Code = PermissionCodes.VillagersEdit, Description = "Edit households and members" },
        new() { Id = 4, Code = PermissionCodes.VillagersDelete, Description = "Delete households and members" },
        new() { Id = 5, Code = PermissionCodes.EligibilityRun, Description = "Run eligibility checks" },
        new() { Id = 6, Code = PermissionCodes.ApplicationsCreate, Description = "Start applications" },
        new() { Id = 7, Code = PermissionCodes.ApplicationsUpdate, Description = "Update applications" },
        new() { Id = 8, Code = PermissionCodes.ApplicationsVerify, Description = "Verify applications" },
        new() { Id = 9, Code = PermissionCodes.DocumentsUpload, Description = "Upload documents" },
        new() { Id = 10, Code = PermissionCodes.DocumentsVerify, Description = "Verify documents" },
        new() { Id = 11, Code = PermissionCodes.ReportsViewOwn, Description = "View own reports" },
        new() { Id = 12, Code = PermissionCodes.ReportsViewAll, Description = "View all reports" },
        new() { Id = 13, Code = PermissionCodes.ReportsExport, Description = "Export reports to Excel / PDF" },
        new() { Id = 14, Code = PermissionCodes.SchemesManage, Description = "Manage schemes and eligibility rules" },
        new() { Id = 15, Code = PermissionCodes.UsersManage, Description = "Manage users, roles and permissions" },
    ];

    private static readonly int[] SupervisorPermissionIds = [1, 2, 3, 5, 6, 7, 8, 9, 10, 11, 12, 13];
    private static readonly int[] SahayakPermissionIds = [1, 2, 3, 5, 6, 7, 9, 11];

    public static readonly RolePermission[] RolePermissions =
    [
        .. Permissions.Select(p => new RolePermission { RoleId = AdminRoleId, PermissionId = p.Id }),
        .. SupervisorPermissionIds.Select(id => new RolePermission { RoleId = SupervisorRoleId, PermissionId = id }),
        .. SahayakPermissionIds.Select(id => new RolePermission { RoleId = SahayakRoleId, PermissionId = id }),
    ];
}
