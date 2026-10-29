using YojanaMitra.Application.Auth;
using YojanaMitra.Domain.Authorization;

namespace YojanaMitra.UnitTests.Auth;

public class MenuBuilderTests
{
    private static readonly string[] Sahayak =
    [
        PermissionCodes.VillagersView, PermissionCodes.VillagersCreate, PermissionCodes.VillagersEdit,
        PermissionCodes.EligibilityRun, PermissionCodes.ApplicationsCreate, PermissionCodes.ApplicationsUpdate,
        PermissionCodes.DocumentsUpload, PermissionCodes.ReportsViewOwn,
    ];

    private static readonly string[] Supervisor =
    [
        .. Sahayak, PermissionCodes.ApplicationsVerify, PermissionCodes.DocumentsVerify,
        PermissionCodes.ReportsViewAll, PermissionCodes.ReportsExport,
    ];

    private static readonly string[] Admin =
    [
        .. Supervisor, PermissionCodes.VillagersDelete, PermissionCodes.SchemesManage, PermissionCodes.UsersManage,
    ];

    private static string[] Keys(string[] permissions) => MenuBuilder.Build(permissions).Select(m => m.Key).ToArray();

    [Fact]
    public void Sahayak_SeesOwnReports_NoVerificationOrAdmin() =>
        Assert.Equal(["dashboard", "villagers", "eligibility", "applications", "my-reports"], Keys(Sahayak));

    [Fact]
    public void Supervisor_SeesVerificationQueueAndAllReports() =>
        Assert.Equal(["dashboard", "villagers", "eligibility", "applications", "verification", "reports"], Keys(Supervisor));

    [Fact]
    public void Admin_AlsoSeesSchemesAndUsers() =>
        Assert.Equal(
            ["dashboard", "villagers", "eligibility", "applications", "verification", "reports", "admin-schemes", "admin-users"],
            Keys(Admin));

    [Fact]
    public void NoPermissions_OnlyDashboard() =>
        Assert.Equal(["dashboard"], Keys([]));
}
