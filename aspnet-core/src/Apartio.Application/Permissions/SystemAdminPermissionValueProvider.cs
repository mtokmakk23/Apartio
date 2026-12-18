using System.Security.Claims;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Security.Claims;

namespace Apartio.Permissions;

/// <summary>
/// Grants every permission to users who hold <see cref="ApartioPermissions.UserAdmin"/>,
/// either directly or through a role. ABP asks all value providers when it checks a
/// permission, so this one provider covers endpoints, <c>[Authorize]</c> attributes and the
/// frontend's granted-policy list. It does not add per-method admin checks.
/// </summary>
/// <remarks>
/// The check only reads the permission store and the principal's role claims. It does not
/// load the user through the identity repositories, which would open a second database
/// context inside the permission check.
/// </remarks>
public class SystemAdminPermissionValueProvider(IPermissionStore permissionStore)
    : PermissionValueProvider(permissionStore), ITransientDependency
{
    // Same provider keys ABP uses when it stores grants: "U" for users, "R" for roles.
    private const string UserProviderName = "U";
    private const string RoleProviderName = "R";

    public override string Name => "SystemAdmin";

    public override async Task<PermissionGrantResult> CheckAsync(PermissionValueCheckContext context)
    {
        return await IsGrantedForAdminAsync(context.Principal, context.Permission.Name)
            ? PermissionGrantResult.Granted
            : PermissionGrantResult.Undefined;
    }

    public override async Task<MultiplePermissionGrantResult> CheckAsync(PermissionValuesCheckContext context)
    {
        var names = context.Permissions.Select(p => p.Name).ToArray();
        var result = new MultiplePermissionGrantResult(names);

        foreach (var name in names)
        {
            result.Result[name] = await IsGrantedForAdminAsync(context.Principal, name)
                ? PermissionGrantResult.Granted
                : PermissionGrantResult.Undefined;
        }

        return result;
    }

    private async Task<bool> IsGrantedForAdminAsync(ClaimsPrincipal? principal, string permissionName)
    {
        // Checking UserAdmin itself must not recurse into this provider.
        if (permissionName == ApartioPermissions.UserAdmin)
        {
            return false;
        }

        if (principal is null)
        {
            return false;
        }

        var userId = GetUserId(principal);
        return userId is not null && await IsSystemAdminAsync(userId.Value, principal);
    }

    private async Task<bool> IsSystemAdminAsync(Guid userId, ClaimsPrincipal principal)
    {
        // Read the grant from the store, not through the checker, so the check cannot recurse.
        if (await permissionStore.IsGrantedAsync(ApartioPermissions.UserAdmin, UserProviderName, userId.ToString()))
        {
            return true;
        }

        // ABP writes the user's roles into the principal at sign-in, so no user lookup is needed.
        foreach (var role in principal.FindAll(AbpClaimTypes.Role).Select(c => c.Value).Distinct())
        {
            if (await permissionStore.IsGrantedAsync(ApartioPermissions.UserAdmin, RoleProviderName, role))
            {
                return true;
            }
        }

        return false;
    }

    private static Guid? GetUserId(ClaimsPrincipal principal)
    {
        var value = principal.FindFirst(AbpClaimTypes.UserId)?.Value;
        return Guid.TryParse(value, out var id) ? id : null;
    }
}
