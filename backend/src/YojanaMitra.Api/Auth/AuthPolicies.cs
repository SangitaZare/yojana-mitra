namespace YojanaMitra.Api.Auth;

public static class AuthPolicies
{
    /// <summary>Prefix of dynamic policies created by PermissionPolicyProvider, e.g. "Permission:Users.Manage".</summary>
    public const string PermissionPrefix = "Permission:";

    /// <summary>Only the trusted machine client (Basic auth) may import schemes.</summary>
    public const string ImportClient = "ImportClient";

    public const string BasicScheme = "Basic";
    public const string ImportClientName = "scheme-import";
}
