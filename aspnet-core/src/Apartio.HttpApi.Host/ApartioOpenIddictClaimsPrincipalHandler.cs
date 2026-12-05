using Apartio.Users;
using OpenIddict.Abstractions;
using Volo.Abp.DependencyInjection;
using Volo.Abp.OpenIddict;

namespace Apartio;

public class ApartioOpenIddictClaimsPrincipalHandler
    : IAbpOpenIddictClaimsPrincipalHandler, ITransientDependency
{
    public Task HandleAsync(AbpOpenIddictClaimsPrincipalHandlerContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        foreach (var claim in context.Principal.Claims)
        {
            if (claim.Type == nameof(UserExtraProperties.CustomerNo) ||
                claim.Type == nameof(UserExtraProperties.IsAdmin))
            {
                claim.SetDestinations(
                    OpenIddictConstants.Destinations.AccessToken,
                    OpenIddictConstants.Destinations.IdentityToken);
            }
        }

        return Task.CompletedTask;
    }
}

