using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Apartio.Users;

public interface ICurrentUserProfileAppService : IApplicationService
{
    Task<CurrentUserProfileDto> GetAsync(CancellationToken cancellationToken = default);
}

public record CurrentUserProfileDto
{
    public bool IsAdmin { get; init; }
    public string CustomerNo { get; init; } = string.Empty;
}
