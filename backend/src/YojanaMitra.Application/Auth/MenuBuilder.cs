using YojanaMitra.Domain.Authorization;

namespace YojanaMitra.Application.Auth;

/// <summary>Builds the sidebar menu from permissions: you see an item only if you may use it.</summary>
public static class MenuBuilder
{
    public static IReadOnlyList<MenuItemDto> Build(IReadOnlyCollection<string> permissions)
    {
        bool Has(string code) => permissions.Contains(code);

        var menu = new List<MenuItemDto> { new("dashboard", "/app/dashboard") };

        if (Has(PermissionCodes.VillagersView))
            menu.Add(new("villagers", "/app/villagers"));
        if (Has(PermissionCodes.EligibilityRun))
            menu.Add(new("eligibility", "/app/eligibility"));
        if (Has(PermissionCodes.ApplicationsCreate) || Has(PermissionCodes.ApplicationsUpdate))
            menu.Add(new("applications", "/app/applications"));
        if (Has(PermissionCodes.ApplicationsVerify) || Has(PermissionCodes.DocumentsVerify))
            menu.Add(new("verification", "/app/verification"));

        if (Has(PermissionCodes.ReportsViewAll))
            menu.Add(new("reports", "/app/reports"));
        else if (Has(PermissionCodes.ReportsViewOwn))
            menu.Add(new("my-reports", "/app/reports"));

        if (Has(PermissionCodes.SchemesManage))
            menu.Add(new("admin-schemes", "/app/admin/schemes"));
        if (Has(PermissionCodes.UsersManage))
            menu.Add(new("admin-users", "/app/admin/users"));

        return menu;
    }
}
