using Apartio.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Caching.Memory;
using System.Linq.Expressions;
using Volo.Abp;
using Volo.Abp.Authorization;
using Volo.Abp.Authorization.Permissions;

namespace Apartio.Housings;

[Authorize]
public class HousingService(
    IHousingRepository housingRepository,
    IUserMatchHousingRepository userMatchHousingRepository,
    IUserHousingAssignmentRepository userHousingAssignmentRepository,
    IMemoryCache cache,
    IBlockRepository blockRepository,
    IUnitRepository unitRepository,
    IHousingTypeRepository housingTypeRepository,
    IPermissionChecker permissionChecker) : ApartioAppService, IHousingAppService
{
    [Authorize(ApartioPermissions.HousingManage)]
    public async Task CreateHousingAsync(CreateOrUpdateHousing prop)
    {
        var property = new Housing(prop.Name, prop.City, prop.Town, prop.Type, prop.Adress, prop.PostalCode, prop.Email, prop.Phone, prop.IsDelayCompensation, prop.DelayCompensationRate, prop.LastPaymentDay);
        await housingRepository.InsertAsync(property, autoSave: true);

        // The creator gets a site-level assignment so the new site is visible and manageable for them.
        if (CurrentUser.Id is Guid creatorId)
        {
            var assignment = new UserHousingAssignment(GuidGenerator.Create(), creatorId, property.Id);
            await userHousingAssignmentRepository.InsertAsync(assignment, autoSave: true);
        }
    }

    [Authorize(ApartioPermissions.HousingManage)]
    public async Task DeleteAsync(Guid id)
    {
        await EnsureSiteManagementAccessAsync(id);
        var property = await housingRepository.GetAsync(id);
        var blocks = await blockRepository.GetListAsync(x => x.HousingId == id);
        foreach (var block in blocks)
        {
            await SoftDeleteBlockAsync(block);
        }
        await SoftDeleteAssignmentsAsync(a => a.HousingId == id);
        await housingRepository.DeleteAsync(property, autoSave: true);
    }

    public async Task<HousingDto> GetAsync(Guid id)
    {
        await EnsureHousingAccessAsync(id);
        return await GetHousingDtoAsync(id);
    }

    private async Task<HousingDto> GetHousingDtoAsync(Guid id)
    {
        var housingQuery = await housingRepository.GetQueryableAsync();
        var typeQuery = await housingTypeRepository.GetQueryableAsync();

        var query = from h in housingQuery
                    join t in typeQuery on h.Type equals t.Id into types
                    from t in types.DefaultIfEmpty()
                    where h.Id == id
                    select new HousingDto
                    {
                        Id = h.Id,
                        Name = h.Name,
                        City = h.City,
                        Town = h.Town,
                        Adress = h.Adress,
                        PostalCode = h.PostalCode,
                        Email = h.Email,
                        Phone = h.Phone,
                        Type = h.Type,
                        TypeName = t != null ? t.Name : null,
                        IsDelayCompensation = h.IsDelayCompensation,
                        DelayCompensationRate = h.DelayCompensationRate,
                        LastPaymentDay = h.LastPaymentDay
                    };

        var result = await AsyncExecuter.FirstOrDefaultAsync(query);
        return result ?? throw new UserFriendlyException("Konut bulunamadı!");
    }

    public async Task<List<HousingDto>> GetListAsync()
    {
        var housingQuery = await housingRepository.GetQueryableAsync();
        var accessibleIds = await GetAccessibleHousingIdsAsync();
        if (accessibleIds is not null)
        {
            housingQuery = housingQuery.Where(h => accessibleIds.Contains(h.Id));
        }
        var typeQuery = await housingTypeRepository.GetQueryableAsync();

        var query = from h in housingQuery
                    join t in typeQuery on h.Type equals t.Id into types
                    from t in types.DefaultIfEmpty()
                    select new HousingDto
                    {
                        Id = h.Id,
                        Name = h.Name,
                        City = h.City,
                        Town = h.Town,
                        Adress = h.Adress,
                        PostalCode = h.PostalCode,
                        Email = h.Email,
                        Phone = h.Phone,
                        Type = h.Type,
                        TypeName = t == null ? null : t.Name,
                        IsDelayCompensation = h.IsDelayCompensation,
                        DelayCompensationRate = h.DelayCompensationRate,
                        LastPaymentDay = h.LastPaymentDay
                    };

        return await AsyncExecuter.ToListAsync(query);
    }

    public async Task<List<HousingTypeDto>> GetHousingTypeListAsync()
    {
        var list = await housingTypeRepository.GetListAsync();
        return ObjectMapper.Map<List<HousingType>, List<HousingTypeDto>>(list);
    }

    [Authorize(ApartioPermissions.HousingManage)]
    public async Task UpdateHousingAsync(Guid id, CreateOrUpdateHousing prop)
    {
        await EnsureSiteManagementAccessAsync(id);
        var property = await housingRepository.GetAsync(id);
        property.setAdress(prop.Adress);
        property.setCity(prop.City);
        property.setEmail(prop.Email);
        property.setName(prop.Name);
        property.setPhone(prop.Phone);
        property.setPostalCode(prop.PostalCode);
        property.setTown(prop.Town);
        property.setType(prop.Type);
        property.setIsDelayCompensation(prop.IsDelayCompensation);
        property.setDelayCompensationRate(prop.DelayCompensationRate);
        property.LastPaymentDay = prop.LastPaymentDay;

        await housingRepository.UpdateAsync(property, autoSave: true);
    }

    public async Task ChangeHousingAsync(Guid housingId)
    {
        await EnsureHousingAccessAsync(housingId);
        var cacheKey = $"user:{CurrentUser.Id}";
        var housing = await housingRepository.GetListAsync(x => x.Id == housingId);
        if (housing.Count > 0)
        {
            var userMatchHousing = await userMatchHousingRepository.GetListAsync(x => x.UserId == CurrentUser.Id);
            if (userMatchHousing.Count > 0)
            {
                var prop = userMatchHousing[0];
                prop.HousingId = housingId;
                await userMatchHousingRepository.UpdateAsync(prop, autoSave: true);
                cache.Remove(cacheKey);
            }
            else
            {
                var currentUser = CurrentUser.Id is null ? Guid.Empty : (Guid)CurrentUser.Id;
                var newUserMatchHousing = new UserMatchHousing(currentUser, housingId);
                await userMatchHousingRepository.InsertAsync(newUserMatchHousing, autoSave: true);
                cache.Remove(cacheKey);
            }
        }
        else throw new UserFriendlyException("Konut Bulunamadı!");
    }

    private async Task<bool> IsSystemAdminAsync() =>
        await permissionChecker.IsGrantedAsync(ApartioPermissions.UserAdmin);

    /// <summary>
    /// Returns the housing ids the current user is assigned to, or null when the user
    /// is a System Admin (no scope limit).
    /// </summary>
    private async Task<List<Guid>?> GetAccessibleHousingIdsAsync()
    {
        if (await IsSystemAdminAsync())
        {
            return null;
        }

        var userId = CurrentUser.Id ?? Guid.Empty;
        var assignments = await userHousingAssignmentRepository.GetListAsync(x => x.UserId == userId);
        return [.. assignments.Select(x => x.HousingId).Distinct()];
    }

    /// <summary>
    /// Checks that the user can manage this whole site. Only a site-level assignment counts,
    /// so a block-only or unit-only user cannot edit or delete the site.
    /// </summary>
    private async Task EnsureSiteManagementAccessAsync(Guid housingId)
    {
        var assignments = await GetAssignmentsAsync();
        if (assignments is null)
        {
            return;
        }

        if (!assignments.Any(a => a.HousingId == housingId && a.BlockId is null && a.UnitId is null))
        {
            throw new AbpAuthorizationException();
        }
    }

    /// <summary>
    /// Checks that the user can access this site. Permission checks are on the calling
    /// methods as [Authorize] attributes.
    /// </summary>
    private async Task EnsureHousingAccessAsync(Guid housingId)
    {
        var accessibleIds = await GetAccessibleHousingIdsAsync();
        if (accessibleIds is not null && !accessibleIds.Contains(housingId))
        {
            throw new AbpAuthorizationException();
        }
    }

    /// <summary>
    /// Soft-deletes the assignments that match the predicate. Called when a site, block or unit is
    /// deleted, so no assignment points to a deleted target.
    /// </summary>
    private async Task SoftDeleteAssignmentsAsync(Expression<Func<UserHousingAssignment, bool>> predicate)
    {
        var assignments = await userHousingAssignmentRepository.GetListAsync(predicate);
        if (assignments.Count > 0)
        {
            await userHousingAssignmentRepository.DeleteManyAsync(assignments, autoSave: true);
        }
    }

    /// <summary>
    /// Returns the current user's assignments, or null when the user is a System Admin (no scope limit).
    /// </summary>
    private async Task<List<UserHousingAssignment>?> GetAssignmentsAsync()
    {
        if (await IsSystemAdminAsync())
        {
            return null;
        }

        var userId = CurrentUser.Id ?? Guid.Empty;
        return await userHousingAssignmentRepository.GetListAsync(x => x.UserId == userId);
    }

    /// <summary>
    /// A block is visible when the user has a site-level or block-level assignment for it.
    /// Unit-level assignments also reveal their block so the user can see where their unit is.
    /// </summary>
    private static bool IsBlockVisible(List<UserHousingAssignment>? assignments, Block block) =>
        assignments is null
        || assignments.Any(a => a.HousingId == block.HousingId && (a.BlockId is null || a.BlockId == block.Id));

    /// <summary>
    /// Checks that the user manages this site or block. The BlockManage permission is enforced
    /// by the [Authorize] attribute on the calling method. Unit-only assignments do not grant
    /// block management. Pass a null blockId when creating a block.
    /// </summary>
    private async Task EnsureBlockAccessAsync(Guid housingId, Guid? blockId)
    {
        var assignments = await GetAssignmentsAsync();
        if (assignments is null)
        {
            return;
        }

        var allowed = assignments.Any(a =>
            a.HousingId == housingId
            && a.UnitId is null
            && (a.BlockId is null || (blockId is not null && a.BlockId == blockId)));

        if (!allowed)
        {
            throw new AbpAuthorizationException();
        }
    }

    /// <summary>
    /// Checks that the user can write units in this block. Used by unit and circle writes,
    /// which need the BlockManage permission and a site-level or block-level assignment.
    /// </summary>
    private async Task EnsureBlockWriteAccessAsync(Guid blockId)
    {
        var block = await blockRepository.GetAsync(blockId);
        await EnsureBlockAccessAsync(block.HousingId, block.Id);
    }

    /// <summary>
    /// A unit is visible when the user has a site-level or block-level assignment for its block,
    /// or an assignment for the unit itself.
    /// </summary>
    private static bool IsUnitVisible(List<UserHousingAssignment>? assignments, Unit unit, Guid housingId) =>
        assignments is null
        || assignments.Any(a =>
            a.HousingId == housingId
            && (a.UnitId == unit.Id || (a.UnitId is null && (a.BlockId is null || a.BlockId == unit.BlockId))));

    public async Task<HousingDto> GetSelectedHousingAsync()
    {
        var currentUserId = CurrentUser.Id is null ? Guid.Empty : (Guid)CurrentUser.Id;
        var cacheKey = $"user:{currentUserId}";

        // 1. CACHE CHECK
        if (cache.TryGetValue(cacheKey, out HousingDto? prop))
        {
            return prop ?? new();
        }

        HousingDto _prop;
        // 2. DB FETCH
        var userMatchHousing = await userMatchHousingRepository.GetListAsync(x => x.UserId == CurrentUser.Id);
        var accessibleIds = await GetAccessibleHousingIdsAsync();
        if (userMatchHousing.Count > 0 && (accessibleIds is null || accessibleIds.Contains(userMatchHousing[0].HousingId)))
        {
            _prop = await GetHousingDtoAsync(userMatchHousing[0].HousingId);
        }
        else
        {
            _prop = (await GetListAsync()).FirstOrDefault() ?? new();
        }

        if (_prop == null)
            return new();

        // 3. CACHE WRITE
        cache.Set(cacheKey, _prop, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),
            SlidingExpiration = TimeSpan.FromMinutes(2)
        });

        return _prop;
    }

    public async Task<List<BlockDto>> GetBlockListAsync(GetBlockListInput? input = null)
    {
        var targetHousingIds = new List<Guid>();

        if (input?.HousingIds is { Count: > 0 })
        {
            targetHousingIds.AddRange(input.HousingIds.Where(id => id != Guid.Empty));
        }

        if (!string.IsNullOrWhiteSpace(input?.HousingIdList))
        {
            foreach (var part in input.HousingIdList.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (Guid.TryParse(part, out var parsedGuid) && parsedGuid != Guid.Empty)
                {
                    targetHousingIds.Add(parsedGuid);
                }
            }
        }

        if (input?.HousingId is not null && input.HousingId.Value != Guid.Empty)
        {
            targetHousingIds.Add(input.HousingId.Value);
        }

        var assignments = await GetAssignmentsAsync();

        if (targetHousingIds.Count > 0)
        {
            var distinctIds = targetHousingIds.Distinct().ToList();
            var blocks = await blockRepository.GetListAsync(x => distinctIds.Contains(x.HousingId));
            return ObjectMapper.Map<List<Block>, List<BlockDto>>([.. blocks.Where(b => IsBlockVisible(assignments, b))]);
        }

        if (input?.HousingIds is { Count: 0 })
        {
            return [];
        }

        var housing = await GetSelectedHousingAsync();
        if (housing is null || housing.Id == Guid.Empty)
        {
            return [];
        }

        var housingBlocks = await blockRepository.GetListAsync(x => x.HousingId == housing.Id);
        return ObjectMapper.Map<List<Block>, List<BlockDto>>([.. housingBlocks.Where(b => IsBlockVisible(assignments, b))]);
    }

    [Authorize(ApartioPermissions.BlockManage)]
    public async Task DeleteBlock(Guid id)
    {
        var block = await blockRepository.GetAsync(id);
        await EnsureBlockAccessAsync(block.HousingId, block.Id);
        await SoftDeleteBlockAsync(block);
    }

    /// <summary>
    /// Soft-deletes a block together with its units and every assignment that points to the block or its units.
    /// The caller checks access.
    /// </summary>
    private async Task SoftDeleteBlockAsync(Block block)
    {
        var units = await unitRepository.GetListAsync(u => u.BlockId == block.Id);
        if (units.Count > 0)
        {
            var unitIds = units.Select(u => u.Id).ToList();
            await SoftDeleteAssignmentsAsync(a => a.UnitId != null && unitIds.Contains(a.UnitId.Value));
            await unitRepository.DeleteManyAsync(units, autoSave: true);
        }

        await SoftDeleteAssignmentsAsync(a => a.BlockId == block.Id);
        await blockRepository.DeleteAsync(block, autoSave: true);
    }

    [Authorize(ApartioPermissions.BlockManage)]
    public async Task CreateBlockAsync(CreateOrUpdateBlock prop)
    {
        ArgumentNullException.ThrowIfNull(prop);

        var housing = await GetSelectedHousingAsync();
        if (housing is null || housing.Id == Guid.Empty)
        {
            throw new UserFriendlyException("Aktif konut seçili değil!");
        }

        // A new block belongs to the whole site, so the user needs a site-level assignment.
        await EnsureBlockAccessAsync(housing.Id, null);
        var block = new Block(housing.Id, prop.BlockName, prop.ElevatorCount, prop.TotalFloors);
        await blockRepository.InsertAsync(block, autoSave: true);
    }

    [Authorize(ApartioPermissions.BlockManage)]
    public async Task UpdateBlockAsync(Guid id, CreateOrUpdateBlock prop)
    {
        var block = await blockRepository.GetAsync(id);
        await EnsureBlockAccessAsync(block.HousingId, block.Id);
        block.SetBlockName(prop.BlockName);
        block.SetElevatorCount(prop.ElevatorCount);
        block.SetTotalFloors(prop.TotalFloors);
        await blockRepository.UpdateAsync(block, autoSave: true);
    }

    [Authorize(ApartioPermissions.BlockManage)]
    public async Task CreateUnitAsync(CreateOrUpdateUnit prop)
    {
        ArgumentNullException.ThrowIfNull(prop);

        await EnsureBlockWriteAccessAsync(prop.BlockId);
        var block = await blockRepository.FindAsync(prop.BlockId);
        var unit = new Unit(
            prop.BlockId,
            string.IsNullOrWhiteSpace(prop.UnitNumber) ? prop.CircleName : prop.UnitNumber, prop.Floor,
            prop.HomeOwnerId,
            prop.HirerId,
            prop.UnitType,
            prop.GrossSquareMeters,
            prop.NetSquareMeters,
            block?.TotalFloors);
        await unitRepository.InsertAsync(unit, autoSave: true);
    }

    [Authorize(ApartioPermissions.BlockManage)]
    public async Task CreateBulkUnitsAsync(CreateBulkUnitsDto prop)
    {
        ArgumentNullException.ThrowIfNull(prop);

        if (prop.Units is null || prop.Units.Count == 0)
        {
            throw new UserFriendlyException("Eklenecek bağımsız bölüm listesi boş olamaz!");
        }

        await EnsureBlockWriteAccessAsync(prop.BlockId);

        var block = await blockRepository.FindAsync(prop.BlockId);
        var maxFloors = block?.TotalFloors;

        var units = prop.Units.Select(x => new Unit(
            prop.BlockId,
            string.IsNullOrWhiteSpace(x.UnitNumber) ? x.CircleName : x.UnitNumber,
            x.Floor,
            x.HomeOwnerId,
            x.HirerId,
            x.UnitType,
            x.GrossSquareMeters,
            x.NetSquareMeters,
            maxFloors)).ToList();

        await unitRepository.InsertManyAsync(units, autoSave: true);
    }

    [Authorize(ApartioPermissions.BlockManage)]
    public async Task UpdateUnitAsync(Guid id, CreateOrUpdateUnit prop)
    {
        ArgumentNullException.ThrowIfNull(prop);

        var unit = await unitRepository.GetAsync(id);
        await EnsureBlockWriteAccessAsync(unit.BlockId);
        var targetBlockId = prop.BlockId != Guid.Empty ? prop.BlockId : unit.BlockId;
        if (targetBlockId != unit.BlockId)
        {
            await EnsureBlockWriteAccessAsync(targetBlockId);
        }
        var block = await blockRepository.FindAsync(targetBlockId);

        unit.SetUnitNumber(string.IsNullOrWhiteSpace(prop.UnitNumber) ? prop.CircleName : prop.UnitNumber);
        unit.BlockId = targetBlockId;
        unit.HomeOwnerId = prop.HomeOwnerId;
        unit.HirerId = prop.HirerId;
        unit.UnitType = string.IsNullOrWhiteSpace(prop.UnitType) ? "Daire" : prop.UnitType;
        unit.SetFloor(prop.Floor, block?.TotalFloors);
        unit.GrossSquareMeters = prop.GrossSquareMeters;
        unit.NetSquareMeters = prop.NetSquareMeters;
        await unitRepository.UpdateAsync(unit, autoSave: true);
    }

    [Authorize(ApartioPermissions.BlockManage)]
    public async Task UpdateBulkUnitsAsync(UpdateBulkUnitsDto prop)
    {
        ArgumentNullException.ThrowIfNull(prop);

        if (prop.Units is null || prop.Units.Count == 0)
        {
            return;
        }

        var unitIds = prop.Units.Select(u => u.Id).ToList();
        var units = await unitRepository.GetListAsync(u => unitIds.Contains(u.Id));

        // Check both the current blocks and the requested target blocks before changing anything.
        var affectedBlockIds = units.Select(u => u.BlockId)
            .Concat(prop.Units.Select(u => u.BlockId))
            .Where(id => id != Guid.Empty)
            .Distinct();
        foreach (var blockId in affectedBlockIds)
        {
            await EnsureBlockWriteAccessAsync(blockId);
        }

        var blockIds = prop.Units.Select(u => u.BlockId).Where(id => id != Guid.Empty).Distinct().ToList();
        var blocks = await blockRepository.GetListAsync(b => blockIds.Contains(b.Id));
        var blockMap = blocks.ToDictionary(b => b.Id);

        foreach (var item in prop.Units)
        {
            var unit = units.FirstOrDefault(u => u.Id == item.Id);
            if (unit is null) continue;

            var targetBlockId = item.BlockId != Guid.Empty ? item.BlockId : unit.BlockId;
            blockMap.TryGetValue(targetBlockId, out var block);

            if (!string.IsNullOrWhiteSpace(item.UnitNumber))
            {
                unit.SetUnitNumber(item.UnitNumber);
            }

            unit.BlockId = targetBlockId;
            unit.HomeOwnerId = item.HomeOwnerId;
            unit.HirerId = item.HirerId;
            unit.UnitType = string.IsNullOrWhiteSpace(item.UnitType) ? "Daire" : item.UnitType;
            unit.SetFloor(item.Floor, block?.TotalFloors);
            unit.GrossSquareMeters = item.GrossSquareMeters;
            unit.NetSquareMeters = item.NetSquareMeters;
        }

        await unitRepository.UpdateManyAsync(units, autoSave: true);
    }

    [Authorize(ApartioPermissions.BlockManage)]
    public async Task DeleteUnitAsync(Guid id)
    {
        var unit = await unitRepository.GetAsync(id);
        await EnsureBlockWriteAccessAsync(unit.BlockId);
        await SoftDeleteAssignmentsAsync(a => a.UnitId == id);
        await unitRepository.DeleteAsync(unit, autoSave: true);
    }

    [Authorize(ApartioPermissions.BlockManage)]
    public async Task DeleteBulkUnitsAsync(DeleteBulkUnitsDto prop)
    {
        ArgumentNullException.ThrowIfNull(prop);

        if (prop.UnitIds is null || prop.UnitIds.Count == 0)
        {
            return;
        }

        var units = await unitRepository.GetListAsync(u => prop.UnitIds.Contains(u.Id));
        foreach (var blockId in units.Select(u => u.BlockId).Distinct())
        {
            await EnsureBlockWriteAccessAsync(blockId);
        }
        var deletedUnitIds = units.Select(u => u.Id).ToList();
        await SoftDeleteAssignmentsAsync(a => a.UnitId != null && deletedUnitIds.Contains(a.UnitId.Value));
        await unitRepository.DeleteManyAsync(units, autoSave: true);
    }

    public async Task<List<UnitDto>> GetUnitListAsync()
    {
        var unitQuery = await unitRepository.GetQueryableAsync();
        var blockQuery = await blockRepository.GetQueryableAsync();
        var housing = await GetSelectedHousingAsync();

        if (housing == null)
        {
            return [];
        }

        var query = from u in unitQuery
                    join b in blockQuery on u.BlockId equals b.Id
                    where b.HousingId == housing.Id
                    select new { Unit = u, b.BlockName };

        var assignments = await GetAssignmentsAsync();
        var list = query.ToList()
            .Where(x => IsUnitVisible(assignments, x.Unit, housing.Id))
            .ToList();
        return [.. list.Select(x =>
        {
            var dto = ObjectMapper.Map<Unit, UnitDto>(x.Unit);
            dto.BlockName = x.BlockName;
            return dto;
        })];
    }

    public async Task<List<UnitDto>> GetUnitListByBlockIdAsync(Guid blockId)
    {
        var units = await GetUnitListAsync();
        return [.. units.Where(x => x.BlockId == blockId)];
    }
}
