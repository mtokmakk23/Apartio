using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Authorization;
using Volo.Abp.Identity;
using Volo.Abp.Data;

namespace Apartio.Users;

/// <summary>
/// Returns the flags the frontend needs about the logged-in user.
/// Only requires a logged-in user, not any identity permission.
/// </summary>
[Authorize]
public class CurrentUserProfileAppService(IdentityUserManager userManager) : ApartioAppService, ICurrentUserProfileAppService
{
    public async Task<CurrentUserProfileDto> GetAsync(CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.Id ?? throw new AbpAuthorizationException();
        var user = await userManager.GetByIdAsync(userId);

        return new CurrentUserProfileDto
        {
            IsAdmin = user.GetProperty<bool>(nameof(UserExtraProperties.IsAdmin)),
            CustomerNo = user.GetProperty<string>(nameof(UserExtraProperties.CustomerNo)) ?? string.Empty,
        };
    }
}
