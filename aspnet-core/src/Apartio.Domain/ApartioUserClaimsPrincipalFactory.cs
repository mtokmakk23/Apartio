using Apartio.Users;
using System.Security.Claims;
using System.Security.Principal;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;
using Volo.Abp.Security.Claims;

namespace Apartio;

public class ApartioUserClaimsPrincipalFactory(IdentityUserManager userManager)
    : IAbpClaimsPrincipalContributor, ITransientDependency
{
    public async Task ContributeAsync(AbpClaimsPrincipalContributorContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        var identity = context.ClaimsPrincipal.Identities.FirstOrDefault();
        var userId = identity?.FindUserId();

        if (identity is null || !userId.HasValue)
        {
            return;
        }

        var user = await userManager.FindByIdAsync(userId.Value.ToString());
        if (user is null)
        {
            return;
        }

        var customerNo = user.GetProperty<string>(nameof(UserExtraProperties.CustomerNo)) ?? string.Empty;
        var isAdmin = user.GetProperty<bool>(nameof(UserExtraProperties.IsAdmin)).ToString();

        identity.AddOrReplace(new Claim(nameof(UserExtraProperties.CustomerNo), customerNo));
        identity.AddOrReplace(new Claim(nameof(UserExtraProperties.IsAdmin), isAdmin));

        context.ClaimsPrincipal.AddIdentityIfNotContains(identity);
    }
}

