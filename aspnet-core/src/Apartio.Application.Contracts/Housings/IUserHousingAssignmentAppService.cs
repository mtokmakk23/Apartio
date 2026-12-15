using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Apartio.Housings;

public interface IUserHousingAssignmentAppService : IApplicationService
{
    Task<List<UserHousingAssignmentDto>> GetListAsync(Guid userId, CancellationToken cancellationToken = default);
    Task CreateAsync(CreateUserHousingAssignmentDto input, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
