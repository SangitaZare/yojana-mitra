using Microsoft.AspNetCore.Authorization;

namespace YojanaMitra.Api.Auth;

/// <summary>Usage: [HasPermission(PermissionCodes.UsersManage)]. Missing permission returns 403.</summary>
public sealed class HasPermissionAttribute(string permission)
    : AuthorizeAttribute(AuthPolicies.PermissionPrefix + permission);
