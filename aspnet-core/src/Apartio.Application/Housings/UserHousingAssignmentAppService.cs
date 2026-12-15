using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Apartio.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Identity;

namespace Apartio.Housings;

[Authorize(ApartioPermissions.UserAdmin)]
public class UserHousingAssignmentAppService(
    IUserHousingAssignmentRepository assignmentRepository,
    IHousingRepository housingRepository,
    IBlockRepository blockRepository,
    IUnitRepository unitRepository,
    IIdentityUserRepository identityUserRepository) : ApartioAppService, IUserHousingAssignmentAppService
{
    public async Task<List<UserHousingAssignmentDto>> GetListAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var assignments = await assignmentRepository.GetListAsync(x => x.UserId == userId, cancellationToken: cancellationToken);
        return assignments
            .Select(x => new UserHousingAssignmentDto
            {
                Id = x.Id,
                UserId = x.UserId,
                HousingId = x.HousingId,
                BlockId = x.BlockId,
                UnitId = x.UnitId
            })
            .ToList();
    }

    public async Task CreateAsync(CreateUserHousingAssignmentDto input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        await identityUserRepository.GetAsync(input.UserId, cancellationToken: cancellationToken);

        var housing = await housingRepository.FindAsync(input.HousingId, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException("Konut bulunamadı!");

        if (input.BlockId is not null)
        {
            var block = await blockRepository.FindAsync(input.BlockId.Value, cancellationToken: cancellationToken)
                ?? throw new UserFriendlyException("Blok bulunamadı!");

            if (block.HousingId != housing.Id)
            {
                throw new UserFriendlyException("Blok seçilen konuta ait değil!");
            }
        }

        if (input.UnitId is not null)
        {
            if (input.BlockId is null)
            {
                throw new UserFriendlyException("Bağımsız bölüm seçmek için blok da seçilmelidir!");
            }

            var unit = await unitRepository.FindAsync(input.UnitId.Value, cancellationToken: cancellationToken)
                ?? throw new UserFriendlyException("Bağımsız bölüm bulunamadı!");

            if (unit.BlockId != input.BlockId)
            {
                throw new UserFriendlyException("Bağımsız bölüm seçilen bloğa ait değil!");
            }
        }

        var existing = await assignmentRepository.GetListAsync(
            x => x.UserId == input.UserId
                && x.HousingId == input.HousingId
                && x.BlockId == input.BlockId
                && x.UnitId == input.UnitId,
            cancellationToken: cancellationToken);

        if (existing.Count > 0)
        {
            throw new UserFriendlyException("Bu atama zaten mevcut!");
        }

        var assignment = new UserHousingAssignment(
            GuidGenerator.Create(),
            input.UserId,
            input.HousingId,
            input.BlockId,
            input.UnitId);

        await assignmentRepository.InsertAsync(assignment, autoSave: true, cancellationToken: cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await assignmentRepository.DeleteAsync(id, autoSave: true, cancellationToken: cancellationToken);
    }
}
