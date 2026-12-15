using Apartio.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Apartio.Housings;

public class EfCoreUserHousingAssignmentRepository(IDbContextProvider<ApartioDbContext> dbContextProvider)
    : EfCoreRepository<ApartioDbContext, UserHousingAssignment, Guid>(dbContextProvider), IUserHousingAssignmentRepository
{
}
