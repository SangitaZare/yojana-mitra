namespace YojanaMitra.Domain.Authorization;

/// <summary>Permission codes. Seeded into the Permissions table and used by API policies and the Angular menu.</summary>
public static class PermissionCodes
{
    public const string VillagersView = "Villagers.View";
    public const string VillagersCreate = "Villagers.Create";
    public const string VillagersEdit = "Villagers.Edit";
    public const string VillagersDelete = "Villagers.Delete";
    public const string EligibilityRun = "Eligibility.Run";
    public const string ApplicationsCreate = "Applications.Create";
    public const string ApplicationsUpdate = "Applications.Update";
    public const string ApplicationsVerify = "Applications.Verify";
    public const string DocumentsUpload = "Documents.Upload";
    public const string DocumentsVerify = "Documents.Verify";
    public const string ReportsViewOwn = "Reports.ViewOwn";
    public const string ReportsViewAll = "Reports.ViewAll";
    public const string ReportsExport = "Reports.Export";
    public const string SchemesManage = "Schemes.Manage";
    public const string UsersManage = "Users.Manage";
}
