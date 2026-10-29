using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace YojanaMitra.Api.Auth;

/// <summary>
/// Creates a policy on demand for every "Permission:{code}" name, so we never have to register
/// 15 policies by hand: the user must be signed in and have a "permission" claim with that code.
/// </summary>
public class PermissionPolicyProvider(IOptions<AuthorizationOptions> options) : DefaultAuthorizationPolicyProvider(options)
{
    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (policyName.StartsWith(AuthPolicies.PermissionPrefix, StringComparison.Ordinal))
        {
            var permission = policyName[AuthPolicies.PermissionPrefix.Length..];
            return new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .RequireClaim(AppClaimTypes.Permission, permission)
                .Build();
        }

        return await base.GetPolicyAsync(policyName);
    }
}
